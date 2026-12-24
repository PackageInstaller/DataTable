namespace Vcm.Protocol
{
	public sealed class CellBoxBoardCharacterVtypeInfoMsg : IMessage<CellBoxBoardCharacterVtypeInfoMsg>, IMessage, IEquatable<CellBoxBoardCharacterVtypeInfoMsg>, IDeepCloneable<CellBoxBoardCharacterVtypeInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<CellBoxBoardCharacterVtypeInfoMsg> _parser = new MessageParser<CellBoxBoardCharacterVtypeInfoMsg>(() => new CellBoxBoardCharacterVtypeInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int VtypeIdFieldNumber = 1;

		private int vtypeId_;

		public const int SelectStyleIdFieldNumber = 2;

		private int selectStyleId_;

		public const int StyleListFieldNumber = 11;

		private static readonly FieldCodec<CellBoxBoardCharacterVtypeStyleInfoMsg> _repeated_styleList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<CellBoxBoardCharacterVtypeStyleInfoMsg>)(CellBoxBoardCharacterVtypeStyleInfoMsg.Parser));

		private readonly RepeatedField<CellBoxBoardCharacterVtypeStyleInfoMsg> styleList_ = new RepeatedField<CellBoxBoardCharacterVtypeStyleInfoMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<CellBoxBoardCharacterVtypeInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[101];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CellBoxBoardCharacterVtypeInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int VtypeId
		{
			get
			{
				return vtypeId_;
			}
			set
			{
				vtypeId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SelectStyleId
		{
			get
			{
				return selectStyleId_;
			}
			set
			{
				selectStyleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<CellBoxBoardCharacterVtypeStyleInfoMsg> StyleList => styleList_;

		[DebuggerNonUserCode]
		public CellBoxBoardCharacterVtypeInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public CellBoxBoardCharacterVtypeInfoMsg(CellBoxBoardCharacterVtypeInfoMsg other)
			: this()
		{
			vtypeId_ = other.vtypeId_;
			selectStyleId_ = other.selectStyleId_;
			styleList_ = ((RepeatedField<CellBoxBoardCharacterVtypeStyleInfoMsg>)(other.styleList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CellBoxBoardCharacterVtypeInfoMsg Clone()
		{
			return new CellBoxBoardCharacterVtypeInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CellBoxBoardCharacterVtypeInfoMsg)(this)).Equals((CellBoxBoardCharacterVtypeInfoMsg)(other as CellBoxBoardCharacterVtypeInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(CellBoxBoardCharacterVtypeInfoMsg other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((CellBoxBoardCharacterVtypeInfoMsg)(this)).VtypeId != ((CellBoxBoardCharacterVtypeInfoMsg)(other)).VtypeId) ? 2 : 7);
					break;
				case 8:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 7:
					num = ((((CellBoxBoardCharacterVtypeInfoMsg)(this)).SelectStyleId != ((CellBoxBoardCharacterVtypeInfoMsg)(other)).SelectStyleId) ? 4 : 3);
					break;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = ((other != this) ? 0 : 6);
					break;
				case 2:
					return (byte)(0) != 0;
				case 3:
					num = (((RepeatedField<CellBoxBoardCharacterVtypeStyleInfoMsg>)(styleList_)).Equals((RepeatedField<CellBoxBoardCharacterVtypeStyleInfoMsg>)(other.styleList_)) ? 9 : 8);
					break;
				default:
					return (byte)(0) != 0;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= ((CellBoxBoardCharacterVtypeInfoMsg)(this)).SelectStyleId.GetHashCode();
					goto IL_00d9;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (((CellBoxBoardCharacterVtypeInfoMsg)(this)).SelectStyleId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00d9;
				default:
					num2 = 1;
					if (((CellBoxBoardCharacterVtypeInfoMsg)(this)).VtypeId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_002e;
				case 2:
					num2 ^= styleList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					{
						num2 ^= ((CellBoxBoardCharacterVtypeInfoMsg)(this)).VtypeId.GetHashCode();
						goto IL_002e;
					}
					IL_002e:
					num = 5;
					continue;
					IL_00d9:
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
						goto __obf_state_203_default;
			__obf_state_203_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CellBoxBoardCharacterVtypeInfoMsg)(this)).SelectStyleId));
				goto IL_00ea;
			__obf_state_203_5:
				((RepeatedField<CellBoxBoardCharacterVtypeStyleInfoMsg>)(styleList_)).WriteTo(ref output, (FieldCodec<CellBoxBoardCharacterVtypeStyleInfoMsg>)(_repeated_styleList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_203_3;
				}
				return;
			__obf_state_203_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CellBoxBoardCharacterVtypeInfoMsg)(this)).VtypeId));
				goto IL_0029;
			__obf_state_203_default:
				if (((CellBoxBoardCharacterVtypeInfoMsg)(this)).VtypeId != 0)
				{
					goto __obf_state_203_1;
				}
				goto IL_0029;
			__obf_state_203_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_203_0:
				{
					if (((CellBoxBoardCharacterVtypeInfoMsg)(this)).SelectStyleId != 0)
					{
						goto __obf_state_203_4;
					}
					goto IL_00ea;
				}
			IL_00ea:
				goto __obf_state_203_5;
			IL_0029:
				goto __obf_state_203_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CellBoxBoardCharacterVtypeInfoMsg)(this)).SelectStyleId));
					goto IL_0097;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CellBoxBoardCharacterVtypeInfoMsg)(this)).VtypeId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0123;
				case 1:
					num2 = ExprUtility.Add((num2), (((RepeatedField<CellBoxBoardCharacterVtypeStyleInfoMsg>)(styleList_)).CalculateSize((FieldCodec<CellBoxBoardCharacterVtypeStyleInfoMsg>)(_repeated_styleList_codec))));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CellBoxBoardCharacterVtypeInfoMsg)(this)).VtypeId));
					goto IL_0123;
				case 0:
					{
						if (((CellBoxBoardCharacterVtypeInfoMsg)(this)).SelectStyleId != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0097;
					}
					IL_0097:
					num = 1;
					continue;
					IL_0123:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CellBoxBoardCharacterVtypeInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_204_default;
			__obf_state_204_3:
				((CellBoxBoardCharacterVtypeInfoMsg)(this)).SelectStyleId = (((CellBoxBoardCharacterVtypeInfoMsg)(other)).SelectStyleId);
				goto IL_006a;
			__obf_state_204_default:
				if (((CellBoxBoardCharacterVtypeInfoMsg)(other)).VtypeId != 0)
				{
					goto __obf_state_204_0;
				}
				goto IL_003c;
			__obf_state_204_4:
				if (((CellBoxBoardCharacterVtypeInfoMsg)(other)).SelectStyleId != 0)
				{
					goto __obf_state_204_3;
				}
				goto IL_006a;
			__obf_state_204_0:
				((CellBoxBoardCharacterVtypeInfoMsg)(this)).VtypeId = (((CellBoxBoardCharacterVtypeInfoMsg)(other)).VtypeId);
				goto IL_003c;
			__obf_state_204_2:
				{
					((RepeatedField<CellBoxBoardCharacterVtypeStyleInfoMsg>)(styleList_)).Add((IEnumerable<CellBoxBoardCharacterVtypeStyleInfoMsg>)(other.styleList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_006a:
				goto __obf_state_204_2;
			IL_003c:
				goto __obf_state_204_4;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 4:
						num = ((num2 != (uint)90) ? 3 : 1);
						continue;
					case 2:
						((CellBoxBoardCharacterVtypeInfoMsg)(this)).VtypeId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((RepeatedField<CellBoxBoardCharacterVtypeStyleInfoMsg>)(styleList_)).AddEntriesFrom(ref input, (FieldCodec<CellBoxBoardCharacterVtypeStyleInfoMsg>)(_repeated_styleList_codec));
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						((CellBoxBoardCharacterVtypeInfoMsg)(this)).SelectStyleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)16) ? 4 : 7);
						continue;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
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
