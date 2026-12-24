namespace cfg.LogicCondition
{
	[Serializable]
	[Name("判断最近一场的比赛结果", 0)]
	public sealed class ConditionBattleLastBattleResult : ConditionBase
	{
		[fsSerializeAs("BattleOriginType")]
		[LubanName("BattleOriginType")]
		private int __BattleOriginType;

		[fsSerializeAs("BattleResultList")]
		[LubanName("BattleResultList")]
		private List<int> __BattleResultList;

		public const int __ID__ = 435292653;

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
			int num = 2;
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
					num = 0;
					continue;
				case 0:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.LogicCondition.ConditionBattleLastBattleResult)(this)).BattleResultList.Add(item);
					num3 += 1;
					break;
				}
				default:
					base..ctor(_buf);
					((cfg.LogicCondition.ConditionBattleLastBattleResult)(this)).BattleOriginType = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.LogicCondition.ConditionBattleLastBattleResult)(this)).BattleResultList = (List<int>)(new List<int>(num2));
					num3 = 0;
					break;
				}
				num = 1;
			}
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
				case 1:
					if (num3 >= num2)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.LogicCondition.ConditionBattleLastBattleResult)(this)).BattleResultList.Add(item);
					num3 = ExprUtility.Add((num3), (1));
					break;
				}
				default:
					((cfg.LogicCondition.ConditionBattleLastBattleResult)(this)).BattleOriginType = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.LogicCondition.ConditionBattleLastBattleResult)(this)).BattleResultList = (List<int>)(new List<int>(num2));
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
			return 435292653;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.LogicCondition.ConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.LogicCondition.ConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ BattleOriginType:";
			array[1] = ((cfg.LogicCondition.ConditionBattleLastBattleResult)(this)).BattleOriginType.ToString();
			array[2] = ",BattleResultList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.LogicCondition.ConditionBattleLastBattleResult)(this)).BattleResultList));
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
