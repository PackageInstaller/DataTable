namespace VGame.Function
{
	[CultivationTeamCheckerBinding(ECultivationTeamPropertyType.LiveGuestCharacter)]
	public class CultivationLiveGuestCharacterChecker : CultivationTeamPropertyChecker<CultivationLiveGuestCharacterChangeInfo, Evt_CultivationLiveGuestCharacterChanged>
	{
		public override void CheckAndApply(ZoneCultivatInfoMsg nextTeamInfo, int notifyCmdID)
		{
			CultivationScheduleComponent cultivationScheduleComponent = default;
			cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
			cfg.ip_character.IPCharacterEnum iPCharacterEnum2 = default;
						goto __obf_state_43_default;
			__obf_state_43_default:
				if (!((ZoneCultivatInfoMsg)(nextTeamInfo)).HasGuestIpId)
				{
					return;
				}
				goto __obf_state_43_0;
			__obf_state_43_0:
				cultivationScheduleComponent = ((CultivationCheckerComponent)(((CultivationTeamPropertyChecker<CultivationLiveGuestCharacterChangeInfo, Evt_CultivationLiveGuestCharacterChanged>)(this)).Owner)).ScheduleComp();
				iPCharacterEnum = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetLiveGuestCharacterIP();
				iPCharacterEnum2 = (cfg.ip_character.IPCharacterEnum)((ZoneCultivatInfoMsg)(nextTeamInfo)).GuestIpId;
				if (iPCharacterEnum == iPCharacterEnum2)
				{
					return;
				}
				goto __obf_state_43_2;
			__obf_state_43_2:
				((CultivationTeamPropertyChecker<CultivationLiveGuestCharacterChangeInfo, Evt_CultivationLiveGuestCharacterChanged>)(this)).Changed = (((byte)(1))) != 0;
				ChangeInfo = new CultivationLiveGuestCharacterChangeInfo
				{
					PrevCharacter = iPCharacterEnum,
					NextCharacter = iPCharacterEnum2
				};
				((CultivationScheduleComponent)(cultivationScheduleComponent)).SetLiveGuestCharacterIP((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum2));
				return;


		}
	}
}
