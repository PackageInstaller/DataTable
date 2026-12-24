namespace Vcm.Protocol
{
	public sealed class MailInfoMsg : IMessage<MailInfoMsg>, IMessage, IEquatable<MailInfoMsg>, IDeepCloneable<MailInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<MailInfoMsg> _parser = new MessageParser<MailInfoMsg>(() => new MailInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int MailIdFieldNumber = 1;

		private ulong mailId_;

		public const int TitleFieldNumber = 2;

		private string title_;

		public const int ContentFieldNumber = 3;

		private string content_;

		public const int SrcFieldNumber = 4;

		private MailSrcMsg src_;

		public const int SendTimeFieldNumber = 5;

		private long sendTime_;

		public const int ReadStatusFieldNumber = 6;

		private int readStatus_;

		public const int RecvStatusFieldNumber = 7;

		private int recvStatus_;

		public const int StarFieldNumber = 8;

		private int star_;

		public const int AttachmentFieldNumber = 9;

		private MailAttachmentMsg attachment_;

		public const int ReceiverGidFieldNumber = 10;

		private ulong receiverGid_;

		public const int ExcelMailIdFieldNumber = 11;

		private int excelMailId_;

		public const int ExpireTimeFieldNumber = 12;

		private long expireTime_;

		public const int ClientSysJumpFieldNumber = 13;

		private int clientSysJump_;

		public const int ClientWebJumpFieldNumber = 14;

		private string clientWebJump_;

		public const int ShowAttachmentFieldNumber = 15;

		private MailAttachmentMsg showAttachment_;

		public const int ContentTextidsFieldNumber = 16;

		private static readonly FieldCodec<int> _repeated_contentTextids_codec = FieldCodec.ForInt32(((uint)ExprUtility.Multiply((-846042475), (-2037088262))));

		private readonly RepeatedField<int> contentTextids_;

		[DebuggerNonUserCode]
		public static MessageParser<MailInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[23];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => MailInfoMsg.Descriptor;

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
		public string Title
		{
			get
			{
				return title_;
			}
			set
			{
				title_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Content
		{
			get
			{
				return content_;
			}
			set
			{
				content_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public MailSrcMsg Src
		{
			get
			{
				return src_;
			}
			set
			{
				src_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long SendTime
		{
			get
			{
				return sendTime_;
			}
			set
			{
				sendTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ReadStatus
		{
			get
			{
				return readStatus_;
			}
			set
			{
				readStatus_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RecvStatus
		{
			get
			{
				return recvStatus_;
			}
			set
			{
				recvStatus_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Star
		{
			get
			{
				return star_;
			}
			set
			{
				star_ = value;
			}
		}

		[DebuggerNonUserCode]
		public MailAttachmentMsg Attachment
		{
			get
			{
				return attachment_;
			}
			set
			{
				attachment_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ulong ReceiverGid
		{
			get
			{
				return receiverGid_;
			}
			set
			{
				receiverGid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ExcelMailId
		{
			get
			{
				return excelMailId_;
			}
			set
			{
				excelMailId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long ExpireTime
		{
			get
			{
				return expireTime_;
			}
			set
			{
				expireTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ClientSysJump
		{
			get
			{
				return clientSysJump_;
			}
			set
			{
				clientSysJump_ = value;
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
		public MailAttachmentMsg ShowAttachment
		{
			get
			{
				return showAttachment_;
			}
			set
			{
				showAttachment_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> ContentTextids => contentTextids_;

		[DebuggerNonUserCode]
		public MailInfoMsg()
		{
			title_ = "";
			content_ = "";
			clientWebJump_ = "";
			contentTextids_ = new RepeatedField<int>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public MailInfoMsg(MailInfoMsg other)
		{
			int num = 7;
			MailInfoMsg mailInfoMsg4 = default;
			object obj3 = default;
			MailInfoMsg mailInfoMsg8 = default;
			MailInfoMsg mailInfoMsg7 = default;
			MailInfoMsg mailInfoMsg3 = default;
			MailInfoMsg mailInfoMsg2 = default;
			object obj2 = default;
			MailInfoMsg mailInfoMsg = default;
			object obj = default;
			while (true)
			{
				MailInfoMsg mailInfoMsg6;
				object obj5;
				MailInfoMsg mailInfoMsg5;
				object obj4;
				MailInfoMsg mailInfoMsg9;
				object obj6;
				switch (num)
				{
				case 2:
					mailInfoMsg4.attachment_ = (MailAttachmentMsg)obj3;
					receiverGid_ = other.receiverGid_;
					excelMailId_ = other.excelMailId_;
					expireTime_ = other.expireTime_;
					clientSysJump_ = other.clientSysJump_;
					clientWebJump_ = other.clientWebJump_;
					if (other.showAttachment_ == null)
					{
						mailInfoMsg8 = this;
						num = 9;
					}
					else
					{
						mailInfoMsg8 = this;
						num = 5;
					}
					break;
				case 0:
					mailInfoMsg6 = mailInfoMsg7;
					obj5 = null;
					goto IL_0184;
				case 6:
					mailInfoMsg5 = mailInfoMsg3;
					obj4 = null;
					goto IL_01ab;
				case 4:
					mailInfoMsg6 = mailInfoMsg7;
					obj5 = ((MailSrcMsg)(other.src_)).Clone();
					goto IL_0184;
				case 3:
					mailInfoMsg5 = mailInfoMsg3;
					obj4 = ((MailAttachmentMsg)(other.attachment_)).Clone();
					goto IL_01ab;
				case 9:
					mailInfoMsg9 = mailInfoMsg8;
					obj6 = null;
					goto IL_01d4;
				case 5:
					mailInfoMsg9 = mailInfoMsg8;
					obj6 = ((MailAttachmentMsg)(other.showAttachment_)).Clone();
					goto IL_01d4;
				default:
					this..ctor();
					mailId_ = other.mailId_;
					title_ = other.title_;
					content_ = other.content_;
					if (other.src_ == null)
					{
						mailInfoMsg7 = this;
						num = 0;
					}
					else
					{
						mailInfoMsg7 = this;
						num = 4;
					}
					break;
				case 8:
					mailInfoMsg2.src_ = (MailSrcMsg)obj2;
					sendTime_ = other.sendTime_;
					readStatus_ = other.readStatus_;
					recvStatus_ = other.recvStatus_;
					star_ = other.star_;
					if (other.attachment_ == null)
					{
						mailInfoMsg3 = this;
						num = 6;
					}
					else
					{
						mailInfoMsg3 = this;
						num = 3;
					}
					break;
				case 1:
					{
						mailInfoMsg.showAttachment_ = (MailAttachmentMsg)obj;
						contentTextids_ = ((RepeatedField<int>)(other.contentTextids_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_01ab:
					obj3 = obj4;
					mailInfoMsg4 = mailInfoMsg5;
					num = 2;
					break;
					IL_0184:
					obj2 = obj5;
					mailInfoMsg2 = mailInfoMsg6;
					num = 8;
					break;
					IL_01d4:
					obj = obj6;
					mailInfoMsg = mailInfoMsg9;
					num = 1;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public MailInfoMsg Clone()
		{
			return new MailInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((MailInfoMsg)(this)).Equals((MailInfoMsg)(other as MailInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(MailInfoMsg other)
		{
			int num = ((other != null) ? 0 : 12);
			while (true)
			{
				switch (num)
				{
				case 18:
					num = ((!(((MailInfoMsg)(this)).ClientWebJump != ((MailInfoMsg)(other)).ClientWebJump)) ? 22 : 25);
					break;
				case 28:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 5:
					num = ((((MailInfoMsg)(this)).ReadStatus == ((MailInfoMsg)(other)).ReadStatus) ? 8 : 11);
					break;
				case 26:
					num = ((!((RepeatedField<int>)(contentTextids_)).Equals((RepeatedField<int>)(other.contentTextids_))) ? 6 : 9);
					break;
				case 8:
					num = ((((MailInfoMsg)(this)).RecvStatus != ((MailInfoMsg)(other)).RecvStatus) ? 34 : 29);
					break;
				case 21:
					num = ((((MailInfoMsg)(this)).SendTime != ((MailInfoMsg)(other)).SendTime) ? 1 : 5);
					break;
				case 27:
					num = ((((MailInfoMsg)(this)).ExcelMailId == ((MailInfoMsg)(other)).ExcelMailId) ? 30 : 15);
					break;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 19:
					num = ((((MailInfoMsg)(this)).Content != ((MailInfoMsg)(other)).Content) ? 16 : 13);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 32:
					return (byte)(0) != 0;
				case 30:
					num = ((((MailInfoMsg)(this)).ExpireTime == ((MailInfoMsg)(other)).ExpireTime) ? 23 : 17);
					break;
				case 25:
					return (byte)(0) != 0;
				case 17:
					return (byte)(0) != 0;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((MailInfoMsg)(this)).ReceiverGid != ((MailInfoMsg)(other)).ReceiverGid) ? 35 : 27);
					break;
				case 20:
					num = ((!object.Equals(((MailInfoMsg)(this)).Attachment, ((MailInfoMsg)(other)).Attachment)) ? 28 : 3);
					break;
				case 35:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 22:
					num = ((!object.Equals(((MailInfoMsg)(this)).ShowAttachment, ((MailInfoMsg)(other)).ShowAttachment)) ? 33 : 26);
					break;
				case 24:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 33:
					return (byte)(0) != 0;
				case 31:
					num = ((((MailInfoMsg)(this)).Title != ((MailInfoMsg)(other)).Title) ? 32 : 19);
					break;
				default:
					return (byte)(0) != 0;
				case 13:
					num = ((!object.Equals(((MailInfoMsg)(this)).Src, ((MailInfoMsg)(other)).Src)) ? 24 : 21);
					break;
				case 14:
					num = ((((MailInfoMsg)(this)).MailId != ((MailInfoMsg)(other)).MailId) ? 7 : 31);
					break;
				case 23:
					num = ((((MailInfoMsg)(this)).ClientSysJump == ((MailInfoMsg)(other)).ClientSysJump) ? 18 : 4);
					break;
				case 0:
					num = ((other == this) ? 2 : 14);
					break;
				case 34:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 29:
					num = ((((MailInfoMsg)(this)).Star != ((MailInfoMsg)(other)).Star) ? 10 : 20);
					break;
				case 9:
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
				case 30:
					num2 = ExprUtility.Xor((num2), (((MailInfoMsg)(this)).ReceiverGid.GetHashCode()));
					goto IL_023d;
				case 15:
					num2 = ExprUtility.Xor((num2), (((MailInfoMsg)(this)).RecvStatus.GetHashCode()));
					goto IL_0446;
				case 21:
					num2 ^= ((MailInfoMsg)(this)).ClientWebJump.GetHashCode();
					goto IL_0323;
				case 12:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 8:
					if (showAttachment_ != null)
					{
						num = 28;
						continue;
					}
					goto IL_0231;
				case 7:
					num2 ^= ((MailInfoMsg)(this)).Attachment.GetHashCode();
					goto IL_013b;
				default:
					num2 = 1;
					if (((MailInfoMsg)(this)).MailId != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_015a;
				case 31:
					if (((MailInfoMsg)(this)).RecvStatus != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0446;
				case 22:
					if (attachment_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_013b;
				case 5:
					if (((MailInfoMsg)(this)).ReadStatus != 0)
					{
						num = 19;
						continue;
					}
					goto IL_04b5;
				case 9:
					num2 = ExprUtility.Xor((num2), (((MailInfoMsg)(this)).Star.GetHashCode()));
					goto IL_03b4;
				case 28:
					num2 ^= ((MailInfoMsg)(this)).ShowAttachment.GetHashCode();
					goto IL_0231;
				case 18:
					if (((MailInfoMsg)(this)).ClientWebJump.Length != 0)
					{
						num = 21;
						continue;
					}
					goto IL_0323;
				case 20:
					num2 ^= contentTextids_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 12;
						continue;
					}
					break;
				case 25:
					num2 ^= ((MailInfoMsg)(this)).Title.GetHashCode();
					goto IL_033b;
				case 29:
					num2 = ExprUtility.Xor((num2), (((MailInfoMsg)(this)).Src.GetHashCode()));
					goto IL_0387;
				case 14:
					num2 ^= ((MailInfoMsg)(this)).Content.GetHashCode();
					goto IL_043a;
				case 1:
					num2 ^= ((MailInfoMsg)(this)).MailId.GetHashCode();
					goto IL_015a;
				case 0:
					if (((MailInfoMsg)(this)).ExpireTime != 0L)
					{
						num = 17;
						continue;
					}
					goto IL_02c6;
				case 27:
					if (src_ != null)
					{
						num = 29;
						continue;
					}
					goto IL_0387;
				case 23:
					if (((MailInfoMsg)(this)).ClientSysJump != 0)
					{
						num = 6;
						continue;
					}
					goto IL_03a8;
				case 19:
					num2 = ExprUtility.Xor((num2), (((MailInfoMsg)(this)).ReadStatus.GetHashCode()));
					goto IL_04b5;
				case 24:
					if (((MailInfoMsg)(this)).ExcelMailId != 0)
					{
						num = 16;
						continue;
					}
					goto IL_009f;
				case 13:
					if (((MailInfoMsg)(this)).Star != 0)
					{
						num = 9;
						continue;
					}
					goto IL_03b4;
				case 2:
					if (((MailInfoMsg)(this)).Content.Length != 0)
					{
						num = 14;
						continue;
					}
					goto IL_043a;
				case 3:
					if (((MailInfoMsg)(this)).SendTime != 0L)
					{
						num = 11;
						continue;
					}
					goto IL_0249;
				case 16:
					num2 ^= ((MailInfoMsg)(this)).ExcelMailId.GetHashCode();
					goto IL_009f;
				case 6:
					num2 ^= ((MailInfoMsg)(this)).ClientSysJump.GetHashCode();
					goto IL_03a8;
				case 4:
					if (((MailInfoMsg)(this)).ReceiverGid != 0L)
					{
						num = 30;
						continue;
					}
					goto IL_023d;
				case 11:
					num2 ^= ((MailInfoMsg)(this)).SendTime.GetHashCode();
					goto IL_0249;
				case 17:
					num2 = ExprUtility.Xor((num2), (((MailInfoMsg)(this)).ExpireTime.GetHashCode()));
					goto IL_02c6;
				case 26:
					{
						if (((MailInfoMsg)(this)).Title.Length != 0)
						{
							num = 25;
							continue;
						}
						goto IL_033b;
					}
					IL_0446:
					num = 13;
					continue;
					IL_0249:
					num = 5;
					continue;
					IL_015a:
					num = 26;
					continue;
					IL_013b:
					num = 4;
					continue;
					IL_009f:
					num = 0;
					continue;
					IL_03a8:
					num = 18;
					continue;
					IL_023d:
					num = 24;
					continue;
					IL_0231:
					num = 20;
					continue;
					IL_02c6:
					num = 23;
					continue;
					IL_043a:
					num = 27;
					continue;
					IL_0387:
					num = 3;
					continue;
					IL_033b:
					num = 2;
					continue;
					IL_03b4:
					num = 22;
					continue;
					IL_0323:
					num = 8;
					continue;
					IL_04b5:
					num = 31;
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
						goto __obf_state_74_default;
			__obf_state_74_27:
				if (src_ != null)
				{
					goto __obf_state_74_19;
				}
				goto IL_0540;
			__obf_state_74_16:
				if (((MailInfoMsg)(this)).Title.Length != 0)
				{
					goto __obf_state_74_9;
				}
				goto IL_0234;
			__obf_state_74_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(114))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((MailInfoMsg)(this)).ClientWebJump));
				goto IL_023f;
			__obf_state_74_6:
				if (attachment_ != null)
				{
					goto __obf_state_74_30;
				}
				goto IL_00d1;
			__obf_state_74_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((MailInfoMsg)(this)).Src));
				goto IL_0540;
			__obf_state_74_22:
				if (((MailInfoMsg)(this)).SendTime != 0L)
				{
					goto __obf_state_74_13;
				}
				goto IL_05aa;
			__obf_state_74_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((MailInfoMsg)(this)).ExcelMailId));
				goto IL_00ac;
			__obf_state_74_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((MailInfoMsg)(this)).RecvStatus));
				goto IL_05c0;
			__obf_state_74_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((MailInfoMsg)(this)).Title));
				goto IL_0234;
			__obf_state_74_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((MailInfoMsg)(this)).ReceiverGid));
				goto IL_0468;
			__obf_state_74_20:
				if (((MailInfoMsg)(this)).ReceiverGid != 0L)
				{
					goto __obf_state_74_4;
				}
				goto IL_0468;
			__obf_state_74_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((MailInfoMsg)(this)).MailId));
				goto IL_0143;
			__obf_state_74_26:
				if (((MailInfoMsg)(this)).Content.Length != 0)
				{
					goto __obf_state_74_12;
				}
				goto IL_052a;
			__obf_state_74_23:
				if (((MailInfoMsg)(this)).ExcelMailId != 0)
				{
					goto __obf_state_74_25;
				}
				goto IL_00ac;
			__obf_state_74_0:
				if (((MailInfoMsg)(this)).ExpireTime != 0L)
				{
					goto __obf_state_74_18;
				}
				goto IL_01a1;
			__obf_state_74_28:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((MailInfoMsg)(this)).ClientSysJump));
				goto IL_0229;
			__obf_state_74_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((MailInfoMsg)(this)).Content));
				goto IL_052a;
			__obf_state_74_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_74_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((MailInfoMsg)(this)).Star));
				goto IL_0196;
			__obf_state_74_8:
				((RepeatedField<int>)(contentTextids_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_contentTextids_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_74_5;
				}
				return;
			__obf_state_74_29:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((MailInfoMsg)(this)).ReadStatus));
				goto IL_04cf;
			__obf_state_74_2:
				if (((MailInfoMsg)(this)).ReadStatus != 0)
				{
					goto __obf_state_74_29;
				}
				goto IL_04cf;
			__obf_state_74_11:
				if (((MailInfoMsg)(this)).RecvStatus != 0)
				{
					goto __obf_state_74_15;
				}
				goto IL_05c0;
			__obf_state_74_31:
				if (showAttachment_ != null)
				{
					goto __obf_state_74_24;
				}
				goto IL_05f5;
			__obf_state_74_3:
				if (((MailInfoMsg)(this)).Star != 0)
				{
					goto __obf_state_74_17;
				}
				goto IL_0196;
			__obf_state_74_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((MailInfoMsg)(this)).SendTime));
				goto IL_05aa;
			__obf_state_74_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((537900291), (537900387)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((MailInfoMsg)(this)).ExpireTime));
				goto IL_01a1;
			__obf_state_74_30:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x21E7AF9D ^ 568831959))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((MailInfoMsg)(this)).Attachment));
				goto IL_00d1;
			__obf_state_74_24:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(122))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((MailInfoMsg)(this)).ShowAttachment));
				goto IL_05f5;
			__obf_state_74_7:
				if (((MailInfoMsg)(this)).ClientSysJump != 0)
				{
					goto __obf_state_74_28;
				}
				goto IL_0229;
			__obf_state_74_default:
				if (((MailInfoMsg)(this)).MailId != 0L)
				{
					goto __obf_state_74_10;
				}
				goto IL_0143;
			__obf_state_74_14:
				{
					if (((MailInfoMsg)(this)).ClientWebJump.Length != 0)
					{
						goto __obf_state_74_1;
					}
					goto IL_023f;
				}
			IL_00ac:
				goto __obf_state_74_0;
			IL_0234:
				goto __obf_state_74_26;
			IL_05aa:
				goto __obf_state_74_2;
			IL_05f5:
				goto __obf_state_74_8;
			IL_04cf:
				goto __obf_state_74_11;
			IL_00d1:
				goto __obf_state_74_20;
			IL_0196:
				goto __obf_state_74_6;
			IL_0229:
				goto __obf_state_74_14;
			IL_01a1:
				goto __obf_state_74_7;
			IL_023f:
				goto __obf_state_74_31;
			IL_052a:
				goto __obf_state_74_27;
			IL_0143:
				goto __obf_state_74_16;
			IL_0540:
				goto __obf_state_74_22;
			IL_0468:
				goto __obf_state_74_23;
			IL_05c0:
				goto __obf_state_74_3;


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
				case 18:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((MailInfoMsg)(this)).ExpireTime));
					goto IL_0558;
				default:
					num2 = 0;
					if (((MailInfoMsg)(this)).MailId != 0L)
					{
						num = 13;
						continue;
					}
					goto IL_02a5;
				case 13:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeUInt64Size((((MailInfoMsg)(this)).MailId));
					goto IL_02a5;
				case 30:
					if (((MailInfoMsg)(this)).ClientSysJump != 0)
					{
						num = 28;
						continue;
					}
					goto IL_0396;
				case 14:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((MailInfoMsg)(this)).ReadStatus));
					goto IL_03b7;
				case 28:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((MailInfoMsg)(this)).ClientSysJump))));
					goto IL_0396;
				case 16:
					if (((MailInfoMsg)(this)).ClientWebJump.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_03a1;
				case 29:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((MailInfoMsg)(this)).ExcelMailId));
					goto IL_028f;
				case 26:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((MailInfoMsg)(this)).Src));
					goto IL_029a;
				case 6:
					if (src_ != null)
					{
						num = 26;
						continue;
					}
					goto IL_029a;
				case 0:
					if (((MailInfoMsg)(this)).ReadStatus != 0)
					{
						num = 14;
						continue;
					}
					goto IL_03b7;
				case 9:
					if (((MailInfoMsg)(this)).Star != 0)
					{
						num = 25;
						continue;
					}
					goto IL_05cd;
				case 11:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((MailInfoMsg)(this)).Content))));
					goto IL_0206;
				case 12:
					if (((MailInfoMsg)(this)).Content.Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0206;
				case 21:
					if (((MailInfoMsg)(this)).RecvStatus != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0099;
				case 17:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((MailInfoMsg)(this)).RecvStatus))));
					goto IL_0099;
				case 25:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((MailInfoMsg)(this)).Star));
					goto IL_05cd;
				case 8:
					if (((MailInfoMsg)(this)).ExcelMailId != 0)
					{
						num = 29;
						continue;
					}
					goto IL_028f;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((MailInfoMsg)(this)).Title));
					goto IL_04cc;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((MailInfoMsg)(this)).Attachment));
					goto IL_05ed;
				case 31:
					if (((MailInfoMsg)(this)).SendTime != 0L)
					{
						num = 15;
						continue;
					}
					goto IL_01ad;
				case 20:
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(contentTextids_)).CalculateSize((FieldCodec<int>)(_repeated_contentTextids_codec))));
					if (_unknownFields != null)
					{
						num = 23;
						continue;
					}
					break;
				case 27:
					if (((MailInfoMsg)(this)).Title.Length != 0)
					{
						num = 10;
						continue;
					}
					goto IL_04cc;
				case 22:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((MailInfoMsg)(this)).ShowAttachment));
					goto IL_0357;
				case 15:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt64Size((((MailInfoMsg)(this)).SendTime))));
					goto IL_01ad;
				case 1:
					if (attachment_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_05ed;
				case 23:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((MailInfoMsg)(this)).ClientWebJump));
					goto IL_03a1;
				case 19:
					num2 += (1) + CodedOutputStream.ComputeUInt64Size((((MailInfoMsg)(this)).ReceiverGid));
					goto IL_01d2;
				case 24:
					if (((MailInfoMsg)(this)).ReceiverGid != 0L)
					{
						num = 19;
						continue;
					}
					goto IL_01d2;
				case 4:
					if (((MailInfoMsg)(this)).ExpireTime != 0L)
					{
						num = 18;
						continue;
					}
					goto IL_0558;
				case 2:
					{
						if (showAttachment_ != null)
						{
							num = 22;
							continue;
						}
						goto IL_0357;
					}
					IL_028f:
					num = 4;
					continue;
					IL_02a5:
					num = 27;
					continue;
					IL_01d2:
					num = 8;
					continue;
					IL_03a1:
					num = 2;
					continue;
					IL_0357:
					num = 20;
					continue;
					IL_03b7:
					num = 21;
					continue;
					IL_01ad:
					num = 0;
					continue;
					IL_05ed:
					num = 24;
					continue;
					IL_04cc:
					num = 12;
					continue;
					IL_0099:
					num = 9;
					continue;
					IL_0396:
					num = 16;
					continue;
					IL_0206:
					num = 6;
					continue;
					IL_05cd:
					num = 1;
					continue;
					IL_0558:
					num = 30;
					continue;
					IL_029a:
					num = 31;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(MailInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_75_default;
			__obf_state_75_15:
				((MailInfoMsg)(this)).ClientSysJump = (((MailInfoMsg)(other)).ClientSysJump);
				goto IL_01bf;
			__obf_state_75_14:
				((MailInfoMsg)(this)).ReceiverGid = (((MailInfoMsg)(other)).ReceiverGid);
				goto IL_01e5;
			__obf_state_75_10:
				if (((MailInfoMsg)(other)).Star != 0)
				{
					goto __obf_state_75_7;
				}
				goto IL_0464;
			__obf_state_75_32:
				if (((MailInfoMsg)(other)).ExpireTime != 0L)
				{
					goto __obf_state_75_3;
				}
				goto IL_0422;
			__obf_state_75_9:
				((MailInfoMsg)(this)).Src = (MailSrcMsg)(new MailSrcMsg());
				goto IL_04b9;
			__obf_state_75_0:
				if (((MailInfoMsg)(other)).ClientSysJump != 0)
				{
					goto __obf_state_75_15;
				}
				goto IL_01bf;
			__obf_state_75_12:
				((MailInfoMsg)(this)).Title = (string)(((MailInfoMsg)(other)).Title);
				goto IL_0186;
			__obf_state_75_20:
				((MailInfoMsg)(this)).Content = (string)(((MailInfoMsg)(other)).Content);
				goto IL_03d7;
			__obf_state_75_3:
				((MailInfoMsg)(this)).ExpireTime = (((MailInfoMsg)(other)).ExpireTime);
				goto IL_0422;
			__obf_state_75_18:
				((MailAttachmentMsg)(((MailInfoMsg)(this)).Attachment)).MergeFrom((MailAttachmentMsg)(((MailInfoMsg)(other)).Attachment));
				goto IL_03e2;
			__obf_state_75_19:
				if (src_ == null)
				{
					goto __obf_state_75_9;
				}
				goto IL_04b9;
			__obf_state_75_22:
				if (attachment_ == null)
				{
					goto __obf_state_75_24;
				}
				goto IL_00eb;
			__obf_state_75_21:
				((MailInfoMsg)(this)).RecvStatus = (((MailInfoMsg)(other)).RecvStatus);
				goto IL_0256;
			__obf_state_75_default:
				if (((MailInfoMsg)(other)).MailId != 0L)
				{
					goto __obf_state_75_5;
				}
				goto IL_02ec;
			__obf_state_75_27:
				((MailInfoMsg)(this)).ClientWebJump = (string)(((MailInfoMsg)(other)).ClientWebJump);
				goto IL_0137;
			__obf_state_75_31:
				if (other.showAttachment_ != null)
				{
					goto __obf_state_75_17;
				}
				goto IL_0261;
			__obf_state_75_28:
				((MailSrcMsg)(((MailInfoMsg)(this)).Src)).MergeFrom((MailSrcMsg)(((MailInfoMsg)(other)).Src));
				goto IL_00f6;
			__obf_state_75_1:
				((MailInfoMsg)(this)).SendTime = (((MailInfoMsg)(other)).SendTime);
				goto IL_04c5;
			__obf_state_75_33:
				if (((MailInfoMsg)(other)).RecvStatus != 0)
				{
					goto __obf_state_75_21;
				}
				goto IL_0256;
			__obf_state_75_17:
				if (showAttachment_ == null)
				{
					goto __obf_state_75_16;
				}
				goto IL_03ff;
			__obf_state_75_13:
				if (((MailInfoMsg)(other)).SendTime != 0L)
				{
					goto __obf_state_75_1;
				}
				goto IL_04c5;
			__obf_state_75_29:
				if (((MailInfoMsg)(other)).Title.Length != 0)
				{
					goto __obf_state_75_12;
				}
				goto IL_0186;
			__obf_state_75_30:
				((MailInfoMsg)(this)).ReadStatus = (((MailInfoMsg)(other)).ReadStatus);
				goto IL_019c;
			__obf_state_75_16:
				((MailInfoMsg)(this)).ShowAttachment = (MailAttachmentMsg)(new MailAttachmentMsg());
				goto IL_03ff;
			__obf_state_75_7:
				((MailInfoMsg)(this)).Star = (((MailInfoMsg)(other)).Star);
				goto IL_0464;
			__obf_state_75_11:
				if (((MailInfoMsg)(other)).ExcelMailId != 0)
				{
					goto __obf_state_75_34;
				}
				goto IL_0558;
			__obf_state_75_2:
				if (((MailInfoMsg)(other)).ClientWebJump.Length != 0)
				{
					goto __obf_state_75_27;
				}
				goto IL_0137;
			__obf_state_75_23:
				if (other.attachment_ != null)
				{
					goto __obf_state_75_22;
				}
				goto IL_03e2;
			__obf_state_75_25:
				if (((MailInfoMsg)(other)).ReceiverGid != 0L)
				{
					goto __obf_state_75_14;
				}
				goto IL_01e5;
			__obf_state_75_6:
				if (((MailInfoMsg)(other)).ReadStatus != 0)
				{
					goto __obf_state_75_30;
				}
				goto IL_019c;
			__obf_state_75_5:
				((MailInfoMsg)(this)).MailId = (((MailInfoMsg)(other)).MailId);
				goto IL_02ec;
			__obf_state_75_26:
				if (other.src_ != null)
				{
					goto __obf_state_75_19;
				}
				goto IL_00f6;
			__obf_state_75_34:
				((MailInfoMsg)(this)).ExcelMailId = (((MailInfoMsg)(other)).ExcelMailId);
				goto IL_0558;
			__obf_state_75_24:
				((MailInfoMsg)(this)).Attachment = (MailAttachmentMsg)(new MailAttachmentMsg());
				goto IL_00eb;
			__obf_state_75_4:
				((MailAttachmentMsg)(((MailInfoMsg)(this)).ShowAttachment)).MergeFrom((MailAttachmentMsg)(((MailInfoMsg)(other)).ShowAttachment));
				goto IL_0261;
			__obf_state_75_36:
				if (((MailInfoMsg)(other)).Content.Length != 0)
				{
					goto __obf_state_75_20;
				}
				goto IL_03d7;
			__obf_state_75_35:
				{
					((RepeatedField<int>)(contentTextids_)).Add((IEnumerable<int>)(other.contentTextids_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_03d7:
				goto __obf_state_75_26;
			IL_0186:
				goto __obf_state_75_36;
			IL_01e5:
				goto __obf_state_75_11;
			IL_0558:
				goto __obf_state_75_32;
			IL_019c:
				goto __obf_state_75_33;
			IL_04b9:
				goto __obf_state_75_28;
			IL_03ff:
				goto __obf_state_75_4;
			IL_0422:
				goto __obf_state_75_0;
			IL_04c5:
				goto __obf_state_75_6;
			IL_00f6:
				goto __obf_state_75_13;
			IL_0261:
				goto __obf_state_75_35;
			IL_0137:
				goto __obf_state_75_31;
			IL_01bf:
				goto __obf_state_75_2;
			IL_02ec:
				goto __obf_state_75_29;
			IL_0256:
				goto __obf_state_75_10;
			IL_0464:
				goto __obf_state_75_23;
			IL_00eb:
				goto __obf_state_75_18;
			IL_03e2:
				goto __obf_state_75_25;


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
				int num = 24;
				while (true)
				{
					switch (num)
					{
					case 3:
						num = ((num2 <= (uint)80) ? 4 : 1);
						continue;
					case 35:
						((MailInfoMsg)(this)).Title = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 12:
						if (num2 != (uint)ExprUtility.Xor((537900291), (537900387)))
						{
							goto IL_0507;
						}
						num = 40;
						continue;
					case 20:
						num = ((num2 != (uint)56) ? 38 : 39);
						continue;
					case 5:
						num = ((num2 == (uint)ExprUtility.Add((-2075063251), (2075063373))) ? 29 : 28);
						continue;
					case 39:
						((MailInfoMsg)(this)).RecvStatus = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						num = ((num2 > (uint)34) ? 9 : 17);
						continue;
					case 24:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 36;
						continue;
					case 1:
						num = ((num2 == (uint)(88)) ? 44 : 12);
						continue;
					case 2:
						((RepeatedField<int>)(contentTextids_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_contentTextids_codec));
						break;
					case 11:
						num = ((num2 == (uint)(26)) ? 47 : 31);
						continue;
					case 37:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((MailInfoMsg)(this)).ShowAttachment));
						break;
					case 47:
						((MailInfoMsg)(this)).Content = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 26:
						((MailInfoMsg)(this)).ClientWebJump = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 10:
						num = ((num2 == (uint)104) ? 46 : 45);
						continue;
					case 45:
						if (num2 != (uint)(114))
						{
							goto IL_0507;
						}
						num = 26;
						continue;
					case 0:
						((MailInfoMsg)(this)).MailId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 22:
						if (num2 != (uint)18)
						{
							goto IL_0507;
						}
						num = 35;
						continue;
					case 6:
						num = ((num2 <= (uint)(114)) ? 10 : 5);
						continue;
					case 28:
						if (num2 != (uint)(128))
						{
							num = 16;
							continue;
						}
						goto IL_04e6;
					case 46:
						((MailInfoMsg)(this)).ClientSysJump = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 25:
						((MailInfoMsg)(this)).Star = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 40:
						((MailInfoMsg)(this)).ExpireTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 15:
						num = ((num2 != (uint)(40)) ? 30 : 42);
						continue;
					case 29:
						if (showAttachment_ == null)
						{
							num = 21;
							continue;
						}
						goto IL_06d0;
					case 21:
						((MailInfoMsg)(this)).ShowAttachment = (MailAttachmentMsg)(new MailAttachmentMsg());
						goto IL_06d0;
					case 34:
						if (attachment_ == null)
						{
							num = 14;
							continue;
						}
						goto IL_04b9;
					case 44:
						((MailInfoMsg)(this)).ExcelMailId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 30:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_0507;
						}
						num = 23;
						continue;
					case 38:
						if (num2 == (uint)64)
						{
							num = 25;
							continue;
						}
						goto IL_0507;
					case 42:
						((MailInfoMsg)(this)).SendTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 33:
						num = ((num2 != (uint)8) ? 22 : 0);
						continue;
					case 16:
						if (num2 == (uint)(130))
						{
							goto IL_04e6;
						}
						goto IL_0507;
					case 7:
						if (src_ == null)
						{
							num = 32;
							continue;
						}
						goto IL_0276;
					case 17:
						num = ((num2 > (uint)18) ? 11 : 33);
						continue;
					case 9:
						num = ((num2 > (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 20 : 15);
						continue;
					case 4:
						num = ((num2 == (uint)(0x21E7AF9D ^ 568831959)) ? 34 : 19);
						continue;
					case 43:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((MailInfoMsg)(this)).Src));
						break;
					case 31:
						if (num2 == (uint)34)
						{
							num = 7;
							continue;
						}
						goto IL_0507;
					case 13:
						((MailInfoMsg)(this)).ReceiverGid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 41:
						num = ((num2 <= (uint)ExprUtility.Xor((537900291), (537900387))) ? 3 : 6);
						continue;
					case 19:
						if (num2 != (uint)80)
						{
							goto IL_0507;
						}
						num = 13;
						continue;
					case 23:
						((MailInfoMsg)(this)).ReadStatus = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)64) ? 41 : 18);
						continue;
					case 14:
						((MailInfoMsg)(this)).Attachment = (MailAttachmentMsg)(new MailAttachmentMsg());
						goto IL_04b9;
					case 32:
						((MailInfoMsg)(this)).Src = (MailSrcMsg)(new MailSrcMsg());
						goto IL_0276;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((MailInfoMsg)(this)).Attachment));
						break;
					case 27:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_04e6:
						num = 2;
						continue;
						IL_0507:
						num = 27;
						continue;
						IL_0276:
						num = 43;
						continue;
						IL_04b9:
						num = 8;
						continue;
						IL_06d0:
						num = 37;
						continue;
					}
					break;
				}
			}
		}
	}
}
