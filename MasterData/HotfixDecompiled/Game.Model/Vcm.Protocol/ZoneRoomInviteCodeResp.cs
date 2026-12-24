namespace Vcm.Protocol
{
	public sealed class ZoneRoomInviteCodeResp : IMessage<ZoneRoomInviteCodeResp>, IMessage, IEquatable<ZoneRoomInviteCodeResp>, IDeepCloneable<ZoneRoomInviteCodeResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneRoomInviteCodeResp> _parser = new MessageParser<ZoneRoomInviteCodeResp>(() => new ZoneRoomInviteCodeResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int RoomIdFieldNumber = 2;

		private ulong roomId_;

		public const int InviteCodeFieldNumber = 3;

		private int inviteCode_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneRoomInviteCodeResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleRoomReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneRoomInviteCodeResp.Descriptor;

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
		public ulong RoomId
		{
			get
			{
				return roomId_;
			}
			set
			{
				roomId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InviteCode
		{
			get
			{
				return inviteCode_;
			}
			set
			{
				inviteCode_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneRoomInviteCodeResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneRoomInviteCodeResp(ZoneRoomInviteCodeResp other)
		{
			int num = 0;
			ZoneRoomInviteCodeResp zoneRoomInviteCodeResp3 = default;
			ZoneRoomInviteCodeResp zoneRoomInviteCodeResp = default;
			object obj = default;
			while (true)
			{
				ZoneRoomInviteCodeResp zoneRoomInviteCodeResp2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneRoomInviteCodeResp2 = zoneRoomInviteCodeResp3;
					obj2 = null;
					goto IL_0060;
				case 3:
					zoneRoomInviteCodeResp2 = zoneRoomInviteCodeResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 2:
					{
						zoneRoomInviteCodeResp.retInfo_ = (RetInfo)obj;
						roomId_ = other.roomId_;
						inviteCode_ = other.inviteCode_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneRoomInviteCodeResp = zoneRoomInviteCodeResp2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneRoomInviteCodeResp3 = this;
					num = 1;
				}
				else
				{
					zoneRoomInviteCodeResp3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneRoomInviteCodeResp Clone()
		{
			return new ZoneRoomInviteCodeResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneRoomInviteCodeResp)(this)).Equals((ZoneRoomInviteCodeResp)(other as ZoneRoomInviteCodeResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneRoomInviteCodeResp other)
		{
			int num = ((other != null) ? 5 : 7);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					num = ((!object.Equals(((ZoneRoomInviteCodeResp)(this)).RetInfo, ((ZoneRoomInviteCodeResp)(other)).RetInfo)) ? 9 : 4);
					break;
				case 8:
					num = ((((ZoneRoomInviteCodeResp)(this)).InviteCode != ((ZoneRoomInviteCodeResp)(other)).InviteCode) ? 1 : 3);
					break;
				case 5:
					num = ((other == this) ? 2 : 6);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 4:
					num = ((((ZoneRoomInviteCodeResp)(this)).RoomId == ((ZoneRoomInviteCodeResp)(other)).RoomId) ? 8 : 0);
					break;
				case 9:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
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
				case 3:
					num2 ^= ((ZoneRoomInviteCodeResp)(this)).RoomId.GetHashCode();
					goto IL_00f2;
				case 4:
					if (((ZoneRoomInviteCodeResp)(this)).RoomId != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_00f2;
				case 0:
					num2 ^= ((ZoneRoomInviteCodeResp)(this)).InviteCode.GetHashCode();
					goto IL_0091;
				case 6:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (((ZoneRoomInviteCodeResp)(this)).InviteCode != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0091;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0126;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneRoomInviteCodeResp)(this)).RetInfo.GetHashCode()));
						goto IL_0126;
					}
					IL_0126:
					num = 4;
					continue;
					IL_00f2:
					num = 5;
					continue;
					IL_0091:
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 7:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 6:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneRoomInviteCodeResp)(this)).InviteCode));
					goto IL_007d;
				case 0:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					return;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneRoomInviteCodeResp)(this)).RetInfo));
					break;
				default:
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					if (((ZoneRoomInviteCodeResp)(this)).InviteCode != 0)
					{
						num = 6;
						continue;
					}
					goto IL_007d;
				case 1:
					if (((ZoneRoomInviteCodeResp)(this)).RoomId != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_0092;
				case 3:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((ZoneRoomInviteCodeResp)(this)).RoomId));
						goto IL_0092;
					}
					IL_0092:
					num = 4;
					continue;
					IL_007d:
					num = 0;
					continue;
				}
				num = 1;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 0:
					if (((ZoneRoomInviteCodeResp)(this)).RoomId != 0L)
					{
						num = 7;
						continue;
					}
					goto IL_016a;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneRoomInviteCodeResp)(this)).RetInfo));
					goto IL_0154;
				case 3:
					if (((ZoneRoomInviteCodeResp)(this)).InviteCode != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0039;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeUInt64Size((((ZoneRoomInviteCodeResp)(this)).RoomId));
					goto IL_016a;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0154;
				case 6:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneRoomInviteCodeResp)(this)).InviteCode))));
						goto IL_0039;
					}
					IL_016a:
					num = 3;
					continue;
					IL_0039:
					num = 2;
					continue;
					IL_0154:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneRoomInviteCodeResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1082_default;
			__obf_state_1082_6:
				if (((ZoneRoomInviteCodeResp)(other)).InviteCode != 0)
				{
					goto __obf_state_1082_2;
				}
				goto IL_0064;
			__obf_state_1082_2:
				((ZoneRoomInviteCodeResp)(this)).InviteCode = (((ZoneRoomInviteCodeResp)(other)).InviteCode);
				goto IL_0064;
			__obf_state_1082_4:
				if (retInfo_ == null)
				{
					goto __obf_state_1082_8;
				}
				goto IL_0088;
			__obf_state_1082_8:
				((ZoneRoomInviteCodeResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0088;
			__obf_state_1082_7:
				((RetInfo)(((ZoneRoomInviteCodeResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneRoomInviteCodeResp)(other)).RetInfo));
				goto IL_012e;
			__obf_state_1082_5:
				((ZoneRoomInviteCodeResp)(this)).RoomId = (((ZoneRoomInviteCodeResp)(other)).RoomId);
				goto IL_0113;
			__obf_state_1082_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1082_4;
				}
				goto IL_012e;
			__obf_state_1082_0:
				if (((ZoneRoomInviteCodeResp)(other)).RoomId != 0L)
				{
					goto __obf_state_1082_5;
				}
				goto IL_0113;
			__obf_state_1082_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0113:
				goto __obf_state_1082_6;
			IL_012e:
				goto __obf_state_1082_0;
			IL_0064:
				goto __obf_state_1082_3;
			IL_0088:
				goto __obf_state_1082_7;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if (retInfo_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_0101;
					case 8:
						num = ((num2 == (uint)(24)) ? 6 : 4);
						continue;
					case 5:
						((ZoneRoomInviteCodeResp)(this)).RoomId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 6:
						((ZoneRoomInviteCodeResp)(this)).InviteCode = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					default:
						num = ((num2 == (uint)(10)) ? 0 : 1);
						continue;
					case 9:
						((ZoneRoomInviteCodeResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0101;
					case 1:
						num = ((num2 != (uint)16) ? 8 : 5);
						continue;
					case 7:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneRoomInviteCodeResp)(this)).RetInfo));
							break;
						}
						IL_0101:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
