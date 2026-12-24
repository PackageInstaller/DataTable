namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCharacterInfo : IMessage<ZoneCultivateCharacterInfo>, IMessage, IEquatable<ZoneCultivateCharacterInfo>, IDeepCloneable<ZoneCultivateCharacterInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCharacterInfo> _parser = new MessageParser<ZoneCultivateCharacterInfo>(() => new ZoneCultivateCharacterInfo());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		public const int IsHostFieldNumber = 2;

		private int isHost_;

		public const int PressureFieldNumber = 3;

		private int pressure_;

		public const int ScheduleTypeFieldNumber = 4;

		private int scheduleType_;

		public const int LiveIdFieldNumber = 5;

		private int liveId_;

		public const int TrainIdFieldNumber = 6;

		private int trainId_;

		public const int RestIdFieldNumber = 7;

		private int restId_;

		public const int PressureMaxFieldNumber = 8;

		private int pressureMax_;

		public const int OverPressureTimesFieldNumber = 9;

		private int overPressureTimes_;

		public const int LikeToOwnerFieldNumber = 10;

		private int likeToOwner_;

		public const int IsLeaderFieldNumber = 11;

		private int isLeader_;

		public const int ShowPosFieldNumber = 12;

		private int showPos_;

		public const int StoryIdFieldNumber = 13;

		private int storyId_;

		public const int FormInTeamFieldNumber = 14;

		private int formInTeam_;

		public const int FavorLevelFieldNumber = 15;

		private int favorLevel_;

		public const int StarLevelFieldNumber = 16;

		private int starLevel_;

		public const int LogicLevelFieldNumber = 17;

		private int logicLevel_;

		public const int PendantUnlockedFieldNumber = 18;

		private int pendantUnlocked_;

		public const int DateIdFieldNumber = 19;

		private int dateId_;

		public const int HasLocalHappeningFieldNumber = 20;

		private int hasLocalHappening_;

		public const int VtuberNumericSkillIdFieldNumber = 21;

		private int vtuberNumericSkillId_;

		public const int AttrListFieldNumber = 31;

		private static readonly FieldCodec<IntKV> _repeated_attrList_codec = FieldCodec.ForMessage(((uint)250), (MessageParser<IntKV>)(IntKV.Parser));

		private readonly RepeatedField<IntKV> attrList_ = new RepeatedField<IntKV>();

		public const int SpecialListFieldNumber = 32;

		private static readonly FieldCodec<IntKV> _repeated_specialList_codec = FieldCodec.ForMessage(((uint)(258)), (MessageParser<IntKV>)(IntKV.Parser));

		private readonly RepeatedField<IntKV> specialList_ = new RepeatedField<IntKV>();

		public const int StatusListFieldNumber = 33;

		private static readonly FieldCodec<ZoneCultivateCharacterStatusInfo> _repeated_statusList_codec = FieldCodec.ForMessage(((uint)266), (MessageParser<ZoneCultivateCharacterStatusInfo>)(ZoneCultivateCharacterStatusInfo.Parser));

		private readonly RepeatedField<ZoneCultivateCharacterStatusInfo> statusList_ = new RepeatedField<ZoneCultivateCharacterStatusInfo>();

		public const int LikeToCharacterListFieldNumber = 34;

		private static readonly FieldCodec<ZoneCultivateCharacterLikeInfo> _repeated_likeToCharacterList_codec = FieldCodec.ForMessage(((uint)(274)), (MessageParser<ZoneCultivateCharacterLikeInfo>)(ZoneCultivateCharacterLikeInfo.Parser));

		private readonly RepeatedField<ZoneCultivateCharacterLikeInfo> likeToCharacterList_ = new RepeatedField<ZoneCultivateCharacterLikeInfo>();

		public const int ScheduleLockStateListFieldNumber = 35;

		private static readonly FieldCodec<ZoneCultivateScheduleLockStateInfo> _repeated_scheduleLockStateList_codec = FieldCodec.ForMessage(((uint)282), (MessageParser<ZoneCultivateScheduleLockStateInfo>)(ZoneCultivateScheduleLockStateInfo.Parser));

		private readonly RepeatedField<ZoneCultivateScheduleLockStateInfo> scheduleLockStateList_ = new RepeatedField<ZoneCultivateScheduleLockStateInfo>();

		public const int BattleCharacterListFieldNumber = 36;

		private static readonly FieldCodec<PlayerVtuberBattleCharacterInfoMsg> _repeated_battleCharacterList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Multiply((1230273845), (1555962586))), (MessageParser<PlayerVtuberBattleCharacterInfoMsg>)(PlayerVtuberBattleCharacterInfoMsg.Parser));

		private readonly RepeatedField<PlayerVtuberBattleCharacterInfoMsg> battleCharacterList_ = new RepeatedField<PlayerVtuberBattleCharacterInfoMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCharacterInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCharacterInfo.Descriptor;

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
		public int IsHost
		{
			get
			{
				return isHost_;
			}
			set
			{
				isHost_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Pressure
		{
			get
			{
				return pressure_;
			}
			set
			{
				pressure_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleType
		{
			get
			{
				return scheduleType_;
			}
			set
			{
				scheduleType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LiveId
		{
			get
			{
				return liveId_;
			}
			set
			{
				liveId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TrainId
		{
			get
			{
				return trainId_;
			}
			set
			{
				trainId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RestId
		{
			get
			{
				return restId_;
			}
			set
			{
				restId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PressureMax
		{
			get
			{
				return pressureMax_;
			}
			set
			{
				pressureMax_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int OverPressureTimes
		{
			get
			{
				return overPressureTimes_;
			}
			set
			{
				overPressureTimes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LikeToOwner
		{
			get
			{
				return likeToOwner_;
			}
			set
			{
				likeToOwner_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsLeader
		{
			get
			{
				return isLeader_;
			}
			set
			{
				isLeader_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ShowPos
		{
			get
			{
				return showPos_;
			}
			set
			{
				showPos_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StoryId
		{
			get
			{
				return storyId_;
			}
			set
			{
				storyId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FormInTeam
		{
			get
			{
				return formInTeam_;
			}
			set
			{
				formInTeam_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FavorLevel
		{
			get
			{
				return favorLevel_;
			}
			set
			{
				favorLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StarLevel
		{
			get
			{
				return starLevel_;
			}
			set
			{
				starLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LogicLevel
		{
			get
			{
				return logicLevel_;
			}
			set
			{
				logicLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PendantUnlocked
		{
			get
			{
				return pendantUnlocked_;
			}
			set
			{
				pendantUnlocked_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DateId
		{
			get
			{
				return dateId_;
			}
			set
			{
				dateId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int HasLocalHappening
		{
			get
			{
				return hasLocalHappening_;
			}
			set
			{
				hasLocalHappening_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int VtuberNumericSkillId
		{
			get
			{
				return vtuberNumericSkillId_;
			}
			set
			{
				vtuberNumericSkillId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<IntKV> AttrList => attrList_;

		[DebuggerNonUserCode]
		public RepeatedField<IntKV> SpecialList => specialList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateCharacterStatusInfo> StatusList => statusList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateCharacterLikeInfo> LikeToCharacterList => likeToCharacterList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateScheduleLockStateInfo> ScheduleLockStateList => scheduleLockStateList_;

		[DebuggerNonUserCode]
		public RepeatedField<PlayerVtuberBattleCharacterInfoMsg> BattleCharacterList => battleCharacterList_;

		[DebuggerNonUserCode]
		public ZoneCultivateCharacterInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCharacterInfo(ZoneCultivateCharacterInfo other)
			: this()
		{
			ipId_ = other.ipId_;
			isHost_ = other.isHost_;
			pressure_ = other.pressure_;
			scheduleType_ = other.scheduleType_;
			liveId_ = other.liveId_;
			trainId_ = other.trainId_;
			restId_ = other.restId_;
			pressureMax_ = other.pressureMax_;
			overPressureTimes_ = other.overPressureTimes_;
			likeToOwner_ = other.likeToOwner_;
			isLeader_ = other.isLeader_;
			showPos_ = other.showPos_;
			storyId_ = other.storyId_;
			formInTeam_ = other.formInTeam_;
			favorLevel_ = other.favorLevel_;
			starLevel_ = other.starLevel_;
			logicLevel_ = other.logicLevel_;
			pendantUnlocked_ = other.pendantUnlocked_;
			dateId_ = other.dateId_;
			hasLocalHappening_ = other.hasLocalHappening_;
			vtuberNumericSkillId_ = other.vtuberNumericSkillId_;
			attrList_ = ((RepeatedField<IntKV>)(other.attrList_)).Clone();
			specialList_ = ((RepeatedField<IntKV>)(other.specialList_)).Clone();
			statusList_ = ((RepeatedField<ZoneCultivateCharacterStatusInfo>)(other.statusList_)).Clone();
			likeToCharacterList_ = ((RepeatedField<ZoneCultivateCharacterLikeInfo>)(other.likeToCharacterList_)).Clone();
			scheduleLockStateList_ = ((RepeatedField<ZoneCultivateScheduleLockStateInfo>)(other.scheduleLockStateList_)).Clone();
			battleCharacterList_ = ((RepeatedField<PlayerVtuberBattleCharacterInfoMsg>)(other.battleCharacterList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCharacterInfo Clone()
		{
			return new ZoneCultivateCharacterInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCharacterInfo)(this)).Equals((ZoneCultivateCharacterInfo)(other as ZoneCultivateCharacterInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCharacterInfo other)
		{
			int num = ((other != null) ? 22 : 49);
			while (true)
			{
				switch (num)
				{
				case 10:
					return (byte)(0) != 0;
				case 37:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 30:
					num = ((!((RepeatedField<ZoneCultivateCharacterLikeInfo>)(likeToCharacterList_)).Equals((RepeatedField<ZoneCultivateCharacterLikeInfo>)(other.likeToCharacterList_))) ? 32 : 17);
					break;
				case 32:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((((ZoneCultivateCharacterInfo)(this)).Pressure != ((ZoneCultivateCharacterInfo)(other)).Pressure) ? 0 : 45);
					break;
				case 1:
					return (byte)(0) != 0;
				case 15:
					return (byte)(0) != 0;
				case 38:
					return (byte)(0) != 0;
				case 29:
					num = ((((ZoneCultivateCharacterInfo)(this)).DateId == ((ZoneCultivateCharacterInfo)(other)).DateId) ? 27 : 2);
					break;
				case 54:
					num = ((((ZoneCultivateCharacterInfo)(this)).OverPressureTimes != ((ZoneCultivateCharacterInfo)(other)).OverPressureTimes) ? 38 : 51);
					break;
				case 27:
					num = ((((ZoneCultivateCharacterInfo)(this)).HasLocalHappening != ((ZoneCultivateCharacterInfo)(other)).HasLocalHappening) ? 52 : 46);
					break;
				case 35:
					num = (((RepeatedField<IntKV>)(attrList_)).Equals((RepeatedField<IntKV>)(other.attrList_)) ? 7 : 43);
					break;
				case 55:
					num = ((((ZoneCultivateCharacterInfo)(this)).IsHost != ((ZoneCultivateCharacterInfo)(other)).IsHost) ? 3 : 6);
					break;
				case 12:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 24:
					num = ((((ZoneCultivateCharacterInfo)(this)).LogicLevel != ((ZoneCultivateCharacterInfo)(other)).LogicLevel) ? 50 : 25);
					break;
				case 5:
					return (byte)(0) != 0;
				case 25:
					num = ((((ZoneCultivateCharacterInfo)(this)).PendantUnlocked != ((ZoneCultivateCharacterInfo)(other)).PendantUnlocked) ? 40 : 29);
					break;
				case 31:
					num = ((!((RepeatedField<PlayerVtuberBattleCharacterInfoMsg>)(battleCharacterList_)).Equals((RepeatedField<PlayerVtuberBattleCharacterInfoMsg>)(other.battleCharacterList_))) ? 20 : 36);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 56:
					num = ((((ZoneCultivateCharacterInfo)(this)).ShowPos != ((ZoneCultivateCharacterInfo)(other)).ShowPos) ? 53 : 4);
					break;
				case 20:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((((ZoneCultivateCharacterInfo)(this)).PressureMax != ((ZoneCultivateCharacterInfo)(other)).PressureMax) ? 28 : 54);
					break;
				case 14:
					num = ((((ZoneCultivateCharacterInfo)(this)).StarLevel != ((ZoneCultivateCharacterInfo)(other)).StarLevel) ? 47 : 24);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 40:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 43:
					return (byte)(0) != 0;
				case 11:
					num = ((((ZoneCultivateCharacterInfo)(this)).FavorLevel != ((ZoneCultivateCharacterInfo)(other)).FavorLevel) ? 5 : 14);
					break;
				case 7:
					num = (((RepeatedField<IntKV>)(specialList_)).Equals((RepeatedField<IntKV>)(other.specialList_)) ? 34 : 21);
					break;
				default:
					return (byte)(0) != 0;
				case 26:
					num = ((((ZoneCultivateCharacterInfo)(this)).RestId == ((ZoneCultivateCharacterInfo)(other)).RestId) ? 9 : 18);
					break;
				case 4:
					num = ((((ZoneCultivateCharacterInfo)(this)).StoryId != ((ZoneCultivateCharacterInfo)(other)).StoryId) ? 15 : 16);
					break;
				case 51:
					num = ((((ZoneCultivateCharacterInfo)(this)).LikeToOwner == ((ZoneCultivateCharacterInfo)(other)).LikeToOwner) ? 42 : 1);
					break;
				case 34:
					num = (((RepeatedField<ZoneCultivateCharacterStatusInfo>)(statusList_)).Equals((RepeatedField<ZoneCultivateCharacterStatusInfo>)(other.statusList_)) ? 30 : 19);
					break;
				case 33:
					num = ((((ZoneCultivateCharacterInfo)(this)).LiveId == ((ZoneCultivateCharacterInfo)(other)).LiveId) ? 41 : 48);
					break;
				case 47:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 39:
					return (byte)(0) != 0;
				case 23:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 52:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 46:
					num = ((((ZoneCultivateCharacterInfo)(this)).VtuberNumericSkillId != ((ZoneCultivateCharacterInfo)(other)).VtuberNumericSkillId) ? 10 : 35);
					break;
				case 28:
					return (byte)(0) != 0;
				case 18:
					return (byte)(0) != 0;
				case 19:
					return (byte)(0) != 0;
				case 21:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 57:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					num = (((RepeatedField<ZoneCultivateScheduleLockStateInfo>)(scheduleLockStateList_)).Equals((RepeatedField<ZoneCultivateScheduleLockStateInfo>)(other.scheduleLockStateList_)) ? 31 : 13);
					break;
				case 16:
					num = ((((ZoneCultivateCharacterInfo)(this)).FormInTeam != ((ZoneCultivateCharacterInfo)(other)).FormInTeam) ? 37 : 11);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 48:
					return (byte)(0) != 0;
				case 44:
					num = ((((ZoneCultivateCharacterInfo)(this)).IpId != ((ZoneCultivateCharacterInfo)(other)).IpId) ? 23 : 55);
					break;
				case 45:
					num = ((((ZoneCultivateCharacterInfo)(this)).ScheduleType == ((ZoneCultivateCharacterInfo)(other)).ScheduleType) ? 33 : 39);
					break;
				case 41:
					num = ((((ZoneCultivateCharacterInfo)(this)).TrainId == ((ZoneCultivateCharacterInfo)(other)).TrainId) ? 26 : 57);
					break;
				case 50:
					return (byte)(0) != 0;
				case 53:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 42:
					num = ((((ZoneCultivateCharacterInfo)(this)).IsLeader == ((ZoneCultivateCharacterInfo)(other)).IsLeader) ? 56 : 8);
					break;
				case 22:
					num = ((other == this) ? 12 : 44);
					break;
				case 36:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 ^= ((ZoneCultivateCharacterInfo)(this)).StoryId.GetHashCode();
					goto IL_06dc;
				case 4:
					num2 ^= ((ZoneCultivateCharacterInfo)(this)).StarLevel.GetHashCode();
					goto IL_032f;
				case 20:
					if (((ZoneCultivateCharacterInfo)(this)).DateId != 0)
					{
						num = 22;
						continue;
					}
					goto IL_04d1;
				case 2:
					num2 ^= ((ZoneCultivateCharacterInfo)(this)).RestId.GetHashCode();
					goto IL_0476;
				case 26:
					if (((ZoneCultivateCharacterInfo)(this)).LogicLevel != 0)
					{
						num = 29;
						continue;
					}
					goto IL_02b0;
				case 38:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateCharacterInfo)(this)).IsLeader.GetHashCode()));
					goto IL_04f9;
				case 42:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateCharacterInfo)(this)).LiveId.GetHashCode()));
					goto IL_0248;
				case 23:
					if (((ZoneCultivateCharacterInfo)(this)).TrainId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0253;
				case 24:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateCharacterInfo)(this)).OverPressureTimes.GetHashCode()));
					goto IL_052e;
				case 21:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 39:
					if (((ZoneCultivateCharacterInfo)(this)).StarLevel != 0)
					{
						num = 4;
						continue;
					}
					goto IL_032f;
				case 18:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateCharacterInfo)(this)).IsHost.GetHashCode()));
					goto IL_01d0;
				default:
					num2 = 1;
					if (((ZoneCultivateCharacterInfo)(this)).IpId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_019a;
				case 16:
					num2 ^= ((ZoneCultivateCharacterInfo)(this)).ScheduleType.GetHashCode();
					goto IL_05ee;
				case 29:
					num2 ^= ((ZoneCultivateCharacterInfo)(this)).LogicLevel.GetHashCode();
					goto IL_02b0;
				case 31:
					if (((ZoneCultivateCharacterInfo)(this)).LiveId != 0)
					{
						num = 42;
						continue;
					}
					goto IL_0248;
				case 12:
					num2 ^= ((ZoneCultivateCharacterInfo)(this)).FavorLevel.GetHashCode();
					goto IL_0539;
				case 28:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateCharacterInfo)(this)).ShowPos.GetHashCode()));
					goto IL_0383;
				case 19:
					if (((ZoneCultivateCharacterInfo)(this)).FormInTeam != 0)
					{
						num = 35;
						continue;
					}
					goto IL_0378;
				case 13:
					if (((ZoneCultivateCharacterInfo)(this)).OverPressureTimes != 0)
					{
						num = 24;
						continue;
					}
					goto IL_052e;
				case 43:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateCharacterInfo)(this)).HasLocalHappening.GetHashCode()));
					goto IL_03e1;
				case 6:
					if (((ZoneCultivateCharacterInfo)(this)).VtuberNumericSkillId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_06c6;
				case 32:
					num2 ^= attrList_.GetHashCode();
					num2 ^= specialList_.GetHashCode();
					num2 ^= statusList_.GetHashCode();
					num2 ^= likeToCharacterList_.GetHashCode();
					num2 ^= scheduleLockStateList_.GetHashCode();
					num2 ^= battleCharacterList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 21;
						continue;
					}
					break;
				case 37:
					num2 ^= ((ZoneCultivateCharacterInfo)(this)).Pressure.GetHashCode();
					goto IL_02f3;
				case 11:
					if (((ZoneCultivateCharacterInfo)(this)).FavorLevel != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0539;
				case 9:
					num2 ^= ((ZoneCultivateCharacterInfo)(this)).TrainId.GetHashCode();
					goto IL_0253;
				case 1:
					if (((ZoneCultivateCharacterInfo)(this)).LikeToOwner != 0)
					{
						num = 33;
						continue;
					}
					goto IL_06d1;
				case 40:
					if (((ZoneCultivateCharacterInfo)(this)).IsLeader != 0)
					{
						num = 38;
						continue;
					}
					goto IL_04f9;
				case 8:
					if (((ZoneCultivateCharacterInfo)(this)).ShowPos != 0)
					{
						num = 28;
						continue;
					}
					goto IL_0383;
				case 25:
					if (((ZoneCultivateCharacterInfo)(this)).ScheduleType != 0)
					{
						num = 16;
						continue;
					}
					goto IL_05ee;
				case 41:
					if (((ZoneCultivateCharacterInfo)(this)).StoryId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_06dc;
				case 3:
					num2 ^= ((ZoneCultivateCharacterInfo)(this)).IpId.GetHashCode();
					goto IL_019a;
				case 14:
					if (((ZoneCultivateCharacterInfo)(this)).PendantUnlocked != 0)
					{
						num = 27;
						continue;
					}
					goto IL_013c;
				case 27:
					num2 ^= ((ZoneCultivateCharacterInfo)(this)).PendantUnlocked.GetHashCode();
					goto IL_013c;
				case 34:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateCharacterInfo)(this)).PressureMax.GetHashCode()));
					goto IL_0632;
				case 10:
					if (((ZoneCultivateCharacterInfo)(this)).RestId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0476;
				case 35:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateCharacterInfo)(this)).FormInTeam.GetHashCode()));
					goto IL_0378;
				case 30:
					if (((ZoneCultivateCharacterInfo)(this)).IsHost != 0)
					{
						num = 18;
						continue;
					}
					goto IL_01d0;
				case 15:
					if (((ZoneCultivateCharacterInfo)(this)).PressureMax != 0)
					{
						num = 34;
						continue;
					}
					goto IL_0632;
				case 33:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateCharacterInfo)(this)).LikeToOwner.GetHashCode()));
					goto IL_06d1;
				case 36:
					if (((ZoneCultivateCharacterInfo)(this)).HasLocalHappening != 0)
					{
						num = 43;
						continue;
					}
					goto IL_03e1;
				case 22:
					num2 ^= ((ZoneCultivateCharacterInfo)(this)).DateId.GetHashCode();
					goto IL_04d1;
				case 17:
					if (((ZoneCultivateCharacterInfo)(this)).Pressure != 0)
					{
						num = 37;
						continue;
					}
					goto IL_02f3;
				case 0:
					{
						num2 ^= ((ZoneCultivateCharacterInfo)(this)).VtuberNumericSkillId.GetHashCode();
						goto IL_06c6;
					}
					IL_052e:
					num = 1;
					continue;
					IL_032f:
					num = 26;
					continue;
					IL_0632:
					num = 13;
					continue;
					IL_0253:
					num = 10;
					continue;
					IL_013c:
					num = 20;
					continue;
					IL_0248:
					num = 23;
					continue;
					IL_04f9:
					num = 8;
					continue;
					IL_06d1:
					num = 40;
					continue;
					IL_02f3:
					num = 25;
					continue;
					IL_02b0:
					num = 14;
					continue;
					IL_06c6:
					num = 32;
					continue;
					IL_03e1:
					num = 6;
					continue;
					IL_0476:
					num = 15;
					continue;
					IL_0378:
					num = 11;
					continue;
					IL_0383:
					num = 41;
					continue;
					IL_0539:
					num = 39;
					continue;
					IL_06dc:
					num = 19;
					continue;
					IL_05ee:
					num = 31;
					continue;
					IL_04d1:
					num = 36;
					continue;
					IL_019a:
					num = 30;
					continue;
					IL_01d0:
					num = 17;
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
						goto __obf_state_614_default;
			__obf_state_614_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterInfo)(this)).RestId));
				goto IL_0850;
			__obf_state_614_6:
				if (((ZoneCultivateCharacterInfo)(this)).FormInTeam != 0)
				{
					goto __obf_state_614_33;
				}
				goto IL_044d;
			__obf_state_614_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)152)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterInfo)(this)).DateId));
				goto IL_05da;
			__obf_state_614_default:
				if (((ZoneCultivateCharacterInfo)(this)).IpId != 0)
				{
					goto __obf_state_614_36;
				}
				goto IL_0883;
			__obf_state_614_42:
				if (((ZoneCultivateCharacterInfo)(this)).ScheduleType != 0)
				{
					goto __obf_state_614_26;
				}
				goto IL_028e;
			__obf_state_614_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(128))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterInfo)(this)).StarLevel));
				goto IL_00c1;
			__obf_state_614_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterInfo)(this)).OverPressureTimes));
				goto IL_080b;
			__obf_state_614_23:
				if (((ZoneCultivateCharacterInfo)(this)).LikeToOwner != 0)
				{
					goto __obf_state_614_35;
				}
				goto IL_010c;
			__obf_state_614_37:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterInfo)(this)).Pressure));
				goto IL_04f3;
			__obf_state_614_28:
				if (((ZoneCultivateCharacterInfo)(this)).FavorLevel != 0)
				{
					goto __obf_state_614_12;
				}
				goto IL_085b;
			__obf_state_614_34:
				if (((ZoneCultivateCharacterInfo)(this)).OverPressureTimes != 0)
				{
					goto __obf_state_614_2;
				}
				goto IL_080b;
			__obf_state_614_33:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(112))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterInfo)(this)).FormInTeam));
				goto IL_044d;
			__obf_state_614_36:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterInfo)(this)).IpId));
				goto IL_0883;
			__obf_state_614_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(120))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterInfo)(this)).FavorLevel));
				goto IL_085b;
			__obf_state_614_11:
				((RepeatedField<IntKV>)(attrList_)).WriteTo(ref output, (FieldCodec<IntKV>)(_repeated_attrList_codec));
				((RepeatedField<IntKV>)(specialList_)).WriteTo(ref output, (FieldCodec<IntKV>)(_repeated_specialList_codec));
				((RepeatedField<ZoneCultivateCharacterStatusInfo>)(statusList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateCharacterStatusInfo>)(_repeated_statusList_codec));
				((RepeatedField<ZoneCultivateCharacterLikeInfo>)(likeToCharacterList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateCharacterLikeInfo>)(_repeated_likeToCharacterList_codec));
				((RepeatedField<ZoneCultivateScheduleLockStateInfo>)(scheduleLockStateList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateScheduleLockStateInfo>)(_repeated_scheduleLockStateList_codec));
				((RepeatedField<PlayerVtuberBattleCharacterInfoMsg>)(battleCharacterList_)).WriteTo(ref output, (FieldCodec<PlayerVtuberBattleCharacterInfoMsg>)(_repeated_battleCharacterList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_614_1;
				}
				return;
			__obf_state_614_24:
				if (((ZoneCultivateCharacterInfo)(this)).TrainId != 0)
				{
					goto __obf_state_614_10;
				}
				goto IL_0463;
			__obf_state_614_32:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterInfo)(this)).StoryId));
				goto IL_0712;
			__obf_state_614_14:
				if (((ZoneCultivateCharacterInfo)(this)).DateId != 0)
				{
					goto __obf_state_614_19;
				}
				goto IL_05da;
			__obf_state_614_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(136))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterInfo)(this)).LogicLevel));
				goto IL_014d;
			__obf_state_614_3:
				if (((ZoneCultivateCharacterInfo)(this)).PendantUnlocked != 0)
				{
					goto __obf_state_614_30;
				}
				goto IL_06b4;
			__obf_state_614_29:
				if (((ZoneCultivateCharacterInfo)(this)).HasLocalHappening != 0)
				{
					goto __obf_state_614_15;
				}
				goto IL_08e4;
			__obf_state_614_7:
				if (((ZoneCultivateCharacterInfo)(this)).LogicLevel != 0)
				{
					goto __obf_state_614_20;
				}
				goto IL_014d;
			__obf_state_614_17:
				if (((ZoneCultivateCharacterInfo)(this)).ShowPos != 0)
				{
					goto __obf_state_614_21;
				}
				goto IL_040c;
			__obf_state_614_18:
				if (((ZoneCultivateCharacterInfo)(this)).IsLeader != 0)
				{
					goto __obf_state_614_13;
				}
				goto IL_01dd;
			__obf_state_614_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_614_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterInfo)(this)).IsLeader));
				goto IL_01dd;
			__obf_state_614_35:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterInfo)(this)).LikeToOwner));
				goto IL_010c;
			__obf_state_614_31:
				if (((ZoneCultivateCharacterInfo)(this)).StoryId != 0)
				{
					goto __obf_state_614_32;
				}
				goto IL_0712;
			__obf_state_614_26:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterInfo)(this)).ScheduleType));
				goto IL_028e;
			__obf_state_614_38:
				if (((ZoneCultivateCharacterInfo)(this)).StarLevel != 0)
				{
					goto __obf_state_614_4;
				}
				goto IL_00c1;
			__obf_state_614_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)160)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterInfo)(this)).HasLocalHappening));
				goto IL_08e4;
			__obf_state_614_30:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(144))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterInfo)(this)).PendantUnlocked));
				goto IL_06b4;
			__obf_state_614_41:
				if (((ZoneCultivateCharacterInfo)(this)).VtuberNumericSkillId != 0)
				{
					goto __obf_state_614_40;
				}
				goto IL_01e8;
			__obf_state_614_5:
				if (((ZoneCultivateCharacterInfo)(this)).Pressure != 0)
				{
					goto __obf_state_614_37;
				}
				goto IL_04f3;
			__obf_state_614_9:
				if (((ZoneCultivateCharacterInfo)(this)).RestId != 0)
				{
					goto __obf_state_614_16;
				}
				goto IL_0850;
			__obf_state_614_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterInfo)(this)).LiveId));
				goto IL_02ae;
			__obf_state_614_22:
				if (((ZoneCultivateCharacterInfo)(this)).IsHost != 0)
				{
					goto __obf_state_614_43;
				}
				goto IL_07b0;
			__obf_state_614_43:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterInfo)(this)).IsHost));
				goto IL_07b0;
			__obf_state_614_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((537900291), (537900387)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterInfo)(this)).ShowPos));
				goto IL_040c;
			__obf_state_614_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterInfo)(this)).TrainId));
				goto IL_0463;
			__obf_state_614_39:
				if (((ZoneCultivateCharacterInfo)(this)).PressureMax != 0)
				{
					goto __obf_state_614_27;
				}
				goto IL_0548;
			__obf_state_614_27:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterInfo)(this)).PressureMax));
				goto IL_0548;
			__obf_state_614_8:
				if (((ZoneCultivateCharacterInfo)(this)).LiveId != 0)
				{
					goto __obf_state_614_0;
				}
				goto IL_02ae;
			__obf_state_614_40:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(168))), (((byte)(1))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterInfo)(this)).VtuberNumericSkillId));
					goto IL_01e8;
				}
			IL_04f3:
				goto __obf_state_614_42;
			IL_0548:
				goto __obf_state_614_34;
			IL_07b0:
				goto __obf_state_614_5;
			IL_02ae:
				goto __obf_state_614_24;
			IL_0850:
				goto __obf_state_614_39;
			IL_010c:
				goto __obf_state_614_18;
			IL_01e8:
				goto __obf_state_614_11;
			IL_080b:
				goto __obf_state_614_23;
			IL_00c1:
				goto __obf_state_614_7;
			IL_01dd:
				goto __obf_state_614_17;
			IL_040c:
				goto __obf_state_614_31;
			IL_044d:
				goto __obf_state_614_28;
			IL_028e:
				goto __obf_state_614_8;
			IL_08e4:
				goto __obf_state_614_41;
			IL_06b4:
				goto __obf_state_614_14;
			IL_014d:
				goto __obf_state_614_3;
			IL_0712:
				goto __obf_state_614_6;
			IL_0883:
				goto __obf_state_614_22;
			IL_0463:
				goto __obf_state_614_9;
			IL_05da:
				goto __obf_state_614_29;
			IL_085b:
				goto __obf_state_614_38;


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
				case 3:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterInfo)(this)).HasLocalHappening))));
					goto IL_0343;
				case 29:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterInfo)(this)).ShowPos))));
					goto IL_036e;
				case 39:
					num2 += ((RepeatedField<IntKV>)(attrList_)).CalculateSize((FieldCodec<IntKV>)(_repeated_attrList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<IntKV>)(specialList_)).CalculateSize((FieldCodec<IntKV>)(_repeated_specialList_codec))));
					num2 += ((RepeatedField<ZoneCultivateCharacterStatusInfo>)(statusList_)).CalculateSize((FieldCodec<ZoneCultivateCharacterStatusInfo>)(_repeated_statusList_codec));
					num2 += ((RepeatedField<ZoneCultivateCharacterLikeInfo>)(likeToCharacterList_)).CalculateSize((FieldCodec<ZoneCultivateCharacterLikeInfo>)(_repeated_likeToCharacterList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneCultivateScheduleLockStateInfo>)(scheduleLockStateList_)).CalculateSize((FieldCodec<ZoneCultivateScheduleLockStateInfo>)(_repeated_scheduleLockStateList_codec))));
					num2 += ((RepeatedField<PlayerVtuberBattleCharacterInfoMsg>)(battleCharacterList_)).CalculateSize((FieldCodec<PlayerVtuberBattleCharacterInfoMsg>)(_repeated_battleCharacterList_codec));
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 20:
					if (((ZoneCultivateCharacterInfo)(this)).LiveId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0876;
				case 15:
					if (((ZoneCultivateCharacterInfo)(this)).PendantUnlocked != 0)
					{
						num = 1;
						continue;
					}
					goto IL_05a6;
				case 10:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 16:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterInfo)(this)).IsHost))));
					goto IL_0680;
				case 35:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterInfo)(this)).FormInTeam))));
					goto IL_0838;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterInfo)(this)).PressureMax));
					goto IL_0590;
				case 23:
					if (((ZoneCultivateCharacterInfo)(this)).ShowPos != 0)
					{
						num = 29;
						continue;
					}
					goto IL_036e;
				case 24:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterInfo)(this)).Pressure))));
					goto IL_04f7;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterInfo)(this)).LiveId));
					goto IL_0876;
				case 7:
					if (((ZoneCultivateCharacterInfo)(this)).HasLocalHappening != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0343;
				case 41:
					if (((ZoneCultivateCharacterInfo)(this)).LogicLevel != 0)
					{
						num = 21;
						continue;
					}
					goto IL_07e8;
				case 42:
					if (((ZoneCultivateCharacterInfo)(this)).VtuberNumericSkillId != 0)
					{
						num = 28;
						continue;
					}
					goto IL_03a1;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneCultivateCharacterInfo)(this)).IpId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_079c;
				case 21:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterInfo)(this)).LogicLevel));
					goto IL_07e8;
				case 8:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterInfo)(this)).StarLevel))));
					goto IL_08a2;
				case 9:
					if (((ZoneCultivateCharacterInfo)(this)).DateId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_02fd;
				case 32:
					if (((ZoneCultivateCharacterInfo)(this)).TrainId != 0)
					{
						num = 43;
						continue;
					}
					goto IL_00ed;
				case 27:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterInfo)(this)).FavorLevel))));
					goto IL_07fe;
				case 43:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterInfo)(this)).TrainId));
					goto IL_00ed;
				case 19:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterInfo)(this)).RestId))));
					goto IL_0859;
				case 13:
					if (((ZoneCultivateCharacterInfo)(this)).OverPressureTimes != 0)
					{
						num = 38;
						continue;
					}
					goto IL_034e;
				case 38:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterInfo)(this)).OverPressureTimes));
					goto IL_034e;
				case 26:
					if (((ZoneCultivateCharacterInfo)(this)).LikeToOwner != 0)
					{
						num = 22;
						continue;
					}
					goto IL_04ec;
				case 25:
					if (((ZoneCultivateCharacterInfo)(this)).PressureMax != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0590;
				case 33:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterInfo)(this)).StoryId))))));
					goto IL_059b;
				case 31:
					if (((ZoneCultivateCharacterInfo)(this)).IsLeader != 0)
					{
						num = 14;
						continue;
					}
					goto IL_084e;
				case 2:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterInfo)(this)).DateId));
					goto IL_02fd;
				case 36:
					if (((ZoneCultivateCharacterInfo)(this)).RestId != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0859;
				case 37:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterInfo)(this)).ScheduleType))));
					goto IL_038b;
				case 22:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterInfo)(this)).LikeToOwner));
					goto IL_04ec;
				case 18:
					if (((ZoneCultivateCharacterInfo)(this)).StarLevel != 0)
					{
						num = 8;
						continue;
					}
					goto IL_08a2;
				case 11:
					if (((ZoneCultivateCharacterInfo)(this)).ScheduleType != 0)
					{
						num = 37;
						continue;
					}
					goto IL_038b;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterInfo)(this)).IpId));
					goto IL_079c;
				case 12:
					if (((ZoneCultivateCharacterInfo)(this)).StoryId != 0)
					{
						num = 33;
						continue;
					}
					goto IL_059b;
				case 28:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterInfo)(this)).VtuberNumericSkillId))));
					goto IL_03a1;
				case 17:
					if (((ZoneCultivateCharacterInfo)(this)).Pressure != 0)
					{
						num = 24;
						continue;
					}
					goto IL_04f7;
				case 14:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterInfo)(this)).IsLeader));
					goto IL_084e;
				case 30:
					if (((ZoneCultivateCharacterInfo)(this)).FavorLevel != 0)
					{
						num = 27;
						continue;
					}
					goto IL_07fe;
				case 40:
					if (((ZoneCultivateCharacterInfo)(this)).FormInTeam != 0)
					{
						num = 35;
						continue;
					}
					goto IL_0838;
				case 34:
					if (((ZoneCultivateCharacterInfo)(this)).IsHost != 0)
					{
						num = 16;
						continue;
					}
					goto IL_0680;
				case 1:
					{
						num2 += 2 + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterInfo)(this)).PendantUnlocked));
						goto IL_05a6;
					}
					IL_04f7:
					num = 11;
					continue;
					IL_0590:
					num = 13;
					continue;
					IL_0838:
					num = 30;
					continue;
					IL_038b:
					num = 20;
					continue;
					IL_0680:
					num = 17;
					continue;
					IL_084e:
					num = 23;
					continue;
					IL_059b:
					num = 40;
					continue;
					IL_04ec:
					num = 31;
					continue;
					IL_036e:
					num = 12;
					continue;
					IL_034e:
					num = 26;
					continue;
					IL_0859:
					num = 25;
					continue;
					IL_07fe:
					num = 18;
					continue;
					IL_05a6:
					num = 9;
					continue;
					IL_00ed:
					num = 36;
					continue;
					IL_02fd:
					num = 7;
					continue;
					IL_08a2:
					num = 41;
					continue;
					IL_079c:
					num = 34;
					continue;
					IL_0876:
					num = 32;
					continue;
					IL_03a1:
					num = 39;
					continue;
					IL_07e8:
					num = 15;
					continue;
					IL_0343:
					num = 42;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCharacterInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_615_default;
			__obf_state_615_33:
				((ZoneCultivateCharacterInfo)(this)).PendantUnlocked = (((ZoneCultivateCharacterInfo)(other)).PendantUnlocked);
				goto IL_0342;
			__obf_state_615_23:
				((ZoneCultivateCharacterInfo)(this)).OverPressureTimes = (((ZoneCultivateCharacterInfo)(other)).OverPressureTimes);
				goto IL_0181;
			__obf_state_615_42:
				if (((ZoneCultivateCharacterInfo)(other)).ShowPos != 0)
				{
					goto __obf_state_615_40;
				}
				goto IL_0433;
			__obf_state_615_34:
				((ZoneCultivateCharacterInfo)(this)).FormInTeam = (((ZoneCultivateCharacterInfo)(other)).FormInTeam);
				goto IL_0297;
			__obf_state_615_30:
				if (((ZoneCultivateCharacterInfo)(other)).DateId != 0)
				{
					goto __obf_state_615_4;
				}
				goto IL_01f6;
			__obf_state_615_35:
				if (((ZoneCultivateCharacterInfo)(other)).IsHost != 0)
				{
					goto __obf_state_615_3;
				}
				goto IL_02e6;
			__obf_state_615_28:
				if (((ZoneCultivateCharacterInfo)(other)).StoryId != 0)
				{
					goto __obf_state_615_18;
				}
				goto IL_02db;
			__obf_state_615_40:
				((ZoneCultivateCharacterInfo)(this)).ShowPos = (((ZoneCultivateCharacterInfo)(other)).ShowPos);
				goto IL_0433;
			__obf_state_615_38:
				if (((ZoneCultivateCharacterInfo)(other)).ScheduleType != 0)
				{
					goto __obf_state_615_32;
				}
				goto IL_024e;
			__obf_state_615_2:
				if (((ZoneCultivateCharacterInfo)(other)).LiveId != 0)
				{
					goto __obf_state_615_9;
				}
				goto IL_0264;
			__obf_state_615_26:
				((ZoneCultivateCharacterInfo)(this)).FavorLevel = (((ZoneCultivateCharacterInfo)(other)).FavorLevel);
				goto IL_0645;
			__obf_state_615_36:
				if (((ZoneCultivateCharacterInfo)(other)).RestId != 0)
				{
					goto __obf_state_615_37;
				}
				goto IL_063a;
			__obf_state_615_8:
				if (((ZoneCultivateCharacterInfo)(other)).VtuberNumericSkillId != 0)
				{
					goto __obf_state_615_25;
				}
				goto IL_02d0;
			__obf_state_615_18:
				((ZoneCultivateCharacterInfo)(this)).StoryId = (((ZoneCultivateCharacterInfo)(other)).StoryId);
				goto IL_02db;
			__obf_state_615_1:
				((ZoneCultivateCharacterInfo)(this)).TrainId = (((ZoneCultivateCharacterInfo)(other)).TrainId);
				goto IL_04b8;
			__obf_state_615_default:
				if (((ZoneCultivateCharacterInfo)(other)).IpId != 0)
				{
					goto __obf_state_615_6;
				}
				goto IL_0546;
			__obf_state_615_20:
				if (((ZoneCultivateCharacterInfo)(other)).PressureMax != 0)
				{
					goto __obf_state_615_21;
				}
				goto IL_0498;
			__obf_state_615_22:
				if (((ZoneCultivateCharacterInfo)(other)).FormInTeam != 0)
				{
					goto __obf_state_615_34;
				}
				goto IL_0297;
			__obf_state_615_14:
				((ZoneCultivateCharacterInfo)(this)).HasLocalHappening = (((ZoneCultivateCharacterInfo)(other)).HasLocalHappening);
				goto IL_027a;
			__obf_state_615_32:
				((ZoneCultivateCharacterInfo)(this)).ScheduleType = (((ZoneCultivateCharacterInfo)(other)).ScheduleType);
				goto IL_024e;
			__obf_state_615_4:
				((ZoneCultivateCharacterInfo)(this)).DateId = (((ZoneCultivateCharacterInfo)(other)).DateId);
				goto IL_01f6;
			__obf_state_615_37:
				((ZoneCultivateCharacterInfo)(this)).RestId = (((ZoneCultivateCharacterInfo)(other)).RestId);
				goto IL_063a;
			__obf_state_615_19:
				((ZoneCultivateCharacterInfo)(this)).Pressure = (((ZoneCultivateCharacterInfo)(other)).Pressure);
				goto IL_02c5;
			__obf_state_615_0:
				if (((ZoneCultivateCharacterInfo)(other)).HasLocalHappening != 0)
				{
					goto __obf_state_615_14;
				}
				goto IL_027a;
			__obf_state_615_41:
				if (((ZoneCultivateCharacterInfo)(other)).OverPressureTimes != 0)
				{
					goto __obf_state_615_23;
				}
				goto IL_0181;
			__obf_state_615_5:
				if (((ZoneCultivateCharacterInfo)(other)).LikeToOwner != 0)
				{
					goto __obf_state_615_24;
				}
				goto IL_05dc;
			__obf_state_615_9:
				((ZoneCultivateCharacterInfo)(this)).LiveId = (((ZoneCultivateCharacterInfo)(other)).LiveId);
				goto IL_0264;
			__obf_state_615_15:
				if (((ZoneCultivateCharacterInfo)(other)).FavorLevel != 0)
				{
					goto __obf_state_615_26;
				}
				goto IL_0645;
			__obf_state_615_10:
				((ZoneCultivateCharacterInfo)(this)).LogicLevel = (((ZoneCultivateCharacterInfo)(other)).LogicLevel);
				goto IL_0159;
			__obf_state_615_6:
				((ZoneCultivateCharacterInfo)(this)).IpId = (((ZoneCultivateCharacterInfo)(other)).IpId);
				goto IL_0546;
			__obf_state_615_29:
				if (((ZoneCultivateCharacterInfo)(other)).PendantUnlocked != 0)
				{
					goto __obf_state_615_33;
				}
				goto IL_0342;
			__obf_state_615_16:
				if (((ZoneCultivateCharacterInfo)(other)).StarLevel != 0)
				{
					goto __obf_state_615_7;
				}
				goto IL_026f;
			__obf_state_615_21:
				((ZoneCultivateCharacterInfo)(this)).PressureMax = (((ZoneCultivateCharacterInfo)(other)).PressureMax);
				goto IL_0498;
			__obf_state_615_13:
				if (((ZoneCultivateCharacterInfo)(other)).LogicLevel != 0)
				{
					goto __obf_state_615_10;
				}
				goto IL_0159;
			__obf_state_615_7:
				((ZoneCultivateCharacterInfo)(this)).StarLevel = (((ZoneCultivateCharacterInfo)(other)).StarLevel);
				goto IL_026f;
			__obf_state_615_39:
				((ZoneCultivateCharacterInfo)(this)).IsLeader = (((ZoneCultivateCharacterInfo)(other)).IsLeader);
				goto IL_01eb;
			__obf_state_615_17:
				if (((ZoneCultivateCharacterInfo)(other)).TrainId != 0)
				{
					goto __obf_state_615_1;
				}
				goto IL_04b8;
			__obf_state_615_12:
				if (((ZoneCultivateCharacterInfo)(other)).IsLeader != 0)
				{
					goto __obf_state_615_39;
				}
				goto IL_01eb;
			__obf_state_615_24:
				((ZoneCultivateCharacterInfo)(this)).LikeToOwner = (((ZoneCultivateCharacterInfo)(other)).LikeToOwner);
				goto IL_05dc;
			__obf_state_615_3:
				((ZoneCultivateCharacterInfo)(this)).IsHost = (((ZoneCultivateCharacterInfo)(other)).IsHost);
				goto IL_02e6;
			__obf_state_615_31:
				if (((ZoneCultivateCharacterInfo)(other)).Pressure != 0)
				{
					goto __obf_state_615_19;
				}
				goto IL_02c5;
			__obf_state_615_25:
				((ZoneCultivateCharacterInfo)(this)).VtuberNumericSkillId = (((ZoneCultivateCharacterInfo)(other)).VtuberNumericSkillId);
				goto IL_02d0;
			__obf_state_615_11:
				{
					((RepeatedField<IntKV>)(attrList_)).Add((IEnumerable<IntKV>)(other.attrList_));
					((RepeatedField<IntKV>)(specialList_)).Add((IEnumerable<IntKV>)(other.specialList_));
					((RepeatedField<ZoneCultivateCharacterStatusInfo>)(statusList_)).Add((IEnumerable<ZoneCultivateCharacterStatusInfo>)(other.statusList_));
					((RepeatedField<ZoneCultivateCharacterLikeInfo>)(likeToCharacterList_)).Add((IEnumerable<ZoneCultivateCharacterLikeInfo>)(other.likeToCharacterList_));
					((RepeatedField<ZoneCultivateScheduleLockStateInfo>)(scheduleLockStateList_)).Add((IEnumerable<ZoneCultivateScheduleLockStateInfo>)(other.scheduleLockStateList_));
					((RepeatedField<PlayerVtuberBattleCharacterInfoMsg>)(battleCharacterList_)).Add((IEnumerable<PlayerVtuberBattleCharacterInfoMsg>)(other.battleCharacterList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0433:
				goto __obf_state_615_28;
			IL_024e:
				goto __obf_state_615_2;
			IL_01eb:
				goto __obf_state_615_42;
			IL_026f:
				goto __obf_state_615_13;
			IL_02db:
				goto __obf_state_615_22;
			IL_0159:
				goto __obf_state_615_29;
			IL_0181:
				goto __obf_state_615_5;
			IL_05dc:
				goto __obf_state_615_12;
			IL_02e6:
				goto __obf_state_615_31;
			IL_02c5:
				goto __obf_state_615_38;
			IL_027a:
				goto __obf_state_615_8;
			IL_01f6:
				goto __obf_state_615_0;
			IL_0498:
				goto __obf_state_615_41;
			IL_0546:
				goto __obf_state_615_35;
			IL_04b8:
				goto __obf_state_615_36;
			IL_0297:
				goto __obf_state_615_15;
			IL_02d0:
				goto __obf_state_615_11;
			IL_063a:
				goto __obf_state_615_20;
			IL_0645:
				goto __obf_state_615_16;
			IL_0342:
				goto __obf_state_615_30;
			IL_0264:
				goto __obf_state_615_17;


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
				int num = 30;
				while (true)
				{
					switch (num)
					{
					case 43:
						((ZoneCultivateCharacterInfo)(this)).DateId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 39:
						((ZoneCultivateCharacterInfo)(this)).ScheduleType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						((ZoneCultivateCharacterInfo)(this)).LikeToOwner = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						num = ((num2 <= (uint)ExprUtility.Multiply((-35779707), (369167466))) ? 33 : 57);
						continue;
					case 0:
						((RepeatedField<IntKV>)(specialList_)).AddEntriesFrom(ref input, (FieldCodec<IntKV>)(_repeated_specialList_codec));
						break;
					case 18:
						if (num2 != (uint)ExprUtility.Add((1918948885), (-1918948627)))
						{
							goto IL_0258;
						}
						num = 0;
						continue;
					case 13:
						((ZoneCultivateCharacterInfo)(this)).VtuberNumericSkillId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 30:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 58;
						continue;
					case 5:
						num = ((num2 > (uint)ExprUtility.Add((-1954998829), (1954998973))) ? 45 : 61);
						continue;
					case 64:
						num = ((num2 != (uint)16) ? 1 : 65);
						continue;
					default:
						num = ((num2 > (uint)104) ? 22 : 14);
						continue;
					case 24:
						num = ((num2 != (uint)250) ? 18 : 6);
						continue;
					case 33:
						num = ((num2 != (uint)266) ? 60 : 38);
						continue;
					case 21:
						((ZoneCultivateCharacterInfo)(this)).LiveId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 36:
						((ZoneCultivateCharacterInfo)(this)).PendantUnlocked = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 44:
						if (num2 == (uint)72)
						{
							num = 32;
							continue;
						}
						goto IL_0258;
					case 52:
						((ZoneCultivateCharacterInfo)(this)).IsLeader = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						num = ((num2 <= (uint)(258)) ? 54 : 9);
						continue;
					case 3:
						num = ((num2 > (uint)(128)) ? 5 : 35);
						continue;
					case 40:
						((ZoneCultivateCharacterInfo)(this)).StoryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 51:
						if (num2 != (uint)(290))
						{
							goto IL_0258;
						}
						num = 62;
						continue;
					case 10:
						num = ((num2 != (uint)(40)) ? 8 : 21);
						continue;
					case 60:
						if (num2 != (uint)ExprUtility.Multiply((-35779707), (369167466)))
						{
							goto IL_0258;
						}
						num = 28;
						continue;
					case 31:
						if (num2 != (uint)ExprUtility.Multiply((1057169443), (1866974592)))
						{
							goto IL_0258;
						}
						num = 48;
						continue;
					case 15:
						if (num2 != (uint)104)
						{
							goto IL_0258;
						}
						num = 40;
						continue;
					case 50:
						num = ((num2 != (uint)80) ? 25 : 17);
						continue;
					case 29:
						num = ((num2 <= (uint)(88)) ? 50 : 20);
						continue;
					case 46:
						((ZoneCultivateCharacterInfo)(this)).RestId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 53:
						((ZoneCultivateCharacterInfo)(this)).TrainId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 63:
						num = ((num2 == (uint)ExprUtility.Add((-171522565), (171522685))) ? 2 : 31);
						continue;
					case 48:
						((ZoneCultivateCharacterInfo)(this)).StarLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 35:
						num = ((num2 != (uint)(112)) ? 63 : 4);
						continue;
					case 65:
						((ZoneCultivateCharacterInfo)(this)).IsHost = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						num = ((num2 == (uint)(537900291 ^ 0x200FB563)) ? 37 : 15);
						continue;
					case 1:
						if (num2 == (uint)(24))
						{
							num = 42;
							continue;
						}
						goto IL_0258;
					case 4:
						((ZoneCultivateCharacterInfo)(this)).FormInTeam = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						num = ((num2 != (uint)8) ? 64 : 11);
						continue;
					case 49:
						((ZoneCultivateCharacterInfo)(this)).LogicLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 26:
						((RepeatedField<ZoneCultivateScheduleLockStateInfo>)(scheduleLockStateList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateScheduleLockStateInfo>)(_repeated_scheduleLockStateList_codec));
						break;
					case 25:
						if (num2 == (uint)(88))
						{
							num = 52;
							continue;
						}
						goto IL_0258;
					case 11:
						((ZoneCultivateCharacterInfo)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 45:
						num = ((num2 == (uint)152) ? 43 : 23);
						continue;
					case 54:
						num = ((num2 != (uint)(168)) ? 24 : 13);
						continue;
					case 6:
						((RepeatedField<IntKV>)(attrList_)).AddEntriesFrom(ref input, (FieldCodec<IntKV>)(_repeated_attrList_codec));
						break;
					case 19:
						num = ((num2 > (uint)72) ? 29 : 55);
						continue;
					case 28:
						((RepeatedField<ZoneCultivateCharacterLikeInfo>)(likeToCharacterList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateCharacterLikeInfo>)(_repeated_likeToCharacterList_codec));
						break;
					case 22:
						num = ((num2 > (uint)160) ? 12 : 3);
						continue;
					case 37:
						((ZoneCultivateCharacterInfo)(this)).ShowPos = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_0258;
						}
						num = 53;
						continue;
					case 57:
						num = ((num2 != (uint)282) ? 51 : 26);
						continue;
					case 32:
						((ZoneCultivateCharacterInfo)(this)).OverPressureTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 56:
						((ZoneCultivateCharacterInfo)(this)).PressureMax = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((ZoneCultivateCharacterInfo)(this)).FavorLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 42:
						((ZoneCultivateCharacterInfo)(this)).Pressure = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 62:
						((RepeatedField<PlayerVtuberBattleCharacterInfoMsg>)(battleCharacterList_)).AddEntriesFrom(ref input, (FieldCodec<PlayerVtuberBattleCharacterInfoMsg>)(_repeated_battleCharacterList_codec));
						break;
					case 55:
						num = ((num2 == (uint)56) ? 46 : 27);
						continue;
					case 38:
						((RepeatedField<ZoneCultivateCharacterStatusInfo>)(statusList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateCharacterStatusInfo>)(_repeated_statusList_codec));
						break;
					case 61:
						num = ((num2 == (uint)ExprUtility.Add((1094467435), (-1094467299))) ? 49 : 7);
						continue;
					case 34:
						num = ((num2 > (uint)(24)) ? 47 : 16);
						continue;
					case 27:
						num = ((num2 != (uint)64) ? 44 : 56);
						continue;
					case 47:
						num = ((num2 == (uint)32) ? 39 : 10);
						continue;
					case 59:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						if (num2 == (uint)(144))
						{
							num = 36;
							continue;
						}
						goto IL_0258;
					case 14:
						num = ((num2 > (uint)(2107430259 ^ 0x7D9CD543)) ? 19 : 34);
						continue;
					case 41:
						((ZoneCultivateCharacterInfo)(this)).HasLocalHappening = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 23:
						{
							if (num2 == (uint)160)
							{
								num = 41;
								continue;
							}
							goto IL_0258;
						}
						IL_0258:
						num = 59;
						continue;
					}
					break;
				}
			}
		}
	}
}
