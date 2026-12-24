namespace Vcm.Protocol
{
	public sealed class ZoneLoginAdvReq : IMessage<ZoneLoginAdvReq>, IMessage, IEquatable<ZoneLoginAdvReq>, IDeepCloneable<ZoneLoginAdvReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneLoginAdvReq> _parser = new MessageParser<ZoneLoginAdvReq>(() => new ZoneLoginAdvReq());

		private UnknownFieldSet _unknownFields;

		public const int AdvIdFieldNumber = 1;

		private int advId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneLoginAdvReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[0x23965891 ^ 597055631];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneLoginAdvReq.Descriptor;

		[DebuggerNonUserCode]
		public int AdvId
		{
			get
			{
				return advId_;
			}
			set
			{
				advId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneLoginAdvReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneLoginAdvReq(ZoneLoginAdvReq other)
			: this()
		{
			advId_ = other.advId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneLoginAdvReq Clone()
		{
			return new ZoneLoginAdvReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneLoginAdvReq)(this)).Equals((ZoneLoginAdvReq)(other as ZoneLoginAdvReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneLoginAdvReq other)
		{
			int num = ((other == null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 1:
					num = ((((ZoneLoginAdvReq)(this)).AdvId == ((ZoneLoginAdvReq)(other)).AdvId) ? 5 : 3);
					break;
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 2 : 1);
					break;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					num2 ^= ((ZoneLoginAdvReq)(this)).AdvId.GetHashCode();
					goto IL_0057;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((ZoneLoginAdvReq)(this)).AdvId != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0057;
					}
					IL_0057:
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
						goto __obf_state_533_default;
			__obf_state_533_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneLoginAdvReq)(this)).AdvId));
				goto IL_0069;
			__obf_state_533_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_533_3:
				if (_unknownFields != null)
				{
					goto __obf_state_533_0;
				}
				return;
			__obf_state_533_default:
				{
					if (((ZoneLoginAdvReq)(this)).AdvId != 0)
					{
						goto __obf_state_533_2;
					}
					goto IL_0069;
				}
			IL_0069:
				goto __obf_state_533_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneLoginAdvReq)(this)).AdvId));
					goto IL_003b;
				default:
					num2 = 0;
					if (((ZoneLoginAdvReq)(this)).AdvId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_003b;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_003b:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneLoginAdvReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_534_default;
			__obf_state_534_1:
				((ZoneLoginAdvReq)(this)).AdvId = (((ZoneLoginAdvReq)(other)).AdvId);
				goto IL_003d;
			__obf_state_534_default:
				if (((ZoneLoginAdvReq)(other)).AdvId != 0)
				{
					goto __obf_state_534_1;
				}
				goto IL_003d;
			__obf_state_534_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003d:
				goto __obf_state_534_2;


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
					default:
						num = ((num2 == (uint)8) ? 0 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 0:
						((ZoneLoginAdvReq)(this)).AdvId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
