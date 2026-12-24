namespace VGame.Function
{
	[CultivationCharacterCheckerBinding(ECultivationCharacterPropertyType.Speciality)]
	public class CultivationCharacterSpecialityChecker : CultivationCharacterPropertyChecker<CultivationCharacterSpecialityChangeInfo, Evt_CultivationCharacterSpecialitiesChanged>
	{
		public unsafe override void CheckAndApply(CultivationCharacterData prevCharacter, ZoneCultivateNotifyCharacterInfoDetailInfo nextCharacter)
		{
						goto __obf_state_39_default;
			__obf_state_39_2:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).SpecialList != null)
				{
					goto __obf_state_39_1;
				}
				return;
			__obf_state_39_default:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).HasSpecial)
				{
					goto __obf_state_39_2;
				}
				return;
			__obf_state_39_1:
				{
					Dictionary<int, int> dictionary = ServerDataConverter.ToMap((IEnumerable<IntKV>)(((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).SpecialList));
					List<CultivationCharacterSpecialityChangeInfo> changeInfos = ChangeInfos;
					CultivationCharacterSpecialityChangeInfo item = default;
					((CultivationCharacterSpecialityChangeInfo*)((nint)(&item)))->CharacterIP = (cfg.ip_character.IPCharacterEnum)((int)prevCharacter.IP);
					((CultivationCharacterSpecialityChangeInfo*)((nint)(&item)))->StoryCharacterID = (prevCharacter.StoryCharacterID);
					((CultivationCharacterSpecialityChangeInfo*)((nint)(&item)))->Position = (prevCharacter.Position);
					item.PrevSpecialities = prevCharacter.Specialities;
					item.NextSpecialities = dictionary;
					changeInfos.Add(item);
					prevCharacter.Specialities = dictionary;
					return;
				}


		}
	}
}
