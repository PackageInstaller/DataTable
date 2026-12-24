namespace VGame.Function
{
	[CultivationTeamCheckerBinding(ECultivationTeamPropertyType.Fans)]
	public class CultivationFansChecker : CultivationTeamPropertyChecker<CultivationFansChangeInfo, Evt_CultivationFansChanged>
	{
		public override void CheckAndApply(ZoneCultivatInfoMsg nextTeamInfo, int notifyCmdID)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((ZoneCultivatInfoMsg)(nextTeamInfo)).HasFans)
					{
						return;
					}
					break;
				case 0:
				{
					CultivationComponent cultivationComponent = ((CultivationCheckerComponent)(((CultivationTeamPropertyChecker<CultivationFansChangeInfo, Evt_CultivationFansChanged>)(this)).Owner)).CultivationComp();
					((CultivationTeamPropertyChecker<CultivationFansChangeInfo, Evt_CultivationFansChanged>)(this)).Changed = (((byte)(1))) != 0;
					ChangeInfo = new CultivationFansChangeInfo
					{
						PrevFans = ((CultivationComponent)(cultivationComponent)).GetFans(),
						NextFans = ((ZoneCultivatInfoMsg)(nextTeamInfo)).Fans
					};
					((CultivationComponent)(cultivationComponent)).SetFans((((ZoneCultivatInfoMsg)(nextTeamInfo)).Fans));
					return;
				}
				}
				num = 0;
			}
		}
	}
}
