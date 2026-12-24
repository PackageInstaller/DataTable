namespace Vcm.Protocol
{
	public sealed class MailSrcMsg : IMessage<MailSrcMsg>, IMessage, IEquatable<MailSrcMsg>, IDeepCloneable<MailSrcMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<MailSrcMsg> _parser = new MessageParser<MailSrcMsg>(() => new MailSrcMsg());

		private UnknownFieldSet _unknownFields;

		public const int SrcTypeFieldNumber = 1;

		private int srcType_;

		public const int GidFieldNumber = 2;

		private ulong gid_;

		public const int NameFieldNumber = 3;

		private string name_;

		public const int OssReasonFieldNumber = 4;

		private MailOssReasonMsg ossReason_;

		public const int AddressFieldNumber = 5;

		private string address_;

		[DebuggerNonUserCode]
		public static MessageParser<MailSrcMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1705688535), (-2088206810))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => MailSrcMsg.Descriptor;

		[DebuggerNonUserCode]
		public int SrcType
		{
			get
			{
				return srcType_;
			}
			set
			{
				srcType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ulong Gid
		{
			get
			{
				return gid_;
			}
			set
			{
				gid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Name
		{
			get
			{
				return name_;
			}
			set
			{
				name_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public MailOssReasonMsg OssReason
		{
			get
			{
				return ossReason_;
			}
			set
			{
				ossReason_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Address
		{
			get
			{
				return address_;
			}
			set
			{
				address_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public MailSrcMsg()
		{
			name_ = "";
			address_ = "";
			base..ctor();
		}

		[DebuggerNonUserCode]
		public MailSrcMsg(MailSrcMsg other)
		{
			int num = 1;
			MailSrcMsg mailSrcMsg3 = default;
			MailSrcMsg mailSrcMsg = default;
			object obj = default;
			while (true)
			{
				MailSrcMsg mailSrcMsg2;
				object obj2;
				switch (num)
				{
				case 3:
					mailSrcMsg2 = mailSrcMsg3;
					obj2 = null;
					goto IL_0084;
				case 2:
					mailSrcMsg2 = mailSrcMsg3;
					obj2 = ((MailOssReasonMsg)(other.ossReason_)).Clone();
					goto IL_0084;
				case 0:
					{
						mailSrcMsg.ossReason_ = (MailOssReasonMsg)obj;
						address_ = other.address_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0084:
					obj = obj2;
					mailSrcMsg = mailSrcMsg2;
					num = 0;
					continue;
				}
				this..ctor();
				srcType_ = other.srcType_;
				gid_ = other.gid_;
				name_ = other.name_;
				if (other.ossReason_ == null)
				{
					mailSrcMsg3 = this;
					num = 3;
				}
				else
				{
					mailSrcMsg3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public MailSrcMsg Clone()
		{
			return new MailSrcMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((MailSrcMsg)(this)).Equals((MailSrcMsg)(other as MailSrcMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(MailSrcMsg other)
		{
			int num = ((other == null) ? 1 : 6);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((other == this) ? 3 : 13);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					num = ((((MailSrcMsg)(this)).SrcType != ((MailSrcMsg)(other)).SrcType) ? 2 : 11);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((!(((MailSrcMsg)(this)).Name != ((MailSrcMsg)(other)).Name)) ? 12 : 8);
					break;
				default:
					return (byte)(0) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(1) != 0;
				case 10:
					num = ((((MailSrcMsg)(this)).Address != ((MailSrcMsg)(other)).Address) ? 4 : 5);
					break;
				case 11:
					num = ((((MailSrcMsg)(this)).Gid == ((MailSrcMsg)(other)).Gid) ? 0 : 9);
					break;
				case 12:
					num = (object.Equals(((MailSrcMsg)(this)).OssReason, ((MailSrcMsg)(other)).OssReason) ? 10 : 7);
					break;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (ossReason_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_00a0;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (((MailSrcMsg)(this)).Gid != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_00fa;
				case 6:
					num2 ^= ((MailSrcMsg)(this)).SrcType.GetHashCode();
					goto IL_0147;
				case 3:
					num2 ^= ((MailSrcMsg)(this)).Gid.GetHashCode();
					goto IL_00fa;
				case 8:
					num2 ^= ((MailSrcMsg)(this)).Name.GetHashCode();
					goto IL_00d9;
				case 11:
					num2 ^= ((MailSrcMsg)(this)).Address.GetHashCode();
					goto IL_0105;
				case 1:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 9:
					num2 ^= ((MailSrcMsg)(this)).OssReason.GetHashCode();
					goto IL_00a0;
				case 0:
					if (((MailSrcMsg)(this)).Address.Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0105;
				default:
					num2 = 1;
					if (((MailSrcMsg)(this)).SrcType != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0147;
				case 7:
					{
						if (((MailSrcMsg)(this)).Name.Length != 0)
						{
							num = 8;
							continue;
						}
						goto IL_00d9;
					}
					IL_00a0:
					num = 0;
					continue;
					IL_00fa:
					num = 7;
					continue;
					IL_0105:
					num = 1;
					continue;
					IL_00d9:
					num = 2;
					continue;
					IL_0147:
					num = 5;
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
						goto __obf_state_72_default;
			__obf_state_72_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((MailSrcMsg)(this)).Gid));
				goto IL_01c5;
			__obf_state_72_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_72_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((MailSrcMsg)(this)).Name));
				goto IL_0092;
			__obf_state_72_default:
				if (((MailSrcMsg)(this)).SrcType != 0)
				{
					goto __obf_state_72_4;
				}
				goto IL_0150;
			__obf_state_72_6:
				if (_unknownFields != null)
				{
					goto __obf_state_72_0;
				}
				return;
			__obf_state_72_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-890109571), (890109613)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((MailSrcMsg)(this)).Address));
				goto IL_015b;
			__obf_state_72_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((MailSrcMsg)(this)).OssReason));
				goto IL_009d;
			__obf_state_72_5:
				if (((MailSrcMsg)(this)).Gid != 0L)
				{
					goto __obf_state_72_3;
				}
				goto IL_01c5;
			__obf_state_72_7:
				if (((MailSrcMsg)(this)).Name.Length != 0)
				{
					goto __obf_state_72_10;
				}
				goto IL_0092;
			__obf_state_72_2:
				if (ossReason_ != null)
				{
					goto __obf_state_72_9;
				}
				goto IL_009d;
			__obf_state_72_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((MailSrcMsg)(this)).SrcType));
				goto IL_0150;
			__obf_state_72_8:
				{
					if (((MailSrcMsg)(this)).Address.Length != 0)
					{
						goto __obf_state_72_11;
					}
					goto IL_015b;
				}
			IL_0150:
				goto __obf_state_72_5;
			IL_0092:
				goto __obf_state_72_2;
			IL_009d:
				goto __obf_state_72_8;
			IL_015b:
				goto __obf_state_72_6;
			IL_01c5:
				goto __obf_state_72_7;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((MailSrcMsg)(this)).SrcType));
					goto IL_0225;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeUInt64Size((((MailSrcMsg)(this)).Gid));
					goto IL_01bc;
				case 3:
					if (((MailSrcMsg)(this)).Name.Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_01d2;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((MailSrcMsg)(this)).SrcType != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0225;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((MailSrcMsg)(this)).Address))));
					goto IL_00f1;
				case 10:
					if (((MailSrcMsg)(this)).Gid != 0L)
					{
						num = 4;
						continue;
					}
					goto IL_01bc;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((MailSrcMsg)(this)).Name));
					goto IL_01d2;
				case 7:
					if (((MailSrcMsg)(this)).Address.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00f1;
				case 6:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((MailSrcMsg)(this)).OssReason))));
					goto IL_00ce;
				case 0:
					{
						if (ossReason_ != null)
						{
							num = 5;
							continue;
						}
						goto IL_00ce;
					}
					IL_0225:
					num = 10;
					continue;
					IL_00ce:
					num = 7;
					continue;
					IL_01d2:
					num = 0;
					continue;
					IL_01bc:
					num = 3;
					continue;
					IL_00f1:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(MailSrcMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_73_default;
			__obf_state_73_2:
				((MailSrcMsg)(this)).Name = (string)(((MailSrcMsg)(other)).Name);
				goto IL_013d;
			__obf_state_73_default:
				if (((MailSrcMsg)(other)).SrcType != 0)
				{
					goto __obf_state_73_1;
				}
				goto IL_0148;
			__obf_state_73_5:
				if (((MailSrcMsg)(other)).Name.Length != 0)
				{
					goto __obf_state_73_2;
				}
				goto IL_013d;
			__obf_state_73_8:
				if (other.ossReason_ != null)
				{
					goto __obf_state_73_0;
				}
				goto IL_00a9;
			__obf_state_73_10:
				((MailSrcMsg)(this)).Gid = (((MailSrcMsg)(other)).Gid);
				goto IL_00c6;
			__obf_state_73_1:
				((MailSrcMsg)(this)).SrcType = (((MailSrcMsg)(other)).SrcType);
				goto IL_0148;
			__obf_state_73_3:
				if (((MailSrcMsg)(other)).Gid != 0L)
				{
					goto __obf_state_73_10;
				}
				goto IL_00c6;
			__obf_state_73_12:
				((MailSrcMsg)(this)).OssReason = (MailOssReasonMsg)(new MailOssReasonMsg());
				goto IL_010c;
			__obf_state_73_6:
				((MailOssReasonMsg)(((MailSrcMsg)(this)).OssReason)).MergeFrom((MailOssReasonMsg)(((MailSrcMsg)(other)).OssReason));
				goto IL_00a9;
			__obf_state_73_7:
				if (((MailSrcMsg)(other)).Address.Length != 0)
				{
					goto __obf_state_73_9;
				}
				goto IL_007c;
			__obf_state_73_0:
				if (ossReason_ == null)
				{
					goto __obf_state_73_12;
				}
				goto IL_010c;
			__obf_state_73_9:
				((MailSrcMsg)(this)).Address = (string)(((MailSrcMsg)(other)).Address);
				goto IL_007c;
			__obf_state_73_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007c:
				goto __obf_state_73_4;
			IL_010c:
				goto __obf_state_73_6;
			IL_013d:
				goto __obf_state_73_8;
			IL_00c6:
				goto __obf_state_73_5;
			IL_0148:
				goto __obf_state_73_3;
			IL_00a9:
				goto __obf_state_73_7;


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
					case 7:
						((MailSrcMsg)(this)).SrcType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((MailSrcMsg)(this)).OssReason));
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 1:
						((MailSrcMsg)(this)).OssReason = (MailOssReasonMsg)(new MailOssReasonMsg());
						goto IL_00ad;
					case 12:
						num = ((num2 == (uint)8) ? 7 : 10);
						continue;
					case 13:
						if (num2 == (uint)(42))
						{
							num = 14;
							continue;
						}
						goto IL_005a;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if (ossReason_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_00ad;
					case 6:
						((MailSrcMsg)(this)).Gid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 2:
						((MailSrcMsg)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 10:
						if (num2 == (uint)16)
						{
							num = 6;
							continue;
						}
						goto IL_005a;
					default:
						num = ((num2 > (uint)16) ? 9 : 12);
						continue;
					case 9:
						num = ((num2 != (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 8 : 2);
						continue;
					case 14:
						((MailSrcMsg)(this)).Address = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 8:
						{
							num = ((num2 != (uint)34) ? 13 : 5);
							continue;
						}
						IL_005a:
						num = 0;
						continue;
						IL_00ad:
						num = 11;
						continue;
					}
					break;
				}
			}
		}
	}
}
