namespace Vcm.Protocol
{
	public sealed class ZoneMailInfoMsg : IMessage<ZoneMailInfoMsg>, IMessage, IEquatable<ZoneMailInfoMsg>, IDeepCloneable<ZoneMailInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneMailInfoMsg> _parser = new MessageParser<ZoneMailInfoMsg>(() => new ZoneMailInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private int type_;

		public const int MailListFieldNumber = 2;

		private MailInfoListMsg mailList_;

		public const int TotalCntFieldNumber = 3;

		private int totalCnt_;

		public const int HasMoreFieldNumber = 4;

		private bool hasMore_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMailInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[10];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMailInfoMsg.Descriptor;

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
		public MailInfoListMsg MailList
		{
			get
			{
				return mailList_;
			}
			set
			{
				mailList_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TotalCnt
		{
			get
			{
				return totalCnt_;
			}
			set
			{
				totalCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasMore
		{
			get
			{
				return hasMore_;
			}
			set
			{
				hasMore_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneMailInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMailInfoMsg(ZoneMailInfoMsg other)
		{
			int num = 1;
			ZoneMailInfoMsg zoneMailInfoMsg3 = default;
			ZoneMailInfoMsg zoneMailInfoMsg = default;
			object obj = default;
			while (true)
			{
				ZoneMailInfoMsg zoneMailInfoMsg2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneMailInfoMsg2 = zoneMailInfoMsg3;
					obj2 = ((MailInfoListMsg)(other.mailList_)).Clone();
					goto IL_006c;
				case 3:
					zoneMailInfoMsg2 = zoneMailInfoMsg3;
					obj2 = null;
					goto IL_006c;
				case 0:
					{
						zoneMailInfoMsg.mailList_ = (MailInfoListMsg)obj;
						totalCnt_ = other.totalCnt_;
						hasMore_ = other.hasMore_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_006c:
					obj = obj2;
					zoneMailInfoMsg = zoneMailInfoMsg2;
					num = 0;
					continue;
				}
				this..ctor();
				type_ = other.type_;
				if (other.mailList_ == null)
				{
					zoneMailInfoMsg3 = this;
					num = 3;
				}
				else
				{
					zoneMailInfoMsg3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneMailInfoMsg Clone()
		{
			return new ZoneMailInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMailInfoMsg)(this)).Equals((ZoneMailInfoMsg)(other as ZoneMailInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMailInfoMsg other)
		{
			int num = ((other != null) ? 5 : 9);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = (object.Equals(((ZoneMailInfoMsg)(this)).MailList, ((ZoneMailInfoMsg)(other)).MailList) ? 2 : 1);
					break;
				case 2:
					num = ((((ZoneMailInfoMsg)(this)).TotalCnt != ((ZoneMailInfoMsg)(other)).TotalCnt) ? 4 : 3);
					break;
				case 7:
					num = ((((ZoneMailInfoMsg)(this)).Type == ((ZoneMailInfoMsg)(other)).Type) ? 6 : 10);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((ZoneMailInfoMsg)(this)).HasMore == ((ZoneMailInfoMsg)(other)).HasMore) ? 0 : 11);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 8 : 7);
					break;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneMailInfoMsg)(this)).Type.GetHashCode()));
					goto IL_012c;
				default:
					num2 = 1;
					if (((ZoneMailInfoMsg)(this)).Type != 0)
					{
						num = 3;
						continue;
					}
					goto IL_012c;
				case 2:
					num2 ^= ((ZoneMailInfoMsg)(this)).HasMore.GetHashCode();
					goto IL_0078;
				case 9:
					if (((ZoneMailInfoMsg)(this)).HasMore)
					{
						num = 2;
						continue;
					}
					goto IL_0078;
				case 7:
					if (((ZoneMailInfoMsg)(this)).TotalCnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0080;
				case 5:
					num2 ^= ((ZoneMailInfoMsg)(this)).MailList.GetHashCode();
					goto IL_00a3;
				case 4:
					if (mailList_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_00a3;
				case 6:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					{
						num2 ^= ((ZoneMailInfoMsg)(this)).TotalCnt.GetHashCode();
						goto IL_0080;
					}
					IL_0078:
					num = 6;
					continue;
					IL_00a3:
					num = 7;
					continue;
					IL_012c:
					num = 4;
					continue;
					IL_0080:
					num = 9;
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
						goto __obf_state_501_default;
			__obf_state_501_0:
				if (((ZoneMailInfoMsg)(this)).HasMore)
				{
					goto __obf_state_501_2;
				}
				goto IL_0068;
			__obf_state_501_9:
				if (mailList_ != null)
				{
					goto __obf_state_501_6;
				}
				goto IL_0135;
			__obf_state_501_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneMailInfoMsg)(this)).MailList));
				goto IL_0135;
			__obf_state_501_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMailInfoMsg)(this)).TotalCnt));
				goto IL_0111;
			__obf_state_501_default:
				if (((ZoneMailInfoMsg)(this)).Type != 0)
				{
					goto __obf_state_501_8;
				}
				goto IL_0039;
			__obf_state_501_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneMailInfoMsg)(this)).HasMore ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0068;
			__obf_state_501_7:
				if (((ZoneMailInfoMsg)(this)).TotalCnt != 0)
				{
					goto __obf_state_501_3;
				}
				goto IL_0111;
			__obf_state_501_5:
				if (_unknownFields != null)
				{
					goto __obf_state_501_4;
				}
				return;
			__obf_state_501_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_501_8:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneMailInfoMsg)(this)).Type));
					goto IL_0039;
				}
			IL_0068:
				goto __obf_state_501_5;
			IL_0135:
				goto __obf_state_501_7;
			IL_0039:
				goto __obf_state_501_9;
			IL_0111:
				goto __obf_state_501_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneMailInfoMsg)(this)).Type));
					goto IL_00c1;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneMailInfoMsg)(this)).MailList));
					goto IL_0046;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneMailInfoMsg)(this)).Type != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00c1;
				case 1:
					num2 += 2;
					goto IL_010c;
				case 9:
					if (((ZoneMailInfoMsg)(this)).TotalCnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0122;
				case 8:
					if (mailList_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_0046;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (((ZoneMailInfoMsg)(this)).HasMore)
					{
						num = 1;
						continue;
					}
					goto IL_010c;
				case 3:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneMailInfoMsg)(this)).TotalCnt))));
						goto IL_0122;
					}
					IL_0046:
					num = 9;
					continue;
					IL_00c1:
					num = 8;
					continue;
					IL_0122:
					num = 2;
					continue;
					IL_010c:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMailInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_502_default;
			__obf_state_502_5:
				((ZoneMailInfoMsg)(this)).MailList = (MailInfoListMsg)(new MailInfoListMsg());
				goto IL_0129;
			__obf_state_502_8:
				if (((ZoneMailInfoMsg)(other)).HasMore)
				{
					goto __obf_state_502_10;
				}
				goto IL_0081;
			__obf_state_502_1:
				((ZoneMailInfoMsg)(this)).Type = (((ZoneMailInfoMsg)(other)).Type);
				goto IL_015c;
			__obf_state_502_7:
				if (mailList_ == null)
				{
					goto __obf_state_502_5;
				}
				goto IL_0129;
			__obf_state_502_3:
				if (((ZoneMailInfoMsg)(other)).TotalCnt != 0)
				{
					goto __obf_state_502_4;
				}
				goto IL_0101;
			__obf_state_502_4:
				((ZoneMailInfoMsg)(this)).TotalCnt = (((ZoneMailInfoMsg)(other)).TotalCnt);
				goto IL_0101;
			__obf_state_502_default:
				if (((ZoneMailInfoMsg)(other)).Type != 0)
				{
					goto __obf_state_502_1;
				}
				goto IL_015c;
			__obf_state_502_6:
				if (other.mailList_ != null)
				{
					goto __obf_state_502_7;
				}
				goto IL_00cc;
			__obf_state_502_10:
				((ZoneMailInfoMsg)(this)).HasMore = ((((ZoneMailInfoMsg)(other)).HasMore ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0081;
			__obf_state_502_0:
				((MailInfoListMsg)(((ZoneMailInfoMsg)(this)).MailList)).MergeFrom((MailInfoListMsg)(((ZoneMailInfoMsg)(other)).MailList));
				goto IL_00cc;
			__obf_state_502_9:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00cc:
				goto __obf_state_502_3;
			IL_0129:
				goto __obf_state_502_0;
			IL_0081:
				goto __obf_state_502_9;
			IL_0101:
				goto __obf_state_502_8;
			IL_015c:
				goto __obf_state_502_6;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (mailList_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_00c6;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						num = ((num2 == (uint)(24)) ? 5 : 6);
						continue;
					case 9:
						((ZoneMailInfoMsg)(this)).Type = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)18) ? 10 : 7);
						continue;
					case 12:
						((ZoneMailInfoMsg)(this)).HasMore = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 2:
						if (num2 == (uint)18)
						{
							num = 3;
							continue;
						}
						goto IL_00f8;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 11;
							continue;
						}
						return;
					case 10:
						num = ((num2 != (uint)8) ? 2 : 9);
						continue;
					case 6:
						if (num2 != (uint)32)
						{
							goto IL_00f8;
						}
						num = 12;
						continue;
					case 5:
						((ZoneMailInfoMsg)(this)).TotalCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((ZoneMailInfoMsg)(this)).MailList = (MailInfoListMsg)(new MailInfoListMsg());
						goto IL_00c6;
					case 4:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneMailInfoMsg)(this)).MailList));
							break;
						}
						IL_00c6:
						num = 4;
						continue;
						IL_00f8:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
