namespace cfg.CommonCondition
{
	[Serializable]
	[Name("新增指定标签状态", 0)]
	public sealed class HasStatusByTag : CultivationStatusConditionBase
	{
		[fsSerializeAs("TagList")]
		[LubanName("TagList")]
		private List<cfg.Cultivation.StatusTagType> __TagList;

		public const int __ID__ = -534133131;

		public List<cfg.Cultivation.StatusTagType> TagList
		{
			get
			{
				return __TagList;
			}
			set
			{
				__TagList = value;
			}
		}

		public HasStatusByTag(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1660_default;
			__obf_state_1660_0:
				if (num2 < num3)
				{
					goto __obf_state_1660_2;
				}
				return;
			__obf_state_1660_default:
				base..ctor(_buf);
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.CommonCondition.HasStatusByTag)(this)).TagList = (List<cfg.Cultivation.StatusTagType>)(new List<cfg.Cultivation.StatusTagType>(num3));
				num2 = 0;
				goto IL_001a;
			__obf_state_1660_2:
				{
					cfg.Cultivation.StatusTagType item = (cfg.Cultivation.StatusTagType)((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonCondition.HasStatusByTag)(this)).TagList.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1660_0;


		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num3 >= num2)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
				{
					cfg.Cultivation.StatusTagType item = (cfg.Cultivation.StatusTagType)((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonCondition.HasStatusByTag)(this)).TagList.Add(item);
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				}
				default:
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonCondition.HasStatusByTag)(this)).TagList = (List<cfg.Cultivation.StatusTagType>)(new List<cfg.Cultivation.StatusTagType>(num2));
					num3 = 0;
					break;
				}
				num = 0;
			}
		}

		public static HasStatusByTag DeserializeHasStatusByTag(ByteBuf _buf)
		{
			return new HasStatusByTag(_buf);
		}

		public override int GetTypeId()
		{
			return -534133131;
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
			return "{ TagList:" + StringUtil.CollectionToString((IEnumerable<cfg.Cultivation.StatusTagType>)(((cfg.CommonCondition.HasStatusByTag)(this)).TagList)) + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
