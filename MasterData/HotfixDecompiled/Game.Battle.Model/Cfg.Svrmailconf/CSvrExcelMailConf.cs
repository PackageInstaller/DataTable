namespace Cfg.Svrmailconf
{
	public sealed class CSvrExcelMailConf : IMessage<CSvrExcelMailConf>, IMessage, IEquatable<CSvrExcelMailConf>, IDeepCloneable<CSvrExcelMailConf>, IBufferMessage
	{
		private static readonly MessageParser<CSvrExcelMailConf> _parser = new MessageParser<CSvrExcelMailConf>(() => new CSvrExcelMailConf());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int SenderFieldNumber = 2;

		private string sender_ = "";

		public const int AddressFieldNumber = 3;

		private string address_ = "";

		public const int MailTitleFieldNumber = 4;

		private string mailTitle_ = "";

		public const int MailContentFieldNumber = 5;

		private string mailContent_ = "";

		public const int BeginTimeFieldNumber = 6;

		private long beginTime_;

		public const int EndTimeFieldNumber = 7;

		private long endTime_;

		public const int RegBeginTimeFieldNumber = 8;

		private long regBeginTime_;

		public const int RegEndTimeFieldNumber = 9;

		private long regEndTime_;

		public const int ExpireTypeFieldNumber = 10;

		private int expireType_;

		public const int RelExpireTimeFieldNumber = 11;

		private int relExpireTime_;

		public const int AbsExpireTimeFieldNumber = 12;

		private long absExpireTime_;

		public const int BlackListFieldNumber = 13;

		private string blackList_ = "";

		public const int WhiteListFieldNumber = 14;

		private string whiteList_ = "";

		public const int ZoneAllFieldNumber = 15;

		private int zoneAll_;

		public const int ZoneListFieldNumber = 16;

		private static readonly FieldCodec<global::Cfg.All.Vector2> _repeated_zoneList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Multiply((-846042475), (-2037088262))), (MessageParser<Cfg.All.Vector2>)(Cfg.All.Vector2.Parser));

		private readonly RepeatedField<global::Cfg.All.Vector2> zoneList_ = new RepeatedField<global::Cfg.All.Vector2>();

		public const int MinClientVerFieldNumber = 17;

		private int minClientVer_;

		public const int MaxClientVerFieldNumber = 18;

		private int maxClientVer_;

		public const int SysJumpFieldNumber = 19;

		private int sysJump_;

		public const int ClientWebJumpFieldNumber = 20;

		private string clientWebJump_ = "";

		public const int AttachmentListFieldNumber = 21;

		private static readonly FieldCodec<Attachment> _repeated_attachmentList_codec = FieldCodec.ForMessage(((uint)170), (MessageParser<Attachment>)(Attachment.Parser));

		private readonly RepeatedField<Attachment> attachmentList_ = new RepeatedField<Attachment>();

		[DebuggerNonUserCode]
		public static MessageParser<CSvrExcelMailConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSvrmailconfReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CSvrExcelMailConf.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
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
		public long BeginTime
		{
			get
			{
				return beginTime_;
			}
			set
			{
				beginTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long EndTime
		{
			get
			{
				return endTime_;
			}
			set
			{
				endTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long RegBeginTime
		{
			get
			{
				return regBeginTime_;
			}
			set
			{
				regBeginTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long RegEndTime
		{
			get
			{
				return regEndTime_;
			}
			set
			{
				regEndTime_ = value;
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
				return absExpireTime_;
			}
			set
			{
				absExpireTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string BlackList
		{
			get
			{
				return blackList_;
			}
			set
			{
				blackList_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string WhiteList
		{
			get
			{
				return whiteList_;
			}
			set
			{
				whiteList_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int ZoneAll
		{
			get
			{
				return zoneAll_;
			}
			set
			{
				zoneAll_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.All.Vector2> ZoneList => zoneList_;

		[DebuggerNonUserCode]
		public int MinClientVer
		{
			get
			{
				return minClientVer_;
			}
			set
			{
				minClientVer_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxClientVer
		{
			get
			{
				return maxClientVer_;
			}
			set
			{
				maxClientVer_ = value;
			}
		}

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
		public CSvrExcelMailConf()
		{
		}

		[DebuggerNonUserCode]
		public CSvrExcelMailConf(CSvrExcelMailConf other)
			: this()
		{
			id_ = other.id_;
			sender_ = other.sender_;
			address_ = other.address_;
			mailTitle_ = other.mailTitle_;
			mailContent_ = other.mailContent_;
			beginTime_ = other.beginTime_;
			endTime_ = other.endTime_;
			regBeginTime_ = other.regBeginTime_;
			regEndTime_ = other.regEndTime_;
			expireType_ = other.expireType_;
			relExpireTime_ = other.relExpireTime_;
			absExpireTime_ = other.absExpireTime_;
			blackList_ = other.blackList_;
			whiteList_ = other.whiteList_;
			zoneAll_ = other.zoneAll_;
			zoneList_ = ((RepeatedField<Cfg.All.Vector2>)(other.zoneList_)).Clone();
			minClientVer_ = other.minClientVer_;
			maxClientVer_ = other.maxClientVer_;
			sysJump_ = other.sysJump_;
			clientWebJump_ = other.clientWebJump_;
			attachmentList_ = ((RepeatedField<Attachment>)(other.attachmentList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CSvrExcelMailConf Clone()
		{
			return new CSvrExcelMailConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CSvrExcelMailConf)(this)).Equals((CSvrExcelMailConf)(other as CSvrExcelMailConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CSvrExcelMailConf other)
		{
			int num = ((other != null) ? 44 : 3);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 36:
					return (byte)(0) != 0;
				case 23:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 25:
					num = ((((CSvrExcelMailConf)(this)).RegBeginTime == ((CSvrExcelMailConf)(other)).RegBeginTime) ? 39 : 8);
					break;
				case 15:
					return (byte)(0) != 0;
				case 31:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((CSvrExcelMailConf)(this)).MaxClientVer == ((CSvrExcelMailConf)(other)).MaxClientVer) ? 1 : 10);
					break;
				case 30:
					num = ((((CSvrExcelMailConf)(this)).BeginTime == ((CSvrExcelMailConf)(other)).BeginTime) ? 22 : 31);
					break;
				case 16:
					num = (((RepeatedField<Cfg.All.Vector2>)(zoneList_)).Equals((RepeatedField<Cfg.All.Vector2>)(other.zoneList_)) ? 33 : 37);
					break;
				case 27:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 26:
					num = ((!((RepeatedField<Attachment>)(attachmentList_)).Equals((RepeatedField<Attachment>)(other.attachmentList_))) ? 32 : 42);
					break;
				case 14:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 19:
					num = ((((CSvrExcelMailConf)(this)).Id != ((CSvrExcelMailConf)(other)).Id) ? 20 : 34);
					break;
				case 2:
					return (byte)(0) != 0;
				case 20:
					return (byte)(0) != 0;
				case 21:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 24:
					num = ((((CSvrExcelMailConf)(this)).BlackList != ((CSvrExcelMailConf)(other)).BlackList) ? 14 : 17);
					break;
				case 29:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 39:
					num = ((((CSvrExcelMailConf)(this)).RegEndTime != ((CSvrExcelMailConf)(other)).RegEndTime) ? 40 : 11);
					break;
				case 32:
					return (byte)(0) != 0;
				case 9:
					num = ((((CSvrExcelMailConf)(this)).ClientWebJump != ((CSvrExcelMailConf)(other)).ClientWebJump) ? 27 : 26);
					break;
				case 22:
					num = ((((CSvrExcelMailConf)(this)).EndTime != ((CSvrExcelMailConf)(other)).EndTime) ? 15 : 25);
					break;
				case 37:
					return (byte)(0) != 0;
				case 35:
					num = ((!(((CSvrExcelMailConf)(this)).MailContent != ((CSvrExcelMailConf)(other)).MailContent)) ? 30 : 29);
					break;
				case 44:
					num = ((other != this) ? 19 : 13);
					break;
				case 1:
					num = ((((CSvrExcelMailConf)(this)).SysJump != ((CSvrExcelMailConf)(other)).SysJump) ? 18 : 9);
					break;
				case 12:
					return (byte)(0) != 0;
				case 34:
					num = ((!(((CSvrExcelMailConf)(this)).Sender != ((CSvrExcelMailConf)(other)).Sender)) ? 41 : 5);
					break;
				case 11:
					num = ((((CSvrExcelMailConf)(this)).ExpireType == ((CSvrExcelMailConf)(other)).ExpireType) ? 38 : 4);
					break;
				case 18:
					return (byte)(0) != 0;
				case 38:
					num = ((((CSvrExcelMailConf)(this)).RelExpireTime == ((CSvrExcelMailConf)(other)).RelExpireTime) ? 0 : 36);
					break;
				case 45:
					return (byte)(0) != 0;
				case 40:
					return (byte)(0) != 0;
				case 13:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = ((((CSvrExcelMailConf)(this)).AbsExpireTime != ((CSvrExcelMailConf)(other)).AbsExpireTime) ? 6 : 24);
					break;
				case 28:
					num = ((((CSvrExcelMailConf)(this)).ZoneAll == ((CSvrExcelMailConf)(other)).ZoneAll) ? 16 : 12);
					break;
				case 41:
					num = ((((CSvrExcelMailConf)(this)).Address != ((CSvrExcelMailConf)(other)).Address) ? 21 : 43);
					break;
				case 43:
					num = ((!(((CSvrExcelMailConf)(this)).MailTitle != ((CSvrExcelMailConf)(other)).MailTitle)) ? 35 : 45);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 33:
					num = ((((CSvrExcelMailConf)(this)).MinClientVer == ((CSvrExcelMailConf)(other)).MinClientVer) ? 7 : 23);
					break;
				case 17:
					num = ((((CSvrExcelMailConf)(this)).WhiteList != ((CSvrExcelMailConf)(other)).WhiteList) ? 2 : 28);
					break;
				case 42:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 20;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 19:
					if (((CSvrExcelMailConf)(this)).Sender.Length != 0)
					{
						num = 18;
						continue;
					}
					goto IL_0274;
				case 27:
					if (((CSvrExcelMailConf)(this)).BlackList.Length != 0)
					{
						num = 35;
						continue;
					}
					goto IL_0131;
				case 23:
					num2 ^= ((CSvrExcelMailConf)(this)).Address.GetHashCode();
					goto IL_03de;
				case 16:
					num2 = ExprUtility.Xor((num2), (((CSvrExcelMailConf)(this)).MailContent.GetHashCode()));
					goto IL_05ac;
				case 28:
					if (((CSvrExcelMailConf)(this)).SysJump != 0)
					{
						num = 7;
						continue;
					}
					goto IL_02b1;
				case 34:
					if (((CSvrExcelMailConf)(this)).Address.Length != 0)
					{
						num = 23;
						continue;
					}
					goto IL_03de;
				case 9:
					if (((CSvrExcelMailConf)(this)).EndTime != 0L)
					{
						num = 39;
						continue;
					}
					goto IL_0321;
				case 0:
					if (((CSvrExcelMailConf)(this)).MailTitle.Length != 0)
					{
						num = 25;
						continue;
					}
					goto IL_0269;
				case 15:
					num2 ^= ((CSvrExcelMailConf)(this)).AbsExpireTime.GetHashCode();
					goto IL_04ea;
				case 32:
					if (((CSvrExcelMailConf)(this)).ExpireType != 0)
					{
						num = 21;
						continue;
					}
					goto IL_013c;
				case 13:
					num2 = ExprUtility.Xor((num2), (attachmentList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 31;
						continue;
					}
					break;
				case 33:
					num2 ^= ((CSvrExcelMailConf)(this)).ClientWebJump.GetHashCode();
					goto IL_01c3;
				case 2:
					if (((CSvrExcelMailConf)(this)).ClientWebJump.Length != 0)
					{
						num = 33;
						continue;
					}
					goto IL_01c3;
				case 12:
					num2 ^= ((CSvrExcelMailConf)(this)).BeginTime.GetHashCode();
					goto IL_0389;
				case 22:
					num2 ^= ((CSvrExcelMailConf)(this)).WhiteList.GetHashCode();
					goto IL_01f9;
				case 5:
					if (((CSvrExcelMailConf)(this)).AbsExpireTime != 0L)
					{
						num = 15;
						continue;
					}
					goto IL_04ea;
				case 3:
					if (((CSvrExcelMailConf)(this)).WhiteList.Length != 0)
					{
						num = 22;
						continue;
					}
					goto IL_01f9;
				case 26:
					num2 ^= zoneList_.GetHashCode();
					if (((CSvrExcelMailConf)(this)).MinClientVer != 0)
					{
						num = 24;
						continue;
					}
					goto IL_0614;
				case 6:
					num2 ^= ((CSvrExcelMailConf)(this)).RegBeginTime.GetHashCode();
					goto IL_0442;
				case 7:
					num2 = ExprUtility.Xor((num2), (((CSvrExcelMailConf)(this)).SysJump.GetHashCode()));
					goto IL_02b1;
				case 38:
					num2 ^= ((CSvrExcelMailConf)(this)).ZoneAll.GetHashCode();
					goto IL_062a;
				case 35:
					num2 ^= ((CSvrExcelMailConf)(this)).BlackList.GetHashCode();
					goto IL_0131;
				case 37:
					num2 ^= ((CSvrExcelMailConf)(this)).RelExpireTime.GetHashCode();
					goto IL_01e3;
				case 31:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 11:
					if (((CSvrExcelMailConf)(this)).MailContent.Length != 0)
					{
						num = 16;
						continue;
					}
					goto IL_05ac;
				case 18:
					num2 ^= ((CSvrExcelMailConf)(this)).Sender.GetHashCode();
					goto IL_0274;
				case 1:
					num2 = ExprUtility.Xor((num2), (((CSvrExcelMailConf)(this)).Id.GetHashCode()));
					goto IL_0223;
				case 8:
					if (((CSvrExcelMailConf)(this)).RelExpireTime != 0)
					{
						num = 37;
						continue;
					}
					goto IL_01e3;
				case 24:
					num2 ^= ((CSvrExcelMailConf)(this)).MinClientVer.GetHashCode();
					goto IL_0614;
				case 25:
					num2 = ExprUtility.Xor((num2), (((CSvrExcelMailConf)(this)).MailTitle.GetHashCode()));
					goto IL_0269;
				case 4:
					if (((CSvrExcelMailConf)(this)).MaxClientVer != 0)
					{
						num = 10;
						continue;
					}
					goto IL_00d6;
				case 21:
					num2 ^= ((CSvrExcelMailConf)(this)).ExpireType.GetHashCode();
					goto IL_013c;
				case 39:
					num2 ^= ((CSvrExcelMailConf)(this)).EndTime.GetHashCode();
					goto IL_0321;
				case 30:
					if (((CSvrExcelMailConf)(this)).RegBeginTime != 0L)
					{
						num = 6;
						continue;
					}
					goto IL_0442;
				case 17:
					num2 = ExprUtility.Xor((num2), (((CSvrExcelMailConf)(this)).RegEndTime.GetHashCode()));
					goto IL_027f;
				case 10:
					num2 = ExprUtility.Xor((num2), (((CSvrExcelMailConf)(this)).MaxClientVer.GetHashCode()));
					goto IL_00d6;
				case 14:
					if (((CSvrExcelMailConf)(this)).RegEndTime != 0L)
					{
						num = 17;
						continue;
					}
					goto IL_027f;
				case 36:
					if (((CSvrExcelMailConf)(this)).ZoneAll != 0)
					{
						num = 38;
						continue;
					}
					goto IL_062a;
				default:
					num2 = 1;
					if (((CSvrExcelMailConf)(this)).Id != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0223;
				case 29:
					{
						if (((CSvrExcelMailConf)(this)).BeginTime != 0L)
						{
							num = 12;
							continue;
						}
						goto IL_0389;
					}
					IL_0269:
					num = 11;
					continue;
					IL_0274:
					num = 34;
					continue;
					IL_027f:
					num = 32;
					continue;
					IL_0321:
					num = 30;
					continue;
					IL_00d6:
					num = 28;
					continue;
					IL_0131:
					num = 3;
					continue;
					IL_0223:
					num = 19;
					continue;
					IL_01e3:
					num = 5;
					continue;
					IL_062a:
					num = 26;
					continue;
					IL_0442:
					num = 14;
					continue;
					IL_0614:
					num = 4;
					continue;
					IL_02b1:
					num = 2;
					continue;
					IL_01f9:
					num = 36;
					continue;
					IL_0389:
					num = 9;
					continue;
					IL_05ac:
					num = 29;
					continue;
					IL_01c3:
					num = 13;
					continue;
					IL_03de:
					num = 0;
					continue;
					IL_013c:
					num = 8;
					continue;
					IL_04ea:
					num = 27;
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
						goto __obf_state_382_default;
			__obf_state_382_18:
				if (((CSvrExcelMailConf)(this)).SysJump != 0)
				{
					goto __obf_state_382_16;
				}
				goto IL_0334;
			__obf_state_382_29:
				if (((CSvrExcelMailConf)(this)).MailTitle.Length != 0)
				{
					goto __obf_state_382_25;
				}
				goto IL_06a4;
			__obf_state_382_14:
				if (((CSvrExcelMailConf)(this)).BlackList.Length != 0)
				{
					goto __obf_state_382_38;
				}
				goto IL_033f;
			__obf_state_382_33:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(144))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrExcelMailConf)(this)).MaxClientVer));
				goto IL_015c;
			__obf_state_382_19:
				if (((CSvrExcelMailConf)(this)).Sender.Length != 0)
				{
					goto __obf_state_382_30;
				}
				goto IL_06cc;
			__obf_state_382_27:
				if (((CSvrExcelMailConf)(this)).Address.Length != 0)
				{
					goto __obf_state_382_39;
				}
				goto IL_03b6;
			__obf_state_382_3:
				if (((CSvrExcelMailConf)(this)).AbsExpireTime != 0L)
				{
					goto __obf_state_382_32;
				}
				goto IL_02dc;
			__obf_state_382_37:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CSvrExcelMailConf)(this)).RegBeginTime));
				goto IL_0360;
			__obf_state_382_23:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_382_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrExcelMailConf)(this)).ExpireType));
				goto IL_02a6;
			__obf_state_382_35:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrExcelMailConf)(this)).MailContent));
				goto IL_0663;
			__obf_state_382_0:
				if (((CSvrExcelMailConf)(this)).WhiteList.Length != 0)
				{
					goto __obf_state_382_9;
				}
				goto IL_0744;
			__obf_state_382_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrExcelMailConf)(this)).MailTitle));
				goto IL_06a4;
			__obf_state_382_24:
				if (((CSvrExcelMailConf)(this)).ZoneAll != 0)
				{
					goto __obf_state_382_31;
				}
				goto IL_0281;
			__obf_state_382_38:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)106)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrExcelMailConf)(this)).BlackList));
				goto IL_033f;
			__obf_state_382_36:
				((RepeatedField<Cfg.All.Vector2>)(zoneList_)).WriteTo(ref output, (FieldCodec<Cfg.All.Vector2>)(_repeated_zoneList_codec));
				if (((CSvrExcelMailConf)(this)).MinClientVer != 0)
				{
					goto __obf_state_382_2;
				}
				goto IL_01fc;
			__obf_state_382_default:
				if (((CSvrExcelMailConf)(this)).Id != 0)
				{
					goto __obf_state_382_10;
				}
				goto IL_0151;
			__obf_state_382_31:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(120))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrExcelMailConf)(this)).ZoneAll));
				goto IL_0281;
			__obf_state_382_32:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CSvrExcelMailConf)(this)).AbsExpireTime));
				goto IL_02dc;
			__obf_state_382_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrExcelMailConf)(this)).Id));
				goto IL_0151;
			__obf_state_382_26:
				if (((CSvrExcelMailConf)(this)).EndTime != 0L)
				{
					goto __obf_state_382_1;
				}
				goto IL_02e7;
			__obf_state_382_39:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrExcelMailConf)(this)).Address));
				goto IL_03b6;
			__obf_state_382_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)152)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrExcelMailConf)(this)).SysJump));
				goto IL_0334;
			__obf_state_382_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1094467435), (-1094467299)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrExcelMailConf)(this)).MinClientVer));
				goto IL_01fc;
			__obf_state_382_15:
				if (((CSvrExcelMailConf)(this)).MaxClientVer != 0)
				{
					goto __obf_state_382_33;
				}
				goto IL_015c;
			__obf_state_382_20:
				if (((CSvrExcelMailConf)(this)).MailContent.Length != 0)
				{
					goto __obf_state_382_35;
				}
				goto IL_0663;
			__obf_state_382_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(114))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrExcelMailConf)(this)).WhiteList));
				goto IL_0744;
			__obf_state_382_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CSvrExcelMailConf)(this)).BeginTime));
				goto IL_0785;
			__obf_state_382_30:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrExcelMailConf)(this)).Sender));
				goto IL_06cc;
			__obf_state_382_17:
				if (((CSvrExcelMailConf)(this)).ClientWebJump.Length != 0)
				{
					goto __obf_state_382_22;
				}
				goto IL_01c6;
			__obf_state_382_12:
				if (((CSvrExcelMailConf)(this)).RelExpireTime != 0)
				{
					goto __obf_state_382_5;
				}
				goto IL_01bb;
			__obf_state_382_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CSvrExcelMailConf)(this)).EndTime));
				goto IL_02e7;
			__obf_state_382_8:
				if (((CSvrExcelMailConf)(this)).RegEndTime != 0L)
				{
					goto __obf_state_382_28;
				}
				goto IL_062d;
			__obf_state_382_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrExcelMailConf)(this)).RelExpireTime));
				goto IL_01bb;
			__obf_state_382_7:
				((RepeatedField<Attachment>)(attachmentList_)).WriteTo(ref output, (FieldCodec<Attachment>)(_repeated_attachmentList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_382_23;
				}
				return;
			__obf_state_382_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)162)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrExcelMailConf)(this)).ClientWebJump));
				goto IL_01c6;
			__obf_state_382_11:
				if (((CSvrExcelMailConf)(this)).ExpireType != 0)
				{
					goto __obf_state_382_6;
				}
				goto IL_02a6;
			__obf_state_382_28:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CSvrExcelMailConf)(this)).RegEndTime));
				goto IL_062d;
			__obf_state_382_4:
				if (((CSvrExcelMailConf)(this)).RegBeginTime != 0L)
				{
					goto __obf_state_382_37;
				}
				goto IL_0360;
			__obf_state_382_13:
				{
					if (((CSvrExcelMailConf)(this)).BeginTime != 0L)
					{
						goto __obf_state_382_21;
					}
					goto IL_0785;
				}
			IL_02dc:
				goto __obf_state_382_14;
			IL_0334:
				goto __obf_state_382_17;
			IL_062d:
				goto __obf_state_382_11;
			IL_03b6:
				goto __obf_state_382_29;
			IL_01bb:
				goto __obf_state_382_3;
			IL_01c6:
				goto __obf_state_382_7;
			IL_0785:
				goto __obf_state_382_26;
			IL_06a4:
				goto __obf_state_382_20;
			IL_06cc:
				goto __obf_state_382_27;
			IL_02e7:
				goto __obf_state_382_4;
			IL_015c:
				goto __obf_state_382_18;
			IL_0151:
				goto __obf_state_382_19;
			IL_01fc:
				goto __obf_state_382_15;
			IL_0281:
				goto __obf_state_382_36;
			IL_033f:
				goto __obf_state_382_0;
			IL_0744:
				goto __obf_state_382_24;
			IL_0663:
				goto __obf_state_382_13;
			IL_02a6:
				goto __obf_state_382_12;
			IL_0360:
				goto __obf_state_382_8;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 13;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 35:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CSvrExcelMailConf)(this)).RelExpireTime))));
					goto IL_0545;
				case 30:
					if (((CSvrExcelMailConf)(this)).RegEndTime != 0L)
					{
						num = 22;
						continue;
					}
					goto IL_02e3;
				case 14:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((CSvrExcelMailConf)(this)).WhiteList))));
					goto IL_063f;
				case 18:
					if (((CSvrExcelMailConf)(this)).ClientWebJump.Length != 0)
					{
						num = 16;
						continue;
					}
					goto IL_0140;
				case 28:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((CSvrExcelMailConf)(this)).MaxClientVer))));
					goto IL_06aa;
				case 22:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt64Size((((CSvrExcelMailConf)(this)).RegEndTime))));
					goto IL_02e3;
				case 5:
					if (((CSvrExcelMailConf)(this)).MailTitle.Length != 0)
					{
						num = 24;
						continue;
					}
					goto IL_0156;
				case 9:
					if (((CSvrExcelMailConf)(this)).Address.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0411;
				case 20:
					if (((CSvrExcelMailConf)(this)).BlackList.Length != 0)
					{
						num = 32;
						continue;
					}
					goto IL_00e3;
				case 10:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Attachment>)(attachmentList_)).CalculateSize((FieldCodec<Attachment>)(_repeated_attachmentList_codec))));
					if (_unknownFields != null)
					{
						num = 31;
						continue;
					}
					break;
				case 33:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CSvrExcelMailConf)(this)).Id));
					goto IL_070e;
				case 1:
					if (((CSvrExcelMailConf)(this)).BeginTime != 0L)
					{
						num = 37;
						continue;
					}
					goto IL_0335;
				case 21:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt64Size((((CSvrExcelMailConf)(this)).RegBeginTime));
					goto IL_0793;
				case 7:
					if (((CSvrExcelMailConf)(this)).ExpireType != 0)
					{
						num = 12;
						continue;
					}
					goto IL_041c;
				case 15:
					if (((CSvrExcelMailConf)(this)).SysJump != 0)
					{
						num = 38;
						continue;
					}
					goto IL_037d;
				case 19:
					if (((CSvrExcelMailConf)(this)).RegBeginTime != 0L)
					{
						num = 21;
						continue;
					}
					goto IL_0793;
				case 12:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CSvrExcelMailConf)(this)).ExpireType))));
					goto IL_041c;
				case 27:
					if (((CSvrExcelMailConf)(this)).RelExpireTime != 0)
					{
						num = 35;
						continue;
					}
					goto IL_0545;
				case 25:
					if (((CSvrExcelMailConf)(this)).WhiteList.Length != 0)
					{
						num = 14;
						continue;
					}
					goto IL_063f;
				case 26:
					if (((CSvrExcelMailConf)(this)).MaxClientVer != 0)
					{
						num = 28;
						continue;
					}
					goto IL_06aa;
				case 8:
					if (((CSvrExcelMailConf)(this)).AbsExpireTime != 0L)
					{
						num = 34;
						continue;
					}
					goto IL_00ee;
				case 39:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((CSvrExcelMailConf)(this)).MailContent))));
					goto IL_03b7;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CSvrExcelMailConf)(this)).Id != 0)
					{
						num = 33;
						continue;
					}
					goto IL_070e;
				case 36:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((CSvrExcelMailConf)(this)).Sender));
					goto IL_0550;
				case 34:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((CSvrExcelMailConf)(this)).AbsExpireTime));
					goto IL_00ee;
				case 17:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((CSvrExcelMailConf)(this)).MinClientVer))));
					goto IL_0506;
				case 2:
					if (((CSvrExcelMailConf)(this)).Sender.Length != 0)
					{
						num = 36;
						continue;
					}
					goto IL_0550;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((CSvrExcelMailConf)(this)).Address));
					goto IL_0411;
				case 29:
					if (((CSvrExcelMailConf)(this)).MailContent.Length != 0)
					{
						num = 39;
						continue;
					}
					goto IL_03b7;
				case 31:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CSvrExcelMailConf)(this)).ZoneAll));
					goto IL_077d;
				case 16:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeStringSize((string)(((CSvrExcelMailConf)(this)).ClientWebJump))));
					goto IL_0140;
				case 38:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((CSvrExcelMailConf)(this)).SysJump))));
					goto IL_037d;
				case 32:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CSvrExcelMailConf)(this)).BlackList));
					goto IL_00e3;
				case 3:
					num2 += ((RepeatedField<Cfg.All.Vector2>)(zoneList_)).CalculateSize((FieldCodec<Cfg.All.Vector2>)(_repeated_zoneList_codec));
					if (((CSvrExcelMailConf)(this)).MinClientVer != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0506;
				case 37:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((CSvrExcelMailConf)(this)).BeginTime));
					goto IL_0335;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt64Size((((CSvrExcelMailConf)(this)).EndTime))));
					goto IL_0225;
				case 24:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CSvrExcelMailConf)(this)).MailTitle));
					goto IL_0156;
				case 0:
					if (((CSvrExcelMailConf)(this)).EndTime != 0L)
					{
						num = 6;
						continue;
					}
					goto IL_0225;
				case 23:
					{
						if (((CSvrExcelMailConf)(this)).ZoneAll != 0)
						{
							num = 11;
							continue;
						}
						goto IL_077d;
					}
					IL_00e3:
					num = 25;
					continue;
					IL_0225:
					num = 19;
					continue;
					IL_0545:
					num = 8;
					continue;
					IL_077d:
					num = 3;
					continue;
					IL_0411:
					num = 5;
					continue;
					IL_0506:
					num = 26;
					continue;
					IL_0550:
					num = 9;
					continue;
					IL_02e3:
					num = 7;
					continue;
					IL_03b7:
					num = 1;
					continue;
					IL_0156:
					num = 29;
					continue;
					IL_00ee:
					num = 20;
					continue;
					IL_06aa:
					num = 15;
					continue;
					IL_037d:
					num = 18;
					continue;
					IL_0140:
					num = 10;
					continue;
					IL_041c:
					num = 27;
					continue;
					IL_0793:
					num = 30;
					continue;
					IL_0335:
					num = 0;
					continue;
					IL_070e:
					num = 2;
					continue;
					IL_063f:
					num = 23;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CSvrExcelMailConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_383_default;
			__obf_state_383_21:
				if (((CSvrExcelMailConf)(other)).RegBeginTime != 0L)
				{
					goto __obf_state_383_27;
				}
				goto IL_00b2;
			__obf_state_383_34:
				if (((CSvrExcelMailConf)(other)).EndTime != 0L)
				{
					goto __obf_state_383_4;
				}
				goto IL_045b;
			__obf_state_383_37:
				if (((CSvrExcelMailConf)(other)).MaxClientVer != 0)
				{
					goto __obf_state_383_32;
				}
				goto IL_047c;
			__obf_state_383_35:
				if (((CSvrExcelMailConf)(other)).AbsExpireTime != 0L)
				{
					goto __obf_state_383_5;
				}
				goto IL_0372;
			__obf_state_383_0:
				((CSvrExcelMailConf)(this)).Address = (string)(((CSvrExcelMailConf)(other)).Address);
				goto IL_03a0;
			__obf_state_383_14:
				if (((CSvrExcelMailConf)(other)).WhiteList.Length != 0)
				{
					goto __obf_state_383_6;
				}
				goto IL_0151;
			__obf_state_383_13:
				if (((CSvrExcelMailConf)(other)).Address.Length != 0)
				{
					goto __obf_state_383_0;
				}
				goto IL_03a0;
			__obf_state_383_default:
				if (((CSvrExcelMailConf)(other)).Id != 0)
				{
					goto __obf_state_383_10;
				}
				goto IL_04da;
			__obf_state_383_22:
				((CSvrExcelMailConf)(this)).MailContent = (string)(((CSvrExcelMailConf)(other)).MailContent);
				goto IL_050b;
			__obf_state_383_36:
				((CSvrExcelMailConf)(this)).Sender = (string)(((CSvrExcelMailConf)(other)).Sender);
				goto IL_0171;
			__obf_state_383_11:
				if (((CSvrExcelMailConf)(other)).BlackList.Length != 0)
				{
					goto __obf_state_383_12;
				}
				goto IL_053b;
			__obf_state_383_24:
				if (((CSvrExcelMailConf)(other)).SysJump != 0)
				{
					goto __obf_state_383_30;
				}
				goto IL_0339;
			__obf_state_383_15:
				if (((CSvrExcelMailConf)(other)).BeginTime != 0L)
				{
					goto __obf_state_383_9;
				}
				goto IL_034f;
			__obf_state_383_27:
				((CSvrExcelMailConf)(this)).RegBeginTime = (((CSvrExcelMailConf)(other)).RegBeginTime);
				goto IL_00b2;
			__obf_state_383_17:
				if (((CSvrExcelMailConf)(other)).ClientWebJump.Length != 0)
				{
					goto __obf_state_383_26;
				}
				goto IL_0530;
			__obf_state_383_5:
				((CSvrExcelMailConf)(this)).AbsExpireTime = (((CSvrExcelMailConf)(other)).AbsExpireTime);
				goto IL_0372;
			__obf_state_383_33:
				if (((CSvrExcelMailConf)(other)).RegEndTime != 0L)
				{
					goto __obf_state_383_3;
				}
				goto IL_0229;
			__obf_state_383_19:
				if (((CSvrExcelMailConf)(other)).RelExpireTime != 0)
				{
					goto __obf_state_383_38;
				}
				goto IL_02e9;
			__obf_state_383_25:
				((CSvrExcelMailConf)(this)).MailTitle = (string)(((CSvrExcelMailConf)(other)).MailTitle);
				goto IL_0344;
			__obf_state_383_30:
				((CSvrExcelMailConf)(this)).SysJump = (((CSvrExcelMailConf)(other)).SysJump);
				goto IL_0339;
			__obf_state_383_16:
				((CSvrExcelMailConf)(this)).ZoneAll = (((CSvrExcelMailConf)(other)).ZoneAll);
				goto IL_0131;
			__obf_state_383_26:
				((CSvrExcelMailConf)(this)).ClientWebJump = (string)(((CSvrExcelMailConf)(other)).ClientWebJump);
				goto IL_0530;
			__obf_state_383_32:
				((CSvrExcelMailConf)(this)).MaxClientVer = (((CSvrExcelMailConf)(other)).MaxClientVer);
				goto IL_047c;
			__obf_state_383_29:
				if (((CSvrExcelMailConf)(other)).MailContent.Length != 0)
				{
					goto __obf_state_383_22;
				}
				goto IL_050b;
			__obf_state_383_28:
				((RepeatedField<Cfg.All.Vector2>)(zoneList_)).Add((IEnumerable<Cfg.All.Vector2>)(other.zoneList_));
				if (((CSvrExcelMailConf)(other)).MinClientVer != 0)
				{
					goto __obf_state_383_7;
				}
				goto IL_04e5;
			__obf_state_383_2:
				if (((CSvrExcelMailConf)(other)).MailTitle.Length != 0)
				{
					goto __obf_state_383_25;
				}
				goto IL_0344;
			__obf_state_383_20:
				if (((CSvrExcelMailConf)(other)).ExpireType != 0)
				{
					goto __obf_state_383_1;
				}
				goto IL_04cf;
			__obf_state_383_38:
				((CSvrExcelMailConf)(this)).RelExpireTime = (((CSvrExcelMailConf)(other)).RelExpireTime);
				goto IL_02e9;
			__obf_state_383_6:
				((CSvrExcelMailConf)(this)).WhiteList = (string)(((CSvrExcelMailConf)(other)).WhiteList);
				goto IL_0151;
			__obf_state_383_4:
				((CSvrExcelMailConf)(this)).EndTime = (((CSvrExcelMailConf)(other)).EndTime);
				goto IL_045b;
			__obf_state_383_18:
				if (((CSvrExcelMailConf)(other)).Sender.Length != 0)
				{
					goto __obf_state_383_36;
				}
				goto IL_0171;
			__obf_state_383_10:
				((CSvrExcelMailConf)(this)).Id = (((CSvrExcelMailConf)(other)).Id);
				goto IL_04da;
			__obf_state_383_7:
				((CSvrExcelMailConf)(this)).MinClientVer = (((CSvrExcelMailConf)(other)).MinClientVer);
				goto IL_04e5;
			__obf_state_383_31:
				if (((CSvrExcelMailConf)(other)).ZoneAll != 0)
				{
					goto __obf_state_383_16;
				}
				goto IL_0131;
			__obf_state_383_9:
				((CSvrExcelMailConf)(this)).BeginTime = (((CSvrExcelMailConf)(other)).BeginTime);
				goto IL_034f;
			__obf_state_383_1:
				((CSvrExcelMailConf)(this)).ExpireType = (((CSvrExcelMailConf)(other)).ExpireType);
				goto IL_04cf;
			__obf_state_383_3:
				((CSvrExcelMailConf)(this)).RegEndTime = (((CSvrExcelMailConf)(other)).RegEndTime);
				goto IL_0229;
			__obf_state_383_12:
				((CSvrExcelMailConf)(this)).BlackList = (string)(((CSvrExcelMailConf)(other)).BlackList);
				goto IL_053b;
			__obf_state_383_8:
				{
					((RepeatedField<Attachment>)(attachmentList_)).Add((IEnumerable<Attachment>)(other.attachmentList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_04cf:
				goto __obf_state_383_19;
			IL_00b2:
				goto __obf_state_383_33;
			IL_0151:
				goto __obf_state_383_31;
			IL_04e5:
				goto __obf_state_383_37;
			IL_0131:
				goto __obf_state_383_28;
			IL_0344:
				goto __obf_state_383_29;
			IL_03a0:
				goto __obf_state_383_2;
			IL_02e9:
				goto __obf_state_383_35;
			IL_0229:
				goto __obf_state_383_20;
			IL_045b:
				goto __obf_state_383_21;
			IL_0530:
				goto __obf_state_383_8;
			IL_0372:
				goto __obf_state_383_11;
			IL_034f:
				goto __obf_state_383_34;
			IL_0339:
				goto __obf_state_383_17;
			IL_053b:
				goto __obf_state_383_14;
			IL_0171:
				goto __obf_state_383_13;
			IL_050b:
				goto __obf_state_383_15;
			IL_047c:
				goto __obf_state_383_24;
			IL_04da:
				goto __obf_state_383_18;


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
				int num = 44;
				while (true)
				{
					switch (num)
					{
					case 22:
						num = ((num2 > (uint)56) ? 5 : 50);
						continue;
					case 5:
						num = ((num2 == (uint)64) ? 28 : 10);
						continue;
					case 2:
						((CSvrExcelMailConf)(this)).ZoneAll = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 28:
						((CSvrExcelMailConf)(this)).RegBeginTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 26:
						((CSvrExcelMailConf)(this)).AbsExpireTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 49:
						((CSvrExcelMailConf)(this)).MinClientVer = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((CSvrExcelMailConf)(this)).RegEndTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 17:
						((CSvrExcelMailConf)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 27:
						((CSvrExcelMailConf)(this)).BeginTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 39:
						if (num2 != (uint)ExprUtility.Add((-890109571), (890109613)))
						{
							goto IL_05e7;
						}
						num = 4;
						continue;
					case 46:
						((CSvrExcelMailConf)(this)).MailTitle = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 14:
						((CSvrExcelMailConf)(this)).RelExpireTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						if (num2 != (uint)18)
						{
							goto IL_05e7;
						}
						num = 41;
						continue;
					case 29:
						if (num2 != (uint)ExprUtility.Add((-1954998829), (1954998973)))
						{
							goto IL_05e7;
						}
						num = 40;
						continue;
					case 9:
						num = ((num2 > (uint)(144)) ? 38 : 45);
						continue;
					case 8:
						num = ((num2 == (uint)34) ? 46 : 39);
						continue;
					case 34:
						((CSvrExcelMailConf)(this)).ExpireType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 <= (uint)18) ? 30 : 31);
						continue;
					case 4:
						((CSvrExcelMailConf)(this)).MailContent = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 15:
						num = ((num2 <= (uint)(537900291 ^ 0x200FB563)) ? 36 : 12);
						continue;
					case 47:
						((CSvrExcelMailConf)(this)).ClientWebJump = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 31:
						num = ((num2 == (uint)(26)) ? 21 : 8);
						continue;
					case 32:
						if (num2 == (uint)170)
						{
							num = 1;
							continue;
						}
						goto IL_05e7;
					case 13:
						if (num2 != (uint)ExprUtility.Add((-171522565), (171522685)))
						{
							goto IL_05e7;
						}
						num = 2;
						continue;
					case 45:
						num = ((num2 != (uint)(130)) ? 35 : 16);
						continue;
					case 10:
						num = ((num2 != (uint)72) ? 18 : 11);
						continue;
					case 33:
						num = ((num2 > (uint)(42)) ? 22 : 3);
						continue;
					case 23:
						((CSvrExcelMailConf)(this)).BlackList = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 42:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 30:
						num = ((num2 != (uint)8) ? 19 : 17);
						continue;
					default:
						num = ((num2 <= (uint)80) ? 33 : 43);
						continue;
					case 44:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					case 37:
						if (num2 == (uint)(537900291 ^ 0x200FB563))
						{
							num = 26;
							continue;
						}
						goto IL_05e7;
					case 12:
						num = ((num2 == (uint)106) ? 23 : 48);
						continue;
					case 24:
						((CSvrExcelMailConf)(this)).EndTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 41:
						((CSvrExcelMailConf)(this)).Sender = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 16:
						((RepeatedField<Cfg.All.Vector2>)(zoneList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.All.Vector2>)(_repeated_zoneList_codec));
						break;
					case 36:
						num = ((num2 == (uint)(88)) ? 14 : 37);
						continue;
					case 0:
						((CSvrExcelMailConf)(this)).WhiteList = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 40:
						((CSvrExcelMailConf)(this)).MaxClientVer = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 35:
						num = ((num2 != (uint)ExprUtility.Add((1094467435), (-1094467299))) ? 29 : 49);
						continue;
					case 48:
						num = ((num2 == (uint)ExprUtility.Add((1108619749), (-1108619635))) ? 0 : 13);
						continue;
					case 6:
						num = ((num2 == (uint)162) ? 47 : 32);
						continue;
					case 25:
						((CSvrExcelMailConf)(this)).SysJump = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						((CSvrExcelMailConf)(this)).Address = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 20:
						if (num2 == (uint)56)
						{
							num = 24;
							continue;
						}
						goto IL_05e7;
					case 43:
						num = ((num2 <= (uint)ExprUtility.Add((-171522565), (171522685))) ? 15 : 9);
						continue;
					case 50:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 20 : 27);
						continue;
					case 18:
						if (num2 != (uint)80)
						{
							goto IL_05e7;
						}
						num = 34;
						continue;
					case 1:
						((RepeatedField<Attachment>)(attachmentList_)).AddEntriesFrom(ref input, (FieldCodec<Attachment>)(_repeated_attachmentList_codec));
						break;
					case 38:
						{
							num = ((num2 == (uint)152) ? 25 : 6);
							continue;
						}
						IL_05e7:
						num = 42;
						continue;
					}
					break;
				}
			}
		}
	}
}
