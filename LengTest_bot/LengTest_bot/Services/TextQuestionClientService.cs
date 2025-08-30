using System.Net.Http;
using System.Net.Http.Json;
using LengTestBotWebApplication.Dtos;
using LengTestBotWebApplication.Enums;

public class TextQuestionClientService
{
    private readonly HttpClient _client;

    public TextQuestionClientService(IHttpClientFactory httpClientFactory)
    {
        _client = httpClientFactory.CreateClient("BotApi");
    }

    public async Task<bool> AddAsync(CreateTextQuestionDTO dto)
    {
        var response = await _client.PostAsJsonAsync("api/textquestion", dto);
        return response.IsSuccessStatusCode;
    }

    public async Task<IEnumerable<TextQuestionDTO>?> GetAllAsync(Language lang)
    {
        var response = await _client.GetAsync($"api/textquestion?language={lang}");
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<IEnumerable<TextQuestionDTO>>();
        }
        return null;
    }

    public async Task<TextQuestionDTO?> GetByIdAsync(int id)
    {
        var response = await _client.GetAsync($"api/textquestion/{id}");
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<TextQuestionDTO>();
        }
        return null;
    }

    public async Task<bool> UpdateAsync(TextQuestionDTO dto)
    {
        var response = await _client.PutAsJsonAsync("api/textquestion", dto);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _client.DeleteAsync($"api/textquestion/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<TextQuestionDTO?> GetRandomAsync(LanguageLevel level, Language lang)
    {
        var response = await _client.GetAsync($"api/textquestion/random/{level}?language={lang}");
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<TextQuestionDTO>();
        }
        return null;
    }
}
