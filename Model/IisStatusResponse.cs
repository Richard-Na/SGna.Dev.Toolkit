using System.Runtime.Serialization;

namespace SGna.Dev.Toolkit.Model
{
    /// <summary>
    /// IIS API의 GET /api/status 응답 예시입니다.
    /// { "serverName": "IIS-01", "status": "Healthy", "activeRequests": 12 }
    /// </summary>
    [DataContract]
    public sealed class IisStatusResponse
    {
        [DataMember(Name = "serverName")]
        public string ServerName { get; set; }

        [DataMember(Name = "status")]
        public string Status { get; set; }

        [DataMember(Name = "activeRequests")]
        public int ActiveRequests { get; set; }
    }
}
