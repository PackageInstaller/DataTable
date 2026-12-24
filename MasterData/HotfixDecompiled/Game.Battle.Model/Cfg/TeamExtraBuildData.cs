namespace Cfg
{
	public sealed class TeamExtraBuildData : IMessage<TeamExtraBuildData>, IMessage, IEquatable<TeamExtraBuildData>, IDeepCloneable<TeamExtraBuildData>, IBufferMessage
	{
		private static readonly MessageParser<TeamExtraBuildData> _parser = new MessageParser<TeamExtraBuildData>(() => new TeamExtraBuildData());

		private UnknownFieldSet _unknownFields;

		public const int DataFieldNumber = 1;

		private static readonly FieldCodec<CharacterExtraBuildData> _repeated_data_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.CharacterExtraBuildData>)(Cfg.CharacterExtraBuildData.Parser));

		private readonly RepeatedField<CharacterExtraBuildData> data_ = new RepeatedField<CharacterExtraBuildData>();

		public const int FansFieldNumber = 2;

		private int fans_;

		public const int TeamNameFieldNumber = 4;

		private string teamName_ = "";

		public const int TeamIconFieldNumber = 5;

		private string teamIcon_ = "";

		public const int RankNameTextIDFieldNumber = 6;

		private int rankNameTextID_;

		public const int RankLevelFieldNumber = 7;

		private int rankLevel_;

		public const int ScoreFieldNumber = 8;

		private int score_;

		public const int CellsDataFieldNumber = 9;

		private static readonly FieldCodec<CellBuff> _repeated_cellsData_codec = FieldCodec.ForMessage(((uint)ExprUtility.Xor((568831901), (568831959))), (MessageParser<Cfg.CellBuff>)(Cfg.CellBuff.Parser));

		private readonly RepeatedField<CellBuff> cellsData_ = new RepeatedField<CellBuff>();

		public const int ExtraFeaturesFieldNumber = 10;

		private static readonly FieldCodec<int> _repeated_extraFeatures_codec = FieldCodec.ForInt32(((uint)82));

		private readonly RepeatedField<int> extraFeatures_ = new RepeatedField<int>();

		public const int DisplayScoreFieldNumber = 11;

		private int displayScore_;

		[DebuggerNonUserCode]
		public static MessageParser<TeamExtraBuildData> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(TeamExtraBuildDataReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.TeamExtraBuildData.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CharacterExtraBuildData> Data => data_;

		[DebuggerNonUserCode]
		public int Fans
		{
			get
			{
				return fans_;
			}
			set
			{
				fans_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string TeamName
		{
			get
			{
				return teamName_;
			}
			set
			{
				teamName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string TeamIcon
		{
			get
			{
				return teamIcon_;
			}
			set
			{
				teamIcon_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int RankNameTextID
		{
			get
			{
				return rankNameTextID_;
			}
			set
			{
				rankNameTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RankLevel
		{
			get
			{
				return rankLevel_;
			}
			set
			{
				rankLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Score
		{
			get
			{
				return score_;
			}
			set
			{
				score_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<CellBuff> CellsData => cellsData_;

		[DebuggerNonUserCode]
		public RepeatedField<int> ExtraFeatures => extraFeatures_;

		[DebuggerNonUserCode]
		public int DisplayScore
		{
			get
			{
				return displayScore_;
			}
			set
			{
				displayScore_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TeamExtraBuildData()
		{
		}

		[DebuggerNonUserCode]
		public TeamExtraBuildData(TeamExtraBuildData other)
			: this()
		{
			data_ = ((RepeatedField<Cfg.CharacterExtraBuildData>)(other.data_)).Clone();
			fans_ = other.fans_;
			teamName_ = other.teamName_;
			teamIcon_ = other.teamIcon_;
			rankNameTextID_ = other.rankNameTextID_;
			rankLevel_ = other.rankLevel_;
			score_ = other.score_;
			cellsData_ = ((RepeatedField<Cfg.CellBuff>)(other.cellsData_)).Clone();
			extraFeatures_ = ((RepeatedField<int>)(other.extraFeatures_)).Clone();
			displayScore_ = other.displayScore_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TeamExtraBuildData Clone()
		{
			return new TeamExtraBuildData(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.TeamExtraBuildData)(this)).Equals((Cfg.TeamExtraBuildData)(other as TeamExtraBuildData));
		}

		[DebuggerNonUserCode]
		public bool Equals(TeamExtraBuildData other)
		{
			int num = ((other == null) ? 9 : 3);
			while (true)
			{
				switch (num)
				{
				case 15:
					num = ((((Cfg.TeamExtraBuildData)(this)).Fans != ((Cfg.TeamExtraBuildData)(other)).Fans) ? 21 : 11);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 23:
					num = ((((Cfg.TeamExtraBuildData)(this)).Score != ((Cfg.TeamExtraBuildData)(other)).Score) ? 18 : 16);
					break;
				case 19:
					num = ((((Cfg.TeamExtraBuildData)(this)).RankLevel == ((Cfg.TeamExtraBuildData)(other)).RankLevel) ? 23 : 17);
					break;
				case 11:
					num = ((((Cfg.TeamExtraBuildData)(this)).TeamName != ((Cfg.TeamExtraBuildData)(other)).TeamName) ? 6 : 14);
					break;
				case 6:
					return (byte)(0) != 0;
				case 14:
					num = ((!(((Cfg.TeamExtraBuildData)(this)).TeamIcon != ((Cfg.TeamExtraBuildData)(other)).TeamIcon)) ? 8 : 12);
					break;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other == this) ? 10 : 22);
					break;
				case 16:
					num = ((!((RepeatedField<Cfg.CellBuff>)(cellsData_)).Equals((RepeatedField<Cfg.CellBuff>)(other.cellsData_))) ? 2 : 20);
					break;
				case 21:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.TeamExtraBuildData)(this)).RankNameTextID == ((Cfg.TeamExtraBuildData)(other)).RankNameTextID) ? 19 : 1);
					break;
				case 5:
					return (byte)(0) != 0;
				case 20:
					num = (((RepeatedField<int>)(extraFeatures_)).Equals((RepeatedField<int>)(other.extraFeatures_)) ? 4 : 0);
					break;
				case 4:
					num = ((((Cfg.TeamExtraBuildData)(this)).DisplayScore == ((Cfg.TeamExtraBuildData)(other)).DisplayScore) ? 13 : 7);
					break;
				case 10:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 18:
					return (byte)(0) != 0;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 22:
					num = (((RepeatedField<Cfg.CharacterExtraBuildData>)(data_)).Equals((RepeatedField<Cfg.CharacterExtraBuildData>)(other.data_)) ? 15 : 5);
					break;
				case 13:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((Cfg.TeamExtraBuildData)(this)).RankNameTextID != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0146;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.TeamExtraBuildData)(this)).DisplayScore.GetHashCode()));
					goto IL_015c;
				case 8:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 11:
					num2 ^= ((Cfg.TeamExtraBuildData)(this)).RankNameTextID.GetHashCode();
					goto IL_0146;
				case 9:
					if (((Cfg.TeamExtraBuildData)(this)).RankLevel != 0)
					{
						num = 14;
						continue;
					}
					goto IL_021c;
				case 6:
					num2 ^= ((Cfg.TeamExtraBuildData)(this)).TeamIcon.GetHashCode();
					goto IL_00a2;
				case 0:
					num2 = ExprUtility.Xor((num2), (cellsData_.GetHashCode()));
					num2 ^= extraFeatures_.GetHashCode();
					if (((Cfg.TeamExtraBuildData)(this)).DisplayScore != 0)
					{
						num = 5;
						continue;
					}
					goto IL_015c;
				case 13:
					num2 = ExprUtility.Xor((num2), (((Cfg.TeamExtraBuildData)(this)).Score.GetHashCode()));
					goto IL_01a5;
				case 2:
					if (((Cfg.TeamExtraBuildData)(this)).Score != 0)
					{
						num = 13;
						continue;
					}
					goto IL_01a5;
				case 14:
					num2 ^= ((Cfg.TeamExtraBuildData)(this)).RankLevel.GetHashCode();
					goto IL_021c;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= data_.GetHashCode();
					if (((Cfg.TeamExtraBuildData)(this)).Fans != 0)
					{
						num = 3;
						continue;
					}
					goto IL_02a4;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 12:
					num2 ^= ((Cfg.TeamExtraBuildData)(this)).TeamName.GetHashCode();
					goto IL_0299;
				case 15:
					if (((Cfg.TeamExtraBuildData)(this)).TeamName.Length != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0299;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.TeamExtraBuildData)(this)).Fans.GetHashCode()));
					goto IL_02a4;
				case 4:
					{
						if (((Cfg.TeamExtraBuildData)(this)).TeamIcon.Length != 0)
						{
							num = 6;
							continue;
						}
						goto IL_00a2;
					}
					IL_0299:
					num = 4;
					continue;
					IL_0146:
					num = 9;
					continue;
					IL_02a4:
					num = 15;
					continue;
					IL_01a5:
					num = 0;
					continue;
					IL_015c:
					num = 8;
					continue;
					IL_00a2:
					num = 7;
					continue;
					IL_021c:
					num = 2;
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
						goto __obf_state_16_default;
			__obf_state_16_15:
				if (((Cfg.TeamExtraBuildData)(this)).TeamName.Length != 0)
				{
					goto __obf_state_16_10;
				}
				goto IL_0122;
			__obf_state_16_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.TeamExtraBuildData)(this)).RankLevel));
				goto IL_0295;
			__obf_state_16_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.TeamExtraBuildData)(this)).Score));
				goto IL_02ba;
			__obf_state_16_4:
				if (_unknownFields != null)
				{
					goto __obf_state_16_1;
				}
				return;
			__obf_state_16_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_16_9:
				if (((Cfg.TeamExtraBuildData)(this)).RankNameTextID != 0)
				{
					goto __obf_state_16_13;
				}
				goto IL_031e;
			__obf_state_16_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.TeamExtraBuildData)(this)).TeamIcon));
				goto IL_00cc;
			__obf_state_16_0:
				if (((Cfg.TeamExtraBuildData)(this)).RankLevel != 0)
				{
					goto __obf_state_16_7;
				}
				goto IL_0295;
			__obf_state_16_12:
				if (((Cfg.TeamExtraBuildData)(this)).TeamIcon.Length != 0)
				{
					goto __obf_state_16_8;
				}
				goto IL_00cc;
			__obf_state_16_2:
				((RepeatedField<Cfg.CellBuff>)(cellsData_)).WriteTo(ref output, (FieldCodec<Cfg.CellBuff>)(_repeated_cellsData_codec));
				((RepeatedField<int>)(extraFeatures_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_extraFeatures_codec));
				if (((Cfg.TeamExtraBuildData)(this)).DisplayScore != 0)
				{
					goto __obf_state_16_11;
				}
				goto IL_012d;
			__obf_state_16_default:
				((RepeatedField<Cfg.CharacterExtraBuildData>)(data_)).WriteTo(ref output, (FieldCodec<Cfg.CharacterExtraBuildData>)(_repeated_data_codec));
				if (((Cfg.TeamExtraBuildData)(this)).Fans != 0)
				{
					goto __obf_state_16_3;
				}
				goto IL_02a0;
			__obf_state_16_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.TeamExtraBuildData)(this)).TeamName));
				goto IL_0122;
			__obf_state_16_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.TeamExtraBuildData)(this)).RankNameTextID));
				goto IL_031e;
			__obf_state_16_6:
				if (((Cfg.TeamExtraBuildData)(this)).Score != 0)
				{
					goto __obf_state_16_5;
				}
				goto IL_02ba;
			__obf_state_16_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.TeamExtraBuildData)(this)).DisplayScore));
				goto IL_012d;
			__obf_state_16_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.TeamExtraBuildData)(this)).Fans));
					goto IL_02a0;
				}
			IL_0122:
				goto __obf_state_16_12;
			IL_02a0:
				goto __obf_state_16_15;
			IL_02ba:
				goto __obf_state_16_2;
			IL_012d:
				goto __obf_state_16_4;
			IL_0295:
				goto __obf_state_16_6;
			IL_00cc:
				goto __obf_state_16_9;
			IL_031e:
				goto __obf_state_16_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.TeamExtraBuildData)(this)).TeamName))));
					goto IL_0168;
				case 10:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.TeamExtraBuildData)(this)).DisplayScore))));
					goto IL_034b;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.TeamExtraBuildData)(this)).RankLevel));
					goto IL_00ae;
				case 8:
					if (((Cfg.TeamExtraBuildData)(this)).TeamIcon.Length != 0)
					{
						num = 14;
						continue;
					}
					goto IL_01ea;
				case 12:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.TeamExtraBuildData)(this)).RankNameTextID));
					goto IL_008b;
				case 3:
					if (((Cfg.TeamExtraBuildData)(this)).Score != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0273;
				case 15:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 13:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.TeamExtraBuildData)(this)).Fans))));
					goto IL_0111;
				case 0:
					if (((Cfg.TeamExtraBuildData)(this)).RankNameTextID != 0)
					{
						num = 12;
						continue;
					}
					goto IL_008b;
				case 14:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.TeamExtraBuildData)(this)).TeamIcon));
					goto IL_01ea;
				default:
					num2 = 0;
					num2 += ((RepeatedField<Cfg.CharacterExtraBuildData>)(data_)).CalculateSize((FieldCodec<Cfg.CharacterExtraBuildData>)(_repeated_data_codec));
					if (((Cfg.TeamExtraBuildData)(this)).Fans != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0111;
				case 1:
					num2 += ((RepeatedField<Cfg.CellBuff>)(cellsData_)).CalculateSize((FieldCodec<Cfg.CellBuff>)(_repeated_cellsData_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(extraFeatures_)).CalculateSize((FieldCodec<int>)(_repeated_extraFeatures_codec))));
					if (((Cfg.TeamExtraBuildData)(this)).DisplayScore != 0)
					{
						num = 5;
						continue;
					}
					goto IL_034b;
				case 9:
					if (((Cfg.TeamExtraBuildData)(this)).RankLevel != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00ae;
				case 7:
					if (((Cfg.TeamExtraBuildData)(this)).TeamName.Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0168;
				case 6:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.TeamExtraBuildData)(this)).Score))));
						goto IL_0273;
					}
					IL_01ea:
					num = 0;
					continue;
					IL_00ae:
					num = 3;
					continue;
					IL_034b:
					num = 15;
					continue;
					IL_0111:
					num = 7;
					continue;
					IL_0273:
					num = 1;
					continue;
					IL_008b:
					num = 9;
					continue;
					IL_0168:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TeamExtraBuildData other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_17_default;
			__obf_state_17_10:
				((Cfg.TeamExtraBuildData)(this)).Score = (((Cfg.TeamExtraBuildData)(other)).Score);
				goto IL_0052;
			__obf_state_17_4:
				((RepeatedField<Cfg.CellBuff>)(cellsData_)).Add((IEnumerable<Cfg.CellBuff>)(other.cellsData_));
				((RepeatedField<int>)(extraFeatures_)).Add((IEnumerable<int>)(other.extraFeatures_));
				if (((Cfg.TeamExtraBuildData)(other)).DisplayScore != 0)
				{
					goto __obf_state_17_5;
				}
				goto IL_00ee;
			__obf_state_17_11:
				if (((Cfg.TeamExtraBuildData)(other)).Score != 0)
				{
					goto __obf_state_17_10;
				}
				goto IL_0052;
			__obf_state_17_2:
				if (((Cfg.TeamExtraBuildData)(other)).RankNameTextID != 0)
				{
					goto __obf_state_17_12;
				}
				goto IL_0211;
			__obf_state_17_5:
				((Cfg.TeamExtraBuildData)(this)).DisplayScore = (((Cfg.TeamExtraBuildData)(other)).DisplayScore);
				goto IL_00ee;
			__obf_state_17_12:
				((Cfg.TeamExtraBuildData)(this)).RankNameTextID = (((Cfg.TeamExtraBuildData)(other)).RankNameTextID);
				goto IL_0211;
			__obf_state_17_13:
				((Cfg.TeamExtraBuildData)(this)).TeamIcon = (string)(((Cfg.TeamExtraBuildData)(other)).TeamIcon);
				goto IL_0237;
			__obf_state_17_6:
				((Cfg.TeamExtraBuildData)(this)).TeamName = (string)(((Cfg.TeamExtraBuildData)(other)).TeamName);
				goto IL_01e7;
			__obf_state_17_8:
				if (((Cfg.TeamExtraBuildData)(other)).TeamIcon.Length != 0)
				{
					goto __obf_state_17_13;
				}
				goto IL_0237;
			__obf_state_17_default:
				((RepeatedField<Cfg.CharacterExtraBuildData>)(data_)).Add((IEnumerable<Cfg.CharacterExtraBuildData>)(other.data_));
				if (((Cfg.TeamExtraBuildData)(other)).Fans != 0)
				{
					goto __obf_state_17_7;
				}
				goto IL_01b7;
			__obf_state_17_3:
				if (((Cfg.TeamExtraBuildData)(other)).TeamName.Length != 0)
				{
					goto __obf_state_17_6;
				}
				goto IL_01e7;
			__obf_state_17_1:
				((Cfg.TeamExtraBuildData)(this)).RankLevel = (((Cfg.TeamExtraBuildData)(other)).RankLevel);
				goto IL_010b;
			__obf_state_17_14:
				if (((Cfg.TeamExtraBuildData)(other)).RankLevel != 0)
				{
					goto __obf_state_17_1;
				}
				goto IL_010b;
			__obf_state_17_7:
				((Cfg.TeamExtraBuildData)(this)).Fans = (((Cfg.TeamExtraBuildData)(other)).Fans);
				goto IL_01b7;
			__obf_state_17_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_010b:
				goto __obf_state_17_11;
			IL_01b7:
				goto __obf_state_17_3;
			IL_0052:
				goto __obf_state_17_4;
			IL_01e7:
				goto __obf_state_17_8;
			IL_0237:
				goto __obf_state_17_2;
			IL_00ee:
				goto __obf_state_17_0;
			IL_0211:
				goto __obf_state_17_14;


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
				int num = 9;
				while (true)
				{
					switch (num)
					{
					case 25:
						((Cfg.TeamExtraBuildData)(this)).TeamName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 13:
						if (num2 != (uint)16)
						{
							goto IL_00c7;
						}
						num = 22;
						continue;
					case 15:
						((Cfg.TeamExtraBuildData)(this)).DisplayScore = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 24:
						num = ((num2 != (uint)34) ? 4 : 25);
						continue;
					case 21:
						if (num2 != (uint)ExprUtility.Add((-1630708005), (1630708093)))
						{
							goto IL_00c7;
						}
						num = 15;
						continue;
					case 10:
						num = ((num2 > (uint)16) ? 24 : 5);
						continue;
					case 5:
						num = ((num2 != (uint)(10)) ? 13 : 6);
						continue;
					case 20:
						if (num2 == (uint)ExprUtility.Xor((568831901), (568831959)))
						{
							num = 3;
							continue;
						}
						goto IL_00c7;
					case 12:
						((Cfg.TeamExtraBuildData)(this)).RankNameTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((Cfg.TeamExtraBuildData)(this)).RankLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 22:
						((Cfg.TeamExtraBuildData)(this)).Fans = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						((Cfg.TeamExtraBuildData)(this)).Score = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if (num2 != (uint)82)
						{
							num = 21;
							continue;
						}
						goto IL_01ae;
					case 14:
						num = ((num2 != (uint)56) ? 18 : 11);
						continue;
					case 6:
						((RepeatedField<Cfg.CharacterExtraBuildData>)(data_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.CharacterExtraBuildData>)(_repeated_data_codec));
						break;
					case 4:
						num = ((num2 != (uint)(42)) ? 1 : 19);
						continue;
					case 18:
						num = ((num2 == (uint)64) ? 8 : 20);
						continue;
					default:
						num = ((num2 <= (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 10 : 17);
						continue;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 16;
							continue;
						}
						return;
					case 0:
						((RepeatedField<int>)(extraFeatures_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_extraFeatures_codec));
						break;
					case 1:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_00c7;
						}
						num = 12;
						continue;
					case 19:
						((Cfg.TeamExtraBuildData)(this)).TeamIcon = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 17:
						num = ((num2 > (uint)(0x21E7AF9D ^ 568831959)) ? 23 : 14);
						continue;
					case 23:
						if (num2 != (uint)80)
						{
							num = 7;
							continue;
						}
						goto IL_01ae;
					case 3:
						{
							((RepeatedField<Cfg.CellBuff>)(cellsData_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.CellBuff>)(_repeated_cellsData_codec));
							break;
						}
						IL_01ae:
						num = 0;
						continue;
						IL_00c7:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
