namespace Vcm.Protocol
{
	public sealed class ZoneRoomInfoMsg : IMessage<ZoneRoomInfoMsg>, IMessage, IEquatable<ZoneRoomInfoMsg>, IDeepCloneable<ZoneRoomInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneRoomInfoMsg> _parser = new MessageParser<ZoneRoomInfoMsg>(() => new ZoneRoomInfoMsg());

		private UnknownFieldSet _unknownFields;

		private int _hasBits0;

		public const int RoomIdFieldNumber = 1;

		private ulong roomId_;

		public const int IsCloseFieldNumber = 2;

		private bool isClose_;

		public const int IsGuestQuitFieldNumber = 3;

		private bool isGuestQuit_;

		public const int OtherFieldNumber = 4;

		private RoomSvrRoleInfo other_;

		public const int LastActiveTsFieldNumber = 5;

		private long lastActiveTs_;

		public const int ExplosionPointInfoFieldNumber = 6;

		private ZoneFightExplosionPointInfo explosionPointInfo_;

		public const int IsObserveFieldNumber = 7;

		private bool isObserve_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneRoomInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[18];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneRoomInfoMsg.Descriptor;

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
		public bool IsClose
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return isClose_;
					case 2:
						return (byte)(0) != 0;
					}
					num = ((ExprUtility.And((_hasBits0), (ExprUtility.Xor((-2097817526), (-2097817525)))) != 0) ? 0 : 2);
				}
			}
			set
			{
				_hasBits0 |= 1;
				isClose_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasIsClose => (uint)(_hasBits0 & (1)) > (uint)ExprUtility.Multiply((-1691519837), (0));

		[DebuggerNonUserCode]
		public bool IsGuestQuit
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return isGuestQuit_;
					case 1:
						return (byte)(0) != 0;
					}
					num = (((_hasBits0 & 2) == 0) ? 1 : 2);
				}
			}
			set
			{
				_hasBits0 = ExprUtility.Or((_hasBits0), (2));
				isGuestQuit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasIsGuestQuit => (uint)ExprUtility.And((_hasBits0), (2)) > (uint)(0);

		[DebuggerNonUserCode]
		public RoomSvrRoleInfo Other
		{
			get
			{
				return other_;
			}
			set
			{
				other_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long LastActiveTs
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return lastActiveTs_;
					case 1:
						return 0;
					}
					num = (((_hasBits0 & (4)) == 0) ? 1 : 0);
				}
			}
			set
			{
				_hasBits0 |= 4;
				lastActiveTs_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasLastActiveTs => (uint)ExprUtility.And((_hasBits0), (ExprUtility.Add((2018297415), (-2018297411)))) > (uint)ExprUtility.Multiply((-1691519837), (0));

		[DebuggerNonUserCode]
		public ZoneFightExplosionPointInfo ExplosionPointInfo
		{
			get
			{
				return explosionPointInfo_;
			}
			set
			{
				explosionPointInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsObserve
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return isObserve_;
					case 1:
						return (byte)(0) != 0;
					}
					num = (((_hasBits0 & 8) == 0) ? 1 : 0);
				}
			}
			set
			{
				_hasBits0 |= 8;
				isObserve_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasIsObserve => (uint)(_hasBits0 & 8) > (uint)(0);

		[DebuggerNonUserCode]
		public ZoneRoomInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneRoomInfoMsg(ZoneRoomInfoMsg other)
		{
			int num = 1;
			ZoneRoomInfoMsg zoneRoomInfoMsg3 = default;
			ZoneRoomInfoMsg zoneRoomInfoMsg6 = default;
			ZoneRoomInfoMsg zoneRoomInfoMsg2 = default;
			object obj2 = default;
			ZoneRoomInfoMsg zoneRoomInfoMsg = default;
			object obj = default;
			while (true)
			{
				ZoneRoomInfoMsg zoneRoomInfoMsg4;
				object obj3;
				ZoneRoomInfoMsg zoneRoomInfoMsg5;
				object obj4;
				switch (num)
				{
				case 3:
					zoneRoomInfoMsg4 = zoneRoomInfoMsg3;
					obj3 = null;
					goto IL_0106;
				case 2:
					zoneRoomInfoMsg5 = zoneRoomInfoMsg6;
					obj4 = ((RoomSvrRoleInfo)(other.other_)).Clone();
					goto IL_00df;
				case 5:
					zoneRoomInfoMsg4 = zoneRoomInfoMsg3;
					obj3 = ((ZoneFightExplosionPointInfo)(other.explosionPointInfo_)).Clone();
					goto IL_0106;
				case 6:
					zoneRoomInfoMsg5 = zoneRoomInfoMsg6;
					obj4 = null;
					goto IL_00df;
				case 4:
					zoneRoomInfoMsg2.other_ = (RoomSvrRoleInfo)obj2;
					lastActiveTs_ = other.lastActiveTs_;
					if (other.explosionPointInfo_ == null)
					{
						zoneRoomInfoMsg3 = this;
						num = 3;
					}
					else
					{
						zoneRoomInfoMsg3 = this;
						num = 5;
					}
					continue;
				case 0:
					{
						zoneRoomInfoMsg.explosionPointInfo_ = (ZoneFightExplosionPointInfo)obj;
						isObserve_ = other.isObserve_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0106:
					obj = obj3;
					zoneRoomInfoMsg = zoneRoomInfoMsg4;
					num = 0;
					continue;
					IL_00df:
					obj2 = obj4;
					zoneRoomInfoMsg2 = zoneRoomInfoMsg5;
					num = 4;
					continue;
				}
				this..ctor();
				_hasBits0 = other._hasBits0;
				roomId_ = other.roomId_;
				isClose_ = other.isClose_;
				isGuestQuit_ = other.isGuestQuit_;
				if (other.other_ == null)
				{
					zoneRoomInfoMsg6 = this;
					num = 6;
				}
				else
				{
					zoneRoomInfoMsg6 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneRoomInfoMsg Clone()
		{
			return new ZoneRoomInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public void ClearIsClose()
		{
			_hasBits0 &= -2;
		}

		[DebuggerNonUserCode]
		public void ClearIsGuestQuit()
		{
			_hasBits0 &= -3;
		}

		[DebuggerNonUserCode]
		public void ClearLastActiveTs()
		{
			_hasBits0 &= 0xF4B0474 ^ -256574577;
		}

		[DebuggerNonUserCode]
		public void ClearIsObserve()
		{
			_hasBits0 &= ExprUtility.Xor((-1440105776), (1440105767));
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneRoomInfoMsg)(this)).Equals((ZoneRoomInfoMsg)(other as ZoneRoomInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneRoomInfoMsg other)
		{
			int num = ((other == null) ? 11 : 16);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					num = ((((ZoneRoomInfoMsg)(this)).LastActiveTs != ((ZoneRoomInfoMsg)(other)).LastActiveTs) ? 1 : 2);
					break;
				case 3:
					num = ((((ZoneRoomInfoMsg)(this)).RoomId == ((ZoneRoomInfoMsg)(other)).RoomId) ? 8 : 5);
					break;
				case 2:
					num = ((!object.Equals(((ZoneRoomInfoMsg)(this)).ExplosionPointInfo, ((ZoneRoomInfoMsg)(other)).ExplosionPointInfo)) ? 13 : 14);
					break;
				case 16:
					num = ((other == this) ? 12 : 3);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					return (byte)(0) != 0;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((ZoneRoomInfoMsg)(this)).IsGuestQuit != ((ZoneRoomInfoMsg)(other)).IsGuestQuit) ? 9 : 10);
					break;
				case 5:
					return (byte)(0) != 0;
				case 14:
					num = ((((ZoneRoomInfoMsg)(this)).IsObserve != ((ZoneRoomInfoMsg)(other)).IsObserve) ? 0 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 10:
					num = ((!object.Equals(((ZoneRoomInfoMsg)(this)).Other, ((ZoneRoomInfoMsg)(other)).Other)) ? 7 : 15);
					break;
				case 8:
					num = ((((ZoneRoomInfoMsg)(this)).IsClose == ((ZoneRoomInfoMsg)(other)).IsClose) ? 4 : 17);
					break;
				case 1:
					return (byte)(0) != 0;
				case 12:
					return (byte)(1) != 0;
				case 9:
					return (byte)(0) != 0;
				case 6:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					num2 ^= ((ZoneRoomInfoMsg)(this)).RoomId.GetHashCode();
					goto IL_00f3;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneRoomInfoMsg)(this)).IsGuestQuit.GetHashCode()));
					goto IL_01b4;
				case 3:
					if (other_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_0098;
				case 6:
					if (((ZoneRoomInfoMsg)(this)).HasIsClose)
					{
						num = 1;
						continue;
					}
					goto IL_01fe;
				case 12:
					num2 ^= ((ZoneRoomInfoMsg)(this)).IsObserve.GetHashCode();
					goto IL_0216;
				default:
					num2 = 1;
					if (((ZoneRoomInfoMsg)(this)).RoomId != 0L)
					{
						num = 14;
						continue;
					}
					goto IL_00f3;
				case 4:
					num2 ^= ((ZoneRoomInfoMsg)(this)).ExplosionPointInfo.GetHashCode();
					goto IL_0077;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneRoomInfoMsg)(this)).IsClose.GetHashCode()));
					goto IL_01fe;
				case 10:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					if (((ZoneRoomInfoMsg)(this)).HasIsGuestQuit)
					{
						num = 7;
						continue;
					}
					goto IL_01b4;
				case 9:
					if (explosionPointInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0077;
				case 13:
					if (((ZoneRoomInfoMsg)(this)).HasLastActiveTs)
					{
						num = 15;
						continue;
					}
					goto IL_01a8;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 15:
					num2 ^= ((ZoneRoomInfoMsg)(this)).LastActiveTs.GetHashCode();
					goto IL_01a8;
				case 11:
					if (((ZoneRoomInfoMsg)(this)).HasIsObserve)
					{
						num = 12;
						continue;
					}
					goto IL_0216;
				case 8:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneRoomInfoMsg)(this)).Other.GetHashCode()));
						goto IL_0098;
					}
					IL_01fe:
					num = 0;
					continue;
					IL_01a8:
					num = 9;
					continue;
					IL_00f3:
					num = 6;
					continue;
					IL_0098:
					num = 13;
					continue;
					IL_0077:
					num = 11;
					continue;
					IL_01b4:
					num = 3;
					continue;
					IL_0216:
					num = 10;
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
						goto __obf_state_515_default;
			__obf_state_515_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneRoomInfoMsg)(this)).IsGuestQuit ? ((byte)1) : ((byte)0))) != 0);
				goto IL_01e2;
			__obf_state_515_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((ZoneRoomInfoMsg)(this)).RoomId));
				goto IL_029e;
			__obf_state_515_11:
				if (((ZoneRoomInfoMsg)(this)).HasLastActiveTs)
				{
					goto __obf_state_515_15;
				}
				goto IL_024c;
			__obf_state_515_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneRoomInfoMsg)(this)).ExplosionPointInfo));
				goto IL_01d7;
			__obf_state_515_6:
				if (((ZoneRoomInfoMsg)(this)).HasIsGuestQuit)
				{
					goto __obf_state_515_8;
				}
				goto IL_01e2;
			__obf_state_515_13:
				if (explosionPointInfo_ != null)
				{
					goto __obf_state_515_7;
				}
				goto IL_01d7;
			__obf_state_515_3:
				if (((ZoneRoomInfoMsg)(this)).HasIsClose)
				{
					goto __obf_state_515_1;
				}
				goto IL_022b;
			__obf_state_515_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneRoomInfoMsg)(this)).IsClose ? ((byte)1) : ((byte)0))) != 0);
				goto IL_022b;
			__obf_state_515_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneRoomInfoMsg)(this)).LastActiveTs));
				goto IL_024c;
			__obf_state_515_5:
				if (other_ != null)
				{
					goto __obf_state_515_9;
				}
				goto IL_0141;
			__obf_state_515_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneRoomInfoMsg)(this)).IsObserve ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0276;
			__obf_state_515_default:
				if (((ZoneRoomInfoMsg)(this)).RoomId != 0L)
				{
					goto __obf_state_515_2;
				}
				goto IL_029e;
			__obf_state_515_0:
				if (_unknownFields != null)
				{
					goto __obf_state_515_14;
				}
				return;
			__obf_state_515_12:
				if (((ZoneRoomInfoMsg)(this)).HasIsObserve)
				{
					goto __obf_state_515_10;
				}
				goto IL_0276;
			__obf_state_515_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneRoomInfoMsg)(this)).Other));
				goto IL_0141;
			__obf_state_515_14:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_01d7:
				goto __obf_state_515_12;
			IL_01e2:
				goto __obf_state_515_5;
			IL_0276:
				goto __obf_state_515_0;
			IL_024c:
				goto __obf_state_515_13;
			IL_0141:
				goto __obf_state_515_11;
			IL_022b:
				goto __obf_state_515_6;
			IL_029e:
				goto __obf_state_515_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					num2 += 2;
					goto IL_0093;
				case 5:
					if (other_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0088;
				case 11:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_0059;
				case 13:
					if (((ZoneRoomInfoMsg)(this)).HasLastActiveTs)
					{
						num = 4;
						continue;
					}
					goto IL_0061;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneRoomInfoMsg)(this)).RoomId != 0L)
					{
						num = 8;
						continue;
					}
					goto IL_01e4;
				case 3:
					if (((ZoneRoomInfoMsg)(this)).HasIsGuestQuit)
					{
						num = 15;
						continue;
					}
					goto IL_0093;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneRoomInfoMsg)(this)).Other))));
					goto IL_0088;
				case 14:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_0146;
				case 12:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneRoomInfoMsg)(this)).ExplosionPointInfo));
					goto IL_0073;
				case 0:
					if (explosionPointInfo_ != null)
					{
						num = 12;
						continue;
					}
					goto IL_0073;
				case 6:
					if (((ZoneRoomInfoMsg)(this)).HasIsClose)
					{
						num = 1;
						continue;
					}
					goto IL_0059;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt64Size((((ZoneRoomInfoMsg)(this)).LastActiveTs))))));
					goto IL_0061;
				case 9:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					if (((ZoneRoomInfoMsg)(this)).HasIsObserve)
					{
						num = 14;
						continue;
					}
					goto IL_0146;
				case 8:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeUInt64Size((((ZoneRoomInfoMsg)(this)).RoomId))));
						goto IL_01e4;
					}
					IL_0059:
					num = 3;
					continue;
					IL_0073:
					num = 7;
					continue;
					IL_0146:
					num = 11;
					continue;
					IL_0093:
					num = 5;
					continue;
					IL_01e4:
					num = 6;
					continue;
					IL_0088:
					num = 13;
					continue;
					IL_0061:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneRoomInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_516_default;
			__obf_state_516_15:
				((ZoneRoomInfoMsg)(this)).IsGuestQuit = ((((ZoneRoomInfoMsg)(other)).IsGuestQuit ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0111;
			__obf_state_516_3:
				if (((ZoneRoomInfoMsg)(other)).HasIsClose)
				{
					goto __obf_state_516_2;
				}
				goto IL_01a0;
			__obf_state_516_11:
				((ZoneRoomInfoMsg)(this)).ExplosionPointInfo = (ZoneFightExplosionPointInfo)(new ZoneFightExplosionPointInfo());
				goto IL_01f5;
			__obf_state_516_2:
				((ZoneRoomInfoMsg)(this)).IsClose = ((((ZoneRoomInfoMsg)(other)).IsClose ? ((byte)1) : ((byte)0))) != 0;
				goto IL_01a0;
			__obf_state_516_default:
				if (((ZoneRoomInfoMsg)(other)).RoomId != 0L)
				{
					goto __obf_state_516_13;
				}
				goto IL_018a;
			__obf_state_516_1:
				((ZoneRoomInfoMsg)(this)).Other = (RoomSvrRoleInfo)(new RoomSvrRoleInfo());
				goto IL_0139;
			__obf_state_516_0:
				((ZoneRoomInfoMsg)(this)).LastActiveTs = (((ZoneRoomInfoMsg)(other)).LastActiveTs);
				goto IL_00a6;
			__obf_state_516_5:
				if (((ZoneRoomInfoMsg)(other)).HasLastActiveTs)
				{
					goto __obf_state_516_0;
				}
				goto IL_00a6;
			__obf_state_516_6:
				((ZoneFightExplosionPointInfo)(((ZoneRoomInfoMsg)(this)).ExplosionPointInfo)).MergeFrom((ZoneFightExplosionPointInfo)(((ZoneRoomInfoMsg)(other)).ExplosionPointInfo));
				goto IL_0298;
			__obf_state_516_12:
				if (other.explosionPointInfo_ != null)
				{
					goto __obf_state_516_10;
				}
				goto IL_0298;
			__obf_state_516_17:
				if (other.other_ != null)
				{
					goto __obf_state_516_8;
				}
				goto IL_0195;
			__obf_state_516_9:
				((RoomSvrRoleInfo)(((ZoneRoomInfoMsg)(this)).Other)).MergeFrom((RoomSvrRoleInfo)(((ZoneRoomInfoMsg)(other)).Other));
				goto IL_0195;
			__obf_state_516_8:
				if (other_ == null)
				{
					goto __obf_state_516_1;
				}
				goto IL_0139;
			__obf_state_516_13:
				((ZoneRoomInfoMsg)(this)).RoomId = (((ZoneRoomInfoMsg)(other)).RoomId);
				goto IL_018a;
			__obf_state_516_7:
				((ZoneRoomInfoMsg)(this)).IsObserve = ((((ZoneRoomInfoMsg)(other)).IsObserve ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0062;
			__obf_state_516_4:
				if (((ZoneRoomInfoMsg)(other)).HasIsGuestQuit)
				{
					goto __obf_state_516_15;
				}
				goto IL_0111;
			__obf_state_516_10:
				if (explosionPointInfo_ == null)
				{
					goto __obf_state_516_11;
				}
				goto IL_01f5;
			__obf_state_516_18:
				if (((ZoneRoomInfoMsg)(other)).HasIsObserve)
				{
					goto __obf_state_516_7;
				}
				goto IL_0062;
			__obf_state_516_16:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_018a:
				goto __obf_state_516_3;
			IL_0062:
				goto __obf_state_516_16;
			IL_01f5:
				goto __obf_state_516_6;
			IL_0195:
				goto __obf_state_516_5;
			IL_0111:
				goto __obf_state_516_17;
			IL_0298:
				goto __obf_state_516_18;
			IL_01a0:
				goto __obf_state_516_4;
			IL_00a6:
				goto __obf_state_516_12;
			IL_0139:
				goto __obf_state_516_9;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 12:
						((ZoneRoomInfoMsg)(this)).LastActiveTs = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 11;
						continue;
					case 9:
						if (num2 != (uint)(24))
						{
							goto IL_0322;
						}
						num = 8;
						continue;
					case 3:
						((ZoneRoomInfoMsg)(this)).Other = (RoomSvrRoleInfo)(new RoomSvrRoleInfo());
						goto IL_032d;
					case 8:
						((ZoneRoomInfoMsg)(this)).IsGuestQuit = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 1:
						((ZoneRoomInfoMsg)(this)).IsClose = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 0:
						num = ((num2 == (uint)ExprUtility.Multiply((204414885), (71198922))) ? 19 : 4);
						continue;
					case 13:
						if (num2 != (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							goto IL_0322;
						}
						num = 12;
						continue;
					case 21:
						((ZoneRoomInfoMsg)(this)).RoomId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 16:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneRoomInfoMsg)(this)).ExplosionPointInfo));
						break;
					case 15:
						num = ((num2 <= (uint)(40)) ? 5 : 0);
						continue;
					case 2:
						((ZoneRoomInfoMsg)(this)).ExplosionPointInfo = (ZoneFightExplosionPointInfo)(new ZoneFightExplosionPointInfo());
						goto IL_0299;
					case 5:
						num = ((num2 == (uint)34) ? 14 : 13);
						continue;
					case 4:
						if (num2 != (uint)56)
						{
							goto IL_0322;
						}
						num = 20;
						continue;
					case 18:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneRoomInfoMsg)(this)).Other));
						break;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 > (uint)(24)) ? 15 : 10);
						continue;
					case 14:
						if (other_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_032d;
					case 17:
						num = ((num2 == (uint)16) ? 1 : 9);
						continue;
					case 20:
						((ZoneRoomInfoMsg)(this)).IsObserve = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 19:
						if (explosionPointInfo_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_0299;
					case 10:
						{
							num = ((num2 != (uint)8) ? 17 : 21);
							continue;
						}
						IL_0322:
						num = 7;
						continue;
						IL_0299:
						num = 16;
						continue;
						IL_032d:
						num = 18;
						continue;
					}
					break;
				}
			}
		}
	}
}
