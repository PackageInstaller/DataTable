namespace VGame.Function
{
	[CultivationTeamCheckerBinding(ECultivationTeamPropertyType.Points)]
	public class CultivationPointsChecker : CultivationTeamPropertyChecker<CultivationPointsChangeInfo, Evt_CultivationPointsChanged>
	{
		public override void CheckAndApply(ZoneCultivatInfoMsg nextTeamInfo, int notifyCmdID)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((ZoneCultivatInfoMsg)(nextTeamInfo)).HasPoints)
					{
						return;
					}
					break;
				case 1:
				{
					CultivationComponent cultivationComponent = ((CultivationCheckerComponent)(((CultivationTeamPropertyChecker<CultivationPointsChangeInfo, Evt_CultivationPointsChanged>)(this)).Owner)).CultivationComp();
					((CultivationTeamPropertyChecker<CultivationPointsChangeInfo, Evt_CultivationPointsChanged>)(this)).Changed = (((byte)(1))) != 0;
					ChangeInfo = new CultivationPointsChangeInfo
					{
						PrevPoints = ((CultivationComponent)(cultivationComponent)).GetPoints(),
						NextPoints = ((ZoneCultivatInfoMsg)(nextTeamInfo)).Points
					};
					((CultivationComponent)(cultivationComponent)).SetPoints((((ZoneCultivatInfoMsg)(nextTeamInfo)).Points));
					return;
				}
				}
				num = 1;
			}
		}
	}
}
