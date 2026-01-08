using FiveNewUI.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace FiveNewUI.Views
{
	public partial class MainWindow : Window
	{
		private readonly MainWindowViewModel _vm;

		public MainWindow()
		{
			InitializeComponent();

			_vm = new MainWindowViewModel();
			_vm.RequestClose += OnRequestClose;

			DataContext = _vm;
		}

		void OnRequestClose()
		{
			this.Close(); // 這裡唯一允許出現 Close()
		}

		void CustomTitleBar_MouseLeftButtonDown( object sender, MouseButtonEventArgs e )
		{
			if( e.LeftButton == MouseButtonState.Pressed ) {
				this.DragMove(); // 讓視窗跟著滑鼠拖曳
			}
		}
	}
}
