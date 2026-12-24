namespace Vcm.Protocol
{
	public sealed class ZoneRoomKickGuestResp : IMessage<ZoneRoomKickGuestResp>, IMessage, IEquatable<ZoneRoomKickGuestResp>, IDeepCloneable<ZoneRoomKickGuestResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneRoomKickGuestResp> _parser = new MessageParser<ZoneRoomKickGuestResp>(() => new ZoneRoomKickGuestResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneRoomKickGuestResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleRoomReflection.Descriptor)).MessageTypes[17];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneRoomKickGuestResp.Descriptor;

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
		public ZoneRoomKickGuestResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneRoomKickGuestResp(ZoneRoomKickGuestResp other)
		{
			int num = 1;
			ZoneRoomKickGuestResp zoneRoomKickGuestResp3 = default;
			ZoneRoomKickGuestResp zoneRoomKickGuestResp = default;
			object obj = default;
			while (true)
			{
				ZoneRoomKickGuestResp zoneRoomKickGuestResp2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneRoomKickGuestResp2 = zoneRoomKickGuestResp3;
					obj2 = null;
					goto IL_0060;
				case 2:
					zoneRoomKickGuestResp2 = zoneRoomKickGuestResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						zoneRoomKickGuestResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneRoomKickGuestResp = zoneRoomKickGuestResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneRoomKickGuestResp3 = this;
					num = 3;
				}
				else
				{
					zoneRoomKickGuestResp3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneRoomKickGuestResp Clone()
		{
			return new ZoneRoomKickGuestResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneRoomKickGuestResp)(this)).Equals((ZoneRoomKickGuestResp)(other as ZoneRoomKickGuestResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneRoomKickGuestResp other)
		{
			int num = ((other != null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other == this) ? 5 : 3);
					break;
				case 3:
					num = ((!object.Equals(((ZoneRoomKickGuestResp)(this)).RetInfo, ((ZoneRoomKickGuestResp)(other)).RetInfo)) ? 1 : 2);
					break;
				case 5:
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_006c;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneRoomKickGuestResp)(this)).RetInfo.GetHashCode()));
					goto IL_006c;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_006c:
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
						goto __obf_state_1105_default;
			__obf_state_1105_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1105_1;
				}
				goto IL_0083;
			__obf_state_1105_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneRoomKickGuestResp)(this)).RetInfo));
				goto IL_0083;
			__obf_state_1105_2:
				if (_unknownFields != null)
				{
					goto __obf_state_1105_3;
				}
				return;
			__obf_state_1105_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0083:
				goto __obf_state_1105_2;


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
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneRoomKickGuestResp)(this)).RetInfo))));
					goto IL_0044;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 2;
							continue;
						}
						goto IL_0044;
					}
					IL_0044:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneRoomKickGuestResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1106_default;
			__obf_state_1106_0:
				((ZoneRoomKickGuestResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_007f;
			__obf_state_1106_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1106_2;
				}
				goto IL_0024;
			__obf_state_1106_3:
				((RetInfo)(((ZoneRoomKickGuestResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneRoomKickGuestResp)(other)).RetInfo));
				goto IL_0024;
			__obf_state_1106_2:
				if (retInfo_ == null)
				{
					goto __obf_state_1106_0;
				}
				goto IL_007f;
			__obf_state_1106_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007f:
				goto __obf_state_1106_3;
			IL_0024:
				goto __obf_state_1106_4;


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
					case 2:
						if (retInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_0077;
					case 5:
						((ZoneRoomKickGuestResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0077;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneRoomKickGuestResp)(this)).RetInfo));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 2);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 0;
								continue;
							}
							return;
						}
						IL_0077:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
