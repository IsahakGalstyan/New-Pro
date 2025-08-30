//AdminHendlerService

using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace LengTest_bot.Services
{
    //internal class AdminHandler
    //{
    //    private readonly ITelegramBotClient _botClient;
    //    private readonly List<long> _adminIds = new() { 1119767811 };


    //    public AdminHandler(ITelegramBotClient botClient, IQuestionService<Question, int> questionService)
    //    {
    //        _botClient = botClient;
    //        _questionService = questionService;
    //    }

    //    public bool IsAdmin(long userId) => _adminIds.Contains(userId);

    //    public async Task HandleAdminCommandAsync(Message message, CancellationToken cancellationToken)
    //    {
    //        var chatId = message.Chat.Id;
    //        var text = message.Text;
    //        await SendAdminMenu(chatId, cancellationToken);
    //        switch (text)
    //        {

    //            case "GetAllQuestions":
    //                await SendAllQuestions(chatId, cancellationToken);
    //                break;

    //            case "AddQuestion":
    //                await _botClient.SendTextMessageAsync(chatId, "Խնդրում եմ ուղարկեք հարցը հետևյալ ձևաչափով:\nՀարցը|OptionA|OptionB|OptionC|OptionD|CorrectOption (A/B/C/D)", cancellationToken: cancellationToken);
    //                // Ավելին՝ անհրաժեշտ է state machine, կամ լոգիկա պատասխան ստանալու համար
    //                break;

    //            // Ավելացրու մյուս ադմին ֆունկցիաները այստեղ

    //            default:
    //                await _botClient.SendTextMessageAsync(chatId, "Անհայտ հրաման: Խնդրում եմ օգտագործել ադմինի մենյուն:", cancellationToken: cancellationToken);
                   
    //                break;
    //        }
    //    }



    //    private async Task SendAdminMenu(long chatId, CancellationToken cancellationToken)
    //    {
    //        var keyboard = new ReplyKeyboardMarkup(new[]
    //        {
    //            new[] { new KeyboardButton("GetAllQuestions") },
    //            new[] { new KeyboardButton("AddQuestion") },
    //            // Կարող ես ավելացնել նաև "Ջնջել հարց" և այլն
    //        })
    //        {
    //            ResizeKeyboard = true,
    //            OneTimeKeyboard = true
    //        };

    //        await _botClient.SendTextMessageAsync(chatId, "Ընտրեք գործողություն՝", replyMarkup: keyboard, cancellationToken: cancellationToken);
    //    }
    //    private async Task SendAllQuestions(long chatId, CancellationToken cancellationToken)
    //    {
    //        var questions = await _questionService.GetAllAsync();
    //        if (!questions.Any())
    //        {
    //            await _botClient.SendTextMessageAsync(chatId, "Հարցեր չկան։", cancellationToken: cancellationToken);
    //            return;
    //        }

    //        foreach (var q in questions)
    //        {
    //            string text = $"ID: {q.Id}\n{q.Text}\nA) {q.OptionA}\nB) {q.OptionB}\nC) {q.OptionC}\nD) {q.OptionD}\nՃիշտ պատասխան՝ {q.CorrectOption}";
    //            await _botClient.SendTextMessageAsync(chatId, text, cancellationToken: cancellationToken);
    //        }
    //    }

    //    // Ավելացրու հարց ավելացնելու, ջնջելու մեթոդները՝ ըստ պահանջի
    //}
}
