using System;
using System.Windows.Input;
using FiveNewUI.Commands;

namespace FiveNewUI.ViewModels
{
	public class MainWindowViewModel
	{
		// Command 給 XAML 綁定
		public ICommand CloseCommand
		{
			get;
		}

		// Event 讓 View 知道要關閉視窗
		public event Action RequestClose;

		public MainWindowViewModel()
		{
			CloseCommand = new RelayCommand( OnClose );
		}

		private void OnClose()
		{
			// 只發出事件，不碰 Window
			if( RequestClose != null )
				RequestClose();
		}
	}
}
