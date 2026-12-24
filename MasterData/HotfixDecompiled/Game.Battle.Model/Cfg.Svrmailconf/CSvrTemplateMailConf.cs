namespace Cfg.Svrmailconf
{
	public sealed class CSvrTemplateMailConf : IMessage<CSvrTemplateMailConf>, IMessage, IEquatable<CSvrTemplateMailConf>, IDeepCloneable<CSvrTemplateMailConf>, IBufferMessage
	{
		private static readonly MessageParser<CSvrTemplateMailConf> _parser = new MessageParser<CSvrTemplateMailConf>(() => new CSvrTemplateMailConf());

		private UnknownFieldSet _unknownFields;

		private int _hasBits0;

		public const int TplIdFieldNumber = 1;

		private int tplId_;

		public const int SenderFieldNumber = 2;

		private string sender_ = "";

		public const int AddressFieldNumber = 3;

		private string address_ = "";

		public const int MailTitleFieldNumber = 4;

		private string mailTitle_ = "";

		public const int MailContentFieldNumber = 5;

		private string mailContent_ = "";

		public const int SrcTypeFieldNumber = 6;

		private EMailSrcType srcType_;

		public const int SrcNameFieldNumber = 7;

		private string srcName_ = "";

		public const int ExpireTypeFieldNumber = 8;

		private int expireType_;

		public const int RelExpireTimeFieldNumber = 9;

		private int relExpireTime_;

		public const int AbsExpireTimeFieldNumber = 10;

		private long absExpireTime_;

		public const int SysJumpFieldNumber = 11;

		private int sysJump_;

		public const int ClientWebJumpFieldNumber = 12;

		private string clientWebJump_ = "";

		public const int AttachmentListFieldNumber = 13;

		private static readonly FieldCodec<Attachment> _repeated_attachmentList_codec = FieldCodec.ForMessage(((uint)106), (MessageParser<Attachment>)(Attachment.Parser));

		private readonly RepeatedField<Attachment> attachmentList_ = new RepeatedField<Attachment>();

		[DebuggerNonUserCode]
		public static MessageParser<CSvrTemplateMailConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSvrmailconfReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CSvrTemplateMailConf.Descriptor;

		[DebuggerNonUserCode]
		public int TplId
		{
			get
			{
				return tplId_;
			}
			set
			{
				tplId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Sender
		{
			get
			{
				return sender_;
			}
			set
			{
				sender_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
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
		public string MailTitle
		{
			get
			{
				return mailTitle_;
			}
			set
			{
				mailTitle_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string MailContent
		{
			get
			{
				return mailContent_;
			}
			set
			{
				mailContent_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public EMailSrcType SrcType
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
		public string SrcName
		{
			get
			{
				return srcName_;
			}
			set
			{
				srcName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int ExpireType
		{
			get
			{
				return expireType_;
			}
			set
			{
				expireType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RelExpireTime
		{
			get
			{
				return relExpireTime_;
			}
			set
			{
				relExpireTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long AbsExpireTime
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return absExpireTime_;
					case 0:
						return 0;
					}
					num = (((_hasBits0 & (1)) != 0) ? 2 : 0);
				}
			}
			set
			{
				_hasBits0 |= 1;
				absExpireTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasAbsExpireTime => (uint)(_hasBits0 & ExprUtility.Xor((-2097817526), (-2097817525))) > (uint)(0);

		[DebuggerNonUserCode]
		public int SysJump
		{
			get
			{
				return sysJump_;
			}
			set
			{
				sysJump_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string ClientWebJump
		{
			get
			{
				return clientWebJump_;
			}
			set
			{
				clientWebJump_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<Attachment> AttachmentList => attachmentList_;

		[DebuggerNonUserCode]
		public CSvrTemplateMailConf()
		{
		}

		[DebuggerNonUserCode]
		public CSvrTemplateMailConf(CSvrTemplateMailConf other)
			: this()
		{
			_hasBits0 = other._hasBits0;
			tplId_ = other.tplId_;
			sender_ = other.sender_;
			address_ = other.address_;
			mailTitle_ = other.mailTitle_;
			mailContent_ = other.mailContent_;
			srcType_ = other.srcType_;
			srcName_ = other.srcName_;
			expireType_ = other.expireType_;
			relExpireTime_ = other.relExpireTime_;
			absExpireTime_ = other.absExpireTime_;
			sysJump_ = other.sysJump_;
			clientWebJump_ = other.clientWebJump_;
			attachmentList_ = ((RepeatedField<Attachment>)(other.attachmentList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CSvrTemplateMailConf Clone()
		{
			return new CSvrTemplateMailConf(this);
		}

		[DebuggerNonUserCode]
		public void ClearAbsExpireTime()
		{
			_hasBits0 &= -2;
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CSvrTemplateMailConf)(this)).Equals((CSvrTemplateMailConf)(other as CSvrTemplateMailConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CSvrTemplateMailConf other)
		{
			int num = ((other != null) ? 29 : 22);
			while (true)
			{
				switch (num)
				{
				case 29:
					num = ((other != this) ? 10 : 3);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 10:
					num = ((((CSvrTemplateMailConf)(this)).TplId != ((CSvrTemplateMailConf)(other)).TplId) ? 23 : 2);
					break;
				case 14:
					return (byte)(0) != 0;
				case 2:
					num = ((!(((CSvrTemplateMailConf)(this)).Sender != ((CSvrTemplateMailConf)(other)).Sender)) ? 15 : 26);
					break;
				case 4:
					num = ((((CSvrTemplateMailConf)(this)).AbsExpireTime == ((CSvrTemplateMailConf)(other)).AbsExpireTime) ? 24 : 13);
					break;
				case 18:
					return (byte)(0) != 0;
				case 0:
					num = ((!(((CSvrTemplateMailConf)(this)).MailTitle != ((CSvrTemplateMailConf)(other)).MailTitle)) ? 25 : 19);
					break;
				case 15:
					num = ((((CSvrTemplateMailConf)(this)).Address != ((CSvrTemplateMailConf)(other)).Address) ? 8 : 0);
					break;
				case 5:
					num = ((!(((CSvrTemplateMailConf)(this)).SrcName != ((CSvrTemplateMailConf)(other)).SrcName)) ? 11 : 16);
					break;
				case 28:
					num = ((!((RepeatedField<Attachment>)(attachmentList_)).Equals((RepeatedField<Attachment>)(other.attachmentList_))) ? 14 : 21);
					break;
				case 17:
					num = ((((CSvrTemplateMailConf)(this)).SrcType == ((CSvrTemplateMailConf)(other)).SrcType) ? 5 : 6);
					break;
				case 23:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 1:
					num = ((((CSvrTemplateMailConf)(this)).RelExpireTime == ((CSvrTemplateMailConf)(other)).RelExpireTime) ? 4 : 12);
					break;
				case 12:
					return (byte)(0) != 0;
				case 19:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 26:
					return (byte)(0) != 0;
				case 16:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 27:
					return (byte)(0) != 0;
				case 25:
					num = ((((CSvrTemplateMailConf)(this)).MailContent != ((CSvrTemplateMailConf)(other)).MailContent) ? 18 : 17);
					break;
				case 7:
					return (byte)(0) != 0;
				case 20:
					num = ((((CSvrTemplateMailConf)(this)).ClientWebJump != ((CSvrTemplateMailConf)(other)).ClientWebJump) ? 27 : 28);
					break;
				case 9:
					return (byte)(0) != 0;
				case 11:
					num = ((((CSvrTemplateMailConf)(this)).ExpireType == ((CSvrTemplateMailConf)(other)).ExpireType) ? 1 : 7);
					break;
				case 24:
					num = ((((CSvrTemplateMailConf)(this)).SysJump == ((CSvrTemplateMailConf)(other)).SysJump) ? 20 : 9);
					break;
				case 21:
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
				case 10:
					num2 ^= ((CSvrTemplateMailConf)(this)).TplId.GetHashCode();
					goto IL_01eb;
				case 6:
					num2 = ExprUtility.Xor((num2), (((CSvrTemplateMailConf)(this)).AbsExpireTime.GetHashCode()));
					goto IL_036b;
				case 11:
					if (((CSvrTemplateMailConf)(this)).SysJump != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0445;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CSvrTemplateMailConf)(this)).TplId != 0)
					{
						num = 10;
						continue;
					}
					goto IL_01eb;
				case 21:
					num2 ^= ((CSvrTemplateMailConf)(this)).SrcType.GetHashCode();
					goto IL_02f5;
				case 2:
					if (((CSvrTemplateMailConf)(this)).SrcType != EMailSrcType.Invalid)
					{
						num = 21;
						continue;
					}
					goto IL_02f5;
				case 15:
					num2 = ExprUtility.Xor((num2), (((CSvrTemplateMailConf)(this)).ClientWebJump.GetHashCode()));
					goto IL_0451;
				case 5:
					num2 ^= ((CSvrTemplateMailConf)(this)).ExpireType.GetHashCode();
					goto IL_035f;
				case 7:
					if (((CSvrTemplateMailConf)(this)).MailContent.Length != 0)
					{
						num = 9;
						continue;
					}
					goto IL_028a;
				case 19:
					num2 = ExprUtility.Xor((num2), (((CSvrTemplateMailConf)(this)).SysJump.GetHashCode()));
					goto IL_0445;
				case 24:
					if (((CSvrTemplateMailConf)(this)).HasAbsExpireTime)
					{
						num = 6;
						continue;
					}
					goto IL_036b;
				case 16:
					if (((CSvrTemplateMailConf)(this)).ClientWebJump.Length != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0451;
				case 0:
					if (((CSvrTemplateMailConf)(this)).MailTitle.Length != 0)
					{
						num = 18;
						continue;
					}
					goto IL_0093;
				case 4:
					num2 ^= attachmentList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 25;
						continue;
					}
					break;
				case 20:
					if (((CSvrTemplateMailConf)(this)).Address.Length != 0)
					{
						num = 17;
						continue;
					}
					goto IL_02a2;
				case 12:
					if (((CSvrTemplateMailConf)(this)).Sender.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_02c6;
				case 9:
					num2 ^= ((CSvrTemplateMailConf)(this)).MailContent.GetHashCode();
					goto IL_028a;
				case 25:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 13:
					num2 ^= ((CSvrTemplateMailConf)(this)).RelExpireTime.GetHashCode();
					goto IL_02d2;
				case 17:
					num2 = ExprUtility.Xor((num2), (((CSvrTemplateMailConf)(this)).Address.GetHashCode()));
					goto IL_02a2;
				case 22:
					if (((CSvrTemplateMailConf)(this)).SrcName.Length != 0)
					{
						num = 14;
						continue;
					}
					goto IL_020c;
				case 14:
					num2 = ExprUtility.Xor((num2), (((CSvrTemplateMailConf)(this)).SrcName.GetHashCode()));
					goto IL_020c;
				case 18:
					num2 ^= ((CSvrTemplateMailConf)(this)).MailTitle.GetHashCode();
					goto IL_0093;
				case 8:
					if (((CSvrTemplateMailConf)(this)).RelExpireTime != 0)
					{
						num = 13;
						continue;
					}
					goto IL_02d2;
				case 23:
					if (((CSvrTemplateMailConf)(this)).ExpireType != 0)
					{
						num = 5;
						continue;
					}
					goto IL_035f;
				case 3:
					{
						num2 ^= ((CSvrTemplateMailConf)(this)).Sender.GetHashCode();
						goto IL_02c6;
					}
					IL_036b:
					num = 11;
					continue;
					IL_020c:
					num = 23;
					continue;
					IL_02d2:
					num = 24;
					continue;
					IL_02f5:
					num = 22;
					continue;
					IL_02c6:
					num = 20;
					continue;
					IL_02a2:
					num = 0;
					continue;
					IL_0093:
					num = 7;
					continue;
					IL_01eb:
					num = 12;
					continue;
					IL_0445:
					num = 16;
					continue;
					IL_028a:
					num = 2;
					continue;
					IL_035f:
					num = 8;
					continue;
					IL_0451:
					num = 4;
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
						goto __obf_state_386_default;
			__obf_state_386_11:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_386_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrTemplateMailConf)(this)).Sender));
				goto IL_01c8;
			__obf_state_386_3:
				if (((CSvrTemplateMailConf)(this)).HasAbsExpireTime)
				{
					goto __obf_state_386_21;
				}
				goto IL_048e;
			__obf_state_386_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrTemplateMailConf)(this)).ExpireType));
				goto IL_00f7;
			__obf_state_386_23:
				if (((CSvrTemplateMailConf)(this)).MailTitle.Length != 0)
				{
					goto __obf_state_386_9;
				}
				goto IL_038b;
			__obf_state_386_default:
				if (((CSvrTemplateMailConf)(this)).TplId != 0)
				{
					goto __obf_state_386_5;
				}
				goto IL_02e7;
			__obf_state_386_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrTemplateMailConf)(this)).SrcName));
				goto IL_0286;
			__obf_state_386_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrTemplateMailConf)(this)).MailContent));
				goto IL_04ec;
			__obf_state_386_7:
				if (((CSvrTemplateMailConf)(this)).Sender.Length != 0)
				{
					goto __obf_state_386_10;
				}
				goto IL_01c8;
			__obf_state_386_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrTemplateMailConf)(this)).TplId));
				goto IL_02e7;
			__obf_state_386_6:
				if (((CSvrTemplateMailConf)(this)).RelExpireTime != 0)
				{
					goto __obf_state_386_20;
				}
				goto IL_04be;
			__obf_state_386_1:
				if (((CSvrTemplateMailConf)(this)).SrcName.Length != 0)
				{
					goto __obf_state_386_17;
				}
				goto IL_0286;
			__obf_state_386_18:
				if (((CSvrTemplateMailConf)(this)).MailContent.Length != 0)
				{
					goto __obf_state_386_2;
				}
				goto IL_04ec;
			__obf_state_386_15:
				if (((CSvrTemplateMailConf)(this)).ExpireType != 0)
				{
					goto __obf_state_386_25;
				}
				goto IL_00f7;
			__obf_state_386_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrTemplateMailConf)(this)).RelExpireTime));
				goto IL_04be;
			__obf_state_386_4:
				if (((CSvrTemplateMailConf)(this)).SrcType != EMailSrcType.Invalid)
				{
					goto __obf_state_386_8;
				}
				goto IL_01fe;
			__obf_state_386_0:
				if (((CSvrTemplateMailConf)(this)).SysJump != 0)
				{
					goto __obf_state_386_22;
				}
				goto IL_04b3;
			__obf_state_386_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CSvrTemplateMailConf)(this)).AbsExpireTime));
				goto IL_048e;
			__obf_state_386_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CSvrTemplateMailConf)(this)).SrcType));
				goto IL_01fe;
			__obf_state_386_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrTemplateMailConf)(this)).MailTitle));
				goto IL_038b;
			__obf_state_386_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrTemplateMailConf)(this)).SysJump));
				goto IL_04b3;
			__obf_state_386_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrTemplateMailConf)(this)).ClientWebJump));
				goto IL_03ef;
			__obf_state_386_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrTemplateMailConf)(this)).Address));
				goto IL_02f2;
			__obf_state_386_14:
				if (((CSvrTemplateMailConf)(this)).Address.Length != 0)
				{
					goto __obf_state_386_13;
				}
				goto IL_02f2;
			__obf_state_386_19:
				if (((CSvrTemplateMailConf)(this)).ClientWebJump.Length != 0)
				{
					goto __obf_state_386_16;
				}
				goto IL_03ef;
			__obf_state_386_12:
				{
					((RepeatedField<Attachment>)(attachmentList_)).WriteTo(ref output, (FieldCodec<Attachment>)(_repeated_attachmentList_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_386_11;
					}
					return;
				}
			IL_02e7:
				goto __obf_state_386_7;
			IL_02f2:
				goto __obf_state_386_23;
			IL_03ef:
				goto __obf_state_386_12;
			IL_01c8:
				goto __obf_state_386_14;
			IL_04b3:
				goto __obf_state_386_19;
			IL_038b:
				goto __obf_state_386_18;
			IL_01fe:
				goto __obf_state_386_1;
			IL_00f7:
				goto __obf_state_386_6;
			IL_04be:
				goto __obf_state_386_3;
			IL_048e:
				goto __obf_state_386_0;
			IL_04ec:
				goto __obf_state_386_4;
			IL_0286:
				goto __obf_state_386_15;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 18;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((CSvrTemplateMailConf)(this)).TplId != 0)
					{
						num = 17;
						continue;
					}
					goto IL_051a;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CSvrTemplateMailConf)(this)).SysJump));
					goto IL_01d2;
				case 10:
					if (((CSvrTemplateMailConf)(this)).SysJump != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01d2;
				case 9:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((CSvrTemplateMailConf)(this)).MailContent))));
					goto IL_0076;
				case 0:
					if (((CSvrTemplateMailConf)(this)).MailContent.Length != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0076;
				case 17:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CSvrTemplateMailConf)(this)).TplId))));
					goto IL_051a;
				case 21:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((CSvrTemplateMailConf)(this)).MailTitle))));
					goto IL_01dd;
				case 4:
					if (((CSvrTemplateMailConf)(this)).HasAbsExpireTime)
					{
						num = 25;
						continue;
					}
					goto IL_045a;
				case 23:
					if (((CSvrTemplateMailConf)(this)).Sender.Length != 0)
					{
						num = 24;
						continue;
					}
					goto IL_0198;
				case 16:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((CSvrTemplateMailConf)(this)).SrcType));
					goto IL_021e;
				case 1:
					if (((CSvrTemplateMailConf)(this)).SrcType != EMailSrcType.Invalid)
					{
						num = 16;
						continue;
					}
					goto IL_021e;
				case 22:
					if (((CSvrTemplateMailConf)(this)).SrcName.Length != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0330;
				case 15:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((CSvrTemplateMailConf)(this)).ClientWebJump))));
					goto IL_00c8;
				case 11:
					if (((CSvrTemplateMailConf)(this)).Address.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00f3;
				case 14:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 6:
					if (((CSvrTemplateMailConf)(this)).ExpireType != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0504;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CSvrTemplateMailConf)(this)).SrcName));
					goto IL_0330;
				case 24:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CSvrTemplateMailConf)(this)).Sender));
					goto IL_0198;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CSvrTemplateMailConf)(this)).ExpireType))));
					goto IL_0504;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((CSvrTemplateMailConf)(this)).Address))));
					goto IL_00f3;
				case 25:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt64Size((((CSvrTemplateMailConf)(this)).AbsExpireTime))));
					goto IL_045a;
				case 19:
					num2 += ((RepeatedField<Attachment>)(attachmentList_)).CalculateSize((FieldCodec<Attachment>)(_repeated_attachmentList_codec));
					if (_unknownFields != null)
					{
						num = 14;
						continue;
					}
					break;
				case 7:
					if (((CSvrTemplateMailConf)(this)).ClientWebJump.Length != 0)
					{
						num = 15;
						continue;
					}
					goto IL_00c8;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CSvrTemplateMailConf)(this)).RelExpireTime));
					goto IL_050f;
				case 20:
					if (((CSvrTemplateMailConf)(this)).RelExpireTime != 0)
					{
						num = 5;
						continue;
					}
					goto IL_050f;
				case 12:
					{
						if (((CSvrTemplateMailConf)(this)).MailTitle.Length != 0)
						{
							num = 21;
							continue;
						}
						goto IL_01dd;
					}
					IL_01dd:
					num = 0;
					continue;
					IL_050f:
					num = 4;
					continue;
					IL_0504:
					num = 20;
					continue;
					IL_0076:
					num = 1;
					continue;
					IL_00f3:
					num = 12;
					continue;
					IL_00c8:
					num = 19;
					continue;
					IL_0330:
					num = 6;
					continue;
					IL_051a:
					num = 23;
					continue;
					IL_021e:
					num = 22;
					continue;
					IL_0198:
					num = 11;
					continue;
					IL_01d2:
					num = 7;
					continue;
					IL_045a:
					num = 10;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CSvrTemplateMailConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_387_default;
			__obf_state_387_1:
				((CSvrTemplateMailConf)(this)).RelExpireTime = (((CSvrTemplateMailConf)(other)).RelExpireTime);
				goto IL_007a;
			__obf_state_387_5:
				((CSvrTemplateMailConf)(this)).ExpireType = (((CSvrTemplateMailConf)(other)).ExpireType);
				goto IL_029b;
			__obf_state_387_7:
				((CSvrTemplateMailConf)(this)).SrcType = (EMailSrcType)((int)((CSvrTemplateMailConf)(other)).SrcType);
				goto IL_0206;
			__obf_state_387_default:
				if (((CSvrTemplateMailConf)(other)).TplId != 0)
				{
					goto __obf_state_387_16;
				}
				goto IL_035a;
			__obf_state_387_8:
				if (((CSvrTemplateMailConf)(other)).MailTitle.Length != 0)
				{
					goto __obf_state_387_14;
				}
				goto IL_0243;
			__obf_state_387_13:
				((CSvrTemplateMailConf)(this)).SrcName = (string)(((CSvrTemplateMailConf)(other)).SrcName);
				goto IL_00c8;
			__obf_state_387_15:
				if (((CSvrTemplateMailConf)(other)).SysJump != 0)
				{
					goto __obf_state_387_9;
				}
				goto IL_01d6;
			__obf_state_387_0:
				((CSvrTemplateMailConf)(this)).AbsExpireTime = (((CSvrTemplateMailConf)(other)).AbsExpireTime);
				goto IL_013f;
			__obf_state_387_18:
				if (((CSvrTemplateMailConf)(other)).HasAbsExpireTime)
				{
					goto __obf_state_387_0;
				}
				goto IL_013f;
			__obf_state_387_24:
				if (((CSvrTemplateMailConf)(other)).MailContent.Length != 0)
				{
					goto __obf_state_387_12;
				}
				goto IL_02f9;
			__obf_state_387_23:
				if (((CSvrTemplateMailConf)(other)).Sender.Length != 0)
				{
					goto __obf_state_387_21;
				}
				goto IL_00ee;
			__obf_state_387_10:
				if (((CSvrTemplateMailConf)(other)).Address.Length != 0)
				{
					goto __obf_state_387_2;
				}
				goto IL_01cb;
			__obf_state_387_21:
				((CSvrTemplateMailConf)(this)).Sender = (string)(((CSvrTemplateMailConf)(other)).Sender);
				goto IL_00ee;
			__obf_state_387_6:
				if (((CSvrTemplateMailConf)(other)).RelExpireTime != 0)
				{
					goto __obf_state_387_1;
				}
				goto IL_007a;
			__obf_state_387_20:
				if (((CSvrTemplateMailConf)(other)).SrcName.Length != 0)
				{
					goto __obf_state_387_13;
				}
				goto IL_00c8;
			__obf_state_387_2:
				((CSvrTemplateMailConf)(this)).Address = (string)(((CSvrTemplateMailConf)(other)).Address);
				goto IL_01cb;
			__obf_state_387_22:
				if (((CSvrTemplateMailConf)(other)).ClientWebJump.Length != 0)
				{
					goto __obf_state_387_17;
				}
				goto IL_02ee;
			__obf_state_387_16:
				((CSvrTemplateMailConf)(this)).TplId = (((CSvrTemplateMailConf)(other)).TplId);
				goto IL_035a;
			__obf_state_387_17:
				((CSvrTemplateMailConf)(this)).ClientWebJump = (string)(((CSvrTemplateMailConf)(other)).ClientWebJump);
				goto IL_02ee;
			__obf_state_387_14:
				((CSvrTemplateMailConf)(this)).MailTitle = (string)(((CSvrTemplateMailConf)(other)).MailTitle);
				goto IL_0243;
			__obf_state_387_12:
				((CSvrTemplateMailConf)(this)).MailContent = (string)(((CSvrTemplateMailConf)(other)).MailContent);
				goto IL_02f9;
			__obf_state_387_3:
				if (((CSvrTemplateMailConf)(other)).SrcType != EMailSrcType.Invalid)
				{
					goto __obf_state_387_7;
				}
				goto IL_0206;
			__obf_state_387_9:
				((CSvrTemplateMailConf)(this)).SysJump = (((CSvrTemplateMailConf)(other)).SysJump);
				goto IL_01d6;
			__obf_state_387_19:
				if (((CSvrTemplateMailConf)(other)).ExpireType != 0)
				{
					goto __obf_state_387_5;
				}
				goto IL_029b;
			__obf_state_387_11:
				{
					((RepeatedField<Attachment>)(attachmentList_)).Add((IEnumerable<Attachment>)(other.attachmentList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0243:
				goto __obf_state_387_24;
			IL_02ee:
				goto __obf_state_387_11;
			IL_007a:
				goto __obf_state_387_18;
			IL_035a:
				goto __obf_state_387_23;
			IL_01cb:
				goto __obf_state_387_8;
			IL_00ee:
				goto __obf_state_387_10;
			IL_0206:
				goto __obf_state_387_20;
			IL_02f9:
				goto __obf_state_387_3;
			IL_013f:
				goto __obf_state_387_15;
			IL_029b:
				goto __obf_state_387_6;
			IL_01d6:
				goto __obf_state_387_22;
			IL_00c8:
				goto __obf_state_387_19;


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
					case 20:
						if (num2 != (uint)(26))
						{
							goto IL_02ee;
						}
						num = 29;
						continue;
					case 6:
						num = ((num2 != (uint)(58)) ? 0 : 5);
						continue;
					case 29:
						((CSvrTemplateMailConf)(this)).Address = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 26:
						if (num2 != (uint)106)
						{
							goto IL_02ee;
						}
						num = 3;
						continue;
					case 8:
						((CSvrTemplateMailConf)(this)).MailContent = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 2:
						if (num2 != (uint)ExprUtility.Add((-1630708005), (1630708093)))
						{
							goto IL_02ee;
						}
						num = 12;
						continue;
					default:
						num = ((num2 <= (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 28 : 30);
						continue;
					case 18:
						((CSvrTemplateMailConf)(this)).ExpireType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((CSvrTemplateMailConf)(this)).ClientWebJump = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 17:
						num = ((num2 == (uint)(42)) ? 8 : 14);
						continue;
					case 5:
						((CSvrTemplateMailConf)(this)).SrcName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 3:
						((RepeatedField<Attachment>)(attachmentList_)).AddEntriesFrom(ref input, (FieldCodec<Attachment>)(_repeated_attachmentList_codec));
						break;
					case 28:
						num = ((num2 > (uint)(26)) ? 19 : 4);
						continue;
					case 25:
						num = ((num2 == (uint)18) ? 21 : 20);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 16;
						continue;
					case 19:
						num = ((num2 != (uint)34) ? 17 : 31);
						continue;
					case 24:
						((CSvrTemplateMailConf)(this)).RelExpireTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 23:
						num = ((num2 != (uint)80) ? 2 : 27);
						continue;
					case 4:
						num = ((num2 != (uint)8) ? 25 : 10);
						continue;
					case 0:
						num = ((num2 != (uint)64) ? 9 : 18);
						continue;
					case 12:
						((CSvrTemplateMailConf)(this)).SysJump = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 22:
						num = ((num2 != (uint)98) ? 26 : 11);
						continue;
					case 31:
						((CSvrTemplateMailConf)(this)).MailTitle = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 14:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_02ee;
						}
						num = 15;
						continue;
					case 9:
						if (num2 != (uint)72)
						{
							goto IL_02ee;
						}
						num = 24;
						continue;
					case 30:
						num = ((num2 <= (uint)72) ? 6 : 13);
						continue;
					case 27:
						((CSvrTemplateMailConf)(this)).AbsExpireTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 21:
						((CSvrTemplateMailConf)(this)).Sender = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 15:
						((CSvrTemplateMailConf)(this)).SrcType = (EMailSrcType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 10:
						((CSvrTemplateMailConf)(this)).TplId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						num = ((num2 <= (uint)(88)) ? 23 : 22);
						continue;
					case 7:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_02ee:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
