using LengTestBotWebApplication.Dtos;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

public class UserApiService
{
    private readonly HttpClient _client;

    public UserApiService()
    {
        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (sender, cert, chain, sslErrors) => true
        };

        _client = new HttpClient(handler);
        _client.BaseAddress = new Uri("https://localhost:7185/");
    }

    public async Task<List<UserDTO>> GetAllUsersAsync()
    {
        var response = await _client.GetAsync("api/user");
        response.EnsureSuccessStatusCode();
        string result = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<UserDTO>>(result);
    }

    public async Task<UserDTO> GetByIdAsync(int id)
    {
        var response = await _client.GetAsync($"api/user/by-id/{id}");
        response.EnsureSuccessStatusCode();
        string result = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<UserDTO>(result);
    }

    public async Task<object> GetByTelegramIdAsync(long telegramUserId)
    {
        var response = await _client.GetAsync($"api/user/by-telegram-id/{telegramUserId}");
        response.EnsureSuccessStatusCode();
        string result = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<object>(result);
    }

    public async Task<string> CreateUserAsync(CreateUserDTO dto)
    {
        var json = JsonSerializer.Serialize(dto);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("api/user", content);
        return await response.Content.ReadAsStringAsync();
    }

    public async Task<string> UpdateUserAsync(UpdateUserDTO dto)
    {
        var json = JsonSerializer.Serialize(dto);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _client.PutAsync("api/user", content);
        return await response.Content.ReadAsStringAsync();
    }

    public async Task<string> DeleteUserAsync(int id)
    {
        var response = await _client.DeleteAsync($"api/user/{id}");
        return await response.Content.ReadAsStringAsync();
    }
}
