namespace Vcm.Protocol
{
	public sealed class MailOffeventInfoMsg : IMessage<MailOffeventInfoMsg>, IMessage, IEquatable<MailOffeventInfoMsg>, IDeepCloneable<MailOffeventInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<MailOffeventInfoMsg> _parser = new MessageParser<MailOffeventInfoMsg>(() => new MailOffeventInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int OffeventIdxFieldNumber = 1;

		private int offeventIdx_;

		public const int TypeFieldNumber = 2;

		private int type_;

		public const int SendMailFieldNumber = 11;

		private MailInfoMsg sendMail_;

		[DebuggerNonUserCode]
		public static MessageParser<MailOffeventInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[0x663CB294 ^ 1715253903];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => MailOffeventInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int OffeventIdx
		{
			get
			{
				return offeventIdx_;
			}
			set
			{
				offeventIdx_ = value;
			}
		}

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
		public MailInfoMsg SendMail
		{
			get
			{
				return sendMail_;
			}
			set
			{
				sendMail_ = value;
			}
		}

		[DebuggerNonUserCode]
		public MailOffeventInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public MailOffeventInfoMsg(MailOffeventInfoMsg other)
		{
			int num = 0;
			MailOffeventInfoMsg mailOffeventInfoMsg3 = default;
			MailOffeventInfoMsg mailOffeventInfoMsg = default;
			object obj = default;
			while (true)
			{
				MailOffeventInfoMsg mailOffeventInfoMsg2;
				object obj2;
				switch (num)
				{
				case 1:
					mailOffeventInfoMsg2 = mailOffeventInfoMsg3;
					obj2 = null;
					goto IL_0078;
				case 3:
					mailOffeventInfoMsg2 = mailOffeventInfoMsg3;
					obj2 = ((MailInfoMsg)(other.sendMail_)).Clone();
					goto IL_0078;
				case 2:
					{
						mailOffeventInfoMsg.sendMail_ = (MailInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0078:
					obj = obj2;
					mailOffeventInfoMsg = mailOffeventInfoMsg2;
					num = 2;
					continue;
				}
				this..ctor();
				offeventIdx_ = other.offeventIdx_;
				type_ = other.type_;
				if (other.sendMail_ == null)
				{
					mailOffeventInfoMsg3 = this;
					num = 1;
				}
				else
				{
					mailOffeventInfoMsg3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public MailOffeventInfoMsg Clone()
		{
			return new MailOffeventInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((MailOffeventInfoMsg)(this)).Equals((MailOffeventInfoMsg)(other as MailOffeventInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(MailOffeventInfoMsg other)
		{
			int num = ((other == null) ? 6 : 4);
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)(0) != 0;
				case 0:
					num = ((((MailOffeventInfoMsg)(this)).OffeventIdx == ((MailOffeventInfoMsg)(other)).OffeventIdx) ? 5 : 7);
					break;
				case 3:
					num = ((!object.Equals(((MailOffeventInfoMsg)(this)).SendMail, ((MailOffeventInfoMsg)(other)).SendMail)) ? 8 : 1);
					break;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(1) != 0;
				case 5:
					num = ((((MailOffeventInfoMsg)(this)).Type == ((MailOffeventInfoMsg)(other)).Type) ? 3 : 9);
					break;
				case 4:
					num = ((other != this) ? 0 : 2);
					break;
				case 1:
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
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 7:
					num2 ^= ((MailOffeventInfoMsg)(this)).Type.GetHashCode();
					goto IL_0046;
				case 6:
					if (((MailOffeventInfoMsg)(this)).Type != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0046;
				case 1:
					num2 = ExprUtility.Xor((num2), (((MailOffeventInfoMsg)(this)).OffeventIdx.GetHashCode()));
					goto IL_010e;
				case 4:
					num2 = ExprUtility.Xor((num2), (((MailOffeventInfoMsg)(this)).SendMail.GetHashCode()));
					goto IL_00eb;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((MailOffeventInfoMsg)(this)).OffeventIdx != 0)
					{
						num = 1;
						continue;
					}
					goto IL_010e;
				case 2:
					if (sendMail_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00eb;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0046:
					num = 2;
					continue;
					IL_00eb:
					num = 5;
					continue;
					IL_010e:
					num = 6;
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
						goto __obf_state_78_default;
			__obf_state_78_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((MailOffeventInfoMsg)(this)).Type));
				goto IL_00ce;
			__obf_state_78_5:
				if (((MailOffeventInfoMsg)(this)).Type != 0)
				{
					goto __obf_state_78_7;
				}
				goto IL_00ce;
			__obf_state_78_2:
				if (_unknownFields != null)
				{
					goto __obf_state_78_3;
				}
				return;
			__obf_state_78_4:
				if (sendMail_ != null)
				{
					goto __obf_state_78_1;
				}
				goto IL_010c;
			__obf_state_78_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((MailOffeventInfoMsg)(this)).SendMail));
				goto IL_010c;
			__obf_state_78_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_78_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((MailOffeventInfoMsg)(this)).OffeventIdx));
				goto IL_0134;
			__obf_state_78_default:
				{
					if (((MailOffeventInfoMsg)(this)).OffeventIdx != 0)
					{
						goto __obf_state_78_6;
					}
					goto IL_0134;
				}
			IL_0134:
				goto __obf_state_78_5;
			IL_00ce:
				goto __obf_state_78_4;
			IL_010c:
				goto __obf_state_78_2;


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
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((MailOffeventInfoMsg)(this)).Type));
					goto IL_002e;
				default:
					num2 = 0;
					if (((MailOffeventInfoMsg)(this)).OffeventIdx != 0)
					{
						num = 1;
						continue;
					}
					goto IL_016d;
				case 6:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((MailOffeventInfoMsg)(this)).SendMail));
					goto IL_00be;
				case 7:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					if (((MailOffeventInfoMsg)(this)).Type != 0)
					{
						num = 4;
						continue;
					}
					goto IL_002e;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((MailOffeventInfoMsg)(this)).OffeventIdx))))));
					goto IL_016d;
				case 3:
					{
						if (sendMail_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_00be;
					}
					IL_002e:
					num = 3;
					continue;
					IL_016d:
					num = 5;
					continue;
					IL_00be:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(MailOffeventInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_79_default;
			__obf_state_79_4:
				if (other.sendMail_ != null)
				{
					goto __obf_state_79_1;
				}
				goto IL_00f6;
			__obf_state_79_3:
				if (((MailOffeventInfoMsg)(other)).Type != 0)
				{
					goto __obf_state_79_5;
				}
				goto IL_0101;
			__obf_state_79_default:
				if (((MailOffeventInfoMsg)(other)).OffeventIdx != 0)
				{
					goto __obf_state_79_8;
				}
				goto IL_0070;
			__obf_state_79_0:
				((MailOffeventInfoMsg)(this)).SendMail = (MailInfoMsg)(new MailInfoMsg());
				goto IL_0119;
			__obf_state_79_8:
				((MailOffeventInfoMsg)(this)).OffeventIdx = (((MailOffeventInfoMsg)(other)).OffeventIdx);
				goto IL_0070;
			__obf_state_79_7:
				((MailInfoMsg)(((MailOffeventInfoMsg)(this)).SendMail)).MergeFrom((MailInfoMsg)(((MailOffeventInfoMsg)(other)).SendMail));
				goto IL_00f6;
			__obf_state_79_1:
				if (sendMail_ == null)
				{
					goto __obf_state_79_0;
				}
				goto IL_0119;
			__obf_state_79_5:
				((MailOffeventInfoMsg)(this)).Type = (((MailOffeventInfoMsg)(other)).Type);
				goto IL_0101;
			__obf_state_79_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0101:
				goto __obf_state_79_4;
			IL_0119:
				goto __obf_state_79_7;
			IL_0070:
				goto __obf_state_79_3;
			IL_00f6:
				goto __obf_state_79_6;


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
					default:
						num = ((num2 == (uint)8) ? 6 : 8);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((MailOffeventInfoMsg)(this)).SendMail));
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						num = ((num2 != (uint)16) ? 7 : 9);
						continue;
					case 9:
						((MailOffeventInfoMsg)(this)).Type = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((MailOffeventInfoMsg)(this)).SendMail = (MailInfoMsg)(new MailInfoMsg());
						goto IL_0058;
					case 6:
						((MailOffeventInfoMsg)(this)).OffeventIdx = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 != (uint)90) ? 2 : 1);
						continue;
					case 1:
						{
							if (sendMail_ == null)
							{
								num = 5;
								continue;
							}
							goto IL_0058;
						}
						IL_0058:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
