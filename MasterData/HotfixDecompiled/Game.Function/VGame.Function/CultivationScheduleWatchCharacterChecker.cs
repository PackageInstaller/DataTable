namespace VGame.Function
{
	[CultivationTeamCheckerBinding(ECultivationTeamPropertyType.ScheduleWatchCharacter)]
	public class CultivationScheduleWatchCharacterChecker : CultivationTeamPropertyChecker<CultivationScheduleWatchCharacterChangeInfo, Evt_CultivationScheduleWatchCharacterChanged>
	{
		public override void CheckAndApply(ZoneCultivatInfoMsg nextTeamInfo, int notifyCmdID)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((ZoneCultivatInfoMsg)(nextTeamInfo)).HasWatchingIpId)
					{
						return;
					}
					break;
				case 1:
				{
					CultivationScheduleComponent cultivationScheduleComponent = ((CultivationCheckerComponent)(((CultivationTeamPropertyChecker<CultivationScheduleWatchCharacterChangeInfo, Evt_CultivationScheduleWatchCharacterChanged>)(this)).Owner)).ScheduleComp();
					cfg.ip_character.IPCharacterEnum iPCharacterEnum = (cfg.ip_character.IPCharacterEnum)((ZoneCultivatInfoMsg)(nextTeamInfo)).WatchingIpId;
					((CultivationTeamPropertyChecker<CultivationScheduleWatchCharacterChangeInfo, Evt_CultivationScheduleWatchCharacterChanged>)(this)).Changed = (((byte)(1))) != 0;
					ChangeInfo = new CultivationScheduleWatchCharacterChangeInfo
					{
						PrevCharacter = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetScheduleWatchingCharacterIP(),
						NextCharacter = iPCharacterEnum
					};
					((CultivationScheduleComponent)(cultivationScheduleComponent)).SetScheduleWatchingCharacterIP((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
					((CultivationScheduleComponent)(cultivationScheduleComponent)).SetSelectingWatchingCharacter((((byte)(0))) != 0);
					return;
				}
				}
				num = 1;
			}
		}
	}
}
