namespace cfg.CommonCondition
{
	[Serializable]
	[Name("日程阶段黑名单", 0)]
	public sealed class NotInStage : CultivationStatusConditionBase
	{
		[fsSerializeAs("StageList")]
		[LubanName("StageList")]
		private List<cfg.Cultivation.EScheduleStageType> __StageList;

		public const int __ID__ = 776115204;

		public List<cfg.Cultivation.EScheduleStageType> StageList
		{
			get
			{
				return __StageList;
			}
			set
			{
				__StageList = value;
			}
		}

		public NotInStage(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1661_default;
			__obf_state_1661_2:
				{
					cfg.Cultivation.EScheduleStageType item = (cfg.Cultivation.EScheduleStageType)((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonCondition.NotInStage)(this)).StageList.Add(item);
					num3 += 1;
					goto IL_0022;
				}
			__obf_state_1661_1:
				if (num3 >= num2)
				{
					return;
				}
				goto __obf_state_1661_2;
			__obf_state_1661_default:
				{
					base..ctor(_buf);
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonCondition.NotInStage)(this)).StageList = (List<cfg.Cultivation.EScheduleStageType>)(new List<cfg.Cultivation.EScheduleStageType>(num2));
					num3 = 0;
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1661_1;


		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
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
					num = 1;
					continue;
				case 1:
				{
					cfg.Cultivation.EScheduleStageType item = (cfg.Cultivation.EScheduleStageType)((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonCondition.NotInStage)(this)).StageList.Add(item);
					num3 = ExprUtility.Add((num3), (1));
					break;
				}
				default:
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonCondition.NotInStage)(this)).StageList = (List<cfg.Cultivation.EScheduleStageType>)(new List<cfg.Cultivation.EScheduleStageType>(num2));
					num3 = 0;
					break;
				}
				num = 0;
			}
		}

		public static NotInStage DeserializeNotInStage(ByteBuf _buf)
		{
			return new NotInStage(_buf);
		}

		public override int GetTypeId()
		{
			return 776115204;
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
			return "{ StageList:" + StringUtil.CollectionToString((IEnumerable<cfg.Cultivation.EScheduleStageType>)(((cfg.CommonCondition.NotInStage)(this)).StageList)) + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
