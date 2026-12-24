namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class UIFoldScreenFitEvent : AEvent<Evt_FoldScreenMetricsChange>
	{
		protected override void Run(Scene scene, Evt_FoldScreenMetricsChange a)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.LogInfo((string)("[UIFit] fold evt 到达时 PanelMgr 未就绪，跳过画布重排"));
					return;
				default:
					Log.LogInfo((string)(ZString.Format((string)("[UIFit] fold metrics evt {0}x{1} old={2}x{3} orientation={4} screen={5}x{6}"), (a.Width), (a.Height), (a.OldWidth), (a.OldHeight), (a.Orientation), (UnityEngine.Screen.width), (UnityEngine.Screen.height))));
					num = (YIUIFramework.Singleton<PanelMgr>.Exist ? 1 : 0);
					break;
				case 1:
					((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).RequestRefit();
					return;
				}
			}
		}
	}
}
