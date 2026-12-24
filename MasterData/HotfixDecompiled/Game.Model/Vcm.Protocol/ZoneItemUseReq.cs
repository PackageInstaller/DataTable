namespace Vcm.Protocol
{
	public sealed class ZoneItemUseReq : IMessage<ZoneItemUseReq>, IMessage, IEquatable<ZoneItemUseReq>, IDeepCloneable<ZoneItemUseReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneItemUseReq> _parser = new MessageParser<ZoneItemUseReq>(() => new ZoneItemUseReq());

		private UnknownFieldSet _unknownFields;

		public const int PosFieldNumber = 1;

		private int pos_;

		public const int UseCountFieldNumber = 2;

		private int useCount_;

		public const int IsCheckFieldNumber = 3;

		private bool isCheck_;

		public const int IntParamsFieldNumber = 4;

		private static readonly FieldCodec<int> _repeated_intParams_codec = FieldCodec.ForInt32(((uint)34));

		private readonly RepeatedField<int> intParams_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneItemUseReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleItemReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneItemUseReq.Descriptor;

		[DebuggerNonUserCode]
		public int Pos
		{
			get
			{
				return pos_;
			}
			set
			{
				pos_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UseCount
		{
			get
			{
				return useCount_;
			}
			set
			{
				useCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsCheck
		{
			get
			{
				return isCheck_;
			}
			set
			{
				isCheck_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> IntParams => intParams_;

		[DebuggerNonUserCode]
		public ZoneItemUseReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneItemUseReq(ZoneItemUseReq other)
			: this()
		{
			pos_ = other.pos_;
			useCount_ = other.useCount_;
			isCheck_ = other.isCheck_;
			intParams_ = ((RepeatedField<int>)(other.intParams_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneItemUseReq Clone()
		{
			return new ZoneItemUseReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneItemUseReq)(this)).Equals((ZoneItemUseReq)(other as ZoneItemUseReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneItemUseReq other)
		{
			int num = ((other == null) ? 8 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other == this) ? 7 : 6);
					break;
				case 2:
					num = (((RepeatedField<int>)(intParams_)).Equals((RepeatedField<int>)(other.intParams_)) ? 5 : 9);
					break;
				case 11:
					num = ((((ZoneItemUseReq)(this)).IsCheck == ((ZoneItemUseReq)(other)).IsCheck) ? 2 : 1);
					break;
				case 9:
					return (byte)(0) != 0;
				case 10:
					num = ((((ZoneItemUseReq)(this)).UseCount == ((ZoneItemUseReq)(other)).UseCount) ? 11 : 0);
					break;
				case 7:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((((ZoneItemUseReq)(this)).Pos == ((ZoneItemUseReq)(other)).Pos) ? 10 : 4);
					break;
				case 5:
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
				case 5:
					num2 ^= ((ZoneItemUseReq)(this)).IsCheck.GetHashCode();
					goto IL_00d4;
				default:
					num2 = 1;
					if (((ZoneItemUseReq)(this)).Pos != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00be;
				case 2:
					num2 ^= ((ZoneItemUseReq)(this)).UseCount.GetHashCode();
					goto IL_002e;
				case 7:
					if (((ZoneItemUseReq)(this)).IsCheck)
					{
						num = 5;
						continue;
					}
					goto IL_00d4;
				case 4:
					num2 ^= ((ZoneItemUseReq)(this)).Pos.GetHashCode();
					goto IL_00be;
				case 6:
					num2 ^= intParams_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					{
						if (((ZoneItemUseReq)(this)).UseCount != 0)
						{
							num = 2;
							continue;
						}
						goto IL_002e;
					}
					IL_00d4:
					num = 6;
					continue;
					IL_00be:
					num = 1;
					continue;
					IL_002e:
					num = 7;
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
						goto __obf_state_943_default;
			__obf_state_943_7:
				if (((ZoneItemUseReq)(this)).IsCheck)
				{
					goto __obf_state_943_1;
				}
				goto IL_0135;
			__obf_state_943_default:
				if (((ZoneItemUseReq)(this)).Pos != 0)
				{
					goto __obf_state_943_0;
				}
				goto IL_012a;
			__obf_state_943_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneItemUseReq)(this)).UseCount));
				goto IL_0050;
			__obf_state_943_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneItemUseReq)(this)).Pos));
				goto IL_012a;
			__obf_state_943_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneItemUseReq)(this)).IsCheck ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0135;
			__obf_state_943_4:
				((RepeatedField<int>)(intParams_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_intParams_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_943_2;
				}
				return;
			__obf_state_943_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_943_6:
				{
					if (((ZoneItemUseReq)(this)).UseCount != 0)
					{
						goto __obf_state_943_5;
					}
					goto IL_0050;
				}
			IL_012a:
				goto __obf_state_943_6;
			IL_0050:
				goto __obf_state_943_7;
			IL_0135:
				goto __obf_state_943_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += 2;
					goto IL_002e;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneItemUseReq)(this)).Pos != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0109;
				case 4:
					if (((ZoneItemUseReq)(this)).UseCount != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0150;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					num2 += ((RepeatedField<int>)(intParams_)).CalculateSize((FieldCodec<int>)(_repeated_intParams_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneItemUseReq)(this)).UseCount))));
					goto IL_0150;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneItemUseReq)(this)).Pos));
					goto IL_0109;
				case 2:
					{
						if (((ZoneItemUseReq)(this)).IsCheck)
						{
							num = 1;
							continue;
						}
						goto IL_002e;
					}
					IL_002e:
					num = 5;
					continue;
					IL_0109:
					num = 4;
					continue;
					IL_0150:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneItemUseReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_944_default;
			__obf_state_944_0:
				if (((ZoneItemUseReq)(other)).IsCheck)
				{
					goto __obf_state_944_2;
				}
				goto IL_003e;
			__obf_state_944_default:
				if (((ZoneItemUseReq)(other)).Pos != 0)
				{
					goto __obf_state_944_5;
				}
				goto IL_0065;
			__obf_state_944_6:
				((ZoneItemUseReq)(this)).UseCount = (((ZoneItemUseReq)(other)).UseCount);
				goto IL_009c;
			__obf_state_944_3:
				if (((ZoneItemUseReq)(other)).UseCount != 0)
				{
					goto __obf_state_944_6;
				}
				goto IL_009c;
			__obf_state_944_2:
				((ZoneItemUseReq)(this)).IsCheck = ((((ZoneItemUseReq)(other)).IsCheck ? ((byte)1) : ((byte)0))) != 0;
				goto IL_003e;
			__obf_state_944_5:
				((ZoneItemUseReq)(this)).Pos = (((ZoneItemUseReq)(other)).Pos);
				goto IL_0065;
			__obf_state_944_1:
				{
					((RepeatedField<int>)(intParams_)).Add((IEnumerable<int>)(other.intParams_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009c:
				goto __obf_state_944_0;
			IL_003e:
				goto __obf_state_944_1;
			IL_0065:
				goto __obf_state_944_3;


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
					case 11:
						if (num2 != (uint)34)
						{
							goto IL_0110;
						}
						goto IL_018b;
					case 0:
						((ZoneItemUseReq)(this)).UseCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((ZoneItemUseReq)(this)).IsCheck = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 6:
						((ZoneItemUseReq)(this)).Pos = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 == (uint)(24)) ? 7 : 1);
						continue;
					case 1:
						if (num2 != (uint)32)
						{
							num = 11;
							continue;
						}
						goto IL_018b;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 9;
							continue;
						}
						return;
					case 5:
						((RepeatedField<int>)(intParams_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_intParams_codec));
						break;
					case 8:
						if (num2 == (uint)16)
						{
							num = 0;
							continue;
						}
						goto IL_0110;
					default:
						num = ((num2 <= (uint)16) ? 10 : 4);
						continue;
					case 10:
						num = ((num2 != (uint)8) ? 8 : 6);
						continue;
					case 3:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0110:
						num = 3;
						continue;
						IL_018b:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
