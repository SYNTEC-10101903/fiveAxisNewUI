using FiveNewUI.ViewModels; // ViewModel
using OCCViewer;
using System;
using System.Windows.Controls;
using WinFormsDockStyle = System.Windows.Forms.DockStyle;
using WinFormsPanel = System.Windows.Forms.Panel;

namespace FiveNewUI.Views.Controls
{
	/// <summary>
	/// Interaction logic for OCCViewerControl.xaml
	/// </summary>
	public partial class OCCViewerControl : UserControl
	{
		private Viewer _viewer;
		private WinFormsPanel _panel;
		private bool _initialized;

		public OCCViewerControl()
		{
			InitializeComponent();
			Loaded += OCCViewerControl_Loaded;
			Unloaded += OCCViewerControl_Unloaded;
		}

		private void OCCViewerControl_Loaded( object sender, System.Windows.RoutedEventArgs e )
		{
			if( _panel == null ) {
				_panel = new WinFormsPanel { Dock = WinFormsDockStyle.Fill };
				winFormsHost.Child = _panel;
				_viewer = new Viewer();
				if (_viewer.InitViewer( _panel ))
				{
					var vm = DataContext as OCCViewerViewModel;
					vm?.AttachViewer(_viewer);
					vm?.TryAutoLoad();
					Console.WriteLine( $"Host size: {winFormsHost.ActualWidth}x{winFormsHost.ActualHeight}" );
				}
			}
		}

		private void OCCViewerControl_Unloaded( object sender, System.Windows.RoutedEventArgs e )
		{
			_viewer?.Dispose();
			_viewer = null;
			_panel = null;
		}
	}
}
