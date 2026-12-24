namespace Vcm.Protocol
{
	public sealed class ZoneMailRecvAttachmentsReq : IMessage<ZoneMailRecvAttachmentsReq>, IMessage, IEquatable<ZoneMailRecvAttachmentsReq>, IDeepCloneable<ZoneMailRecvAttachmentsReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneMailRecvAttachmentsReq> _parser = new MessageParser<ZoneMailRecvAttachmentsReq>(() => new ZoneMailRecvAttachmentsReq());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private int type_;

		public const int MailIdListFieldNumber = 2;

		private static readonly FieldCodec<ulong> _repeated_mailIdList_codec = FieldCodec.ForUInt64(((uint)18));

		private readonly RepeatedField<ulong> mailIdList_ = new RepeatedField<ulong>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMailRecvAttachmentsReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMailReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMailRecvAttachmentsReq.Descriptor;

		[DebuggerNonUserCode]
		public int Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ulong> MailIdList => mailIdList_;

		[DebuggerNonUserCode]
		public ZoneMailRecvAttachmentsReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMailRecvAttachmentsReq(ZoneMailRecvAttachmentsReq other)
			: this()
		{
			type_ = other.type_;
			mailIdList_ = ((RepeatedField<ulong>)(other.mailIdList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneMailRecvAttachmentsReq Clone()
		{
			return new ZoneMailRecvAttachmentsReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMailRecvAttachmentsReq)(this)).Equals((ZoneMailRecvAttachmentsReq)(other as ZoneMailRecvAttachmentsReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMailRecvAttachmentsReq other)
		{
			int num = ((other == null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((ZoneMailRecvAttachmentsReq)(this)).Type == ((ZoneMailRecvAttachmentsReq)(other)).Type) ? 0 : 4);
					break;
				case 1:
					return (byte)(1) != 0;
				case 0:
					num = ((!((RepeatedField<ulong>)(mailIdList_)).Equals((RepeatedField<ulong>)(other.mailIdList_))) ? 2 : 3);
					break;
				case 2:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 6 : 1);
					break;
				case 3:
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
				case 2:
					num2 = ExprUtility.Xor((num2), (mailIdList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((ZoneMailRecvAttachmentsReq)(this)).Type != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0093;
				case 3:
					{
						num2 ^= ((ZoneMailRecvAttachmentsReq)(this)).Type.GetHashCode();
						goto IL_0093;
					}
					IL_0093:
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((RepeatedField<ulong>)(mailIdList_)).WriteTo(ref output, (FieldCodec<ulong>)(_repeated_mailIdList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMailRecvAttachmentsReq)(this)).Type));
					break;
				default:
					if (((ZoneMailRecvAttachmentsReq)(this)).Type != 0)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 2;
			}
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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneMailRecvAttachmentsReq)(this)).Type));
					goto IL_00bd;
				case 2:
					num2 += ((RepeatedField<ulong>)(mailIdList_)).CalculateSize((FieldCodec<ulong>)(_repeated_mailIdList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((ZoneMailRecvAttachmentsReq)(this)).Type != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00bd;
					}
					IL_00bd:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMailRecvAttachmentsReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_962_default;
			__obf_state_962_default:
				if (((ZoneMailRecvAttachmentsReq)(other)).Type != 0)
				{
					goto __obf_state_962_2;
				}
				goto IL_0033;
			__obf_state_962_2:
				((ZoneMailRecvAttachmentsReq)(this)).Type = (((ZoneMailRecvAttachmentsReq)(other)).Type);
				goto IL_0033;
			__obf_state_962_1:
				{
					((RepeatedField<ulong>)(mailIdList_)).Add((IEnumerable<ulong>)(other.mailIdList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0033:
				goto __obf_state_962_1;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 5:
						((RepeatedField<ulong>)(mailIdList_)).AddEntriesFrom(ref input, (FieldCodec<ulong>)(_repeated_mailIdList_codec));
						break;
					case 1:
						((ZoneMailRecvAttachmentsReq)(this)).Type = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if (num2 != (uint)16)
						{
							num = 6;
							continue;
						}
						goto IL_004a;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						if (num2 != (uint)18)
						{
							num = 2;
							continue;
						}
						goto IL_004a;
					default:
						{
							num = ((num2 == (uint)8) ? 1 : 4);
							continue;
						}
						IL_004a:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
