namespace Vcm.Protocol
{
	public sealed class ZoneCultivateNotifyCharacterInfoDetailInfo : IMessage<ZoneCultivateNotifyCharacterInfoDetailInfo>, IMessage, IEquatable<ZoneCultivateNotifyCharacterInfoDetailInfo>, IDeepCloneable<ZoneCultivateNotifyCharacterInfoDetailInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateNotifyCharacterInfoDetailInfo> _parser = new MessageParser<ZoneCultivateNotifyCharacterInfoDetailInfo>(() => new ZoneCultivateNotifyCharacterInfoDetailInfo());

		private UnknownFieldSet _unknownFields;

		private int _hasBits0;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		public const int PosFieldNumber = 2;

		private int pos_;

		public const int IsLeaderFieldNumber = 3;

		private int isLeader_;

		public const int FormInTeamFieldNumber = 4;

		private int formInTeam_;

		public const int PressureFieldNumber = 5;

		private int pressure_;

		public const int LikeToOwnerFieldNumber = 6;

		private int likeToOwner_;

		public const int IsHostFieldNumber = 7;

		private int isHost_;

		public const int LiveIdFieldNumber = 8;

		private int liveId_;

		public const int TrainIdFieldNumber = 9;

		private int trainId_;

		public const int RestIdFieldNumber = 10;

		private int restId_;

		public const int HasStatusFieldNumber = 11;

		private bool hasStatus_;

		public const int StatusListFieldNumber = 12;

