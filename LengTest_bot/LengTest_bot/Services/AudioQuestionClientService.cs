using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using LengTestBotWebApplication.Dtos;
using LengTestBotWebApplication.Enums;

namespace LengTest_bot.Services
{
    public class AudioQuestionClientService
    {
        private readonly HttpClient _client;

        public AudioQuestionClientService(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("BotApi");
        }


        //public async Task<bool> AddAudioQuestionAsync(CreateAudioQuestionDTO dto)
        //{

        //    var response = await _client.PostAsync("api/audioquestion/upload-audio-question",dto);
        //    return response.IsSuccessStatusCode;
        //}

        public async Task<IEnumerable<AudioQuestionDTO>> GetAllAsync(Language language)
        {
            var response = await _client.GetAsync($"api/audioquestion?language={language}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<IEnumerable<AudioQuestionDTO>>();
        }

        public async Task<AudioQuestionDTO> GetByIdAsync(int id)
        {
            var response = await _client.GetAsync($"api/audioquestion/{id}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<AudioQuestionDTO>();
        }

        public async Task<AudioQuestionDTO> GetRandomAsync(LanguageLevel level, Language language)
        {
            var response = await _client.GetAsync($"api/audioquestion/random/{level}?language={language}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<AudioQuestionDTO>();
        }

        public async Task<bool> UpdateAsync(AudioQuestionDTO dto)
        {
            var response = await _client.PutAsJsonAsync("api/audioquestion", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _client.DeleteAsync($"api/audioquestion/{id}");
            return response.IsSuccessStatusCode;
        }
    }

}
