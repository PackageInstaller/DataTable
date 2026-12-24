namespace Vcm.Protocol
{
	public sealed class ZoneCultivateSaveChessCardInfoMsg : IMessage<ZoneCultivateSaveChessCardInfoMsg>, IMessage, IEquatable<ZoneCultivateSaveChessCardInfoMsg>, IDeepCloneable<ZoneCultivateSaveChessCardInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateSaveChessCardInfoMsg> _parser = new MessageParser<ZoneCultivateSaveChessCardInfoMsg>(() => new ZoneCultivateSaveChessCardInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int ChessBagIdFieldNumber = 1;

		private int chessBagId_;

		public const int ChessDetailListFieldNumber = 2;

		private static readonly FieldCodec<ZoneCultivateSaveChessCardDetailMsg> _repeated_chessDetailList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneCultivateSaveChessCardDetailMsg>)(ZoneCultivateSaveChessCardDetailMsg.Parser));

		private readonly RepeatedField<ZoneCultivateSaveChessCardDetailMsg> chessDetailList_ = new RepeatedField<ZoneCultivateSaveChessCardDetailMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateSaveChessCardInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Xor((399458781), (399458647))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateSaveChessCardInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int ChessBagId
		{
			get
			{
				return chessBagId_;
			}
			set
			{
				chessBagId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateSaveChessCardDetailMsg> ChessDetailList => chessDetailList_;

		[DebuggerNonUserCode]
		public ZoneCultivateSaveChessCardInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSaveChessCardInfoMsg(ZoneCultivateSaveChessCardInfoMsg other)
			: this()
		{
			chessBagId_ = other.chessBagId_;
			chessDetailList_ = ((RepeatedField<ZoneCultivateSaveChessCardDetailMsg>)(other.chessDetailList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSaveChessCardInfoMsg Clone()
		{
			return new ZoneCultivateSaveChessCardInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateSaveChessCardInfoMsg)(this)).Equals((ZoneCultivateSaveChessCardInfoMsg)(other as ZoneCultivateSaveChessCardInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateSaveChessCardInfoMsg other)
		{
			int num = ((other == null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 0:
					num = (((RepeatedField<ZoneCultivateSaveChessCardDetailMsg>)(chessDetailList_)).Equals((RepeatedField<ZoneCultivateSaveChessCardDetailMsg>)(other.chessDetailList_)) ? 3 : 2);
					break;
				case 7:
					return (byte)(1) != 0;
				case 5:
					num = ((other != this) ? 4 : 7);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((ZoneCultivateSaveChessCardInfoMsg)(this)).ChessBagId == ((ZoneCultivateSaveChessCardInfoMsg)(other)).ChessBagId) ? 0 : 6);
					break;
				case 3:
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
				case 0:
					num2 ^= chessDetailList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((ZoneCultivateSaveChessCardInfoMsg)(this)).ChessBagId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0036;
				case 1:
					{
						num2 ^= ((ZoneCultivateSaveChessCardInfoMsg)(this)).ChessBagId.GetHashCode();
						goto IL_0036;
					}
					IL_0036:
					num = 0;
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
						goto __obf_state_811_default;
			__obf_state_811_2:
				((RepeatedField<ZoneCultivateSaveChessCardDetailMsg>)(chessDetailList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateSaveChessCardDetailMsg>)(_repeated_chessDetailList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_811_3;
				}
				return;
			__obf_state_811_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_811_default:
				if (((ZoneCultivateSaveChessCardInfoMsg)(this)).ChessBagId != 0)
				{
					goto __obf_state_811_1;
				}
				goto IL_0088;
			__obf_state_811_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateSaveChessCardInfoMsg)(this)).ChessBagId));
					goto IL_0088;
				}
			IL_0088:
				goto __obf_state_811_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((ZoneCultivateSaveChessCardInfoMsg)(this)).ChessBagId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_001e;
				case 2:
					num2 += ((RepeatedField<ZoneCultivateSaveChessCardDetailMsg>)(chessDetailList_)).CalculateSize((FieldCodec<ZoneCultivateSaveChessCardDetailMsg>)(_repeated_chessDetailList_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateSaveChessCardInfoMsg)(this)).ChessBagId))));
						goto IL_001e;
					}
					IL_001e:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateSaveChessCardInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_812_default;
			__obf_state_812_default:
				if (((ZoneCultivateSaveChessCardInfoMsg)(other)).ChessBagId != 0)
				{
					goto __obf_state_812_1;
				}
				goto IL_0059;
			__obf_state_812_1:
				((ZoneCultivateSaveChessCardInfoMsg)(this)).ChessBagId = (((ZoneCultivateSaveChessCardInfoMsg)(other)).ChessBagId);
				goto IL_0059;
			__obf_state_812_2:
				{
					((RepeatedField<ZoneCultivateSaveChessCardDetailMsg>)(chessDetailList_)).Add((IEnumerable<ZoneCultivateSaveChessCardDetailMsg>)(other.chessDetailList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_812_2;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 0:
						((RepeatedField<ZoneCultivateSaveChessCardDetailMsg>)(chessDetailList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateSaveChessCardDetailMsg>)(_repeated_chessDetailList_codec));
						break;
					case 5:
						((ZoneCultivateSaveChessCardInfoMsg)(this)).ChessBagId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 1 : 5);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 != (uint)18) ? 2 : 0);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
