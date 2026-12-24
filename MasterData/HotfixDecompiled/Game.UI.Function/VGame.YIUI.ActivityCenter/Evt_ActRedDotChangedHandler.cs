namespace VGame.YIUI.ActivityCenter
{
	[Event(SceneType.Client)]
	public class Evt_ActRedDotChangedHandler : AEvent<Evt_ActRedDotChanged>
	{
		protected override void Run(Scene scene, Evt_ActRedDotChanged a)
		{
			int num = 0;
			ActivityCenterPanel activityCenterPanel = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((ActivityCenterPanel)(activityCenterPanel)).OnActRedDotChanged((a.ActId));
					return;
				}
				ActivityCenterPanel activityCenterPanel2 = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<ActivityCenterPanel>();
				if (activityCenterPanel2 == null)
				{
					activityCenterPanel = activityCenterPanel2;
					num = 2;
				}
				else
				{
					activityCenterPanel = activityCenterPanel2;
					num = 1;
				}
			}
		}
	}
}
