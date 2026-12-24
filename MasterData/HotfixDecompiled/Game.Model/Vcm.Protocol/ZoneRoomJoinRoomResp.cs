namespace Vcm.Protocol
{
	public sealed class ZoneRoomJoinRoomResp : IMessage<ZoneRoomJoinRoomResp>, IMessage, IEquatable<ZoneRoomJoinRoomResp>, IDeepCloneable<ZoneRoomJoinRoomResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneRoomJoinRoomResp> _parser = new MessageParser<ZoneRoomJoinRoomResp>(() => new ZoneRoomJoinRoomResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int RoomFieldNumber = 2;

		private RoomSvrRoomInfo room_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneRoomJoinRoomResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleRoomReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneRoomJoinRoomResp.Descriptor;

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
		public RoomSvrRoomInfo Room
		{
			get
			{
				return room_;
			}
			set
			{
				room_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneRoomJoinRoomResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneRoomJoinRoomResp(ZoneRoomJoinRoomResp other)
		{
			int num = 1;
			ZoneRoomJoinRoomResp zoneRoomJoinRoomResp5 = default;
			ZoneRoomJoinRoomResp zoneRoomJoinRoomResp3 = default;
			ZoneRoomJoinRoomResp zoneRoomJoinRoomResp4 = default;
			object obj3 = default;
			ZoneRoomJoinRoomResp zoneRoomJoinRoomResp = default;
			object obj = default;
			while (true)
			{
				ZoneRoomJoinRoomResp zoneRoomJoinRoomResp6;
				object obj4;
				ZoneRoomJoinRoomResp zoneRoomJoinRoomResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneRoomJoinRoomResp6 = zoneRoomJoinRoomResp5;
					obj4 = ((RoomSvrRoomInfo)(other.room_)).Clone();
					goto IL_00c7;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneRoomJoinRoomResp3 = this;
						num = 3;
					}
					else
					{
						zoneRoomJoinRoomResp3 = this;
						num = 0;
					}
					break;
				case 6:
					zoneRoomJoinRoomResp6 = zoneRoomJoinRoomResp5;
					obj4 = null;
					goto IL_00c7;
				case 0:
					zoneRoomJoinRoomResp2 = zoneRoomJoinRoomResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_00a0;
				case 5:
					zoneRoomJoinRoomResp4.retInfo_ = (RetInfo)obj3;
					if (other.room_ == null)
					{
						zoneRoomJoinRoomResp5 = this;
						num = 6;
					}
					else
					{
						zoneRoomJoinRoomResp5 = this;
						num = 2;
					}
					break;
				case 3:
					zoneRoomJoinRoomResp2 = zoneRoomJoinRoomResp3;
					obj2 = null;
					goto IL_00a0;
				case 4:
					{
						zoneRoomJoinRoomResp.room_ = (RoomSvrRoomInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00c7:
					obj = obj4;
					zoneRoomJoinRoomResp = zoneRoomJoinRoomResp6;
					num = 4;
					break;
					IL_00a0:
					obj3 = obj2;
					zoneRoomJoinRoomResp4 = zoneRoomJoinRoomResp2;
					num = 5;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneRoomJoinRoomResp Clone()
		{
			return new ZoneRoomJoinRoomResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneRoomJoinRoomResp)(this)).Equals((ZoneRoomJoinRoomResp)(other as ZoneRoomJoinRoomResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneRoomJoinRoomResp other)
		{
			int num = ((other == null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				case 0:
					num = ((!object.Equals(((ZoneRoomJoinRoomResp)(this)).Room, ((ZoneRoomJoinRoomResp)(other)).Room)) ? 2 : 4);
					break;
				case 3:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 6 : 1);
					break;
				case 6:
					num = (object.Equals(((ZoneRoomJoinRoomResp)(this)).RetInfo, ((ZoneRoomJoinRoomResp)(other)).RetInfo) ? 0 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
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
				case 2:
					if (room_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_004d;
				case 5:
					num2 ^= ((ZoneRoomJoinRoomResp)(this)).Room.GetHashCode();
					goto IL_004d;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0084;
				case 0:
					num2 ^= ((ZoneRoomJoinRoomResp)(this)).RetInfo.GetHashCode();
					goto IL_0084;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_004d:
					num = 1;
					continue;
					IL_0084:
					num = 2;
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
						goto __obf_state_1085_default;
			__obf_state_1085_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1085_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneRoomJoinRoomResp)(this)).RetInfo));
				goto IL_00b7;
			__obf_state_1085_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1085_0;
				}
				goto IL_00b7;
			__obf_state_1085_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneRoomJoinRoomResp)(this)).Room));
				goto IL_00ac;
			__obf_state_1085_2:
				if (_unknownFields != null)
				{
					goto __obf_state_1085_5;
				}
				return;
			__obf_state_1085_4:
				{
					if (room_ != null)
					{
						goto __obf_state_1085_1;
					}
					goto IL_00ac;
				}
			IL_00b7:
				goto __obf_state_1085_4;
			IL_00ac:
				goto __obf_state_1085_2;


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
				case 4:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneRoomJoinRoomResp)(this)).RetInfo));
					goto IL_0064;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0064;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneRoomJoinRoomResp)(this)).Room));
					goto IL_0036;
				case 2:
					{
						if (room_ != null)
						{
							num = 5;
							continue;
						}
						goto IL_0036;
					}
					IL_0064:
					num = 2;
					continue;
					IL_0036:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneRoomJoinRoomResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1086_default;
			__obf_state_1086_1:
				if (other.room_ != null)
				{
					goto __obf_state_1086_5;
				}
				goto IL_00fa;
			__obf_state_1086_8:
				((RoomSvrRoomInfo)(((ZoneRoomJoinRoomResp)(this)).Room)).MergeFrom((RoomSvrRoomInfo)(((ZoneRoomJoinRoomResp)(other)).Room));
				goto IL_00fa;
			__obf_state_1086_4:
				((ZoneRoomJoinRoomResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0077;
			__obf_state_1086_2:
				((RetInfo)(((ZoneRoomJoinRoomResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneRoomJoinRoomResp)(other)).RetInfo));
				goto IL_00db;
			__obf_state_1086_6:
				((ZoneRoomJoinRoomResp)(this)).Room = (RoomSvrRoomInfo)(new RoomSvrRoomInfo());
				goto IL_0125;
			__obf_state_1086_7:
				if (retInfo_ == null)
				{
					goto __obf_state_1086_4;
				}
				goto IL_0077;
			__obf_state_1086_5:
				if (room_ == null)
				{
					goto __obf_state_1086_6;
				}
				goto IL_0125;
			__obf_state_1086_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1086_7;
				}
				goto IL_00db;
			__obf_state_1086_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00fa:
				goto __obf_state_1086_0;
			IL_0125:
				goto __obf_state_1086_8;
			IL_00db:
				goto __obf_state_1086_1;
			IL_0077:
				goto __obf_state_1086_2;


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
						if (retInfo_ == null)
						{
							num = 8;
							continue;
						}
						goto IL_006f;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneRoomJoinRoomResp)(this)).RetInfo));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 5 : 7);
						continue;
					case 9:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneRoomJoinRoomResp)(this)).Room));
						break;
					case 6:
						((ZoneRoomJoinRoomResp)(this)).Room = (RoomSvrRoomInfo)(new RoomSvrRoomInfo());
						goto IL_0149;
					case 8:
						((ZoneRoomJoinRoomResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_006f;
					case 0:
						if (room_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_0149;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						num = ((num2 == (uint)18) ? 0 : 2);
						continue;
					case 3:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 1;
								continue;
							}
							return;
						}
						IL_006f:
						num = 4;
						continue;
						IL_0149:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
