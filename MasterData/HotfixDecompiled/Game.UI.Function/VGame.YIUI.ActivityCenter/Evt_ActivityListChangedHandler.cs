namespace VGame.YIUI.ActivityCenter
{
	[Event(SceneType.Client)]
	public class Evt_ActivityListChangedHandler : AEvent<Evt_ActivityListChanged>
	{
		protected override void Run(Scene scene, Evt_ActivityListChanged a)
		{
			int num = 2;
			ActivityCenterPanel activityCenterPanel = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((ActivityCenterPanel)(activityCenterPanel)).OnActivityListChanged();
					return;
				}
				ActivityCenterPanel activityCenterPanel2 = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<ActivityCenterPanel>();
				if (activityCenterPanel2 == null)
				{
					activityCenterPanel = activityCenterPanel2;
					num = 0;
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
