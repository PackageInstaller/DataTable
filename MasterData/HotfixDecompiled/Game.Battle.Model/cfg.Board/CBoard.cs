namespace cfg.Board
{
	[Serializable]
	[Name("", 0)]
	public sealed class CBoard : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("fileName")]
		[LubanName("fileName")]
		private string __fileName;

		[fsSerializeAs("BoardDisplayName")]
		[LubanName("BoardDisplayName")]
		private string __BoardDisplayName;

		[fsSerializeAs("BoardIcon")]
		[LubanName("BoardIcon")]
		private string __BoardIcon;

		[fsSerializeAs("boardSkillID")]
		[LubanName("boardSkillID")]
		private int __boardSkillID;

		[fsSerializeAs("MaxMember")]
		[LubanName("MaxMember")]
		private int __MaxMember;

		[fsSerializeAs("boardFeatures")]
		[LubanName("boardFeatures")]
		private List<int> __boardFeatures;

		[fsSerializeAs("tactics")]
		[LubanName("tactics")]
		private List<cfg.passive.EAgainstTag> __tactics;

		[fsSerializeAs("Rarity")]
		[LubanName("Rarity")]
		private EBoardRarityType __Rarity;

		[fsSerializeAs("desc")]
		[LubanName("desc")]
		private string __desc;

		[fsSerializeAs("CellBuffType")]
		[LubanName("CellBuffType")]
		private ECellBuff __CellBuffType;

		[fsSerializeAs("UnlockID")]
		[LubanName("UnlockID")]
		private int __UnlockID;

		public const int __ID__ = -1396552565;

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

		public string FileName
		{
			get
			{
				return __fileName;
			}
			set
			{
				__fileName = value;
			}
		}

		public string BoardDisplayName
		{
			get
			{
				return __BoardDisplayName;
			}
			set
			{
				__BoardDisplayName = value;
			}
		}

		public string BoardIcon
		{
			get
			{
				return __BoardIcon;
			}
			set
			{
				__BoardIcon = value;
			}
		}

		public int BoardSkillID
		{
			get
			{
				return __boardSkillID;
			}
			set
			{
				__boardSkillID = value;
			}
		}

		public int MaxMember
		{
			get
			{
				return __MaxMember;
			}
			set
			{
				__MaxMember = value;
			}
		}

		public List<int> BoardFeatures
		{
			get
			{
				return __boardFeatures;
			}
			set
			{
				__boardFeatures = value;
			}
		}

		public List<cfg.passive.EAgainstTag> Tactics
		{
			get
			{
				return __tactics;
			}
			set
			{
				__tactics = value;
			}
		}

		public EBoardRarityType Rarity
		{
			get
			{
				return __Rarity;
			}
			set
			{
				__Rarity = value;
			}
		}

		public string Desc
		{
			get
			{
				return __desc;
			}
			set
			{
				__desc = value;
			}
		}

		public ECellBuff CellBuffType
		{
			get
			{
				return __CellBuffType;
			}
			set
			{
				__CellBuffType = value;
			}
		}

		public int UnlockID
		{
			get
			{
				return __UnlockID;
			}
			set
			{
				__UnlockID = value;
			}
		}

		public CBoard(ByteBuf _buf)
		{
			int num = 0;
			int num4 = default;
			int num5 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					int item2 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Board.CBoard)(this)).BoardFeatures.Add(item2);
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_007d;
				}
				case 3:
					num = ((num4 < num5) ? 1 : 2);
					break;
				case 2:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Board.CBoard)(this)).Tactics = (List<cfg.passive.EAgainstTag>)(new List<cfg.passive.EAgainstTag>(num3));
					num2 = 0;
					goto IL_00da;
				default:
					base..ctor();
					((cfg.Board.CBoard)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Board.CBoard)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Board.CBoard)(this)).BoardDisplayName = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Board.CBoard)(this)).BoardIcon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Board.CBoard)(this)).BoardSkillID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Board.CBoard)(this)).MaxMember = (((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Board.CBoard)(this)).BoardFeatures = (List<int>)(new List<int>(num5));
					num4 = 0;
					goto IL_007d;
				case 6:
					num = ((num2 >= num3) ? 4 : 5);
					break;
				case 5:
				{
					cfg.passive.EAgainstTag item = (cfg.passive.EAgainstTag)((ByteBuf)(_buf)).ReadInt();
					((cfg.Board.CBoard)(this)).Tactics.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00da;
				}
				case 4:
					{
						((cfg.Board.CBoard)(this)).Rarity = (cfg.Board.EBoardRarityType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.Board.CBoard)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.Board.CBoard)(this)).CellBuffType = (cfg.Board.ECellBuff)(((ByteBuf)(_buf)).ReadInt());
						((cfg.Board.CBoard)(this)).UnlockID = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_007d:
					num = 3;
					break;
					IL_00da:
					num = 6;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 6;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num2 >= num3) ? 1 : 2);
					break;
				case 3:
					num = ((num4 >= num5) ? 0 : 5);
					break;
				case 1:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Board.CBoard)(this)).Tactics = (List<cfg.passive.EAgainstTag>)(new List<cfg.passive.EAgainstTag>(num5));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_003e;
				case 5:
				{
					cfg.passive.EAgainstTag item2 = (cfg.passive.EAgainstTag)((ByteBuf)(_buf)).ReadInt();
					((cfg.Board.CBoard)(this)).Tactics.Add(item2);
					num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_003e;
				}
				default:
					((cfg.Board.CBoard)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Board.CBoard)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Board.CBoard)(this)).BoardDisplayName = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Board.CBoard)(this)).BoardIcon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Board.CBoard)(this)).BoardSkillID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Board.CBoard)(this)).MaxMember = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Board.CBoard)(this)).BoardFeatures = (List<int>)(new List<int>(num3));
					num2 = 0;
					goto IL_0035;
				case 2:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Board.CBoard)(this)).BoardFeatures.Add(item);
					num2 += 1;
					goto IL_0035;
				}
				case 0:
					{
						((cfg.Board.CBoard)(this)).Rarity = (cfg.Board.EBoardRarityType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.Board.CBoard)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.Board.CBoard)(this)).CellBuffType = (cfg.Board.ECellBuff)(((ByteBuf)(_buf)).ReadInt());
						((cfg.Board.CBoard)(this)).UnlockID = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0035:
					num = 4;
					break;
					IL_003e:
					num = 3;
					break;
				}
			}
		}

		public static CBoard DeserializeCBoard(ByteBuf _buf)
		{
			return new CBoard(_buf);
		}

		public override int GetTypeId()
		{
			return -1396552565;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Xor((1470916642), (1470916667))];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[1] = ((cfg.Board.CBoard)(this)).Id.ToString();
			array[2] = ",FileName:";
			array[3] = ((cfg.Board.CBoard)(this)).FileName;
			array[4] = ",BoardDisplayName:";
			array[5] = ((cfg.Board.CBoard)(this)).BoardDisplayName;
			array[6] = ",BoardIcon:";
			array[7] = ((cfg.Board.CBoard)(this)).BoardIcon;
			array[8] = ",BoardSkillID:";
			array[9] = ((cfg.Board.CBoard)(this)).BoardSkillID.ToString();
			array[10] = ",MaxMember:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((cfg.Board.CBoard)(this)).MaxMember.ToString();
			array[12] = ",BoardFeatures:";
			array[13] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.Board.CBoard)(this)).BoardFeatures));
			array[14] = ",Tactics:";
			array[0x7FE0CA88 ^ 2145438343] = StringUtil.CollectionToString((IEnumerable<cfg.passive.EAgainstTag>)(((cfg.Board.CBoard)(this)).Tactics));
			array[16] = ",Rarity:";
			array[17] = ((cfg.Board.CBoard)(this)).Rarity.ToString();
			array[18] = ",Desc:";
			array[19] = ((cfg.Board.CBoard)(this)).Desc;
			array[20] = ",CellBuffType:";
			array[21] = ((cfg.Board.CBoard)(this)).CellBuffType.ToString();
			array[22] = ",UnlockID:";
			array[23] = ((cfg.Board.CBoard)(this)).UnlockID.ToString();
			array[24] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.Board.CBoard)(this)).FileName.ToString();
		}
	}
}
