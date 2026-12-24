namespace VGame.YIUI
{
	public static class CultivationTipsHelper
	{
		public static bool TryStashStageTips(Scene clientScene, System.Action tipsAction, int cmdId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				default:
					num = ((cmdId == 51388424) ? 3 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 3:
					num = ((((CultivationComponent)(((Entity)(clientScene)).CultivationComp())).GetSwitchingTargetStage() == (cfg.Cultivation.EScheduleStageType)-1) ? 4 : 2);
					break;
				case 2:
					((DelayedNotificationComponent)(((Entity)(clientScene)).DelayedNotificationComp())).Register((IDelayedNotificationData)(new CommonActionNotification(tipsAction, (ENotificationScopeType)8, (ENotificationCategoryType)910, (ENotificationBlockType)(1), 0)));
					return (byte)(1) != 0;
				}
			}
		}
	}
}
