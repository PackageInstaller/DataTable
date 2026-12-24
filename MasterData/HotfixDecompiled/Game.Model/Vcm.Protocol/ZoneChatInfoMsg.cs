namespace Vcm.Protocol
{
	public sealed class ZoneChatInfoMsg : IMessage<ZoneChatInfoMsg>, IMessage, IEquatable<ZoneChatInfoMsg>, IDeepCloneable<ZoneChatInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneChatInfoMsg> _parser = new MessageParser<ZoneChatInfoMsg>(() => new ZoneChatInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int ChannelFieldNumber = 1;

		private int channel_;

		public const int MsgTypeFieldNumber = 2;

		private int msgType_;

		public const int SenderFieldNumber = 3;

		private ZoneChatRoleInfoMsg sender_;

		public const int ReceiverFieldNumber = 4;

		private ZoneChatRoleInfoMsg receiver_;

		public const int SendTimeFieldNumber = 5;

		private long sendTime_;

		public const int ContentFieldNumber = 6;

		private string content_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneChatInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Add((-883016648), (883016679))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneChatInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int Channel
		{
			get
			{
				return channel_;
			}
			set
			{
				channel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MsgType
		{
			get
			{
				return msgType_;
			}
			set
			{
				msgType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneChatRoleInfoMsg Sender
		{
			get
			{
				return sender_;
			}
			set
			{
				sender_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneChatRoleInfoMsg Receiver
		{
			get
			{
				return receiver_;
			}
			set
			{
				receiver_ = value;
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
		public ZoneChatInfoMsg()
		{
			content_ = "";
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneChatInfoMsg(ZoneChatInfoMsg other)
		{
			int num = 1;
			ZoneChatInfoMsg zoneChatInfoMsg5 = default;
			ZoneChatInfoMsg zoneChatInfoMsg3 = default;
			ZoneChatInfoMsg zoneChatInfoMsg6 = default;
			object obj4 = default;
			ZoneChatInfoMsg zoneChatInfoMsg = default;
			object obj = default;
			while (true)
			{
				ZoneChatInfoMsg zoneChatInfoMsg4;
				object obj3;
				ZoneChatInfoMsg zoneChatInfoMsg2;
				object obj2;
				switch (num)
				{
				case 4:
					zoneChatInfoMsg4 = zoneChatInfoMsg5;
					obj3 = ((ZoneChatRoleInfoMsg)(other.sender_)).Clone();
					goto IL_00b5;
				case 5:
					zoneChatInfoMsg2 = zoneChatInfoMsg3;
					obj2 = ((ZoneChatRoleInfoMsg)(other.receiver_)).Clone();
					goto IL_00dc;
				case 3:
					zoneChatInfoMsg6.sender_ = (ZoneChatRoleInfoMsg)obj4;
					if (other.receiver_ == null)
					{
						zoneChatInfoMsg3 = this;
						num = 6;
					}
					else
					{
						zoneChatInfoMsg3 = this;
						num = 5;
					}
					continue;
				case 0:
					zoneChatInfoMsg4 = zoneChatInfoMsg5;
					obj3 = null;
					goto IL_00b5;
				case 6:
					zoneChatInfoMsg2 = zoneChatInfoMsg3;
					obj2 = null;
					goto IL_00dc;
				case 2:
					{
						zoneChatInfoMsg.receiver_ = (ZoneChatRoleInfoMsg)obj;
						sendTime_ = other.sendTime_;
						content_ = other.content_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00b5:
					obj4 = obj3;
					zoneChatInfoMsg6 = zoneChatInfoMsg4;
					num = 3;
					continue;
					IL_00dc:
					obj = obj2;
					zoneChatInfoMsg = zoneChatInfoMsg2;
					num = 2;
					continue;
				}
				this..ctor();
				channel_ = other.channel_;
				msgType_ = other.msgType_;
				if (other.sender_ == null)
				{
					zoneChatInfoMsg5 = this;
					num = 0;
				}
				else
				{
					zoneChatInfoMsg5 = this;
					num = 4;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneChatInfoMsg Clone()
		{
			return new ZoneChatInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneChatInfoMsg)(this)).Equals((ZoneChatInfoMsg)(other as ZoneChatInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneChatInfoMsg other)
		{
			int num = ((other != null) ? 15 : 5);
			while (true)
			{
				switch (num)
				{
				case 10:
					num = ((((ZoneChatInfoMsg)(this)).Content != ((ZoneChatInfoMsg)(other)).Content) ? 1 : 2);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 6:
					num = ((((ZoneChatInfoMsg)(this)).Channel != ((ZoneChatInfoMsg)(other)).Channel) ? 11 : 7);
					break;
				case 15:
					num = ((other != this) ? 6 : 3);
					break;
				case 4:
					num = ((((ZoneChatInfoMsg)(this)).SendTime != ((ZoneChatInfoMsg)(other)).SendTime) ? 0 : 10);
					break;
				case 9:
					num = ((!object.Equals(((ZoneChatInfoMsg)(this)).Sender, ((ZoneChatInfoMsg)(other)).Sender)) ? 13 : 12);
					break;
				case 12:
					num = (object.Equals(((ZoneChatInfoMsg)(this)).Receiver, ((ZoneChatInfoMsg)(other)).Receiver) ? 4 : 8);
					break;
				case 7:
					num = ((((ZoneChatInfoMsg)(this)).MsgType != ((ZoneChatInfoMsg)(other)).MsgType) ? 14 : 9);
					break;
				case 13:
					return (byte)(0) != 0;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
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
				default:
					num2 = 1;
					if (((ZoneChatInfoMsg)(this)).Channel != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0182;
				case 9:
					if (((ZoneChatInfoMsg)(this)).Content.Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01d0;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneChatInfoMsg)(this)).Content.GetHashCode()));
					goto IL_01d0;
				case 11:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 8:
					num2 ^= ((ZoneChatInfoMsg)(this)).SendTime.GetHashCode();
					goto IL_014a;
				case 6:
					num2 ^= ((ZoneChatInfoMsg)(this)).Sender.GetHashCode();
					goto IL_0096;
				case 0:
					if (receiver_ != null)
					{
						num = 12;
						continue;
					}
					goto IL_013f;
				case 12:
					num2 ^= ((ZoneChatInfoMsg)(this)).Receiver.GetHashCode();
					goto IL_013f;
				case 2:
					if (sender_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_0096;
				case 4:
					if (((ZoneChatInfoMsg)(this)).MsgType != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0064;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ZoneChatInfoMsg)(this)).Channel.GetHashCode()));
					goto IL_0182;
				case 13:
					num2 = ExprUtility.Xor((num2), (((ZoneChatInfoMsg)(this)).MsgType.GetHashCode()));
					goto IL_0064;
				case 3:
					{
						if (((ZoneChatInfoMsg)(this)).SendTime != 0L)
						{
							num = 8;
							continue;
						}
						goto IL_014a;
					}
					IL_0064:
					num = 2;
					continue;
					IL_0182:
					num = 4;
					continue;
					IL_01d0:
					num = 11;
					continue;
					IL_013f:
					num = 3;
					continue;
					IL_0096:
					num = 0;
					continue;
					IL_014a:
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
						goto __obf_state_84_default;
			__obf_state_84_1:
				if (receiver_ != null)
				{
					goto __obf_state_84_12;
				}
				goto IL_0066;
			__obf_state_84_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_84_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneChatInfoMsg)(this)).SendTime));
				goto IL_024f;
			__obf_state_84_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneChatInfoMsg)(this)).Sender));
				goto IL_00cb;
			__obf_state_84_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneChatInfoMsg)(this)).Channel));
				goto IL_00d6;
			__obf_state_84_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneChatInfoMsg)(this)).Receiver));
				goto IL_0066;
			__obf_state_84_0:
				if (((ZoneChatInfoMsg)(this)).Content.Length != 0)
				{
					goto __obf_state_84_7;
				}
				goto IL_005e;
			__obf_state_84_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneChatInfoMsg)(this)).MsgType));
				goto IL_025a;
			__obf_state_84_2:
				if (((ZoneChatInfoMsg)(this)).MsgType != 0)
				{
					goto __obf_state_84_6;
				}
				goto IL_025a;
			__obf_state_84_11:
				if (_unknownFields != null)
				{
					goto __obf_state_84_4;
				}
				return;
			__obf_state_84_default:
				if (((ZoneChatInfoMsg)(this)).Channel != 0)
				{
					goto __obf_state_84_5;
				}
				goto IL_00d6;
			__obf_state_84_8:
				if (sender_ != null)
				{
					goto __obf_state_84_13;
				}
				goto IL_00cb;
			__obf_state_84_9:
				if (((ZoneChatInfoMsg)(this)).SendTime != 0L)
				{
					goto __obf_state_84_10;
				}
				goto IL_024f;
			__obf_state_84_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneChatInfoMsg)(this)).Content));
					goto IL_005e;
				}
			IL_00cb:
				goto __obf_state_84_1;
			IL_024f:
				goto __obf_state_84_0;
			IL_025a:
				goto __obf_state_84_8;
			IL_0066:
				goto __obf_state_84_9;
			IL_005e:
				goto __obf_state_84_11;
			IL_00d6:
				goto __obf_state_84_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneChatInfoMsg)(this)).Sender));
					goto IL_00d4;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneChatInfoMsg)(this)).Receiver))));
					goto IL_029b;
				case 4:
					if (((ZoneChatInfoMsg)(this)).Content.Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_012c;
				case 3:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 8:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneChatInfoMsg)(this)).Channel));
					goto IL_01d0;
				case 10:
					if (receiver_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_029b;
				default:
					num2 = 0;
					if (((ZoneChatInfoMsg)(this)).Channel != 0)
					{
						num = 8;
						continue;
					}
					goto IL_01d0;
				case 0:
					if (((ZoneChatInfoMsg)(this)).SendTime != 0L)
					{
						num = 12;
						continue;
					}
					goto IL_02a6;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (((ZoneChatInfoMsg)(this)).MsgType != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0080;
				case 1:
					if (sender_ != null)
					{
						num = 13;
						continue;
					}
					goto IL_00d4;
				case 11:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneChatInfoMsg)(this)).MsgType))));
					goto IL_0080;
				case 12:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt64Size((((ZoneChatInfoMsg)(this)).SendTime))));
					goto IL_02a6;
				case 7:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((ZoneChatInfoMsg)(this)).Content))));
						goto IL_012c;
					}
					IL_00d4:
					num = 10;
					continue;
					IL_0080:
					num = 1;
					continue;
					IL_012c:
					num = 3;
					continue;
					IL_02a6:
					num = 4;
					continue;
					IL_029b:
					num = 0;
					continue;
					IL_01d0:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneChatInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_85_default;
			__obf_state_85_4:
				((ZoneChatInfoMsg)(this)).Sender = (ZoneChatRoleInfoMsg)(new ZoneChatRoleInfoMsg());
				goto IL_006c;
			__obf_state_85_2:
				((ZoneChatInfoMsg)(this)).Content = (string)(((ZoneChatInfoMsg)(other)).Content);
				goto IL_00e1;
			__obf_state_85_8:
				if (receiver_ == null)
				{
					goto __obf_state_85_10;
				}
				goto IL_0074;
			__obf_state_85_16:
				if (other.receiver_ != null)
				{
					goto __obf_state_85_8;
				}
				goto IL_014f;
			__obf_state_85_5:
				if (((ZoneChatInfoMsg)(other)).MsgType != 0)
				{
					goto __obf_state_85_14;
				}
				goto IL_00d6;
			__obf_state_85_1:
				((ZoneChatRoleInfoMsg)(((ZoneChatInfoMsg)(this)).Receiver)).MergeFrom((ZoneChatRoleInfoMsg)(((ZoneChatInfoMsg)(other)).Receiver));
				goto IL_014f;
			__obf_state_85_12:
				if (((ZoneChatInfoMsg)(other)).Content.Length != 0)
				{
					goto __obf_state_85_2;
				}
				goto IL_00e1;
			__obf_state_85_3:
				((ZoneChatRoleInfoMsg)(((ZoneChatInfoMsg)(this)).Sender)).MergeFrom((ZoneChatRoleInfoMsg)(((ZoneChatInfoMsg)(other)).Sender));
				goto IL_0122;
			__obf_state_85_6:
				if (other.sender_ != null)
				{
					goto __obf_state_85_15;
				}
				goto IL_0122;
			__obf_state_85_15:
				if (sender_ == null)
				{
					goto __obf_state_85_4;
				}
				goto IL_006c;
			__obf_state_85_0:
				((ZoneChatInfoMsg)(this)).SendTime = (((ZoneChatInfoMsg)(other)).SendTime);
				goto IL_0193;
			__obf_state_85_default:
				if (((ZoneChatInfoMsg)(other)).Channel != 0)
				{
					goto __obf_state_85_9;
				}
				goto IL_0231;
			__obf_state_85_14:
				((ZoneChatInfoMsg)(this)).MsgType = (((ZoneChatInfoMsg)(other)).MsgType);
				goto IL_00d6;
			__obf_state_85_9:
				((ZoneChatInfoMsg)(this)).Channel = (((ZoneChatInfoMsg)(other)).Channel);
				goto IL_0231;
			__obf_state_85_10:
				((ZoneChatInfoMsg)(this)).Receiver = (ZoneChatRoleInfoMsg)(new ZoneChatRoleInfoMsg());
				goto IL_0074;
			__obf_state_85_7:
				if (((ZoneChatInfoMsg)(other)).SendTime != 0L)
				{
					goto __obf_state_85_0;
				}
				goto IL_0193;
			__obf_state_85_13:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_014f:
				goto __obf_state_85_7;
			IL_0231:
				goto __obf_state_85_5;
			IL_0193:
				goto __obf_state_85_12;
			IL_006c:
				goto __obf_state_85_3;
			IL_0074:
				goto __obf_state_85_1;
			IL_0122:
				goto __obf_state_85_16;
			IL_00e1:
				goto __obf_state_85_13;
			IL_00d6:
				goto __obf_state_85_6;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 3:
						num = ((num2 == (uint)(40)) ? 16 : 10);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 9;
						continue;
					case 12:
						if (num2 != (uint)ExprUtility.Add((2138361805), (-2138361779)))
						{
							goto IL_014c;
						}
						num = 8;
						continue;
					case 6:
						((ZoneChatInfoMsg)(this)).Sender = (ZoneChatRoleInfoMsg)(new ZoneChatRoleInfoMsg());
						goto IL_0254;
					case 13:
						((ZoneChatInfoMsg)(this)).Receiver = (ZoneChatRoleInfoMsg)(new ZoneChatRoleInfoMsg());
						goto IL_00c5;
					case 7:
						num = ((num2 != (uint)8) ? 2 : 5);
						continue;
					case 14:
						num = ((num2 == (uint)34) ? 15 : 3);
						continue;
					case 5:
						((ZoneChatInfoMsg)(this)).Channel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						if (receiver_ == null)
						{
							num = 13;
							continue;
						}
						goto IL_00c5;
					case 11:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneChatInfoMsg)(this)).Sender));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						if (sender_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_0254;
					case 10:
						if (num2 != (uint)(50))
						{
							goto IL_014c;
						}
						num = 17;
						continue;
					case 17:
						((ZoneChatInfoMsg)(this)).Content = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 0:
						((ZoneChatInfoMsg)(this)).MsgType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 != (uint)16) ? 12 : 0);
						continue;
					default:
						num = ((num2 <= (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 7 : 14);
						continue;
					case 18:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneChatInfoMsg)(this)).Receiver));
						break;
					case 16:
						{
							((ZoneChatInfoMsg)(this)).SendTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
							break;
						}
						IL_00c5:
						num = 18;
						continue;
						IL_0254:
						num = 11;
						continue;
						IL_014c:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
