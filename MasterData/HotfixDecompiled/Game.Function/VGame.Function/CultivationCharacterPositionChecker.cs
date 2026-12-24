namespace VGame.Function
{
	[CultivationCharacterCheckerBinding(ECultivationCharacterPropertyType.Position)]
	public class CultivationCharacterPositionChecker : CultivationCharacterPropertyChecker<CultivationCharacterPositionChangeInfo, Evt_CultivationCharacterPositionChanged>
	{
		public unsafe override void CheckAndApply(CultivationCharacterData prevCharacter, ZoneCultivateNotifyCharacterInfoDetailInfo nextCharacter)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).HasPos)
					{
						return;
					}
					break;
				case 0:
				{
					List<CultivationCharacterPositionChangeInfo> changeInfos = ChangeInfos;
					CultivationCharacterPositionChangeInfo item = default;
					((CultivationCharacterPositionChangeInfo*)((nint)(&item)))->CharacterIP = (cfg.ip_character.IPCharacterEnum)((int)prevCharacter.IP);
					((CultivationCharacterPositionChangeInfo*)((nint)(&item)))->StoryCharacterID = (prevCharacter.StoryCharacterID);
					((CultivationCharacterPositionChangeInfo*)((nint)(&item)))->Position = (prevCharacter.Position);
					item.PrevPosition = prevCharacter.Position;
					item.NextPosition = ((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).Pos;
					changeInfos.Add(item);
					prevCharacter.Position = ((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).Pos;
					return;
				}
				}
				num = 0;
			}
		}
	}
}
