using LengTest_bot.Services;
using Microsoft.Extensions.DependencyInjection;
using Telegram.Bot;

class Program
{
    static async Task Main(string[] args)
    {
        var services = new ServiceCollection();

        // ✅ Telegram Bot Client գրանցում
        services.AddSingleton<ITelegramBotClient>(provider =>
            new TelegramBotClient("8074862048:AAE-zPPyIlKblGDc9anXhIq1z8UbSfbPR2g")); // ← այստեղ տեղադրիր քո բոտի token-ը

        // ✅ HTTP Client գրանցում՝ backend API-ների հետ կապի համար
        services.AddHttpClient("BotApi", client =>
        {
            client.BaseAddress = new Uri("https://localhost:7185"); // ← փոխիր ըստ քո API-ի
        });

        // ✅ Քլայենթ սերվիսների գրանցում
        services.AddTransient<AnswerClientService>();
        services.AddTransient<AudioQuestionClientService>();
        services.AddTransient<TextQuestionClientService>();

        // ✅ Bot Handler Service գրանցում
        services.AddSingleton<BotHandlerService>();

        // 📦 Dependency Injection provider-ի կառուցում
        var serviceProvider = services.BuildServiceProvider();

        // 🚀 Բոտի սերվիսի ստացում և աշխատեցում
        var botHandler = serviceProvider.GetRequiredService<BotHandlerService>();
        botHandler.Start();

        Console.WriteLine("🤖 Բոտը աշխատում է։ Սեղմիր Enter՝ դադարեցնելու համար։");
        Console.ReadLine();
    }
}


