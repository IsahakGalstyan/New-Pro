using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
    using LengTestBotWebApplication.Dtos;
    using System.Net.Http.Json;

namespace LengTest_bot.Services
{

    public class AnswerClientService
    {
        private readonly HttpClient _client;

        public AnswerClientService(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("BotApi");
        }

        public async Task<bool> AddAsync(CreateQuestionAnswersDTO dto)
        {
            var response = await _client.PostAsJsonAsync("api/answer", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> AddRangeAsync(IEnumerable<CreateQuestionAnswersDTO> dtos)
        {
            var response = await _client.PostAsJsonAsync("api/answer/batch", dtos);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateAnswersAsync(UpdateAnswersOptionsDTO dto)
        {
            var response = await _client.PutAsJsonAsync("api/answer", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> RemoveAnswersByQuestionIdAsync(int questionId)
        {
            var response = await _client.DeleteAsync($"api/answer/question/{questionId}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<AnswerOptionDTO>?> GetAllAsync()
        {
            return await _client.GetFromJsonAsync<List<AnswerOptionDTO>>("api/answer");
        }

        public async Task<AnswerOptionDTO?> GetByIdAsync(int id)
        {
            return await _client.GetFromJsonAsync<AnswerOptionDTO>($"api/answer/{id}");
        }

        public async Task<List<AnswerOptionDTO>?> GetAllByQuestionIdAsync(int questionId)
        {
            return await _client.GetFromJsonAsync<List<AnswerOptionDTO>>($"api/answer/question/{questionId}");
        }
    }

}
