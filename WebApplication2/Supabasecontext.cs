using Microsoft.AspNetCore.Authentication.OAuth.Claims;
using Supabase.Gotrue;
using System.Reflection;
using System.Runtime.Serialization;

namespace WebApplication2
{
    public class SupaBaseContext
    {
        public SupaBaseContext()
        {

        }

        public async Task<List<User>> GetUsers(Supabase.Client _supabaseClient)
        {
            try
            {
                var result = await _supabaseClient.From<User>().Get();
                return result.Models;
            }
            catch (Exception ex)
            {
                return [];
            }
        }

        public async Task InsertUsers(Supabase.Client _supabaseClient, User user)
        {
            try
            {
                await _supabaseClient.From<User>().Insert(user);
            }
            catch (Exception ex)
            {
            }
        }

        public async Task<List<Cities>> GetCities(Supabase.Client _supabaseClient)
        {
            try
            {
                var result = await _supabaseClient.From<Cities>().Get();
                return result.Models;
            }
            catch (Exception ex)
            {
                return [];
            }
        }

        public async Task InsertCity(Supabase.Client _supabaseClient, Cities city)
        {
            try
            {
                await _supabaseClient.From<Cities>().Insert(city);
            }
            catch (Exception ex)
            {
            }
        }

        public async Task<string> updateUserName(Supabase.Client _supabaseClient, updatingName user)
        {
            try
            {
                await _supabaseClient.From<User>().Where(x => x.id == user.id).Set(x => x.name, user.name).Update();
                return "Успешно!";
            }
            catch (Exception ex)
            {
                return "Ошибка!";
            }

        }

        public async Task<string> updateUserEmail(Supabase.Client _supabaseClient, updatingEmail user)
        {
            try
            {
                await _supabaseClient.From<User>().Where(x => x.id == user.id).Set(x => x.email, user.email).Update();
                return "Успешно!";
            }
            catch (Exception ex)
            {
                return "Ошибка!";
            }

        }

        public async Task<string> updateUserPassword(Supabase.Client _supabaseClient, updatingPassword user)
        {
            try
            {
                await _supabaseClient.From<User>().Where(x => x.id == user.id).Set(x => x.password, user.password).Update();
                return "Успешно!";
            }
            catch (Exception ex)
            {
                return "Ошибка!";
            }

        }

        public async Task<string> deleteUser(Supabase.Client _supabaseClient, deleteUser user)
        {
            try
            {
                await _supabaseClient.From<User>().Where(x => x.id == user.id).Delete();
                return "Успешно!";
            }
            catch (Exception ex)
            {
                return "Ошибка!";
            }

        }

        public async Task<string> updateCityName(Supabase.Client _supabaseClient, updatingCityName city)
        {
            try
            {
                await _supabaseClient.From<Cities>().Where(x => x.id == city.id).Set(x => x.name, city.name).Update();
                return "Успешно!";
            }
            catch (Exception ex)
            {
                return "Ошибка!";
            }
        }

        public async Task<string> updateCityPopulation(Supabase.Client _supabaseClient, updatingCityPopulation city)
        {
            try
            {
                await _supabaseClient.From<Cities>().Where(x => x.id == city.id).Set(x => x.population, city.population).Update();
                return "Успешно!";
            }
            catch (Exception ex)
            {
                return "Ошибка!";
            }
        }

        public async Task<string> updateCityCountry(Supabase.Client _supabaseClient, updatingCityCountry city)
        {
            try
            {
                await _supabaseClient.From<Cities>().Where(x => x.id == city.id).Set(x => x.country, city.country).Update();
                return "Успешно!";
            }
            catch (Exception ex)
            {
                return "Ошибка!";
            }
        }

        public async Task<string> deleteCity(Supabase.Client _supabaseClient, deleteCity city)
        {
            try
            {
                await _supabaseClient.From<Cities>().Where(x => x.id == city.id).Delete();
                return "Успешно!";
            }
            catch (Exception ex)
            {
                return "Ошибка!";
            }
        }
    }
}