namespace Vcm.Protocol
{
	public sealed class CellBoxBoardInfoMsg : IMessage<CellBoxBoardInfoMsg>, IMessage, IEquatable<CellBoxBoardInfoMsg>, IDeepCloneable<CellBoxBoardInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<CellBoxBoardInfoMsg> _parser = new MessageParser<CellBoxBoardInfoMsg>(() => new CellBoxBoardInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int BoardIdFieldNumber = 1;

		private int boardId_;

		public const int InstanceIdFieldNumber = 2;

		private int instanceId_;

		public const int ChessListFieldNumber = 11;

		private static readonly FieldCodec<CellBoxBoardChessInfoMsg> _repeated_chessList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<CellBoxBoardChessInfoMsg>)(CellBoxBoardChessInfoMsg.Parser));

		private readonly RepeatedField<CellBoxBoardChessInfoMsg> chessList_ = new RepeatedField<CellBoxBoardChessInfoMsg>();

		public const int CharacterListFieldNumber = 12;

		private static readonly FieldCodec<CellBoxBoardCharacterInfoMsg> _repeated_characterList_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<CellBoxBoardCharacterInfoMsg>)(CellBoxBoardCharacterInfoMsg.Parser));

		private readonly RepeatedField<CellBoxBoardCharacterInfoMsg> characterList_ = new RepeatedField<CellBoxBoardCharacterInfoMsg>();

		public const int UnlockCellListFieldNumber = 13;

		private static readonly FieldCodec<CellBoxBoardChessPostionInfoMsg> _repeated_unlockCellList_codec = FieldCodec.ForMessage(((uint)106), (MessageParser<CellBoxBoardChessPostionInfoMsg>)(CellBoxBoardChessPostionInfoMsg.Parser));

		private readonly RepeatedField<CellBoxBoardChessPostionInfoMsg> unlockCellList_ = new RepeatedField<CellBoxBoardChessPostionInfoMsg>();

		public const int FeatureListFieldNumber = 14;

		private static readonly FieldCodec<int> _repeated_featureList_codec = FieldCodec.ForInt32(((uint)(114)));

		private readonly RepeatedField<int> featureList_ = new RepeatedField<int>();

		public const int TacticListFieldNumber = 15;

		private static readonly FieldCodec<int> _repeated_tacticList_codec = FieldCodec.ForInt32(((uint)(122)));

		private readonly RepeatedField<int> tacticList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<CellBoxBoardInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[106];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CellBoxBoardInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int BoardId
		{
			get
			{
				return boardId_;
			}
			set
			{
				boardId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InstanceId
		{
			get
			{
				return instanceId_;
			}
			set
			{
				instanceId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<CellBoxBoardChessInfoMsg> ChessList => chessList_;

		[DebuggerNonUserCode]
		public RepeatedField<CellBoxBoardCharacterInfoMsg> CharacterList => characterList_;

		[DebuggerNonUserCode]
		public RepeatedField<CellBoxBoardChessPostionInfoMsg> UnlockCellList => unlockCellList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> FeatureList => featureList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> TacticList => tacticList_;

		[DebuggerNonUserCode]
		public CellBoxBoardInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public CellBoxBoardInfoMsg(CellBoxBoardInfoMsg other)
			: this()
		{
			boardId_ = other.boardId_;
			instanceId_ = other.instanceId_;
			chessList_ = ((RepeatedField<CellBoxBoardChessInfoMsg>)(other.chessList_)).Clone();
			characterList_ = ((RepeatedField<CellBoxBoardCharacterInfoMsg>)(other.characterList_)).Clone();
			unlockCellList_ = ((RepeatedField<CellBoxBoardChessPostionInfoMsg>)(other.unlockCellList_)).Clone();
			featureList_ = ((RepeatedField<int>)(other.featureList_)).Clone();
			tacticList_ = ((RepeatedField<int>)(other.tacticList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CellBoxBoardInfoMsg Clone()
		{
			return new CellBoxBoardInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CellBoxBoardInfoMsg)(this)).Equals((CellBoxBoardInfoMsg)(other as CellBoxBoardInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(CellBoxBoardInfoMsg other)
		{
			int num = ((other == null) ? 0 : 11);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((((CellBoxBoardInfoMsg)(this)).BoardId == ((CellBoxBoardInfoMsg)(other)).BoardId) ? 1 : 7);
					break;
				case 4:
					return (byte)(0) != 0;
				case 9:
					num = ((!((RepeatedField<CellBoxBoardChessPostionInfoMsg>)(unlockCellList_)).Equals((RepeatedField<CellBoxBoardChessPostionInfoMsg>)(other.unlockCellList_))) ? 12 : 14);
					break;
				case 15:
					return (byte)(0) != 0;
				case 10:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 16:
					return (byte)(0) != 0;
				case 17:
					num = ((!((RepeatedField<CellBoxBoardCharacterInfoMsg>)(characterList_)).Equals((RepeatedField<CellBoxBoardCharacterInfoMsg>)(other.characterList_))) ? 15 : 9);
					break;
				case 11:
					num = ((other == this) ? 10 : 8);
					break;
				case 3:
					num = (((RepeatedField<CellBoxBoardChessInfoMsg>)(chessList_)).Equals((RepeatedField<CellBoxBoardChessInfoMsg>)(other.chessList_)) ? 17 : 5);
					break;
				case 1:
					num = ((((CellBoxBoardInfoMsg)(this)).InstanceId == ((CellBoxBoardInfoMsg)(other)).InstanceId) ? 3 : 16);
					break;
				case 2:
					return (byte)(0) != 0;
				case 14:
					num = ((!((RepeatedField<int>)(featureList_)).Equals((RepeatedField<int>)(other.featureList_))) ? 4 : 13);
					break;
				case 5:
					return (byte)(0) != 0;
				case 13:
					num = ((!((RepeatedField<int>)(tacticList_)).Equals((RepeatedField<int>)(other.tacticList_))) ? 2 : 6);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					return (byte)(0) != 0;
				case 6:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					num2 ^= ((CellBoxBoardInfoMsg)(this)).InstanceId.GetHashCode();
					goto IL_007d;
				case 5:
					num2 ^= ((CellBoxBoardInfoMsg)(this)).BoardId.GetHashCode();
					goto IL_0085;
				default:
					num2 = 1;
					if (((CellBoxBoardInfoMsg)(this)).BoardId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0085;
				case 2:
					if (((CellBoxBoardInfoMsg)(this)).InstanceId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_007d;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (chessList_.GetHashCode()));
						num2 ^= characterList_.GetHashCode();
						num2 ^= unlockCellList_.GetHashCode();
						num2 ^= featureList_.GetHashCode();
						num2 ^= tacticList_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_007d:
					num = 0;
					continue;
					IL_0085:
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
						goto __obf_state_213_default;
			__obf_state_213_0:
				((RepeatedField<CellBoxBoardChessInfoMsg>)(chessList_)).WriteTo(ref output, (FieldCodec<CellBoxBoardChessInfoMsg>)(_repeated_chessList_codec));
				((RepeatedField<CellBoxBoardCharacterInfoMsg>)(characterList_)).WriteTo(ref output, (FieldCodec<CellBoxBoardCharacterInfoMsg>)(_repeated_characterList_codec));
				((RepeatedField<CellBoxBoardChessPostionInfoMsg>)(unlockCellList_)).WriteTo(ref output, (FieldCodec<CellBoxBoardChessPostionInfoMsg>)(_repeated_unlockCellList_codec));
				((RepeatedField<int>)(featureList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_featureList_codec));
				((RepeatedField<int>)(tacticList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_tacticList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_213_4;
				}
				return;
			__obf_state_213_2:
				if (((CellBoxBoardInfoMsg)(this)).InstanceId != 0)
				{
					goto __obf_state_213_1;
				}
				goto IL_00e9;
			__obf_state_213_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CellBoxBoardInfoMsg)(this)).BoardId));
				goto IL_0132;
			__obf_state_213_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CellBoxBoardInfoMsg)(this)).InstanceId));
				goto IL_00e9;
			__obf_state_213_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_213_default:
				{
					if (((CellBoxBoardInfoMsg)(this)).BoardId != 0)
					{
						goto __obf_state_213_5;
					}
					goto IL_0132;
				}
			IL_00e9:
				goto __obf_state_213_0;
			IL_0132:
				goto __obf_state_213_2;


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
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					if (((CellBoxBoardInfoMsg)(this)).InstanceId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00c9;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CellBoxBoardInfoMsg)(this)).InstanceId))));
					goto IL_00c9;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CellBoxBoardInfoMsg)(this)).BoardId));
					goto IL_00d4;
				case 3:
					num2 = ExprUtility.Add((num2), (((RepeatedField<CellBoxBoardChessInfoMsg>)(chessList_)).CalculateSize((FieldCodec<CellBoxBoardChessInfoMsg>)(_repeated_chessList_codec))));
					num2 += ((RepeatedField<CellBoxBoardCharacterInfoMsg>)(characterList_)).CalculateSize((FieldCodec<CellBoxBoardCharacterInfoMsg>)(_repeated_characterList_codec));
					num2 += ((RepeatedField<CellBoxBoardChessPostionInfoMsg>)(unlockCellList_)).CalculateSize((FieldCodec<CellBoxBoardChessPostionInfoMsg>)(_repeated_unlockCellList_codec));
					num2 += ((RepeatedField<int>)(featureList_)).CalculateSize((FieldCodec<int>)(_repeated_featureList_codec));
					num2 += ((RepeatedField<int>)(tacticList_)).CalculateSize((FieldCodec<int>)(_repeated_tacticList_codec));
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (((CellBoxBoardInfoMsg)(this)).BoardId != 0)
						{
							num = 0;
							continue;
						}
						goto IL_00d4;
					}
					IL_00c9:
					num = 3;
					continue;
					IL_00d4:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CellBoxBoardInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_214_default;
			__obf_state_214_2:
				((CellBoxBoardInfoMsg)(this)).BoardId = (((CellBoxBoardInfoMsg)(other)).BoardId);
				goto IL_0024;
			__obf_state_214_0:
				if (((CellBoxBoardInfoMsg)(other)).InstanceId != 0)
				{
					goto __obf_state_214_3;
				}
				goto IL_0054;
			__obf_state_214_3:
				((CellBoxBoardInfoMsg)(this)).InstanceId = (((CellBoxBoardInfoMsg)(other)).InstanceId);
				goto IL_0054;
			__obf_state_214_default:
				if (((CellBoxBoardInfoMsg)(other)).BoardId != 0)
				{
					goto __obf_state_214_2;
				}
				goto IL_0024;
			__obf_state_214_1:
				{
					((RepeatedField<CellBoxBoardChessInfoMsg>)(chessList_)).Add((IEnumerable<CellBoxBoardChessInfoMsg>)(other.chessList_));
					((RepeatedField<CellBoxBoardCharacterInfoMsg>)(characterList_)).Add((IEnumerable<CellBoxBoardCharacterInfoMsg>)(other.characterList_));
					((RepeatedField<CellBoxBoardChessPostionInfoMsg>)(unlockCellList_)).Add((IEnumerable<CellBoxBoardChessPostionInfoMsg>)(other.unlockCellList_));
					((RepeatedField<int>)(featureList_)).Add((IEnumerable<int>)(other.featureList_));
					((RepeatedField<int>)(tacticList_)).Add((IEnumerable<int>)(other.tacticList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_214_0;
			IL_0054:
				goto __obf_state_214_1;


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
				int num = 20;
				while (true)
				{
					switch (num)
					{
					case 15:
						num = ((num2 > (uint)(112)) ? 17 : 4);
						continue;
					case 18:
						num = ((num2 <= (uint)16) ? 2 : 8);
						continue;
					case 10:
						if (num2 == (uint)98)
						{
							num = 19;
							continue;
						}
						goto IL_00e0;
					case 1:
						((RepeatedField<CellBoxBoardChessPostionInfoMsg>)(unlockCellList_)).AddEntriesFrom(ref input, (FieldCodec<CellBoxBoardChessPostionInfoMsg>)(_repeated_unlockCellList_codec));
						break;
					case 5:
						((RepeatedField<int>)(tacticList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_tacticList_codec));
						break;
					case 3:
						((RepeatedField<CellBoxBoardChessInfoMsg>)(chessList_)).AddEntriesFrom(ref input, (FieldCodec<CellBoxBoardChessInfoMsg>)(_repeated_chessList_codec));
						break;
					case 12:
						((CellBoxBoardInfoMsg)(this)).BoardId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 != (uint)8) ? 7 : 12);
						continue;
					case 14:
						if (num2 != (uint)(122))
						{
							goto IL_00e0;
						}
						goto IL_018a;
					default:
						num = ((num2 <= (uint)98) ? 18 : 15);
						continue;
					case 19:
						((RepeatedField<CellBoxBoardCharacterInfoMsg>)(characterList_)).AddEntriesFrom(ref input, (FieldCodec<CellBoxBoardCharacterInfoMsg>)(_repeated_characterList_codec));
						break;
					case 13:
						if (num2 != (uint)ExprUtility.Add((-171522565), (171522685)))
						{
							num = 14;
							continue;
						}
						goto IL_018a;
					case 0:
						((CellBoxBoardInfoMsg)(this)).InstanceId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if (num2 != (uint)16)
						{
							goto IL_00e0;
						}
						num = 0;
						continue;
					case 4:
						num = ((num2 == (uint)106) ? 1 : 9);
						continue;
					case 9:
						if (num2 != (uint)(112))
						{
							goto IL_00e0;
						}
						goto IL_02ce;
					case 20:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 11;
							continue;
						}
						return;
					case 17:
						if (num2 != (uint)ExprUtility.Add((1108619749), (-1108619635)))
						{
							num = 13;
							continue;
						}
						goto IL_02ce;
					case 6:
						((RepeatedField<int>)(featureList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_featureList_codec));
						break;
					case 8:
						num = ((num2 == (uint)90) ? 3 : 10);
						continue;
					case 16:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_018a:
						num = 5;
						continue;
						IL_02ce:
						num = 6;
						continue;
						IL_00e0:
						num = 16;
						continue;
					}
					break;
				}
			}
		}
	}
}
