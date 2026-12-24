namespace cfg.action
{
	[Serializable]
	[Name("", 0)]
	public sealed class CBonusScene : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("Name")]
		[LubanName("Name")]
		private string __Name;

		[fsSerializeAs("selfTeam")]
		[LubanName("selfTeam")]
		private int[] __selfTeam;

		[fsSerializeAs("selfTeamCheckType")]
		[LubanName("selfTeamCheckType")]
		private CheckTeamType __selfTeamCheckType;

		[fsSerializeAs("enemyTeam")]
		[LubanName("enemyTeam")]
		private int[] __enemyTeam;

		[fsSerializeAs("enemyTeamCheckType")]
		[LubanName("enemyTeamCheckType")]
		private CheckTeamType __enemyTeamCheckType;

		[fsSerializeAs("bCheckBattleID")]
		[LubanName("bCheckBattleID")]
		private bool __bCheckBattleID;

		[fsSerializeAs("BattleIDList")]
		[LubanName("BattleIDList")]
		private int[] __BattleIDList;

		[fsSerializeAs("skillID")]
		[LubanName("skillID")]
		private int __skillID;

		[fsSerializeAs("bPreBattle")]
		[LubanName("bPreBattle")]
		private bool __bPreBattle;

		[fsSerializeAs("RandWeight")]
		[LubanName("RandWeight")]
		private FP __RandWeight;

		public const int __ID__ = 1625259160;

		public int Id
		{
			get
			{
				return __id;
			}
			set
			{
				__id = value;
			}
		}

		public string Name
		{
			get
			{
				return __Name;
			}
			set
			{
				__Name = value;
			}
		}

		public int[] SelfTeam
		{
			get
			{
				return __selfTeam;
			}
			set
			{
				__selfTeam = value;
			}
		}

		public CheckTeamType SelfTeamCheckType
		{
			get
			{
				return __selfTeamCheckType;
			}
			set
			{
				__selfTeamCheckType = value;
			}
		}

		public int[] EnemyTeam
		{
			get
			{
				return __enemyTeam;
			}
			set
			{
				__enemyTeam = value;
			}
		}

		public CheckTeamType EnemyTeamCheckType
		{
			get
			{
				return __enemyTeamCheckType;
			}
			set
			{
				__enemyTeamCheckType = value;
			}
		}

		public bool BCheckBattleID
		{
			get
			{
				return __bCheckBattleID;
			}
			set
			{
				__bCheckBattleID = value;
			}
		}

		public int[] BattleIDList
		{
			get
			{
				return __BattleIDList;
			}
			set
			{
				__BattleIDList = value;
			}
		}

		public int SkillID
		{
			get
			{
				return __skillID;
			}
			set
			{
				__skillID = value;
			}
		}

		public bool BPreBattle
		{
			get
			{
				return __bPreBattle;
			}
			set
			{
				__bPreBattle = value;
			}
		}

		public FP RandWeight
		{
			get
			{
				return __RandWeight;
			}
			set
			{
				__RandWeight = value;
			}
		}

		public CBonusScene(ByteBuf _buf)
		{
			int num = 9;
			int num3 = default;
			int num9 = default;
			int num5 = default;
			int num4 = default;
			int num8 = default;
			int num7 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num3 >= num9) ? 2 : 0);
					break;
				case 2:
					((CBonusScene)(this)).SelfTeamCheckType = (cfg.action.CheckTeamType)(((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBonusScene)(this)).EnemyTeam = (new int[num5]);
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0056;
				case 8:
				{
					int num10 = ((ByteBuf)(_buf)).ReadInt();
					((CBonusScene)(this)).BattleIDList[num8] = num10;
					num8 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01fe;
				}
				case 7:
					num = ((num8 < num7) ? 8 : 4);
					break;
				default:
					base..ctor();
					((CBonusScene)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CBonusScene)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					num9 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBonusScene)(this)).SelfTeam = (new int[num9]);
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0044;
				case 6:
					((CBonusScene)(this)).EnemyTeamCheckType = (cfg.action.CheckTeamType)(((ByteBuf)(_buf)).ReadInt());
					((CBonusScene)(this)).BCheckBattleID = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					num7 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBonusScene)(this)).BattleIDList = (new int[num7]);
					num8 = 0;
					goto IL_01fe;
				case 5:
				{
					int num6 = ((ByteBuf)(_buf)).ReadInt();
					((CBonusScene)(this)).EnemyTeam[num4] = num6;
					num4 = ExprUtility.Add((num4), (1));
					goto IL_0056;
				}
				case 3:
					num = ((num4 >= num5) ? 6 : 5);
					break;
				case 0:
				{
					int num2 = ((ByteBuf)(_buf)).ReadInt();
					((CBonusScene)(this)).SelfTeam[num3] = num2;
					num3 += 1;
					goto IL_0044;
				}
				case 4:
					{
						((CBonusScene)(this)).SkillID = (((ByteBuf)(_buf)).ReadInt());
						((CBonusScene)(this)).BPreBattle = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((CBonusScene)(this)).RandWeight = (((ByteBuf)(_buf)).ReadFP64());
						return;
					}
					IL_01fe:
					num = 7;
					break;
					IL_0044:
					num = 1;
					break;
					IL_0056:
					num = 3;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 8;
			int num3 = default;
			int num5 = default;
			int num2 = default;
			int num8 = default;
			int num7 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					int num6 = ((ByteBuf)(_buf)).ReadInt();
					((CBonusScene)(this)).EnemyTeam[num3] = num6;
					num3 += 1;
					goto IL_0111;
				}
				case 6:
				{
					int num10 = ((ByteBuf)(_buf)).ReadInt();
					((CBonusScene)(this)).SelfTeam[num5] = num10;
					num5 += 1;
					goto IL_003b;
				}
				case 2:
					num = ((num3 >= num2) ? 9 : 3);
					break;
				case 4:
					num = ((num8 >= num7) ? 0 : 7);
					break;
				case 7:
				{
					int num9 = ((ByteBuf)(_buf)).ReadInt();
					((CBonusScene)(this)).BattleIDList[num8] = num9;
					num8 = ExprUtility.Add((num8), (1));
					goto IL_011d;
				}
				case 9:
					((CBonusScene)(this)).EnemyTeamCheckType = (cfg.action.CheckTeamType)(((ByteBuf)(_buf)).ReadInt());
					((CBonusScene)(this)).BCheckBattleID = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					num7 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBonusScene)(this)).BattleIDList = (new int[num7]);
					num8 = 0;
					goto IL_011d;
				case 5:
					num = ((num5 >= num4) ? 1 : 6);
					break;
				default:
					((CBonusScene)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CBonusScene)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBonusScene)(this)).SelfTeam = (new int[num4]);
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_003b;
				case 1:
					((CBonusScene)(this)).SelfTeamCheckType = (cfg.action.CheckTeamType)(((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBonusScene)(this)).EnemyTeam = (new int[num2]);
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0111;
				case 0:
					{
						((CBonusScene)(this)).SkillID = (((ByteBuf)(_buf)).ReadInt());
						((CBonusScene)(this)).BPreBattle = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((CBonusScene)(this)).RandWeight = (((ByteBuf)(_buf)).ReadFP64());
						return;
					}
					IL_0111:
					num = 2;
					break;
					IL_011d:
					num = 4;
					break;
					IL_003b:
					num = 5;
					break;
				}
			}
		}

		public static CBonusScene DeserializeCBonusScene(ByteBuf _buf)
		{
			return new CBonusScene(_buf);
		}

		public override int GetTypeId()
		{
			return 1625259160;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[23];
			array[0] = "{ Id:";
			array[1] = ((CBonusScene)(this)).Id.ToString();
			array[2] = ",Name:";
			array[3] = ((CBonusScene)(this)).Name;
			array[4] = ",SelfTeam:";
			array[5] = StringUtil.CollectionToString((IEnumerable<int>)(((CBonusScene)(this)).SelfTeam));
			array[6] = ",SelfTeamCheckType:";
			array[7] = ((CBonusScene)(this)).SelfTeamCheckType.ToString();
			array[8] = ",EnemyTeam:";
			array[9] = StringUtil.CollectionToString((IEnumerable<int>)(((CBonusScene)(this)).EnemyTeam));
			array[10] = ",EnemyTeamCheckType:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((CBonusScene)(this)).EnemyTeamCheckType.ToString();
			array[12] = ",BCheckBattleID:";
			array[13] = ((CBonusScene)(this)).BCheckBattleID.ToString();
			array[14] = ",BattleIDList:";
			array[0x7FE0CA88 ^ 2145438343] = StringUtil.CollectionToString((IEnumerable<int>)(((CBonusScene)(this)).BattleIDList));
			array[16] = ",SkillID:";
			array[17] = ((CBonusScene)(this)).SkillID.ToString();
			array[18] = ",BPreBattle:";
			array[19] = ((CBonusScene)(this)).BPreBattle.ToString();
			array[20] = ",RandWeight:";
			array[21] = ((CBonusScene)(this)).RandWeight.ToString();
			array[22] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CBonusScene)(this)).Name.ToString();
		}
	}
}
