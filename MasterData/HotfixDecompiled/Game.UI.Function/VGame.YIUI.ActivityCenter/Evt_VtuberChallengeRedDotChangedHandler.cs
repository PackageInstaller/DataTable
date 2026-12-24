namespace VGame.YIUI.ActivityCenter
{
	[Event(SceneType.Client)]
	public class Evt_VtuberChallengeRedDotChangedHandler : AEvent<Evt_VtuberChallengeRedDotChanged>
	{
		protected override void Run(Scene scene, Evt_VtuberChallengeRedDotChanged a)
		{
			int num = 2;
			ActivityCenterPanel activityCenterPanel2 = default;
			NormalChallengePanel normalChallengePanel = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 3;
					break;
				default:
				{
					ActivityCenterPanel activityCenterPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<ActivityCenterPanel>();
					if (activityCenterPanel == null)
					{
						activityCenterPanel2 = activityCenterPanel;
						num = 0;
					}
					else
					{
						activityCenterPanel2 = activityCenterPanel;
						num = 1;
					}
					break;
				}
				case 5:
					return;
				case 1:
					((ActivityCenterPanel)(activityCenterPanel2)).OnActivityDataChanged((a.ActId));
					goto case 0;
				case 3:
				{
					NormalChallengePanel normalChallengePanel2 = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<NormalChallengePanel>();
					if (normalChallengePanel2 == null)
					{
						normalChallengePanel = normalChallengePanel2;
						num = 5;
					}
					else
					{
						normalChallengePanel = normalChallengePanel2;
						num = 4;
					}
					break;
				}
				case 4:
					((NormalChallengePanel)(normalChallengePanel)).RefreshRedDots();
					return;
				}
			}
		}
	}
}
