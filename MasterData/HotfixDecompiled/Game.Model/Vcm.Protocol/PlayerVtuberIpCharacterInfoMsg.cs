namespace Vcm.Protocol
{
	public sealed class PlayerVtuberIpCharacterInfoMsg : IMessage<PlayerVtuberIpCharacterInfoMsg>, IMessage, IEquatable<PlayerVtuberIpCharacterInfoMsg>, IDeepCloneable<PlayerVtuberIpCharacterInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerVtuberIpCharacterInfoMsg> _parser = new MessageParser<PlayerVtuberIpCharacterInfoMsg>(() => new PlayerVtuberIpCharacterInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int VtuberIpIdFieldNumber = 1;

		private int vtuberIpId_;

		public const int CurrentStoryIdFieldNumber = 2;

		private int currentStoryId_;

		public const int CurrentBattleIdFieldNumber = 3;

		private int currentBattleId_;

		public const int FavorabilityExpFieldNumber = 4;

		private int favorabilityExp_;

		public const int UnlockStatusFieldNumber = 5;

		private int unlockStatus_;

		public const int StarLevelFieldNumber = 6;

		private int starLevel_;

		public const int FavorabilityLevelFieldNumber = 7;

		private int favorabilityLevel_;

		public const int LeaderStatusIdFieldNumber = 8;

		private int leaderStatusId_;

		public const int PendantUnlockedFieldNumber = 9;

		private bool pendantUnlocked_;

		public const int NextFavorabilityLevelExpFieldNumber = 10;

		private int nextFavorabilityLevelExp_;

		public const int StoryCharacterListFieldNumber = 11;

		private static readonly FieldCodec<PlayerVtuberStoryCharacterInfoMsg> _repeated_storyCharacterList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<PlayerVtuberStoryCharacterInfoMsg>)(PlayerVtuberStoryCharacterInfoMsg.Parser));

		private readonly RepeatedField<PlayerVtuberStoryCharacterInfoMsg> storyCharacterList_;

		public const int BattleCharacterListFieldNumber = 12;

		private static readonly FieldCodec<PlayerVtuberBattleCharacterInfoMsg> _repeated_battleCharacterList_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<PlayerVtuberBattleCharacterInfoMsg>)(PlayerVtuberBattleCharacterInfoMsg.Parser));

		private readonly RepeatedField<PlayerVtuberBattleCharacterInfoMsg> battleCharacterList_;

		public const int UnlockTimeFieldNumber = 13;

		private long unlockTime_;

		public const int RedPointFieldNumber = 14;

		private int redPoint_;

		public const int InitStatusIdFieldNumber = 15;

		private int initStatusId_;

		public const int AttrListFieldNumber = 21;

		private static readonly FieldCodec<IntKV> _repeated_attrList_codec = FieldCodec.ForMessage(((uint)170), (MessageParser<IntKV>)(IntKV.Parser));

		private readonly RepeatedField<IntKV> attrList_;

		public const int SpecialListFieldNumber = 22;

		private static readonly FieldCodec<IntKV> _repeated_specialList_codec = FieldCodec.ForMessage(((uint)(178)), (MessageParser<IntKV>)(IntKV.Parser));

		private readonly RepeatedField<IntKV> specialList_;

		public const int UnlockCostInfoFieldNumber = 23;

		private CUnlockIPCharacterCost unlockCostInfo_;

		public const int UpgradeCostInfoFieldNumber = 24;

		private IpCharacterLevelCostInfo upgradeCostInfo_;

		public const int FavorRewardInfoFieldNumber = 31;

		private PlayerVtuberFavorRewardMsg favorRewardInfo_;

		public const int PersonalStoryInfoFieldNumber = 32;

		private PlayerVtuberPersonalStoryInfo personalStoryInfo_;

		public const int StoryArchiveFieldNumber = 33;

		private static readonly FieldCodec<ZoneStoryArchiveModuleInfo> _repeated_storyArchive_codec = FieldCodec.ForMessage(((uint)266), (MessageParser<ZoneStoryArchiveModuleInfo>)(ZoneStoryArchiveModuleInfo.Parser));

		private readonly RepeatedField<ZoneStoryArchiveModuleInfo> storyArchive_;

		public const int PersonalRpFieldNumber = 41;

		private int personalRp_;

		[DebuggerNonUserCode]
		public static MessageParser<PlayerVtuberIpCharacterInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[93];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerVtuberIpCharacterInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int VtuberIpId
		{
			get
			{
				return vtuberIpId_;
			}
			set
			{
				vtuberIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CurrentStoryId
		{
			get
			{
				return currentStoryId_;
			}
			set
			{
				currentStoryId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CurrentBattleId
		{
			get
			{
				return currentBattleId_;
			}
			set
			{
				currentBattleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FavorabilityExp
		{
			get
			{
				return favorabilityExp_;
			}
			set
			{
				favorabilityExp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UnlockStatus
		{
			get
			{
				return unlockStatus_;
			}
			set
			{
				unlockStatus_ = value;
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
		public int FavorabilityLevel
		{
			get
			{
				return favorabilityLevel_;
			}
			set
			{
				favorabilityLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LeaderStatusId
		{
			get
			{
				return leaderStatusId_;
			}
			set
			{
				leaderStatusId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool PendantUnlocked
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
		public int NextFavorabilityLevelExp
		{
			get
			{
				return nextFavorabilityLevelExp_;
			}
			set
			{
				nextFavorabilityLevelExp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<PlayerVtuberStoryCharacterInfoMsg> StoryCharacterList => storyCharacterList_;

		[DebuggerNonUserCode]
		public RepeatedField<PlayerVtuberBattleCharacterInfoMsg> BattleCharacterList => battleCharacterList_;

		[DebuggerNonUserCode]
		public long UnlockTime
		{
			get
			{
				return unlockTime_;
			}
			set
			{
				unlockTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RedPoint
		{
			get
			{
				return redPoint_;
			}
			set
			{
				redPoint_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InitStatusId
		{
			get
			{
				return initStatusId_;
			}
			set
			{
				initStatusId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<IntKV> AttrList => attrList_;

		[DebuggerNonUserCode]
		public RepeatedField<IntKV> SpecialList => specialList_;

		[DebuggerNonUserCode]
		public CUnlockIPCharacterCost UnlockCostInfo
		{
			get
			{
				return unlockCostInfo_;
			}
			set
			{
				unlockCostInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public IpCharacterLevelCostInfo UpgradeCostInfo
		{
			get
			{
				return upgradeCostInfo_;
			}
			set
			{
				upgradeCostInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerVtuberFavorRewardMsg FavorRewardInfo
		{
			get
			{
				return favorRewardInfo_;
			}
			set
			{
				favorRewardInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerVtuberPersonalStoryInfo PersonalStoryInfo
		{
			get
			{
				return personalStoryInfo_;
			}
			set
			{
				personalStoryInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneStoryArchiveModuleInfo> StoryArchive => storyArchive_;

		[DebuggerNonUserCode]
		public int PersonalRp
		{
			get
			{
				return personalRp_;
			}
			set
			{
				personalRp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerVtuberIpCharacterInfoMsg()
		{
			storyCharacterList_ = new RepeatedField<PlayerVtuberStoryCharacterInfoMsg>();
			battleCharacterList_ = new RepeatedField<PlayerVtuberBattleCharacterInfoMsg>();
			attrList_ = new RepeatedField<IntKV>();
			specialList_ = new RepeatedField<IntKV>();
			storyArchive_ = new RepeatedField<ZoneStoryArchiveModuleInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public PlayerVtuberIpCharacterInfoMsg(PlayerVtuberIpCharacterInfoMsg other)
		{
			int num = 11;
			PlayerVtuberIpCharacterInfoMsg playerVtuberIpCharacterInfoMsg10 = default;
			PlayerVtuberIpCharacterInfoMsg playerVtuberIpCharacterInfoMsg5 = default;
			PlayerVtuberIpCharacterInfoMsg playerVtuberIpCharacterInfoMsg3 = default;
			PlayerVtuberIpCharacterInfoMsg playerVtuberIpCharacterInfoMsg12 = default;
			object obj8 = default;
			PlayerVtuberIpCharacterInfoMsg playerVtuberIpCharacterInfoMsg8 = default;
			PlayerVtuberIpCharacterInfoMsg playerVtuberIpCharacterInfoMsg11 = default;
			object obj7 = default;
			PlayerVtuberIpCharacterInfoMsg playerVtuberIpCharacterInfoMsg4 = default;
			object obj3 = default;
			PlayerVtuberIpCharacterInfoMsg playerVtuberIpCharacterInfoMsg = default;
			object obj = default;
			while (true)
			{
				PlayerVtuberIpCharacterInfoMsg playerVtuberIpCharacterInfoMsg9;
				object obj6;
				PlayerVtuberIpCharacterInfoMsg playerVtuberIpCharacterInfoMsg6;
				object obj4;
				PlayerVtuberIpCharacterInfoMsg playerVtuberIpCharacterInfoMsg2;
				object obj2;
				PlayerVtuberIpCharacterInfoMsg playerVtuberIpCharacterInfoMsg7;
				object obj5;
				switch (num)
				{
				case 10:
					playerVtuberIpCharacterInfoMsg9 = playerVtuberIpCharacterInfoMsg10;
					obj6 = ((CUnlockIPCharacterCost)(other.unlockCostInfo_)).Clone();
					goto IL_022d;
				case 8:
					playerVtuberIpCharacterInfoMsg6 = playerVtuberIpCharacterInfoMsg5;
					obj4 = null;
					goto IL_027d;
				case 9:
					playerVtuberIpCharacterInfoMsg2 = playerVtuberIpCharacterInfoMsg3;
					obj2 = null;
					goto IL_02a6;
				case 1:
					playerVtuberIpCharacterInfoMsg12.unlockCostInfo_ = (CUnlockIPCharacterCost)obj8;
					if (other.upgradeCostInfo_ == null)
					{
						playerVtuberIpCharacterInfoMsg8 = this;
						num = 2;
					}
					else
					{
						playerVtuberIpCharacterInfoMsg8 = this;
						num = 7;
					}
					continue;
				case 3:
					playerVtuberIpCharacterInfoMsg11.favorRewardInfo_ = (PlayerVtuberFavorRewardMsg)obj7;
					if (other.personalStoryInfo_ == null)
					{
						playerVtuberIpCharacterInfoMsg3 = this;
						num = 9;
					}
					else
					{
						playerVtuberIpCharacterInfoMsg3 = this;
						num = 5;
					}
					continue;
				case 7:
					playerVtuberIpCharacterInfoMsg7 = playerVtuberIpCharacterInfoMsg8;
					obj5 = ((IpCharacterLevelCostInfo)(other.upgradeCostInfo_)).Clone();
					goto IL_0254;
				case 6:
					playerVtuberIpCharacterInfoMsg9 = playerVtuberIpCharacterInfoMsg10;
					obj6 = null;
					goto IL_022d;
				case 2:
					playerVtuberIpCharacterInfoMsg7 = playerVtuberIpCharacterInfoMsg8;
					obj5 = null;
					goto IL_0254;
				case 12:
					playerVtuberIpCharacterInfoMsg6 = playerVtuberIpCharacterInfoMsg5;
					obj4 = ((PlayerVtuberFavorRewardMsg)(other.favorRewardInfo_)).Clone();
					goto IL_027d;
				case 4:
					playerVtuberIpCharacterInfoMsg4.upgradeCostInfo_ = (IpCharacterLevelCostInfo)obj3;
					if (other.favorRewardInfo_ == null)
					{
						playerVtuberIpCharacterInfoMsg5 = this;
						num = 8;
					}
					else
					{
						playerVtuberIpCharacterInfoMsg5 = this;
						num = 12;
					}
					continue;
				case 5:
					playerVtuberIpCharacterInfoMsg2 = playerVtuberIpCharacterInfoMsg3;
					obj2 = ((PlayerVtuberPersonalStoryInfo)(other.personalStoryInfo_)).Clone();
					goto IL_02a6;
				case 0:
					{
						playerVtuberIpCharacterInfoMsg.personalStoryInfo_ = (PlayerVtuberPersonalStoryInfo)obj;
						storyArchive_ = ((RepeatedField<ZoneStoryArchiveModuleInfo>)(other.storyArchive_)).Clone();
						personalRp_ = other.personalRp_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_02a6:
					obj = obj2;
					playerVtuberIpCharacterInfoMsg = playerVtuberIpCharacterInfoMsg2;
					num = 0;
					continue;
					IL_0254:
					obj3 = obj5;
					playerVtuberIpCharacterInfoMsg4 = playerVtuberIpCharacterInfoMsg7;
					num = 4;
					continue;
					IL_027d:
					obj7 = obj4;
					playerVtuberIpCharacterInfoMsg11 = playerVtuberIpCharacterInfoMsg6;
					num = 3;
					continue;
					IL_022d:
					obj8 = obj6;
					playerVtuberIpCharacterInfoMsg12 = playerVtuberIpCharacterInfoMsg9;
					num = 1;
					continue;
				}
				this..ctor();
				vtuberIpId_ = other.vtuberIpId_;
				currentStoryId_ = other.currentStoryId_;
				currentBattleId_ = other.currentBattleId_;
				favorabilityExp_ = other.favorabilityExp_;
				unlockStatus_ = other.unlockStatus_;
				starLevel_ = other.starLevel_;
				favorabilityLevel_ = other.favorabilityLevel_;
				leaderStatusId_ = other.leaderStatusId_;
				pendantUnlocked_ = other.pendantUnlocked_;
				nextFavorabilityLevelExp_ = other.nextFavorabilityLevelExp_;
				storyCharacterList_ = ((RepeatedField<PlayerVtuberStoryCharacterInfoMsg>)(other.storyCharacterList_)).Clone();
				battleCharacterList_ = ((RepeatedField<PlayerVtuberBattleCharacterInfoMsg>)(other.battleCharacterList_)).Clone();
				unlockTime_ = other.unlockTime_;
				redPoint_ = other.redPoint_;
				initStatusId_ = other.initStatusId_;
				attrList_ = ((RepeatedField<IntKV>)(other.attrList_)).Clone();
				specialList_ = ((RepeatedField<IntKV>)(other.specialList_)).Clone();
				if (other.unlockCostInfo_ == null)
				{
					playerVtuberIpCharacterInfoMsg10 = this;
					num = 6;
				}
				else
				{
					playerVtuberIpCharacterInfoMsg10 = this;
					num = 10;
				}
			}
		}

		[DebuggerNonUserCode]
		public PlayerVtuberIpCharacterInfoMsg Clone()
		{
			return new PlayerVtuberIpCharacterInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerVtuberIpCharacterInfoMsg)(this)).Equals((PlayerVtuberIpCharacterInfoMsg)(other as PlayerVtuberIpCharacterInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerVtuberIpCharacterInfoMsg other)
		{
			int num = ((other == null) ? 44 : 13);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 21:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 32:
					return (byte)(0) != 0;
				case 18:
					num = ((((PlayerVtuberIpCharacterInfoMsg)(this)).CurrentStoryId != ((PlayerVtuberIpCharacterInfoMsg)(other)).CurrentStoryId) ? 37 : 15);
					break;
				case 33:
					num = ((((PlayerVtuberIpCharacterInfoMsg)(this)).FavorabilityLevel == ((PlayerVtuberIpCharacterInfoMsg)(other)).FavorabilityLevel) ? 30 : 47);
					break;
				case 16:
					return (byte)(0) != 0;
				case 34:
					return (byte)(0) != 0;
				case 36:
					num = ((!((RepeatedField<PlayerVtuberBattleCharacterInfoMsg>)(battleCharacterList_)).Equals((RepeatedField<PlayerVtuberBattleCharacterInfoMsg>)(other.battleCharacterList_))) ? 34 : 42);
					break;
				case 43:
					num = ((!object.Equals(((PlayerVtuberIpCharacterInfoMsg)(this)).UnlockCostInfo, ((PlayerVtuberIpCharacterInfoMsg)(other)).UnlockCostInfo)) ? 14 : 41);
					break;
				default:
					return (byte)(0) != 0;
				case 26:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					return (byte)(0) != 0;
				case 37:
					return (byte)(0) != 0;
				case 48:
					return (byte)(0) != 0;
				case 20:
					num = ((((PlayerVtuberIpCharacterInfoMsg)(this)).PersonalRp != ((PlayerVtuberIpCharacterInfoMsg)(other)).PersonalRp) ? 26 : 8);
					break;
				case 39:
					num = (object.Equals(((PlayerVtuberIpCharacterInfoMsg)(this)).PersonalStoryInfo, ((PlayerVtuberIpCharacterInfoMsg)(other)).PersonalStoryInfo) ? 11 : 31);
					break;
				case 0:
					return (byte)(0) != 0;
				case 28:
					return (byte)(0) != 0;
				case 45:
					return (byte)(0) != 0;
				case 19:
					return (byte)(0) != 0;
				case 23:
					num = (((RepeatedField<IntKV>)(specialList_)).Equals((RepeatedField<IntKV>)(other.specialList_)) ? 43 : 16);
					break;
				case 9:
					num = ((((PlayerVtuberIpCharacterInfoMsg)(this)).InitStatusId == ((PlayerVtuberIpCharacterInfoMsg)(other)).InitStatusId) ? 35 : 17);
					break;
				case 42:
					num = ((((PlayerVtuberIpCharacterInfoMsg)(this)).UnlockTime == ((PlayerVtuberIpCharacterInfoMsg)(other)).UnlockTime) ? 6 : 45);
					break;
				case 25:
					num = ((((PlayerVtuberIpCharacterInfoMsg)(this)).NextFavorabilityLevelExp != ((PlayerVtuberIpCharacterInfoMsg)(other)).NextFavorabilityLevelExp) ? 40 : 24);
					break;
				case 7:
					num = ((((PlayerVtuberIpCharacterInfoMsg)(this)).UnlockStatus == ((PlayerVtuberIpCharacterInfoMsg)(other)).UnlockStatus) ? 29 : 21);
					break;
				case 5:
					num = ((((PlayerVtuberIpCharacterInfoMsg)(this)).VtuberIpId != ((PlayerVtuberIpCharacterInfoMsg)(other)).VtuberIpId) ? 27 : 18);
					break;
				case 3:
					return (byte)(0) != 0;
				case 6:
					num = ((((PlayerVtuberIpCharacterInfoMsg)(this)).RedPoint == ((PlayerVtuberIpCharacterInfoMsg)(other)).RedPoint) ? 9 : 0);
					break;
				case 38:
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				case 11:
					num = ((!((RepeatedField<ZoneStoryArchiveModuleInfo>)(storyArchive_)).Equals((RepeatedField<ZoneStoryArchiveModuleInfo>)(other.storyArchive_))) ? 2 : 20);
					break;
				case 46:
					return (byte)(0) != 0;
				case 40:
					return (byte)(0) != 0;
				case 24:
					num = (((RepeatedField<PlayerVtuberStoryCharacterInfoMsg>)(storyCharacterList_)).Equals((RepeatedField<PlayerVtuberStoryCharacterInfoMsg>)(other.storyCharacterList_)) ? 36 : 3);
					break;
				case 35:
					num = ((!((RepeatedField<IntKV>)(attrList_)).Equals((RepeatedField<IntKV>)(other.attrList_))) ? 4 : 23);
					break;
				case 4:
					return (byte)(0) != 0;
				case 12:
					num = ((((PlayerVtuberIpCharacterInfoMsg)(this)).FavorabilityExp != ((PlayerVtuberIpCharacterInfoMsg)(other)).FavorabilityExp) ? 19 : 7);
					break;
				case 15:
					num = ((((PlayerVtuberIpCharacterInfoMsg)(this)).CurrentBattleId == ((PlayerVtuberIpCharacterInfoMsg)(other)).CurrentBattleId) ? 12 : 28);
					break;
				case 13:
					num = ((other != this) ? 5 : 38);
					break;
				case 31:
					return (byte)(0) != 0;
				case 22:
					num = (object.Equals(((PlayerVtuberIpCharacterInfoMsg)(this)).FavorRewardInfo, ((PlayerVtuberIpCharacterInfoMsg)(other)).FavorRewardInfo) ? 39 : 48);
					break;
				case 41:
					num = ((!object.Equals(((PlayerVtuberIpCharacterInfoMsg)(this)).UpgradeCostInfo, ((PlayerVtuberIpCharacterInfoMsg)(other)).UpgradeCostInfo)) ? 32 : 22);
					break;
				case 14:
					return (byte)(0) != 0;
				case 47:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 27:
					return (byte)(0) != 0;
				case 29:
					num = ((((PlayerVtuberIpCharacterInfoMsg)(this)).StarLevel == ((PlayerVtuberIpCharacterInfoMsg)(other)).StarLevel) ? 33 : 1);
					break;
				case 30:
					num = ((((PlayerVtuberIpCharacterInfoMsg)(this)).LeaderStatusId == ((PlayerVtuberIpCharacterInfoMsg)(other)).LeaderStatusId) ? 49 : 46);
					break;
				case 49:
					num = ((((PlayerVtuberIpCharacterInfoMsg)(this)).PendantUnlocked != ((PlayerVtuberIpCharacterInfoMsg)(other)).PendantUnlocked) ? 10 : 25);
					break;
				case 8:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 29:
					num2 = ExprUtility.Xor((num2), (((PlayerVtuberIpCharacterInfoMsg)(this)).FavorRewardInfo.GetHashCode()));
					goto IL_04f2;
				case 35:
					num2 ^= ((PlayerVtuberIpCharacterInfoMsg)(this)).UnlockTime.GetHashCode();
					goto IL_011d;
				case 16:
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).UnlockStatus != 0)
					{
						num = 11;
						continue;
					}
					goto IL_05da;
				case 19:
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).RedPoint != 0)
					{
						num = 36;
						continue;
					}
					goto IL_01f2;
				case 20:
					num2 ^= ((PlayerVtuberIpCharacterInfoMsg)(this)).LeaderStatusId.GetHashCode();
					goto IL_01da;
				case 11:
					num2 ^= ((PlayerVtuberIpCharacterInfoMsg)(this)).UnlockStatus.GetHashCode();
					goto IL_05da;
				case 32:
					num2 ^= ((PlayerVtuberIpCharacterInfoMsg)(this)).VtuberIpId.GetHashCode();
					goto IL_0589;
				case 1:
					num2 ^= ((PlayerVtuberIpCharacterInfoMsg)(this)).InitStatusId.GetHashCode();
					goto IL_0327;
				case 0:
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).CurrentStoryId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0198;
				case 4:
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).FavorabilityExp != 0)
					{
						num = 33;
						continue;
					}
					goto IL_01a4;
				case 22:
					num2 = ExprUtility.Xor((num2), (((PlayerVtuberIpCharacterInfoMsg)(this)).UnlockCostInfo.GetHashCode()));
					goto IL_033f;
				case 37:
					num2 ^= ((PlayerVtuberIpCharacterInfoMsg)(this)).UpgradeCostInfo.GetHashCode();
					goto IL_057d;
				case 24:
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).PendantUnlocked)
					{
						num = 14;
						continue;
					}
					goto IL_04e6;
				case 21:
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).NextFavorabilityLevelExp != 0)
					{
						num = 26;
						continue;
					}
					goto IL_05a1;
				case 27:
					num2 = ExprUtility.Xor((num2), (((PlayerVtuberIpCharacterInfoMsg)(this)).StarLevel.GetHashCode()));
					goto IL_05f2;
				case 3:
					if (favorRewardInfo_ != null)
					{
						num = 29;
						continue;
					}
					goto IL_04f2;
				case 28:
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).FavorabilityLevel != 0)
					{
						num = 25;
						continue;
					}
					goto IL_054a;
				case 5:
					num2 ^= storyArchive_.GetHashCode();
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).PersonalRp != 0)
					{
						num = 13;
						continue;
					}
					goto IL_020a;
				case 30:
					num2 = ExprUtility.Xor((num2), (attrList_.GetHashCode()));
					num2 ^= specialList_.GetHashCode();
					if (unlockCostInfo_ != null)
					{
						num = 22;
						continue;
					}
					goto IL_033f;
				case 25:
					num2 ^= ((PlayerVtuberIpCharacterInfoMsg)(this)).FavorabilityLevel.GetHashCode();
					goto IL_054a;
				case 10:
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).StarLevel != 0)
					{
						num = 27;
						continue;
					}
					goto IL_05f2;
				case 15:
					if (personalStoryInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00d8;
				case 34:
					if (_unknownFields != null)
					{
						num = 31;
						continue;
					}
					break;
				case 36:
					num2 ^= ((PlayerVtuberIpCharacterInfoMsg)(this)).RedPoint.GetHashCode();
					goto IL_01f2;
				case 18:
					if (upgradeCostInfo_ != null)
					{
						num = 37;
						continue;
					}
					goto IL_057d;
				case 13:
					num2 ^= ((PlayerVtuberIpCharacterInfoMsg)(this)).PersonalRp.GetHashCode();
					goto IL_020a;
				case 12:
					num2 ^= storyCharacterList_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (battleCharacterList_.GetHashCode()));
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).UnlockTime != 0L)
					{
						num = 35;
						continue;
					}
					goto IL_011d;
				case 7:
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).CurrentBattleId != 0)
					{
						num = 17;
						continue;
					}
					goto IL_00fc;
				case 26:
					num2 = ExprUtility.Xor((num2), (((PlayerVtuberIpCharacterInfoMsg)(this)).NextFavorabilityLevelExp.GetHashCode()));
					goto IL_05a1;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).VtuberIpId != 0)
					{
						num = 32;
						continue;
					}
					goto IL_0589;
				case 6:
					num2 = ExprUtility.Xor((num2), (((PlayerVtuberIpCharacterInfoMsg)(this)).CurrentStoryId.GetHashCode()));
					goto IL_0198;
				case 9:
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).LeaderStatusId != 0)
					{
						num = 20;
						continue;
					}
					goto IL_01da;
				case 31:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 17:
					num2 ^= ((PlayerVtuberIpCharacterInfoMsg)(this)).CurrentBattleId.GetHashCode();
					goto IL_00fc;
				case 2:
					num2 ^= ((PlayerVtuberIpCharacterInfoMsg)(this)).PersonalStoryInfo.GetHashCode();
					goto IL_00d8;
				case 23:
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).InitStatusId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0327;
				case 14:
					num2 = ExprUtility.Xor((num2), (((PlayerVtuberIpCharacterInfoMsg)(this)).PendantUnlocked.GetHashCode()));
					goto IL_04e6;
				case 33:
					{
						num2 ^= ((PlayerVtuberIpCharacterInfoMsg)(this)).FavorabilityExp.GetHashCode();
						goto IL_01a4;
					}
					IL_011d:
					num = 19;
					continue;
					IL_0198:
					num = 7;
					continue;
					IL_0327:
					num = 30;
					continue;
					IL_00fc:
					num = 4;
					continue;
					IL_0589:
					num = 0;
					continue;
					IL_00d8:
					num = 5;
					continue;
					IL_01da:
					num = 24;
					continue;
					IL_020a:
					num = 34;
					continue;
					IL_01f2:
					num = 23;
					continue;
					IL_054a:
					num = 9;
					continue;
					IL_05f2:
					num = 28;
					continue;
					IL_04f2:
					num = 15;
					continue;
					IL_05a1:
					num = 12;
					continue;
					IL_05da:
					num = 10;
					continue;
					IL_04e6:
					num = 21;
					continue;
					IL_057d:
					num = 3;
					continue;
					IL_033f:
					num = 18;
					continue;
					IL_01a4:
					num = 16;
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
						goto __obf_state_191_default;
			__obf_state_191_29:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_191_35:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((PlayerVtuberIpCharacterInfoMsg)(this)).UnlockTime));
				goto IL_00bf;
			__obf_state_191_4:
				((RepeatedField<ZoneStoryArchiveModuleInfo>)(storyArchive_)).WriteTo(ref output, (FieldCodec<ZoneStoryArchiveModuleInfo>)(_repeated_storyArchive_codec));
				if (((PlayerVtuberIpCharacterInfoMsg)(this)).PersonalRp != 0)
				{
					goto __obf_state_191_3;
				}
				goto IL_00b4;
			__obf_state_191_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterInfoMsg)(this)).StarLevel));
				goto IL_02a3;
			__obf_state_191_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(120))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterInfoMsg)(this)).InitStatusId));
				goto IL_0671;
			__obf_state_191_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-1222258517), (-646131112)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterInfoMsg)(this)).PersonalRp));
				goto IL_00b4;
			__obf_state_191_27:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterInfoMsg)(this)).NextFavorabilityLevelExp));
				goto IL_02ef;
			__obf_state_191_8:
				if (((PlayerVtuberIpCharacterInfoMsg)(this)).LeaderStatusId != 0)
				{
					goto __obf_state_191_2;
				}
				goto IL_0298;
			__obf_state_191_34:
				if (((PlayerVtuberIpCharacterInfoMsg)(this)).CurrentStoryId != 0)
				{
					goto __obf_state_191_22;
				}
				goto IL_0478;
			__obf_state_191_1:
				if (((PlayerVtuberIpCharacterInfoMsg)(this)).StarLevel != 0)
				{
					goto __obf_state_191_25;
				}
				goto IL_02a3;
			__obf_state_191_11:
				if (((PlayerVtuberIpCharacterInfoMsg)(this)).InitStatusId != 0)
				{
					goto __obf_state_191_9;
				}
				goto IL_0671;
			__obf_state_191_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterInfoMsg)(this)).FavorabilityExp));
				goto IL_0633;
			__obf_state_191_24:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterInfoMsg)(this)).UnlockStatus));
				goto IL_0199;
			__obf_state_191_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterInfoMsg)(this)).CurrentBattleId));
				goto IL_02fa;
			__obf_state_191_7:
				if (((PlayerVtuberIpCharacterInfoMsg)(this)).CurrentBattleId != 0)
				{
					goto __obf_state_191_17;
				}
				goto IL_02fa;
			__obf_state_191_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterInfoMsg)(this)).CurrentStoryId));
				goto IL_0478;
			__obf_state_191_33:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((PlayerVtuberIpCharacterInfoMsg)(this)).PendantUnlocked ? ((byte)1) : ((byte)0))) != 0);
				goto IL_028d;
			__obf_state_191_0:
				if (((PlayerVtuberIpCharacterInfoMsg)(this)).RedPoint != 0)
				{
					goto __obf_state_191_12;
				}
				goto IL_00a9;
			__obf_state_191_21:
				((RepeatedField<IntKV>)(attrList_)).WriteTo(ref output, (FieldCodec<IntKV>)(_repeated_attrList_codec));
				((RepeatedField<IntKV>)(specialList_)).WriteTo(ref output, (FieldCodec<IntKV>)(_repeated_specialList_codec));
				if (unlockCostInfo_ != null)
				{
					goto __obf_state_191_19;
				}
				goto IL_057b;
			__obf_state_191_23:
				if (upgradeCostInfo_ != null)
				{
					goto __obf_state_191_10;
				}
				goto IL_02d9;
			__obf_state_191_26:
				if (((PlayerVtuberIpCharacterInfoMsg)(this)).UnlockStatus != 0)
				{
					goto __obf_state_191_24;
				}
				goto IL_0199;
			__obf_state_191_32:
				if (((PlayerVtuberIpCharacterInfoMsg)(this)).FavorabilityExp != 0)
				{
					goto __obf_state_191_16;
				}
				goto IL_0633;
			__obf_state_191_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(194))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((PlayerVtuberIpCharacterInfoMsg)(this)).UpgradeCostInfo));
				goto IL_02d9;
			__obf_state_191_13:
				((RepeatedField<PlayerVtuberStoryCharacterInfoMsg>)(storyCharacterList_)).WriteTo(ref output, (FieldCodec<PlayerVtuberStoryCharacterInfoMsg>)(_repeated_storyCharacterList_codec));
				((RepeatedField<PlayerVtuberBattleCharacterInfoMsg>)(battleCharacterList_)).WriteTo(ref output, (FieldCodec<PlayerVtuberBattleCharacterInfoMsg>)(_repeated_battleCharacterList_codec));
				if (((PlayerVtuberIpCharacterInfoMsg)(this)).UnlockTime != 0L)
				{
					goto __obf_state_191_35;
				}
				goto IL_00bf;
			__obf_state_191_20:
				if (((PlayerVtuberIpCharacterInfoMsg)(this)).FavorabilityLevel != 0)
				{
					goto __obf_state_191_31;
				}
				goto IL_063e;
			__obf_state_191_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((PlayerVtuberIpCharacterInfoMsg)(this)).UnlockCostInfo));
				goto IL_057b;
			__obf_state_191_37:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(130))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((PlayerVtuberIpCharacterInfoMsg)(this)).PersonalStoryInfo));
				goto IL_0108;
			__obf_state_191_6:
				if (_unknownFields != null)
				{
					goto __obf_state_191_29;
				}
				return;
			__obf_state_191_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterInfoMsg)(this)).VtuberIpId));
				goto IL_0687;
			__obf_state_191_28:
				if (favorRewardInfo_ != null)
				{
					goto __obf_state_191_18;
				}
				goto IL_0483;
			__obf_state_191_36:
				if (personalStoryInfo_ != null)
				{
					goto __obf_state_191_37;
				}
				goto IL_0108;
			__obf_state_191_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterInfoMsg)(this)).LeaderStatusId));
				goto IL_0298;
			__obf_state_191_5:
				if (((PlayerVtuberIpCharacterInfoMsg)(this)).PendantUnlocked)
				{
					goto __obf_state_191_33;
				}
				goto IL_028d;
			__obf_state_191_default:
				if (((PlayerVtuberIpCharacterInfoMsg)(this)).VtuberIpId != 0)
				{
					goto __obf_state_191_15;
				}
				goto IL_0687;
			__obf_state_191_31:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterInfoMsg)(this)).FavorabilityLevel));
				goto IL_063e;
			__obf_state_191_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(112))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterInfoMsg)(this)).RedPoint));
				goto IL_00a9;
			__obf_state_191_14:
				if (((PlayerVtuberIpCharacterInfoMsg)(this)).NextFavorabilityLevelExp != 0)
				{
					goto __obf_state_191_27;
				}
				goto IL_02ef;
			__obf_state_191_18:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)250)), (((byte)(1))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((PlayerVtuberIpCharacterInfoMsg)(this)).FavorRewardInfo));
					goto IL_0483;
				}
			IL_0478:
				goto __obf_state_191_7;
			IL_00bf:
				goto __obf_state_191_0;
			IL_0483:
				goto __obf_state_191_36;
			IL_0687:
				goto __obf_state_191_34;
			IL_0298:
				goto __obf_state_191_5;
			IL_0108:
				goto __obf_state_191_4;
			IL_063e:
				goto __obf_state_191_8;
			IL_02ef:
				goto __obf_state_191_13;
			IL_0671:
				goto __obf_state_191_21;
			IL_02d9:
				goto __obf_state_191_28;
			IL_057b:
				goto __obf_state_191_23;
			IL_02a3:
				goto __obf_state_191_20;
			IL_00a9:
				goto __obf_state_191_11;
			IL_028d:
				goto __obf_state_191_14;
			IL_02fa:
				goto __obf_state_191_32;
			IL_0199:
				goto __obf_state_191_1;
			IL_0633:
				goto __obf_state_191_26;
			IL_00b4:
				goto __obf_state_191_6;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 22;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).NextFavorabilityLevelExp != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0307;
				case 9:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterInfoMsg)(this)).CurrentStoryId))));
					goto IL_0395;
				case 30:
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).CurrentBattleId != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0671;
				case 18:
					if (upgradeCostInfo_ != null)
					{
						num = 25;
						continue;
					}
					goto IL_06b2;
				case 14:
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).StarLevel != 0)
					{
						num = 36;
						continue;
					}
					goto IL_0541;
				case 27:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 35:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((PlayerVtuberIpCharacterInfoMsg)(this)).PersonalStoryInfo))));
					goto IL_058f;
				case 24:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterInfoMsg)(this)).UnlockStatus))));
					goto IL_0718;
				case 16:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt64Size((((PlayerVtuberIpCharacterInfoMsg)(this)).UnlockTime))));
					goto IL_04f4;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterInfoMsg)(this)).NextFavorabilityLevelExp));
					goto IL_0307;
				case 20:
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).LeaderStatusId != 0)
					{
						num = 37;
						continue;
					}
					goto IL_00a9;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterInfoMsg)(this)).FavorabilityLevel));
					goto IL_0163;
				case 13:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((PlayerVtuberIpCharacterInfoMsg)(this)).FavorRewardInfo));
					goto IL_0284;
				case 31:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterInfoMsg)(this)).InitStatusId));
					goto IL_0209;
				case 28:
					if (_unknownFields != null)
					{
						num = 27;
						continue;
					}
					break;
				case 17:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterInfoMsg)(this)).CurrentBattleId))));
					goto IL_0671;
				case 6:
					if (personalStoryInfo_ != null)
					{
						num = 35;
						continue;
					}
					goto IL_058f;
				case 2:
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).FavorabilityExp != 0)
					{
						num = 34;
						continue;
					}
					goto IL_063d;
				case 15:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterInfoMsg)(this)).PersonalRp));
					goto IL_0365;
				case 36:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterInfoMsg)(this)).StarLevel))));
					goto IL_0541;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterInfoMsg)(this)).VtuberIpId));
					goto IL_06a7;
				default:
					num2 = 0;
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).VtuberIpId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_06a7;
				case 29:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterInfoMsg)(this)).RedPoint))))));
					goto IL_0691;
				case 21:
					num2 = ExprUtility.Add((num2), (((RepeatedField<PlayerVtuberStoryCharacterInfoMsg>)(storyCharacterList_)).CalculateSize((FieldCodec<PlayerVtuberStoryCharacterInfoMsg>)(_repeated_storyCharacterList_codec))));
					num2 += ((RepeatedField<PlayerVtuberBattleCharacterInfoMsg>)(battleCharacterList_)).CalculateSize((FieldCodec<PlayerVtuberBattleCharacterInfoMsg>)(_repeated_battleCharacterList_codec));
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).UnlockTime != 0L)
					{
						num = 16;
						continue;
					}
					goto IL_04f4;
				case 10:
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).CurrentStoryId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0395;
				case 19:
					num2 += ((RepeatedField<ZoneStoryArchiveModuleInfo>)(storyArchive_)).CalculateSize((FieldCodec<ZoneStoryArchiveModuleInfo>)(_repeated_storyArchive_codec));
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).PersonalRp != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0365;
				case 32:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((PlayerVtuberIpCharacterInfoMsg)(this)).UnlockCostInfo));
					goto IL_0632;
				case 23:
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).FavorabilityLevel != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0163;
				case 11:
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).InitStatusId != 0)
					{
						num = 31;
						continue;
					}
					goto IL_0209;
				case 7:
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).RedPoint != 0)
					{
						num = 29;
						continue;
					}
					goto IL_0691;
				case 26:
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).UnlockStatus != 0)
					{
						num = 24;
						continue;
					}
					goto IL_0718;
				case 37:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterInfoMsg)(this)).LeaderStatusId))));
					goto IL_00a9;
				case 25:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((PlayerVtuberIpCharacterInfoMsg)(this)).UpgradeCostInfo))));
					goto IL_06b2;
				case 5:
					if (((PlayerVtuberIpCharacterInfoMsg)(this)).PendantUnlocked)
					{
						num = 33;
						continue;
					}
					goto IL_072e;
				case 0:
					num2 += ((RepeatedField<IntKV>)(attrList_)).CalculateSize((FieldCodec<IntKV>)(_repeated_attrList_codec));
					num2 += ((RepeatedField<IntKV>)(specialList_)).CalculateSize((FieldCodec<IntKV>)(_repeated_specialList_codec));
					if (unlockCostInfo_ != null)
					{
						num = 32;
						continue;
					}
					goto IL_0632;
				case 1:
					if (favorRewardInfo_ != null)
					{
						num = 13;
						continue;
					}
					goto IL_0284;
				case 33:
					num2 += 2;
					goto IL_072e;
				case 34:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterInfoMsg)(this)).FavorabilityExp));
						goto IL_063d;
					}
					IL_0718:
					num = 14;
					continue;
					IL_072e:
					num = 12;
					continue;
					IL_058f:
					num = 19;
					continue;
					IL_0395:
					num = 30;
					continue;
					IL_0632:
					num = 18;
					continue;
					IL_0541:
					num = 23;
					continue;
					IL_0691:
					num = 11;
					continue;
					IL_06b2:
					num = 1;
					continue;
					IL_06a7:
					num = 10;
					continue;
					IL_0365:
					num = 28;
					continue;
					IL_063d:
					num = 26;
					continue;
					IL_0307:
					num = 21;
					continue;
					IL_0671:
					num = 2;
					continue;
					IL_0209:
					num = 0;
					continue;
					IL_0284:
					num = 6;
					continue;
					IL_0163:
					num = 20;
					continue;
					IL_00a9:
					num = 5;
					continue;
					IL_04f4:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerVtuberIpCharacterInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_192_default;
			__obf_state_192_17:
				if (upgradeCostInfo_ == null)
				{
					goto __obf_state_192_11;
				}
				goto IL_04e3;
			__obf_state_192_15:
				((PlayerVtuberIpCharacterInfoMsg)(this)).NextFavorabilityLevelExp = (((PlayerVtuberIpCharacterInfoMsg)(other)).NextFavorabilityLevelExp);
				goto IL_019d;
			__obf_state_192_27:
				if (other.personalStoryInfo_ != null)
				{
					goto __obf_state_192_7;
				}
				goto IL_0401;
			__obf_state_192_8:
				if (favorRewardInfo_ == null)
				{
					goto __obf_state_192_26;
				}
				goto IL_0658;
			__obf_state_192_29:
				((PlayerVtuberIpCharacterInfoMsg)(this)).PersonalRp = (((PlayerVtuberIpCharacterInfoMsg)(other)).PersonalRp);
				goto IL_00ca;
			__obf_state_192_4:
				((PlayerVtuberIpCharacterInfoMsg)(this)).CurrentStoryId = (((PlayerVtuberIpCharacterInfoMsg)(other)).CurrentStoryId);
				goto IL_0693;
			__obf_state_192_13:
				((PlayerVtuberIpCharacterInfoMsg)(this)).UnlockStatus = (((PlayerVtuberIpCharacterInfoMsg)(other)).UnlockStatus);
				goto IL_0575;
			__obf_state_192_7:
				if (personalStoryInfo_ == null)
				{
					goto __obf_state_192_24;
				}
				goto IL_0322;
			__obf_state_192_40:
				if (((PlayerVtuberIpCharacterInfoMsg)(other)).UnlockStatus != 0)
				{
					goto __obf_state_192_13;
				}
				goto IL_0575;
			__obf_state_192_0:
				if (((PlayerVtuberIpCharacterInfoMsg)(other)).LeaderStatusId != 0)
				{
					goto __obf_state_192_20;
				}
				goto IL_0343;
			__obf_state_192_19:
				if (((PlayerVtuberIpCharacterInfoMsg)(other)).InitStatusId != 0)
				{
					goto __obf_state_192_32;
				}
				goto IL_0491;
			__obf_state_192_default:
				if (((PlayerVtuberIpCharacterInfoMsg)(other)).VtuberIpId != 0)
				{
					goto __obf_state_192_3;
				}
				goto IL_01e5;
			__obf_state_192_33:
				((PlayerVtuberIpCharacterInfoMsg)(this)).PendantUnlocked = ((((PlayerVtuberIpCharacterInfoMsg)(other)).PendantUnlocked ? ((byte)1) : ((byte)0))) != 0;
				goto IL_034e;
			__obf_state_192_21:
				if (other.favorRewardInfo_ != null)
				{
					goto __obf_state_192_8;
				}
				goto IL_032d;
			__obf_state_192_41:
				((PlayerVtuberIpCharacterInfoMsg)(this)).FavorabilityExp = (((PlayerVtuberIpCharacterInfoMsg)(other)).FavorabilityExp);
				goto IL_03ba;
			__obf_state_192_23:
				((RepeatedField<IntKV>)(attrList_)).Add((IEnumerable<IntKV>)(other.attrList_));
				((RepeatedField<IntKV>)(specialList_)).Add((IEnumerable<IntKV>)(other.specialList_));
				if (other.unlockCostInfo_ != null)
				{
					goto __obf_state_192_10;
				}
				goto IL_0304;
			__obf_state_192_37:
				((PlayerVtuberIpCharacterInfoMsg)(this)).RedPoint = (((PlayerVtuberIpCharacterInfoMsg)(other)).RedPoint);
				goto IL_0718;
			__obf_state_192_30:
				if (((PlayerVtuberIpCharacterInfoMsg)(other)).RedPoint != 0)
				{
					goto __obf_state_192_37;
				}
				goto IL_0718;
			__obf_state_192_14:
				if (((PlayerVtuberIpCharacterInfoMsg)(other)).CurrentBattleId != 0)
				{
					goto __obf_state_192_42;
				}
				goto IL_05f6;
			__obf_state_192_26:
				((PlayerVtuberIpCharacterInfoMsg)(this)).FavorRewardInfo = (PlayerVtuberFavorRewardMsg)(new PlayerVtuberFavorRewardMsg());
				goto IL_0658;
			__obf_state_192_10:
				if (unlockCostInfo_ == null)
				{
					goto __obf_state_192_34;
				}
				goto IL_05c6;
			__obf_state_192_32:
				((PlayerVtuberIpCharacterInfoMsg)(this)).InitStatusId = (((PlayerVtuberIpCharacterInfoMsg)(other)).InitStatusId);
				goto IL_0491;
			__obf_state_192_42:
				((PlayerVtuberIpCharacterInfoMsg)(this)).CurrentBattleId = (((PlayerVtuberIpCharacterInfoMsg)(other)).CurrentBattleId);
				goto IL_05f6;
			__obf_state_192_3:
				((PlayerVtuberIpCharacterInfoMsg)(this)).VtuberIpId = (((PlayerVtuberIpCharacterInfoMsg)(other)).VtuberIpId);
				goto IL_01e5;
			__obf_state_192_34:
				((PlayerVtuberIpCharacterInfoMsg)(this)).UnlockCostInfo = (CUnlockIPCharacterCost)(new CUnlockIPCharacterCost());
				goto IL_05c6;
			__obf_state_192_6:
				((CUnlockIPCharacterCost)(((PlayerVtuberIpCharacterInfoMsg)(this)).UnlockCostInfo)).MergeFrom((CUnlockIPCharacterCost)(((PlayerVtuberIpCharacterInfoMsg)(other)).UnlockCostInfo));
				goto IL_0304;
			__obf_state_192_1:
				if (((PlayerVtuberIpCharacterInfoMsg)(other)).NextFavorabilityLevelExp != 0)
				{
					goto __obf_state_192_15;
				}
				goto IL_019d;
			__obf_state_192_35:
				if (other.upgradeCostInfo_ != null)
				{
					goto __obf_state_192_17;
				}
				goto IL_0663;
			__obf_state_192_25:
				if (((PlayerVtuberIpCharacterInfoMsg)(other)).CurrentStoryId != 0)
				{
					goto __obf_state_192_4;
				}
				goto IL_0693;
			__obf_state_192_11:
				((PlayerVtuberIpCharacterInfoMsg)(this)).UpgradeCostInfo = (IpCharacterLevelCostInfo)(new IpCharacterLevelCostInfo());
				goto IL_04e3;
			__obf_state_192_43:
				if (((PlayerVtuberIpCharacterInfoMsg)(other)).PendantUnlocked)
				{
					goto __obf_state_192_33;
				}
				goto IL_034e;
			__obf_state_192_12:
				((PlayerVtuberIpCharacterInfoMsg)(this)).FavorabilityLevel = (((PlayerVtuberIpCharacterInfoMsg)(other)).FavorabilityLevel);
				goto IL_03eb;
			__obf_state_192_5:
				((RepeatedField<ZoneStoryArchiveModuleInfo>)(storyArchive_)).Add((IEnumerable<ZoneStoryArchiveModuleInfo>)(other.storyArchive_));
				if (((PlayerVtuberIpCharacterInfoMsg)(other)).PersonalRp != 0)
				{
					goto __obf_state_192_29;
				}
				goto IL_00ca;
			__obf_state_192_2:
				((PlayerVtuberIpCharacterInfoMsg)(this)).StarLevel = (((PlayerVtuberIpCharacterInfoMsg)(other)).StarLevel);
				goto IL_0461;
			__obf_state_192_31:
				((PlayerVtuberIpCharacterInfoMsg)(this)).UnlockTime = (((PlayerVtuberIpCharacterInfoMsg)(other)).UnlockTime);
				goto IL_0247;
			__obf_state_192_18:
				((IpCharacterLevelCostInfo)(((PlayerVtuberIpCharacterInfoMsg)(this)).UpgradeCostInfo)).MergeFrom((IpCharacterLevelCostInfo)(((PlayerVtuberIpCharacterInfoMsg)(other)).UpgradeCostInfo));
				goto IL_0663;
			__obf_state_192_36:
				((PlayerVtuberPersonalStoryInfo)(((PlayerVtuberIpCharacterInfoMsg)(this)).PersonalStoryInfo)).MergeFrom((PlayerVtuberPersonalStoryInfo)(((PlayerVtuberIpCharacterInfoMsg)(other)).PersonalStoryInfo));
				goto IL_0401;
			__obf_state_192_28:
				((RepeatedField<PlayerVtuberStoryCharacterInfoMsg>)(storyCharacterList_)).Add((IEnumerable<PlayerVtuberStoryCharacterInfoMsg>)(other.storyCharacterList_));
				((RepeatedField<PlayerVtuberBattleCharacterInfoMsg>)(battleCharacterList_)).Add((IEnumerable<PlayerVtuberBattleCharacterInfoMsg>)(other.battleCharacterList_));
				if (((PlayerVtuberIpCharacterInfoMsg)(other)).UnlockTime != 0L)
				{
					goto __obf_state_192_31;
				}
				goto IL_0247;
			__obf_state_192_39:
				((PlayerVtuberFavorRewardMsg)(((PlayerVtuberIpCharacterInfoMsg)(this)).FavorRewardInfo)).MergeFrom((PlayerVtuberFavorRewardMsg)(((PlayerVtuberIpCharacterInfoMsg)(other)).FavorRewardInfo));
				goto IL_032d;
			__obf_state_192_24:
				((PlayerVtuberIpCharacterInfoMsg)(this)).PersonalStoryInfo = (PlayerVtuberPersonalStoryInfo)(new PlayerVtuberPersonalStoryInfo());
				goto IL_0322;
			__obf_state_192_22:
				if (((PlayerVtuberIpCharacterInfoMsg)(other)).FavorabilityLevel != 0)
				{
					goto __obf_state_192_12;
				}
				goto IL_03eb;
			__obf_state_192_20:
				((PlayerVtuberIpCharacterInfoMsg)(this)).LeaderStatusId = (((PlayerVtuberIpCharacterInfoMsg)(other)).LeaderStatusId);
				goto IL_0343;
			__obf_state_192_16:
				if (((PlayerVtuberIpCharacterInfoMsg)(other)).FavorabilityExp != 0)
				{
					goto __obf_state_192_41;
				}
				goto IL_03ba;
			__obf_state_192_9:
				if (((PlayerVtuberIpCharacterInfoMsg)(other)).StarLevel != 0)
				{
					goto __obf_state_192_2;
				}
				goto IL_0461;
			__obf_state_192_38:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_019d:
				goto __obf_state_192_28;
			IL_0247:
				goto __obf_state_192_30;
			IL_0461:
				goto __obf_state_192_22;
			IL_0322:
				goto __obf_state_192_36;
			IL_03eb:
				goto __obf_state_192_0;
			IL_0575:
				goto __obf_state_192_9;
			IL_0663:
				goto __obf_state_192_21;
			IL_0693:
				goto __obf_state_192_14;
			IL_05c6:
				goto __obf_state_192_6;
			IL_00ca:
				goto __obf_state_192_38;
			IL_05f6:
				goto __obf_state_192_16;
			IL_0718:
				goto __obf_state_192_19;
			IL_0304:
				goto __obf_state_192_35;
			IL_03ba:
				goto __obf_state_192_40;
			IL_0658:
				goto __obf_state_192_39;
			IL_032d:
				goto __obf_state_192_27;
			IL_034e:
				goto __obf_state_192_1;
			IL_01e5:
				goto __obf_state_192_25;
			IL_04e3:
				goto __obf_state_192_18;
			IL_0491:
				goto __obf_state_192_23;
			IL_0401:
				goto __obf_state_192_5;
			IL_0343:
				goto __obf_state_192_43;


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
					case 18:
						if (num2 != (uint)16)
						{
							goto IL_08e4;
						}
						num = 39;
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 22;
							continue;
						}
						return;
					case 37:
						if (upgradeCostInfo_ == null)
						{
							num = 56;
							continue;
						}
						goto IL_0886;
					case 6:
						if (num2 != (uint)(178))
						{
							goto IL_08e4;
						}
						num = 16;
						continue;
					case 44:
						((PlayerVtuberIpCharacterInfoMsg)(this)).UnlockStatus = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((PlayerVtuberIpCharacterInfoMsg)(this)).InitStatusId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 47:
						((RepeatedField<PlayerVtuberStoryCharacterInfoMsg>)(storyCharacterList_)).AddEntriesFrom(ref input, (FieldCodec<PlayerVtuberStoryCharacterInfoMsg>)(_repeated_storyCharacterList_codec));
						break;
					case 51:
						num = ((num2 == (uint)98) ? 50 : 55);
						continue;
					case 11:
						num = ((num2 <= (uint)(178)) ? 33 : 10);
						continue;
					case 29:
						((PlayerVtuberIpCharacterInfoMsg)(this)).FavorabilityLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 33:
						num = ((num2 > (uint)ExprUtility.Multiply((-1283068237), (-1515113008))) ? 42 : 51);
						continue;
					case 38:
						((PlayerVtuberIpCharacterInfoMsg)(this)).PersonalRp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 62:
						if (personalStoryInfo_ == null)
						{
							num = 46;
							continue;
						}
						goto IL_0315;
					case 10:
						num = ((num2 <= (uint)250) ? 30 : 52);
						continue;
					case 26:
						if (favorRewardInfo_ == null)
						{
							num = 31;
							continue;
						}
						goto IL_0112;
					case 14:
						((PlayerVtuberIpCharacterInfoMsg)(this)).NextFavorabilityLevelExp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 23 : 20);
						continue;
					case 27:
						if (num2 != (uint)(40))
						{
							goto IL_08e4;
						}
						num = 44;
						continue;
					case 16:
						((RepeatedField<IntKV>)(specialList_)).AddEntriesFrom(ref input, (FieldCodec<IntKV>)(_repeated_specialList_codec));
						break;
					case 55:
						num = ((num2 != (uint)104) ? 48 : 60);
						continue;
					case 3:
						((PlayerVtuberIpCharacterInfoMsg)(this)).VtuberIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 24:
						((RepeatedField<ZoneStoryArchiveModuleInfo>)(storyArchive_)).AddEntriesFrom(ref input, (FieldCodec<ZoneStoryArchiveModuleInfo>)(_repeated_storyArchive_codec));
						break;
					case 39:
						((PlayerVtuberIpCharacterInfoMsg)(this)).CurrentStoryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						num = ((num2 != (uint)(194)) ? 0 : 37);
						continue;
					case 0:
						if (num2 != (uint)250)
						{
							goto IL_08e4;
						}
						num = 26;
						continue;
					case 15:
						if (num2 != (uint)64)
						{
							goto IL_08e4;
						}
						num = 1;
						continue;
					case 1:
						((PlayerVtuberIpCharacterInfoMsg)(this)).LeaderStatusId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						num = ((num2 == (uint)72) ? 41 : 53);
						continue;
					case 59:
						if (num2 == (uint)328)
						{
							num = 38;
							continue;
						}
						goto IL_08e4;
					case 25:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 28 : 36);
						continue;
					case 17:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((PlayerVtuberIpCharacterInfoMsg)(this)).PersonalStoryInfo));
						break;
					case 54:
						num = ((num2 == (uint)266) ? 24 : 59);
						continue;
					case 30:
						num = ((num2 != (uint)186) ? 8 : 5);
						continue;
					case 31:
						((PlayerVtuberIpCharacterInfoMsg)(this)).FavorRewardInfo = (PlayerVtuberFavorRewardMsg)(new PlayerVtuberFavorRewardMsg());
						goto IL_0112;
					case 57:
						num = ((num2 != (uint)170) ? 6 : 13);
						continue;
					case 28:
						num = ((num2 == (uint)56) ? 29 : 15);
						continue;
					case 12:
						((PlayerVtuberIpCharacterInfoMsg)(this)).RedPoint = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)90) ? 11 : 45);
						continue;
					case 61:
						((PlayerVtuberIpCharacterInfoMsg)(this)).UnlockCostInfo = (CUnlockIPCharacterCost)(new CUnlockIPCharacterCost());
						goto IL_07b1;
					case 34:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((PlayerVtuberIpCharacterInfoMsg)(this)).FavorRewardInfo));
						break;
					case 49:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((PlayerVtuberIpCharacterInfoMsg)(this)).UnlockCostInfo));
						break;
					case 23:
						((PlayerVtuberIpCharacterInfoMsg)(this)).CurrentBattleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						((PlayerVtuberIpCharacterInfoMsg)(this)).FavorabilityExp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 45:
						num = ((num2 > (uint)ExprUtility.Add((878968331), (-878968291))) ? 40 : 43);
						continue;
					case 56:
						((PlayerVtuberIpCharacterInfoMsg)(this)).UpgradeCostInfo = (IpCharacterLevelCostInfo)(new IpCharacterLevelCostInfo());
						goto IL_0886;
					case 50:
						((RepeatedField<PlayerVtuberBattleCharacterInfoMsg>)(battleCharacterList_)).AddEntriesFrom(ref input, (FieldCodec<PlayerVtuberBattleCharacterInfoMsg>)(_repeated_battleCharacterList_codec));
						break;
					case 35:
						if (num2 == (uint)90)
						{
							num = 47;
							continue;
						}
						goto IL_08e4;
					case 58:
						num = ((num2 != (uint)8) ? 18 : 3);
						continue;
					case 13:
						((RepeatedField<IntKV>)(attrList_)).AddEntriesFrom(ref input, (FieldCodec<IntKV>)(_repeated_attrList_codec));
						break;
					case 41:
						((PlayerVtuberIpCharacterInfoMsg)(this)).PendantUnlocked = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 52:
						num = ((num2 == (uint)ExprUtility.Add((1918948885), (-1918948627))) ? 62 : 54);
						continue;
					case 40:
						num = ((num2 > (uint)64) ? 9 : 25);
						continue;
					case 43:
						num = ((num2 > (uint)16) ? 7 : 58);
						continue;
					case 32:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((PlayerVtuberIpCharacterInfoMsg)(this)).UpgradeCostInfo));
						break;
					case 48:
						if (num2 != (uint)(112))
						{
							goto IL_08e4;
						}
						num = 12;
						continue;
					case 60:
						((PlayerVtuberIpCharacterInfoMsg)(this)).UnlockTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 19:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 42:
						num = ((num2 != (uint)(120)) ? 57 : 2);
						continue;
					case 20:
						num = ((num2 == (uint)32) ? 21 : 27);
						continue;
					case 46:
						((PlayerVtuberIpCharacterInfoMsg)(this)).PersonalStoryInfo = (PlayerVtuberPersonalStoryInfo)(new PlayerVtuberPersonalStoryInfo());
						goto IL_0315;
					case 53:
						num = ((num2 == (uint)80) ? 14 : 35);
						continue;
					case 5:
						if (unlockCostInfo_ == null)
						{
							num = 61;
							continue;
						}
						goto IL_07b1;
					case 36:
						{
							((PlayerVtuberIpCharacterInfoMsg)(this)).StarLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0315:
						num = 17;
						continue;
						IL_08e4:
						num = 19;
						continue;
						IL_07b1:
						num = 49;
						continue;
						IL_0886:
						num = 32;
						continue;
						IL_0112:
						num = 34;
						continue;
					}
					break;
				}
			}
		}
	}
}
