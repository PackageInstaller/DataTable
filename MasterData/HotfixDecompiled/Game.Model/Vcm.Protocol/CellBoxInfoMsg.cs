namespace Vcm.Protocol
{
	public sealed class CellBoxInfoMsg : IMessage<CellBoxInfoMsg>, IMessage, IEquatable<CellBoxInfoMsg>, IDeepCloneable<CellBoxInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<CellBoxInfoMsg> _parser = new MessageParser<CellBoxInfoMsg>(() => new CellBoxInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int TeamNameFieldNumber = 1;

		private string teamName_ = "";

		public const int SelectBoardInstanceIdFieldNumber = 2;

		private int selectBoardInstanceId_;

		public const int LabelListFieldNumber = 11;

		private static readonly FieldCodec<string> _repeated_labelList_codec = FieldCodec.ForString(((uint)90));

		private readonly RepeatedField<string> labelList_ = new RepeatedField<string>();

		public const int ChessListFieldNumber = 12;

		private static readonly FieldCodec<CellBoxChessInfoMsg> _repeated_chessList_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<CellBoxChessInfoMsg>)(CellBoxChessInfoMsg.Parser));

		private readonly RepeatedField<CellBoxChessInfoMsg> chessList_ = new RepeatedField<CellBoxChessInfoMsg>();

		public const int CharacterListFieldNumber = 13;

		private static readonly FieldCodec<CellBoxCharacterInfoMsg> _repeated_characterList_codec = FieldCodec.ForMessage(((uint)106), (MessageParser<CellBoxCharacterInfoMsg>)(CellBoxCharacterInfoMsg.Parser));

		private readonly RepeatedField<CellBoxCharacterInfoMsg> characterList_ = new RepeatedField<CellBoxCharacterInfoMsg>();

		public const int BoardListFieldNumber = 14;

		private static readonly FieldCodec<CellBoxBoardInfoMsg> _repeated_boardList_codec = FieldCodec.ForMessage(((uint)(114)), (MessageParser<CellBoxBoardInfoMsg>)(CellBoxBoardInfoMsg.Parser));

		private readonly RepeatedField<CellBoxBoardInfoMsg> boardList_ = new RepeatedField<CellBoxBoardInfoMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<CellBoxInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[109];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CellBoxInfoMsg.Descriptor;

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
		public int SelectBoardInstanceId
		{
			get
			{
				return selectBoardInstanceId_;
			}
			set
			{
				selectBoardInstanceId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<string> LabelList => labelList_;

		[DebuggerNonUserCode]
		public RepeatedField<CellBoxChessInfoMsg> ChessList => chessList_;

		[DebuggerNonUserCode]
		public RepeatedField<CellBoxCharacterInfoMsg> CharacterList => characterList_;

		[DebuggerNonUserCode]
		public RepeatedField<CellBoxBoardInfoMsg> BoardList => boardList_;

		[DebuggerNonUserCode]
		public CellBoxInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public CellBoxInfoMsg(CellBoxInfoMsg other)
			: this()
		{
			teamName_ = other.teamName_;
			selectBoardInstanceId_ = other.selectBoardInstanceId_;
			labelList_ = ((RepeatedField<string>)(other.labelList_)).Clone();
			chessList_ = ((RepeatedField<CellBoxChessInfoMsg>)(other.chessList_)).Clone();
			characterList_ = ((RepeatedField<CellBoxCharacterInfoMsg>)(other.characterList_)).Clone();
			boardList_ = ((RepeatedField<CellBoxBoardInfoMsg>)(other.boardList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CellBoxInfoMsg Clone()
		{
			return new CellBoxInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CellBoxInfoMsg)(this)).Equals((CellBoxInfoMsg)(other as CellBoxInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(CellBoxInfoMsg other)
		{
			int num = ((other == null) ? 7 : 4);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((CellBoxInfoMsg)(this)).TeamName != ((CellBoxInfoMsg)(other)).TeamName) ? 15 : 13);
					break;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other == this) ? 2 : 3);
					break;
				case 1:
					num = (((RepeatedField<string>)(labelList_)).Equals((RepeatedField<string>)(other.labelList_)) ? 10 : 0);
					break;
				case 10:
					num = ((!((RepeatedField<CellBoxChessInfoMsg>)(chessList_)).Equals((RepeatedField<CellBoxChessInfoMsg>)(other.chessList_))) ? 8 : 5);
					break;
				case 13:
					num = ((((CellBoxInfoMsg)(this)).SelectBoardInstanceId == ((CellBoxInfoMsg)(other)).SelectBoardInstanceId) ? 1 : 14);
					break;
				case 8:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((!((RepeatedField<CellBoxCharacterInfoMsg>)(characterList_)).Equals((RepeatedField<CellBoxCharacterInfoMsg>)(other.characterList_))) ? 9 : 11);
					break;
				case 11:
					num = (((RepeatedField<CellBoxBoardInfoMsg>)(boardList_)).Equals((RepeatedField<CellBoxBoardInfoMsg>)(other.boardList_)) ? 6 : 12);
					break;
				case 6:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((CellBoxInfoMsg)(this)).SelectBoardInstanceId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0071;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CellBoxInfoMsg)(this)).TeamName.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0026;
				case 5:
					num2 ^= ((CellBoxInfoMsg)(this)).SelectBoardInstanceId.GetHashCode();
					goto IL_0071;
				case 0:
					num2 ^= ((CellBoxInfoMsg)(this)).TeamName.GetHashCode();
					goto IL_0026;
				case 1:
					num2 ^= labelList_.GetHashCode();
					num2 ^= chessList_.GetHashCode();
					num2 ^= characterList_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (boardList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0071:
					num = 1;
					continue;
					IL_0026:
					num = 3;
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
						goto __obf_state_219_default;
			__obf_state_219_3:
				((RepeatedField<string>)(labelList_)).WriteTo(ref output, (FieldCodec<string>)(_repeated_labelList_codec));
				((RepeatedField<CellBoxChessInfoMsg>)(chessList_)).WriteTo(ref output, (FieldCodec<CellBoxChessInfoMsg>)(_repeated_chessList_codec));
				((RepeatedField<CellBoxCharacterInfoMsg>)(characterList_)).WriteTo(ref output, (FieldCodec<CellBoxCharacterInfoMsg>)(_repeated_characterList_codec));
				((RepeatedField<CellBoxBoardInfoMsg>)(boardList_)).WriteTo(ref output, (FieldCodec<CellBoxBoardInfoMsg>)(_repeated_boardList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_219_0;
				}
				return;
			__obf_state_219_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CellBoxInfoMsg)(this)).TeamName));
				goto IL_0127;
			__obf_state_219_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CellBoxInfoMsg)(this)).SelectBoardInstanceId));
				goto IL_0091;
			__obf_state_219_default:
				if (((CellBoxInfoMsg)(this)).TeamName.Length != 0)
				{
					goto __obf_state_219_5;
				}
				goto IL_0127;
			__obf_state_219_4:
				if (((CellBoxInfoMsg)(this)).SelectBoardInstanceId != 0)
				{
					goto __obf_state_219_2;
				}
				goto IL_0091;
			__obf_state_219_0:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0127:
				goto __obf_state_219_4;
			IL_0091:
				goto __obf_state_219_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += ((RepeatedField<string>)(labelList_)).CalculateSize((FieldCodec<string>)(_repeated_labelList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<CellBoxChessInfoMsg>)(chessList_)).CalculateSize((FieldCodec<CellBoxChessInfoMsg>)(_repeated_chessList_codec))));
					num2 += ((RepeatedField<CellBoxCharacterInfoMsg>)(characterList_)).CalculateSize((FieldCodec<CellBoxCharacterInfoMsg>)(_repeated_characterList_codec));
					num2 += ((RepeatedField<CellBoxBoardInfoMsg>)(boardList_)).CalculateSize((FieldCodec<CellBoxBoardInfoMsg>)(_repeated_boardList_codec));
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((CellBoxInfoMsg)(this)).TeamName.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0039;
				case 4:
					if (((CellBoxInfoMsg)(this)).SelectBoardInstanceId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0029;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CellBoxInfoMsg)(this)).TeamName));
					goto IL_0039;
				case 2:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CellBoxInfoMsg)(this)).SelectBoardInstanceId))));
						goto IL_0029;
					}
					IL_0039:
					num = 4;
					continue;
					IL_0029:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CellBoxInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_220_default;
			__obf_state_220_1:
				if (((CellBoxInfoMsg)(other)).SelectBoardInstanceId != 0)
				{
					goto __obf_state_220_3;
				}
				goto IL_0041;
			__obf_state_220_3:
				((CellBoxInfoMsg)(this)).SelectBoardInstanceId = (((CellBoxInfoMsg)(other)).SelectBoardInstanceId);
				goto IL_0041;
			__obf_state_220_0:
				((CellBoxInfoMsg)(this)).TeamName = (string)(((CellBoxInfoMsg)(other)).TeamName);
				goto IL_0025;
			__obf_state_220_default:
				if (((CellBoxInfoMsg)(other)).TeamName.Length != 0)
				{
					goto __obf_state_220_0;
				}
				goto IL_0025;
			__obf_state_220_2:
				{
					((RepeatedField<string>)(labelList_)).Add((IEnumerable<string>)(other.labelList_));
					((RepeatedField<CellBoxChessInfoMsg>)(chessList_)).Add((IEnumerable<CellBoxChessInfoMsg>)(other.chessList_));
					((RepeatedField<CellBoxCharacterInfoMsg>)(characterList_)).Add((IEnumerable<CellBoxCharacterInfoMsg>)(other.characterList_));
					((RepeatedField<CellBoxBoardInfoMsg>)(boardList_)).Add((IEnumerable<CellBoxBoardInfoMsg>)(other.boardList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0041:
				goto __obf_state_220_2;
			IL_0025:
				goto __obf_state_220_1;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 13:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 14:
						num = ((num2 != (uint)98) ? 7 : 12);
						continue;
					default:
						num = ((num2 > (uint)90) ? 14 : 10);
						continue;
					case 1:
						if (num2 != (uint)(114))
						{
							goto IL_007c;
						}
						num = 6;
						continue;
					case 10:
						num = ((num2 != (uint)(10)) ? 5 : 4);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 12:
						((RepeatedField<CellBoxChessInfoMsg>)(chessList_)).AddEntriesFrom(ref input, (FieldCodec<CellBoxChessInfoMsg>)(_repeated_chessList_codec));
						break;
					case 0:
						if (num2 == (uint)90)
						{
							num = 8;
							continue;
						}
						goto IL_007c;
					case 5:
						num = ((num2 != (uint)16) ? 0 : 9);
						continue;
					case 8:
						((RepeatedField<string>)(labelList_)).AddEntriesFrom(ref input, (FieldCodec<string>)(_repeated_labelList_codec));
						break;
					case 7:
						num = ((num2 != (uint)106) ? 1 : 11);
						continue;
					case 4:
						((CellBoxInfoMsg)(this)).TeamName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 9:
						((CellBoxInfoMsg)(this)).SelectBoardInstanceId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((RepeatedField<CellBoxCharacterInfoMsg>)(characterList_)).AddEntriesFrom(ref input, (FieldCodec<CellBoxCharacterInfoMsg>)(_repeated_characterList_codec));
						break;
					case 6:
						{
							((RepeatedField<CellBoxBoardInfoMsg>)(boardList_)).AddEntriesFrom(ref input, (FieldCodec<CellBoxBoardInfoMsg>)(_repeated_boardList_codec));
							break;
						}
						IL_007c:
						num = 13;
						continue;
					}
					break;
				}
			}
		}
	}
}
