namespace Vcm.Protocol
{
	public sealed class ZoneMailModifyStatusReq : IMessage<ZoneMailModifyStatusReq>, IMessage, IEquatable<ZoneMailModifyStatusReq>, IDeepCloneable<ZoneMailModifyStatusReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneMailModifyStatusReq> _parser = new MessageParser<ZoneMailModifyStatusReq>(() => new ZoneMailModifyStatusReq());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private int type_;

		public const int MailIdFieldNumber = 2;

		private ulong mailId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMailModifyStatusReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMailReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMailModifyStatusReq.Descriptor;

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
		public ZoneMailModifyStatusReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMailModifyStatusReq(ZoneMailModifyStatusReq other)
			: this()
		{
			type_ = other.type_;
			mailId_ = other.mailId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneMailModifyStatusReq Clone()
		{
			return new ZoneMailModifyStatusReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMailModifyStatusReq)(this)).Equals((ZoneMailModifyStatusReq)(other as ZoneMailModifyStatusReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMailModifyStatusReq other)
		{
			int num = ((other != null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other != this) ? 1 : 3);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((ZoneMailModifyStatusReq)(this)).Type == ((ZoneMailModifyStatusReq)(other)).Type) ? 5 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((((ZoneMailModifyStatusReq)(this)).MailId == ((ZoneMailModifyStatusReq)(other)).MailId) ? 6 : 7);
					break;
				case 3:
					return (byte)(1) != 0;
				case 7:
					return (byte)(0) != 0;
				case 6:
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
				case 4:
					num2 ^= ((ZoneMailModifyStatusReq)(this)).MailId.GetHashCode();
					goto IL_0076;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneMailModifyStatusReq)(this)).Type != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00d1;
				case 1:
					if (((ZoneMailModifyStatusReq)(this)).MailId != 0L)
					{
						num = 4;
						continue;
					}
					goto IL_0076;
				case 2:
					num2 ^= ((ZoneMailModifyStatusReq)(this)).Type.GetHashCode();
					goto IL_00d1;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0076:
					num = 3;
					continue;
					IL_00d1:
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
						goto __obf_state_958_default;
			__obf_state_958_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMailModifyStatusReq)(this)).Type));
				goto IL_0069;
			__obf_state_958_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((ZoneMailModifyStatusReq)(this)).MailId));
				goto IL_00df;
			__obf_state_958_1:
				if (_unknownFields != null)
				{
					goto __obf_state_958_0;
				}
				return;
			__obf_state_958_5:
				if (((ZoneMailModifyStatusReq)(this)).MailId != 0L)
				{
					goto __obf_state_958_3;
				}
				goto IL_00df;
			__obf_state_958_default:
				if (((ZoneMailModifyStatusReq)(this)).Type != 0)
				{
					goto __obf_state_958_4;
				}
				goto IL_0069;
			__obf_state_958_0:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00df:
				goto __obf_state_958_1;
			IL_0069:
				goto __obf_state_958_5;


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
				case 1:
					if (((ZoneMailModifyStatusReq)(this)).MailId != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_002e;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeUInt64Size((((ZoneMailModifyStatusReq)(this)).MailId))));
					goto IL_002e;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneMailModifyStatusReq)(this)).Type != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0116;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneMailModifyStatusReq)(this)).Type))));
						goto IL_0116;
					}
					IL_0116:
					num = 1;
					continue;
					IL_002e:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMailModifyStatusReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_959_default;
			__obf_state_959_default:
				if (((ZoneMailModifyStatusReq)(other)).Type != 0)
				{
					goto __obf_state_959_4;
				}
				goto IL_0070;
			__obf_state_959_0:
				((ZoneMailModifyStatusReq)(this)).MailId = (((ZoneMailModifyStatusReq)(other)).MailId);
				goto IL_0081;
			__obf_state_959_4:
				((ZoneMailModifyStatusReq)(this)).Type = (((ZoneMailModifyStatusReq)(other)).Type);
				goto IL_0070;
			__obf_state_959_2:
				if (((ZoneMailModifyStatusReq)(other)).MailId != 0L)
				{
					goto __obf_state_959_0;
				}
				goto IL_0081;
			__obf_state_959_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0070:
				goto __obf_state_959_2;
			IL_0081:
				goto __obf_state_959_1;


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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						num = ((num2 != (uint)16) ? 2 : 0);
						continue;
					case 5:
						((ZoneMailModifyStatusReq)(this)).Type = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 5 : 3);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 0:
						((ZoneMailModifyStatusReq)(this)).MailId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					}
					break;
				}
			}
		}
	}
}
