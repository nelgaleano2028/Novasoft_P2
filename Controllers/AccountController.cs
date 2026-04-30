using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Net.Http;
using WSR.Models;

namespace WSR.Controllers;

public class AccountController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public AccountController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View(new LoginModel());
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var client = _httpClientFactory.CreateClient();
        var loginData = new
        {
            userLogin = model.UserLogin,
            password = model.Password,
            connectionName = model.ConnectionName
        };

        var json = JsonSerializer.Serialize(loginData);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        try
        {
            var response = await client.PostAsync("https://test.novasoft.com.co:8091/WebAPI/api/Cuenta/Login", content);
            
            // Log response details for debugging
            var responseContent = await response.Content.ReadAsStringAsync();
            
            if (response.IsSuccessStatusCode)
            {
                var loginResponse = JsonSerializer.Deserialize<LoginResponse>(responseContent);
                if (loginResponse != null && !string.IsNullOrEmpty(loginResponse.Token))
                {
                    HttpContext.Session.SetString("Token", loginResponse.Token);
                    return RedirectToAction("Index", "Account");
                }
                else
                {
                    ModelState.AddModelError("", $"Login response received but no token found. Response: {responseContent}");
                }
            }
            else
            {
                ModelState.AddModelError("", $"Login failed with status code {response.StatusCode}. Response: {responseContent}");
            }
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", $"An error occurred during login: {ex.Message}. Inner: {ex.InnerException?.Message}");
        }

        return View(model);
    }

    [HttpGet]
    public IActionResult Index()
    {
        var token = HttpContext.Session.GetString("Token");
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToAction("Login");
        }
        return View();
    }

    [HttpGet]
    public IActionResult CreateAccount()
    {
        var token = HttpContext.Session.GetString("Token");
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToAction("Login");
        }
        return View(new AccountModel());
    }

    [HttpPost]
    public async Task<IActionResult> CreateAccount(AccountModel model)
    {
        var token = HttpContext.Session.GetString("Token");
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToAction("Login");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var json = JsonSerializer.Serialize(model, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        try
        {
            var response = await client.PostAsync("https://test.novasoft.com.co:8091/WebAPI/api/CXC/Senior/Accounts", content);
            if (response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Cuenta creada exitosamente.";
                return RedirectToAction("Index");
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                string errorMessage = "Error al crear la cuenta.";
                
                try
                {
                    var apiError = JsonSerializer.Deserialize<ApiErrorResponse>(errorContent);
                    if (apiError?.Errors != null && apiError.Errors.Count > 0)
                    {
                        errorMessage = apiError.Errors[0].Mensaje ?? errorMessage;
                    }
                }
                catch
                {
                    errorMessage = errorContent;
                }
                
                ModelState.AddModelError("", errorMessage);
            }
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Error al crear la cuenta: " + ex.Message);
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> ListAccounts()
    {
        var token = HttpContext.Session.GetString("Token");
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToAction("Login");
        }

        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        try
        {
            var response = await client.GetAsync("https://test.novasoft.com.co:8091/WebAPI/api/CXC/Senior/Accounts");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var accounts = JsonSerializer.Deserialize<List<AccountModel>>(content);
                return View(accounts ?? new List<AccountModel>());
            }
            else
            {
                ViewBag.Error = "Error al cargar las cuentas.";
                return View(new List<AccountModel>());
            }
        }
        catch (Exception ex)
        {
            ViewBag.Error = "Error: " + ex.Message;
            return View(new List<AccountModel>());
        }
    }

    [HttpGet]
    public IActionResult GetAccount()
    {
        var token = HttpContext.Session.GetString("Token");
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToAction("Login");
        }
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> GetAccount(string accountId)
    {
        var token = HttpContext.Session.GetString("Token");
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToAction("Login");
        }

        if (string.IsNullOrEmpty(accountId))
        {
            ModelState.AddModelError("", "Por favor ingrese un ID de cuenta.");
            return View();
        }

        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        try
        {
            var response = await client.GetAsync($"https://test.novasoft.com.co:8091/WebAPI/api/CXC/Senior/Accounts/{accountId}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                // The API returns an array, so we need to deserialize as List and take the first element
                var accounts = JsonSerializer.Deserialize<List<AccountModel>>(content);
                if (accounts != null && accounts.Count > 0)
                {
                    return View("AccountDetails", accounts[0]);
                }
                else
                {
                    ModelState.AddModelError("", "Cuenta no encontrada.");
                    return View();
                }
            }
            else
            {
                ModelState.AddModelError("", "Cuenta no encontrada o falló la carga.");
                return View();
            }
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Error al obtener la cuenta: " + ex.Message);
            return View();
        }
    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Remove("Token");
        return RedirectToAction("Login");
    }
}