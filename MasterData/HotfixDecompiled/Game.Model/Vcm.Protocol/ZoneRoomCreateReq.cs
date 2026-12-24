namespace Vcm.Protocol
{
	public sealed class ZoneRoomCreateReq : IMessage<ZoneRoomCreateReq>, IMessage, IEquatable<ZoneRoomCreateReq>, IDeepCloneable<ZoneRoomCreateReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneRoomCreateReq> _parser = new MessageParser<ZoneRoomCreateReq>(() => new ZoneRoomCreateReq());

		private UnknownFieldSet _unknownFields;

		public const int RoomTypeFieldNumber = 1;

		private int roomType_;

		public const int ExplosionPointInfoFieldNumber = 2;

		private ZoneFightExplosionPointInfo explosionPointInfo_;

		public const int IsObserveFieldNumber = 3;

		private bool isObserve_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneRoomCreateReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleRoomReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneRoomCreateReq.Descriptor;

		[DebuggerNonUserCode]
		public int RoomType
		{
			get
			{
				return roomType_;
			}
			set
			{
				roomType_ = value;
			}
		}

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
				return isObserve_;
			}
			set
			{
				isObserve_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneRoomCreateReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneRoomCreateReq(ZoneRoomCreateReq other)
		{
			int num = 0;
			ZoneRoomCreateReq zoneRoomCreateReq3 = default;
			ZoneRoomCreateReq zoneRoomCreateReq = default;
			object obj = default;
			while (true)
			{
				ZoneRoomCreateReq zoneRoomCreateReq2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneRoomCreateReq2 = zoneRoomCreateReq3;
					obj2 = null;
					goto IL_006c;
				case 3:
					zoneRoomCreateReq2 = zoneRoomCreateReq3;
					obj2 = ((ZoneFightExplosionPointInfo)(other.explosionPointInfo_)).Clone();
					goto IL_006c;
				case 2:
					{
						zoneRoomCreateReq.explosionPointInfo_ = (ZoneFightExplosionPointInfo)obj;
						isObserve_ = other.isObserve_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_006c:
					obj = obj2;
					zoneRoomCreateReq = zoneRoomCreateReq2;
					num = 2;
					continue;
				}
				this..ctor();
				roomType_ = other.roomType_;
				if (other.explosionPointInfo_ == null)
				{
					zoneRoomCreateReq3 = this;
					num = 1;
				}
				else
				{
					zoneRoomCreateReq3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneRoomCreateReq Clone()
		{
			return new ZoneRoomCreateReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneRoomCreateReq)(this)).Equals((ZoneRoomCreateReq)(other as ZoneRoomCreateReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneRoomCreateReq other)
		{
			int num = ((other == null) ? 7 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 0:
					num = ((!object.Equals(((ZoneRoomCreateReq)(this)).ExplosionPointInfo, ((ZoneRoomCreateReq)(other)).ExplosionPointInfo)) ? 2 : 8);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other != this) ? 5 : 1);
					break;
				case 8:
					num = ((((ZoneRoomCreateReq)(this)).IsObserve != ((ZoneRoomCreateReq)(other)).IsObserve) ? 6 : 4);
					break;
				case 6:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(0) != 0;
				case 5:
					num = ((((ZoneRoomCreateReq)(this)).RoomType == ((ZoneRoomCreateReq)(other)).RoomType) ? 0 : 9);
					break;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 ^= ((ZoneRoomCreateReq)(this)).ExplosionPointInfo.GetHashCode();
					goto IL_0036;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneRoomCreateReq)(this)).IsObserve.GetHashCode()));
					goto IL_002e;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					if (explosionPointInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0036;
				default:
					num2 = 1;
					if (((ZoneRoomCreateReq)(this)).RoomType != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00f4;
				case 7:
					num2 ^= ((ZoneRoomCreateReq)(this)).RoomType.GetHashCode();
					goto IL_00f4;
				case 5:
					{
						if (((ZoneRoomCreateReq)(this)).IsObserve)
						{
							num = 2;
							continue;
						}
						goto IL_002e;
					}
					IL_002e:
					num = 0;
					continue;
					IL_00f4:
					num = 1;
					continue;
					IL_0036:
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
						goto __obf_state_1079_default;
			__obf_state_1079_3:
				if (_unknownFields != null)
				{
					goto __obf_state_1079_6;
				}
				return;
			__obf_state_1079_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1079_default:
				if (((ZoneRoomCreateReq)(this)).RoomType != 0)
				{
					goto __obf_state_1079_7;
				}
				goto IL_00b5;
			__obf_state_1079_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneRoomCreateReq)(this)).IsObserve ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0064;
			__obf_state_1079_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneRoomCreateReq)(this)).RoomType));
				goto IL_00b5;
			__obf_state_1079_2:
				if (explosionPointInfo_ != null)
				{
					goto __obf_state_1079_1;
				}
				goto IL_00f5;
			__obf_state_1079_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneRoomCreateReq)(this)).ExplosionPointInfo));
				goto IL_00f5;
			__obf_state_1079_0:
				{
					if (((ZoneRoomCreateReq)(this)).IsObserve)
					{
						goto __obf_state_1079_4;
					}
					goto IL_0064;
				}
			IL_00b5:
				goto __obf_state_1079_2;
			IL_00f5:
				goto __obf_state_1079_0;
			IL_0064:
				goto __obf_state_1079_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (explosionPointInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0036;
				default:
					num2 = 0;
					if (((ZoneRoomCreateReq)(this)).RoomType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0076;
				case 5:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					if (((ZoneRoomCreateReq)(this)).IsObserve)
					{
						num = 7;
						continue;
					}
					goto IL_0053;
				case 7:
					num2 += 2;
					goto IL_0053;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneRoomCreateReq)(this)).ExplosionPointInfo));
					goto IL_0036;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneRoomCreateReq)(this)).RoomType))));
					goto IL_0076;
				case 0:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0076:
					num = 2;
					continue;
					IL_0053:
					num = 5;
					continue;
					IL_0036:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneRoomCreateReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1080_default;
			__obf_state_1080_3:
				if (other.explosionPointInfo_ != null)
				{
					goto __obf_state_1080_7;
				}
				goto IL_0093;
			__obf_state_1080_default:
				if (((ZoneRoomCreateReq)(other)).RoomType != 0)
				{
					goto __obf_state_1080_5;
				}
				goto IL_012b;
			__obf_state_1080_1:
				if (((ZoneRoomCreateReq)(other)).IsObserve)
				{
					goto __obf_state_1080_4;
				}
				goto IL_010d;
			__obf_state_1080_8:
				((ZoneRoomCreateReq)(this)).ExplosionPointInfo = (ZoneFightExplosionPointInfo)(new ZoneFightExplosionPointInfo());
				goto IL_006e;
			__obf_state_1080_4:
				((ZoneRoomCreateReq)(this)).IsObserve = ((((ZoneRoomCreateReq)(other)).IsObserve ? ((byte)1) : ((byte)0))) != 0;
				goto IL_010d;
			__obf_state_1080_5:
				((ZoneRoomCreateReq)(this)).RoomType = (((ZoneRoomCreateReq)(other)).RoomType);
				goto IL_012b;
			__obf_state_1080_7:
				if (explosionPointInfo_ == null)
				{
					goto __obf_state_1080_8;
				}
				goto IL_006e;
			__obf_state_1080_0:
				((ZoneFightExplosionPointInfo)(((ZoneRoomCreateReq)(this)).ExplosionPointInfo)).MergeFrom((ZoneFightExplosionPointInfo)(((ZoneRoomCreateReq)(other)).ExplosionPointInfo));
				goto IL_0093;
			__obf_state_1080_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_012b:
				goto __obf_state_1080_3;
			IL_006e:
				goto __obf_state_1080_0;
			IL_010d:
				goto __obf_state_1080_6;
			IL_0093:
				goto __obf_state_1080_1;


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
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					default:
						num = ((num2 != (uint)8) ? 9 : 2);
						continue;
					case 6:
						num = ((num2 != (uint)(24)) ? 1 : 3);
						continue;
					case 8:
						if (explosionPointInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_0074;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneRoomCreateReq)(this)).ExplosionPointInfo));
						break;
					case 9:
						num = ((num2 != (uint)18) ? 6 : 8);
						continue;
					case 5:
						((ZoneRoomCreateReq)(this)).ExplosionPointInfo = (ZoneFightExplosionPointInfo)(new ZoneFightExplosionPointInfo());
						goto IL_0074;
					case 2:
						((ZoneRoomCreateReq)(this)).RoomType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						{
							((ZoneRoomCreateReq)(this)).IsObserve = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
							break;
						}
						IL_0074:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
