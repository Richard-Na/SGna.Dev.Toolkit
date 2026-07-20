using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace SGna.Dev.Toolkit
{
    /// <summary>
    /// MainWindow의 표시 상태와 사용자 명령을 담당합니다.
    /// View는 이 클래스의 속성과 명령에만 바인딩합니다.
    /// </summary>
    public sealed class MainWindowViewModel : ObservableObject
    {
        private string _inputText = "CommunityToolkit.Mvvm";
        private string _displayMessage = "아래에 메시지를 입력한 뒤 업데이트를 눌러보세요.";

        public MainWindowViewModel()
        {
            UpdateMessageCommand = new RelayCommand(UpdateMessage, CanUpdateMessage);
        }

        public string InputText
        {
            get { return _inputText; }
            set
            {
                if (SetProperty(ref _inputText, value))
                {
                    UpdateMessageCommand.NotifyCanExecuteChanged();
                }
            }
        }

        public string DisplayMessage
        {
            get { return _displayMessage; }
            private set { SetProperty(ref _displayMessage, value); }
        }

        public IRelayCommand UpdateMessageCommand { get; private set; }

        private bool CanUpdateMessage()
        {
            return !string.IsNullOrWhiteSpace(InputText);
        }

        private void UpdateMessage()
        {
            DisplayMessage = "현재 메시지: " + InputText.Trim();
        }
    }
}
