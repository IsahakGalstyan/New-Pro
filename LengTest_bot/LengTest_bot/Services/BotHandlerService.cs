// Improved version of BotHandlerService with DI and per-user session handling

using LengTest_bot.Services;
using LengTestBotWebApplication.Dtos;
using LengTestBotWebApplication.Enums;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using System.Collections.Concurrent;

namespace LengTest_bot.Services
{
    public class BotHandlerService
    {
        private readonly ITelegramBotClient _botClient;
        private readonly TextQuestionClientService _textService;
        private readonly AnswerClientService _answerService;
        private readonly ConcurrentDictionary<long, UserSession> _sessions = new();
        private readonly ConcurrentDictionary<long, List<int>> _messageIds = new();

        public BotHandlerService(ITelegramBotClient botClient, TextQuestionClientService textService, AnswerClientService answerService)
        {
            _botClient = botClient;
            _textService = textService;
            _answerService = answerService;
        }

        public void Start()
        {
            var cts = new CancellationTokenSource();
            _botClient.StartReceiving(
                HandleUpdateAsync,
                HandleErrorAsync,
                new ReceiverOptions { AllowedUpdates = Array.Empty<UpdateType>() },
                cts.Token
            );
        }

        private async Task HandleUpdateAsync(ITelegramBotClient bot, Update update, CancellationToken cancellationToken)
        {
            if (update.Message is null) return;
         


            var chatId = update.Message.Chat.Id;
            var username = update.Message.From.FirstName;
            var message = update.Message.Text;

            var session = _sessions.GetOrAdd(chatId, _ => new UserSession());
            var msgList = _messageIds.GetOrAdd(chatId, _ => new List<int>());

            if (message == "/start")
            {
                session.Reset();
                await SendStartMessage(chatId, cancellationToken);
                return;
            }

            if (message == "Սկսել Թեստը")
            {
                await SendQuestion(chatId, session, msgList, cancellationToken);
                return;
            }

            if (!new[] { "A", "B", "C", "D" }.Contains(message)) return;

            if (session.IsExpired)
            {
                await _botClient.SendTextMessageAsync(chatId, $"Ժամանակը լրացել է։ Քո մոտավոր մակարդակն է՝ {session.CurrentLevel - 1}", cancellationToken: cancellationToken);
                await CleanUp(chatId, msgList);
                session.Reset();
                await SendRestartButton(chatId, cancellationToken);
                return;
            }

            if (session.CheckAnswer(message))
            {
                var msg = await _botClient.SendTextMessageAsync(chatId, "Ճիշտ է։", cancellationToken: cancellationToken);
                msgList.Add(msg.MessageId);
            }
            else
            {
                var msg = await _botClient.SendTextMessageAsync(chatId, "Սխալ է։", cancellationToken: cancellationToken);
                msgList.Add(msg.MessageId);
            }

            if (session.CurrentQuestionIndex == 7 && session.ShouldAdvance)
            {
                session.TryAdvanceLevel();
                var msg = await _botClient.SendTextMessageAsync(chatId, $"Շարունակենք {session.CurrentLevel} մակարդակով", cancellationToken: cancellationToken);
                msgList.Add(msg.MessageId);
            }
            else if (session.CurrentQuestionIndex >= 7 && !session.ShouldAdvance)
            {
                await _botClient.SendTextMessageAsync(chatId, $"Թեստն ավարտված է։ Քո մակարդակն է՝ {session.CurrentLevel - 1}", cancellationToken: cancellationToken);
                await CleanUp(chatId, msgList);
                session.Reset();
                await SendRestartButton(chatId, cancellationToken);
                return;
            }
            else if (session.ShouldAdvance && session.CurrentLevel == LanguageLevel.C2)
            {
                await _botClient.SendTextMessageAsync(chatId, $"🎉 Դու փայլուն կերպով անցար բոլոր մակարդակները։ Քո մակարդակն է՝ {session.CurrentLevel}", cancellationToken: cancellationToken);
                await CleanUp(chatId, msgList);
                session.Reset();
                await SendRestartButton(chatId, cancellationToken);
                return;
            }

            await SendQuestion(chatId, session, msgList, cancellationToken);
        }

        private async Task SendStartMessage(long chatId, CancellationToken cancellationToken)
        {
            var keyboard = new ReplyKeyboardMarkup(new[]
            {
                new[] { new KeyboardButton("Սկսել Թեստը") }
            })
            {
                ResizeKeyboard = true,
                OneTimeKeyboard = true
            };

            await _botClient.SendTextMessageAsync(chatId,
                "Բարի գալուստ թեստ։ Սեղմեք՝ «Սկսել Թեստը»։",
                replyMarkup: keyboard,
                cancellationToken: cancellationToken);
        }

        private async Task SendQuestion(long chatId, UserSession session, List<int> msgList, CancellationToken cancellationToken)
        {
            for (int i = 0; i < 10; i++)
            {
                var question = await _textService.GetRandomAsync(session.CurrentLevel, session.Language);

                if (question == null || session.AskedQuestionIds.Contains(question.Id))
                    continue;

                var answers = await _answerService.GetAllByQuestionIdAsync(question.Id);
                if (answers == null || answers.Count < 4) continue;

                var text = $"{question.Text}\nA) {answers[0].Text}\nB) {answers[1].Text}\nC) {answers[2].Text}\nD) {answers[3].Text}";

                var keyboard = new ReplyKeyboardMarkup(new[]
                {
                    new KeyboardButton[] { "A", "B" },
                    new KeyboardButton[] { "C", "D" }
                })
                {
                    ResizeKeyboard = true,
                    OneTimeKeyboard = true
                };

                session.CurrentQuestionIndex++;
                session.AskedQuestionIds.Add(question.Id);

                var sent = await _botClient.SendTextMessageAsync(chatId, text, replyMarkup: keyboard, cancellationToken: cancellationToken);
                msgList.Add(sent.MessageId);
                return;
            }

            await _botClient.SendTextMessageAsync(chatId, "Բոլոր հարցերը արդեն տրվել են։", cancellationToken: cancellationToken);
        }

        private async Task CleanUp(long chatId, List<int> msgList)
        {
            foreach (var id in msgList)
            {
                try { await _botClient.DeleteMessageAsync(chatId, id); } catch { }
            }
            msgList.Clear();
        }

        private async Task SendRestartButton(long chatId, CancellationToken cancellationToken)
        {
            var keyboard = new ReplyKeyboardMarkup(new[]
            {
                new[] { new KeyboardButton("Սկսել նորից") }
            })
            {
                ResizeKeyboard = true,
                OneTimeKeyboard = true
            };

            await _botClient.SendTextMessageAsync(chatId,
                "Ցանկանու՞մ ես սկսել թեստը նորից։ Սեղմիր «Սկսել նորից»:",
                replyMarkup: keyboard,
                cancellationToken: cancellationToken);
        }

        private Task HandleErrorAsync(ITelegramBotClient bot, Exception exception, CancellationToken cancellationToken)
        {
            Console.WriteLine($"Error: {exception.Message}");
            return Task.CompletedTask;
        }
    }
}
