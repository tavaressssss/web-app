using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace web_app.Auth // Confirma se o nome do teu projeto é web_app
{
    public class SimpleAuthStateProvider : AuthenticationStateProvider
    {
        // Inicialmente, o utilizador é "anónimo" (não logado)
        private ClaimsPrincipal _currentUser = new ClaimsPrincipal(new ClaimsIdentity());

        public override Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            return Task.FromResult(new AuthenticationState(_currentUser));
        }

        public void Login(string username)
        {
            // Criamos uma identidade com o nome do utilizador
            var claims = new[] { new Claim(ClaimTypes.Name, username) };
            var identity = new ClaimsIdentity(claims, "CustomAuth");

            _currentUser = new ClaimsPrincipal(identity);

            // Avisamos a aplicação que o estado mudou
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }

        public void Logout()
        {
            // Voltamos a pôr a identidade a "vazio"
            _currentUser = new ClaimsPrincipal(new ClaimsIdentity());
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }
    }
}