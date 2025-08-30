using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Args;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Requests.Abstractions;

namespace LengTest_bot
{
    internal class Test : ITelegramBotClient
    {
        public bool LocalBotServer => throw new NotImplementedException();

        public long? BotId => throw new NotImplementedException();

        public TimeSpan Timeout { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public IExceptionParser ExceptionsParser { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public event AsyncEventHandler<ApiRequestEventArgs>? OnMakingApiRequest;
        public event AsyncEventHandler<ApiResponseEventArgs>? OnApiResponseReceived;

        public Task DownloadFileAsync(string filePath, Stream destination, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<TResponse> MakeRequestAsync<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<bool> TestApiAsync(CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
