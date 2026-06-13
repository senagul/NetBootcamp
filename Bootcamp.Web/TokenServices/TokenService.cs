using Bootcamp.Web.Models;
using Bootcamp.Web.Signin;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace Bootcamp.Web.TokenServices
{
    public class TokenService(HttpClient client,IOptions<TokenOption> tokenOptions, IMemoryCache memoryCache,IHttpContextAccessor contextAccessor)
    {
        private const string TokenKey = "client_credential:access_token";


        public async Task<(bool isSuccess, string? token, List<string>? error)> GetTokenWithClientCredentials()
        {
            if(memoryCache.TryGetValue(TokenKey, out string? token))
            {
                return (true, token!, null);

            }

            var requestAsBody = new ClientCredentialTokenRequestDto(tokenOptions.Value.ClientId, tokenOptions.Value.ClientSecret);

           var response = await client.PostAsJsonAsync<ClientCredentialTokenRequestDto>("/api/Token/CreateClientCredential", requestAsBody);

            var responseAsBody = await response.Content.ReadFromJsonAsync<ResponseModelDto<ClientCredentialTokenResponseDto>>();

            if (!response.IsSuccessStatusCode)
            {
                return (false, null, responseAsBody!.FailMessages);
            }

                memoryCache.Set(TokenKey, responseAsBody!.Data!.AccessToken,TimeSpan.FromHours(9));

                return (true, responseAsBody.Data.AccessToken!, null);
            
        }

        public async Task<ServiceResponseModel<NoContent>> Signin(SigninViewModel signinViewModel)
        {
            var requestModel = new SigninRequestDto(signinViewModel.Email, signinViewModel.Password);

            var response = await client.PostAsJsonAsync("/api/Users/Signin", requestModel);


            var responseBody = await response.Content.ReadFromJsonAsync<ResponseModelDto<SigninResponseDto>>();

            if(!response.IsSuccessStatusCode) 
            {
                return ServiceResponseModel<NoContent>.Fail(responseBody!.FailMessages!);
            }

            var accessToken = responseBody!.Data!.AccessToken;



            return ServiceResponseModel<NoContent>.Success();

        }

        public void  ClearTokenCache()
        {
            memoryCache.Remove(TokenKey);
        }




    }
}
