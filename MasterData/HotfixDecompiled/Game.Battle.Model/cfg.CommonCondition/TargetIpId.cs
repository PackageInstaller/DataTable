namespace cfg.CommonCondition
{
	[Serializable]
	[Name("限定角色", 0)]
	public sealed class TargetIpId : CultivationStatusConditionBase
	{
		[fsSerializeAs("IpIdList")]
		[LubanName("IpIdList")]
		private List<cfg.ip_character.IPCharacterEnum> __IpIdList;

		public const int __ID__ = 567792465;

		public List<cfg.ip_character.IPCharacterEnum> IpIdList
		{
			get
			{
				return __IpIdList;
			}
			set
			{
				__IpIdList = value;
			}
		}

		public TargetIpId(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1664_default;
			__obf_state_1664_0:
				{
					cfg.ip_character.IPCharacterEnum item = (cfg.ip_character.IPCharacterEnum)((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonCondition.TargetIpId)(this)).IpIdList.Add(item);
					num3 += 1;
					goto IL_0057;
				}
			__obf_state_1664_1:
				if (num3 < num2)
				{
					goto __obf_state_1664_0;
				}
				return;
			__obf_state_1664_default:
				{
					base..ctor(_buf);
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonCondition.TargetIpId)(this)).IpIdList = (List<cfg.ip_character.IPCharacterEnum>)(new List<cfg.ip_character.IPCharacterEnum>(num2));
					num3 = 0;
					goto IL_0057;
				}
			IL_0057:
				goto __obf_state_1664_1;


		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1665_default;
			__obf_state_1665_default:
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.CommonCondition.TargetIpId)(this)).IpIdList = (List<cfg.ip_character.IPCharacterEnum>)(new List<cfg.ip_character.IPCharacterEnum>(num3));
				num2 = 0;
				goto IL_001a;
			__obf_state_1665_2:
				{
					cfg.ip_character.IPCharacterEnum item = (cfg.ip_character.IPCharacterEnum)((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonCondition.TargetIpId)(this)).IpIdList.Add(item);
					num2 += 1;
					goto IL_001a;
				}
			__obf_state_1665_0:
				{
					if (num2 < num3)
					{
						goto __obf_state_1665_2;
					}
					return;
				}
			IL_001a:
				goto __obf_state_1665_0;


		}

		public static TargetIpId DeserializeTargetIpId(ByteBuf _buf)
		{
			return new TargetIpId(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((1930336315), (-1885465117));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ IpIdList:" + StringUtil.CollectionToString((IEnumerable<cfg.ip_character.IPCharacterEnum>)(((cfg.CommonCondition.TargetIpId)(this)).IpIdList)) + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
