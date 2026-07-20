using System;
using System.Net.Http;
using System.Runtime.Serialization.Json;
using System.Threading.Tasks;

namespace SGna.Dev.Toolkit.Model
{
    /// <summary>
    /// IIS에 배포된 JSON API와 통신하는 모델 계층입니다.
    /// 화면 코드에서는 이 클래스를 직접 호출하지 않고 ViewModel을 통해 사용합니다.
    /// </summary>
    public sealed class IisApiClient
    {
        private static readonly HttpClient HttpClient = new HttpClient();

        public async Task<IisStatusResponse> GetStatusAsync(string endpoint)
        {
            if (string.IsNullOrWhiteSpace(endpoint))
            {
                throw new ArgumentException("IIS API 주소를 입력하세요.", "endpoint");
            }

            using (var response = await HttpClient.GetAsync(endpoint).ConfigureAwait(false))
            {
                response.EnsureSuccessStatusCode();
                using (var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
                {
                    var serializer = new DataContractJsonSerializer(typeof(IisStatusResponse));
                    return (IisStatusResponse)serializer.ReadObject(stream);
                }
            }
        }
    }
}
