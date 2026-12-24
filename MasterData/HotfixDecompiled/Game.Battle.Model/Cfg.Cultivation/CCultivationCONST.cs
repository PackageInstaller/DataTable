namespace Cfg.Cultivation
{
	public sealed class CCultivationCONST : IMessage<CCultivationCONST>, IMessage, IEquatable<CCultivationCONST>, IDeepCloneable<CCultivationCONST>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationCONST> _parser = new MessageParser<CCultivationCONST>(() => new CCultivationCONST());

		private UnknownFieldSet _unknownFields;

		public const int BasicRestPressureDecreaseFieldNumber = 1;

		private int basicRestPressureDecrease_;

		public const int BasicNightChatPressureDecreaseFieldNumber = 2;

		private int basicNightChatPressureDecrease_;

		public const int StandbyStoryIDFieldNumber = 3;

		private int standbyStoryID_;

		public const int OneClickArrangementLogicIDFieldNumber = 4;

		private int oneClickArrangementLogicID_;

		public const int OneClickArrangementTipsTextIDFieldNumber = 5;

		private int oneClickArrangementTipsTextID_;

		public const int TurnAroundStoryIDFieldNumber = 6;

		private int turnAroundStoryID_;

		public const int CancelArrangementEmojiIDFieldNumber = 7;

		private int cancelArrangementEmojiID_;

		public const int CancelArrangementIDFieldNumber = 8;

		private int cancelArrangementID_;

		public const int CancelArrangementLogicIDFieldNumber = 9;

		private int cancelArrangementLogicID_;

		public const int ExplosionPointScheduleIDFieldNumber = 10;

		private int explosionPointScheduleID_;

		public const int ExplosionPointTextIDFieldNumber = 11;

		private int explosionPointTextID_;

		public const int PressureMaxAttentionTextIDFieldNumber = 12;

		private int pressureMaxAttentionTextID_;

		public const int LiveCharacterCountLimitFieldNumber = 13;

		private int liveCharacterCountLimit_;

		public const int GoldCardInheritRequiredValueFieldNumber = 14;

		private int goldCardInheritRequiredValue_;

		public const int PurpleCardInheritRequiredValueFieldNumber = 15;

		private int purpleCardInheritRequiredValue_;

		public const int BlueCardInheritRequiredValueFieldNumber = 16;

		private int blueCardInheritRequiredValue_;

		public const int GreenCardInheritRequiredValueFieldNumber = 17;

		private int greenCardInheritRequiredValue_;

		public const int ScriptTypeLiveCharacterCountLimitFieldNumber = 18;

		private int scriptTypeLiveCharacterCountLimit_;

		public const int MaxLiveCharacterCountFieldNumber = 19;

		private int maxLiveCharacterCount_;

		public const int ScheduleLikeChangeProbabilityFieldNumber = 20;

		private int scheduleLikeChangeProbability_;

		public const int ScheduleLikeChangeValueFieldNumber = 21;

		private int scheduleLikeChangeValue_;

		public const int ScheduleSuccessLikeChangeValueFieldNumber = 22;

		private int scheduleSuccessLikeChangeValue_;

		public const int ScheduleWatchLikeToOwnerChangeValueFieldNumber = 23;

		private int scheduleWatchLikeToOwnerChangeValue_;

		public const int ScheduleNotWatchLikeToOwnerChangeValueFieldNumber = 24;

		private int scheduleNotWatchLikeToOwnerChangeValue_;

		public const int CardShopRedPointShowLimitFieldNumber = 25;

		private int cardShopRedPointShowLimit_;

		public const int GoldCardExampleIDFieldNumber = 26;

		private int goldCardExampleID_;

		public const int PurpleCardExampleIDFieldNumber = 27;

		private int purpleCardExampleID_;

		public const int BlueCardExampleIDFieldNumber = 28;

		private int blueCardExampleID_;

		public const int GreenCardExampleIDFieldNumber = 29;

		private int greenCardExampleID_;

		public const int MemoryCardMaximumValueFieldNumber = 30;

		private int memoryCardMaximumValue_;

		public const int NightBattleRefreshOpenFieldNumber = 31;

		private bool nightBattleRefreshOpen_;

		public const int PlaceholderTextidFieldNumber = 32;

		private int placeholderTextid_;

		public const int GrandSlamScriptIDFieldNumber = 33;

		private int grandSlamScriptID_;

		public const int StoryRandomChoiceCntFieldNumber = 34;

		private int storyRandomChoiceCnt_;

		public const int Day1ArrangeScheduleIdFieldNumber = 35;

		private int day1ArrangeScheduleId_;

		public const int Day2ArrangeScheduleIdFieldNumber = 36;

		private int day2ArrangeScheduleId_;

		public const int Day3MatchDayScheduleIdFieldNumber = 37;

		private int day3MatchDayScheduleId_;

		public const int PrepareUnlockScheduleIdFieldNumber = 38;

		private int prepareUnlockScheduleId_;

		public const int InvestigateUnlockScheduleIdFieldNumber = 39;

		private int investigateUnlockScheduleId_;

		public const int IntelligenceMaxCountFieldNumber = 40;

		private int intelligenceMaxCount_;

		public const int AssistCardEquipLevelFieldNumber = 41;

		private int assistCardEquipLevel_;

		public const int MaxTrainRewardDeviationFieldNumber = 42;

		private int maxTrainRewardDeviation_;

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationCONST> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.CCultivationCONST.Descriptor;

		[DebuggerNonUserCode]
		public int BasicRestPressureDecrease
		{
			get
			{
				return basicRestPressureDecrease_;
			}
			set
			{
				basicRestPressureDecrease_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BasicNightChatPressureDecrease
		{
			get
			{
				return basicNightChatPressureDecrease_;
			}
			set
			{
				basicNightChatPressureDecrease_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StandbyStoryID
		{
			get
			{
				return standbyStoryID_;
			}
			set
			{
				standbyStoryID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int OneClickArrangementLogicID
		{
			get
			{
				return oneClickArrangementLogicID_;
			}
			set
			{
				oneClickArrangementLogicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int OneClickArrangementTipsTextID
		{
			get
			{
				return oneClickArrangementTipsTextID_;
			}
			set
			{
				oneClickArrangementTipsTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TurnAroundStoryID
		{
			get
			{
				return turnAroundStoryID_;
			}
			set
			{
				turnAroundStoryID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CancelArrangementEmojiID
		{
			get
			{
				return cancelArrangementEmojiID_;
			}
			set
			{
				cancelArrangementEmojiID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CancelArrangementID
		{
			get
			{
				return cancelArrangementID_;
			}
			set
			{
				cancelArrangementID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CancelArrangementLogicID
		{
			get
			{
				return cancelArrangementLogicID_;
			}
			set
			{
				cancelArrangementLogicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ExplosionPointScheduleID
		{
			get
			{
				return explosionPointScheduleID_;
			}
			set
			{
				explosionPointScheduleID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ExplosionPointTextID
		{
			get
			{
				return explosionPointTextID_;
			}
			set
			{
				explosionPointTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PressureMaxAttentionTextID
		{
			get
			{
				return pressureMaxAttentionTextID_;
			}
			set
			{
				pressureMaxAttentionTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LiveCharacterCountLimit
		{
			get
			{
				return liveCharacterCountLimit_;
			}
			set
			{
				liveCharacterCountLimit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int GoldCardInheritRequiredValue
		{
			get
			{
				return goldCardInheritRequiredValue_;
			}
			set
			{
				goldCardInheritRequiredValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PurpleCardInheritRequiredValue
		{
			get
			{
				return purpleCardInheritRequiredValue_;
			}
			set
			{
				purpleCardInheritRequiredValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BlueCardInheritRequiredValue
		{
			get
			{
				return blueCardInheritRequiredValue_;
			}
			set
			{
				blueCardInheritRequiredValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int GreenCardInheritRequiredValue
		{
			get
			{
				return greenCardInheritRequiredValue_;
			}
			set
			{
				greenCardInheritRequiredValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScriptTypeLiveCharacterCountLimit
		{
			get
			{
				return scriptTypeLiveCharacterCountLimit_;
			}
			set
			{
				scriptTypeLiveCharacterCountLimit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxLiveCharacterCount
		{
			get
			{
				return maxLiveCharacterCount_;
			}
			set
			{
				maxLiveCharacterCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleLikeChangeProbability
		{
			get
			{
				return scheduleLikeChangeProbability_;
			}
			set
			{
				scheduleLikeChangeProbability_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleLikeChangeValue
		{
			get
			{
				return scheduleLikeChangeValue_;
			}
			set
			{
				scheduleLikeChangeValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleSuccessLikeChangeValue
		{
			get
			{
				return scheduleSuccessLikeChangeValue_;
			}
			set
			{
				scheduleSuccessLikeChangeValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleWatchLikeToOwnerChangeValue
		{
			get
			{
				return scheduleWatchLikeToOwnerChangeValue_;
			}
			set
			{
				scheduleWatchLikeToOwnerChangeValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleNotWatchLikeToOwnerChangeValue
		{
			get
			{
				return scheduleNotWatchLikeToOwnerChangeValue_;
			}
			set
			{
				scheduleNotWatchLikeToOwnerChangeValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CardShopRedPointShowLimit
		{
			get
			{
				return cardShopRedPointShowLimit_;
			}
			set
			{
				cardShopRedPointShowLimit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int GoldCardExampleID
		{
			get
			{
				return goldCardExampleID_;
			}
			set
			{
				goldCardExampleID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PurpleCardExampleID
		{
			get
			{
				return purpleCardExampleID_;
			}
			set
			{
				purpleCardExampleID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BlueCardExampleID
		{
			get
			{
				return blueCardExampleID_;
			}
			set
			{
				blueCardExampleID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int GreenCardExampleID
		{
			get
			{
				return greenCardExampleID_;
			}
			set
			{
				greenCardExampleID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MemoryCardMaximumValue
		{
			get
			{
				return memoryCardMaximumValue_;
			}
			set
			{
				memoryCardMaximumValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool NightBattleRefreshOpen
		{
			get
			{
				return nightBattleRefreshOpen_;
			}
			set
			{
				nightBattleRefreshOpen_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PlaceholderTextid
		{
			get
			{
				return placeholderTextid_;
			}
			set
			{
				placeholderTextid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int GrandSlamScriptID
		{
			get
			{
				return grandSlamScriptID_;
			}
			set
			{
				grandSlamScriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StoryRandomChoiceCnt
		{
			get
			{
				return storyRandomChoiceCnt_;
			}
			set
			{
				storyRandomChoiceCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Day1ArrangeScheduleId
		{
			get
			{
				return day1ArrangeScheduleId_;
			}
			set
			{
				day1ArrangeScheduleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Day2ArrangeScheduleId
		{
			get
			{
				return day2ArrangeScheduleId_;
			}
			set
			{
				day2ArrangeScheduleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Day3MatchDayScheduleId
		{
			get
			{
				return day3MatchDayScheduleId_;
			}
			set
			{
				day3MatchDayScheduleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PrepareUnlockScheduleId
		{
			get
			{
				return prepareUnlockScheduleId_;
			}
			set
			{
				prepareUnlockScheduleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InvestigateUnlockScheduleId
		{
			get
			{
				return investigateUnlockScheduleId_;
			}
			set
			{
				investigateUnlockScheduleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IntelligenceMaxCount
		{
			get
			{
				return intelligenceMaxCount_;
			}
			set
			{
				intelligenceMaxCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AssistCardEquipLevel
		{
			get
			{
				return assistCardEquipLevel_;
			}
			set
			{
				assistCardEquipLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxTrainRewardDeviation
		{
			get
			{
				return maxTrainRewardDeviation_;
			}
			set
			{
				maxTrainRewardDeviation_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CCultivationCONST()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationCONST(CCultivationCONST other)
			: this()
		{
			basicRestPressureDecrease_ = other.basicRestPressureDecrease_;
			basicNightChatPressureDecrease_ = other.basicNightChatPressureDecrease_;
			standbyStoryID_ = other.standbyStoryID_;
			oneClickArrangementLogicID_ = other.oneClickArrangementLogicID_;
			oneClickArrangementTipsTextID_ = other.oneClickArrangementTipsTextID_;
			turnAroundStoryID_ = other.turnAroundStoryID_;
			cancelArrangementEmojiID_ = other.cancelArrangementEmojiID_;
			cancelArrangementID_ = other.cancelArrangementID_;
			cancelArrangementLogicID_ = other.cancelArrangementLogicID_;
			explosionPointScheduleID_ = other.explosionPointScheduleID_;
			explosionPointTextID_ = other.explosionPointTextID_;
			pressureMaxAttentionTextID_ = other.pressureMaxAttentionTextID_;
			liveCharacterCountLimit_ = other.liveCharacterCountLimit_;
			goldCardInheritRequiredValue_ = other.goldCardInheritRequiredValue_;
			purpleCardInheritRequiredValue_ = other.purpleCardInheritRequiredValue_;
			blueCardInheritRequiredValue_ = other.blueCardInheritRequiredValue_;
			greenCardInheritRequiredValue_ = other.greenCardInheritRequiredValue_;
			scriptTypeLiveCharacterCountLimit_ = other.scriptTypeLiveCharacterCountLimit_;
			maxLiveCharacterCount_ = other.maxLiveCharacterCount_;
			scheduleLikeChangeProbability_ = other.scheduleLikeChangeProbability_;
			scheduleLikeChangeValue_ = other.scheduleLikeChangeValue_;
			scheduleSuccessLikeChangeValue_ = other.scheduleSuccessLikeChangeValue_;
			scheduleWatchLikeToOwnerChangeValue_ = other.scheduleWatchLikeToOwnerChangeValue_;
			scheduleNotWatchLikeToOwnerChangeValue_ = other.scheduleNotWatchLikeToOwnerChangeValue_;
			cardShopRedPointShowLimit_ = other.cardShopRedPointShowLimit_;
			goldCardExampleID_ = other.goldCardExampleID_;
			purpleCardExampleID_ = other.purpleCardExampleID_;
			blueCardExampleID_ = other.blueCardExampleID_;
			greenCardExampleID_ = other.greenCardExampleID_;
			memoryCardMaximumValue_ = other.memoryCardMaximumValue_;
			nightBattleRefreshOpen_ = other.nightBattleRefreshOpen_;
			placeholderTextid_ = other.placeholderTextid_;
			grandSlamScriptID_ = other.grandSlamScriptID_;
			storyRandomChoiceCnt_ = other.storyRandomChoiceCnt_;
			day1ArrangeScheduleId_ = other.day1ArrangeScheduleId_;
			day2ArrangeScheduleId_ = other.day2ArrangeScheduleId_;
			day3MatchDayScheduleId_ = other.day3MatchDayScheduleId_;
			prepareUnlockScheduleId_ = other.prepareUnlockScheduleId_;
			investigateUnlockScheduleId_ = other.investigateUnlockScheduleId_;
			intelligenceMaxCount_ = other.intelligenceMaxCount_;
			assistCardEquipLevel_ = other.assistCardEquipLevel_;
			maxTrainRewardDeviation_ = other.maxTrainRewardDeviation_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationCONST Clone()
		{
			return new CCultivationCONST(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.CCultivationCONST)(this)).Equals((Cfg.Cultivation.CCultivationCONST)(other as CCultivationCONST));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationCONST other)
		{
			int num = ((other != null) ? 63 : 57);
			while (true)
			{
				switch (num)
				{
				case 83:
					return (byte)(0) != 0;
				case 86:
					return (byte)(0) != 0;
				case 10:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).IntelligenceMaxCount == ((Cfg.Cultivation.CCultivationCONST)(other)).IntelligenceMaxCount) ? 84 : 66);
					break;
				case 27:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).PlaceholderTextid != ((Cfg.Cultivation.CCultivationCONST)(other)).PlaceholderTextid) ? 79 : 77);
					break;
				case 52:
					return (byte)(0) != 0;
				case 37:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 42:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 77:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).GrandSlamScriptID == ((Cfg.Cultivation.CCultivationCONST)(other)).GrandSlamScriptID) ? 44 : 31);
					break;
				case 71:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementLogicID != ((Cfg.Cultivation.CCultivationCONST)(other)).CancelArrangementLogicID) ? 72 : 9);
					break;
				case 78:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).OneClickArrangementTipsTextID == ((Cfg.Cultivation.CCultivationCONST)(other)).OneClickArrangementTipsTextID) ? 80 : 75);
					break;
				case 1:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).GoldCardExampleID == ((Cfg.Cultivation.CCultivationCONST)(other)).GoldCardExampleID) ? 64 : 22);
					break;
				case 39:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).Day2ArrangeScheduleId == ((Cfg.Cultivation.CCultivationCONST)(other)).Day2ArrangeScheduleId) ? 25 : 34);
					break;
				case 64:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).PurpleCardExampleID != ((Cfg.Cultivation.CCultivationCONST)(other)).PurpleCardExampleID) ? 82 : 50);
					break;
				case 35:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).StandbyStoryID == ((Cfg.Cultivation.CCultivationCONST)(other)).StandbyStoryID) ? 53 : 30);
					break;
				case 12:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).LiveCharacterCountLimit != ((Cfg.Cultivation.CCultivationCONST)(other)).LiveCharacterCountLimit) ? 61 : 0);
					break;
				case 41:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementEmojiID != ((Cfg.Cultivation.CCultivationCONST)(other)).CancelArrangementEmojiID) ? 45 : 70);
					break;
				case 23:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleSuccessLikeChangeValue == ((Cfg.Cultivation.CCultivationCONST)(other)).ScheduleSuccessLikeChangeValue) ? 40 : 21);
					break;
				case 61:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 74:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).BlueCardInheritRequiredValue != ((Cfg.Cultivation.CCultivationCONST)(other)).BlueCardInheritRequiredValue) ? 38 : 76);
					break;
				case 28:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).CardShopRedPointShowLimit != ((Cfg.Cultivation.CCultivationCONST)(other)).CardShopRedPointShowLimit) ? 6 : 1);
					break;
				case 26:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).MaxLiveCharacterCount != ((Cfg.Cultivation.CCultivationCONST)(other)).MaxLiveCharacterCount) ? 48 : 32);
					break;
				case 54:
					return (byte)(0) != 0;
				case 29:
					return (byte)(0) != 0;
				case 87:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).InvestigateUnlockScheduleId != ((Cfg.Cultivation.CCultivationCONST)(other)).InvestigateUnlockScheduleId) ? 54 : 10);
					break;
				case 48:
					return (byte)(0) != 0;
				case 53:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).OneClickArrangementLogicID != ((Cfg.Cultivation.CCultivationCONST)(other)).OneClickArrangementLogicID) ? 51 : 78);
					break;
				case 79:
					return (byte)(0) != 0;
				case 50:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).BlueCardExampleID != ((Cfg.Cultivation.CCultivationCONST)(other)).BlueCardExampleID) ? 4 : 3);
					break;
				case 24:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).ScriptTypeLiveCharacterCountLimit != ((Cfg.Cultivation.CCultivationCONST)(other)).ScriptTypeLiveCharacterCountLimit) ? 13 : 26);
					break;
				case 80:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).TurnAroundStoryID == ((Cfg.Cultivation.CCultivationCONST)(other)).TurnAroundStoryID) ? 41 : 81);
					break;
				case 67:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleLikeChangeValue == ((Cfg.Cultivation.CCultivationCONST)(other)).ScheduleLikeChangeValue) ? 23 : 7);
					break;
				case 11:
					return (byte)(0) != 0;
				case 14:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 66:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).GreenCardExampleID == ((Cfg.Cultivation.CCultivationCONST)(other)).GreenCardExampleID) ? 2 : 42);
					break;
				case 21:
					return (byte)(0) != 0;
				case 20:
					return (byte)(0) != 0;
				case 65:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 25:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).Day3MatchDayScheduleId == ((Cfg.Cultivation.CCultivationCONST)(other)).Day3MatchDayScheduleId) ? 69 : 86);
					break;
				case 38:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 68:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).MaxTrainRewardDeviation != ((Cfg.Cultivation.CCultivationCONST)(other)).MaxTrainRewardDeviation) ? 29 : 36);
					break;
				case 51:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 22:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).MemoryCardMaximumValue != ((Cfg.Cultivation.CCultivationCONST)(other)).MemoryCardMaximumValue) ? 60 : 59);
					break;
				case 59:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).NightBattleRefreshOpen == ((Cfg.Cultivation.CCultivationCONST)(other)).NightBattleRefreshOpen) ? 27 : 18);
					break;
				case 17:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).ExplosionPointTextID != ((Cfg.Cultivation.CCultivationCONST)(other)).ExplosionPointTextID) ? 8 : 47);
					break;
				case 72:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 44:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).StoryRandomChoiceCnt == ((Cfg.Cultivation.CCultivationCONST)(other)).StoryRandomChoiceCnt) ? 46 : 62);
					break;
				case 82:
					return (byte)(0) != 0;
				case 69:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).PrepareUnlockScheduleId != ((Cfg.Cultivation.CCultivationCONST)(other)).PrepareUnlockScheduleId) ? 15 : 87);
					break;
				case 73:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).BasicRestPressureDecrease != ((Cfg.Cultivation.CCultivationCONST)(other)).BasicRestPressureDecrease) ? 49 : 43);
					break;
				case 0:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).GoldCardInheritRequiredValue != ((Cfg.Cultivation.CCultivationCONST)(other)).GoldCardInheritRequiredValue) ? 20 : 58);
					break;
				case 33:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleNotWatchLikeToOwnerChangeValue != ((Cfg.Cultivation.CCultivationCONST)(other)).ScheduleNotWatchLikeToOwnerChangeValue) ? 56 : 28);
					break;
				case 40:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleWatchLikeToOwnerChangeValue != ((Cfg.Cultivation.CCultivationCONST)(other)).ScheduleWatchLikeToOwnerChangeValue) ? 16 : 33);
					break;
				case 56:
					return (byte)(0) != 0;
				case 85:
					return (byte)(0) != 0;
				case 47:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).PressureMaxAttentionTextID == ((Cfg.Cultivation.CCultivationCONST)(other)).PressureMaxAttentionTextID) ? 12 : 39);
					break;
				case 76:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).GreenCardInheritRequiredValue == ((Cfg.Cultivation.CCultivationCONST)(other)).GreenCardInheritRequiredValue) ? 24 : 55);
					break;
				case 9:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).ExplosionPointScheduleID == ((Cfg.Cultivation.CCultivationCONST)(other)).ExplosionPointScheduleID) ? 17 : 52);
					break;
				case 18:
					return (byte)(0) != 0;
				case 30:
					return (byte)(0) != 0;
				case 19:
					return (byte)(1) != 0;
				case 70:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementID != ((Cfg.Cultivation.CCultivationCONST)(other)).CancelArrangementID) ? 65 : 71);
					break;
				case 45:
					return (byte)(0) != 0;
				case 84:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).AssistCardEquipLevel != ((Cfg.Cultivation.CCultivationCONST)(other)).AssistCardEquipLevel) ? 11 : 68);
					break;
				case 32:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleLikeChangeProbability != ((Cfg.Cultivation.CCultivationCONST)(other)).ScheduleLikeChangeProbability) ? 83 : 67);
					break;
				case 49:
					return (byte)(0) != 0;
				case 34:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 58:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).PurpleCardInheritRequiredValue != ((Cfg.Cultivation.CCultivationCONST)(other)).PurpleCardInheritRequiredValue) ? 37 : 74);
					break;
				case 31:
					return (byte)(0) != 0;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 62:
					return (byte)(0) != 0;
				case 81:
					return (byte)(0) != 0;
				case 46:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).Day1ArrangeScheduleId == ((Cfg.Cultivation.CCultivationCONST)(other)).Day1ArrangeScheduleId) ? 5 : 14);
					break;
				case 43:
					num = ((((Cfg.Cultivation.CCultivationCONST)(this)).BasicNightChatPressureDecrease != ((Cfg.Cultivation.CCultivationCONST)(other)).BasicNightChatPressureDecrease) ? 85 : 35);
					break;
				case 75:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 60:
					return (byte)(0) != 0;
				case 63:
					num = ((other == this) ? 19 : 73);
					break;
				case 55:
					return (byte)(0) != 0;
				case 36:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 40;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 47:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).PlaceholderTextid.GetHashCode();
					goto IL_0845;
				case 84:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).GrandSlamScriptID.GetHashCode();
					goto IL_0b53;
				case 10:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).GrandSlamScriptID != 0)
					{
						num = 84;
						continue;
					}
					goto IL_0b53;
				case 31:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).InvestigateUnlockScheduleId != 0)
					{
						num = 82;
						continue;
					}
					goto IL_0239;
				case 81:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).PurpleCardExampleID.GetHashCode();
					goto IL_0ba3;
				case 54:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).PrepareUnlockScheduleId.GetHashCode();
					goto IL_0bd8;
				case 69:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).ExplosionPointTextID != 0)
					{
						num = 68;
						continue;
					}
					goto IL_01a5;
				case 20:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementEmojiID != 0)
					{
						num = 23;
						continue;
					}
					goto IL_0b5e;
				case 79:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementLogicID != 0)
					{
						num = 29;
						continue;
					}
					goto IL_0a0a;
				case 30:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleSuccessLikeChangeValue.GetHashCode()));
					goto IL_0afe;
				case 17:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).ExplosionPointScheduleID != 0)
					{
						num = 85;
						continue;
					}
					goto IL_0169;
				case 61:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).BasicRestPressureDecrease.GetHashCode();
					goto IL_09bf;
				case 67:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).AssistCardEquipLevel.GetHashCode();
					goto IL_0317;
				case 51:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).Day3MatchDayScheduleId.GetHashCode();
					goto IL_0d16;
				case 11:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).OneClickArrangementLogicID != 0)
					{
						num = 41;
						continue;
					}
					goto IL_03f7;
				case 80:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationCONST)(this)).StandbyStoryID.GetHashCode()));
					goto IL_08b6;
				case 35:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).NightBattleRefreshOpen)
					{
						num = 2;
						continue;
					}
					goto IL_02c0;
				case 83:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).PurpleCardInheritRequiredValue.GetHashCode();
					goto IL_0b24;
				case 59:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).PurpleCardExampleID != 0)
					{
						num = 81;
						continue;
					}
					goto IL_0ba3;
				case 65:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementID.GetHashCode();
					goto IL_059b;
				case 56:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleWatchLikeToOwnerChangeValue.GetHashCode();
					goto IL_0640;
				case 0:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).MemoryCardMaximumValue.GetHashCode();
					goto IL_025a;
				case 68:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).ExplosionPointTextID.GetHashCode();
					goto IL_01a5;
				case 37:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).Day2ArrangeScheduleId.GetHashCode();
					goto IL_0208;
				case 48:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).AssistCardEquipLevel != 0)
					{
						num = 67;
						continue;
					}
					goto IL_0317;
				case 38:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).BlueCardInheritRequiredValue.GetHashCode();
					goto IL_019a;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationCONST)(this)).NightBattleRefreshOpen.GetHashCode()));
					goto IL_02c0;
				case 21:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).BlueCardExampleID != 0)
					{
						num = 72;
						continue;
					}
					goto IL_062a;
				case 52:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationCONST)(this)).GoldCardInheritRequiredValue.GetHashCode()));
					goto IL_0ce5;
				case 33:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).GoldCardInheritRequiredValue != 0)
					{
						num = 52;
						continue;
					}
					goto IL_0ce5;
				case 55:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).BlueCardInheritRequiredValue != 0)
					{
						num = 38;
						continue;
					}
					goto IL_019a;
				case 25:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).StoryRandomChoiceCnt != 0)
					{
						num = 57;
						continue;
					}
					goto IL_0a15;
				case 73:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleLikeChangeProbability != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0265;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Cultivation.CCultivationCONST)(this)).BasicRestPressureDecrease != 0)
					{
						num = 61;
						continue;
					}
					goto IL_09bf;
				case 78:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationCONST)(this)).GreenCardInheritRequiredValue.GetHashCode()));
					goto IL_0c60;
				case 53:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).TurnAroundStoryID.GetHashCode();
					goto IL_018f;
				case 85:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationCONST)(this)).ExplosionPointScheduleID.GetHashCode()));
					goto IL_0169;
				case 36:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleWatchLikeToOwnerChangeValue != 0)
					{
						num = 56;
						continue;
					}
					goto IL_0640;
				case 14:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).MemoryCardMaximumValue != 0)
					{
						num = 0;
						continue;
					}
					goto IL_025a;
				case 5:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).Day1ArrangeScheduleId.GetHashCode();
					goto IL_0244;
				case 27:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleNotWatchLikeToOwnerChangeValue != 0)
					{
						num = 63;
						continue;
					}
					goto IL_04fe;
				case 29:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementLogicID.GetHashCode();
					goto IL_0a0a;
				case 76:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).PrepareUnlockScheduleId != 0)
					{
						num = 54;
						continue;
					}
					goto IL_0bd8;
				case 66:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).PurpleCardInheritRequiredValue != 0)
					{
						num = 83;
						continue;
					}
					goto IL_0b24;
				case 43:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).Day3MatchDayScheduleId != 0)
					{
						num = 51;
						continue;
					}
					goto IL_0d16;
				case 15:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationCONST)(this)).GreenCardExampleID.GetHashCode()));
					goto IL_0c3f;
				case 18:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).CardShopRedPointShowLimit != 0)
					{
						num = 8;
						continue;
					}
					goto IL_094d;
				case 45:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).GoldCardExampleID != 0)
					{
						num = 19;
						continue;
					}
					goto IL_078d;
				case 28:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).PressureMaxAttentionTextID != 0)
					{
						num = 70;
						continue;
					}
					goto IL_03bc;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationCONST)(this)).MaxLiveCharacterCount.GetHashCode()));
					goto IL_040d;
				case 24:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).LiveCharacterCountLimit.GetHashCode();
					goto IL_0343;
				case 44:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).IntelligenceMaxCount.GetHashCode();
					goto IL_0b98;
				case 7:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).ScriptTypeLiveCharacterCountLimit.GetHashCode();
					goto IL_052f;
				case 41:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).OneClickArrangementLogicID.GetHashCode();
					goto IL_03f7;
				case 46:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).OneClickArrangementTipsTextID != 0)
					{
						num = 16;
						continue;
					}
					goto IL_03b1;
				case 22:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).StandbyStoryID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_08b6;
				case 16:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationCONST)(this)).OneClickArrangementTipsTextID.GetHashCode()));
					goto IL_03b1;
				case 19:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).GoldCardExampleID.GetHashCode();
					goto IL_078d;
				case 74:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).MaxLiveCharacterCount != 0)
					{
						num = 1;
						continue;
					}
					goto IL_040d;
				case 58:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).TurnAroundStoryID != 0)
					{
						num = 53;
						continue;
					}
					goto IL_018f;
				case 26:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationCONST)(this)).BasicNightChatPressureDecrease.GetHashCode()));
					goto IL_0a41;
				case 71:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).IntelligenceMaxCount != 0)
					{
						num = 44;
						continue;
					}
					goto IL_0b98;
				case 12:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).BasicNightChatPressureDecrease != 0)
					{
						num = 26;
						continue;
					}
					goto IL_0a41;
				case 75:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).GreenCardExampleID != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0c3f;
				case 23:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementEmojiID.GetHashCode();
					goto IL_0b5e;
				case 4:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).PlaceholderTextid != 0)
					{
						num = 47;
						continue;
					}
					goto IL_0845;
				case 49:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).LiveCharacterCountLimit != 0)
					{
						num = 24;
						continue;
					}
					goto IL_0343;
				case 9:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleLikeChangeProbability.GetHashCode();
					goto IL_0265;
				case 34:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).GreenCardInheritRequiredValue != 0)
					{
						num = 78;
						continue;
					}
					goto IL_0c60;
				case 77:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleSuccessLikeChangeValue != 0)
					{
						num = 30;
						continue;
					}
					goto IL_0afe;
				case 62:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationCONST)(this)).MaxTrainRewardDeviation.GetHashCode()));
					goto IL_02b5;
				case 60:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).Day2ArrangeScheduleId != 0)
					{
						num = 37;
						continue;
					}
					goto IL_0208;
				case 39:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).ScriptTypeLiveCharacterCountLimit != 0)
					{
						num = 7;
						continue;
					}
					goto IL_052f;
				case 42:
					if (_unknownFields != null)
					{
						num = 80;
						continue;
					}
					break;
				case 8:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).CardShopRedPointShowLimit.GetHashCode();
					goto IL_094d;
				case 82:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).InvestigateUnlockScheduleId.GetHashCode();
					goto IL_0239;
				case 6:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).MaxTrainRewardDeviation != 0)
					{
						num = 62;
						continue;
					}
					goto IL_02b5;
				case 64:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).Day1ArrangeScheduleId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0244;
				case 32:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleLikeChangeValue.GetHashCode();
					goto IL_01e0;
				case 50:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleLikeChangeValue != 0)
					{
						num = 32;
						continue;
					}
					goto IL_01e0;
				case 13:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementID != 0)
					{
						num = 65;
						continue;
					}
					goto IL_059b;
				case 70:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).PressureMaxAttentionTextID.GetHashCode();
					goto IL_03bc;
				case 63:
					num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleNotWatchLikeToOwnerChangeValue.GetHashCode();
					goto IL_04fe;
				case 72:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationCONST)(this)).BlueCardExampleID.GetHashCode()));
					goto IL_062a;
				case 57:
					{
						num2 ^= ((Cfg.Cultivation.CCultivationCONST)(this)).StoryRandomChoiceCnt.GetHashCode();
						goto IL_0a15;
					}
					IL_0b24:
					num = 55;
					continue;
					IL_01e0:
					num = 77;
					continue;
					IL_02c0:
					num = 4;
					continue;
					IL_08b6:
					num = 11;
					continue;
					IL_02b5:
					num = 42;
					continue;
					IL_0239:
					num = 71;
					continue;
					IL_03f7:
					num = 46;
					continue;
					IL_0d16:
					num = 76;
					continue;
					IL_0317:
					num = 6;
					continue;
					IL_0a41:
					num = 22;
					continue;
					IL_09bf:
					num = 12;
					continue;
					IL_03b1:
					num = 58;
					continue;
					IL_052f:
					num = 74;
					continue;
					IL_0b98:
					num = 48;
					continue;
					IL_0343:
					num = 33;
					continue;
					IL_040d:
					num = 73;
					continue;
					IL_0169:
					num = 69;
					continue;
					IL_03bc:
					num = 49;
					continue;
					IL_078d:
					num = 59;
					continue;
					IL_0afe:
					num = 36;
					continue;
					IL_094d:
					num = 45;
					continue;
					IL_0c3f:
					num = 14;
					continue;
					IL_0845:
					num = 10;
					continue;
					IL_0a0a:
					num = 17;
					continue;
					IL_04fe:
					num = 18;
					continue;
					IL_0244:
					num = 60;
					continue;
					IL_0b5e:
					num = 13;
					continue;
					IL_018f:
					num = 20;
					continue;
					IL_0c60:
					num = 39;
					continue;
					IL_0b53:
					num = 25;
					continue;
					IL_0265:
					num = 50;
					continue;
					IL_01a5:
					num = 28;
					continue;
					IL_0a15:
					num = 64;
					continue;
					IL_0bd8:
					num = 31;
					continue;
					IL_0ce5:
					num = 66;
					continue;
					IL_062a:
					num = 75;
					continue;
					IL_019a:
					num = 34;
					continue;
					IL_0ba3:
					num = 21;
					continue;
					IL_0208:
					num = 43;
					continue;
					IL_025a:
					num = 35;
					continue;
					IL_0640:
					num = 27;
					continue;
					IL_059b:
					num = 79;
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
						goto __obf_state_919_default;
			__obf_state_919_77:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).GoldCardExampleID != 0)
				{
					goto __obf_state_919_70;
				}
				goto IL_09de;
			__obf_state_919_43:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementID != 0)
				{
					goto __obf_state_919_47;
				}
				goto IL_0726;
			__obf_state_919_4:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).BlueCardInheritRequiredValue != 0)
				{
					goto __obf_state_919_56;
				}
				goto IL_0189;
			__obf_state_919_49:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).PressureMaxAttentionTextID != 0)
				{
					goto __obf_state_919_85;
				}
				goto IL_0a33;
			__obf_state_919_30:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(168))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleLikeChangeValue));
				goto IL_0b78;
			__obf_state_919_81:
				if (_unknownFields != null)
				{
					goto __obf_state_919_76;
				}
				return;
			__obf_state_919_32:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).GreenCardInheritRequiredValue != 0)
				{
					goto __obf_state_919_82;
				}
				goto IL_03c9;
			__obf_state_919_44:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).Day3MatchDayScheduleId != 0)
				{
					goto __obf_state_919_51;
				}
				goto IL_025c;
			__obf_state_919_50:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).CardShopRedPointShowLimit != 0)
				{
					goto __obf_state_919_57;
				}
				goto IL_0faf;
			__obf_state_919_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(232))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).GreenCardExampleID));
				goto IL_0c33;
			__obf_state_919_76:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_919_82:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(136))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).GreenCardInheritRequiredValue));
				goto IL_03c9;
			__obf_state_919_48:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)192)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).IntelligenceMaxCount));
				goto IL_0bf2;
			__obf_state_919_52:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).NightBattleRefreshOpen)
				{
					goto __obf_state_919_5;
				}
				goto IL_0241;
			__obf_state_919_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)184)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).InvestigateUnlockScheduleId));
				goto IL_0169;
			__obf_state_919_67:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)152)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).MaxLiveCharacterCount));
				goto IL_0b2f;
			__obf_state_919_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).TurnAroundStoryID));
				goto IL_0ab9;
			__obf_state_919_38:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).ScriptTypeLiveCharacterCountLimit != 0)
				{
					goto __obf_state_919_37;
				}
				goto IL_0b57;
			__obf_state_919_65:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(112))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).GoldCardInheritRequiredValue));
				goto IL_0879;
			__obf_state_919_59:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).LiveCharacterCountLimit != 0)
				{
					goto __obf_state_919_34;
				}
				goto IL_04d9;
			__obf_state_919_55:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).OneClickArrangementLogicID != 0)
				{
					goto __obf_state_919_12;
				}
				goto IL_0983;
			__obf_state_919_7:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).Day1ArrangeScheduleId != 0)
				{
					goto __obf_state_919_66;
				}
				goto IL_0a91;
			__obf_state_919_22:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleNotWatchLikeToOwnerChangeValue != 0)
				{
					goto __obf_state_919_35;
				}
				goto IL_0267;
			__obf_state_919_70:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-110743789), (-110743613)))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).GoldCardExampleID));
				goto IL_09de;
			__obf_state_919_33:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).ExplosionPointScheduleID != 0)
				{
					goto __obf_state_919_68;
				}
				goto IL_1079;
			__obf_state_919_21:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).PurpleCardExampleID != 0)
				{
					goto __obf_state_919_74;
				}
				goto IL_0b4c;
			__obf_state_919_60:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-110743789), (-110743613)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).MaxTrainRewardDeviation));
				goto IL_027d;
			__obf_state_919_66:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)152)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).Day1ArrangeScheduleId));
				goto IL_0a91;
			__obf_state_919_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)176)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).PrepareUnlockScheduleId));
				goto IL_0309;
			__obf_state_919_10:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).InvestigateUnlockScheduleId != 0)
				{
					goto __obf_state_919_6;
				}
				goto IL_0169;
			__obf_state_919_56:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(128))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).BlueCardInheritRequiredValue));
				goto IL_0189;
			__obf_state_919_46:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1155293315), (-1155293091)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).BlueCardExampleID));
				goto IL_1063;
			__obf_state_919_28:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).MemoryCardMaximumValue != 0)
				{
					goto __obf_state_919_18;
				}
				goto IL_0c7f;
			__obf_state_919_40:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).TurnAroundStoryID != 0)
				{
					goto __obf_state_919_15;
				}
				goto IL_0ab9;
			__obf_state_919_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((429175163), (-429174915)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Cultivation.CCultivationCONST)(this)).NightBattleRefreshOpen ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0241;
			__obf_state_919_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(120))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).PurpleCardInheritRequiredValue));
				goto IL_0b0f;
			__obf_state_919_73:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleLikeChangeProbability != 0)
				{
					goto __obf_state_919_2;
				}
				goto IL_0caa;
			__obf_state_919_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).OneClickArrangementLogicID));
				goto IL_0983;
			__obf_state_919_85:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).PressureMaxAttentionTextID));
				goto IL_0a33;
			__obf_state_919_29:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).BasicNightChatPressureDecrease));
				goto IL_0cd6;
			__obf_state_919_69:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).IntelligenceMaxCount != 0)
				{
					goto __obf_state_919_48;
				}
				goto IL_0bf2;
			__obf_state_919_74:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((44239451), (-44239235)))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).PurpleCardExampleID));
				goto IL_0b4c;
			__obf_state_919_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementEmojiID));
				goto IL_0236;
			__obf_state_919_42:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1630708005), (1630708093)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).ExplosionPointTextID));
				goto IL_06fb;
			__obf_state_919_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)184)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleWatchLikeToOwnerChangeValue));
				goto IL_10d9;
			__obf_state_919_58:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).OneClickArrangementTipsTextID));
				goto IL_0ccb;
			__obf_state_919_13:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).StoryRandomChoiceCnt != 0)
				{
					goto __obf_state_919_61;
				}
				goto IL_0645;
			__obf_state_919_20:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleLikeChangeValue != 0)
				{
					goto __obf_state_919_30;
				}
				goto IL_0b78;
			__obf_state_919_25:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).OneClickArrangementTipsTextID != 0)
				{
					goto __obf_state_919_58;
				}
				goto IL_0ccb;
			__obf_state_919_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)240)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).MemoryCardMaximumValue));
				goto IL_0c7f;
			__obf_state_919_default:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).BasicRestPressureDecrease != 0)
				{
					goto __obf_state_919_72;
				}
				goto IL_0a86;
			__obf_state_919_16:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).Day2ArrangeScheduleId != 0)
				{
					goto __obf_state_919_8;
				}
				goto IL_0884;
			__obf_state_919_3:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).AssistCardEquipLevel != 0)
				{
					goto __obf_state_919_83;
				}
				goto IL_03b3;
			__obf_state_919_34:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).LiveCharacterCountLimit));
				goto IL_04d9;
			__obf_state_919_11:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).PlaceholderTextid != 0)
				{
					goto __obf_state_919_63;
				}
				goto IL_0c9f;
			__obf_state_919_39:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).GoldCardInheritRequiredValue != 0)
				{
					goto __obf_state_919_65;
				}
				goto IL_0879;
			__obf_state_919_37:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(144))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).ScriptTypeLiveCharacterCountLimit));
				goto IL_0b57;
			__obf_state_919_64:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).PrepareUnlockScheduleId != 0)
				{
					goto __obf_state_919_19;
				}
				goto IL_0309;
			__obf_state_919_51:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(168))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).Day3MatchDayScheduleId));
				goto IL_025c;
			__obf_state_919_71:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementLogicID));
				goto IL_088f;
			__obf_state_919_54:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementEmojiID != 0)
				{
					goto __obf_state_919_23;
				}
				goto IL_0236;
			__obf_state_919_68:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).ExplosionPointScheduleID));
				goto IL_1079;
			__obf_state_919_63:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(128))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).PlaceholderTextid));
				goto IL_0c9f;
			__obf_state_919_36:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleSuccessLikeChangeValue != 0)
				{
					goto __obf_state_919_17;
				}
				goto IL_07bc;
			__obf_state_919_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)160)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).Day2ArrangeScheduleId));
				goto IL_0884;
			__obf_state_919_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)176)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleSuccessLikeChangeValue));
				goto IL_07bc;
			__obf_state_919_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)160)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleLikeChangeProbability));
				goto IL_0caa;
			__obf_state_919_61:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1954998829), (1954998973)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).StoryRandomChoiceCnt));
				goto IL_0645;
			__obf_state_919_35:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)192)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleNotWatchLikeToOwnerChangeValue));
				goto IL_0267;
			__obf_state_919_83:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(200))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).AssistCardEquipLevel));
				goto IL_03b3;
			__obf_state_919_47:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementID));
				goto IL_0726;
			__obf_state_919_24:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).StandbyStoryID));
				goto IL_0863;
			__obf_state_919_72:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).BasicRestPressureDecrease));
				goto IL_0a86;
			__obf_state_919_62:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).BasicNightChatPressureDecrease != 0)
				{
					goto __obf_state_919_29;
				}
				goto IL_0cd6;
			__obf_state_919_84:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).MaxTrainRewardDeviation != 0)
				{
					goto __obf_state_919_60;
				}
				goto IL_027d;
			__obf_state_919_9:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).MaxLiveCharacterCount != 0)
				{
					goto __obf_state_919_67;
				}
				goto IL_0b2f;
			__obf_state_919_41:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).GrandSlamScriptID != 0)
				{
					goto __obf_state_919_53;
				}
				goto IL_104d;
			__obf_state_919_80:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).PurpleCardInheritRequiredValue != 0)
				{
					goto __obf_state_919_1;
				}
				goto IL_0b0f;
			__obf_state_919_26:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleWatchLikeToOwnerChangeValue != 0)
				{
					goto __obf_state_919_14;
				}
				goto IL_10d9;
			__obf_state_919_27:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).BlueCardExampleID != 0)
				{
					goto __obf_state_919_46;
				}
				goto IL_1063;
			__obf_state_919_79:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementLogicID != 0)
				{
					goto __obf_state_919_71;
				}
				goto IL_088f;
			__obf_state_919_45:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).StandbyStoryID != 0)
				{
					goto __obf_state_919_24;
				}
				goto IL_0863;
			__obf_state_919_75:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).GreenCardExampleID != 0)
				{
					goto __obf_state_919_0;
				}
				goto IL_0c33;
			__obf_state_919_78:
				if (((Cfg.Cultivation.CCultivationCONST)(this)).ExplosionPointTextID != 0)
				{
					goto __obf_state_919_42;
				}
				goto IL_06fb;
			__obf_state_919_53:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(136))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).GrandSlamScriptID));
				goto IL_104d;
			__obf_state_919_57:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(200))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCONST)(this)).CardShopRedPointShowLimit));
					goto IL_0faf;
				}
			IL_0a33:
				goto __obf_state_919_59;
			IL_0b57:
				goto __obf_state_919_9;
			IL_0ab9:
				goto __obf_state_919_54;
			IL_0b2f:
				goto __obf_state_919_73;
			IL_104d:
				goto __obf_state_919_13;
			IL_0169:
				goto __obf_state_919_69;
			IL_0863:
				goto __obf_state_919_55;
			IL_0241:
				goto __obf_state_919_11;
			IL_07bc:
				goto __obf_state_919_26;
			IL_088f:
				goto __obf_state_919_33;
			IL_0bf2:
				goto __obf_state_919_3;
			IL_0c9f:
				goto __obf_state_919_41;
			IL_03b3:
				goto __obf_state_919_84;
			IL_0c33:
				goto __obf_state_919_28;
			IL_0884:
				goto __obf_state_919_44;
			IL_0a86:
				goto __obf_state_919_62;
			IL_0faf:
				goto __obf_state_919_77;
			IL_0645:
				goto __obf_state_919_7;
			IL_0ccb:
				goto __obf_state_919_40;
			IL_10d9:
				goto __obf_state_919_22;
			IL_06fb:
				goto __obf_state_919_49;
			IL_0236:
				goto __obf_state_919_43;
			IL_0189:
				goto __obf_state_919_32;
			IL_0cd6:
				goto __obf_state_919_45;
			IL_025c:
				goto __obf_state_919_64;
			IL_0caa:
				goto __obf_state_919_20;
			IL_0b0f:
				goto __obf_state_919_4;
			IL_0c7f:
				goto __obf_state_919_52;
			IL_1063:
				goto __obf_state_919_75;
			IL_03c9:
				goto __obf_state_919_38;
			IL_0309:
				goto __obf_state_919_10;
			IL_027d:
				goto __obf_state_919_81;
			IL_0b4c:
				goto __obf_state_919_27;
			IL_09de:
				goto __obf_state_919_21;
			IL_1079:
				goto __obf_state_919_78;
			IL_0267:
				goto __obf_state_919_50;
			IL_0b78:
				goto __obf_state_919_36;
			IL_0a91:
				goto __obf_state_919_16;
			IL_0983:
				goto __obf_state_919_25;
			IL_0726:
				goto __obf_state_919_79;
			IL_04d9:
				goto __obf_state_919_39;
			IL_0879:
				goto __obf_state_919_80;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 73;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).InvestigateUnlockScheduleId));
					goto IL_050f;
				case 75:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).GrandSlamScriptID != 0)
					{
						num = 26;
						continue;
					}
					goto IL_0e19;
				case 13:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).PurpleCardExampleID))));
					goto IL_0504;
				case 50:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).GreenCardExampleID));
					goto IL_05ab;
				case 65:
					num2 = ExprUtility.Add((num2), (3));
					goto IL_09e4;
				case 69:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).Day3MatchDayScheduleId != 0)
					{
						num = 74;
						continue;
					}
					goto IL_09ce;
				case 30:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleLikeChangeProbability != 0)
					{
						num = 41;
						continue;
					}
					goto IL_0677;
				case 7:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).ExplosionPointTextID != 0)
					{
						num = 83;
						continue;
					}
					goto IL_0766;
				case 14:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleWatchLikeToOwnerChangeValue != 0)
					{
						num = 71;
						continue;
					}
					goto IL_0f08;
				case 84:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementID != 0)
					{
						num = 28;
						continue;
					}
					goto IL_0e65;
				case 24:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).PlaceholderTextid != 0)
					{
						num = 47;
						continue;
					}
					goto IL_07bf;
				case 80:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).ScriptTypeLiveCharacterCountLimit))));
					goto IL_0169;
				case 17:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).IntelligenceMaxCount != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0a58;
				case 52:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).ScriptTypeLiveCharacterCountLimit != 0)
					{
						num = 80;
						continue;
					}
					goto IL_0169;
				case 10:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).GoldCardInheritRequiredValue != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0745;
				case 77:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).MaxLiveCharacterCount != 0)
					{
						num = 38;
						continue;
					}
					goto IL_0227;
				case 34:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).OneClickArrangementLogicID != 0)
					{
						num = 15;
						continue;
					}
					goto IL_09c3;
				default:
					num2 = 0;
					if (((Cfg.Cultivation.CCultivationCONST)(this)).BasicRestPressureDecrease != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0baf;
				case 12:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).IntelligenceMaxCount));
					goto IL_0a58;
				case 5:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).BlueCardExampleID != 0)
					{
						num = 22;
						continue;
					}
					goto IL_086b;
				case 25:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleSuccessLikeChangeValue));
					goto IL_0939;
				case 32:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).PurpleCardExampleID != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0504;
				case 74:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).Day3MatchDayScheduleId));
					goto IL_09ce;
				case 51:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).PressureMaxAttentionTextID != 0)
					{
						num = 40;
						continue;
					}
					goto IL_0d02;
				case 79:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).NightBattleRefreshOpen)
					{
						num = 65;
						continue;
					}
					goto IL_09e4;
				case 39:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 81:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).CardShopRedPointShowLimit))));
					goto IL_075b;
				case 28:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementID));
					goto IL_0e65;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).BasicRestPressureDecrease))));
					goto IL_0baf;
				case 8:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementLogicID != 0)
					{
						num = 68;
						continue;
					}
					goto IL_0368;
				case 26:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).GrandSlamScriptID))));
					goto IL_0e19;
				case 29:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).StoryRandomChoiceCnt))));
					goto IL_0899;
				case 62:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).PurpleCardInheritRequiredValue))));
					goto IL_0472;
				case 35:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).ExplosionPointScheduleID))));
					goto IL_0724;
				case 68:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementLogicID))));
					goto IL_0368;
				case 16:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleSuccessLikeChangeValue != 0)
					{
						num = 25;
						continue;
					}
					goto IL_0939;
				case 41:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleLikeChangeProbability));
					goto IL_0677;
				case 83:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).ExplosionPointTextID));
					goto IL_0766;
				case 9:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).MemoryCardMaximumValue != 0)
					{
						num = 48;
						continue;
					}
					goto IL_04b2;
				case 47:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).PlaceholderTextid))));
					goto IL_07bf;
				case 19:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).StandbyStoryID != 0)
					{
						num = 56;
						continue;
					}
					goto IL_0ca0;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).AssistCardEquipLevel));
					goto IL_01ad;
				case 1:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).PrepareUnlockScheduleId))));
					goto IL_0e70;
				case 59:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).OneClickArrangementTipsTextID != 0)
					{
						num = 23;
						continue;
					}
					goto IL_0174;
				case 60:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).GoldCardExampleID));
					goto IL_097b;
				case 23:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).OneClickArrangementTipsTextID));
					goto IL_0174;
				case 48:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).MemoryCardMaximumValue))));
					goto IL_04b2;
				case 46:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).LiveCharacterCountLimit))));
					goto IL_05f8;
				case 38:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).MaxLiveCharacterCount))));
					goto IL_0227;
				case 36:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).TurnAroundStoryID))));
					goto IL_01a2;
				case 70:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).TurnAroundStoryID != 0)
					{
						num = 36;
						continue;
					}
					goto IL_01a2;
				case 33:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).ExplosionPointScheduleID != 0)
					{
						num = 35;
						continue;
					}
					goto IL_0724;
				case 71:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleWatchLikeToOwnerChangeValue));
					goto IL_0f08;
				case 40:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).PressureMaxAttentionTextID))));
					goto IL_0d02;
				case 57:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).Day2ArrangeScheduleId))));
					goto IL_0be4;
				case 58:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).GreenCardExampleID != 0)
					{
						num = 50;
						continue;
					}
					goto IL_05ab;
				case 43:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).Day2ArrangeScheduleId != 0)
					{
						num = 57;
						continue;
					}
					goto IL_0be4;
				case 63:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).BasicNightChatPressureDecrease))));
					goto IL_0b2e;
				case 31:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).PurpleCardInheritRequiredValue != 0)
					{
						num = 62;
						continue;
					}
					goto IL_0472;
				case 76:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementEmojiID != 0)
					{
						num = 67;
						continue;
					}
					goto IL_03c9;
				case 18:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).MaxTrainRewardDeviation != 0)
					{
						num = 78;
						continue;
					}
					goto IL_0268;
				case 27:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).PrepareUnlockScheduleId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0e70;
				case 15:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).OneClickArrangementLogicID));
					goto IL_09c3;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).GoldCardInheritRequiredValue));
					goto IL_0745;
				case 21:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).GreenCardInheritRequiredValue != 0)
					{
						num = 53;
						continue;
					}
					goto IL_0eb2;
				case 55:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).GoldCardExampleID != 0)
					{
						num = 60;
						continue;
					}
					goto IL_097b;
				case 11:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).Day1ArrangeScheduleId != 0)
					{
						num = 42;
						continue;
					}
					goto IL_07b4;
				case 85:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleNotWatchLikeToOwnerChangeValue))));
					goto IL_04cd;
				case 72:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleLikeChangeValue != 0)
					{
						num = 66;
						continue;
					}
					goto IL_05a0;
				case 61:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).AssistCardEquipLevel != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01ad;
				case 67:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementEmojiID));
					goto IL_03c9;
				case 49:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).CardShopRedPointShowLimit != 0)
					{
						num = 81;
						continue;
					}
					goto IL_075b;
				case 56:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).StandbyStoryID));
					goto IL_0ca0;
				case 54:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).BasicNightChatPressureDecrease != 0)
					{
						num = 63;
						continue;
					}
					goto IL_0b2e;
				case 53:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).GreenCardInheritRequiredValue));
					goto IL_0eb2;
				case 42:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).Day1ArrangeScheduleId));
					goto IL_07b4;
				case 37:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleNotWatchLikeToOwnerChangeValue != 0)
					{
						num = 85;
						continue;
					}
					goto IL_04cd;
				case 45:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).BlueCardInheritRequiredValue != 0)
					{
						num = 64;
						continue;
					}
					goto IL_0855;
				case 78:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).MaxTrainRewardDeviation))));
					goto IL_0268;
				case 66:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleLikeChangeValue))));
					goto IL_05a0;
				case 44:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).InvestigateUnlockScheduleId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_050f;
				case 82:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).StoryRandomChoiceCnt != 0)
					{
						num = 29;
						continue;
					}
					goto IL_0899;
				case 20:
					if (((Cfg.Cultivation.CCultivationCONST)(this)).LiveCharacterCountLimit != 0)
					{
						num = 46;
						continue;
					}
					goto IL_05f8;
				case 22:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).BlueCardExampleID))))));
					goto IL_086b;
				case 64:
					{
						num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCONST)(this)).BlueCardInheritRequiredValue));
						goto IL_0855;
					}
					IL_09c3:
					num = 59;
					continue;
					IL_0227:
					num = 30;
					continue;
					IL_0855:
					num = 21;
					continue;
					IL_09e4:
					num = 24;
					continue;
					IL_0745:
					num = 31;
					continue;
					IL_05a0:
					num = 16;
					continue;
					IL_04cd:
					num = 49;
					continue;
					IL_07b4:
					num = 43;
					continue;
					IL_05ab:
					num = 9;
					continue;
					IL_0a58:
					num = 61;
					continue;
					IL_0eb2:
					num = 52;
					continue;
					IL_0169:
					num = 77;
					continue;
					IL_0268:
					num = 39;
					continue;
					IL_03c9:
					num = 84;
					continue;
					IL_0b2e:
					num = 19;
					continue;
					IL_07bf:
					num = 75;
					continue;
					IL_0be4:
					num = 69;
					continue;
					IL_0504:
					num = 5;
					continue;
					IL_0e65:
					num = 8;
					continue;
					IL_01a2:
					num = 76;
					continue;
					IL_05f8:
					num = 10;
					continue;
					IL_097b:
					num = 32;
					continue;
					IL_0174:
					num = 70;
					continue;
					IL_0e70:
					num = 44;
					continue;
					IL_01ad:
					num = 18;
					continue;
					IL_0ca0:
					num = 34;
					continue;
					IL_0f08:
					num = 37;
					continue;
					IL_04b2:
					num = 79;
					continue;
					IL_0724:
					num = 7;
					continue;
					IL_0472:
					num = 45;
					continue;
					IL_0899:
					num = 11;
					continue;
					IL_050f:
					num = 17;
					continue;
					IL_0368:
					num = 33;
					continue;
					IL_075b:
					num = 55;
					continue;
					IL_0766:
					num = 51;
					continue;
					IL_0e19:
					num = 82;
					continue;
					IL_0d02:
					num = 20;
					continue;
					IL_0677:
					num = 72;
					continue;
					IL_0939:
					num = 14;
					continue;
					IL_086b:
					num = 58;
					continue;
					IL_0baf:
					num = 54;
					continue;
					IL_09ce:
					num = 27;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationCONST other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_920_default;
			__obf_state_920_60:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).GrandSlamScriptID != 0)
				{
					goto __obf_state_920_62;
				}
				goto IL_07ed;
			__obf_state_920_73:
				((Cfg.Cultivation.CCultivationCONST)(this)).MemoryCardMaximumValue = (((Cfg.Cultivation.CCultivationCONST)(other)).MemoryCardMaximumValue);
				goto IL_0423;
			__obf_state_920_65:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).PurpleCardInheritRequiredValue != 0)
				{
					goto __obf_state_920_47;
				}
				goto IL_0a18;
			__obf_state_920_17:
				((Cfg.Cultivation.CCultivationCONST)(this)).OneClickArrangementTipsTextID = (((Cfg.Cultivation.CCultivationCONST)(other)).OneClickArrangementTipsTextID);
				goto IL_066a;
			__obf_state_920_15:
				((Cfg.Cultivation.CCultivationCONST)(this)).StoryRandomChoiceCnt = (((Cfg.Cultivation.CCultivationCONST)(other)).StoryRandomChoiceCnt);
				goto IL_0217;
			__obf_state_920_57:
				((Cfg.Cultivation.CCultivationCONST)(this)).Day2ArrangeScheduleId = (((Cfg.Cultivation.CCultivationCONST)(other)).Day2ArrangeScheduleId);
				goto IL_017f;
			__obf_state_920_67:
				((Cfg.Cultivation.CCultivationCONST)(this)).BasicRestPressureDecrease = (((Cfg.Cultivation.CCultivationCONST)(other)).BasicRestPressureDecrease);
				goto IL_0901;
			__obf_state_920_36:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).CardShopRedPointShowLimit != 0)
				{
					goto __obf_state_920_43;
				}
				goto IL_0377;
			__obf_state_920_49:
				((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleSuccessLikeChangeValue = (((Cfg.Cultivation.CCultivationCONST)(other)).ScheduleSuccessLikeChangeValue);
				goto IL_077b;
			__obf_state_920_18:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).PrepareUnlockScheduleId != 0)
				{
					goto __obf_state_920_11;
				}
				goto IL_0786;
			__obf_state_920_84:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).OneClickArrangementLogicID != 0)
				{
					goto __obf_state_920_23;
				}
				goto IL_0382;
			__obf_state_920_default:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).BasicRestPressureDecrease != 0)
				{
					goto __obf_state_920_67;
				}
				goto IL_0901;
			__obf_state_920_61:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).BlueCardInheritRequiredValue != 0)
				{
					goto __obf_state_920_77;
				}
				goto IL_0297;
			__obf_state_920_10:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).MaxLiveCharacterCount != 0)
				{
					goto __obf_state_920_44;
				}
				goto IL_051a;
			__obf_state_920_76:
				((Cfg.Cultivation.CCultivationCONST)(this)).PressureMaxAttentionTextID = (((Cfg.Cultivation.CCultivationCONST)(other)).PressureMaxAttentionTextID);
				goto IL_032e;
			__obf_state_920_75:
				((Cfg.Cultivation.CCultivationCONST)(this)).InvestigateUnlockScheduleId = (((Cfg.Cultivation.CCultivationCONST)(other)).InvestigateUnlockScheduleId);
				goto IL_06da;
			__obf_state_920_12:
				((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleWatchLikeToOwnerChangeValue = (((Cfg.Cultivation.CCultivationCONST)(other)).ScheduleWatchLikeToOwnerChangeValue);
				goto IL_0cc7;
			__obf_state_920_51:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).CancelArrangementLogicID != 0)
				{
					goto __obf_state_920_72;
				}
				goto IL_0525;
			__obf_state_920_59:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).ScheduleNotWatchLikeToOwnerChangeValue != 0)
				{
					goto __obf_state_920_26;
				}
				goto IL_0c1b;
			__obf_state_920_20:
				((Cfg.Cultivation.CCultivationCONST)(this)).GoldCardExampleID = (((Cfg.Cultivation.CCultivationCONST)(other)).GoldCardExampleID);
				goto IL_05b6;
			__obf_state_920_4:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).Day2ArrangeScheduleId != 0)
				{
					goto __obf_state_920_57;
				}
				goto IL_017f;
			__obf_state_920_42:
				((Cfg.Cultivation.CCultivationCONST)(this)).Day1ArrangeScheduleId = (((Cfg.Cultivation.CCultivationCONST)(other)).Day1ArrangeScheduleId);
				goto IL_05cc;
			__obf_state_920_80:
				((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementEmojiID = (((Cfg.Cultivation.CCultivationCONST)(other)).CancelArrangementEmojiID);
				goto IL_045f;
			__obf_state_920_64:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).PressureMaxAttentionTextID != 0)
				{
					goto __obf_state_920_76;
				}
				goto IL_032e;
			__obf_state_920_63:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).GoldCardInheritRequiredValue != 0)
				{
					goto __obf_state_920_30;
				}
				goto IL_0865;
			__obf_state_920_11:
				((Cfg.Cultivation.CCultivationCONST)(this)).PrepareUnlockScheduleId = (((Cfg.Cultivation.CCultivationCONST)(other)).PrepareUnlockScheduleId);
				goto IL_0786;
			__obf_state_920_39:
				((Cfg.Cultivation.CCultivationCONST)(this)).AssistCardEquipLevel = (((Cfg.Cultivation.CCultivationCONST)(other)).AssistCardEquipLevel);
				goto IL_01c6;
			__obf_state_920_27:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).TurnAroundStoryID != 0)
				{
					goto __obf_state_920_71;
				}
				goto IL_040d;
			__obf_state_920_31:
				((Cfg.Cultivation.CCultivationCONST)(this)).BasicNightChatPressureDecrease = (((Cfg.Cultivation.CCultivationCONST)(other)).BasicNightChatPressureDecrease);
				goto IL_0cd2;
			__obf_state_920_29:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).ScriptTypeLiveCharacterCountLimit != 0)
				{
					goto __obf_state_920_3;
				}
				goto IL_083d;
			__obf_state_920_33:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).NightBattleRefreshOpen)
				{
					goto __obf_state_920_0;
				}
				goto IL_01e6;
			__obf_state_920_6:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).ScheduleLikeChangeProbability != 0)
				{
					goto __obf_state_920_14;
				}
				goto IL_0c26;
			__obf_state_920_22:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).ScheduleLikeChangeValue != 0)
				{
					goto __obf_state_920_40;
				}
				goto IL_05e2;
			__obf_state_920_82:
				((Cfg.Cultivation.CCultivationCONST)(this)).StandbyStoryID = (((Cfg.Cultivation.CCultivationCONST)(other)).StandbyStoryID);
				goto IL_07e2;
			__obf_state_920_26:
				((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleNotWatchLikeToOwnerChangeValue = (((Cfg.Cultivation.CCultivationCONST)(other)).ScheduleNotWatchLikeToOwnerChangeValue);
				goto IL_0c1b;
			__obf_state_920_56:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).CancelArrangementID != 0)
				{
					goto __obf_state_920_41;
				}
				goto IL_0238;
			__obf_state_920_21:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).PurpleCardExampleID != 0)
				{
					goto __obf_state_920_37;
				}
				goto IL_0ae2;
			__obf_state_920_7:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).CancelArrangementEmojiID != 0)
				{
					goto __obf_state_920_80;
				}
				goto IL_045f;
			__obf_state_920_77:
				((Cfg.Cultivation.CCultivationCONST)(this)).BlueCardInheritRequiredValue = (((Cfg.Cultivation.CCultivationCONST)(other)).BlueCardInheritRequiredValue);
				goto IL_0297;
			__obf_state_920_19:
				((Cfg.Cultivation.CCultivationCONST)(this)).IntelligenceMaxCount = (((Cfg.Cultivation.CCultivationCONST)(other)).IntelligenceMaxCount);
				goto IL_0706;
			__obf_state_920_0:
				((Cfg.Cultivation.CCultivationCONST)(this)).NightBattleRefreshOpen = ((((Cfg.Cultivation.CCultivationCONST)(other)).NightBattleRefreshOpen ? ((byte)1) : ((byte)0))) != 0;
				goto IL_01e6;
			__obf_state_920_46:
				((Cfg.Cultivation.CCultivationCONST)(this)).ExplosionPointTextID = (((Cfg.Cultivation.CCultivationCONST)(other)).ExplosionPointTextID);
				goto IL_0243;
			__obf_state_920_37:
				((Cfg.Cultivation.CCultivationCONST)(this)).PurpleCardExampleID = (((Cfg.Cultivation.CCultivationCONST)(other)).PurpleCardExampleID);
				goto IL_0ae2;
			__obf_state_920_47:
				((Cfg.Cultivation.CCultivationCONST)(this)).PurpleCardInheritRequiredValue = (((Cfg.Cultivation.CCultivationCONST)(other)).PurpleCardInheritRequiredValue);
				goto IL_0a18;
			__obf_state_920_52:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).PlaceholderTextid != 0)
				{
					goto __obf_state_920_9;
				}
				goto IL_0a79;
			__obf_state_920_5:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).GreenCardExampleID != 0)
				{
					goto __obf_state_920_68;
				}
				goto IL_01b0;
			__obf_state_920_68:
				((Cfg.Cultivation.CCultivationCONST)(this)).GreenCardExampleID = (((Cfg.Cultivation.CCultivationCONST)(other)).GreenCardExampleID);
				goto IL_01b0;
			__obf_state_920_79:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).BlueCardExampleID != 0)
				{
					goto __obf_state_920_58;
				}
				goto IL_085a;
			__obf_state_920_81:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).ScheduleSuccessLikeChangeValue != 0)
				{
					goto __obf_state_920_49;
				}
				goto IL_077b;
			__obf_state_920_23:
				((Cfg.Cultivation.CCultivationCONST)(this)).OneClickArrangementLogicID = (((Cfg.Cultivation.CCultivationCONST)(other)).OneClickArrangementLogicID);
				goto IL_0382;
			__obf_state_920_43:
				((Cfg.Cultivation.CCultivationCONST)(this)).CardShopRedPointShowLimit = (((Cfg.Cultivation.CCultivationCONST)(other)).CardShopRedPointShowLimit);
				goto IL_0377;
			__obf_state_920_24:
				((Cfg.Cultivation.CCultivationCONST)(this)).GreenCardInheritRequiredValue = (((Cfg.Cultivation.CCultivationCONST)(other)).GreenCardInheritRequiredValue);
				goto IL_01f1;
			__obf_state_920_34:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).StoryRandomChoiceCnt != 0)
				{
					goto __obf_state_920_15;
				}
				goto IL_0217;
			__obf_state_920_70:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).Day3MatchDayScheduleId != 0)
				{
					goto __obf_state_920_38;
				}
				goto IL_0cb1;
			__obf_state_920_32:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).AssistCardEquipLevel != 0)
				{
					goto __obf_state_920_39;
				}
				goto IL_01c6;
			__obf_state_920_14:
				((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleLikeChangeProbability = (((Cfg.Cultivation.CCultivationCONST)(other)).ScheduleLikeChangeProbability);
				goto IL_0c26;
			__obf_state_920_40:
				((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleLikeChangeValue = (((Cfg.Cultivation.CCultivationCONST)(other)).ScheduleLikeChangeValue);
				goto IL_05e2;
			__obf_state_920_3:
				((Cfg.Cultivation.CCultivationCONST)(this)).ScriptTypeLiveCharacterCountLimit = (((Cfg.Cultivation.CCultivationCONST)(other)).ScriptTypeLiveCharacterCountLimit);
				goto IL_083d;
			__obf_state_920_66:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).InvestigateUnlockScheduleId != 0)
				{
					goto __obf_state_920_75;
				}
				goto IL_06da;
			__obf_state_920_35:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).ExplosionPointTextID != 0)
				{
					goto __obf_state_920_46;
				}
				goto IL_0243;
			__obf_state_920_72:
				((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementLogicID = (((Cfg.Cultivation.CCultivationCONST)(other)).CancelArrangementLogicID);
				goto IL_0525;
			__obf_state_920_54:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).ScheduleWatchLikeToOwnerChangeValue != 0)
				{
					goto __obf_state_920_12;
				}
				goto IL_0cc7;
			__obf_state_920_58:
				((Cfg.Cultivation.CCultivationCONST)(this)).BlueCardExampleID = (((Cfg.Cultivation.CCultivationCONST)(other)).BlueCardExampleID);
				goto IL_085a;
			__obf_state_920_13:
				((Cfg.Cultivation.CCultivationCONST)(this)).MaxTrainRewardDeviation = (((Cfg.Cultivation.CCultivationCONST)(other)).MaxTrainRewardDeviation);
				goto IL_03cc;
			__obf_state_920_55:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).OneClickArrangementTipsTextID != 0)
				{
					goto __obf_state_920_17;
				}
				goto IL_066a;
			__obf_state_920_2:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).ExplosionPointScheduleID != 0)
				{
					goto __obf_state_920_78;
				}
				goto IL_0aa1;
			__obf_state_920_38:
				((Cfg.Cultivation.CCultivationCONST)(this)).Day3MatchDayScheduleId = (((Cfg.Cultivation.CCultivationCONST)(other)).Day3MatchDayScheduleId);
				goto IL_0cb1;
			__obf_state_920_1:
				((Cfg.Cultivation.CCultivationCONST)(this)).LiveCharacterCountLimit = (((Cfg.Cultivation.CCultivationCONST)(other)).LiveCharacterCountLimit);
				goto IL_0596;
			__obf_state_920_41:
				((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementID = (((Cfg.Cultivation.CCultivationCONST)(other)).CancelArrangementID);
				goto IL_0238;
			__obf_state_920_45:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).BasicNightChatPressureDecrease != 0)
				{
					goto __obf_state_920_31;
				}
				goto IL_0cd2;
			__obf_state_920_74:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).IntelligenceMaxCount != 0)
				{
					goto __obf_state_920_19;
				}
				goto IL_0706;
			__obf_state_920_16:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).MaxTrainRewardDeviation != 0)
				{
					goto __obf_state_920_13;
				}
				goto IL_03cc;
			__obf_state_920_48:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).GoldCardExampleID != 0)
				{
					goto __obf_state_920_20;
				}
				goto IL_05b6;
			__obf_state_920_44:
				((Cfg.Cultivation.CCultivationCONST)(this)).MaxLiveCharacterCount = (((Cfg.Cultivation.CCultivationCONST)(other)).MaxLiveCharacterCount);
				goto IL_051a;
			__obf_state_920_78:
				((Cfg.Cultivation.CCultivationCONST)(this)).ExplosionPointScheduleID = (((Cfg.Cultivation.CCultivationCONST)(other)).ExplosionPointScheduleID);
				goto IL_0aa1;
			__obf_state_920_53:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).Day1ArrangeScheduleId != 0)
				{
					goto __obf_state_920_42;
				}
				goto IL_05cc;
			__obf_state_920_9:
				((Cfg.Cultivation.CCultivationCONST)(this)).PlaceholderTextid = (((Cfg.Cultivation.CCultivationCONST)(other)).PlaceholderTextid);
				goto IL_0a79;
			__obf_state_920_69:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).LiveCharacterCountLimit != 0)
				{
					goto __obf_state_920_1;
				}
				goto IL_0596;
			__obf_state_920_71:
				((Cfg.Cultivation.CCultivationCONST)(this)).TurnAroundStoryID = (((Cfg.Cultivation.CCultivationCONST)(other)).TurnAroundStoryID);
				goto IL_040d;
			__obf_state_920_62:
				((Cfg.Cultivation.CCultivationCONST)(this)).GrandSlamScriptID = (((Cfg.Cultivation.CCultivationCONST)(other)).GrandSlamScriptID);
				goto IL_07ed;
			__obf_state_920_50:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).MemoryCardMaximumValue != 0)
				{
					goto __obf_state_920_73;
				}
				goto IL_0423;
			__obf_state_920_25:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).GreenCardInheritRequiredValue != 0)
				{
					goto __obf_state_920_24;
				}
				goto IL_01f1;
			__obf_state_920_28:
				if (((Cfg.Cultivation.CCultivationCONST)(other)).StandbyStoryID != 0)
				{
					goto __obf_state_920_82;
				}
				goto IL_07e2;
			__obf_state_920_30:
				((Cfg.Cultivation.CCultivationCONST)(this)).GoldCardInheritRequiredValue = (((Cfg.Cultivation.CCultivationCONST)(other)).GoldCardInheritRequiredValue);
				goto IL_0865;
			__obf_state_920_83:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0525:
				goto __obf_state_920_2;
			IL_0cc7:
				goto __obf_state_920_59;
			IL_06da:
				goto __obf_state_920_74;
			IL_032e:
				goto __obf_state_920_69;
			IL_0596:
				goto __obf_state_920_63;
			IL_051a:
				goto __obf_state_920_6;
			IL_0aa1:
				goto __obf_state_920_35;
			IL_03cc:
				goto __obf_state_920_83;
			IL_07ed:
				goto __obf_state_920_34;
			IL_0297:
				goto __obf_state_920_25;
			IL_0a18:
				goto __obf_state_920_61;
			IL_0cb1:
				goto __obf_state_920_18;
			IL_01f1:
				goto __obf_state_920_29;
			IL_0382:
				goto __obf_state_920_55;
			IL_085a:
				goto __obf_state_920_5;
			IL_0423:
				goto __obf_state_920_33;
			IL_01b0:
				goto __obf_state_920_50;
			IL_0786:
				goto __obf_state_920_66;
			IL_0a79:
				goto __obf_state_920_60;
			IL_0243:
				goto __obf_state_920_64;
			IL_0706:
				goto __obf_state_920_32;
			IL_077b:
				goto __obf_state_920_54;
			IL_0ae2:
				goto __obf_state_920_79;
			IL_0238:
				goto __obf_state_920_51;
			IL_07e2:
				goto __obf_state_920_84;
			IL_05e2:
				goto __obf_state_920_81;
			IL_0377:
				goto __obf_state_920_48;
			IL_0c26:
				goto __obf_state_920_22;
			IL_01e6:
				goto __obf_state_920_52;
			IL_0901:
				goto __obf_state_920_45;
			IL_083d:
				goto __obf_state_920_10;
			IL_0cd2:
				goto __obf_state_920_28;
			IL_040d:
				goto __obf_state_920_7;
			IL_01c6:
				goto __obf_state_920_16;
			IL_017f:
				goto __obf_state_920_70;
			IL_0865:
				goto __obf_state_920_65;
			IL_045f:
				goto __obf_state_920_56;
			IL_05cc:
				goto __obf_state_920_4;
			IL_0217:
				goto __obf_state_920_53;
			IL_05b6:
				goto __obf_state_920_21;
			IL_0c1b:
				goto __obf_state_920_36;
			IL_066a:
				goto __obf_state_920_27;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 18:
						((Cfg.Cultivation.CCultivationCONST)(this)).PressureMaxAttentionTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 61:
						if (num2 != (uint)(312))
						{
							goto IL_0653;
						}
						num = 26;
						continue;
					case 82:
						((Cfg.Cultivation.CCultivationCONST)(this)).PrepareUnlockScheduleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 34:
						((Cfg.Cultivation.CCultivationCONST)(this)).PurpleCardExampleID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 50:
						num = ((num2 > (uint)(248)) ? 63 : 98);
						continue;
					case 59:
						if (num2 != (uint)(288))
						{
							goto IL_0653;
						}
						num = 15;
						continue;
					case 14:
						if (num2 != (uint)(248))
						{
							goto IL_0653;
						}
						num = 76;
						continue;
					case 60:
						((Cfg.Cultivation.CCultivationCONST)(this)).OneClickArrangementLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 98:
						num = ((num2 <= (uint)(208)) ? 52 : 100);
						continue;
					case 99:
						((Cfg.Cultivation.CCultivationCONST)(this)).BasicRestPressureDecrease = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 89:
						if (num2 != (uint)16)
						{
							goto IL_0653;
						}
						num = 16;
						continue;
					case 5:
						((Cfg.Cultivation.CCultivationCONST)(this)).ExplosionPointScheduleID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						((Cfg.Cultivation.CCultivationCONST)(this)).BasicNightChatPressureDecrease = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 53:
						if (num2 != (uint)(144))
						{
							goto IL_0653;
						}
						num = 37;
						continue;
					case 56:
						((Cfg.Cultivation.CCultivationCONST)(this)).IntelligenceMaxCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 27:
						num = ((num2 == (uint)280) ? 46 : 59);
						continue;
					case 57:
						((Cfg.Cultivation.CCultivationCONST)(this)).GrandSlamScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 94:
						((Cfg.Cultivation.CCultivationCONST)(this)).BlueCardExampleID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 36:
						((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 79:
						num = ((num2 == (uint)(2107430259 ^ 0x7D9CD543)) ? 43 : 17);
						continue;
					case 23:
						if (num2 != (uint)(120))
						{
							goto IL_0653;
						}
						num = 32;
						continue;
					case 2:
						num = ((num2 != (uint)(136)) ? 53 : 9);
						continue;
					case 64:
						if (num2 != (uint)(336))
						{
							goto IL_0653;
						}
						num = 78;
						continue;
					case 45:
						if (num2 != (uint)(537900291 ^ 0x200FB563))
						{
							goto IL_0653;
						}
						num = 18;
						continue;
					case 88:
						if (num2 != (uint)184)
						{
							goto IL_0653;
						}
						num = 77;
						continue;
					case 31:
						num = ((num2 > (uint)(537900291 ^ 0x200FB563)) ? 35 : 39);
						continue;
					case 32:
						((Cfg.Cultivation.CCultivationCONST)(this)).PurpleCardInheritRequiredValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Cultivation.CCultivationCONST)(this)).LiveCharacterCountLimit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 55:
						((Cfg.Cultivation.CCultivationCONST)(this)).MemoryCardMaximumValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						num = ((num2 > (uint)80) ? 74 : 33);
						continue;
					case 37:
						((Cfg.Cultivation.CCultivationCONST)(this)).ScriptTypeLiveCharacterCountLimit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleSuccessLikeChangeValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 85:
						((Cfg.Cultivation.CCultivationCONST)(this)).OneClickArrangementTipsTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 24:
						((Cfg.Cultivation.CCultivationCONST)(this)).Day3MatchDayScheduleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 65:
						num = ((num2 == (uint)32) ? 60 : 22);
						continue;
					case 95:
						if (num2 != (uint)80)
						{
							goto IL_0653;
						}
						num = 5;
						continue;
					case 28:
						((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleNotWatchLikeToOwnerChangeValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 77:
						((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleWatchLikeToOwnerChangeValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 86:
						((Cfg.Cultivation.CCultivationCONST)(this)).StoryRandomChoiceCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 == (uint)64) ? 36 : 44);
						continue;
					case 68:
						num = ((num2 != (uint)(24)) ? 65 : 40);
						continue;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 84;
							continue;
						}
						return;
					case 100:
						num = ((num2 <= (uint)ExprUtility.Add((1155293315), (-1155293091))) ? 58 : 87);
						continue;
					case 47:
						((Cfg.Cultivation.CCultivationCONST)(this)).CardShopRedPointShowLimit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 44:
						num = ((num2 != (uint)72) ? 95 : 11);
						continue;
					case 70:
						((Cfg.Cultivation.CCultivationCONST)(this)).GreenCardExampleID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 52:
						num = ((num2 > (uint)184) ? 8 : 93);
						continue;
					case 48:
						num = ((num2 == (uint)(200)) ? 47 : 30);
						continue;
					case 8:
						num = ((num2 != (uint)192) ? 48 : 28);
						continue;
					case 17:
						if (num2 != (uint)56)
						{
							goto IL_0653;
						}
						num = 49;
						continue;
					case 96:
						num = ((num2 <= (uint)ExprUtility.Xor((-451745045), (-451744797))) ? 72 : 0);
						continue;
					case 62:
						if (num2 != (uint)ExprUtility.Add((1479648651), (-1479648483)))
						{
							goto IL_0653;
						}
						num = 75;
						continue;
					case 51:
						num = ((num2 != (uint)(112)) ? 23 : 6);
						continue;
					case 43:
						((Cfg.Cultivation.CCultivationCONST)(this)).TurnAroundStoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 87:
						num = ((num2 != (uint)(232)) ? 71 : 70);
						continue;
					case 41:
						num = ((num2 == (uint)328) ? 3 : 64);
						continue;
					case 91:
						((Cfg.Cultivation.CCultivationCONST)(this)).MaxLiveCharacterCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 35:
						num = ((num2 != (uint)104) ? 51 : 1);
						continue;
					case 97:
						((Cfg.Cultivation.CCultivationCONST)(this)).BlueCardInheritRequiredValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 39:
						num = ((num2 != (uint)(88)) ? 45 : 69);
						continue;
					case 30:
						if (num2 == (uint)(208))
						{
							num = 54;
							continue;
						}
						goto IL_0653;
					case 66:
						num = ((num2 == (uint)160) ? 12 : 62);
						continue;
					case 92:
						num = ((num2 > (uint)(144)) ? 25 : 81);
						continue;
					case 3:
						((Cfg.Cultivation.CCultivationCONST)(this)).AssistCardEquipLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 46:
						((Cfg.Cultivation.CCultivationCONST)(this)).Day1ArrangeScheduleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 71:
						num = ((num2 != (uint)240) ? 14 : 55);
						continue;
					case 58:
						num = ((num2 == (uint)ExprUtility.Add((44239451), (-44239235))) ? 34 : 67);
						continue;
					case 72:
						num = ((num2 == (uint)(256)) ? 10 : 73);
						continue;
					case 81:
						num = ((num2 != (uint)(128)) ? 2 : 97);
						continue;
					case 19:
						num = ((num2 == (uint)296) ? 24 : 42);
						continue;
					case 42:
						num = ((num2 == (uint)304) ? 82 : 61);
						continue;
					case 80:
						num = ((num2 <= (uint)(312)) ? 19 : 83);
						continue;
					case 67:
						if (num2 == (uint)(224))
						{
							num = 94;
							continue;
						}
						goto IL_0653;
					case 49:
						((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementEmojiID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 75:
						((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleLikeChangeValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 29:
						num = ((num2 <= (uint)16) ? 90 : 68);
						continue;
					case 93:
						num = ((num2 == (uint)176) ? 21 : 88);
						continue;
					case 54:
						((Cfg.Cultivation.CCultivationCONST)(this)).GoldCardExampleID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 33:
						num = ((num2 <= (uint)(40)) ? 29 : 38);
						continue;
					case 0:
						num = ((num2 == (uint)272) ? 86 : 27);
						continue;
					default:
						num = ((num2 > (uint)(168)) ? 50 : 13);
						continue;
					case 22:
						if (num2 != (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							goto IL_0653;
						}
						num = 85;
						continue;
					case 9:
						((Cfg.Cultivation.CCultivationCONST)(this)).GreenCardInheritRequiredValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 74:
						num = ((num2 > (uint)(120)) ? 92 : 31);
						continue;
					case 63:
						num = ((num2 <= (uint)(288)) ? 96 : 80);
						continue;
					case 78:
						((Cfg.Cultivation.CCultivationCONST)(this)).MaxTrainRewardDeviation = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						((Cfg.Cultivation.CCultivationCONST)(this)).Day2ArrangeScheduleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 26:
						((Cfg.Cultivation.CCultivationCONST)(this)).InvestigateUnlockScheduleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						((Cfg.Cultivation.CCultivationCONST)(this)).ScheduleLikeChangeProbability = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((Cfg.Cultivation.CCultivationCONST)(this)).CancelArrangementLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 90:
						num = ((num2 == (uint)8) ? 99 : 89);
						continue;
					case 6:
						((Cfg.Cultivation.CCultivationCONST)(this)).GoldCardInheritRequiredValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 25:
						num = ((num2 == (uint)152) ? 91 : 66);
						continue;
					case 38:
						num = ((num2 > (uint)56) ? 4 : 79);
						continue;
					case 76:
						((Cfg.Cultivation.CCultivationCONST)(this)).NightBattleRefreshOpen = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 40:
						((Cfg.Cultivation.CCultivationCONST)(this)).StandbyStoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 73:
						if (num2 != (uint)(264))
						{
							goto IL_0653;
						}
						num = 57;
						continue;
					case 83:
						num = ((num2 != (uint)(320)) ? 41 : 56);
						continue;
					case 10:
						((Cfg.Cultivation.CCultivationCONST)(this)).PlaceholderTextid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 69:
						{
							((Cfg.Cultivation.CCultivationCONST)(this)).ExplosionPointTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0653:
						num = 20;
						continue;
					}
					break;
				}
			}
		}
	}
}
