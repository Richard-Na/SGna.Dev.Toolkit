using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using SGna.Dev.Toolkit.Model;

namespace SGna.Dev.Toolkit.ViewModel
{
    public sealed class IisStatusViewModel : ViewModelBase
    {
        private readonly IisApiClient _apiClient;
        private string _endpoint = "https://localhost:5001/api/status";
        private string _serverName = "응답 대기 중";
        private string _status = "아직 호출하지 않았습니다.";
        private int _activeRequests;
        private string _errorMessage;
        private bool _isLoading;

        public IisStatusViewModel()
            : this(new IisApiClient())
        {
        }

        public IisStatusViewModel(IisApiClient apiClient)
        {
            _apiClient = apiClient;
            LoadCommand = new AsyncRelayCommand(LoadAsync, CanLoad);
        }

        public string Endpoint
        {
            get { return _endpoint; }
            set
            {
                if (SetProperty(ref _endpoint, value))
                {
                    LoadCommand.NotifyCanExecuteChanged();
                }
            }
        }

        public string ServerName { get { return _serverName; } private set { SetProperty(ref _serverName, value); } }
        public string Status { get { return _status; } private set { SetProperty(ref _status, value); } }
        public int ActiveRequests { get { return _activeRequests; } private set { SetProperty(ref _activeRequests, value); } }
        public string ErrorMessage { get { return _errorMessage; } private set { SetProperty(ref _errorMessage, value); } }
        public bool IsLoading
        {
            get { return _isLoading; }
            private set
            {
                if (SetProperty(ref _isLoading, value))
                {
                    LoadCommand.NotifyCanExecuteChanged();
                }
            }
        }

        public IAsyncRelayCommand LoadCommand { get; private set; }

        private bool CanLoad()
        {
            return !IsLoading && !string.IsNullOrWhiteSpace(Endpoint);
        }

        private async Task LoadAsync()
        {
            IsLoading = true;
            ErrorMessage = null;

            try
            {
                IisStatusResponse response = await _apiClient.GetStatusAsync(Endpoint);
                ServerName = response.ServerName;
                Status = response.Status;
                ActiveRequests = response.ActiveRequests;
            }
            catch (Exception exception)
            {
                ErrorMessage = exception.Message;
                Status = "호출에 실패했습니다.";
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
