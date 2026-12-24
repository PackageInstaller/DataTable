namespace cfg.CommonCondition
{
	[Serializable]
	[Name("判断最近一场的比赛结果", 0)]
	public sealed class ConditionBattleLastBattleResult : CultivationStatusConditionBase
	{
		[fsSerializeAs("BattleOriginType")]
		[LubanName("BattleOriginType")]
		private int __BattleOriginType;

		[fsSerializeAs("BattleResultList")]
		[LubanName("BattleResultList")]
		private List<int> __BattleResultList;

		public const int __ID__ = 1097678272;

		public int BattleOriginType
		{
			get
			{
				return __BattleOriginType;
			}
			set
			{
				__BattleOriginType = value;
			}
		}

		public List<int> BattleResultList
		{
			get
			{
				return __BattleResultList;
			}
			set
			{
				__BattleResultList = value;
			}
		}

		public ConditionBattleLastBattleResult(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1659_default;
			__obf_state_1659_default:
				base..ctor(_buf);
				((cfg.CommonCondition.ConditionBattleLastBattleResult)(this)).BattleOriginType = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.CommonCondition.ConditionBattleLastBattleResult)(this)).BattleResultList = (List<int>)(new List<int>(num3));
				num2 = 0;
				goto IL_0022;
			__obf_state_1659_1:
				if (num2 >= num3)
				{
					return;
				}
				goto __obf_state_1659_2;
			__obf_state_1659_2:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonCondition.ConditionBattleLastBattleResult)(this)).BattleResultList.Add(item);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1659_1;


		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num3 >= num2)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonCondition.ConditionBattleLastBattleResult)(this)).BattleResultList.Add(item);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				default:
					((cfg.CommonCondition.ConditionBattleLastBattleResult)(this)).BattleOriginType = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonCondition.ConditionBattleLastBattleResult)(this)).BattleResultList = (List<int>)(new List<int>(num2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					break;
				}
				num = 1;
			}
		}

		public static ConditionBattleLastBattleResult DeserializeConditionBattleLastBattleResult(ByteBuf _buf)
		{
			return new ConditionBattleLastBattleResult(_buf);
		}

		public override int GetTypeId()
		{
			return 1097678272;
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
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ BattleOriginType:";
			array[1] = ((cfg.CommonCondition.ConditionBattleLastBattleResult)(this)).BattleOriginType.ToString();
			array[2] = ",BattleResultList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.CommonCondition.ConditionBattleLastBattleResult)(this)).BattleResultList));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
