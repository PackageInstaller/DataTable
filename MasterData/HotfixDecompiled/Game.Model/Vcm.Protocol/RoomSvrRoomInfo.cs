namespace Vcm.Protocol
{
	public sealed class RoomSvrRoomInfo : IMessage<RoomSvrRoomInfo>, IMessage, IEquatable<RoomSvrRoomInfo>, IDeepCloneable<RoomSvrRoomInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<RoomSvrRoomInfo> _parser = new MessageParser<RoomSvrRoomInfo>(() => new RoomSvrRoomInfo());

		private UnknownFieldSet _unknownFields;

		public const int RoomIdFieldNumber = 1;

		private ulong roomId_;

		public const int RoomTypeFieldNumber = 2;

		private int roomType_;

		public const int OwnerFieldNumber = 3;

		private RoomSvrRoleInfo owner_;

		public const int GuestFieldNumber = 4;

		private RoomSvrRoleInfo guest_;

		public const int LastActiveTsFieldNumber = 5;

		private long lastActiveTs_;

		public const int ExplosionPointInfoFieldNumber = 6;

		private ZoneFightExplosionPointInfo explosionPointInfo_;

		public const int IsObserveFieldNumber = 7;

		private bool isObserve_;

		public const int IsReadyFieldNumber = 8;

		private bool isReady_;

		[DebuggerNonUserCode]
		public static MessageParser<RoomSvrRoomInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[135];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => RoomSvrRoomInfo.Descriptor;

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
		public RoomSvrRoleInfo Owner
		{
			get
			{
				return owner_;
			}
			set
			{
				owner_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RoomSvrRoleInfo Guest
		{
			get
			{
				return guest_;
			}
			set
			{
				guest_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long LastActiveTs
		{
			get
			{
				return lastActiveTs_;
			}
			set
			{
				lastActiveTs_ = value;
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
		public bool IsReady
		{
			get
			{
				return isReady_;
			}
			set
			{
				isReady_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RoomSvrRoomInfo()
		{
		}

		[DebuggerNonUserCode]
		public RoomSvrRoomInfo(RoomSvrRoomInfo other)
		{
			int num = 9;
			RoomSvrRoomInfo roomSvrRoomInfo9 = default;
			object obj6 = default;
			RoomSvrRoomInfo roomSvrRoomInfo5 = default;
			RoomSvrRoomInfo roomSvrRoomInfo8 = default;
			RoomSvrRoomInfo roomSvrRoomInfo2 = default;
			object obj2 = default;
			RoomSvrRoomInfo roomSvrRoomInfo7 = default;
			RoomSvrRoomInfo roomSvrRoomInfo = default;
			object obj = default;
			while (true)
			{
				RoomSvrRoomInfo roomSvrRoomInfo4;
				object obj4;
				RoomSvrRoomInfo roomSvrRoomInfo3;
				object obj3;
				RoomSvrRoomInfo roomSvrRoomInfo6;
				object obj5;
				switch (num)
				{
				case 1:
					roomSvrRoomInfo9.guest_ = (RoomSvrRoleInfo)obj6;
					lastActiveTs_ = other.lastActiveTs_;
					if (other.explosionPointInfo_ == null)
					{
						roomSvrRoomInfo5 = this;
						num = 4;
					}
					else
					{
						roomSvrRoomInfo5 = this;
						num = 6;
					}
					continue;
				case 6:
					roomSvrRoomInfo4 = roomSvrRoomInfo5;
					obj4 = ((ZoneFightExplosionPointInfo)(other.explosionPointInfo_)).Clone();
					goto IL_0168;
				case 8:
					roomSvrRoomInfo3 = roomSvrRoomInfo8;
					obj3 = ((RoomSvrRoleInfo)(other.owner_)).Clone();
					goto IL_0118;
				case 7:
					roomSvrRoomInfo2.owner_ = (RoomSvrRoleInfo)obj2;
					if (other.guest_ == null)
					{
						roomSvrRoomInfo7 = this;
						num = 0;
					}
					else
					{
						roomSvrRoomInfo7 = this;
						num = 3;
					}
					continue;
				case 3:
					roomSvrRoomInfo6 = roomSvrRoomInfo7;
					obj5 = ((RoomSvrRoleInfo)(other.guest_)).Clone();
					goto IL_013f;
				case 2:
					roomSvrRoomInfo3 = roomSvrRoomInfo8;
					obj3 = null;
					goto IL_0118;
				case 4:
					roomSvrRoomInfo4 = roomSvrRoomInfo5;
					obj4 = null;
					goto IL_0168;
				case 0:
					roomSvrRoomInfo6 = roomSvrRoomInfo7;
					obj5 = null;
					goto IL_013f;
				case 5:
					{
						roomSvrRoomInfo.explosionPointInfo_ = (ZoneFightExplosionPointInfo)obj;
						isObserve_ = other.isObserve_;
						isReady_ = other.isReady_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0118:
					obj2 = obj3;
					roomSvrRoomInfo2 = roomSvrRoomInfo3;
					num = 7;
					continue;
					IL_013f:
					obj6 = obj5;
					roomSvrRoomInfo9 = roomSvrRoomInfo6;
					num = 1;
					continue;
					IL_0168:
					obj = obj4;
					roomSvrRoomInfo = roomSvrRoomInfo4;
					num = 5;
					continue;
				}
				this..ctor();
				roomId_ = other.roomId_;
				roomType_ = other.roomType_;
				if (other.owner_ == null)
				{
					roomSvrRoomInfo8 = this;
					num = 2;
				}
				else
				{
					roomSvrRoomInfo8 = this;
					num = 8;
				}
			}
		}

		[DebuggerNonUserCode]
		public RoomSvrRoomInfo Clone()
		{
			return new RoomSvrRoomInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((RoomSvrRoomInfo)(this)).Equals((RoomSvrRoomInfo)(other as RoomSvrRoomInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(RoomSvrRoomInfo other)
		{
			int num = ((other != null) ? 14 : 19);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 15:
					num = ((!object.Equals(((RoomSvrRoomInfo)(this)).Owner, ((RoomSvrRoomInfo)(other)).Owner)) ? 13 : 5);
					break;
				case 8:
					num = ((((RoomSvrRoomInfo)(this)).IsObserve != ((RoomSvrRoomInfo)(other)).IsObserve) ? 0 : 7);
					break;
				case 9:
					return (byte)(1) != 0;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					num = ((((RoomSvrRoomInfo)(this)).LastActiveTs == ((RoomSvrRoomInfo)(other)).LastActiveTs) ? 6 : 10);
					break;
				case 17:
					num = ((((RoomSvrRoomInfo)(this)).RoomType == ((RoomSvrRoomInfo)(other)).RoomType) ? 15 : 1);
					break;
				case 3:
					return (byte)(0) != 0;
				case 6:
					num = ((!object.Equals(((RoomSvrRoomInfo)(this)).ExplosionPointInfo, ((RoomSvrRoomInfo)(other)).ExplosionPointInfo)) ? 3 : 8);
					break;
				case 14:
					num = ((other != this) ? 11 : 9);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 11:
					num = ((((RoomSvrRoomInfo)(this)).RoomId != ((RoomSvrRoomInfo)(other)).RoomId) ? 4 : 17);
					break;
				case 7:
					num = ((((RoomSvrRoomInfo)(this)).IsReady == ((RoomSvrRoomInfo)(other)).IsReady) ? 16 : 12);
					break;
				case 1:
					return (byte)(0) != 0;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = (object.Equals(((RoomSvrRoomInfo)(this)).Guest, ((RoomSvrRoomInfo)(other)).Guest) ? 18 : 2);
					break;
				case 16:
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
				case 0:
					if (((RoomSvrRoomInfo)(this)).IsObserve)
					{
						num = 14;
						continue;
					}
					goto IL_00d2;
				case 16:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 14:
					num2 = ExprUtility.Xor((num2), (((RoomSvrRoomInfo)(this)).IsObserve.GetHashCode()));
					goto IL_00d2;
				case 5:
					num2 ^= ((RoomSvrRoomInfo)(this)).RoomId.GetHashCode();
					goto IL_0125;
				case 4:
					if (((RoomSvrRoomInfo)(this)).RoomType != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00a2;
				case 8:
					if (explosionPointInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_02a5;
				case 11:
					if (_unknownFields != null)
					{
						num = 16;
						continue;
					}
					break;
				case 13:
					if (((RoomSvrRoomInfo)(this)).LastActiveTs != 0L)
					{
						num = 17;
						continue;
					}
					goto IL_02b1;
				case 6:
					if (owner_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_0131;
				case 17:
					num2 ^= ((RoomSvrRoomInfo)(this)).LastActiveTs.GetHashCode();
					goto IL_02b1;
				case 9:
					num2 ^= ((RoomSvrRoomInfo)(this)).Owner.GetHashCode();
					goto IL_0131;
				case 2:
					num2 ^= ((RoomSvrRoomInfo)(this)).ExplosionPointInfo.GetHashCode();
					goto IL_02a5;
				case 15:
					if (((RoomSvrRoomInfo)(this)).IsReady)
					{
						num = 7;
						continue;
					}
					goto IL_0168;
				case 1:
					num2 ^= ((RoomSvrRoomInfo)(this)).RoomType.GetHashCode();
					goto IL_00a2;
				case 7:
					num2 = ExprUtility.Xor((num2), (((RoomSvrRoomInfo)(this)).IsReady.GetHashCode()));
					goto IL_0168;
				case 3:
					if (guest_ != null)
					{
						num = 12;
						continue;
					}
					goto IL_00ae;
				case 12:
					num2 ^= ((RoomSvrRoomInfo)(this)).Guest.GetHashCode();
					goto IL_00ae;
				default:
					{
						num2 = 1;
						if (((RoomSvrRoomInfo)(this)).RoomId != 0L)
						{
							num = 5;
							continue;
						}
						goto IL_0125;
					}
					IL_00d2:
					num = 15;
					continue;
					IL_00a2:
					num = 6;
					continue;
					IL_00ae:
					num = 13;
					continue;
					IL_0168:
					num = 11;
					continue;
					IL_0125:
					num = 4;
					continue;
					IL_0131:
					num = 3;
					continue;
					IL_02b1:
					num = 8;
					continue;
					IL_02a5:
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
						goto __obf_state_261_default;
			__obf_state_261_5:
				if (guest_ != null)
				{
					goto __obf_state_261_10;
				}
				goto IL_02fe;
			__obf_state_261_13:
				if (((RoomSvrRoomInfo)(this)).IsObserve)
				{
					goto __obf_state_261_17;
				}
				goto IL_019d;
			__obf_state_261_16:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_261_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((RoomSvrRoomInfo)(this)).ExplosionPointInfo));
				goto IL_0265;
			__obf_state_261_4:
				if (_unknownFields != null)
				{
					goto __obf_state_261_16;
				}
				return;
			__obf_state_261_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((RoomSvrRoomInfo)(this)).IsReady ? ((byte)1) : ((byte)0))) != 0);
				goto IL_029d;
			__obf_state_261_15:
				if (((RoomSvrRoomInfo)(this)).IsReady)
				{
					goto __obf_state_261_0;
				}
				goto IL_029d;
			__obf_state_261_12:
				if (((RoomSvrRoomInfo)(this)).RoomType != 0)
				{
					goto __obf_state_261_2;
				}
				goto IL_0334;
			__obf_state_261_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((RoomSvrRoomInfo)(this)).Owner));
				goto IL_015b;
			__obf_state_261_3:
				if (owner_ != null)
				{
					goto __obf_state_261_6;
				}
				goto IL_015b;
			__obf_state_261_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((RoomSvrRoomInfo)(this)).Guest));
				goto IL_02fe;
			__obf_state_261_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((RoomSvrRoomInfo)(this)).RoomId));
				goto IL_0059;
			__obf_state_261_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RoomSvrRoomInfo)(this)).RoomType));
				goto IL_0334;
			__obf_state_261_default:
				if (((RoomSvrRoomInfo)(this)).RoomId != 0L)
				{
					goto __obf_state_261_11;
				}
				goto IL_0059;
			__obf_state_261_14:
				if (explosionPointInfo_ != null)
				{
					goto __obf_state_261_9;
				}
				goto IL_0265;
			__obf_state_261_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((RoomSvrRoomInfo)(this)).LastActiveTs));
				goto IL_02f3;
			__obf_state_261_7:
				if (((RoomSvrRoomInfo)(this)).LastActiveTs != 0L)
				{
					goto __obf_state_261_1;
				}
				goto IL_02f3;
			__obf_state_261_17:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((RoomSvrRoomInfo)(this)).IsObserve ? ((byte)1) : ((byte)0))) != 0);
					goto IL_019d;
				}
			IL_02f3:
				goto __obf_state_261_14;
			IL_0265:
				goto __obf_state_261_13;
			IL_0059:
				goto __obf_state_261_12;
			IL_015b:
				goto __obf_state_261_5;
			IL_02fe:
				goto __obf_state_261_7;
			IL_0334:
				goto __obf_state_261_3;
			IL_019d:
				goto __obf_state_261_15;
			IL_029d:
				goto __obf_state_261_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((RoomSvrRoomInfo)(this)).RoomType));
					goto IL_0124;
				case 2:
					if (((RoomSvrRoomInfo)(this)).LastActiveTs != 0L)
					{
						num = 9;
						continue;
					}
					goto IL_0103;
				case 11:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 10:
					if (owner_ != null)
					{
						num = 17;
						continue;
					}
					goto IL_018b;
				case 4:
					if (((RoomSvrRoomInfo)(this)).RoomType != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0124;
				case 13:
					if (((RoomSvrRoomInfo)(this)).IsReady)
					{
						num = 7;
						continue;
					}
					goto IL_02f2;
				case 5:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeUInt64Size((((RoomSvrRoomInfo)(this)).RoomId))));
					goto IL_02fd;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((RoomSvrRoomInfo)(this)).Guest));
					goto IL_010e;
				case 16:
					if (((RoomSvrRoomInfo)(this)).IsObserve)
					{
						num = 0;
						continue;
					}
					goto IL_0260;
				case 17:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((RoomSvrRoomInfo)(this)).Owner));
					goto IL_018b;
				case 0:
					num2 += 2;
					goto IL_0260;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((RoomSvrRoomInfo)(this)).LastActiveTs));
					goto IL_0103;
				case 14:
					if (guest_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_010e;
				case 7:
					num2 += 2;
					goto IL_02f2;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((RoomSvrRoomInfo)(this)).RoomId != 0L)
					{
						num = 5;
						continue;
					}
					goto IL_02fd;
				case 15:
					if (explosionPointInfo_ != null)
					{
						num = 12;
						continue;
					}
					goto IL_0175;
				case 12:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((RoomSvrRoomInfo)(this)).ExplosionPointInfo))));
						goto IL_0175;
					}
					IL_018b:
					num = 14;
					continue;
					IL_0175:
					num = 16;
					continue;
					IL_0260:
					num = 13;
					continue;
					IL_010e:
					num = 2;
					continue;
					IL_02fd:
					num = 4;
					continue;
					IL_02f2:
					num = 1;
					continue;
					IL_0124:
					num = 10;
					continue;
					IL_0103:
					num = 15;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(RoomSvrRoomInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_262_default;
			__obf_state_262_2:
				((RoomSvrRoomInfo)(this)).IsObserve = ((((RoomSvrRoomInfo)(other)).IsObserve ? ((byte)1) : ((byte)0))) != 0;
				goto IL_013e;
			__obf_state_262_5:
				((RoomSvrRoleInfo)(((RoomSvrRoomInfo)(this)).Guest)).MergeFrom((RoomSvrRoleInfo)(((RoomSvrRoomInfo)(other)).Guest));
				goto IL_0290;
			__obf_state_262_0:
				((RoomSvrRoleInfo)(((RoomSvrRoomInfo)(this)).Owner)).MergeFrom((RoomSvrRoleInfo)(((RoomSvrRoomInfo)(other)).Owner));
				goto IL_02f8;
			__obf_state_262_8:
				if (explosionPointInfo_ == null)
				{
					goto __obf_state_262_4;
				}
				goto IL_025f;
			__obf_state_262_21:
				if (other.owner_ != null)
				{
					goto __obf_state_262_1;
				}
				goto IL_02f8;
			__obf_state_262_4:
				((RoomSvrRoomInfo)(this)).ExplosionPointInfo = (ZoneFightExplosionPointInfo)(new ZoneFightExplosionPointInfo());
				goto IL_025f;
			__obf_state_262_3:
				((RoomSvrRoomInfo)(this)).Guest = (RoomSvrRoleInfo)(new RoomSvrRoleInfo());
				goto IL_0217;
			__obf_state_262_22:
				if (((RoomSvrRoomInfo)(other)).IsReady)
				{
					goto __obf_state_262_11;
				}
				goto IL_0185;
			__obf_state_262_11:
				((RoomSvrRoomInfo)(this)).IsReady = ((((RoomSvrRoomInfo)(other)).IsReady ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0185;
			__obf_state_262_10:
				if (other.explosionPointInfo_ != null)
				{
					goto __obf_state_262_8;
				}
				goto IL_01d3;
			__obf_state_262_13:
				if (((RoomSvrRoomInfo)(other)).LastActiveTs != 0L)
				{
					goto __obf_state_262_19;
				}
				goto IL_01ad;
			__obf_state_262_17:
				if (other.guest_ != null)
				{
					goto __obf_state_262_16;
				}
				goto IL_0290;
			__obf_state_262_16:
				if (guest_ == null)
				{
					goto __obf_state_262_3;
				}
				goto IL_0217;
			__obf_state_262_7:
				((ZoneFightExplosionPointInfo)(((RoomSvrRoomInfo)(this)).ExplosionPointInfo)).MergeFrom((ZoneFightExplosionPointInfo)(((RoomSvrRoomInfo)(other)).ExplosionPointInfo));
				goto IL_01d3;
			__obf_state_262_18:
				((RoomSvrRoomInfo)(this)).RoomType = (((RoomSvrRoomInfo)(other)).RoomType);
				goto IL_016d;
			__obf_state_262_15:
				((RoomSvrRoomInfo)(this)).RoomId = (((RoomSvrRoomInfo)(other)).RoomId);
				goto IL_020c;
			__obf_state_262_12:
				if (((RoomSvrRoomInfo)(other)).RoomType != 0)
				{
					goto __obf_state_262_18;
				}
				goto IL_016d;
			__obf_state_262_14:
				((RoomSvrRoomInfo)(this)).Owner = (RoomSvrRoleInfo)(new RoomSvrRoleInfo());
				goto IL_01b8;
			__obf_state_262_default:
				if (((RoomSvrRoomInfo)(other)).RoomId != 0L)
				{
					goto __obf_state_262_15;
				}
				goto IL_020c;
			__obf_state_262_19:
				((RoomSvrRoomInfo)(this)).LastActiveTs = (((RoomSvrRoomInfo)(other)).LastActiveTs);
				goto IL_01ad;
			__obf_state_262_6:
				if (((RoomSvrRoomInfo)(other)).IsObserve)
				{
					goto __obf_state_262_2;
				}
				goto IL_013e;
			__obf_state_262_1:
				if (owner_ == null)
				{
					goto __obf_state_262_14;
				}
				goto IL_01b8;
			__obf_state_262_20:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01b8:
				goto __obf_state_262_0;
			IL_013e:
				goto __obf_state_262_22;
			IL_020c:
				goto __obf_state_262_12;
			IL_016d:
				goto __obf_state_262_21;
			IL_025f:
				goto __obf_state_262_7;
			IL_02f8:
				goto __obf_state_262_17;
			IL_01ad:
				goto __obf_state_262_10;
			IL_01d3:
				goto __obf_state_262_6;
			IL_0290:
				goto __obf_state_262_13;
			IL_0185:
				goto __obf_state_262_20;
			IL_0217:
				goto __obf_state_262_5;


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
				int num = 17;
				while (true)
				{
					switch (num)
					{
					case 19:
						((RoomSvrRoomInfo)(this)).Guest = (RoomSvrRoleInfo)(new RoomSvrRoleInfo());
						goto IL_0349;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((RoomSvrRoomInfo)(this)).ExplosionPointInfo));
						break;
					case 13:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((RoomSvrRoomInfo)(this)).Owner));
						break;
					case 20:
						if (num2 == (uint)(50))
						{
							num = 12;
							continue;
						}
						goto IL_0281;
					case 11:
						if (num2 != (uint)16)
						{
							goto IL_0281;
						}
						num = 0;
						continue;
					case 12:
						if (explosionPointInfo_ == null)
						{
							num = 18;
							continue;
						}
						goto IL_02b2;
					case 23:
						num = ((num2 != (uint)(26)) ? 24 : 22);
						continue;
					case 25:
						num = ((num2 != (uint)8) ? 11 : 16);
						continue;
					case 26:
						((RoomSvrRoomInfo)(this)).IsObserve = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 18:
						((RoomSvrRoomInfo)(this)).ExplosionPointInfo = (ZoneFightExplosionPointInfo)(new ZoneFightExplosionPointInfo());
						goto IL_02b2;
					case 9:
						num = ((num2 > (uint)16) ? 23 : 25);
						continue;
					case 14:
						((RoomSvrRoomInfo)(this)).IsReady = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 2:
						if (guest_ == null)
						{
							num = 19;
							continue;
						}
						goto IL_0349;
					case 15:
						num = ((num2 == (uint)56) ? 26 : 21);
						continue;
					case 21:
						if (num2 == (uint)64)
						{
							num = 14;
							continue;
						}
						goto IL_0281;
					case 8:
						((RoomSvrRoomInfo)(this)).LastActiveTs = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 3:
						num = ((num2 == (uint)(40)) ? 8 : 20);
						continue;
					case 0:
						((RoomSvrRoomInfo)(this)).RoomType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						((RoomSvrRoomInfo)(this)).RoomId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 24:
						if (num2 == (uint)34)
						{
							num = 2;
							continue;
						}
						goto IL_0281;
					case 5:
						num = ((num2 <= (uint)ExprUtility.Multiply((204414885), (71198922))) ? 3 : 15);
						continue;
					case 22:
						if (owner_ == null)
						{
							num = 7;
							continue;
						}
						goto IL_02bd;
					case 10:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((RoomSvrRoomInfo)(this)).Guest));
						break;
					default:
						num = ((num2 > (uint)34) ? 5 : 9);
						continue;
					case 17:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						{
							((RoomSvrRoomInfo)(this)).Owner = (RoomSvrRoleInfo)(new RoomSvrRoleInfo());
							goto IL_02bd;
						}
						IL_02bd:
						num = 13;
						continue;
						IL_0281:
						num = 6;
						continue;
						IL_0349:
						num = 10;
						continue;
						IL_02b2:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
