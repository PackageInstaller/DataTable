namespace cfg.EnemyTeamChange
{
	[Serializable]
	public sealed class CEnemyTeamRoundConf : BeanBase
	{
		[fsSerializeAs("round")]
		[LubanName("round")]
		private int __round;

		[fsSerializeAs("condition")]
		[LubanName("condition")]
		private List<int> __condition;

		[fsSerializeAs("weight")]
		[LubanName("weight")]
		private List<int> __weight;

		[fsSerializeAs("conditionCount")]
		[LubanName("conditionCount")]
		private int __conditionCount;

		public const int __ID__ = -1659134601;

		public int Round
		{
			get
			{
				return __round;
			}
			set
			{
				__round = value;
			}
		}

		public List<int> Condition
		{
			get
			{
				return __condition;
			}
			set
			{
				__condition = value;
			}
		}

		public List<int> Weight
		{
			get
			{
				return __weight;
			}
			set
			{
				__weight = value;
			}
		}

		public int ConditionCount
		{
			get
			{
				return __conditionCount;
			}
			set
			{
				__conditionCount = value;
			}
		}

		public CEnemyTeamRoundConf(ByteBuf _buf)
		{
			int num = 4;
			int num5 = default;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					((CEnemyTeamRoundConf)(this)).Round = (((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CEnemyTeamRoundConf)(this)).Condition = (List<int>)(new List<int>(num5));
					num4 = 0;
					goto IL_0035;
				case 1:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((CEnemyTeamRoundConf)(this)).Condition.Add(item);
					num4 += 1;
					goto IL_0035;
				}
				case 0:
				{
					int item2 = ((ByteBuf)(_buf)).ReadInt();
					((CEnemyTeamRoundConf)(this)).Weight.Add(item2);
					num3 += 1;
					goto IL_002c;
				}
				case 3:
					num = ((num3 >= num2) ? 2 : 0);
					break;
				case 5:
					num = ((num4 >= num5) ? 6 : 1);
					break;
				case 6:
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CEnemyTeamRoundConf)(this)).Weight = (List<int>)(new List<int>(num2));
					num3 = 0;
					goto IL_002c;
				case 2:
					{
						((CEnemyTeamRoundConf)(this)).ConditionCount = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_002c:
					num = 3;
					break;
					IL_0035:
					num = 5;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 5;
			int num4 = default;
			int num5 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((CEnemyTeamRoundConf)(this)).Condition.Add(item);
					num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0098;
				}
				case 3:
					num = ((num4 < num5) ? 4 : 6);
					break;
				case 6:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CEnemyTeamRoundConf)(this)).Weight = (List<int>)(new List<int>(num3));
					num2 = 0;
					goto IL_002f;
				case 2:
				{
					int item2 = ((ByteBuf)(_buf)).ReadInt();
					((CEnemyTeamRoundConf)(this)).Weight.Add(item2);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_002f;
				}
				default:
					((CEnemyTeamRoundConf)(this)).Round = (((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CEnemyTeamRoundConf)(this)).Condition = (List<int>)(new List<int>(num5));
					num4 = 0;
					goto IL_0098;
				case 0:
					num = ((num2 < num3) ? 2 : 1);
					break;
				case 1:
					{
						((CEnemyTeamRoundConf)(this)).ConditionCount = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0098:
					num = 3;
					break;
					IL_002f:
					num = 0;
					break;
				}
			}
		}

		public static CEnemyTeamRoundConf DeserializeCEnemyTeamRoundConf(ByteBuf _buf)
		{
			return new CEnemyTeamRoundConf(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((-766198448), (1330585639));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Round:";
			array[1] = ((CEnemyTeamRoundConf)(this)).Round.ToString();
			array[2] = ",Condition:";
			array[3] = StringUtil.CollectionToString((IEnumerable<int>)(((CEnemyTeamRoundConf)(this)).Condition));
			array[4] = ",Weight:";
			array[5] = StringUtil.CollectionToString((IEnumerable<int>)(((CEnemyTeamRoundConf)(this)).Weight));
			array[6] = ",ConditionCount:";
			array[7] = ((CEnemyTeamRoundConf)(this)).ConditionCount.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
