namespace cfg.Coach
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCoachLevel : BeanBase
	{
		[fsSerializeAs("Level")]
		[LubanName("Level")]
		private int __Level;

		[fsSerializeAs("Grade")]
		[LubanName("Grade")]
		private ECoachGrade __Grade;

		[fsSerializeAs("MaxActivateCount")]
		[LubanName("MaxActivateCount")]
		private int __MaxActivateCount;

		[fsSerializeAs("MaxPrivilegePoint")]
		[LubanName("MaxPrivilegePoint")]
		private int __MaxPrivilegePoint;

		[fsSerializeAs("UnlockExtraRewardList")]
		[LubanName("UnlockExtraRewardList")]
		private List<int> __UnlockExtraRewardList;

		[fsSerializeAs("RequiredTeamGrade")]
		[LubanName("RequiredTeamGrade")]
		private cfg.common.EGradeType __RequiredTeamGrade;

		[fsSerializeAs("BattleID")]
		[LubanName("BattleID")]
		private int __BattleID;

		[fsSerializeAs("RankPercent")]
		[LubanName("RankPercent")]
		private int __RankPercent;

		public const int __ID__ = 1320419385;

		public int Level
		{
			get
			{
				return __Level;
			}
			set
			{
				__Level = value;
			}
		}

		public ECoachGrade Grade
		{
			get
			{
				return __Grade;
			}
			set
			{
				__Grade = value;
			}
		}

		public int MaxActivateCount
		{
			get
			{
				return __MaxActivateCount;
			}
			set
			{
				__MaxActivateCount = value;
			}
		}

		public int MaxPrivilegePoint
		{
			get
			{
				return __MaxPrivilegePoint;
			}
			set
			{
				__MaxPrivilegePoint = value;
			}
		}

		public List<int> UnlockExtraRewardList
		{
			get
			{
				return __UnlockExtraRewardList;
			}
			set
			{
				__UnlockExtraRewardList = value;
			}
		}

		public cfg.common.EGradeType RequiredTeamGrade
		{
			get
			{
				return __RequiredTeamGrade;
			}
			set
			{
				__RequiredTeamGrade = value;
			}
		}

		public int BattleID
		{
			get
			{
				return __BattleID;
			}
			set
			{
				__BattleID = value;
			}
		}

		public cfg.DungeonConf.CDungeonConf BattleID_Ref { get; private set; }

		public int RankPercent
		{
			get
			{
				return __RankPercent;
			}
			set
			{
				__RankPercent = value;
			}
		}

		public CCoachLevel(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					((cfg.Coach.CCoachLevel)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Coach.CCoachLevel)(this)).Grade = (cfg.Coach.ECoachGrade)(((ByteBuf)(_buf)).ReadInt());
					((cfg.Coach.CCoachLevel)(this)).MaxActivateCount = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Coach.CCoachLevel)(this)).MaxPrivilegePoint = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Coach.CCoachLevel)(this)).UnlockExtraRewardList = (List<int>)(new List<int>(num3));
					num2 = 0;
					goto IL_010b;
				case 3:
					num = ((num2 < num3) ? 2 : 1);
					break;
				case 2:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Coach.CCoachLevel)(this)).UnlockExtraRewardList.Add(item);
					num2 += 1;
					goto IL_010b;
				}
				case 1:
					{
						((cfg.Coach.CCoachLevel)(this)).RequiredTeamGrade = (cfg.common.EGradeType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.Coach.CCoachLevel)(this)).BattleID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Coach.CCoachLevel)(this)).RankPercent = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_010b:
					num = 3;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Coach.CCoachLevel)(this)).UnlockExtraRewardList.Add(item);
					num2 += 1;
					goto IL_010e;
				}
				default:
					((cfg.Coach.CCoachLevel)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Coach.CCoachLevel)(this)).Grade = (cfg.Coach.ECoachGrade)(((ByteBuf)(_buf)).ReadInt());
					((cfg.Coach.CCoachLevel)(this)).MaxActivateCount = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Coach.CCoachLevel)(this)).MaxPrivilegePoint = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Coach.CCoachLevel)(this)).UnlockExtraRewardList = (List<int>)(new List<int>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_010e;
				case 3:
					num = ((num2 < num3) ? 1 : 0);
					break;
				case 0:
					{
						((cfg.Coach.CCoachLevel)(this)).RequiredTeamGrade = (cfg.common.EGradeType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.Coach.CCoachLevel)(this)).BattleID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Coach.CCoachLevel)(this)).RankPercent = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_010e:
					num = 3;
					break;
				}
			}
		}

		public static CCoachLevel DeserializeCCoachLevel(ByteBuf _buf)
		{
			return new CCoachLevel(_buf);
		}

		public override int GetTypeId()
		{
			return 1320419385;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Coach.CCoachLevel)(this)).BattleID_Ref = (cfg.DungeonConf.CDungeonConf)(((cfg.DungeonConf.TbDungeonConf)(_tables["DungeonConf.TbDungeonConf"] as cfg.DungeonConf.TbDungeonConf)).GetOrDefault((((cfg.Coach.CCoachLevel)(this)).BattleID)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[17];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Level:";
			array[1] = ((cfg.Coach.CCoachLevel)(this)).Level.ToString();
			array[2] = ",Grade:";
			array[3] = ((cfg.Coach.CCoachLevel)(this)).Grade.ToString();
			array[4] = ",MaxActivateCount:";
			array[5] = ((cfg.Coach.CCoachLevel)(this)).MaxActivateCount.ToString();
			array[6] = ",MaxPrivilegePoint:";
			array[7] = ((cfg.Coach.CCoachLevel)(this)).MaxPrivilegePoint.ToString();
			array[8] = ",UnlockExtraRewardList:";
			array[9] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.Coach.CCoachLevel)(this)).UnlockExtraRewardList));
			array[10] = ",RequiredTeamGrade:";
			array[11] = ((cfg.Coach.CCoachLevel)(this)).RequiredTeamGrade.ToString();
			array[12] = ",BattleID:";
			array[13] = ((cfg.Coach.CCoachLevel)(this)).BattleID.ToString();
			array[14] = ",RankPercent:";
			array[0x7FE0CA88 ^ 2145438343] = ((cfg.Coach.CCoachLevel)(this)).RankPercent.ToString();
			array[16] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
