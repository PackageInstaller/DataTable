namespace VGame.Function
{
	[CultivationCharacterCheckerBinding(ECultivationCharacterPropertyType.RelationToPlayer)]
	public class CultivationCharacterRelationToPlayerChecker : CultivationCharacterPropertyChecker<CultivationCharacterRelationToPlayerChangeInfo, Evt_CultivationCharacterRelationToPlayerChanged>
	{
		public unsafe override void CheckAndApply(CultivationCharacterData prevCharacter, ZoneCultivateNotifyCharacterInfoDetailInfo nextCharacter)
		{
						goto __obf_state_40_default;
			__obf_state_40_default:
				if (!((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).HasLikeToOwner)
				{
					return;
				}
				goto __obf_state_40_0;
			__obf_state_40_0:
				if (prevCharacter.RelationToPlayer != ((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).LikeToOwner)
				{
					goto __obf_state_40_1;
				}
				return;
			__obf_state_40_1:
				{
					List<CultivationCharacterRelationToPlayerChangeInfo> changeInfos = ChangeInfos;
					CultivationCharacterRelationToPlayerChangeInfo item = default;
					((CultivationCharacterRelationToPlayerChangeInfo*)((nint)(&item)))->CharacterIP = (cfg.ip_character.IPCharacterEnum)((int)prevCharacter.IP);
					((CultivationCharacterRelationToPlayerChangeInfo*)((nint)(&item)))->StoryCharacterID = (prevCharacter.StoryCharacterID);
					((CultivationCharacterRelationToPlayerChangeInfo*)((nint)(&item)))->Position = (prevCharacter.Position);
					item.PrevRelation = prevCharacter.RelationToPlayer;
					item.NextRelation = ((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).LikeToOwner;
					changeInfos.Add(item);
					Log.Info((string)(ZString.Format((string)("[CultivationCharacterRelationToPlayerChecker] 角色IP：{0} 对主角的好感度变化 {1}->{2}"), (cfg.ip_character.IPCharacterEnum)((int)prevCharacter.IP), (prevCharacter.RelationToPlayer), (((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).LikeToOwner))));
					prevCharacter.RelationToPlayer = ((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).LikeToOwner;
					return;
				}


		}
	}
}
