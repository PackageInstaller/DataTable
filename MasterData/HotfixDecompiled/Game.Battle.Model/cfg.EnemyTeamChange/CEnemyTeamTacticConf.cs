namespace cfg.EnemyTeamChange
{
	[Serializable]
	public sealed class CEnemyTeamTacticConf : BeanBase
	{
		[fsSerializeAs("tacticCondition")]
		[LubanName("tacticCondition")]
		private List<int> __tacticCondition;

		[fsSerializeAs("tacticWeight")]
		[LubanName("tacticWeight")]
		private List<int> __tacticWeight;

		public const int __ID__ = -856404617;

		public List<int> TacticCondition
		{
			get
			{
				return __tacticCondition;
			}
			set
			{
				__tacticCondition = value;
			}
		}

		public List<int> TacticWeight
		{
			get
			{
				return __tacticWeight;
			}
			set
			{
				__tacticWeight = value;
			}
		}

		public CEnemyTeamTacticConf(ByteBuf _buf)
		{
			int num = 1;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((CEnemyTeamTacticConf)(this)).TacticCondition.Add(item);
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0110;
				}
				case 0:
					if (num3 >= num2)
					{
						return;
					}
					num = 2;
					break;
				case 2:
				{
					int item2 = ((ByteBuf)(_buf)).ReadInt();
					((CEnemyTeamTacticConf)(this)).TacticWeight.Add(item2);
					num3 += 1;
					goto IL_0104;
				}
				default:
					base..ctor();
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CEnemyTeamTacticConf)(this)).TacticCondition = (List<int>)(new List<int>(num5));
					num4 = 0;
					goto IL_0110;
				case 3:
					num = ((num4 < num5) ? 5 : 4);
					break;
				case 4:
					{
						num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
						((CEnemyTeamTacticConf)(this)).TacticWeight = (List<int>)(new List<int>(num2));
						num3 = 0;
						goto IL_0104;
					}
					IL_0110:
					num = 3;
					break;
					IL_0104:
					num = 0;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num5 = default;
			int num4 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					int item2 = ((ByteBuf)(_buf)).ReadInt();
					((CEnemyTeamTacticConf)(this)).TacticWeight.Add(item2);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0028;
				}
				default:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CEnemyTeamTacticConf)(this)).TacticCondition = (List<int>)(new List<int>(num5));
					num4 = 0;
					goto IL_00d7;
				case 3:
					num = ((num4 < num5) ? 0 : 5);
					break;
				case 2:
					if (num3 >= num2)
					{
						return;
					}
					num = 4;
					break;
				case 0:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((CEnemyTeamTacticConf)(this)).TacticCondition.Add(item);
					num4 = ExprUtility.Add((num4), (1));
					goto IL_00d7;
				}
				case 5:
					{
						num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
						((CEnemyTeamTacticConf)(this)).TacticWeight = (List<int>)(new List<int>(num2));
						num3 = 0;
						goto IL_0028;
					}
					IL_00d7:
					num = 3;
					break;
					IL_0028:
					num = 2;
					break;
				}
			}
		}

		public static CEnemyTeamTacticConf DeserializeCEnemyTeamTacticConf(ByteBuf _buf)
		{
			return new CEnemyTeamTacticConf(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((-552907440), (335478823));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ TacticCondition:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = StringUtil.CollectionToString((IEnumerable<int>)(((CEnemyTeamTacticConf)(this)).TacticCondition));
			array[2] = ",TacticWeight:";
			array[3] = StringUtil.CollectionToString((IEnumerable<int>)(((CEnemyTeamTacticConf)(this)).TacticWeight));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
