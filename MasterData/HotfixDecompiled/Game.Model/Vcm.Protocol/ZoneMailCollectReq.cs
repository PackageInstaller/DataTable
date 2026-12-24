namespace Vcm.Protocol
{
	public sealed class ZoneMailCollectReq : IMessage<ZoneMailCollectReq>, IMessage, IEquatable<ZoneMailCollectReq>, IDeepCloneable<ZoneMailCollectReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneMailCollectReq> _parser = new MessageParser<ZoneMailCollectReq>(() => new ZoneMailCollectReq());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private int type_;

		public const int MailIdFieldNumber = 2;

		private ulong mailId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMailCollectReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMailReflection.Descriptor)).MessageTypes[10];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMailCollectReq.Descriptor;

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
		public ulong MailId
		{
			get
			{
				return mailId_;
			}
			set
			{
				mailId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneMailCollectReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMailCollectReq(ZoneMailCollectReq other)
			: this()
		{
			type_ = other.type_;
			mailId_ = other.mailId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneMailCollectReq Clone()
		{
			return new ZoneMailCollectReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMailCollectReq)(this)).Equals((ZoneMailCollectReq)(other as ZoneMailCollectReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMailCollectReq other)
		{
			int num = ((other == null) ? 6 : 3);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 1 : 2);
					break;
				case 1:
					num = ((((ZoneMailCollectReq)(this)).Type == ((ZoneMailCollectReq)(other)).Type) ? 7 : 5);
					break;
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((ZoneMailCollectReq)(this)).MailId == ((ZoneMailCollectReq)(other)).MailId) ? 0 : 4);
					break;
				case 4:
					return (byte)(0) != 0;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneMailCollectReq)(this)).Type.GetHashCode()));
					goto IL_005f;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneMailCollectReq)(this)).Type != 0)
					{
						num = 3;
						continue;
					}
					goto IL_005f;
				case 2:
					if (((ZoneMailCollectReq)(this)).MailId != 0L)
					{
						num = 4;
						continue;
					}
					goto IL_0057;
				case 4:
					num2 ^= ((ZoneMailCollectReq)(this)).MailId.GetHashCode();
					goto IL_0057;
				case 0:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_005f:
					num = 2;
					continue;
					IL_0057:
					num = 1;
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				default:
					if (((ZoneMailCollectReq)(this)).Type != 0)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMailCollectReq)(this)).Type));
					break;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((ZoneMailCollectReq)(this)).MailId));
					goto IL_0036;
				case 0:
					{
						if (((ZoneMailCollectReq)(this)).MailId != 0L)
						{
							num = 1;
							continue;
						}
						goto IL_0036;
					}
					IL_0036:
					num = 4;
					continue;
				}
				num = 0;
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
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					if (((ZoneMailCollectReq)(this)).MailId != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_0105;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneMailCollectReq)(this)).Type != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00fa;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneMailCollectReq)(this)).Type))));
					goto IL_00fa;
				case 1:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeUInt64Size((((ZoneMailCollectReq)(this)).MailId))));
						goto IL_0105;
					}
					IL_0105:
					num = 5;
					continue;
					IL_00fa:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMailCollectReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_972_default;
			__obf_state_972_default:
				if (((ZoneMailCollectReq)(other)).Type != 0)
				{
					goto __obf_state_972_3;
				}
				goto IL_0024;
			__obf_state_972_3:
				((ZoneMailCollectReq)(this)).Type = (((ZoneMailCollectReq)(other)).Type);
				goto IL_0024;
			__obf_state_972_0:
				if (((ZoneMailCollectReq)(other)).MailId != 0L)
				{
					goto __obf_state_972_2;
				}
				goto IL_0034;
			__obf_state_972_2:
				((ZoneMailCollectReq)(this)).MailId = (((ZoneMailCollectReq)(other)).MailId);
				goto IL_0034;
			__obf_state_972_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_972_0;
			IL_0034:
				goto __obf_state_972_4;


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
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 == (uint)8) ? 3 : 5);
						continue;
					case 1:
						((ZoneMailCollectReq)(this)).MailId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((ZoneMailCollectReq)(this)).Type = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 == (uint)16) ? 1 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
