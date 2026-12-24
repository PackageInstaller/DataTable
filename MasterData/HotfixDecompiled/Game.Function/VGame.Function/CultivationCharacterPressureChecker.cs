namespace VGame.Function
{
	[CultivationCharacterCheckerBinding(ECultivationCharacterPropertyType.Pressure)]
	public class CultivationCharacterPressureChecker : CultivationCharacterPropertyChecker<CultivationCharacterPressureChangeInfo, Evt_CultivationCharacterPressureChanged>
	{
		public unsafe override void CheckAndApply(CultivationCharacterData prevCharacter, ZoneCultivateNotifyCharacterInfoDetailInfo nextCharacter)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).HasPressure)
					{
						return;
					}
					break;
				case 0:
				{
					List<CultivationCharacterPressureChangeInfo> changeInfos = ChangeInfos;
					CultivationCharacterPressureChangeInfo item = default;
					((CultivationCharacterPressureChangeInfo*)((nint)(&item)))->CharacterIP = (cfg.ip_character.IPCharacterEnum)((int)prevCharacter.IP);
					((CultivationCharacterPressureChangeInfo*)((nint)(&item)))->StoryCharacterID = (prevCharacter.StoryCharacterID);
					((CultivationCharacterPressureChangeInfo*)((nint)(&item)))->Position = (prevCharacter.Position);
					item.PrevPressure = prevCharacter.Pressure;
					item.NextPressure = ((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).Pressure;
					changeInfos.Add(item);
					prevCharacter.Pressure = ((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).Pressure;
					return;
				}
				}
				num = 0;
			}
		}
	}
}
