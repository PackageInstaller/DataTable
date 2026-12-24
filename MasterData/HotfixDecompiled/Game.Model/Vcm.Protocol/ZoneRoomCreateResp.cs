namespace Vcm.Protocol
{
	public sealed class ZoneRoomCreateResp : IMessage<ZoneRoomCreateResp>, IMessage, IEquatable<ZoneRoomCreateResp>, IDeepCloneable<ZoneRoomCreateResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneRoomCreateResp> _parser = new MessageParser<ZoneRoomCreateResp>(() => new ZoneRoomCreateResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int RoomFieldNumber = 2;

		private RoomSvrRoomInfo room_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneRoomCreateResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleRoomReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneRoomCreateResp.Descriptor;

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
		public ZoneRoomCreateResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneRoomCreateResp(ZoneRoomCreateResp other)
		{
			int num = 1;
			ZoneRoomCreateResp zoneRoomCreateResp2 = default;
			ZoneRoomCreateResp zoneRoomCreateResp4 = default;
			ZoneRoomCreateResp zoneRoomCreateResp6 = default;
			object obj4 = default;
			ZoneRoomCreateResp zoneRoomCreateResp = default;
			object obj = default;
			while (true)
			{
				ZoneRoomCreateResp zoneRoomCreateResp5;
				object obj3;
				ZoneRoomCreateResp zoneRoomCreateResp3;
				object obj2;
				switch (num)
				{
				case 2:
					zoneRoomCreateResp5 = zoneRoomCreateResp2;
					obj3 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_009d;
				case 4:
					zoneRoomCreateResp3 = zoneRoomCreateResp4;
					obj2 = ((RoomSvrRoomInfo)(other.room_)).Clone();
					goto IL_00c4;
				case 3:
					zoneRoomCreateResp6.retInfo_ = (RetInfo)obj4;
					if (other.room_ == null)
					{
						zoneRoomCreateResp4 = this;
						num = 0;
					}
					else
					{
						zoneRoomCreateResp4 = this;
						num = 4;
					}
					break;
				case 0:
					zoneRoomCreateResp3 = zoneRoomCreateResp4;
					obj2 = null;
					goto IL_00c4;
				case 5:
					zoneRoomCreateResp5 = zoneRoomCreateResp2;
					obj3 = null;
					goto IL_009d;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneRoomCreateResp2 = this;
						num = 5;
					}
					else
					{
						zoneRoomCreateResp2 = this;
						num = 2;
					}
					break;
				case 6:
					{
						zoneRoomCreateResp.room_ = (RoomSvrRoomInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00c4:
					obj = obj2;
					zoneRoomCreateResp = zoneRoomCreateResp3;
					num = 6;
					break;
					IL_009d:
					obj4 = obj3;
					zoneRoomCreateResp6 = zoneRoomCreateResp5;
					num = 3;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneRoomCreateResp Clone()
		{
			return new ZoneRoomCreateResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneRoomCreateResp)(this)).Equals((ZoneRoomCreateResp)(other as ZoneRoomCreateResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneRoomCreateResp other)
		{
			int num = ((other != null) ? 6 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!object.Equals(((ZoneRoomCreateResp)(this)).RetInfo, ((ZoneRoomCreateResp)(other)).RetInfo)) ? 3 : 0);
					break;
				case 0:
					num = ((!object.Equals(((ZoneRoomCreateResp)(this)).Room, ((ZoneRoomCreateResp)(other)).Room)) ? 5 : 4);
					break;
				case 3:
					return (byte)(0) != 0;
				case 6:
					num = ((other != this) ? 2 : 7);
					break;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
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
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneRoomCreateResp)(this)).RetInfo.GetHashCode()));
					goto IL_004a;
				case 5:
					if (room_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_007d;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_004a;
				case 3:
					{
						num2 ^= ((ZoneRoomCreateResp)(this)).Room.GetHashCode();
						goto IL_007d;
					}
					IL_007d:
					num = 1;
					continue;
					IL_004a:
					num = 5;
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
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneRoomCreateResp)(this)).Room));
					goto IL_00a2;
				default:
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					if (room_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00a2;
				case 2:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 1:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneRoomCreateResp)(this)).RetInfo));
						break;
					}
					IL_00a2:
					num = 0;
					continue;
				}
				num = 5;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (room_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 5:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneRoomCreateResp)(this)).Room));
					goto IL_0026;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_004d;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneRoomCreateResp)(this)).RetInfo))))));
						goto IL_004d;
					}
					IL_004d:
					num = 0;
					continue;
					IL_0026:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneRoomCreateResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1081_default;
			__obf_state_1081_3:
				((ZoneRoomCreateResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0121;
			__obf_state_1081_1:
				if (other.room_ != null)
				{
					goto __obf_state_1081_6;
				}
				goto IL_0037;
			__obf_state_1081_0:
				((RoomSvrRoomInfo)(((ZoneRoomCreateResp)(this)).Room)).MergeFrom((RoomSvrRoomInfo)(((ZoneRoomCreateResp)(other)).Room));
				goto IL_0037;
			__obf_state_1081_2:
				((ZoneRoomCreateResp)(this)).Room = (RoomSvrRoomInfo)(new RoomSvrRoomInfo());
				goto IL_00a8;
			__obf_state_1081_8:
				((RetInfo)(((ZoneRoomCreateResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneRoomCreateResp)(other)).RetInfo));
				goto IL_006c;
			__obf_state_1081_6:
				if (room_ == null)
				{
					goto __obf_state_1081_2;
				}
				goto IL_00a8;
			__obf_state_1081_5:
				if (retInfo_ == null)
				{
					goto __obf_state_1081_3;
				}
				goto IL_0121;
			__obf_state_1081_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1081_5;
				}
				goto IL_006c;
			__obf_state_1081_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0121:
				goto __obf_state_1081_8;
			IL_0037:
				goto __obf_state_1081_7;
			IL_006c:
				goto __obf_state_1081_1;
			IL_00a8:
				goto __obf_state_1081_0;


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
					case 3:
						((ZoneRoomCreateResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0050;
					case 9:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneRoomCreateResp)(this)).RetInfo));
						break;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneRoomCreateResp)(this)).Room));
						break;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if (retInfo_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_0050;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 8;
							continue;
						}
						return;
					case 1:
						num = ((num2 != (uint)18) ? 7 : 5);
						continue;
					case 6:
						((ZoneRoomCreateResp)(this)).Room = (RoomSvrRoomInfo)(new RoomSvrRoomInfo());
						goto IL_00a9;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 0);
						continue;
					case 5:
						{
							if (room_ == null)
							{
								num = 6;
								continue;
							}
							goto IL_00a9;
						}
						IL_0050:
						num = 9;
						continue;
						IL_00a9:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
