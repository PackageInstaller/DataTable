namespace VGame.Function
{
	[CultivationTeamCheckerBinding(ECultivationTeamPropertyType.NightHealingCharacter)]
	public class CultivationNightHealingCharacterChecker : CultivationTeamPropertyChecker<CultivationNightHealingCharacterChangeInfo, Evt_CultivationNightHealingCharacterChanged>
	{
		public override void CheckAndApply(ZoneCultivatInfoMsg nextTeamInfo, int notifyCmdID)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((ZoneCultivatInfoMsg)(nextTeamInfo)).HasNightHealingIpId)
					{
						return;
					}
					break;
				case 1:
				{
					CultivationScheduleComponent cultivationScheduleComponent = ((CultivationCheckerComponent)(((CultivationTeamPropertyChecker<CultivationNightHealingCharacterChangeInfo, Evt_CultivationNightHealingCharacterChanged>)(this)).Owner)).ScheduleComp();
					cfg.ip_character.IPCharacterEnum iPCharacterEnum = (cfg.ip_character.IPCharacterEnum)((ZoneCultivatInfoMsg)(nextTeamInfo)).NightHealingIpId;
					((CultivationTeamPropertyChecker<CultivationNightHealingCharacterChangeInfo, Evt_CultivationNightHealingCharacterChanged>)(this)).Changed = (((byte)(1))) != 0;
					ChangeInfo = new CultivationNightHealingCharacterChangeInfo
					{
						PrevCharacter = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetNightHealingCharacterIP(),
						NextCharacter = iPCharacterEnum
					};
					((CultivationScheduleComponent)(cultivationScheduleComponent)).SetNightHealingCharacterIP((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
					return;
				}
				}
				num = 1;
			}
		}
	}
}
