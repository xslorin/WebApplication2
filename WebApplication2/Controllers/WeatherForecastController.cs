using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Supabase.Gotrue;
using Supabase.Interfaces;
using System.Text.RegularExpressions;
using WebApplication2;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly Supabase.Client _supabaseClient;
        private readonly SupaBaseContext _supabaseContext;

        public WeatherForecastController(Supabase.Client supabaseClient, SupaBaseContext supaBaseContext)
        {
            _supabaseClient = supabaseClient;
            _supabaseContext = supaBaseContext;
        }

        [HttpGet("GetAllUsers", Name = "GetAllUsers")]
        public async Task<string> GetAllUsers()
        {
            try
            {
                var result = await _supabaseContext.GetUsers(_supabaseClient);
                return JsonConvert.SerializeObject(result, Formatting.Indented);
            }
            catch (Exception ex)
            {
                return "";
            }

        }

        [HttpGet("GetCities", Name = "GetCities")]
        public async Task<string> GetCities()
        {
            try
            {
                var result = await _supabaseContext.GetCities(_supabaseClient);
                return JsonConvert.SerializeObject(result, Formatting.Indented);
            }
            catch (Exception ex)
            {
                return "";
            }

        }

        [HttpPost("addUser", Name = "addUser")]
        public async Task<ActionResult> AddUser([FromBody] UserData newUser)
        {
            var login = newUser.email;
            var password = newUser.password;

            try
            {
                if (string.IsNullOrEmpty(newUser.email) || string.IsNullOrEmpty(newUser.password))
                {
                    return BadRequest("Логин или пароль пустой!");
                }
                else
                {
                    if (login.Contains("@"))
                    {
                        int indexOfChar = login.IndexOf("@");
                        var login_edited = login.Substring(indexOfChar);
                        if (login_edited.Contains("."))
                        {
                            if (password.Length < 6)
                                return BadRequest("Длина пароля меньше 6 символов");

                            if (!Regex.IsMatch(password, @"^[a-zA-Z0-9]+$"))
                                return BadRequest("Пароль содержит не разрешенные знаки");

                            if (!Regex.IsMatch(password, "[A-Z]"))
                                return BadRequest("Пароль не содержит заглавных букв");

                            var model = new User
                            {
                                name = newUser.name,
                                email = login,
                                password = password,
                                age = newUser.age,
                                city = newUser.city

                            };
                            await _supabaseContext.InsertUsers(_supabaseClient, model);
                            return Ok("Успешно");
                        }
                    }
                    return BadRequest("Неправильный формат почты!");
                }

            }
            catch (Exception ex)
            {
                return BadRequest("Ошибка!");
            }


        }

        [HttpPost("addCity", Name = "addCity")]
        public async Task<ActionResult> AddCity([FromBody] CityData newCity)
        {
            try
            {
                if (string.IsNullOrEmpty(newCity.name) || string.IsNullOrEmpty(newCity.country))
                {
                    return BadRequest("Название или страна пустые!");
                }
                else
                {
                    if (newCity.population <= 0)
                    {
                        return BadRequest("Население должно быть положительным числом!");
                    }

                    var model = new Cities
                    {
                        name = newCity.name,
                        population = newCity.population,
                        country = newCity.country
                    };
                    await _supabaseContext.InsertCity(_supabaseClient, model);
                    return Ok("Успешно");
                }

            }
            catch (Exception ex)
            {
                return BadRequest("Ошибка!");
            }
        }

        [HttpPatch("updateUserName", Name = "updateUserName")]

        public async Task<string> updateUserName([FromBody] updatingName user)
        {
            try
            {
                await _supabaseContext.updateUserName(_supabaseClient, user);
                return "Успешно!";
            }
            catch (Exception ex)
            {
                return "Ошибка!";
            }

        }

        [HttpPatch("updateUserEmail", Name = "updateUserEmail")]

        public async Task<string> updateUserEmail([FromBody] updatingEmail user)

{
            try
            {
                await _supabaseContext.updateUserEmail(_supabaseClient, user);
                return "Успешно!";
            }
            catch (Exception ex)
            {
                return "Ошибка!";
            }

        }

        [HttpPatch("updateUserPassword", Name = "updateUserPassword")]

public async Task<string> updateUserPassword([FromBody] updatingPassword user)
{
    try
    {
        await _supabaseContext.updateUserPassword(_supabaseClient, user);
        return "Успешно!";
    }
    catch (Exception ex)
    {
        return "Ошибка!";
    }

}

[HttpDelete("deleteUser", Name = "deleteUser")]
public async Task<string> deleteUser([FromBody] deleteUser user)
{
    try
    {
        await _supabaseContext.deleteUser(_supabaseClient, user);
        return "Успешно!";
    }
    catch (Exception ex)
    {
        return "Ошибка!";
    }

}

[HttpPatch("updateCityName", Name = "updateCityName")]
public async Task<string> updateCityName([FromBody] updatingCityName city)
{
    try
    {
        await _supabaseContext.updateCityName(_supabaseClient, city);
        return "Успешно!";
    }
    catch (Exception ex)
    {
        return "Ошибка!";
    }
}

[HttpPatch("updateCityPopulation", Name = "updateCityPopulation")]
public async Task<string> updateCityPopulation([FromBody] updatingCityPopulation city)
{
    try
    {
        await _supabaseContext.updateCityPopulation(_supabaseClient, city);
        return "Успешно!";
    }
    catch (Exception ex)
    {
        return "Ошибка!";
    }
}

[HttpPatch("updateCityCountry", Name = "updateCityCountry")]
public async Task<string> updateCityCountry([FromBody] updatingCityCountry city)
{
    try
    {
        await _supabaseContext.updateCityCountry(_supabaseClient, city);
        return "Успешно!";
    }
    catch (Exception ex)
    {
        return "Ошибка!";
    }
}

[HttpDelete("deleteCity", Name = "deleteCity")]
public async Task<string> deleteCity([FromBody] deleteCity city)
{
    try
    {
        await _supabaseContext.deleteCity(_supabaseClient, city);
        return "Успешно!";
    }
    catch (Exception ex)
    {
        return "Ошибка!";
    }
}

public class UserData
{
    [JsonProperty("name")]
    public string name { get; set; }
    [JsonProperty("password")]
    public string password { get; set; }
    [JsonProperty("email")]
    public string email { get; set; }
    [JsonProperty("age")]
    public int age { get; set; }
    [JsonProperty("city")]
    public int city { get; set; }
}
    }

    
}