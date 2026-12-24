namespace VGame.Function
{
	[CultivationCharacterCheckerBinding(ECultivationCharacterPropertyType.Leader)]
	public class CultivationCharacterLeaderChecker : CultivationCharacterPropertyChecker<CultivationCharacterLeaderChangeInfo, Evt_CultivationCharacterLeaderChanged>
	{
		public unsafe override void CheckAndApply(CultivationCharacterData prevCharacter, ZoneCultivateNotifyCharacterInfoDetailInfo nextCharacter)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).HasIsLeader)
					{
						return;
					}
					break;
				case 0:
				{
					bool flag = (uint)((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).IsLeader > (uint)(0);
					List<CultivationCharacterLeaderChangeInfo> changeInfos = ChangeInfos;
					CultivationCharacterLeaderChangeInfo item = default;
					((CultivationCharacterLeaderChangeInfo*)((nint)(&item)))->CharacterIP = (cfg.ip_character.IPCharacterEnum)((int)prevCharacter.IP);
					((CultivationCharacterLeaderChangeInfo*)((nint)(&item)))->StoryCharacterID = (prevCharacter.StoryCharacterID);
					((CultivationCharacterLeaderChangeInfo*)((nint)(&item)))->Position = (prevCharacter.Position);
					item.PrevLeaderFlag = prevCharacter.IsLeader;
					item.NextLeaderFlag = flag;
					changeInfos.Add(item);
					prevCharacter.IsLeader = flag;
					return;
				}
				}
				num = 0;
			}
		}
	}
}