		private static readonly FieldCodec<ZoneCultivateCharacterStatusInfo> _repeated_statusList_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<ZoneCultivateCharacterStatusInfo>)(ZoneCultivateCharacterStatusInfo.Parser));

		private readonly RepeatedField<ZoneCultivateCharacterStatusInfo> statusList_ = new RepeatedField<ZoneCultivateCharacterStatusInfo>();

		public const int HasAttrFieldNumber = 13;

		private bool hasAttr_;

		public const int AttrListFieldNumber = 14;

		private static readonly FieldCodec<IntKV> _repeated_attrList_codec = FieldCodec.ForMessage(((uint)(114)), (MessageParser<IntKV>)(IntKV.Parser));

		private readonly RepeatedField<IntKV> attrList_ = new RepeatedField<IntKV>();

		public const int HasSpecialFieldNumber = 15;

		private bool hasSpecial_;

		public const int SpecialListFieldNumber = 16;

		private static readonly FieldCodec<IntKV> _repeated_specialList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Multiply((-846042475), (-2037088262))), (MessageParser<IntKV>)(IntKV.Parser));

		private readonly RepeatedField<IntKV> specialList_ = new RepeatedField<IntKV>();

		public const int HasLikeToCharacterFieldNumber = 17;

		private bool hasLikeToCharacter_;

		public const int LikeToCharacterFieldNumber = 18;

		private static readonly FieldCodec<ZoneCultivateCharacterLikeInfo> _repeated_likeToCharacter_codec = FieldCodec.ForMessage(((uint)(146)), (MessageParser<ZoneCultivateCharacterLikeInfo>)(ZoneCultivateCharacterLikeInfo.Parser));

		private readonly RepeatedField<ZoneCultivateCharacterLikeInfo> likeToCharacter_ = new RepeatedField<ZoneCultivateCharacterLikeInfo>();

		public const int HasScheduleLockStateFieldNumber = 19;

		private bool hasScheduleLockState_;

		public const int ScheduleLockStateListFieldNumber = 20;

		private static readonly FieldCodec<ZoneCultivateScheduleLockStateInfo> _repeated_scheduleLockStateList_codec = FieldCodec.ForMessage(((uint)162), (MessageParser<ZoneCultivateScheduleLockStateInfo>)(ZoneCultivateScheduleLockStateInfo.Parser));

		private readonly RepeatedField<ZoneCultivateScheduleLockStateInfo> scheduleLockStateList_ = new RepeatedField<ZoneCultivateScheduleLockStateInfo>();

		public const int LogicLevelFieldNumber = 21;

		private int logicLevel_;

		public const int ScheduleTypeFieldNumber = 22;

		private int scheduleType_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateNotifyCharacterInfoDetailInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[69];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateNotifyCharacterInfoDetailInfo.Descriptor;

		[DebuggerNonUserCode]
		public int IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Pos
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return pos_;
					case 2:
						return 0;
					}
					num = ((ExprUtility.And((_hasBits0), (1)) == 0) ? 2 : 0);
				}
			}
			set
			{
				_hasBits0 |= ExprUtility.Xor((-2097817526), (-2097817525));
				pos_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasPos => (uint)ExprUtility.And((_hasBits0), (1)) > (uint)ExprUtility.Multiply((-1691519837), (0));

		[DebuggerNonUserCode]
		public int IsLeader
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return isLeader_;
					case 2:
						return ExprUtility.Multiply((-1691519837), (0));
					}
					num = (((_hasBits0 & 2) == 0) ? 2 : 1);
				}
			}
			set
			{
				_hasBits0 |= 2;
				isLeader_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasIsLeader => (uint)(_hasBits0 & 2) > (uint)(0);

		[DebuggerNonUserCode]
		public int FormInTeam
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return formInTeam_;
					case 0:
						return ExprUtility.Multiply((-1691519837), (0));
					}
					num = ((ExprUtility.And((_hasBits0), (4)) == 0) ? 0 : 2);
				}
			}
			set
			{
				_hasBits0 |= 4;
				formInTeam_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasFormInTeam => (uint)ExprUtility.And((_hasBits0), (4)) > (uint)(0);

		[DebuggerNonUserCode]
		public int Pressure
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return pressure_;
					case 0:
						return 0;
					}
					num = ((ExprUtility.And((_hasBits0), (8)) == 0) ? 0 : 1);
				}
			}
			set
			{
				_hasBits0 = ExprUtility.Or((_hasBits0), (8));
				pressure_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasPressure => (uint)(_hasBits0 & 8) > (uint)(0);

		[DebuggerNonUserCode]
		public int LikeToOwner
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return likeToOwner_;
					case 1:
						return 0;
					}
					num = (((_hasBits0 & 16) == 0) ? 1 : 2);
				}
			}
			set
			{
				_hasBits0 |= 16;
				likeToOwner_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasLikeToOwner => (uint)(_hasBits0 & 16) > (uint)(0);

		[DebuggerNonUserCode]
		public int IsHost
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return isHost_;
					case 2:
						return ExprUtility.Multiply((-1691519837), (0));
					}
					num = (((_hasBits0 & 32) == 0) ? 2 : 0);
				}
			}
			set
			{
				_hasBits0 |= 32;
				isHost_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasIsHost => (uint)(_hasBits0 & 32) > (uint)(0);

		[DebuggerNonUserCode]
		public int LiveId
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return liveId_;
					case 1:
						return 0;
					}
					num = (((_hasBits0 & 64) == 0) ? 1 : 2);
				}
			}
			set
			{
				_hasBits0 |= 64;
				liveId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasLiveId => (uint)(_hasBits0 & 64) > (uint)ExprUtility.Multiply((-1691519837), (0));

		[DebuggerNonUserCode]
		public int TrainId
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return trainId_;
					case 2:
						return 0;
					}
					num = (((_hasBits0 & (128)) == 0) ? 2 : 1);
				}
			}
			set
			{
				_hasBits0 |= 128;
				trainId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasTrainId => (uint)(_hasBits0 & (128)) > (uint)(0);

		[DebuggerNonUserCode]
		public int RestId
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return restId_;
					case 1:
						return ExprUtility.Multiply((-1691519837), (0));
					}
					num = ((ExprUtility.And((_hasBits0), (256)) != 0) ? 2 : 1);
				}
			}
			set
			{
				_hasBits0 |= 256;
				restId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasRestId => (uint)(_hasBits0 & (256)) > (uint)ExprUtility.Multiply((-1691519837), (0));

		[DebuggerNonUserCode]
		public bool HasStatus
		{
			get
			{
				return hasStatus_;
			}
			set
			{
				hasStatus_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateCharacterStatusInfo> StatusList => statusList_;

		[DebuggerNonUserCode]
		public bool HasAttr
		{
			get
			{
				return hasAttr_;
			}
			set
			{
				hasAttr_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<IntKV> AttrList => attrList_;

		[DebuggerNonUserCode]
		public bool HasSpecial
		{
			get
			{
				return hasSpecial_;
			}
			set
			{
				hasSpecial_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<IntKV> SpecialList => specialList_;

		[DebuggerNonUserCode]
		public bool HasLikeToCharacter
		{
			get
			{
				return hasLikeToCharacter_;
			}
			set
			{
				hasLikeToCharacter_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateCharacterLikeInfo> LikeToCharacter => likeToCharacter_;

		[DebuggerNonUserCode]
		public bool HasScheduleLockState
		{
			get
			{
				return hasScheduleLockState_;
			}
			set
			{
				hasScheduleLockState_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateScheduleLockStateInfo> ScheduleLockStateList => scheduleLockStateList_;

		[DebuggerNonUserCode]
		public int LogicLevel
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return logicLevel_;
					case 2:
						return ExprUtility.Multiply((-1691519837), (0));
					}
					num = ((ExprUtility.And((_hasBits0), (512)) == 0) ? 2 : 0);
				}
			}
			set
			{
				_hasBits0 = ExprUtility.Or((_hasBits0), (512));
				logicLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasLogicLevel => (uint)ExprUtility.And((_hasBits0), (512)) > (uint)(0);

		[DebuggerNonUserCode]
		public int ScheduleType
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return scheduleType_;
					case 1:
						return 0;
					}
					num = (((_hasBits0 & (1024)) != 0) ? 2 : 1);
				}
			}
			set
			{
				_hasBits0 |= 1024;
				scheduleType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasScheduleType => (uint)ExprUtility.And((_hasBits0), (1024)) > (uint)(0);

		[DebuggerNonUserCode]
		public ZoneCultivateNotifyCharacterInfoDetailInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNotifyCharacterInfoDetailInfo(ZoneCultivateNotifyCharacterInfoDetailInfo other)
			: this()
		{
			_hasBits0 = other._hasBits0;
			ipId_ = other.ipId_;
			pos_ = other.pos_;
			isLeader_ = other.isLeader_;
			formInTeam_ = other.formInTeam_;
			pressure_ = other.pressure_;
			likeToOwner_ = other.likeToOwner_;
			isHost_ = other.isHost_;
			liveId_ = other.liveId_;
			trainId_ = other.trainId_;
			restId_ = other.restId_;
			hasStatus_ = other.hasStatus_;
			statusList_ = ((RepeatedField<ZoneCultivateCharacterStatusInfo>)(other.statusList_)).Clone();
			hasAttr_ = other.hasAttr_;
			attrList_ = ((RepeatedField<IntKV>)(other.attrList_)).Clone();
			hasSpecial_ = other.hasSpecial_;
			specialList_ = ((RepeatedField<IntKV>)(other.specialList_)).Clone();
			hasLikeToCharacter_ = other.hasLikeToCharacter_;
			likeToCharacter_ = ((RepeatedField<ZoneCultivateCharacterLikeInfo>)(other.likeToCharacter_)).Clone();
			hasScheduleLockState_ = other.hasScheduleLockState_;
			scheduleLockStateList_ = ((RepeatedField<ZoneCultivateScheduleLockStateInfo>)(other.scheduleLockStateList_)).Clone();
			logicLevel_ = other.logicLevel_;
			scheduleType_ = other.scheduleType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNotifyCharacterInfoDetailInfo Clone()
		{
			return new ZoneCultivateNotifyCharacterInfoDetailInfo(this);
		}

		[DebuggerNonUserCode]
		public void ClearPos()
		{
			_hasBits0 &= -2;
		}

		[DebuggerNonUserCode]
		public void ClearIsLeader()
		{
			_hasBits0 = ExprUtility.And((_hasBits0), (-3));
		}

		[DebuggerNonUserCode]
		public void ClearFormInTeam()
		{
			_hasBits0 &= 0xF4B0474 ^ -256574577;
		}

		[DebuggerNonUserCode]
		public void ClearPressure()
		{
			_hasBits0 &= -1440105776 ^ 0x55D64527;
		}

		[DebuggerNonUserCode]
		public void ClearLikeToOwner()
		{
			_hasBits0 = ExprUtility.And((_hasBits0), (-17));
		}

		[DebuggerNonUserCode]
		public void ClearIsHost()
		{
			_hasBits0 = ExprUtility.And((_hasBits0), (-33));
		}

		[DebuggerNonUserCode]
		public void ClearLiveId()
		{
			_hasBits0 &= -65;
		}

		[DebuggerNonUserCode]
		public void ClearTrainId()
		{
			_hasBits0 &= -129;
		}

		[DebuggerNonUserCode]
		public void ClearRestId()
		{
			_hasBits0 &= ExprUtility.Add((734428696), (-734428953));
		}

		[DebuggerNonUserCode]
		public void ClearLogicLevel()
		{
			_hasBits0 = ExprUtility.And((_hasBits0), (-513));
		}

		[DebuggerNonUserCode]
		public void ClearScheduleType()
		{
			_hasBits0 &= -1025;
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).Equals((ZoneCultivateNotifyCharacterInfoDetailInfo)(other as ZoneCultivateNotifyCharacterInfoDetailInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateNotifyCharacterInfoDetailInfo other)
		{
			int num = ((other != null) ? 0 : 8);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).IpId != ((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).IpId) ? 42 : 18);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					return (byte)(0) != 0;
				case 2:
					num = ((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).FormInTeam == ((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).FormInTeam) ? 28 : 31);
					break;
				case 45:
					return (byte)(0) != 0;
				case 24:
					return (byte)(0) != 0;
				case 4:
					num = (((RepeatedField<IntKV>)(specialList_)).Equals((RepeatedField<IntKV>)(other.specialList_)) ? 43 : 9);
					break;
				default:
					return (byte)(0) != 0;
				case 18:
					num = ((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).Pos != ((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).Pos) ? 30 : 19);
					break;
				case 31:
					return (byte)(0) != 0;
				case 30:
					return (byte)(0) != 0;
				case 34:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 28:
					num = ((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).Pressure != ((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).Pressure) ? 24 : 23);
					break;
				case 25:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 29:
					num = ((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).LiveId == ((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).LiveId) ? 40 : 3);
					break;
				case 46:
					return (byte)(0) != 0;
				case 19:
					num = ((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).IsLeader != ((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).IsLeader) ? 11 : 2);
					break;
				case 33:
					num = ((!((RepeatedField<ZoneCultivateCharacterLikeInfo>)(likeToCharacter_)).Equals((RepeatedField<ZoneCultivateCharacterLikeInfo>)(other.likeToCharacter_))) ? 26 : 32);
					break;
				case 42:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 12:
					num = ((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).ScheduleType == ((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).ScheduleType) ? 10 : 17);
					break;
				case 27:
					num = (((RepeatedField<ZoneCultivateCharacterStatusInfo>)(statusList_)).Equals((RepeatedField<ZoneCultivateCharacterStatusInfo>)(other.statusList_)) ? 37 : 25);
					break;
				case 16:
					return (byte)(0) != 0;
				case 32:
					num = ((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasScheduleLockState != ((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).HasScheduleLockState) ? 47 : 39);
					break;
				case 37:
					num = ((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasAttr == ((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).HasAttr) ? 22 : 46);
					break;
				case 43:
					num = ((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasLikeToCharacter == ((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).HasLikeToCharacter) ? 33 : 13);
					break;
				case 20:
					num = ((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasStatus != ((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).HasStatus) ? 41 : 27);
					break;
				case 35:
					num = ((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).RestId == ((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).RestId) ? 20 : 38);
					break;
				case 21:
					return (byte)(0) != 0;
				case 47:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 7 : 6);
					break;
				case 41:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 23:
					num = ((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).LikeToOwner != ((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).LikeToOwner) ? 16 : 36);
					break;
				case 3:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				case 36:
					num = ((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).IsHost == ((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).IsHost) ? 29 : 44);
					break;
				case 38:
					return (byte)(0) != 0;
				case 26:
					return (byte)(0) != 0;
				case 15:
					num = ((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasSpecial != ((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).HasSpecial) ? 34 : 4);
					break;
				case 11:
					return (byte)(0) != 0;
				case 39:
					num = ((!((RepeatedField<ZoneCultivateScheduleLockStateInfo>)(scheduleLockStateList_)).Equals((RepeatedField<ZoneCultivateScheduleLockStateInfo>)(other.scheduleLockStateList_))) ? 1 : 5);
					break;
				case 17:
					return (byte)(0) != 0;
				case 22:
					num = (((RepeatedField<IntKV>)(attrList_)).Equals((RepeatedField<IntKV>)(other.attrList_)) ? 15 : 21);
					break;
				case 9:
					return (byte)(0) != 0;
				case 40:
					num = ((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).TrainId == ((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).TrainId) ? 35 : 45);
					break;
				case 5:
					num = ((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).LogicLevel == ((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).LogicLevel) ? 12 : 14);
					break;
				case 44:
					return (byte)(0) != 0;
				case 10:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 33;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasIsHost)
					{
						num = 23;
						continue;
					}
					goto IL_02fb;
				case 9:
					num2 ^= ((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).FormInTeam.GetHashCode();
					goto IL_04c0;
				case 15:
					num2 ^= scheduleLockStateList_.GetHashCode();
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasLogicLevel)
					{
						num = 31;
						continue;
					}
					goto IL_020f;
				case 5:
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasLiveId)
					{
						num = 18;
						continue;
					}
					goto IL_0540;
				case 14:
					if (_unknownFields != null)
					{
						num = 22;
						continue;
					}
					break;
				case 23:
					num2 ^= ((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).IsHost.GetHashCode();
					goto IL_02fb;
				case 32:
					num2 ^= ((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).IsLeader.GetHashCode();
					goto IL_054b;
				case 31:
					num2 ^= ((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).LogicLevel.GetHashCode();
					goto IL_020f;
				case 24:
					num2 ^= ((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).RestId.GetHashCode();
					goto IL_0225;
				case 25:
					num2 ^= ((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasStatus.GetHashCode();
					goto IL_023b;
				case 12:
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasLikeToOwner)
					{
						num = 34;
						continue;
					}
					goto IL_04aa;
				case 20:
					num2 ^= attrList_.GetHashCode();
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasSpecial)
					{
						num = 10;
						continue;
					}
					goto IL_03f1;
				case 6:
					num2 ^= ((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).IpId.GetHashCode();
					goto IL_03a2;
				case 3:
					num2 ^= specialList_.GetHashCode();
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasLikeToCharacter)
					{
						num = 29;
						continue;
					}
					goto IL_0556;
				case 35:
					num2 ^= likeToCharacter_.GetHashCode();
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasScheduleLockState)
					{
						num = 19;
						continue;
					}
					goto IL_0246;
				case 19:
					num2 ^= ((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasScheduleLockState.GetHashCode();
					goto IL_0246;
				case 21:
					num2 ^= ((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasAttr.GetHashCode();
					goto IL_0371;
				case 13:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).Pos.GetHashCode()));
					goto IL_021a;
				case 11:
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasStatus)
					{
						num = 25;
						continue;
					}
					goto IL_023b;
				case 1:
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasPressure)
					{
						num = 27;
						continue;
					}
					goto IL_02f0;
				case 18:
					num2 ^= ((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).LiveId.GetHashCode();
					goto IL_0540;
				case 4:
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasTrainId)
					{
						num = 8;
						continue;
					}
					goto IL_03bf;
				case 26:
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasScheduleType)
					{
						num = 30;
						continue;
					}
					goto IL_0186;
				case 28:
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasPos)
					{
						num = 13;
						continue;
					}
					goto IL_021a;
				case 8:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).TrainId.GetHashCode()));
					goto IL_03bf;
				case 22:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasFormInTeam)
					{
						num = 9;
						continue;
					}
					goto IL_04c0;
				case 16:
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasRestId)
					{
						num = 24;
						continue;
					}
					goto IL_0225;
				case 10:
					num2 ^= ((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasSpecial.GetHashCode();
					goto IL_03f1;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).IpId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_03a2;
				case 27:
					num2 ^= ((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).Pressure.GetHashCode();
					goto IL_02f0;
				case 29:
					num2 ^= ((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasLikeToCharacter.GetHashCode();
					goto IL_0556;
				case 30:
					num2 ^= ((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).ScheduleType.GetHashCode();
					goto IL_0186;
				case 34:
					num2 ^= ((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).LikeToOwner.GetHashCode();
					goto IL_04aa;
				case 0:
					num2 ^= statusList_.GetHashCode();
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasAttr)
					{
						num = 21;
						continue;
					}
					goto IL_0371;
				case 17:
					{
						if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasIsLeader)
						{
							num = 32;
							continue;
						}
						goto IL_054b;
					}
					IL_0225:
					num = 11;
					continue;
					IL_054b:
					num = 7;
					continue;
					IL_04c0:
					num = 1;
					continue;
					IL_0186:
					num = 14;
					continue;
					IL_03bf:
					num = 16;
					continue;
					IL_02f0:
					num = 12;
					continue;
					IL_0540:
					num = 4;
					continue;
					IL_021a:
					num = 17;
					continue;
					IL_0371:
					num = 20;
					continue;
					IL_0246:
					num = 15;
					continue;
					IL_02fb:
					num = 5;
					continue;
					IL_0556:
					num = 35;
					continue;
					IL_03a2:
					num = 28;
					continue;
					IL_020f:
					num = 26;
					continue;
					IL_03f1:
					num = 3;
					continue;
					IL_04aa:
					num = 2;
					continue;
					IL_023b:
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
						goto __obf_state_716_default;
			__obf_state_716_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)176)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).ScheduleType));
				goto IL_026a;
			__obf_state_716_33:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_716_19:
				((RepeatedField<IntKV>)(attrList_)).WriteTo(ref output, (FieldCodec<IntKV>)(_repeated_attrList_codec));
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasSpecial)
				{
					goto __obf_state_716_13;
				}
				goto IL_05f2;
			__obf_state_716_29:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).Pressure));
				goto IL_0151;
			__obf_state_716_11:
				((RepeatedField<ZoneCultivateScheduleLockStateInfo>)(scheduleLockStateList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateScheduleLockStateInfo>)(_repeated_scheduleLockStateList_codec));
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasLogicLevel)
				{
					goto __obf_state_716_8;
				}
				goto IL_03f7;
			__obf_state_716_32:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).LikeToOwner));
				goto IL_059b;
			__obf_state_716_12:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasRestId)
				{
					goto __obf_state_716_9;
				}
				goto IL_01c3;
			__obf_state_716_14:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasLiveId)
				{
					goto __obf_state_716_31;
				}
				goto IL_04cb;
			__obf_state_716_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).IsLeader));
				goto IL_0463;
			__obf_state_716_23:
				if (_unknownFields != null)
				{
					goto __obf_state_716_33;
				}
				return;
			__obf_state_716_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(168))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).LogicLevel));
				goto IL_03f7;
			__obf_state_716_30:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1094467435), (-1094467299)))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasLikeToCharacter ? ((byte)1) : ((byte)0))) != 0);
				goto IL_015c;
			__obf_state_716_10:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasFormInTeam)
				{
					goto __obf_state_716_25;
				}
				goto IL_04ab;
			__obf_state_716_16:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasStatus)
				{
					goto __obf_state_716_18;
				}
				goto IL_01ce;
			__obf_state_716_24:
				((RepeatedField<IntKV>)(specialList_)).WriteTo(ref output, (FieldCodec<IntKV>)(_repeated_specialList_codec));
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasLikeToCharacter)
				{
					goto __obf_state_716_30;
				}
				goto IL_015c;
			__obf_state_716_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-171522565), (171522685)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasSpecial ? ((byte)1) : ((byte)0))) != 0);
				goto IL_05f2;
			__obf_state_716_4:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasTrainId)
				{
					goto __obf_state_716_22;
				}
				goto IL_06f9;
			__obf_state_716_7:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasLikeToOwner)
				{
					goto __obf_state_716_32;
				}
				goto IL_059b;
			__obf_state_716_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasAttr ? ((byte)1) : ((byte)0))) != 0);
				goto IL_06ee;
			__obf_state_716_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).TrainId));
				goto IL_06f9;
			__obf_state_716_31:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).LiveId));
				goto IL_04cb;
			__obf_state_716_default:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).IpId != 0)
				{
					goto __obf_state_716_27;
				}
				goto IL_03c2;
			__obf_state_716_5:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasScheduleType)
				{
					goto __obf_state_716_2;
				}
				goto IL_026a;
			__obf_state_716_1:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasPos)
				{
					goto __obf_state_716_28;
				}
				goto IL_033f;
			__obf_state_716_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).FormInTeam));
				goto IL_04ab;
			__obf_state_716_20:
				((RepeatedField<ZoneCultivateCharacterStatusInfo>)(statusList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateCharacterStatusInfo>)(_repeated_statusList_codec));
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasAttr)
				{
					goto __obf_state_716_3;
				}
				goto IL_06ee;
			__obf_state_716_27:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).IpId));
				goto IL_03c2;
			__obf_state_716_6:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasIsLeader)
				{
					goto __obf_state_716_21;
				}
				goto IL_0463;
			__obf_state_716_17:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasIsHost)
				{
					goto __obf_state_716_34;
				}
				goto IL_022e;
			__obf_state_716_28:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).Pos));
				goto IL_033f;
			__obf_state_716_0:
				((RepeatedField<ZoneCultivateCharacterLikeInfo>)(likeToCharacter_)).WriteTo(ref output, (FieldCodec<ZoneCultivateCharacterLikeInfo>)(_repeated_likeToCharacter_codec));
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasScheduleLockState)
				{
					goto __obf_state_716_26;
				}
				goto IL_05d1;
			__obf_state_716_34:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).IsHost));
				goto IL_022e;
			__obf_state_716_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).RestId));
				goto IL_01c3;
			__obf_state_716_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasStatus ? ((byte)1) : ((byte)0))) != 0);
				goto IL_01ce;
			__obf_state_716_26:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)152)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasScheduleLockState ? ((byte)1) : ((byte)0))) != 0);
				goto IL_05d1;
			__obf_state_716_35:
				{
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasPressure)
					{
						goto __obf_state_716_29;
					}
					goto IL_0151;
				}
			IL_05f2:
				goto __obf_state_716_24;
			IL_04cb:
				goto __obf_state_716_4;
			IL_05d1:
				goto __obf_state_716_11;
			IL_022e:
				goto __obf_state_716_14;
			IL_01c3:
				goto __obf_state_716_16;
			IL_033f:
				goto __obf_state_716_6;
			IL_059b:
				goto __obf_state_716_17;
			IL_03c2:
				goto __obf_state_716_1;
			IL_06ee:
				goto __obf_state_716_19;
			IL_03f7:
				goto __obf_state_716_5;
			IL_06f9:
				goto __obf_state_716_12;
			IL_0151:
				goto __obf_state_716_7;
			IL_01ce:
				goto __obf_state_716_20;
			IL_04ab:
				goto __obf_state_716_35;
			IL_015c:
				goto __obf_state_716_0;
			IL_026a:
				goto __obf_state_716_23;
			IL_0463:
				goto __obf_state_716_10;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 = ExprUtility.Add((num2), (((RepeatedField<IntKV>)(specialList_)).CalculateSize((FieldCodec<IntKV>)(_repeated_specialList_codec))));
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasLikeToCharacter)
					{
						num = 34;
						continue;
					}
					goto IL_0615;
				case 19:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).IpId));
					goto IL_053b;
				case 0:
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasStatus)
					{
						num = 29;
						continue;
					}
					goto IL_020b;
				case 32:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).ScheduleType))));
					goto IL_02ff;
				case 22:
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasIsLeader)
					{
						num = 13;
						continue;
					}
					goto IL_0237;
				case 12:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 14:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).Pos))));
					goto IL_044d;
				case 15:
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasScheduleType)
					{
						num = 32;
						continue;
					}
					goto IL_02ff;
				case 18:
					num2 += ((RepeatedField<ZoneCultivateScheduleLockStateInfo>)(scheduleLockStateList_)).CalculateSize((FieldCodec<ZoneCultivateScheduleLockStateInfo>)(_repeated_scheduleLockStateList_codec));
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasLogicLevel)
					{
						num = 20;
						continue;
					}
					goto IL_042a;
				case 10:
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasRestId)
					{
						num = 3;
						continue;
					}
					goto IL_04d4;
				case 16:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).Pressure));
					goto IL_0482;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).RestId));
					goto IL_04d4;
				case 6:
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasIsHost)
					{
						num = 11;
						continue;
					}
					goto IL_01e0;
				case 8:
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasLikeToOwner)
					{
						num = 28;
						continue;
					}
					goto IL_02a2;
				case 21:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).LiveId))));
					goto IL_041f;
				case 4:
					num2 += 2;
					goto IL_05f5;
				default:
					num2 = 0;
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).IpId != 0)
					{
						num = 19;
						continue;
					}
					goto IL_053b;
				case 26:
					num2 += ((RepeatedField<IntKV>)(attrList_)).CalculateSize((FieldCodec<IntKV>)(_repeated_attrList_codec));
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasSpecial)
					{
						num = 27;
						continue;
					}
					goto IL_0315;
				case 13:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).IsLeader))));
					goto IL_0237;
				case 34:
					num2 += 3;
					goto IL_0615;
				case 33:
					num2 += ((RepeatedField<ZoneCultivateCharacterStatusInfo>)(statusList_)).CalculateSize((FieldCodec<ZoneCultivateCharacterStatusInfo>)(_repeated_statusList_codec));
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasAttr)
					{
						num = 4;
						continue;
					}
					goto IL_05f5;
				case 31:
					if (_unknownFields != null)
					{
						num = 12;
						continue;
					}
					break;
				case 5:
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasFormInTeam)
					{
						num = 9;
						continue;
					}
					goto IL_0134;
				case 30:
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasLiveId)
					{
						num = 21;
						continue;
					}
					goto IL_041f;
				case 29:
					num2 += 2;
					goto IL_020b;
				case 27:
					num2 += 2;
					goto IL_0315;
				case 25:
					num2 += 3;
					goto IL_05ea;
				case 20:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).LogicLevel))));
					goto IL_042a;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).FormInTeam));
					goto IL_0134;
				case 35:
					num2 += ((RepeatedField<ZoneCultivateCharacterLikeInfo>)(likeToCharacter_)).CalculateSize((FieldCodec<ZoneCultivateCharacterLikeInfo>)(_repeated_likeToCharacter_codec));
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasScheduleLockState)
					{
						num = 25;
						continue;
					}
					goto IL_05ea;
				case 17:
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasPressure)
					{
						num = 16;
						continue;
					}
					goto IL_0482;
				case 23:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).TrainId));
					goto IL_016b;
				case 1:
					if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasTrainId)
					{
						num = 23;
						continue;
					}
					goto IL_016b;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).IsHost));
					goto IL_01e0;
				case 28:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).LikeToOwner))));
					goto IL_02a2;
				case 24:
					{
						if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasPos)
						{
							num = 14;
							continue;
						}
						goto IL_044d;
					}
					IL_053b:
					num = 24;
					continue;
					IL_016b:
					num = 10;
					continue;
					IL_044d:
					num = 22;
					continue;
					IL_05ea:
					num = 18;
					continue;
					IL_0134:
					num = 17;
					continue;
					IL_0237:
					num = 5;
					continue;
					IL_0315:
					num = 7;
					continue;
					IL_02ff:
					num = 31;
					continue;
					IL_05f5:
					num = 26;
					continue;
					IL_041f:
					num = 1;
					continue;
					IL_02a2:
					num = 6;
					continue;
					IL_0615:
					num = 35;
					continue;
					IL_01e0:
					num = 30;
					continue;
					IL_0482:
					num = 8;
					continue;
					IL_020b:
					num = 33;
					continue;
					IL_04d4:
					num = 0;
					continue;
					IL_042a:
					num = 15;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateNotifyCharacterInfoDetailInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_717_default;
			__obf_state_717_4:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).HasRestId)
				{
					goto __obf_state_717_24;
				}
				goto IL_00ec;
			__obf_state_717_26:
				((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).IsHost = (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).IsHost);
				goto IL_02ab;
			__obf_state_717_6:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).HasFormInTeam)
				{
					goto __obf_state_717_8;
				}
				goto IL_013a;
			__obf_state_717_8:
				((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).FormInTeam = (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).FormInTeam);
				goto IL_013a;
			__obf_state_717_2:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).HasIsLeader)
				{
					goto __obf_state_717_23;
				}
				goto IL_032a;
			__obf_state_717_16:
				((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasAttr = ((((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).HasAttr ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0145;
			__obf_state_717_1:
				((RepeatedField<ZoneCultivateCharacterStatusInfo>)(statusList_)).Add((IEnumerable<ZoneCultivateCharacterStatusInfo>)(other.statusList_));
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).HasAttr)
				{
					goto __obf_state_717_16;
				}
				goto IL_0145;
			__obf_state_717_15:
				((RepeatedField<ZoneCultivateCharacterLikeInfo>)(likeToCharacter_)).Add((IEnumerable<ZoneCultivateCharacterLikeInfo>)(other.likeToCharacter_));
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).HasScheduleLockState)
				{
					goto __obf_state_717_18;
				}
				goto IL_0470;
			__obf_state_717_21:
				((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).Pressure = (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).Pressure);
				goto IL_0227;
			__obf_state_717_27:
				((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).IpId = (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).IpId);
				goto IL_045a;
			__obf_state_717_30:
				((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasSpecial = ((((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).HasSpecial ? ((byte)1) : ((byte)0))) != 0;
				goto IL_01bb;
			__obf_state_717_28:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).HasPressure)
				{
					goto __obf_state_717_21;
				}
				goto IL_0227;
			__obf_state_717_10:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).HasIsHost)
				{
					goto __obf_state_717_26;
				}
				goto IL_02ab;
			__obf_state_717_9:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).HasStatus)
				{
					goto __obf_state_717_20;
				}
				goto IL_02b6;
			__obf_state_717_32:
				((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).Pos = (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).Pos);
				goto IL_0304;
			__obf_state_717_14:
				((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).LiveId = (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).LiveId);
				goto IL_02a0;
			__obf_state_717_22:
				((RepeatedField<IntKV>)(specialList_)).Add((IEnumerable<IntKV>)(other.specialList_));
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).HasLikeToCharacter)
				{
					goto __obf_state_717_7;
				}
				goto IL_00f7;
			__obf_state_717_20:
				((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasStatus = ((((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).HasStatus ? ((byte)1) : ((byte)0))) != 0;
				goto IL_02b6;
			__obf_state_717_0:
				((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).ScheduleType = (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).ScheduleType);
				goto IL_057d;
			__obf_state_717_25:
				((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).LikeToOwner = (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).LikeToOwner);
				goto IL_0496;
			__obf_state_717_3:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).HasLiveId)
				{
					goto __obf_state_717_14;
				}
				goto IL_02a0;
			__obf_state_717_19:
				((RepeatedField<IntKV>)(attrList_)).Add((IEnumerable<IntKV>)(other.attrList_));
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).HasSpecial)
				{
					goto __obf_state_717_30;
				}
				goto IL_01bb;
			__obf_state_717_31:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).HasPos)
				{
					goto __obf_state_717_32;
				}
				goto IL_0304;
			__obf_state_717_23:
				((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).IsLeader = (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).IsLeader);
				goto IL_032a;
			__obf_state_717_17:
				((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).TrainId = (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).TrainId);
				goto IL_0434;
			__obf_state_717_12:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).HasLikeToOwner)
				{
					goto __obf_state_717_25;
				}
				goto IL_0496;
			__obf_state_717_13:
				((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).LogicLevel = (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).LogicLevel);
				goto IL_04fc;
			__obf_state_717_24:
				((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).RestId = (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).RestId);
				goto IL_00ec;
			__obf_state_717_33:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).HasTrainId)
				{
					goto __obf_state_717_17;
				}
				goto IL_0434;
			__obf_state_717_18:
				((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasScheduleLockState = ((((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).HasScheduleLockState ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0470;
			__obf_state_717_7:
				((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasLikeToCharacter = ((((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).HasLikeToCharacter ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00f7;
			__obf_state_717_29:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).HasScheduleType)
				{
					goto __obf_state_717_0;
				}
				goto IL_057d;
			__obf_state_717_11:
				((RepeatedField<ZoneCultivateScheduleLockStateInfo>)(scheduleLockStateList_)).Add((IEnumerable<ZoneCultivateScheduleLockStateInfo>)(other.scheduleLockStateList_));
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).HasLogicLevel)
				{
					goto __obf_state_717_13;
				}
				goto IL_04fc;
			__obf_state_717_default:
				if (((ZoneCultivateNotifyCharacterInfoDetailInfo)(other)).IpId != 0)
				{
					goto __obf_state_717_27;
				}
				goto IL_045a;
			__obf_state_717_34:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0470:
				goto __obf_state_717_11;
			IL_02ab:
				goto __obf_state_717_3;
			IL_04fc:
				goto __obf_state_717_29;
			IL_0145:
				goto __obf_state_717_19;
			IL_0434:
				goto __obf_state_717_4;
			IL_032a:
				goto __obf_state_717_6;
			IL_0496:
				goto __obf_state_717_10;
			IL_057d:
				goto __obf_state_717_34;
			IL_00f7:
				goto __obf_state_717_15;
			IL_02a0:
				goto __obf_state_717_33;
			IL_0304:
				goto __obf_state_717_2;
			IL_02b6:
				goto __obf_state_717_1;
			IL_00ec:
				goto __obf_state_717_9;
			IL_013a:
				goto __obf_state_717_28;
			IL_01bb:
				goto __obf_state_717_22;
			IL_045a:
				goto __obf_state_717_31;
			IL_0227:
				goto __obf_state_717_12;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 40:
						((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).Pos = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 33:
						((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasStatus = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 18:
						((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).TrainId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 41:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 9 : 28);
						continue;
					case 3:
						if (num2 != (uint)(88))
						{
							goto IL_05ff;
						}
						num = 33;
						continue;
					default:
						num = ((num2 <= (uint)ExprUtility.Add((-1630708005), (1630708093))) ? 48 : 38);
						continue;
					case 48:
						num = ((num2 <= (uint)(40)) ? 25 : 51);
						continue;
					case 4:
						((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).ScheduleType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						num = ((num2 != (uint)72) ? 5 : 18);
						continue;
					case 21:
						if (num2 != (uint)(40))
						{
							goto IL_05ff;
						}
						num = 44;
						continue;
					case 44:
						((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).Pressure = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 25:
						num = ((num2 > (uint)16) ? 50 : 52);
						continue;
					case 52:
						num = ((num2 != (uint)8) ? 6 : 10);
						continue;
					case 31:
						num = ((num2 != (uint)(114)) ? 36 : 27);
						continue;
					case 39:
						if (num2 != (uint)(130))
						{
							goto IL_05ff;
						}
						num = 26;
						continue;
					case 20:
						num = ((num2 != (uint)ExprUtility.Add((1479648651), (-1479648483))) ? 42 : 45);
						continue;
					case 16:
						num = ((num2 <= (uint)152) ? 2 : 23);
						continue;
					case 24:
						((RepeatedField<ZoneCultivateCharacterLikeInfo>)(likeToCharacter_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateCharacterLikeInfo>)(_repeated_likeToCharacter_codec));
						break;
					case 14:
						((RepeatedField<ZoneCultivateScheduleLockStateInfo>)(scheduleLockStateList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateScheduleLockStateInfo>)(_repeated_scheduleLockStateList_codec));
						break;
					case 8:
						((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).RestId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 50:
						num = ((num2 != (uint)(24)) ? 13 : 32);
						continue;
					case 34:
						((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).IsHost = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 29:
						if (num2 != (uint)152)
						{
							goto IL_05ff;
						}
						num = 7;
						continue;
					case 30:
						((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasAttr = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 11:
						num = ((num2 == (uint)(146)) ? 24 : 29);
						continue;
					case 23:
						num = ((num2 == (uint)162) ? 14 : 20);
						continue;
					case 32:
						((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).IsLeader = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 26:
						((RepeatedField<IntKV>)(specialList_)).AddEntriesFrom(ref input, (FieldCodec<IntKV>)(_repeated_specialList_codec));
						break;
					case 37:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasScheduleLockState = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 5:
						num = ((num2 != (uint)80) ? 3 : 8);
						continue;
					case 28:
						((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).LikeToOwner = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 38:
						num = ((num2 <= (uint)(130)) ? 35 : 16);
						continue;
					case 35:
						num = ((num2 <= (uint)104) ? 17 : 31);
						continue;
					case 51:
						num = ((num2 > (uint)64) ? 19 : 41);
						continue;
					case 12:
						if (num2 == (uint)64)
						{
							num = 0;
							continue;
						}
						goto IL_05ff;
					case 42:
						if (num2 == (uint)176)
						{
							num = 4;
							continue;
						}
						goto IL_05ff;
					case 0:
						((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).LiveId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						((RepeatedField<ZoneCultivateCharacterStatusInfo>)(statusList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateCharacterStatusInfo>)(_repeated_statusList_codec));
						break;
					case 47:
						if (num2 == (uint)104)
						{
							num = 30;
							continue;
						}
						goto IL_05ff;
					case 10:
						((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 46:
						((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).FormInTeam = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						num = ((num2 == (uint)32) ? 46 : 21);
						continue;
					case 36:
						num = ((num2 == (uint)(120)) ? 49 : 39);
						continue;
					case 17:
						num = ((num2 != (uint)98) ? 47 : 15);
						continue;
					case 2:
						num = ((num2 != (uint)(136)) ? 11 : 43);
						continue;
					case 6:
						if (num2 == (uint)16)
						{
							num = 40;
							continue;
						}
						goto IL_05ff;
					case 45:
						((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).LogicLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 27:
						((RepeatedField<IntKV>)(attrList_)).AddEntriesFrom(ref input, (FieldCodec<IntKV>)(_repeated_attrList_codec));
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 22;
							continue;
						}
						return;
					case 9:
						num = ((num2 != (uint)56) ? 12 : 34);
						continue;
					case 49:
						((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasSpecial = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 43:
						{
							((ZoneCultivateNotifyCharacterInfoDetailInfo)(this)).HasLikeToCharacter = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
							break;
						}
						IL_05ff:
						num = 37;
						continue;
					}
					break;
				}
			}
		}
	}
}
