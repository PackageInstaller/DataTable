namespace VGame.Model.SDK
{
	public class FoldScreenSDKModule : SDKModuleBase
	{
		public override string ModuleName => "FoldScreen";

		public override void Initialize(Scene scene)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((SDKModuleBase)(this)).IsInitialized)
					{
						return;
					}
					break;
				case 1:
					((SDKModuleBase)(this)).Initialize((Scene)(scene));
					TGPAFoldScreenHelper.OnFoldStatusChanged += (Action<FoldScreenStatus>)(new Action<FoldScreenStatus>(OnFoldStatusChanged));
					TGPAFoldScreenHelper.OnScreenMetricsChanged += (Action<FoldScreenMetrics, FoldScreenMetrics>)(new Action<FoldScreenMetrics, FoldScreenMetrics>(OnScreenMetricsChanged));
					TGPAFoldScreenHelper.Init();
					Log.LogInfo((string)(ZString.Format((string)("[FoldScreen] sdk init isFoldDevice={0} foldStatus={1}"), ((TGPAFoldScreenHelper.IsFoldDevice ? ((byte)1) : ((byte)0))) != 0, ((int)TGPAFoldScreenHelper.FoldStatus))));
					return;
				}
				num = 1;
			}
		}

		public int GetFoldStatus()
		{
			return (int)TGPAFoldScreenHelper.GetFoldStatus();
		}

		public override void Dispose()
		{
			TGPAFoldScreenHelper.OnFoldStatusChanged -= (Action<FoldScreenStatus>)(new Action<FoldScreenStatus>(OnFoldStatusChanged));
			TGPAFoldScreenHelper.OnScreenMetricsChanged -= (Action<FoldScreenMetrics, FoldScreenMetrics>)(new Action<FoldScreenMetrics, FoldScreenMetrics>(OnScreenMetricsChanged));
			TGPAFoldScreenHelper.Shutdown();
			((SDKModuleBase)(this)).Dispose();
		}

		private void OnFoldStatusChanged(FoldScreenStatus foldStatus)
		{
			Log.LogInfo((string)(ZString.Format((string)("[FoldScreen] fold status changed: {0}"), ((int)foldStatus))));
			Evt_FoldScreenChange evt_FoldScreenChange = new Evt_FoldScreenChange
			{
				FoldStatus = (int)foldStatus
			};
			((SDKModuleBase)(this)).PublishEvent<Evt_FoldScreenChange>((evt_FoldScreenChange));
		}

		private void OnScreenMetricsChanged(FoldScreenMetrics oldMetrics, FoldScreenMetrics newMetrics)
		{
			Log.LogInfo((string)(ZString.Format((string)("[FoldScreen] resolution changed: {0}x{1} -> {2}x{3}"), (oldMetrics.Width), (oldMetrics.Height), (newMetrics.Width), (newMetrics.Height))));
			Evt_FoldScreenMetricsChange evt_FoldScreenMetricsChange = new Evt_FoldScreenMetricsChange
			{
				Width = newMetrics.Width,
				Height = newMetrics.Height,
				DpWidth = newMetrics.DpWidth,
				DpHeight = newMetrics.DpHeight,
				Orientation = newMetrics.Orientation,
				Dpi = newMetrics.Dpi,
				OldWidth = oldMetrics.Width,
				OldHeight = oldMetrics.Height
			};
			((SDKModuleBase)(this)).PublishEvent<Evt_FoldScreenMetricsChange>((evt_FoldScreenMetricsChange));
		}
	}
}
