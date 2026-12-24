namespace Vcm.Protocol
{
	public sealed class ZoneRoomGetRoomInfoResp : IMessage<ZoneRoomGetRoomInfoResp>, IMessage, IEquatable<ZoneRoomGetRoomInfoResp>, IDeepCloneable<ZoneRoomGetRoomInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneRoomGetRoomInfoResp> _parser = new MessageParser<ZoneRoomGetRoomInfoResp>(() => new ZoneRoomGetRoomInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int RoomFieldNumber = 2;

		private RoomSvrRoomInfo room_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneRoomGetRoomInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleRoomReflection.Descriptor)).MessageTypes[21];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneRoomGetRoomInfoResp.Descriptor;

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
		public ZoneRoomGetRoomInfoResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneRoomGetRoomInfoResp(ZoneRoomGetRoomInfoResp other)
		{
			int num = 4;
			ZoneRoomGetRoomInfoResp zoneRoomGetRoomInfoResp5 = default;
			ZoneRoomGetRoomInfoResp zoneRoomGetRoomInfoResp3 = default;
			ZoneRoomGetRoomInfoResp zoneRoomGetRoomInfoResp2 = default;
			object obj2 = default;
			ZoneRoomGetRoomInfoResp zoneRoomGetRoomInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneRoomGetRoomInfoResp zoneRoomGetRoomInfoResp4;
				object obj3;
				ZoneRoomGetRoomInfoResp zoneRoomGetRoomInfoResp6;
				object obj4;
				switch (num)
				{
				case 1:
					zoneRoomGetRoomInfoResp4 = zoneRoomGetRoomInfoResp5;
					obj3 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_009d;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneRoomGetRoomInfoResp5 = this;
						num = 3;
					}
					else
					{
						zoneRoomGetRoomInfoResp5 = this;
						num = 1;
					}
					break;
				case 3:
					zoneRoomGetRoomInfoResp4 = zoneRoomGetRoomInfoResp5;
					obj3 = null;
					goto IL_009d;
				case 0:
					zoneRoomGetRoomInfoResp6 = zoneRoomGetRoomInfoResp3;
					obj4 = ((RoomSvrRoomInfo)(other.room_)).Clone();
					goto IL_00c4;
				case 6:
					zoneRoomGetRoomInfoResp6 = zoneRoomGetRoomInfoResp3;
					obj4 = null;
					goto IL_00c4;
				case 5:
					zoneRoomGetRoomInfoResp2.retInfo_ = (RetInfo)obj2;
					if (other.room_ == null)
					{
						zoneRoomGetRoomInfoResp3 = this;
						num = 6;
					}
					else
					{
						zoneRoomGetRoomInfoResp3 = this;
						num = 0;
					}
					break;
				case 2:
					{
						zoneRoomGetRoomInfoResp.room_ = (RoomSvrRoomInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_009d:
					obj2 = obj3;
					zoneRoomGetRoomInfoResp2 = zoneRoomGetRoomInfoResp4;
					num = 5;
					break;
					IL_00c4:
					obj = obj4;
					zoneRoomGetRoomInfoResp = zoneRoomGetRoomInfoResp6;
					num = 2;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneRoomGetRoomInfoResp Clone()
		{
			return new ZoneRoomGetRoomInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneRoomGetRoomInfoResp)(this)).Equals((ZoneRoomGetRoomInfoResp)(other as ZoneRoomGetRoomInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneRoomGetRoomInfoResp other)
		{
			int num = ((other == null) ? 7 : 6);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 4:
					num = ((!object.Equals(((ZoneRoomGetRoomInfoResp)(this)).Room, ((ZoneRoomGetRoomInfoResp)(other)).Room)) ? 2 : 3);
					break;
				case 0:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 5:
					num = ((!object.Equals(((ZoneRoomGetRoomInfoResp)(this)).RetInfo, ((ZoneRoomGetRoomInfoResp)(other)).RetInfo)) ? 1 : 4);
					break;
				case 6:
					num = ((other == this) ? 0 : 5);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (room_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_00bb;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					num2 ^= ((ZoneRoomGetRoomInfoResp)(this)).Room.GetHashCode();
					goto IL_00bb;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_006c;
				case 0:
					{
						num2 ^= ((ZoneRoomGetRoomInfoResp)(this)).RetInfo.GetHashCode();
						goto IL_006c;
					}
					IL_006c:
					num = 3;
					continue;
					IL_00bb:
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
						goto __obf_state_1109_default;
			__obf_state_1109_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1109_0;
				}
				return;
			__obf_state_1109_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1109_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneRoomGetRoomInfoResp)(this)).Room));
				goto IL_0029;
			__obf_state_1109_3:
				if (room_ != null)
				{
					goto __obf_state_1109_2;
				}
				goto IL_0029;
			__obf_state_1109_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1109_5;
				}
				goto IL_0039;
			__obf_state_1109_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneRoomGetRoomInfoResp)(this)).RetInfo));
					goto IL_0039;
				}
			IL_0039:
				goto __obf_state_1109_3;
			IL_0029:
				goto __obf_state_1109_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (room_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0049;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneRoomGetRoomInfoResp)(this)).RetInfo))))));
					goto IL_0068;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0068;
				case 5:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneRoomGetRoomInfoResp)(this)).Room))));
						goto IL_0049;
					}
					IL_0068:
					num = 3;
					continue;
					IL_0049:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneRoomGetRoomInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1110_default;
			__obf_state_1110_1:
				((ZoneRoomGetRoomInfoResp)(this)).Room = (RoomSvrRoomInfo)(new RoomSvrRoomInfo());
				goto IL_005e;
			__obf_state_1110_5:
				if (room_ == null)
				{
					goto __obf_state_1110_1;
				}
				goto IL_005e;
			__obf_state_1110_7:
				if (retInfo_ == null)
				{
					goto __obf_state_1110_6;
				}
				goto IL_00c2;
			__obf_state_1110_2:
				((RetInfo)(((ZoneRoomGetRoomInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneRoomGetRoomInfoResp)(other)).RetInfo));
				goto IL_00d7;
			__obf_state_1110_6:
				((ZoneRoomGetRoomInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00c2;
			__obf_state_1110_3:
				if (other.room_ != null)
				{
					goto __obf_state_1110_5;
				}
				goto IL_0082;
			__obf_state_1110_8:
				((RoomSvrRoomInfo)(((ZoneRoomGetRoomInfoResp)(this)).Room)).MergeFrom((RoomSvrRoomInfo)(((ZoneRoomGetRoomInfoResp)(other)).Room));
				goto IL_0082;
			__obf_state_1110_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1110_7;
				}
				goto IL_00d7;
			__obf_state_1110_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005e:
				goto __obf_state_1110_8;
			IL_0082:
				goto __obf_state_1110_0;
			IL_00d7:
				goto __obf_state_1110_3;
			IL_00c2:
				goto __obf_state_1110_2;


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
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((ZoneRoomGetRoomInfoResp)(this)).Room = (RoomSvrRoomInfo)(new RoomSvrRoomInfo());
						goto IL_0062;
					case 7:
						num = ((num2 != (uint)18) ? 4 : 9);
						continue;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneRoomGetRoomInfoResp)(this)).Room));
						break;
					case 2:
						((ZoneRoomGetRoomInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0084;
					case 3:
						if (retInfo_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_0084;
					default:
						num = ((num2 == (uint)(10)) ? 3 : 7);
						continue;
					case 9:
						if (room_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_0062;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
							continue;
						}
						return;
					case 0:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneRoomGetRoomInfoResp)(this)).RetInfo));
							break;
						}
						IL_0062:
						num = 1;
						continue;
						IL_0084:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
