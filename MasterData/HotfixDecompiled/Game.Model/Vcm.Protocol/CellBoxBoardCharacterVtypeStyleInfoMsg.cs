namespace Vcm.Protocol
{
	public sealed class CellBoxBoardCharacterVtypeStyleInfoMsg : IMessage<CellBoxBoardCharacterVtypeStyleInfoMsg>, IMessage, IEquatable<CellBoxBoardCharacterVtypeStyleInfoMsg>, IDeepCloneable<CellBoxBoardCharacterVtypeStyleInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<CellBoxBoardCharacterVtypeStyleInfoMsg> _parser = new MessageParser<CellBoxBoardCharacterVtypeStyleInfoMsg>(() => new CellBoxBoardCharacterVtypeStyleInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int StyleIdFieldNumber = 1;

		private int styleId_;

		[DebuggerNonUserCode]
		public static MessageParser<CellBoxBoardCharacterVtypeStyleInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[100];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CellBoxBoardCharacterVtypeStyleInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int StyleId
		{
			get
			{
				return styleId_;
			}
			set
			{
				styleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CellBoxBoardCharacterVtypeStyleInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public CellBoxBoardCharacterVtypeStyleInfoMsg(CellBoxBoardCharacterVtypeStyleInfoMsg other)
			: this()
		{
			styleId_ = other.styleId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CellBoxBoardCharacterVtypeStyleInfoMsg Clone()
		{
			return new CellBoxBoardCharacterVtypeStyleInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CellBoxBoardCharacterVtypeStyleInfoMsg)(this)).Equals((CellBoxBoardCharacterVtypeStyleInfoMsg)(other as CellBoxBoardCharacterVtypeStyleInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(CellBoxBoardCharacterVtypeStyleInfoMsg other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((CellBoxBoardCharacterVtypeStyleInfoMsg)(this)).StyleId != ((CellBoxBoardCharacterVtypeStyleInfoMsg)(other)).StyleId) ? 2 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 5:
					num = ((other == this) ? 1 : 4);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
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
				case 2:
					num2 ^= ((CellBoxBoardCharacterVtypeStyleInfoMsg)(this)).StyleId.GetHashCode();
					goto IL_0050;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CellBoxBoardCharacterVtypeStyleInfoMsg)(this)).StyleId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0050;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0050:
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
						goto __obf_state_201_default;
			__obf_state_201_2:
				if (_unknownFields != null)
				{
					goto __obf_state_201_1;
				}
				return;
			__obf_state_201_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CellBoxBoardCharacterVtypeStyleInfoMsg)(this)).StyleId));
				goto IL_0028;
			__obf_state_201_default:
				if (((CellBoxBoardCharacterVtypeStyleInfoMsg)(this)).StyleId != 0)
				{
					goto __obf_state_201_0;
				}
				goto IL_0028;
			__obf_state_201_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0028:
				goto __obf_state_201_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((CellBoxBoardCharacterVtypeStyleInfoMsg)(this)).StyleId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0049;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((CellBoxBoardCharacterVtypeStyleInfoMsg)(this)).StyleId))))));
						goto IL_0049;
					}
					IL_0049:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CellBoxBoardCharacterVtypeStyleInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_202_default;
			__obf_state_202_1:
				((CellBoxBoardCharacterVtypeStyleInfoMsg)(this)).StyleId = (((CellBoxBoardCharacterVtypeStyleInfoMsg)(other)).StyleId);
				goto IL_0035;
			__obf_state_202_default:
				if (((CellBoxBoardCharacterVtypeStyleInfoMsg)(other)).StyleId != 0)
				{
					goto __obf_state_202_1;
				}
				goto IL_0035;
			__obf_state_202_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0035:
				goto __obf_state_202_2;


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
					case 1:
						((CellBoxBoardCharacterVtypeStyleInfoMsg)(this)).StyleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 0);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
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
