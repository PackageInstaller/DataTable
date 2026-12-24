namespace Vcm.Protocol
{
	public sealed class ZoneChatSendResp : IMessage<ZoneChatSendResp>, IMessage, IEquatable<ZoneChatSendResp>, IDeepCloneable<ZoneChatSendResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneChatSendResp> _parser = new MessageParser<ZoneChatSendResp>(() => new ZoneChatSendResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int ChatMsgFieldNumber = 2;

		private ZoneChatInfoMsg chatMsg_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneChatSendResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleChatReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneChatSendResp.Descriptor;

		[DebuggerNonUserCode]
		public RetInfo RetInfo
		{
			get
			{
				return retInfo_;
			}
			set
			{
				retInfo_ = value;
			}
		}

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
		public ZoneChatSendResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneChatSendResp(ZoneChatSendResp other)
		{
			int num = 0;
			ZoneChatSendResp zoneChatSendResp3 = default;
			ZoneChatSendResp zoneChatSendResp5 = default;
			ZoneChatSendResp zoneChatSendResp2 = default;
			object obj2 = default;
			ZoneChatSendResp zoneChatSendResp = default;
			object obj = default;
			while (true)
			{
				ZoneChatSendResp zoneChatSendResp6;
				object obj4;
				ZoneChatSendResp zoneChatSendResp4;
				object obj3;
				switch (num)
				{
				case 3:
					zoneChatSendResp6 = zoneChatSendResp3;
					obj4 = ((ZoneChatInfoMsg)(other.chatMsg_)).Clone();
					goto IL_00c7;
				case 1:
					zoneChatSendResp4 = zoneChatSendResp5;
					obj3 = null;
					goto IL_00a0;
				case 5:
					zoneChatSendResp4 = zoneChatSendResp5;
					obj3 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00a0;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneChatSendResp5 = this;
						num = 1;
					}
					else
					{
						zoneChatSendResp5 = this;
						num = 5;
					}
					break;
				case 6:
					zoneChatSendResp6 = zoneChatSendResp3;
					obj4 = null;
					goto IL_00c7;
				case 4:
					zoneChatSendResp2.retInfo_ = (RetInfo)obj2;
					if (other.chatMsg_ == null)
					{
						zoneChatSendResp3 = this;
						num = 6;
					}
					else
					{
						zoneChatSendResp3 = this;
						num = 3;
					}
					break;
				case 2:
					{
						zoneChatSendResp.chatMsg_ = (ZoneChatInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00a0:
					obj2 = obj3;
					zoneChatSendResp2 = zoneChatSendResp4;
					num = 4;
					break;
					IL_00c7:
					obj = obj4;
					zoneChatSendResp = zoneChatSendResp6;
					num = 2;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneChatSendResp Clone()
		{
			return new ZoneChatSendResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneChatSendResp)(this)).Equals((ZoneChatSendResp)(other as ZoneChatSendResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneChatSendResp other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other == this) ? 6 : 1);
					break;
				case 7:
					num = ((!object.Equals(((ZoneChatSendResp)(this)).ChatMsg, ((ZoneChatSendResp)(other)).ChatMsg)) ? 5 : 2);
					break;
				case 1:
					num = ((!object.Equals(((ZoneChatSendResp)(this)).RetInfo, ((ZoneChatSendResp)(other)).RetInfo)) ? 4 : 7);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				case 2:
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
				case 0:
					if (chatMsg_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_00ae;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					num2 ^= ((ZoneChatSendResp)(this)).RetInfo.GetHashCode();
					goto IL_0083;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0083;
				case 5:
					num2 ^= ((ZoneChatSendResp)(this)).ChatMsg.GetHashCode();
					goto IL_00ae;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_00ae:
					num = 2;
					continue;
					IL_0083:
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
						goto __obf_state_585_default;
			__obf_state_585_1:
				if (_unknownFields != null)
				{
					goto __obf_state_585_0;
				}
				return;
			__obf_state_585_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneChatSendResp)(this)).RetInfo));
				goto IL_00ae;
			__obf_state_585_default:
				if (retInfo_ != null)
				{
					goto __obf_state_585_5;
				}
				goto IL_00ae;
			__obf_state_585_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneChatSendResp)(this)).ChatMsg));
				goto IL_00b9;
			__obf_state_585_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_585_4:
				{
					if (chatMsg_ != null)
					{
						goto __obf_state_585_2;
					}
					goto IL_00b9;
				}
			IL_00ae:
				goto __obf_state_585_4;
			IL_00b9:
				goto __obf_state_585_1;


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
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 4:
					if (chatMsg_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0095;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneChatSendResp)(this)).ChatMsg));
					goto IL_0095;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneChatSendResp)(this)).RetInfo));
					goto IL_008a;
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (retInfo_ != null)
						{
							num = 5;
							continue;
						}
						goto IL_008a;
					}
					IL_0095:
					num = 0;
					continue;
					IL_008a:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneChatSendResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_586_default;
			__obf_state_586_3:
				((RetInfo)(((ZoneChatSendResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneChatSendResp)(other)).RetInfo));
				goto IL_00af;
			__obf_state_586_1:
				if (retInfo_ == null)
				{
					goto __obf_state_586_2;
				}
				goto IL_00cf;
			__obf_state_586_2:
				((ZoneChatSendResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00cf;
			__obf_state_586_0:
				if (chatMsg_ == null)
				{
					goto __obf_state_586_7;
				}
				goto IL_009f;
			__obf_state_586_7:
				((ZoneChatSendResp)(this)).ChatMsg = (ZoneChatInfoMsg)(new ZoneChatInfoMsg());
				goto IL_009f;
			__obf_state_586_4:
				if (other.chatMsg_ != null)
				{
					goto __obf_state_586_0;
				}
				goto IL_00f6;
			__obf_state_586_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_586_1;
				}
				goto IL_00af;
			__obf_state_586_6:
				((ZoneChatInfoMsg)(((ZoneChatSendResp)(this)).ChatMsg)).MergeFrom((ZoneChatInfoMsg)(((ZoneChatSendResp)(other)).ChatMsg));
				goto IL_00f6;
			__obf_state_586_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00af:
				goto __obf_state_586_4;
			IL_00cf:
				goto __obf_state_586_3;
			IL_00f6:
				goto __obf_state_586_8;
			IL_009f:
				goto __obf_state_586_6;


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
					default:
						num = ((num2 == (uint)(10)) ? 7 : 4);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 4:
						num = ((num2 != (uint)18) ? 1 : 6);
						continue;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneChatSendResp)(this)).ChatMsg));
						break;
					case 5:
						((ZoneChatSendResp)(this)).ChatMsg = (ZoneChatInfoMsg)(new ZoneChatInfoMsg());
						goto IL_0104;
					case 9:
						((ZoneChatSendResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_007e;
					case 7:
						if (retInfo_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_007e;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneChatSendResp)(this)).RetInfo));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						{
							if (chatMsg_ == null)
							{
								num = 5;
								continue;
							}
							goto IL_0104;
						}
						IL_007e:
						num = 8;
						continue;
						IL_0104:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
