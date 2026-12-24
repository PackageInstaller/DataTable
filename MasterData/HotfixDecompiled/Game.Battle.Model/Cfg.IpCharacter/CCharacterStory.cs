namespace Cfg.IpCharacter
{
	public sealed class CCharacterStory : IMessage<CCharacterStory>, IMessage, IEquatable<CCharacterStory>, IDeepCloneable<CCharacterStory>, IBufferMessage
	{
		private static readonly MessageParser<CCharacterStory> _parser = new MessageParser<CCharacterStory>(() => new CCharacterStory());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int IPCharacterIDFieldNumber = 2;

		private IPCharacterEnum iPCharacterID_;

		public const int SequenceFieldNumber = 3;

		private int sequence_;

		public const int NameTextIDFieldNumber = 4;

		private int nameTextID_;

		public const int StoryTypeFieldNumber = 5;

		private EStoryType storyType_;

		public const int StoryLogicIDFieldNumber = 6;

		private int storyLogicID_;

		public const int CoverImageFieldNumber = 7;

		private string coverImage_ = "";

		public const int LockedFieldNumber = 8;

		private string locked_ = "";

		public const int UnlockedFieldNumber = 9;

		private string unlocked_ = "";

		public const int CompletedFieldNumber = 10;

		private string completed_ = "";

		public const int BattleIDFieldNumber = 11;

		private int battleID_;

		public const int BattleAreaNameFieldNumber = 12;

		private int battleAreaName_;

		public const int BattleNameFieldNumber = 13;

		private int battleName_;

		public const int DescriptionTextIDFieldNumber = 14;

		private int descriptionTextID_;

		public const int LimitTextIDFieldNumber = 15;

		private int limitTextID_;

		public const int CompetitionLimitListFieldNumber = 16;

		private static readonly FieldCodec<global::Cfg.Commoncondition.CultivationConditionBase> _repeated_competitionLimitList_codec = FieldCodec.ForMessage(((uint)(130)), (MessageParser<Cfg.Commoncondition.CultivationConditionBase>)(Cfg.Commoncondition.CultivationConditionBase.Parser));

		private readonly RepeatedField<global::Cfg.Commoncondition.CultivationConditionBase> competitionLimitList_ = new RepeatedField<global::Cfg.Commoncondition.CultivationConditionBase>();

		public const int CharacterStoryUnlockListFieldNumber = 17;

		private static readonly FieldCodec<CharacterStoryUnlock> _repeated_characterStoryUnlockList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Xor((399458781), (399458647))), (MessageParser<Cfg.IpCharacter.CharacterStoryUnlock>)(Cfg.IpCharacter.CharacterStoryUnlock.Parser));

		private readonly RepeatedField<CharacterStoryUnlock> characterStoryUnlockList_ = new RepeatedField<CharacterStoryUnlock>();

		public const int RewardListFieldNumber = 18;

		private static readonly FieldCodec<RewardBase> _repeated_rewardList_codec = FieldCodec.ForMessage(((uint)(146)), (MessageParser<Cfg.IpCharacter.RewardBase>)(Cfg.IpCharacter.RewardBase.Parser));

		private readonly RepeatedField<RewardBase> rewardList_ = new RepeatedField<RewardBase>();

		[DebuggerNonUserCode]
		public static MessageParser<CCharacterStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.CCharacterStory.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public IPCharacterEnum IPCharacterID
		{
			get
			{
				return iPCharacterID_;
			}
			set
			{
				iPCharacterID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Sequence
		{
			get
			{
				return sequence_;
			}
			set
			{
				sequence_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NameTextID
		{
			get
			{
				return nameTextID_;
			}
			set
			{
				nameTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EStoryType StoryType
		{
			get
			{
				return storyType_;
			}
			set
			{
				storyType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StoryLogicID
		{
			get
			{
				return storyLogicID_;
			}
			set
			{
				storyLogicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string CoverImage
		{
			get
			{
				return coverImage_;
			}
			set
			{
				coverImage_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Locked
		{
			get
			{
				return locked_;
			}
			set
			{
				locked_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Unlocked
		{
			get
			{
				return unlocked_;
			}
			set
			{
				unlocked_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Completed
		{
			get
			{
				return completed_;
			}
			set
			{
				completed_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int BattleID
		{
			get
			{
				return battleID_;
			}
			set
			{
				battleID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BattleAreaName
		{
			get
			{
				return battleAreaName_;
			}
			set
			{
				battleAreaName_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BattleName
		{
			get
			{
				return battleName_;
			}
			set
			{
				battleName_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DescriptionTextID
		{
			get
			{
				return descriptionTextID_;
			}
			set
			{
				descriptionTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LimitTextID
		{
			get
			{
				return limitTextID_;
			}
			set
			{
				limitTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Commoncondition.CultivationConditionBase> CompetitionLimitList => competitionLimitList_;

		[DebuggerNonUserCode]
		public RepeatedField<CharacterStoryUnlock> CharacterStoryUnlockList => characterStoryUnlockList_;

		[DebuggerNonUserCode]
		public RepeatedField<RewardBase> RewardList => rewardList_;

		[DebuggerNonUserCode]
		public CCharacterStory()
		{
		}

		[DebuggerNonUserCode]
		public CCharacterStory(CCharacterStory other)
			: this()
		{
			iD_ = other.iD_;
			iPCharacterID_ = other.iPCharacterID_;
			sequence_ = other.sequence_;
			nameTextID_ = other.nameTextID_;
			storyType_ = other.storyType_;
			storyLogicID_ = other.storyLogicID_;
			coverImage_ = other.coverImage_;
			locked_ = other.locked_;
			unlocked_ = other.unlocked_;
			completed_ = other.completed_;
			battleID_ = other.battleID_;
			battleAreaName_ = other.battleAreaName_;
			battleName_ = other.battleName_;
			descriptionTextID_ = other.descriptionTextID_;
			limitTextID_ = other.limitTextID_;
			competitionLimitList_ = ((RepeatedField<Cfg.Commoncondition.CultivationConditionBase>)(other.competitionLimitList_)).Clone();
			characterStoryUnlockList_ = ((RepeatedField<Cfg.IpCharacter.CharacterStoryUnlock>)(other.characterStoryUnlockList_)).Clone();
			rewardList_ = ((RepeatedField<Cfg.IpCharacter.RewardBase>)(other.rewardList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCharacterStory Clone()
		{
			return new CCharacterStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.CCharacterStory)(this)).Equals((Cfg.IpCharacter.CCharacterStory)(other as CCharacterStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCharacterStory other)
		{
			int num = ((other == null) ? 36 : 5);
			while (true)
			{
				switch (num)
				{
				case 26:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 25:
					num = ((!((RepeatedField<Cfg.IpCharacter.RewardBase>)(rewardList_)).Equals((RepeatedField<Cfg.IpCharacter.RewardBase>)(other.rewardList_))) ? 29 : 20);
					break;
				case 21:
					num = ((((Cfg.IpCharacter.CCharacterStory)(this)).BattleID == ((Cfg.IpCharacter.CCharacterStory)(other)).BattleID) ? 24 : 17);
					break;
				case 16:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 30:
					num = ((((Cfg.IpCharacter.CCharacterStory)(this)).BattleName != ((Cfg.IpCharacter.CCharacterStory)(other)).BattleName) ? 18 : 7);
					break;
				case 24:
					num = ((((Cfg.IpCharacter.CCharacterStory)(this)).BattleAreaName == ((Cfg.IpCharacter.CCharacterStory)(other)).BattleAreaName) ? 30 : 3);
					break;
				case 7:
					num = ((((Cfg.IpCharacter.CCharacterStory)(this)).DescriptionTextID != ((Cfg.IpCharacter.CCharacterStory)(other)).DescriptionTextID) ? 32 : 1);
					break;
				case 0:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.IpCharacter.CCharacterStory)(this)).ID == ((Cfg.IpCharacter.CCharacterStory)(other)).ID) ? 11 : 10);
					break;
				case 4:
					num = ((((Cfg.IpCharacter.CCharacterStory)(this)).Locked != ((Cfg.IpCharacter.CCharacterStory)(other)).Locked) ? 16 : 19);
					break;
				case 23:
					return (byte)(0) != 0;
				case 35:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 27:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.IpCharacter.CCharacterStory)(this)).StoryType != ((Cfg.IpCharacter.CCharacterStory)(other)).StoryType) ? 35 : 14);
					break;
				case 12:
					return (byte)(0) != 0;
				case 22:
					num = ((((Cfg.IpCharacter.CCharacterStory)(this)).NameTextID == ((Cfg.IpCharacter.CCharacterStory)(other)).NameTextID) ? 9 : 12);
					break;
				case 34:
					num = ((!(((Cfg.IpCharacter.CCharacterStory)(this)).Completed != ((Cfg.IpCharacter.CCharacterStory)(other)).Completed)) ? 21 : 26);
					break;
				case 28:
					num = ((!((RepeatedField<Cfg.IpCharacter.CharacterStoryUnlock>)(characterStoryUnlockList_)).Equals((RepeatedField<Cfg.IpCharacter.CharacterStoryUnlock>)(other.characterStoryUnlockList_))) ? 31 : 25);
					break;
				case 14:
					num = ((((Cfg.IpCharacter.CCharacterStory)(this)).StoryLogicID != ((Cfg.IpCharacter.CCharacterStory)(other)).StoryLogicID) ? 33 : 38);
					break;
				case 38:
					num = ((((Cfg.IpCharacter.CCharacterStory)(this)).CoverImage != ((Cfg.IpCharacter.CCharacterStory)(other)).CoverImage) ? 37 : 4);
					break;
				case 11:
					num = ((((Cfg.IpCharacter.CCharacterStory)(this)).IPCharacterID == ((Cfg.IpCharacter.CCharacterStory)(other)).IPCharacterID) ? 2 : 0);
					break;
				case 5:
					num = ((other == this) ? 8 : 6);
					break;
				case 32:
					return (byte)(0) != 0;
				case 31:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)(0) != 0;
				case 39:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 33:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.IpCharacter.CCharacterStory)(this)).LimitTextID == ((Cfg.IpCharacter.CCharacterStory)(other)).LimitTextID) ? 13 : 39);
					break;
				case 8:
					return (byte)(1) != 0;
				case 15:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.IpCharacter.CCharacterStory)(this)).Sequence == ((Cfg.IpCharacter.CCharacterStory)(other)).Sequence) ? 22 : 23);
					break;
				case 19:
					num = ((!(((Cfg.IpCharacter.CCharacterStory)(this)).Unlocked != ((Cfg.IpCharacter.CCharacterStory)(other)).Unlocked)) ? 34 : 15);
					break;
				case 13:
					num = ((!((RepeatedField<Cfg.Commoncondition.CultivationConditionBase>)(competitionLimitList_)).Equals((RepeatedField<Cfg.Commoncondition.CultivationConditionBase>)(other.competitionLimitList_))) ? 27 : 28);
					break;
				case 29:
					return (byte)(0) != 0;
				case 37:
					return (byte)(0) != 0;
				case 20:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 29;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 27:
					num2 ^= ((Cfg.IpCharacter.CCharacterStory)(this)).ID.GetHashCode();
					goto IL_0200;
				case 14:
					if (((Cfg.IpCharacter.CCharacterStory)(this)).BattleName != 0)
					{
						num = 2;
						continue;
					}
					goto IL_02eb;
				case 30:
					if (((Cfg.IpCharacter.CCharacterStory)(this)).CoverImage.Length != 0)
					{
						num = 24;
						continue;
					}
					goto IL_03dd;
				case 24:
					num2 ^= ((Cfg.IpCharacter.CCharacterStory)(this)).CoverImage.GetHashCode();
					goto IL_03dd;
				case 11:
					if (((Cfg.IpCharacter.CCharacterStory)(this)).NameTextID != 0)
					{
						num = 10;
						continue;
					}
					goto IL_00ab;
				case 6:
					if (((Cfg.IpCharacter.CCharacterStory)(this)).Sequence != 0)
					{
						num = 22;
						continue;
					}
					goto IL_02c4;
				case 5:
					if (((Cfg.IpCharacter.CCharacterStory)(this)).LimitTextID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0547;
				case 13:
					if (((Cfg.IpCharacter.CCharacterStory)(this)).IPCharacterID != IPCharacterEnum.None)
					{
						num = 3;
						continue;
					}
					goto IL_018b;
				case 28:
					num2 ^= ((Cfg.IpCharacter.CCharacterStory)(this)).Unlocked.GetHashCode();
					goto IL_0303;
				case 21:
					if (((Cfg.IpCharacter.CCharacterStory)(this)).DescriptionTextID != 0)
					{
						num = 16;
						continue;
					}
					goto IL_01ca;
				case 19:
					if (((Cfg.IpCharacter.CCharacterStory)(this)).StoryType != EStoryType.Null)
					{
						num = 4;
						continue;
					}
					goto IL_01be;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.CCharacterStory)(this)).StoryType.GetHashCode()));
					goto IL_01be;
				case 8:
					num2 ^= ((Cfg.IpCharacter.CCharacterStory)(this)).BattleAreaName.GetHashCode();
					goto IL_0419;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.CCharacterStory)(this)).IPCharacterID.GetHashCode()));
					goto IL_018b;
				case 16:
					num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.CCharacterStory)(this)).DescriptionTextID.GetHashCode()));
					goto IL_01ca;
				case 23:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					num2 ^= ((Cfg.IpCharacter.CCharacterStory)(this)).StoryLogicID.GetHashCode();
					goto IL_0119;
				case 10:
					num2 ^= ((Cfg.IpCharacter.CCharacterStory)(this)).NameTextID.GetHashCode();
					goto IL_00ab;
				case 20:
					if (((Cfg.IpCharacter.CCharacterStory)(this)).BattleID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0568;
				case 0:
					if (((Cfg.IpCharacter.CCharacterStory)(this)).Unlocked.Length != 0)
					{
						num = 28;
						continue;
					}
					goto IL_0303;
				case 2:
					num2 ^= ((Cfg.IpCharacter.CCharacterStory)(this)).BattleName.GetHashCode();
					goto IL_02eb;
				case 26:
					num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.CCharacterStory)(this)).Completed.GetHashCode()));
					goto IL_02f7;
				case 9:
					num2 ^= ((Cfg.IpCharacter.CCharacterStory)(this)).LimitTextID.GetHashCode();
					goto IL_0547;
				case 31:
					num2 ^= ((Cfg.IpCharacter.CCharacterStory)(this)).Locked.GetHashCode();
					goto IL_0173;
				case 22:
					num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.CCharacterStory)(this)).Sequence.GetHashCode()));
					goto IL_02c4;
				case 18:
					if (((Cfg.IpCharacter.CCharacterStory)(this)).BattleAreaName != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0419;
				case 12:
					if (((Cfg.IpCharacter.CCharacterStory)(this)).Completed.Length != 0)
					{
						num = 26;
						continue;
					}
					goto IL_02f7;
				case 1:
					num2 ^= ((Cfg.IpCharacter.CCharacterStory)(this)).BattleID.GetHashCode();
					goto IL_0568;
				case 17:
					num2 ^= competitionLimitList_.GetHashCode();
					num2 ^= characterStoryUnlockList_.GetHashCode();
					num2 ^= rewardList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 23;
						continue;
					}
					break;
				case 15:
					if (((Cfg.IpCharacter.CCharacterStory)(this)).Locked.Length != 0)
					{
						num = 31;
						continue;
					}
					goto IL_0173;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.IpCharacter.CCharacterStory)(this)).ID != 0)
					{
						num = 27;
						continue;
					}
					goto IL_0200;
				case 25:
					{
						if (((Cfg.IpCharacter.CCharacterStory)(this)).StoryLogicID != 0)
						{
							num = 7;
							continue;
						}
						goto IL_0119;
					}
					IL_0547:
					num = 17;
					continue;
					IL_0200:
					num = 13;
					continue;
					IL_02c4:
					num = 11;
					continue;
					IL_02eb:
					num = 21;
					continue;
					IL_0173:
					num = 0;
					continue;
					IL_02f7:
					num = 20;
					continue;
					IL_00ab:
					num = 19;
					continue;
					IL_0568:
					num = 18;
					continue;
					IL_0119:
					num = 30;
					continue;
					IL_0419:
					num = 14;
					continue;
					IL_01be:
					num = 25;
					continue;
					IL_01ca:
					num = 5;
					continue;
					IL_0303:
					num = 12;
					continue;
					IL_03dd:
					num = 15;
					continue;
					IL_018b:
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
						goto __obf_state_819_default;
			__obf_state_819_30:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(120))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CCharacterStory)(this)).LimitTextID));
				goto IL_00f6;
			__obf_state_819_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CCharacterStory)(this)).StoryLogicID));
				goto IL_012f;
			__obf_state_819_27:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CCharacterStory)(this)).ID));
				goto IL_0347;
			__obf_state_819_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.IpCharacter.CCharacterStory)(this)).StoryType));
				goto IL_0383;
			__obf_state_819_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(112))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CCharacterStory)(this)).DescriptionTextID));
				goto IL_0292;
			__obf_state_819_25:
				if (((Cfg.IpCharacter.CCharacterStory)(this)).Sequence != 0)
				{
					goto __obf_state_819_5;
				}
				goto IL_01ee;
			__obf_state_819_20:
				if (((Cfg.IpCharacter.CCharacterStory)(this)).LimitTextID != 0)
				{
					goto __obf_state_819_30;
				}
				goto IL_00f6;
			__obf_state_819_15:
				if (((Cfg.IpCharacter.CCharacterStory)(this)).Locked.Length != 0)
				{
					goto __obf_state_819_18;
				}
				goto IL_0226;
			__obf_state_819_26:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)82)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.IpCharacter.CCharacterStory)(this)).Completed));
				goto IL_03af;
			__obf_state_819_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.IpCharacter.CCharacterStory)(this)).IPCharacterID));
				goto IL_01f9;
			__obf_state_819_16:
				if (((Cfg.IpCharacter.CCharacterStory)(this)).BattleID != 0)
				{
					goto __obf_state_819_17;
				}
				goto IL_00ca;
			__obf_state_819_28:
				if (((Cfg.IpCharacter.CCharacterStory)(this)).IPCharacterID != IPCharacterEnum.None)
				{
					goto __obf_state_819_12;
				}
				goto IL_01f9;
			__obf_state_819_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((568831901), (568831959)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.IpCharacter.CCharacterStory)(this)).Unlocked));
				goto IL_0369;
			__obf_state_819_9:
				if (((Cfg.IpCharacter.CCharacterStory)(this)).BattleAreaName != 0)
				{
					goto __obf_state_819_23;
				}
				goto IL_025c;
			__obf_state_819_8:
				if (((Cfg.IpCharacter.CCharacterStory)(this)).CoverImage.Length != 0)
				{
					goto __obf_state_819_1;
				}
				goto IL_063d;
			__obf_state_819_default:
				if (((Cfg.IpCharacter.CCharacterStory)(this)).ID != 0)
				{
					goto __obf_state_819_27;
				}
				goto IL_0347;
			__obf_state_819_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)66)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.IpCharacter.CCharacterStory)(this)).Locked));
				goto IL_0226;
			__obf_state_819_10:
				if (((Cfg.IpCharacter.CCharacterStory)(this)).StoryType != EStoryType.Null)
				{
					goto __obf_state_819_4;
				}
				goto IL_0383;
			__obf_state_819_11:
				if (((Cfg.IpCharacter.CCharacterStory)(this)).StoryLogicID != 0)
				{
					goto __obf_state_819_3;
				}
				goto IL_012f;
			__obf_state_819_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CCharacterStory)(this)).BattleID));
				goto IL_00ca;
			__obf_state_819_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CCharacterStory)(this)).BattleAreaName));
				goto IL_025c;
			__obf_state_819_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CCharacterStory)(this)).NameTextID));
				goto IL_02bd;
			__obf_state_819_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CCharacterStory)(this)).BattleName));
				goto IL_04ed;
			__obf_state_819_24:
				if (((Cfg.IpCharacter.CCharacterStory)(this)).BattleName != 0)
				{
					goto __obf_state_819_14;
				}
				goto IL_04ed;
			__obf_state_819_29:
				if (((Cfg.IpCharacter.CCharacterStory)(this)).DescriptionTextID != 0)
				{
					goto __obf_state_819_0;
				}
				goto IL_0292;
			__obf_state_819_21:
				((RepeatedField<Cfg.Commoncondition.CultivationConditionBase>)(competitionLimitList_)).WriteTo(ref output, (FieldCodec<Cfg.Commoncondition.CultivationConditionBase>)(_repeated_competitionLimitList_codec));
				((RepeatedField<Cfg.IpCharacter.CharacterStoryUnlock>)(characterStoryUnlockList_)).WriteTo(ref output, (FieldCodec<Cfg.IpCharacter.CharacterStoryUnlock>)(_repeated_characterStoryUnlockList_codec));
				((RepeatedField<Cfg.IpCharacter.RewardBase>)(rewardList_)).WriteTo(ref output, (FieldCodec<Cfg.IpCharacter.RewardBase>)(_repeated_rewardList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_819_31;
				}
				return;
			__obf_state_819_7:
				if (((Cfg.IpCharacter.CCharacterStory)(this)).NameTextID != 0)
				{
					goto __obf_state_819_2;
				}
				goto IL_02bd;
			__obf_state_819_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((1449687789), (-2044524574)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.IpCharacter.CCharacterStory)(this)).CoverImage));
				goto IL_063d;
			__obf_state_819_31:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_819_19:
				if (((Cfg.IpCharacter.CCharacterStory)(this)).Unlocked.Length != 0)
				{
					goto __obf_state_819_13;
				}
				goto IL_0369;
			__obf_state_819_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CCharacterStory)(this)).Sequence));
				goto IL_01ee;
			__obf_state_819_6:
				{
					if (((Cfg.IpCharacter.CCharacterStory)(this)).Completed.Length != 0)
					{
						goto __obf_state_819_26;
					}
					goto IL_03af;
				}
			IL_0226:
				goto __obf_state_819_19;
			IL_00f6:
				goto __obf_state_819_21;
			IL_01ee:
				goto __obf_state_819_7;
			IL_04ed:
				goto __obf_state_819_29;
			IL_02bd:
				goto __obf_state_819_10;
			IL_0292:
				goto __obf_state_819_20;
			IL_0383:
				goto __obf_state_819_11;
			IL_063d:
				goto __obf_state_819_15;
			IL_025c:
				goto __obf_state_819_24;
			IL_0369:
				goto __obf_state_819_6;
			IL_0347:
				goto __obf_state_819_28;
			IL_00ca:
				goto __obf_state_819_9;
			IL_01f9:
				goto __obf_state_819_25;
			IL_03af:
				goto __obf_state_819_16;
			IL_012f:
				goto __obf_state_819_8;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 29;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 24:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 17:
					if (((Cfg.IpCharacter.CCharacterStory)(this)).Locked.Length != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0681;
				case 22:
					if (((Cfg.IpCharacter.CCharacterStory)(this)).BattleID != 0)
					{
						num = 30;
						continue;
					}
					goto IL_0455;
				case 18:
					if (((Cfg.IpCharacter.CCharacterStory)(this)).BattleAreaName != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0100;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CCharacterStory)(this)).Sequence));
					goto IL_041e;
				case 10:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CCharacterStory)(this)).BattleAreaName))))));
					goto IL_0100;
				case 11:
					if (((Cfg.IpCharacter.CCharacterStory)(this)).CoverImage.Length != 0)
					{
						num = 21;
						continue;
					}
					goto IL_022a;
				case 8:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CCharacterStory)(this)).BattleName))));
					goto IL_053c;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.IpCharacter.CCharacterStory)(this)).IPCharacterID))));
					goto IL_0374;
				case 19:
					if (((Cfg.IpCharacter.CCharacterStory)(this)).StoryType != EStoryType.Null)
					{
						num = 14;
						continue;
					}
					goto IL_032c;
				case 16:
					if (((Cfg.IpCharacter.CCharacterStory)(this)).Completed.Length != 0)
					{
						num = 23;
						continue;
					}
					goto IL_016c;
				case 2:
					if (((Cfg.IpCharacter.CCharacterStory)(this)).BattleName != 0)
					{
						num = 8;
						continue;
					}
					goto IL_053c;
				case 21:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.IpCharacter.CCharacterStory)(this)).CoverImage))));
					goto IL_022a;
				case 26:
					if (((Cfg.IpCharacter.CCharacterStory)(this)).StoryLogicID != 0)
					{
						num = 31;
						continue;
					}
					goto IL_043f;
				case 28:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.IpCharacter.CCharacterStory)(this)).Unlocked));
					goto IL_0434;
				case 12:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.IpCharacter.CCharacterStory)(this)).Locked));
					goto IL_0681;
				case 6:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CCharacterStory)(this)).NameTextID))));
					goto IL_061c;
				case 20:
					if (((Cfg.IpCharacter.CCharacterStory)(this)).Unlocked.Length != 0)
					{
						num = 28;
						continue;
					}
					goto IL_0434;
				default:
					num2 = 0;
					if (((Cfg.IpCharacter.CCharacterStory)(this)).ID != 0)
					{
						num = 27;
						continue;
					}
					goto IL_037f;
				case 1:
					if (((Cfg.IpCharacter.CCharacterStory)(this)).NameTextID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_061c;
				case 25:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CCharacterStory)(this)).LimitTextID));
					goto IL_0547;
				case 13:
					if (((Cfg.IpCharacter.CCharacterStory)(this)).IPCharacterID != IPCharacterEnum.None)
					{
						num = 3;
						continue;
					}
					goto IL_0374;
				case 7:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Commoncondition.CultivationConditionBase>)(competitionLimitList_)).CalculateSize((FieldCodec<Cfg.Commoncondition.CultivationConditionBase>)(_repeated_competitionLimitList_codec))));
					num2 += ((RepeatedField<Cfg.IpCharacter.CharacterStoryUnlock>)(characterStoryUnlockList_)).CalculateSize((FieldCodec<Cfg.IpCharacter.CharacterStoryUnlock>)(_repeated_characterStoryUnlockList_codec));
					num2 += ((RepeatedField<Cfg.IpCharacter.RewardBase>)(rewardList_)).CalculateSize((FieldCodec<Cfg.IpCharacter.RewardBase>)(_repeated_rewardList_codec));
					if (_unknownFields != null)
					{
						num = 24;
						continue;
					}
					break;
				case 31:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CCharacterStory)(this)).StoryLogicID));
					goto IL_043f;
				case 14:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.IpCharacter.CCharacterStory)(this)).StoryType))));
					goto IL_032c;
				case 23:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.IpCharacter.CCharacterStory)(this)).Completed));
					goto IL_016c;
				case 30:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CCharacterStory)(this)).BattleID))));
					goto IL_0455;
				case 27:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CCharacterStory)(this)).ID));
					goto IL_037f;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CCharacterStory)(this)).DescriptionTextID))));
					goto IL_021f;
				case 0:
					if (((Cfg.IpCharacter.CCharacterStory)(this)).LimitTextID != 0)
					{
						num = 25;
						continue;
					}
					goto IL_0547;
				case 15:
					if (((Cfg.IpCharacter.CCharacterStory)(this)).DescriptionTextID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_021f;
				case 9:
					{
						if (((Cfg.IpCharacter.CCharacterStory)(this)).Sequence != 0)
						{
							num = 4;
							continue;
						}
						goto IL_041e;
					}
					IL_022a:
					num = 17;
					continue;
					IL_021f:
					num = 0;
					continue;
					IL_0547:
					num = 7;
					continue;
					IL_041e:
					num = 1;
					continue;
					IL_037f:
					num = 13;
					continue;
					IL_061c:
					num = 19;
					continue;
					IL_0434:
					num = 16;
					continue;
					IL_0100:
					num = 2;
					continue;
					IL_043f:
					num = 11;
					continue;
					IL_0681:
					num = 20;
					continue;
					IL_016c:
					num = 22;
					continue;
					IL_0455:
					num = 18;
					continue;
					IL_032c:
					num = 26;
					continue;
					IL_0374:
					num = 9;
					continue;
					IL_053c:
					num = 15;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCharacterStory other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_820_default;
			__obf_state_820_2:
				((Cfg.IpCharacter.CCharacterStory)(this)).BattleID = (((Cfg.IpCharacter.CCharacterStory)(other)).BattleID);
				goto IL_0185;
			__obf_state_820_default:
				if (((Cfg.IpCharacter.CCharacterStory)(other)).ID != 0)
				{
					goto __obf_state_820_17;
				}
				goto IL_02f7;
			__obf_state_820_19:
				if (((Cfg.IpCharacter.CCharacterStory)(other)).Completed.Length != 0)
				{
					goto __obf_state_820_28;
				}
				goto IL_0149;
			__obf_state_820_29:
				if (((Cfg.IpCharacter.CCharacterStory)(other)).Unlocked.Length != 0)
				{
					goto __obf_state_820_18;
				}
				goto IL_026c;
			__obf_state_820_27:
				((Cfg.IpCharacter.CCharacterStory)(this)).BattleName = (((Cfg.IpCharacter.CCharacterStory)(other)).BattleName);
				goto IL_017a;
			__obf_state_820_7:
				((Cfg.IpCharacter.CCharacterStory)(this)).Locked = (string)(((Cfg.IpCharacter.CCharacterStory)(other)).Locked);
				goto IL_044f;
			__obf_state_820_14:
				((Cfg.IpCharacter.CCharacterStory)(this)).NameTextID = (((Cfg.IpCharacter.CCharacterStory)(other)).NameTextID);
				goto IL_02ec;
			__obf_state_820_24:
				((Cfg.IpCharacter.CCharacterStory)(this)).CoverImage = (string)(((Cfg.IpCharacter.CCharacterStory)(other)).CoverImage);
				goto IL_0256;
			__obf_state_820_20:
				if (((Cfg.IpCharacter.CCharacterStory)(other)).BattleAreaName != 0)
				{
					goto __obf_state_820_9;
				}
				goto IL_02d5;
			__obf_state_820_25:
				if (((Cfg.IpCharacter.CCharacterStory)(other)).Locked.Length != 0)
				{
					goto __obf_state_820_7;
				}
				goto IL_044f;
			__obf_state_820_1:
				if (((Cfg.IpCharacter.CCharacterStory)(other)).StoryType != EStoryType.Null)
				{
					goto __obf_state_820_6;
				}
				goto IL_00bf;
			__obf_state_820_13:
				((Cfg.IpCharacter.CCharacterStory)(this)).DescriptionTextID = (((Cfg.IpCharacter.CCharacterStory)(other)).DescriptionTextID);
				goto IL_037e;
			__obf_state_820_10:
				if (((Cfg.IpCharacter.CCharacterStory)(other)).Sequence != 0)
				{
					goto __obf_state_820_11;
				}
				goto IL_0239;
			__obf_state_820_26:
				if (((Cfg.IpCharacter.CCharacterStory)(other)).StoryLogicID != 0)
				{
					goto __obf_state_820_22;
				}
				goto IL_03c1;
			__obf_state_820_28:
				((Cfg.IpCharacter.CCharacterStory)(this)).Completed = (string)(((Cfg.IpCharacter.CCharacterStory)(other)).Completed);
				goto IL_0149;
			__obf_state_820_8:
				if (((Cfg.IpCharacter.CCharacterStory)(other)).NameTextID != 0)
				{
					goto __obf_state_820_14;
				}
				goto IL_02ec;
			__obf_state_820_23:
				((Cfg.IpCharacter.CCharacterStory)(this)).IPCharacterID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.IpCharacter.CCharacterStory)(other)).IPCharacterID);
				goto IL_0389;
			__obf_state_820_15:
				if (((Cfg.IpCharacter.CCharacterStory)(other)).BattleName != 0)
				{
					goto __obf_state_820_27;
				}
				goto IL_017a;
			__obf_state_820_17:
				((Cfg.IpCharacter.CCharacterStory)(this)).ID = (((Cfg.IpCharacter.CCharacterStory)(other)).ID);
				goto IL_02f7;
			__obf_state_820_22:
				((Cfg.IpCharacter.CCharacterStory)(this)).StoryLogicID = (((Cfg.IpCharacter.CCharacterStory)(other)).StoryLogicID);
				goto IL_03c1;
			__obf_state_820_11:
				((Cfg.IpCharacter.CCharacterStory)(this)).Sequence = (((Cfg.IpCharacter.CCharacterStory)(other)).Sequence);
				goto IL_0239;
			__obf_state_820_0:
				((Cfg.IpCharacter.CCharacterStory)(this)).LimitTextID = (((Cfg.IpCharacter.CCharacterStory)(other)).LimitTextID);
				goto IL_016f;
			__obf_state_820_30:
				if (((Cfg.IpCharacter.CCharacterStory)(other)).LimitTextID != 0)
				{
					goto __obf_state_820_0;
				}
				goto IL_016f;
			__obf_state_820_5:
				if (((Cfg.IpCharacter.CCharacterStory)(other)).CoverImage.Length != 0)
				{
					goto __obf_state_820_24;
				}
				goto IL_0256;
			__obf_state_820_18:
				((Cfg.IpCharacter.CCharacterStory)(this)).Unlocked = (string)(((Cfg.IpCharacter.CCharacterStory)(other)).Unlocked);
				goto IL_026c;
			__obf_state_820_9:
				((Cfg.IpCharacter.CCharacterStory)(this)).BattleAreaName = (((Cfg.IpCharacter.CCharacterStory)(other)).BattleAreaName);
				goto IL_02d5;
			__obf_state_820_12:
				if (((Cfg.IpCharacter.CCharacterStory)(other)).BattleID != 0)
				{
					goto __obf_state_820_2;
				}
				goto IL_0185;
			__obf_state_820_3:
				if (((Cfg.IpCharacter.CCharacterStory)(other)).DescriptionTextID != 0)
				{
					goto __obf_state_820_13;
				}
				goto IL_037e;
			__obf_state_820_6:
				((Cfg.IpCharacter.CCharacterStory)(this)).StoryType = (Cfg.IpCharacter.EStoryType)((int)((Cfg.IpCharacter.CCharacterStory)(other)).StoryType);
				goto IL_00bf;
			__obf_state_820_21:
				if (((Cfg.IpCharacter.CCharacterStory)(other)).IPCharacterID != IPCharacterEnum.None)
				{
					goto __obf_state_820_23;
				}
				goto IL_0389;
			__obf_state_820_16:
				{
					((RepeatedField<Cfg.Commoncondition.CultivationConditionBase>)(competitionLimitList_)).Add((IEnumerable<Cfg.Commoncondition.CultivationConditionBase>)(other.competitionLimitList_));
					((RepeatedField<Cfg.IpCharacter.CharacterStoryUnlock>)(characterStoryUnlockList_)).Add((IEnumerable<Cfg.IpCharacter.CharacterStoryUnlock>)(other.characterStoryUnlockList_));
					((RepeatedField<Cfg.IpCharacter.RewardBase>)(rewardList_)).Add((IEnumerable<Cfg.IpCharacter.RewardBase>)(other.rewardList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_044f:
				goto __obf_state_820_29;
			IL_017a:
				goto __obf_state_820_3;
			IL_016f:
				goto __obf_state_820_16;
			IL_02f7:
				goto __obf_state_820_21;
			IL_0389:
				goto __obf_state_820_10;
			IL_026c:
				goto __obf_state_820_19;
			IL_03c1:
				goto __obf_state_820_5;
			IL_0239:
				goto __obf_state_820_8;
			IL_037e:
				goto __obf_state_820_30;
			IL_0149:
				goto __obf_state_820_12;
			IL_00bf:
				goto __obf_state_820_26;
			IL_0185:
				goto __obf_state_820_20;
			IL_02d5:
				goto __obf_state_820_15;
			IL_0256:
				goto __obf_state_820_25;
			IL_02ec:
				goto __obf_state_820_1;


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
				int num = 22;
				while (true)
				{
					switch (num)
					{
					case 12:
						num = ((num2 == (uint)(537900291 ^ 0x200FB563)) ? 31 : 33);
						continue;
					case 0:
						((Cfg.IpCharacter.CCharacterStory)(this)).StoryType = (Cfg.IpCharacter.EStoryType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 14:
						((Cfg.IpCharacter.CCharacterStory)(this)).IPCharacterID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 16:
						num = ((num2 != (uint)82) ? 43 : 10);
						continue;
					case 4:
						num = ((num2 > (uint)16) ? 27 : 28);
						continue;
					case 34:
						if (num2 != (uint)(146))
						{
							goto IL_0215;
						}
						num = 29;
						continue;
					case 1:
						((Cfg.IpCharacter.CCharacterStory)(this)).Unlocked = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 31:
						((Cfg.IpCharacter.CCharacterStory)(this)).BattleAreaName = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 27:
						num = ((num2 == (uint)(24)) ? 30 : 9);
						continue;
					case 15:
						((Cfg.IpCharacter.CCharacterStory)(this)).CoverImage = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 3:
						((Cfg.IpCharacter.CCharacterStory)(this)).BattleID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 23:
						num = ((num2 != (uint)(0x17CF41DD ^ 399458647)) ? 34 : 17);
						continue;
					case 25:
						num = ((num2 > (uint)ExprUtility.Add((-171522565), (171522685))) ? 35 : 26);
						continue;
					case 13:
						((RepeatedField<Cfg.Commoncondition.CultivationConditionBase>)(competitionLimitList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Commoncondition.CultivationConditionBase>)(_repeated_competitionLimitList_codec));
						break;
					case 37:
						if (num2 != (uint)16)
						{
							goto IL_0215;
						}
						num = 14;
						continue;
					case 7:
						num = ((num2 == (uint)66) ? 11 : 42);
						continue;
					case 8:
						num = ((num2 > (uint)32) ? 36 : 4);
						continue;
					case 19:
						num = ((num2 != (uint)ExprUtility.Add((878968331), (-878968291))) ? 18 : 0);
						continue;
					case 6:
						if (num2 != (uint)(120))
						{
							goto IL_0215;
						}
						num = 2;
						continue;
					case 29:
						((RepeatedField<Cfg.IpCharacter.RewardBase>)(rewardList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.IpCharacter.RewardBase>)(_repeated_rewardList_codec));
						break;
					case 32:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 22:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 28:
						num = ((num2 != (uint)8) ? 37 : 20);
						continue;
					case 26:
						num = ((num2 == (uint)(112)) ? 24 : 6);
						continue;
					case 36:
						num = ((num2 > (uint)(2107430259 ^ 0x7D9CD543)) ? 39 : 19);
						continue;
					case 18:
						if (num2 == (uint)(2107430259 ^ 0x7D9CD543))
						{
							num = 21;
							continue;
						}
						goto IL_0215;
					case 33:
						if (num2 != (uint)104)
						{
							goto IL_0215;
						}
						num = 38;
						continue;
					case 39:
						num = ((num2 != (uint)(58)) ? 7 : 15);
						continue;
					default:
						num = ((num2 <= (uint)(0x21E7AF9D ^ 568831959)) ? 8 : 44);
						continue;
					case 2:
						((Cfg.IpCharacter.CCharacterStory)(this)).LimitTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						((RepeatedField<Cfg.IpCharacter.CharacterStoryUnlock>)(characterStoryUnlockList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.IpCharacter.CharacterStoryUnlock>)(_repeated_characterStoryUnlockList_codec));
						break;
					case 30:
						((Cfg.IpCharacter.CCharacterStory)(this)).Sequence = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 43:
						if (num2 == (uint)(88))
						{
							num = 3;
							continue;
						}
						goto IL_0215;
					case 11:
						((Cfg.IpCharacter.CCharacterStory)(this)).Locked = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 9:
						if (num2 == (uint)32)
						{
							num = 41;
							continue;
						}
						goto IL_0215;
					case 35:
						num = ((num2 != (uint)ExprUtility.Multiply((-846042475), (-2037088262))) ? 23 : 13);
						continue;
					case 21:
						((Cfg.IpCharacter.CCharacterStory)(this)).StoryLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						((Cfg.IpCharacter.CCharacterStory)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 42:
						if (num2 == (uint)ExprUtility.Xor((568831901), (568831959)))
						{
							num = 1;
							continue;
						}
						goto IL_0215;
					case 38:
						((Cfg.IpCharacter.CCharacterStory)(this)).BattleName = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 24:
						((Cfg.IpCharacter.CCharacterStory)(this)).DescriptionTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 40:
						num = ((num2 <= (uint)(88)) ? 16 : 12);
						continue;
					case 41:
						((Cfg.IpCharacter.CCharacterStory)(this)).NameTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						((Cfg.IpCharacter.CCharacterStory)(this)).Completed = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 44:
						{
							num = ((num2 > (uint)104) ? 25 : 40);
							continue;
						}
						IL_0215:
						num = 32;
						continue;
					}
					break;
				}
			}
		}
	}
}
