namespace Vcm.Protocol
{
	public sealed class ZoneClientPhoneStoryReq : IMessage<ZoneClientPhoneStoryReq>, IMessage, IEquatable<ZoneClientPhoneStoryReq>, IDeepCloneable<ZoneClientPhoneStoryReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneClientPhoneStoryReq> _parser = new MessageParser<ZoneClientPhoneStoryReq>(() => new ZoneClientPhoneStoryReq());

		private UnknownFieldSet _unknownFields;

		public const int OpTypeFieldNumber = 1;

		private int opType_;

		public const int PhoneTxtInfoFieldNumber = 2;

		private ByteString phoneTxtInfo_ = ByteString.Empty;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneClientPhoneStoryReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[43];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneClientPhoneStoryReq.Descriptor;

		[DebuggerNonUserCode]
		public int OpType
		{
			get
			{
				return opType_;
			}
			set
			{
				opType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ByteString PhoneTxtInfo
		{
			get
			{
				return phoneTxtInfo_;
			}
			set
			{
				phoneTxtInfo_ = ProtoPreconditions.CheckNotNull((ByteString)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ZoneClientPhoneStoryReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneClientPhoneStoryReq(ZoneClientPhoneStoryReq other)
			: this()
		{
			opType_ = other.opType_;
			phoneTxtInfo_ = other.phoneTxtInfo_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneClientPhoneStoryReq Clone()
		{
			return new ZoneClientPhoneStoryReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneClientPhoneStoryReq)(this)).Equals((ZoneClientPhoneStoryReq)(other as ZoneClientPhoneStoryReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneClientPhoneStoryReq other)
		{
			int num = ((other != null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 3 : 0);
					break;
				case 7:
					return (byte)(0) != 0;
				case 0:
					num = ((((ZoneClientPhoneStoryReq)(this)).OpType != ((ZoneClientPhoneStoryReq)(other)).OpType) ? 6 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!(ByteString)(((ZoneClientPhoneStoryReq)(this)).PhoneTxtInfo) != (ByteString)(((ZoneClientPhoneStoryReq)(other)).PhoneTxtInfo)) ? 4 : 7);
					break;
				case 3:
					return (byte)(1) != 0;
				case 4:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 ^= ((ZoneClientPhoneStoryReq)(this)).OpType.GetHashCode();
					goto IL_0046;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneClientPhoneStoryReq)(this)).OpType != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0046;
				case 4:
					num2 ^= ((ZoneClientPhoneStoryReq)(this)).PhoneTxtInfo.GetHashCode();
					goto IL_007e;
				case 2:
					{
						if (((ByteString)(((ZoneClientPhoneStoryReq)(this)).PhoneTxtInfo)).Length != 0)
						{
							num = 4;
							continue;
						}
						goto IL_007e;
					}
					IL_007e:
					num = 1;
					continue;
					IL_0046:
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
						goto __obf_state_555_default;
			__obf_state_555_2:
				if (_unknownFields != null)
				{
					goto __obf_state_555_0;
				}
				return;
			__obf_state_555_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBytes((ByteString)(((ZoneClientPhoneStoryReq)(this)).PhoneTxtInfo));
				goto IL_0061;
			__obf_state_555_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneClientPhoneStoryReq)(this)).OpType));
				goto IL_009c;
			__obf_state_555_4:
				if (((ByteString)(((ZoneClientPhoneStoryReq)(this)).PhoneTxtInfo)).Length != 0)
				{
					goto __obf_state_555_1;
				}
				goto IL_0061;
			__obf_state_555_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_555_default:
				{
					if (((ZoneClientPhoneStoryReq)(this)).OpType != 0)
					{
						goto __obf_state_555_5;
					}
					goto IL_009c;
				}
			IL_0061:
				goto __obf_state_555_2;
			IL_009c:
				goto __obf_state_555_4;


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
					if (((ZoneClientPhoneStoryReq)(this)).OpType != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00a6;
				case 2:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeBytesSize((ByteString)(((ZoneClientPhoneStoryReq)(this)).PhoneTxtInfo))));
					goto IL_00f5;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneClientPhoneStoryReq)(this)).OpType))));
					goto IL_00a6;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					{
						if (((ByteString)(((ZoneClientPhoneStoryReq)(this)).PhoneTxtInfo)).Length != 0)
						{
							num = 1;
							continue;
						}
						goto IL_00f5;
					}
					IL_00f5:
					num = 2;
					continue;
					IL_00a6:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneClientPhoneStoryReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_556_default;
			__obf_state_556_default:
				if (((ZoneClientPhoneStoryReq)(other)).OpType != 0)
				{
					goto __obf_state_556_1;
				}
				goto IL_00a0;
			__obf_state_556_0:
				if (((ByteString)(((ZoneClientPhoneStoryReq)(other)).PhoneTxtInfo)).Length != 0)
				{
					goto __obf_state_556_4;
				}
				goto IL_0090;
			__obf_state_556_4:
				((ZoneClientPhoneStoryReq)(this)).PhoneTxtInfo = (ByteString)(((ZoneClientPhoneStoryReq)(other)).PhoneTxtInfo);
				goto IL_0090;
			__obf_state_556_1:
				((ZoneClientPhoneStoryReq)(this)).OpType = (((ZoneClientPhoneStoryReq)(other)).OpType);
				goto IL_00a0;
			__obf_state_556_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00a0:
				goto __obf_state_556_0;
			IL_0090:
				goto __obf_state_556_2;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 2:
						((ZoneClientPhoneStoryReq)(this)).OpType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 4 : 2);
						continue;
					case 4:
						num = ((num2 != (uint)18) ? 5 : 0);
						continue;
					case 0:
						((ZoneClientPhoneStoryReq)(this)).PhoneTxtInfo = (ByteString)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBytes());
						break;
					}
					break;
				}
			}
		}
	}
}
