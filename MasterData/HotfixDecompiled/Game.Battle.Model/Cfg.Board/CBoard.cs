namespace Cfg.Board
{
	public sealed class CBoard : IMessage<CBoard>, IMessage, IEquatable<CBoard>, IDeepCloneable<CBoard>, IBufferMessage
	{
		private static readonly MessageParser<CBoard> _parser = new MessageParser<CBoard>(() => new CBoard());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int FileNameFieldNumber = 2;

		private string fileName_ = "";

		public const int BoardSkillIDFieldNumber = 5;

		private int boardSkillID_;

		public const int MaxMemberFieldNumber = 6;

		private int maxMember_;

		public const int BoardFeaturesFieldNumber = 7;

		private static readonly FieldCodec<int> _repeated_boardFeatures_codec = FieldCodec.ForInt32(((uint)(58)));

		private readonly RepeatedField<int> boardFeatures_ = new RepeatedField<int>();

		public const int TacticsFieldNumber = 8;

		private static readonly FieldCodec<global::Cfg.Passive.EAgainstTag> _repeated_tactics_codec = FieldCodec.ForEnum(((uint)64), (Func<Cfg.Passive.EAgainstTag, int>)((Func<global::Cfg.Passive.EAgainstTag, int>)((global::Cfg.Passive.EAgainstTag x) => (int)x)), (Func<int, Cfg.Passive.EAgainstTag>)((Func<int, global::Cfg.Passive.EAgainstTag>)((int x) => (global::Cfg.Passive.EAgainstTag)x)));

		private readonly RepeatedField<global::Cfg.Passive.EAgainstTag> tactics_ = new RepeatedField<global::Cfg.Passive.EAgainstTag>();

		public const int RarityFieldNumber = 9;

		private EBoardRarityType rarity_;

		public const int CellBuffTypeFieldNumber = 11;

		private ECellBuff cellBuffType_;

		public const int UnlockCellTypeFieldNumber = 12;

		private EUnlockCellType unlockCellType_;

		public const int UnlockIDFieldNumber = 13;

		private int unlockID_;

		[DebuggerNonUserCode]
		public static MessageParser<CBoard> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgBoardReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Board.CBoard.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string FileName
		{
			get
			{
				return fileName_;
			}
			set
			{
				fileName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int BoardSkillID
		{
			get
			{
				return boardSkillID_;
			}
			set
			{
				boardSkillID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxMember
		{
			get
			{
				return maxMember_;
			}
			set
			{
				maxMember_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> BoardFeatures => boardFeatures_;

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Passive.EAgainstTag> Tactics => tactics_;

		[DebuggerNonUserCode]
		public EBoardRarityType Rarity
		{
			get
			{
				return rarity_;
			}
			set
			{
				rarity_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ECellBuff CellBuffType
		{
			get
			{
				return cellBuffType_;
			}
			set
			{
				cellBuffType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EUnlockCellType UnlockCellType
		{
			get
			{
				return unlockCellType_;
			}
			set
			{
				unlockCellType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UnlockID
		{
			get
			{
				return unlockID_;
			}
			set
			{
				unlockID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CBoard()
		{
		}

		[DebuggerNonUserCode]
		public CBoard(CBoard other)
			: this()
		{
			id_ = other.id_;
			fileName_ = other.fileName_;
			boardSkillID_ = other.boardSkillID_;
			maxMember_ = other.maxMember_;
			boardFeatures_ = ((RepeatedField<int>)(other.boardFeatures_)).Clone();
			tactics_ = ((RepeatedField<Cfg.Passive.EAgainstTag>)(other.tactics_)).Clone();
			rarity_ = other.rarity_;
			cellBuffType_ = other.cellBuffType_;
			unlockCellType_ = other.unlockCellType_;
			unlockID_ = other.unlockID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CBoard Clone()
		{
			return new CBoard(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Board.CBoard)(this)).Equals((Cfg.Board.CBoard)(other as CBoard));
		}

		[DebuggerNonUserCode]
		public bool Equals(CBoard other)
		{
			int num = ((other == null) ? 17 : 23);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((((Cfg.Board.CBoard)(this)).UnlockID == ((Cfg.Board.CBoard)(other)).UnlockID) ? 0 : 1);
					break;
				case 18:
					return (byte)(0) != 0;
				case 16:
					num = (((RepeatedField<Cfg.Passive.EAgainstTag>)(tactics_)).Equals((RepeatedField<Cfg.Passive.EAgainstTag>)(other.tactics_)) ? 12 : 6);
					break;
				case 11:
					num = ((((Cfg.Board.CBoard)(this)).MaxMember == ((Cfg.Board.CBoard)(other)).MaxMember) ? 19 : 20);
					break;
				case 14:
					num = ((((Cfg.Board.CBoard)(this)).UnlockCellType == ((Cfg.Board.CBoard)(other)).UnlockCellType) ? 10 : 21);
					break;
				case 22:
					return (byte)(1) != 0;
				case 13:
					num = ((((Cfg.Board.CBoard)(this)).FileName != ((Cfg.Board.CBoard)(other)).FileName) ? 4 : 8);
					break;
				case 12:
					num = ((((Cfg.Board.CBoard)(this)).Rarity == ((Cfg.Board.CBoard)(other)).Rarity) ? 9 : 7);
					break;
				case 20:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					num = ((((Cfg.Board.CBoard)(this)).Id != ((Cfg.Board.CBoard)(other)).Id) ? 5 : 13);
					break;
				case 9:
					num = ((((Cfg.Board.CBoard)(this)).CellBuffType == ((Cfg.Board.CBoard)(other)).CellBuffType) ? 14 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Board.CBoard)(this)).BoardSkillID == ((Cfg.Board.CBoard)(other)).BoardSkillID) ? 11 : 2);
					break;
				case 19:
					num = ((!((RepeatedField<int>)(boardFeatures_)).Equals((RepeatedField<int>)(other.boardFeatures_))) ? 18 : 16);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 21:
					return (byte)(0) != 0;
				case 23:
					num = ((other != this) ? 15 : 22);
					break;
				case 6:
					return (byte)(0) != 0;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= ((Cfg.Board.CBoard)(this)).CellBuffType.GetHashCode();
					goto IL_026b;
				case 13:
					if (((Cfg.Board.CBoard)(this)).CellBuffType != ECellBuff.Nan)
					{
						num = 1;
						continue;
					}
					goto IL_026b;
				case 14:
					num2 ^= ((Cfg.Board.CBoard)(this)).UnlockCellType.GetHashCode();
					goto IL_015f;
				case 0:
					num2 ^= ((Cfg.Board.CBoard)(this)).FileName.GetHashCode();
					goto IL_0183;
				default:
					num2 = 1;
					if (((Cfg.Board.CBoard)(this)).Id != 0)
					{
						num = 9;
						continue;
					}
					goto IL_01b9;
				case 12:
					num2 ^= ((Cfg.Board.CBoard)(this)).BoardSkillID.GetHashCode();
					goto IL_0177;
				case 5:
					num2 ^= boardFeatures_.GetHashCode();
					num2 ^= tactics_.GetHashCode();
					if (((Cfg.Board.CBoard)(this)).Rarity != EBoardRarityType.D)
					{
						num = 8;
						continue;
					}
					goto IL_00e0;
				case 11:
					if (((Cfg.Board.CBoard)(this)).UnlockCellType != EUnlockCellType.Formula)
					{
						num = 14;
						continue;
					}
					goto IL_015f;
				case 17:
					num2 ^= ((Cfg.Board.CBoard)(this)).MaxMember.GetHashCode();
					goto IL_016b;
				case 6:
					if (_unknownFields != null)
					{
						num = 16;
						continue;
					}
					break;
				case 4:
					if (((Cfg.Board.CBoard)(this)).MaxMember != 0)
					{
						num = 17;
						continue;
					}
					goto IL_016b;
				case 9:
					num2 ^= ((Cfg.Board.CBoard)(this)).Id.GetHashCode();
					goto IL_01b9;
				case 10:
					num2 = ExprUtility.Xor((num2), (((Cfg.Board.CBoard)(this)).UnlockID.GetHashCode()));
					goto IL_02fe;
				case 15:
					if (((Cfg.Board.CBoard)(this)).FileName.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0183;
				case 3:
					if (((Cfg.Board.CBoard)(this)).UnlockID != 0)
					{
						num = 10;
						continue;
					}
					goto IL_02fe;
				case 8:
					num2 = ExprUtility.Xor((num2), (((Cfg.Board.CBoard)(this)).Rarity.GetHashCode()));
					goto IL_00e0;
				case 16:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					{
						if (((Cfg.Board.CBoard)(this)).BoardSkillID != 0)
						{
							num = 12;
							continue;
						}
						goto IL_0177;
					}
					IL_01b9:
					num = 15;
					continue;
					IL_0183:
					num = 7;
					continue;
					IL_02fe:
					num = 6;
					continue;
					IL_015f:
					num = 3;
					continue;
					IL_016b:
					num = 5;
					continue;
					IL_026b:
					num = 11;
					continue;
					IL_00e0:
					num = 13;
					continue;
					IL_0177:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public override string ToString()
		{
			return JsonFormatter.ToDiagnosticString((IMessage)(this));
		}

		[DebuggerNonUserCode]
		public void WriteTo(CodedOutputStream output)
		{
			((CodedOutputStream)(output)).WriteRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
						goto __obf_state_1391_default;
			__obf_state_1391_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CBoard)(this)).BoardSkillID));
				goto IL_017c;
			__obf_state_1391_0:
				if (((Cfg.Board.CBoard)(this)).UnlockID != 0)
				{
					goto __obf_state_1391_3;
				}
				goto IL_0224;
			__obf_state_1391_13:
				((RepeatedField<int>)(boardFeatures_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_boardFeatures_codec));
				((RepeatedField<Cfg.Passive.EAgainstTag>)(tactics_)).WriteTo(ref output, (FieldCodec<Cfg.Passive.EAgainstTag>)(_repeated_tactics_codec));
				if (((Cfg.Board.CBoard)(this)).Rarity != EBoardRarityType.D)
				{
					goto __obf_state_1391_11;
				}
				goto IL_0290;
			__obf_state_1391_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CBoard)(this)).UnlockID));
				goto IL_0224;
			__obf_state_1391_15:
				if (((Cfg.Board.CBoard)(this)).FileName.Length != 0)
				{
					goto __obf_state_1391_12;
				}
				goto IL_0389;
			__obf_state_1391_10:
				if (((Cfg.Board.CBoard)(this)).BoardSkillID != 0)
				{
					goto __obf_state_1391_1;
				}
				goto IL_017c;
			__obf_state_1391_16:
				if (_unknownFields != null)
				{
					goto __obf_state_1391_17;
				}
				return;
			__obf_state_1391_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CBoard)(this)).MaxMember));
				goto IL_00e4;
			__obf_state_1391_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Board.CBoard)(this)).Rarity));
				goto IL_0290;
			__obf_state_1391_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CBoard)(this)).Id));
				goto IL_01c0;
			__obf_state_1391_17:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1391_default:
				if (((Cfg.Board.CBoard)(this)).Id != 0)
				{
					goto __obf_state_1391_5;
				}
				goto IL_01c0;
			__obf_state_1391_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((537900291), (537900387)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Board.CBoard)(this)).UnlockCellType));
				goto IL_00b1;
			__obf_state_1391_7:
				if (((Cfg.Board.CBoard)(this)).CellBuffType != ECellBuff.Nan)
				{
					goto __obf_state_1391_4;
				}
				goto IL_0171;
			__obf_state_1391_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Board.CBoard)(this)).FileName));
				goto IL_0389;
			__obf_state_1391_14:
				if (((Cfg.Board.CBoard)(this)).MaxMember != 0)
				{
					goto __obf_state_1391_9;
				}
				goto IL_00e4;
			__obf_state_1391_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1630708005), (1630708093)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Board.CBoard)(this)).CellBuffType));
				goto IL_0171;
			__obf_state_1391_2:
				{
					if (((Cfg.Board.CBoard)(this)).UnlockCellType != EUnlockCellType.Formula)
					{
						goto __obf_state_1391_8;
					}
					goto IL_00b1;
				}
			IL_0171:
				goto __obf_state_1391_2;
			IL_00b1:
				goto __obf_state_1391_0;
			IL_0290:
				goto __obf_state_1391_7;
			IL_01c0:
				goto __obf_state_1391_15;
			IL_00e4:
				goto __obf_state_1391_13;
			IL_017c:
				goto __obf_state_1391_14;
			IL_0224:
				goto __obf_state_1391_16;
			IL_0389:
				goto __obf_state_1391_10;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 12;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Board.CBoard)(this)).CellBuffType));
					goto IL_0061;
				case 10:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Board.CBoard)(this)).UnlockID));
					goto IL_039a;
				case 13:
					if (((Cfg.Board.CBoard)(this)).MaxMember != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00e6;
				case 7:
					if (_unknownFields != null)
					{
						num = 17;
						continue;
					}
					break;
				case 15:
					if (((Cfg.Board.CBoard)(this)).UnlockID != 0)
					{
						num = 10;
						continue;
					}
					goto IL_039a;
				case 3:
					if (((Cfg.Board.CBoard)(this)).FileName.Length != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0097;
				case 17:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (((Cfg.Board.CBoard)(this)).BoardSkillID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_016c;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Board.CBoard)(this)).Id != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0101;
				case 6:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Board.CBoard)(this)).MaxMember))));
					goto IL_00e6;
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Board.CBoard)(this)).FileName));
					goto IL_0097;
				case 16:
					if (((Cfg.Board.CBoard)(this)).UnlockCellType != EUnlockCellType.Formula)
					{
						num = 0;
						continue;
					}
					goto IL_028f;
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Board.CBoard)(this)).UnlockCellType))));
					goto IL_028f;
				case 5:
					if (((Cfg.Board.CBoard)(this)).CellBuffType != ECellBuff.Nan)
					{
						num = 14;
						continue;
					}
					goto IL_0061;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Board.CBoard)(this)).Id));
					goto IL_0101;
				case 8:
					num2 += ((RepeatedField<int>)(boardFeatures_)).CalculateSize((FieldCodec<int>)(_repeated_boardFeatures_codec));
					num2 += ((RepeatedField<Cfg.Passive.EAgainstTag>)(tactics_)).CalculateSize((FieldCodec<Cfg.Passive.EAgainstTag>)(_repeated_tactics_codec));
					if (((Cfg.Board.CBoard)(this)).Rarity != EBoardRarityType.D)
					{
						num = 4;
						continue;
					}
					goto IL_0357;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Board.CBoard)(this)).BoardSkillID))));
					goto IL_016c;
				case 4:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Board.CBoard)(this)).Rarity))))));
						goto IL_0357;
					}
					IL_0357:
					num = 5;
					continue;
					IL_028f:
					num = 15;
					continue;
					IL_0061:
					num = 16;
					continue;
					IL_0101:
					num = 3;
					continue;
					IL_00e6:
					num = 8;
					continue;
					IL_016c:
					num = 13;
					continue;
					IL_0097:
					num = 2;
					continue;
					IL_039a:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CBoard other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1392_default;
			__obf_state_1392_6:
				((Cfg.Board.CBoard)(this)).UnlockID = (((Cfg.Board.CBoard)(other)).UnlockID);
				goto IL_00f6;
			__obf_state_1392_2:
				((Cfg.Board.CBoard)(this)).UnlockCellType = (Cfg.Board.EUnlockCellType)((int)((Cfg.Board.CBoard)(other)).UnlockCellType);
				goto IL_0155;
			__obf_state_1392_4:
				((Cfg.Board.CBoard)(this)).FileName = (string)(((Cfg.Board.CBoard)(other)).FileName);
				goto IL_02a0;
			__obf_state_1392_8:
				((Cfg.Board.CBoard)(this)).CellBuffType = (Cfg.Board.ECellBuff)((int)((Cfg.Board.CBoard)(other)).CellBuffType);
				goto IL_00cb;
			__obf_state_1392_default:
				if (((Cfg.Board.CBoard)(other)).Id != 0)
				{
					goto __obf_state_1392_5;
				}
				goto IL_01c8;
			__obf_state_1392_10:
				if (((Cfg.Board.CBoard)(other)).CellBuffType != ECellBuff.Nan)
				{
					goto __obf_state_1392_8;
				}
				goto IL_00cb;
			__obf_state_1392_11:
				if (((Cfg.Board.CBoard)(other)).UnlockID != 0)
				{
					goto __obf_state_1392_6;
				}
				goto IL_00f6;
			__obf_state_1392_9:
				if (((Cfg.Board.CBoard)(other)).MaxMember != 0)
				{
					goto __obf_state_1392_16;
				}
				goto IL_01bd;
			__obf_state_1392_3:
				if (((Cfg.Board.CBoard)(other)).FileName.Length != 0)
				{
					goto __obf_state_1392_4;
				}
				goto IL_02a0;
			__obf_state_1392_16:
				((Cfg.Board.CBoard)(this)).MaxMember = (((Cfg.Board.CBoard)(other)).MaxMember);
				goto IL_01bd;
			__obf_state_1392_14:
				((Cfg.Board.CBoard)(this)).Rarity = (Cfg.Board.EBoardRarityType)((int)((Cfg.Board.CBoard)(other)).Rarity);
				goto IL_0227;
			__obf_state_1392_5:
				((Cfg.Board.CBoard)(this)).Id = (((Cfg.Board.CBoard)(other)).Id);
				goto IL_01c8;
			__obf_state_1392_0:
				if (((Cfg.Board.CBoard)(other)).BoardSkillID != 0)
				{
					goto __obf_state_1392_1;
				}
				goto IL_0110;
			__obf_state_1392_12:
				((RepeatedField<int>)(boardFeatures_)).Add((IEnumerable<int>)(other.boardFeatures_));
				((RepeatedField<Cfg.Passive.EAgainstTag>)(tactics_)).Add((IEnumerable<Cfg.Passive.EAgainstTag>)(other.tactics_));
				if (((Cfg.Board.CBoard)(other)).Rarity != EBoardRarityType.D)
				{
					goto __obf_state_1392_14;
				}
				goto IL_0227;
			__obf_state_1392_7:
				if (((Cfg.Board.CBoard)(other)).UnlockCellType != EUnlockCellType.Formula)
				{
					goto __obf_state_1392_2;
				}
				goto IL_0155;
			__obf_state_1392_1:
				((Cfg.Board.CBoard)(this)).BoardSkillID = (((Cfg.Board.CBoard)(other)).BoardSkillID);
				goto IL_0110;
			__obf_state_1392_13:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00cb:
				goto __obf_state_1392_7;
			IL_0110:
				goto __obf_state_1392_9;
			IL_0227:
				goto __obf_state_1392_10;
			IL_02a0:
				goto __obf_state_1392_0;
			IL_01bd:
				goto __obf_state_1392_12;
			IL_0155:
				goto __obf_state_1392_11;
			IL_00f6:
				goto __obf_state_1392_13;
			IL_01c8:
				goto __obf_state_1392_3;


		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			uint num2 = default;
			while (true)
			{
				int num = 26;
				while (true)
				{
					switch (num)
					{
					case 5:
						num = ((num2 != (uint)18) ? 25 : 17);
						continue;
					case 20:
						((Cfg.Board.CBoard)(this)).UnlockID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((Cfg.Board.CBoard)(this)).Rarity = (Cfg.Board.EBoardRarityType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 11:
						if (num2 == (uint)72)
						{
							num = 6;
							continue;
						}
						goto IL_0387;
					case 8:
						((Cfg.Board.CBoard)(this)).CellBuffType = (Cfg.Board.ECellBuff)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						((Cfg.Board.CBoard)(this)).BoardSkillID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 23:
						((Cfg.Board.CBoard)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						((Cfg.Board.CBoard)(this)).FileName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 24:
						num = ((num2 == (uint)(2107430259 ^ 0x7D9CD543)) ? 0 : 1);
						continue;
					case 1:
						if (num2 != (uint)56)
						{
							num = 10;
							continue;
						}
						goto IL_0095;
					case 15:
						((Cfg.Board.CBoard)(this)).UnlockCellType = (Cfg.Board.EUnlockCellType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 13:
						num = ((num2 <= (uint)72) ? 7 : 3);
						continue;
					case 26:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 14;
							continue;
						}
						return;
					case 0:
						((Cfg.Board.CBoard)(this)).MaxMember = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 25:
						if (num2 != (uint)(40))
						{
							goto IL_0387;
						}
						num = 2;
						continue;
					case 4:
						if (num2 != (uint)104)
						{
							goto IL_0387;
						}
						num = 20;
						continue;
					case 18:
						if (num2 != (uint)66)
						{
							num = 11;
							continue;
						}
						goto IL_0195;
					case 7:
						if (num2 != (uint)64)
						{
							num = 18;
							continue;
						}
						goto IL_0195;
					case 10:
						if (num2 == (uint)(58))
						{
							goto IL_0095;
						}
						goto IL_0387;
					case 12:
						num = ((num2 == (uint)(537900291 ^ 0x200FB563)) ? 15 : 4);
						continue;
					case 16:
						num = ((num2 <= (uint)(40)) ? 21 : 24);
						continue;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 22:
						((RepeatedField<int>)(boardFeatures_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_boardFeatures_codec));
						break;
					case 19:
						((RepeatedField<Cfg.Passive.EAgainstTag>)(tactics_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passive.EAgainstTag>)(_repeated_tactics_codec));
						break;
					default:
						num = ((num2 <= (uint)(58)) ? 16 : 13);
						continue;
					case 3:
						num = ((num2 == (uint)(88)) ? 8 : 12);
						continue;
					case 21:
						{
							num = ((num2 == (uint)8) ? 23 : 5);
							continue;
						}
						IL_0387:
						num = 9;
						continue;
						IL_0095:
						num = 22;
						continue;
						IL_0195:
						num = 19;
						continue;
					}
					break;
				}
			}
		}
	}
}
