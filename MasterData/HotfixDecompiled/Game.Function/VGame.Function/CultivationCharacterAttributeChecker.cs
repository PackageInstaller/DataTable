namespace VGame.Function
{
	[CultivationCharacterCheckerBinding(ECultivationCharacterPropertyType.Attribute)]
	public class CultivationCharacterAttributeChecker : CultivationCharacterPropertyChecker<CultivationCharacterAttributeChangeInfo, Evt_CultivationCharacterAttributesChanged>
	{
		public unsafe override void CheckAndApply(CultivationCharacterData prevCharacter, ZoneCultivateNotifyCharacterInfoDetailInfo nextCharacter)
		{
						goto __obf_state_38_default;
			__obf_state_38_2:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).AttrList == null)
				{
					return;
				}
				goto __obf_state_38_0;
			__obf_state_38_default:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).HasAttr)
				{
					goto __obf_state_38_2;
				}
				return;
			__obf_state_38_0:
				{
					Dictionary<int, int> dictionary = ServerDataConverter.ToMap((IEnumerable<IntKV>)(((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).AttrList));
					List<CultivationCharacterAttributeChangeInfo> changeInfos = ChangeInfos;
					CultivationCharacterAttributeChangeInfo item = default;
					((CultivationCharacterAttributeChangeInfo*)((nint)(&item)))->CharacterIP = (cfg.ip_character.IPCharacterEnum)((int)prevCharacter.IP);
					((CultivationCharacterAttributeChangeInfo*)((nint)(&item)))->StoryCharacterID = (prevCharacter.StoryCharacterID);
					((CultivationCharacterAttributeChangeInfo*)((nint)(&item)))->Position = (prevCharacter.Position);
					item.PrevAttributes = prevCharacter.Attributes;
					item.NextAttributes = dictionary;
					changeInfos.Add(item);
					prevCharacter.Attributes = dictionary;
					return;
				}


		}
	}
}
