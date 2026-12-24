namespace Vcm.Protocol
{
	public sealed class ZoneChatSendReq : IMessage<ZoneChatSendReq>, IMessage, IEquatable<ZoneChatSendReq>, IDeepCloneable<ZoneChatSendReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneChatSendReq> _parser = new MessageParser<ZoneChatSendReq>(() => new ZoneChatSendReq());

		private UnknownFieldSet _unknownFields;

		public const int ChatMsgFieldNumber = 1;

		private ZoneChatInfoMsg chatMsg_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneChatSendReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleChatReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneChatSendReq.Descriptor;

		[DebuggerNonUserCode]
		public ZoneChatInfoMsg ChatMsg
		{
			get
			{
				return chatMsg_;
			}
			set
			{
				chatMsg_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneChatSendReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneChatSendReq(ZoneChatSendReq other)
		{
			int num = 0;
			ZoneChatSendReq zoneChatSendReq3 = default;
			ZoneChatSendReq zoneChatSendReq = default;
			object obj = default;
			while (true)
			{
				ZoneChatSendReq zoneChatSendReq2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneChatSendReq2 = zoneChatSendReq3;
					obj2 = null;
					goto IL_0060;
				case 3:
					zoneChatSendReq2 = zoneChatSendReq3;
					obj2 = ((ZoneChatInfoMsg)(other.chatMsg_)).Clone();
					goto IL_0060;
				case 1:
					{
						zoneChatSendReq.chatMsg_ = (ZoneChatInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneChatSendReq = zoneChatSendReq2;
					num = 1;
					continue;
				}
				this..ctor();
				if (other.chatMsg_ == null)
				{
					zoneChatSendReq3 = this;
					num = 2;
				}
				else
				{
					zoneChatSendReq3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneChatSendReq Clone()
		{
			return new ZoneChatSendReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneChatSendReq)(this)).Equals((ZoneChatSendReq)(other as ZoneChatSendReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneChatSendReq other)
		{
			int num = ((other != null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (object.Equals(((ZoneChatSendReq)(this)).ChatMsg, ((ZoneChatSendReq)(other)).ChatMsg) ? 5 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other != this) ? 0 : 3);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(1) != 0;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (chatMsg_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_003c;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					{
						num2 ^= ((ZoneChatSendReq)(this)).ChatMsg.GetHashCode();
						goto IL_003c;
					}
					IL_003c:
					num = 0;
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
						goto __obf_state_583_default;
			__obf_state_583_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_583_default:
				if (chatMsg_ != null)
				{
					goto __obf_state_583_0;
				}
				goto IL_0043;
			__obf_state_583_1:
				if (_unknownFields != null)
				{
					goto __obf_state_583_2;
				}
				return;
			__obf_state_583_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneChatSendReq)(this)).ChatMsg));
					goto IL_0043;
				}
			IL_0043:
				goto __obf_state_583_1;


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
				default:
					num2 = 0;
					if (chatMsg_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0062;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneChatSendReq)(this)).ChatMsg));
					goto IL_0062;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0062:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneChatSendReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_584_default;
			__obf_state_584_4:
				((ZoneChatInfoMsg)(((ZoneChatSendReq)(this)).ChatMsg)).MergeFrom((ZoneChatInfoMsg)(((ZoneChatSendReq)(other)).ChatMsg));
				goto IL_005c;
			__obf_state_584_default:
				if (other.chatMsg_ != null)
				{
					goto __obf_state_584_1;
				}
				goto IL_005c;
			__obf_state_584_2:
				((ZoneChatSendReq)(this)).ChatMsg = (ZoneChatInfoMsg)(new ZoneChatInfoMsg());
				goto IL_0064;
			__obf_state_584_1:
				if (chatMsg_ == null)
				{
					goto __obf_state_584_2;
				}
				goto IL_0064;
			__obf_state_584_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0064:
				goto __obf_state_584_4;
			IL_005c:
				goto __obf_state_584_0;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 5:
						if (chatMsg_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_00a7;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneChatSendReq)(this)).ChatMsg));
						break;
					default:
						num = ((num2 == (uint)(10)) ? 5 : 0);
						continue;
					case 4:
						{
							((ZoneChatSendReq)(this)).ChatMsg = (ZoneChatInfoMsg)(new ZoneChatInfoMsg());
							goto IL_00a7;
						}
						IL_00a7:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
