namespace Vcm.Protocol
{
	public sealed class RoomSvrHistoryInfo : IMessage<RoomSvrHistoryInfo>, IMessage, IEquatable<RoomSvrHistoryInfo>, IDeepCloneable<RoomSvrHistoryInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<RoomSvrHistoryInfo> _parser = new MessageParser<RoomSvrHistoryInfo>(() => new RoomSvrHistoryInfo());

		private UnknownFieldSet _unknownFields;

		private int _hasBits0;

		public const int BeginTsFieldNumber = 1;

		private long beginTs_;

		public const int IsOwnerWinFieldNumber = 2;

		private bool isOwnerWin_;

		public const int OwnerIpIdListFieldNumber = 3;

		private static readonly FieldCodec<int> _repeated_ownerIpIdList_codec = FieldCodec.ForInt32(((uint)(26)));

		private readonly RepeatedField<int> ownerIpIdList_;

		public const int GuestIpIdListFieldNumber = 4;

		private static readonly FieldCodec<int> _repeated_guestIpIdList_codec = FieldCodec.ForInt32(((uint)34));

		private readonly RepeatedField<int> guestIpIdList_;

		public const int BattleTimeMsFieldNumber = 11;

		private int battleTimeMs_;

		public const int OwnerFieldNumber = 12;

		private FightPlayer owner_;

		public const int GuestFieldNumber = 13;

		private FightPlayer guest_;

		public const int ExplosionPointInfoFieldNumber = 14;

		private ZoneFightExplosionPointInfo explosionPointInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<RoomSvrHistoryInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[134];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => RoomSvrHistoryInfo.Descriptor;

