using System;
using System.IO;
using System.Windows.Input;
using FiveNewUI.Commands;
using OCCViewer;

namespace FiveNewUI.ViewModels
{
	public class OCCViewerViewModel
	{
		private Viewer _viewer;

		public string StatusText { get; private set; } = "Ready";

		public string StartupPath { get; set; } = @"D:\issue\FiveNewUI\FiveNewUI\sample_00.stp";

		public ICommand LoadFileCommand { get; }
		public ICommand ClearCommand { get; }
		public ICommand FitAllCommand { get; }

		public OCCViewerViewModel()
		{
			LoadFileCommand = new RelayCommand(LoadFromStartupPath, () => _viewer != null);
			ClearCommand = new RelayCommand(Clear, () => _viewer != null);
			FitAllCommand = new RelayCommand(FitAll, () => _viewer != null);
		}

		public void AttachViewer(Viewer viewer)
		{
			_viewer = viewer;
			SetStatus("Viewer attached.");
		}

		public void TryAutoLoad()
		{
			if (_viewer == null) return;
			if (string.IsNullOrWhiteSpace(StartupPath)) { SetStatus("StartupPath empty."); return; }
			if (!File.Exists(StartupPath)) { SetStatus($"File not found: {StartupPath}"); return; }

			bool ok = _viewer.LoadAndDisplay(StartupPath);
			if (ok)
			{
				SetStatus($"Loaded: {Path.GetFileName(StartupPath)}");
				_viewer.ZoomAllView();
			}
			else
			{
				SetStatus("Load failed.");
			}
		}

		private void LoadFromStartupPath()
		{
			TryAutoLoad();
		}

		private void Clear()
		{
			_viewer?.ClearDisplayed();
			SetStatus("Cleared.");
		}

		private void FitAll()
		{
			_viewer?.ZoomAllView();
			_viewer?.RedrawView();
			SetStatus("FitAll.");
		}

		public void SetStatus(string msg)
		{
			StatusText = msg;
			Console.WriteLine($"[OCCViewer] {msg}");
		}
	}
}
