using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using FiveNewUI.Commands;

namespace FiveNewUI.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        // Command 給 XAML 綁定
        public ICommand CloseCommand { get; }
        public ICommand ShowPropertyPanelCommand { get; }
        public ICommand TogglePropertyPanelCommand { get; }
        public ICommand SwitchToCAMCommand { get; }
        public ICommand SwitchToCADCommand { get; }
        public ICommand SwitchToFileCommand { get; }

        // Event 讓 View 知道要關閉視窗
        public event Action RequestClose;

        private bool _isPropertyPanelVisible;
        public bool IsPropertyPanelVisible
        {
            get => _isPropertyPanelVisible;
            set { _isPropertyPanelVisible = value; OnPropertyChanged(nameof(IsPropertyPanelVisible)); }
        }

        // FunctionBar 切換用屬性
        private string _currentFunctionBarType = "File";
        public string CurrentFunctionBarType
        {
            get => _currentFunctionBarType;
            set { _currentFunctionBarType = value; OnPropertyChanged(nameof(CurrentFunctionBarType)); }
        }

        // MultiSelectTreeView 綁定用屬性
        public ObservableCollection<TreeItemViewModel> TreeItems { get; set; }
        public ObservableCollection<TreeItemViewModel> SelectedTreeItems { get; set; }

        public MainWindowViewModel()
        {
            CloseCommand = new RelayCommand(OnClose);
            ShowPropertyPanelCommand = new RelayCommand(() => IsPropertyPanelVisible = true);
            TogglePropertyPanelCommand = new RelayCommand(() => IsPropertyPanelVisible = !IsPropertyPanelVisible);

            SwitchToCAMCommand = new RelayCommand(() => CurrentFunctionBarType = "CAM");
            SwitchToCADCommand = new RelayCommand(() => CurrentFunctionBarType = "CAD");
            SwitchToFileCommand = new RelayCommand(() => CurrentFunctionBarType = "File");

            // 初始化 TreeItems 測試資料
            TreeItems = new ObservableCollection<TreeItemViewModel>
            {
                new TreeItemViewModel
                {
                    Name = "節點A",
                    Children = new ObservableCollection<TreeItemViewModel>
                    {
                        new TreeItemViewModel { Name = "A-1" },
                        new TreeItemViewModel { Name = "A-2" }
                    }
                },
                new TreeItemViewModel
                {
                    Name = "節點B",
                    Children = new ObservableCollection<TreeItemViewModel>
                    {
                        new TreeItemViewModel { Name = "B-1" },
                        new TreeItemViewModel { Name = "B-2" }
                    }
                }
            };
            SelectedTreeItems = new ObservableCollection<TreeItemViewModel>();
        }

        private void OnClose()
        {
            // 只發出事件，不碰 Window
            RequestClose?.Invoke();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