		[DebuggerNonUserCode]
		public long BeginTs
		{
			get
			{
				return beginTs_;
			}
			set
			{
				beginTs_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsOwnerWin
		{
			get
			{
				return isOwnerWin_;
			}
			set
			{
				isOwnerWin_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> OwnerIpIdList => ownerIpIdList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> GuestIpIdList => guestIpIdList_;

		[DebuggerNonUserCode]
		public int BattleTimeMs
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return battleTimeMs_;
					case 0:
						return ExprUtility.Multiply((-1691519837), (0));
					}
					num = ((ExprUtility.And((_hasBits0), (1)) == 0) ? 0 : 1);
				}
			}
			set
			{
				_hasBits0 |= ExprUtility.Xor((-2097817526), (-2097817525));
				battleTimeMs_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasBattleTimeMs => (uint)(_hasBits0 & (1)) > (uint)(0);

		[DebuggerNonUserCode]
		public FightPlayer Owner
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
		public FightPlayer Guest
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
		public RoomSvrHistoryInfo()
		{
			ownerIpIdList_ = new RepeatedField<int>();
			guestIpIdList_ = new RepeatedField<int>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public RoomSvrHistoryInfo(RoomSvrHistoryInfo other)
		{
			int num = 4;
			RoomSvrHistoryInfo roomSvrHistoryInfo6 = default;
			object obj4 = default;
			RoomSvrHistoryInfo roomSvrHistoryInfo9 = default;
			RoomSvrHistoryInfo roomSvrHistoryInfo5 = default;
			RoomSvrHistoryInfo roomSvrHistoryInfo3 = default;
			RoomSvrHistoryInfo roomSvrHistoryInfo4 = default;
			object obj3 = default;
			RoomSvrHistoryInfo roomSvrHistoryInfo = default;
			object obj = default;
			while (true)
			{
				RoomSvrHistoryInfo roomSvrHistoryInfo7;
				object obj5;
				RoomSvrHistoryInfo roomSvrHistoryInfo2;
				object obj2;
				RoomSvrHistoryInfo roomSvrHistoryInfo8;
				object obj6;
				switch (num)
				{
				case 0:
					roomSvrHistoryInfo6.owner_ = (FightPlayer)obj4;
					if (other.guest_ == null)
					{
						roomSvrHistoryInfo9 = this;
						num = 1;
					}
					else
					{
						roomSvrHistoryInfo9 = this;
						num = 5;
					}
					continue;
				case 2:
					roomSvrHistoryInfo7 = roomSvrHistoryInfo5;
					obj5 = ((ZoneFightExplosionPointInfo)(other.explosionPointInfo_)).Clone();
					goto IL_0191;
				case 8:
					roomSvrHistoryInfo2 = roomSvrHistoryInfo3;
					obj2 = ((FightPlayer)(other.owner_)).Clone();
					goto IL_0141;
				case 1:
					roomSvrHistoryInfo8 = roomSvrHistoryInfo9;
					obj6 = null;
					goto IL_0168;
				case 6:
					roomSvrHistoryInfo7 = roomSvrHistoryInfo5;
					obj5 = null;
					goto IL_0191;
				case 5:
					roomSvrHistoryInfo8 = roomSvrHistoryInfo9;
					obj6 = ((FightPlayer)(other.guest_)).Clone();
					goto IL_0168;
				case 7:
					roomSvrHistoryInfo4.guest_ = (FightPlayer)obj3;
					if (other.explosionPointInfo_ == null)
					{
						roomSvrHistoryInfo5 = this;
						num = 6;
					}
					else
					{
						roomSvrHistoryInfo5 = this;
						num = 2;
					}
					continue;
				case 9:
					roomSvrHistoryInfo2 = roomSvrHistoryInfo3;
					obj2 = null;
					goto IL_0141;
				case 3:
					{
						roomSvrHistoryInfo.explosionPointInfo_ = (ZoneFightExplosionPointInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0141:
					obj4 = obj2;
					roomSvrHistoryInfo6 = roomSvrHistoryInfo2;
					num = 0;
					continue;
					IL_0168:
					obj3 = obj6;
					roomSvrHistoryInfo4 = roomSvrHistoryInfo8;
					num = 7;
					continue;
					IL_0191:
					obj = obj5;
					roomSvrHistoryInfo = roomSvrHistoryInfo7;
					num = 3;
					continue;
				}
				this..ctor();
				_hasBits0 = other._hasBits0;
				beginTs_ = other.beginTs_;
				isOwnerWin_ = other.isOwnerWin_;
				ownerIpIdList_ = ((RepeatedField<int>)(other.ownerIpIdList_)).Clone();
				guestIpIdList_ = ((RepeatedField<int>)(other.guestIpIdList_)).Clone();
				battleTimeMs_ = other.battleTimeMs_;
				if (other.owner_ == null)
				{
					roomSvrHistoryInfo3 = this;
					num = 9;
				}
				else
				{
					roomSvrHistoryInfo3 = this;
					num = 8;
				}
			}
		}

		[DebuggerNonUserCode]
		public RoomSvrHistoryInfo Clone()
		{
			return new RoomSvrHistoryInfo(this);
		}

		[DebuggerNonUserCode]
		public void ClearBattleTimeMs()
		{
			_hasBits0 &= ExprUtility.Multiply((-996003215), (1729716958));
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((RoomSvrHistoryInfo)(this)).Equals((RoomSvrHistoryInfo)(other as RoomSvrHistoryInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(RoomSvrHistoryInfo other)
		{
			int num = ((other != null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((RoomSvrHistoryInfo)(this)).IsOwnerWin == ((RoomSvrHistoryInfo)(other)).IsOwnerWin) ? 9 : 12);
					break;
				case 16:
					num = (object.Equals(((RoomSvrHistoryInfo)(this)).ExplosionPointInfo, ((RoomSvrHistoryInfo)(other)).ExplosionPointInfo) ? 14 : 15);
					break;
				case 17:
					return (byte)(0) != 0;
				case 9:
					num = (((RepeatedField<int>)(ownerIpIdList_)).Equals((RepeatedField<int>)(other.ownerIpIdList_)) ? 13 : 1);
					break;
				case 18:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((!object.Equals(((RoomSvrHistoryInfo)(this)).Guest, ((RoomSvrHistoryInfo)(other)).Guest)) ? 11 : 16);
					break;
				case 10:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 8:
					num = ((((RoomSvrHistoryInfo)(this)).BeginTs != ((RoomSvrHistoryInfo)(other)).BeginTs) ? 17 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 19:
					num = ((((RoomSvrHistoryInfo)(this)).BattleTimeMs == ((RoomSvrHistoryInfo)(other)).BattleTimeMs) ? 3 : 18);
					break;
				case 3:
					num = ((!object.Equals(((RoomSvrHistoryInfo)(this)).Owner, ((RoomSvrHistoryInfo)(other)).Owner)) ? 4 : 7);
					break;
				case 12:
					return (byte)(0) != 0;
				case 15:
					return (byte)(0) != 0;
				case 13:
					num = (((RepeatedField<int>)(guestIpIdList_)).Equals((RepeatedField<int>)(other.guestIpIdList_)) ? 19 : 6);
					break;
				case 5:
					num = ((other == this) ? 10 : 8);
					break;
				case 1:
					return (byte)(0) != 0;
				case 14:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 13;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 ^= ((RoomSvrHistoryInfo)(this)).BattleTimeMs.GetHashCode();
					goto IL_009e;
				case 6:
					num2 ^= ownerIpIdList_.GetHashCode();
					num2 ^= guestIpIdList_.GetHashCode();
					if (((RoomSvrHistoryInfo)(this)).HasBattleTimeMs)
					{
						num = 2;
						continue;
					}
					goto IL_009e;
				case 7:
					if (owner_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_010c;
				case 1:
					num2 ^= ((RoomSvrHistoryInfo)(this)).IsOwnerWin.GetHashCode();
					goto IL_01b7;
				case 3:
					if (guest_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_01cf;
				case 0:
					if (((RoomSvrHistoryInfo)(this)).IsOwnerWin)
					{
						num = 1;
						continue;
					}
					goto IL_01b7;
				case 9:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 5:
					num2 ^= ((RoomSvrHistoryInfo)(this)).Owner.GetHashCode();
					goto IL_010c;
				case 8:
					num2 ^= ((RoomSvrHistoryInfo)(this)).Guest.GetHashCode();
					goto IL_01cf;
				case 12:
					num2 ^= ((RoomSvrHistoryInfo)(this)).ExplosionPointInfo.GetHashCode();
					goto IL_01ab;
				case 10:
					num2 ^= ((RoomSvrHistoryInfo)(this)).BeginTs.GetHashCode();
					goto IL_01fe;
				case 11:
					if (explosionPointInfo_ != null)
					{
						num = 12;
						continue;
					}
					goto IL_01ab;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((RoomSvrHistoryInfo)(this)).BeginTs != 0L)
						{
							num = 10;
							continue;
						}
						goto IL_01fe;
					}
					IL_01fe:
					num = 0;
					continue;
					IL_01ab:
					num = 9;
					continue;
					IL_010c:
					num = 3;
					continue;
					IL_009e:
					num = 7;
					continue;
					IL_01cf:
					num = 11;
					continue;
					IL_01b7:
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
						goto __obf_state_259_default;
			__obf_state_259_default:
				if (((RoomSvrHistoryInfo)(this)).BeginTs != 0L)
				{
					goto __obf_state_259_6;
				}
				goto IL_010a;
			__obf_state_259_5:
				if (((RoomSvrHistoryInfo)(this)).IsOwnerWin)
				{
					goto __obf_state_259_12;
				}
				goto IL_01ce;
			__obf_state_259_2:
				if (_unknownFields != null)
				{
					goto __obf_state_259_0;
				}
				return;
			__obf_state_259_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((RoomSvrHistoryInfo)(this)).Owner));
				goto IL_0070;
			__obf_state_259_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1108619749), (-1108619635)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((RoomSvrHistoryInfo)(this)).ExplosionPointInfo));
				goto IL_01c3;
			__obf_state_259_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)106)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((RoomSvrHistoryInfo)(this)).Guest));
				goto IL_0148;
			__obf_state_259_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_259_7:
				if (owner_ != null)
				{
					goto __obf_state_259_3;
				}
				goto IL_0070;
			__obf_state_259_11:
				if (explosionPointInfo_ != null)
				{
					goto __obf_state_259_1;
				}
				goto IL_01c3;
			__obf_state_259_8:
				if (guest_ != null)
				{
					goto __obf_state_259_9;
				}
				goto IL_0148;
			__obf_state_259_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((RoomSvrHistoryInfo)(this)).IsOwnerWin ? ((byte)1) : ((byte)0))) != 0);
				goto IL_01ce;
			__obf_state_259_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((RoomSvrHistoryInfo)(this)).BeginTs));
				goto IL_010a;
			__obf_state_259_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RoomSvrHistoryInfo)(this)).BattleTimeMs));
				goto IL_0204;
			__obf_state_259_13:
				{
					((RepeatedField<int>)(ownerIpIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_ownerIpIdList_codec));
					((RepeatedField<int>)(guestIpIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_guestIpIdList_codec));
					if (((RoomSvrHistoryInfo)(this)).HasBattleTimeMs)
					{
						goto __obf_state_259_10;
					}
					goto IL_0204;
				}
			IL_0204:
				goto __obf_state_259_7;
			IL_010a:
				goto __obf_state_259_5;
			IL_01ce:
				goto __obf_state_259_13;
			IL_0148:
				goto __obf_state_259_11;
			IL_01c3:
				goto __obf_state_259_2;
			IL_0070:
				goto __obf_state_259_8;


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
					if (guest_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_01ae;
				default:
					num2 = 0;
					if (((RoomSvrHistoryInfo)(this)).BeginTs != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_0198;
				case 7:
					if (((RoomSvrHistoryInfo)(this)).IsOwnerWin)
					{
						num = 12;
						continue;
					}
					goto IL_018d;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((RoomSvrHistoryInfo)(this)).Guest))));
					goto IL_01ae;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((RoomSvrHistoryInfo)(this)).BattleTimeMs));
					goto IL_0153;
				case 8:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((RoomSvrHistoryInfo)(this)).ExplosionPointInfo))));
					goto IL_008a;
				case 11:
					if (owner_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_0077;
				case 10:
					if (explosionPointInfo_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_008a;
				case 12:
					num2 += 2;
					goto IL_018d;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((RoomSvrHistoryInfo)(this)).BeginTs));
					goto IL_0198;
				case 13:
					num2 += ((RepeatedField<int>)(ownerIpIdList_)).CalculateSize((FieldCodec<int>)(_repeated_ownerIpIdList_codec));
					num2 += ((RepeatedField<int>)(guestIpIdList_)).CalculateSize((FieldCodec<int>)(_repeated_guestIpIdList_codec));
					if (((RoomSvrHistoryInfo)(this)).HasBattleTimeMs)
					{
						num = 6;
						continue;
					}
					goto IL_0153;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 9:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((RoomSvrHistoryInfo)(this)).Owner))));
					goto IL_0077;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_018d:
					num = 13;
					continue;
					IL_01ae:
					num = 10;
					continue;
					IL_0198:
					num = 7;
					continue;
					IL_0077:
					num = 0;
					continue;
					IL_008a:
					num = 1;
					continue;
					IL_0153:
					num = 11;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(RoomSvrHistoryInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_260_default;
			__obf_state_260_11:
				if (((RoomSvrHistoryInfo)(other)).IsOwnerWin)
				{
					goto __obf_state_260_18;
				}
				goto IL_026a;
			__obf_state_260_17:
				if (other.explosionPointInfo_ != null)
				{
					goto __obf_state_260_2;
				}
				goto IL_0115;
			__obf_state_260_9:
				((FightPlayer)(((RoomSvrHistoryInfo)(this)).Guest)).MergeFrom((FightPlayer)(((RoomSvrHistoryInfo)(other)).Guest));
				goto IL_017e;
			__obf_state_260_18:
				((RoomSvrHistoryInfo)(this)).IsOwnerWin = ((((RoomSvrHistoryInfo)(other)).IsOwnerWin ? ((byte)1) : ((byte)0))) != 0;
				goto IL_026a;
			__obf_state_260_14:
				((RoomSvrHistoryInfo)(this)).ExplosionPointInfo = (ZoneFightExplosionPointInfo)(new ZoneFightExplosionPointInfo());
				goto IL_0087;
			__obf_state_260_0:
				((RoomSvrHistoryInfo)(this)).BattleTimeMs = (((RoomSvrHistoryInfo)(other)).BattleTimeMs);
				goto IL_021d;
			__obf_state_260_1:
				((RoomSvrHistoryInfo)(this)).Owner = (FightPlayer)(new FightPlayer());
				goto IL_02d9;
			__obf_state_260_10:
				if (other.guest_ != null)
				{
					goto __obf_state_260_8;
				}
				goto IL_017e;
			__obf_state_260_8:
				if (guest_ == null)
				{
					goto __obf_state_260_4;
				}
				goto IL_00f5;
			__obf_state_260_13:
				((ZoneFightExplosionPointInfo)(((RoomSvrHistoryInfo)(this)).ExplosionPointInfo)).MergeFrom((ZoneFightExplosionPointInfo)(((RoomSvrHistoryInfo)(other)).ExplosionPointInfo));
				goto IL_0115;
			__obf_state_260_5:
				((FightPlayer)(((RoomSvrHistoryInfo)(this)).Owner)).MergeFrom((FightPlayer)(((RoomSvrHistoryInfo)(other)).Owner));
				goto IL_007f;
			__obf_state_260_12:
				((RoomSvrHistoryInfo)(this)).BeginTs = (((RoomSvrHistoryInfo)(other)).BeginTs);
				goto IL_0206;
			__obf_state_260_2:
				if (explosionPointInfo_ == null)
				{
					goto __obf_state_260_14;
				}
				goto IL_0087;
			__obf_state_260_default:
				if (((RoomSvrHistoryInfo)(other)).BeginTs != 0L)
				{
					goto __obf_state_260_12;
				}
				goto IL_0206;
			__obf_state_260_4:
				((RoomSvrHistoryInfo)(this)).Guest = (FightPlayer)(new FightPlayer());
				goto IL_00f5;
			__obf_state_260_7:
				((RepeatedField<int>)(ownerIpIdList_)).Add((IEnumerable<int>)(other.ownerIpIdList_));
				((RepeatedField<int>)(guestIpIdList_)).Add((IEnumerable<int>)(other.guestIpIdList_));
				if (((RoomSvrHistoryInfo)(other)).HasBattleTimeMs)
				{
					goto __obf_state_260_0;
				}
				goto IL_021d;
			__obf_state_260_3:
				if (other.owner_ != null)
				{
					goto __obf_state_260_15;
				}
				goto IL_007f;
			__obf_state_260_15:
				if (owner_ == null)
				{
					goto __obf_state_260_1;
				}
				goto IL_02d9;
			__obf_state_260_16:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_017e:
				goto __obf_state_260_17;
			IL_026a:
				goto __obf_state_260_7;
			IL_0206:
				goto __obf_state_260_11;
			IL_007f:
				goto __obf_state_260_10;
			IL_0115:
				goto __obf_state_260_16;
			IL_00f5:
				goto __obf_state_260_9;
			IL_02d9:
				goto __obf_state_260_5;
			IL_021d:
				goto __obf_state_260_3;
			IL_0087:
				goto __obf_state_260_13;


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
					case 28:
						if (guest_ == null)
						{
							num = 13;
							continue;
						}
						goto IL_03e8;
					case 14:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((RoomSvrHistoryInfo)(this)).Guest));
						break;
					case 3:
						if (num2 != (uint)16)
						{
							goto IL_0409;
						}
						num = 9;
						continue;
					case 21:
						if (num2 == (uint)(114))
						{
							num = 2;
							continue;
						}
						goto IL_0409;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 12;
						continue;
					case 11:
						((RoomSvrHistoryInfo)(this)).BattleTimeMs = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((RoomSvrHistoryInfo)(this)).ExplosionPointInfo));
						break;
					case 18:
						num = ((num2 != (uint)8) ? 3 : 17);
						continue;
					case 13:
						((RoomSvrHistoryInfo)(this)).Guest = (FightPlayer)(new FightPlayer());
						goto IL_03e8;
					case 15:
						if (num2 == (uint)32)
						{
							goto IL_0131;
						}
						goto IL_0409;
					case 16:
						if (owner_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_0126;
					case 8:
						num = ((num2 != (uint)98) ? 0 : 16);
						continue;
					case 27:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 20:
						num = ((num2 <= (uint)ExprUtility.Add((-1630708005), (1630708093))) ? 23 : 8);
						continue;
					case 6:
						((RoomSvrHistoryInfo)(this)).Owner = (FightPlayer)(new FightPlayer());
						goto IL_0126;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((RoomSvrHistoryInfo)(this)).Owner));
						break;
					case 24:
						if (num2 != (uint)(24))
						{
							num = 10;
							continue;
						}
						goto IL_01f3;
					case 23:
						if (num2 != (uint)34)
						{
							num = 25;
							continue;
						}
						goto IL_0131;
					case 9:
						((RoomSvrHistoryInfo)(this)).IsOwnerWin = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 1:
						((RepeatedField<int>)(ownerIpIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_ownerIpIdList_codec));
						break;
					default:
						num = ((num2 > (uint)32) ? 20 : 19);
						continue;
					case 17:
						((RoomSvrHistoryInfo)(this)).BeginTs = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 19:
						num = ((num2 <= (uint)16) ? 18 : 24);
						continue;
					case 26:
						((RepeatedField<int>)(guestIpIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_guestIpIdList_codec));
						break;
					case 2:
						if (explosionPointInfo_ == null)
						{
							num = 22;
							continue;
						}
						goto IL_00cb;
					case 22:
						((RoomSvrHistoryInfo)(this)).ExplosionPointInfo = (ZoneFightExplosionPointInfo)(new ZoneFightExplosionPointInfo());
						goto IL_00cb;
					case 25:
						if (num2 == (uint)(88))
						{
							num = 11;
							continue;
						}
						goto IL_0409;
					case 10:
						if (num2 != (uint)ExprUtility.Add((2138361805), (-2138361779)))
						{
							num = 15;
							continue;
						}
						goto IL_01f3;
					case 0:
						{
							num = ((num2 != (uint)106) ? 21 : 28);
							continue;
						}
						IL_0126:
						num = 5;
						continue;
						IL_0131:
						num = 26;
						continue;
						IL_00cb:
						num = 7;
						continue;
						IL_0409:
						num = 27;
						continue;
						IL_03e8:
						num = 14;
						continue;
						IL_01f3:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
