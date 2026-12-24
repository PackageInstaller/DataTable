namespace VGame.YIUI.ActivityCenter
{
	[Event(SceneType.Client)]
	public class Evt_ActivityDataChangedHandler : AEvent<Evt_ActivityDataChanged>
	{
		protected override void Run(Scene scene, Evt_ActivityDataChanged a)
		{
			int num = 0;
			ActivityCenterPanel activityCenterPanel = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((ActivityCenterPanel)(activityCenterPanel)).OnActivityDataChanged((a.ActId));
					return;
				}
				ActivityCenterPanel activityCenterPanel2 = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<ActivityCenterPanel>();
				if (activityCenterPanel2 == null)
				{
					activityCenterPanel = activityCenterPanel2;
					num = 1;
				}
				else
				{
					activityCenterPanel = activityCenterPanel2;
					num = 2;
				}
			}
		}
	}
}
