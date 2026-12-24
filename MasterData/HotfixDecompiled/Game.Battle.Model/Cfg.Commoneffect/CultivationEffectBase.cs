namespace Cfg.Commoneffect
{
	public sealed class CultivationEffectBase : IMessage<CultivationEffectBase>, IMessage, IEquatable<CultivationEffectBase>, IDeepCloneable<CultivationEffectBase>, IBufferMessage
	{
		public enum ValueOneofCase
		{
			None = 0,
			MustNotFollowSchedule = 33,
			GainObjBeforeStart = 49,
			RemainTimesIncreasement = 53,
			LiveDisposable = 5,
			GainChessBeforeStart = 50,
			NightChatDisposable = 7,
			ModifyScheduleReward = 23,
			CopyStatus = 10,
			AddNumericSkill = 17,
			ShopRefreshPTDecreasement = 47,
			NightBattle = 69,
			OverPressure = 4,
			ChessCardUpgradeCostModification = 40,
			MustSchedule = 2,
			MustBattle = 8,
			ReducePressurePill = 54,
			ExtraRewardCondition = 9,
			TrainDisposable = 6,
			HealingMeeting = 63,
			PressureBlastTrigger = 62,
			IAmFreeByStory = 38,
			ShopInitLevel = 41,
			ScheduleAddCard = 22,
			ShopCardExtra = 15,
			AddStatusEffetInfo = 61,
			ShopCardGroup = 14,
			ShopCardPrice = 12,
			GainCellBoxBeforeStart = 52,
			IAmFree = 60,
			MemoryCardAura = 35,
			MemoryCardInit = 34,
			SpecialityModification = 28,
			GainMercenaryBeforeStart = 48,
			BattleResultExtraChessCard = 43,
			DisableSchedule = 1,
			MustScheduleOnly = 75,
			AddRandomStatusFromList = 20,
			MustNoBattle = 25,
			ScheduleStressModification = 21,
			ChessCardBatchBuyDiscount = 39,
			ExtraArrangement = 70,
			AddStageStory = 37,
			BattleFailCompensation = 66,
			ModifyStatusTime = 24,
			NightChatClearNegtiveStatus = 55,
			TraningExralPercentModification = 27,
			StockInvestmentEffect = 67,
			PleasantVirtueModification = 58,
			SetStoryVariable = 36,
			DateDay = 59,
			IncreasePressure = 3,
			BattleSkill = 16,
			AuraCopyStatusWhenGetNewFromOther = 32,
			TeamLiveTrainProbModifyReward = 74,
			ModifyScheduleCharacterAttr = 26,
			NightChatPressureDecreaseModification = 29,
			ScriptCompleteFavorabilityModification = 44,
			TeamMateProbModifyReward = 73,
			FishingEffect = 64,
			IntelExtraCountInfo = 30,
			PreviewOpponentInfo = 46,
			AddOrRemoveStatus = 19,
			GainRandomChessBeforeStart = 51,
			BattleResultRewardModification = 42,
			AuraCopyStatusWhenGetNewToOther = 31,
			GossipTogether = 68,
			ShopCardRarity = 13,
			OversleepEffect = 57,
			EnemyP1ExtraSkill = 18,
			ChessCardWeeklyFreeUpgrade = 71,
			LiveMemmerCount = 45,
			LiveExralPercentModification = 76,
			ModifyTeamStats = 11,
			LiveGuestAssistEffect = 65,
			ChessCardUpgradeExtraTimes = 72,
			ExtraLiveId = 56
		}

		private static readonly MessageParser<CultivationEffectBase> _parser = new MessageParser<CultivationEffectBase>(() => new CultivationEffectBase());

		private UnknownFieldSet _unknownFields;

		public const int MustNotFollowScheduleFieldNumber = 33;

		public const int GainObjBeforeStartFieldNumber = 49;

		public const int RemainTimesIncreasementFieldNumber = 53;

		public const int LiveDisposableFieldNumber = 5;

		public const int GainChessBeforeStartFieldNumber = 50;

		public const int NightChatDisposableFieldNumber = 7;

		public const int ModifyScheduleRewardFieldNumber = 23;

		public const int CopyStatusFieldNumber = 10;

		public const int AddNumericSkillFieldNumber = 17;

		public const int ShopRefreshPTDecreasementFieldNumber = 47;

		public const int NightBattleFieldNumber = 69;

		public const int OverPressureFieldNumber = 4;

		public const int ChessCardUpgradeCostModificationFieldNumber = 40;

		public const int MustScheduleFieldNumber = 2;

		public const int MustBattleFieldNumber = 8;

		public const int ReducePressurePillFieldNumber = 54;

		public const int ExtraRewardConditionFieldNumber = 9;

		public const int TrainDisposableFieldNumber = 6;

		public const int HealingMeetingFieldNumber = 63;

		public const int PressureBlastTriggerFieldNumber = 62;

		public const int IAmFreeByStoryFieldNumber = 38;

		public const int ShopInitLevelFieldNumber = 41;

		public const int ScheduleAddCardFieldNumber = 22;

		public const int ShopCardExtraFieldNumber = 15;

		public const int AddStatusEffetInfoFieldNumber = 61;

		public const int ShopCardGroupFieldNumber = 14;

		public const int ShopCardPriceFieldNumber = 12;

		public const int GainCellBoxBeforeStartFieldNumber = 52;

		public const int IAmFreeFieldNumber = 60;

		public const int MemoryCardAuraFieldNumber = 35;

		public const int MemoryCardInitFieldNumber = 34;

		public const int SpecialityModificationFieldNumber = 28;

		public const int GainMercenaryBeforeStartFieldNumber = 48;

		public const int BattleResultExtraChessCardFieldNumber = 43;

		public const int DisableScheduleFieldNumber = 1;

		public const int MustScheduleOnlyFieldNumber = 75;

		public const int AddRandomStatusFromListFieldNumber = 20;

		public const int MustNoBattleFieldNumber = 25;

		public const int ScheduleStressModificationFieldNumber = 21;

		public const int ChessCardBatchBuyDiscountFieldNumber = 39;

		public const int ExtraArrangementFieldNumber = 70;

		public const int AddStageStoryFieldNumber = 37;

		public const int BattleFailCompensationFieldNumber = 66;

		public const int ModifyStatusTimeFieldNumber = 24;

		public const int NightChatClearNegtiveStatusFieldNumber = 55;

		public const int TraningExralPercentModificationFieldNumber = 27;

		public const int StockInvestmentEffectFieldNumber = 67;

		public const int PleasantVirtueModificationFieldNumber = 58;

		public const int SetStoryVariableFieldNumber = 36;

		public const int DateDayFieldNumber = 59;

		public const int IncreasePressureFieldNumber = 3;

		public const int BattleSkillFieldNumber = 16;

		public const int AuraCopyStatusWhenGetNewFromOtherFieldNumber = 32;

		public const int TeamLiveTrainProbModifyRewardFieldNumber = 74;

		public const int ModifyScheduleCharacterAttrFieldNumber = 26;

		public const int NightChatPressureDecreaseModificationFieldNumber = 29;

		public const int ScriptCompleteFavorabilityModificationFieldNumber = 44;

		public const int TeamMateProbModifyRewardFieldNumber = 73;

		public const int FishingEffectFieldNumber = 64;

		public const int IntelExtraCountInfoFieldNumber = 30;

		public const int PreviewOpponentInfoFieldNumber = 46;

		public const int AddOrRemoveStatusFieldNumber = 19;

		public const int GainRandomChessBeforeStartFieldNumber = 51;

		public const int BattleResultRewardModificationFieldNumber = 42;

		public const int AuraCopyStatusWhenGetNewToOtherFieldNumber = 31;

		public const int GossipTogetherFieldNumber = 68;

		public const int ShopCardRarityFieldNumber = 13;

		public const int OversleepEffectFieldNumber = 57;

		public const int EnemyP1ExtraSkillFieldNumber = 18;

		public const int ChessCardWeeklyFreeUpgradeFieldNumber = 71;

		public const int LiveMemmerCountFieldNumber = 45;

		public const int LiveExralPercentModificationFieldNumber = 76;

		public const int ModifyTeamStatsFieldNumber = 11;

		public const int LiveGuestAssistEffectFieldNumber = 65;

		public const int ChessCardUpgradeExtraTimesFieldNumber = 72;

		public const int ExtraLiveIdFieldNumber = 56;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<CultivationEffectBase> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.CultivationEffectBase.Descriptor;

		[DebuggerNonUserCode]
		public MustNotFollowSchedule MustNotFollowSchedule
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(33))
						{
							return null;
						}
						break;
					case 0:
						return (MustNotFollowSchedule)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Add((-1712765078), (1712765111));
						goto IL_006a;
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_006a;
					case 2:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public GainObjBeforeStart GainObjBeforeStart
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(49))
						{
							return null;
						}
						break;
					case 0:
						return (GainObjBeforeStart)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 49;
						goto IL_0061;
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public RemainTimesIncreasement RemainTimesIncreasement
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((-913963586), (-913963637)))
						{
							return null;
						}
						break;
					case 0:
						return (RemainTimesIncreasement)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_0061;
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 53;
						goto IL_0061;
					case 2:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public LiveDisposable LiveDisposable
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)5)
						{
							return null;
						}
						break;
					case 0:
						return (LiveDisposable)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 5;
						goto IL_005b;
					case 2:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public GainChessBeforeStart GainChessBeforeStart
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(50))
						{
							return null;
						}
						break;
					case 0:
						return (GainChessBeforeStart)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 50;
						goto IL_0061;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public NightChatDisposable NightChatDisposable
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)7)
						{
							return null;
						}
						break;
					case 0:
						return (NightChatDisposable)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 7;
						goto IL_005b;
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ModifyScheduleReward ModifyScheduleReward
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)23)
						{
							return null;
						}
						break;
					case 0:
						return (ModifyScheduleReward)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_005b;
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 23;
						goto IL_005b;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CopyStatus CopyStatus
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(10))
						{
							return null;
						}
						break;
					case 0:
						return (CopyStatus)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_006a;
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Add((-201418147), (201418157));
						goto IL_006a;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public AddNumericSkill AddNumericSkill
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)17)
						{
							return null;
						}
						break;
					case 0:
						return (AddNumericSkill)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 17;
						goto IL_005b;
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ShopRefreshPTDecreasement ShopRefreshPTDecreasement
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)47)
						{
							return null;
						}
						break;
					case 0:
						return (ShopRefreshPTDecreasement)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_005b;
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 47;
						goto IL_005b;
					case 1:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public NightBattle NightBattle
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(69))
						{
							return null;
						}
						break;
					case 0:
						return (NightBattle)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 69;
						goto IL_0061;
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_0061;
					case 2:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public OverPressure OverPressure
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(4))
						{
							return null;
						}
						break;
					case 0:
						return (OverPressure)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 4;
						goto IL_006a;
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 3:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ChessCardUpgradeCostModification ChessCardUpgradeCostModification
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((878968331), (-878968291)))
						{
							return null;
						}
						break;
					case 0:
						return (ChessCardUpgradeCostModification)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_006a;
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Add((878968331), (-878968291));
						goto IL_006a;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public MustSchedule MustSchedule
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)2)
						{
							return null;
						}
						break;
					case 0:
						return (MustSchedule)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 2;
						goto IL_005b;
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_005b;
					case 2:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public MustBattle MustBattle
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)8)
						{
							return null;
						}
						break;
					case 0:
						return (MustBattle)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 8;
						goto IL_005b;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ReducePressurePill ReducePressurePill
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((-246486711), (-246486657)))
						{
							return null;
						}
						break;
					case 0:
						return (ReducePressurePill)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Xor((-246486711), (-246486657));
						goto IL_006a;
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_006a;
					case 2:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ExtraRewardCondition ExtraRewardCondition
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)9)
						{
							return null;
						}
						break;
					case 0:
						return (ExtraRewardCondition)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 9;
						goto IL_005b;
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TrainDisposable TrainDisposable
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)6)
						{
							return null;
						}
						break;
					case 0:
						return (TrainDisposable)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 6;
						goto IL_005b;
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_005b;
					case 2:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public HealingMeeting HealingMeeting
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(63))
						{
							return null;
						}
						break;
					case 0:
						return (HealingMeeting)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_006a;
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Add((575908696), (-575908633));
						goto IL_006a;
					case 2:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public PressureBlastTrigger PressureBlastTrigger
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((982239153), (-982239091)))
						{
							return null;
						}
						break;
					case 0:
						return (PressureBlastTrigger)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 62;
						goto IL_006a;
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public IAmFreeByStory IAmFreeByStory
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)38)
						{
							return null;
						}
						break;
					case 0:
						return (IAmFreeByStory)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 38;
						goto IL_0064;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ShopInitLevel ShopInitLevel
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(41))
						{
							return null;
						}
						break;
					case 0:
						return (ShopInitLevel)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 41;
						goto IL_0061;
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ScheduleAddCard ScheduleAddCard
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Multiply((-1705688535), (-2088206810)))
						{
							return null;
						}
						break;
					case 0:
						return (ScheduleAddCard)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 22;
						goto IL_006a;
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ShopCardExtra ShopCardExtra
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((2145438344), (2145438343)))
						{
							return null;
						}
						break;
					case 0:
						return (ShopCardExtra)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0x7FE0CA88 ^ 2145438343;
						goto IL_0061;
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public AddStatusEffetInfo AddStatusEffetInfo
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(61))
						{
							return null;
						}
						break;
					case 0:
						return (AddStatusEffetInfo)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0073;
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Xor((331571430), (331571419));
						goto IL_0073;
					case 1:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0073:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ShopCardGroup ShopCardGroup
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(14))
						{
							return null;
						}
						break;
					case 0:
						return (ShopCardGroup)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_0061;
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 14;
						goto IL_0061;
					case 2:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ShopCardPrice ShopCardPrice
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(12))
						{
							return null;
						}
						break;
					case 0:
						return (ShopCardPrice)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 12;
						goto IL_006a;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public GainCellBoxBeforeStart GainCellBoxBeforeStart
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((582985239), (-582985187)))
						{
							return null;
						}
						break;
					case 0:
						return (GainCellBoxBeforeStart)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 52;
						goto IL_0061;
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_0061;
					case 2:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public IAmFree IAmFree
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)60)
						{
							return null;
						}
						break;
					case 0:
						return (IAmFree)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 60;
						goto IL_005b;
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public MemoryCardAura MemoryCardAura
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(35))
						{
							return null;
						}
						break;
					case 0:
						return (MemoryCardAura)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_006a;
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Multiply((-1468429859), (1466438143));
						goto IL_006a;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public MemoryCardInit MemoryCardInit
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)34)
						{
							return null;
						}
						break;
					case 0:
						return (MemoryCardInit)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 34;
						goto IL_0064;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public SpecialityModification SpecialityModification
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)28)
						{
							return null;
						}
						break;
					case 0:
						return (SpecialityModification)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 28;
						goto IL_005b;
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_005b;
					case 2:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public GainMercenaryBeforeStart GainMercenaryBeforeStart
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(2107430259 ^ 0x7D9CD543))
						{
							return null;
						}
						break;
					case 0:
						return (GainMercenaryBeforeStart)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 2107430259 ^ 0x7D9CD543;
						goto IL_0061;
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public BattleResultExtraChessCard BattleResultExtraChessCard
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(43))
						{
							return null;
						}
						break;
					case 0:
						return (BattleResultExtraChessCard)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 43;
						goto IL_0061;
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public DisableSchedule DisableSchedule
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(1))
						{
							return null;
						}
						break;
					case 0:
						return (DisableSchedule)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_006a;
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_006a;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public MustScheduleOnly MustScheduleOnly
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)75)
						{
							return null;
						}
						break;
					case 0:
						return (MustScheduleOnly)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_005b;
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 75;
						goto IL_005b;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public AddRandomStatusFromList AddRandomStatusFromList
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Multiply((-875938825), (1760768908)))
						{
							return null;
						}
						break;
					case 0:
						return (AddRandomStatusFromList)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Multiply((-875938825), (1760768908));
						goto IL_006a;
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_006a;
					case 1:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public MustNoBattle MustNoBattle
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(25))
						{
							return null;
						}
						break;
					case 0:
						return (MustNoBattle)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 25;
						goto IL_0061;
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_0061;
					case 2:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ScheduleStressModification ScheduleStressModification
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((-225272162), (225272183)))
						{
							return null;
						}
						break;
					case 0:
						return (ScheduleStressModification)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Add((-225272162), (225272183));
						goto IL_0073;
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0073;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0073:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ChessCardBatchBuyDiscount ChessCardBatchBuyDiscount
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((211491680), (-211491641)))
						{
							return null;
						}
						break;
					case 0:
						return (ChessCardBatchBuyDiscount)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 39;
						goto IL_0061;
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_0061;
					case 2:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ExtraArrangement ExtraArrangement
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(70))
						{
							return null;
						}
						break;
					case 0:
						return (ExtraArrangement)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Add((2093228793), (-2093228723));
						goto IL_006a;
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_006a;
					case 3:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public AddStageStory AddStageStory
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)37)
						{
							return null;
						}
						break;
					case 0:
						return (AddStageStory)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_005b;
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 37;
						goto IL_005b;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public BattleFailCompensation BattleFailCompensation
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)66)
						{
							return null;
						}
						break;
					case 0:
						return (BattleFailCompensation)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 66;
						goto IL_005b;
					case 2:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ModifyStatusTime ModifyStatusTime
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(24))
						{
							return null;
						}
						break;
					case 0:
						return (ModifyStatusTime)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Xor((-1461353317), (-1461353341));
						goto IL_0073;
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0073;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0073:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public NightChatClearNegtiveStatus NightChatClearNegtiveStatus
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)55)
						{
							return null;
						}
						break;
					case 0:
						return (NightChatClearNegtiveStatus)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 55;
						goto IL_005b;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TraningExralPercentModification TraningExralPercentModification
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(0x663CB294 ^ 1715253903))
						{
							return null;
						}
						break;
					case 0:
						return (TraningExralPercentModification)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0x663CB294 ^ 1715253903;
						goto IL_0061;
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_0061;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public StockInvestmentEffect StockInvestmentEffect
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(67))
						{
							return null;
						}
						break;
					case 0:
						return (StockInvestmentEffect)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_0061;
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 67;
						goto IL_0061;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public PleasantVirtueModification PleasantVirtueModification
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Multiply((1449687789), (-2044524574)))
						{
							return null;
						}
						break;
					case 0:
						return (PleasantVirtueModification)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_0061;
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 58;
						goto IL_0061;
					case 2:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public SetStoryVariable SetStoryVariable
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)36)
						{
							return null;
						}
						break;
					case 0:
						return (SetStoryVariable)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 36;
						goto IL_0064;
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public DateDay DateDay
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(0x7D30D9B4 ^ 2100353423))
						{
							return null;
						}
						break;
					case 0:
						return (DateDay)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_0061;
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0x7D30D9B4 ^ 2100353423;
						goto IL_0061;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public IncreasePressure IncreasePressure
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)3)
						{
							return null;
						}
						break;
					case 0:
						return (IncreasePressure)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 3;
						goto IL_0064;
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 3:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public BattleSkill BattleSkill
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)16)
						{
							return null;
						}
						break;
					case 0:
						return (BattleSkill)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_005b;
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 16;
						goto IL_005b;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public AuraCopyStatusWhenGetNewFromOther AuraCopyStatusWhenGetNewFromOther
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)32)
						{
							return null;
						}
						break;
					case 0:
						return (AuraCopyStatusWhenGetNewFromOther)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 32;
						goto IL_005b;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TeamLiveTrainProbModifyReward TeamLiveTrainProbModifyReward
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(0x21E7AF9D ^ 568831959))
						{
							return null;
						}
						break;
					case 0:
						return (TeamLiveTrainProbModifyReward)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0x21E7AF9D ^ 568831959;
						goto IL_0061;
					case 2:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ModifyScheduleCharacterAttr ModifyScheduleCharacterAttr
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((2138361805), (-2138361779)))
						{
							return null;
						}
						break;
					case 0:
						return (ModifyScheduleCharacterAttr)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 26;
						goto IL_0061;
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public NightChatPressureDecreaseModification NightChatPressureDecreaseModification
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(29))
						{
							return null;
						}
						break;
					case 0:
						return (NightChatPressureDecreaseModification)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 29;
						goto IL_0061;
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ScriptCompleteFavorabilityModification ScriptCompleteFavorabilityModification
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((-1719841873), (-1719841917)))
						{
							return null;
						}
						break;
					case 0:
						return (ScriptCompleteFavorabilityModification)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 44;
						goto IL_006a;
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 3:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TeamMateProbModifyReward TeamMateProbModifyReward
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)73)
						{
							return null;
						}
						break;
					case 0:
						return (TeamMateProbModifyReward)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 73;
						goto IL_005b;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public FishingEffect FishingEffect
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)64)
						{
							return null;
						}
						break;
					case 0:
						return (FishingEffect)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 64;
						goto IL_0064;
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public IntelExtraCountInfo IntelExtraCountInfo
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(0x23965891 ^ 597055631))
						{
							return null;
						}
						break;
					case 0:
						return (IntelExtraCountInfo)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0x23965891 ^ 597055631;
						goto IL_0061;
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public PreviewOpponentInfo PreviewOpponentInfo
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((-1358065151), (-1358065105)))
						{
							return null;
						}
						break;
					case 0:
						return (PreviewOpponentInfo)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_0061;
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 46;
						goto IL_0061;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public AddOrRemoveStatus AddOrRemoveStatus
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(19))
						{
							return null;
						}
						break;
					case 0:
						return (AddOrRemoveStatus)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_0061;
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 19;
						goto IL_0061;
					case 2:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public GainRandomChessBeforeStart GainRandomChessBeforeStart
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)51)
						{
							return null;
						}
						break;
					case 0:
						return (GainRandomChessBeforeStart)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 51;
						goto IL_005b;
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public BattleResultRewardModification BattleResultRewardModification
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((-890109571), (890109613)))
						{
							return null;
						}
						break;
					case 0:
						return (BattleResultRewardModification)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_0061;
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 42;
						goto IL_0061;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public AuraCopyStatusWhenGetNewToOther AuraCopyStatusWhenGetNewToOther
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(31))
						{
							return null;
						}
						break;
					case 0:
						return (AuraCopyStatusWhenGetNewToOther)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 31;
						goto IL_0061;
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_0061;
					case 2:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public GossipTogether GossipTogether
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(68))
						{
							return null;
						}
						break;
					case 0:
						return (GossipTogether)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Xor((-1372218489), (-1372218429));
						goto IL_006a;
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_006a;
					case 3:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ShopCardRarity ShopCardRarity
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)13)
						{
							return null;
						}
						break;
					case 0:
						return (ShopCardRarity)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 13;
						goto IL_005b;
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_005b;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public OversleepEffect OversleepEffect
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)57)
						{
							return null;
						}
						break;
					case 0:
						return (OversleepEffect)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_005b;
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 57;
						goto IL_005b;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public EnemyP1ExtraSkill EnemyP1ExtraSkill
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)18)
						{
							return null;
						}
						break;
					case 0:
						return (EnemyP1ExtraSkill)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 18;
						goto IL_0064;
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 3:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ChessCardWeeklyFreeUpgrade ChessCardWeeklyFreeUpgrade
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(71))
						{
							return null;
						}
						break;
					case 0:
						return (ChessCardWeeklyFreeUpgrade)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Add((1804370304), (-1804370233));
						goto IL_006a;
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_006a;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public LiveMemmerCount LiveMemmerCount
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(45))
						{
							return null;
						}
						break;
					case 0:
						return (LiveMemmerCount)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = ExprUtility.Multiply((-2142949513), (1299177083));
						goto IL_006a;
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_006a;
					case 2:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public LiveExralPercentModification LiveExralPercentModification
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)76)
						{
							return null;
						}
						break;
					case 0:
						return (LiveExralPercentModification)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_005b;
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 76;
						goto IL_005b;
					case 1:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ModifyTeamStats ModifyTeamStats
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(11))
						{
							return null;
						}
						break;
					case 0:
						return (ModifyTeamStats)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_0061;
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 11;
						goto IL_0061;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public LiveGuestAssistEffect LiveGuestAssistEffect
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((-253563510), (253563575)))
						{
							return null;
						}
						break;
					case 0:
						return (LiveGuestAssistEffect)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 65;
						goto IL_0061;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 3;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ChessCardUpgradeExtraTimes ChessCardUpgradeExtraTimes
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)72)
						{
							return null;
						}
						break;
					case 0:
						return (ChessCardUpgradeExtraTimes)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_005b;
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 72;
						goto IL_005b;
					case 0:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ExtraLiveId ExtraLiveId
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)56)
						{
							return null;
						}
						break;
					case 0:
						return (ExtraLiveId)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationEffectBase cultivationEffectBase3 = default;
				CultivationEffectBase cultivationEffectBase = default;
				int num2 = default;
				while (true)
				{
					CultivationEffectBase cultivationEffectBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 56;
						goto IL_005b;
					case 2:
						cultivationEffectBase2 = cultivationEffectBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							cultivationEffectBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationEffectBase = cultivationEffectBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationEffectBase3 = this;
						num = 0;
					}
					else
					{
						cultivationEffectBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public CultivationEffectBase()
		{
		}

		[DebuggerNonUserCode]
		public CultivationEffectBase(CultivationEffectBase other)
		{
			int num = 57;
			while (true)
			{
				switch (num)
				{
				case 56:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraRewardCondition = (Cfg.Commoneffect.ExtraRewardCondition)(((Cfg.Commoneffect.ExtraRewardCondition)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ExtraRewardCondition)).Clone());
					goto IL_107d;
				case 48:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).SpecialityModification = (Cfg.Commoneffect.SpecialityModification)(((Cfg.Commoneffect.SpecialityModification)(((Cfg.Commoneffect.CultivationEffectBase)(other)).SpecialityModification)).Clone());
					goto IL_107d;
				case 47:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopRefreshPTDecreasement = (Cfg.Commoneffect.ShopRefreshPTDecreasement)(((Cfg.Commoneffect.ShopRefreshPTDecreasement)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ShopRefreshPTDecreasement)).Clone());
					goto IL_107d;
				case 66:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).AuraCopyStatusWhenGetNewFromOther = (Cfg.Commoneffect.AuraCopyStatusWhenGetNewFromOther)(((Cfg.Commoneffect.AuraCopyStatusWhenGetNewFromOther)(((Cfg.Commoneffect.CultivationEffectBase)(other)).AuraCopyStatusWhenGetNewFromOther)).Clone());
					goto IL_107d;
				case 27:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).PleasantVirtueModification = (Cfg.Commoneffect.PleasantVirtueModification)(((Cfg.Commoneffect.PleasantVirtueModification)(((Cfg.Commoneffect.CultivationEffectBase)(other)).PleasantVirtueModification)).Clone());
					goto IL_107d;
				case 42:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).MustNoBattle = (Cfg.Commoneffect.MustNoBattle)(((Cfg.Commoneffect.MustNoBattle)(((Cfg.Commoneffect.CultivationEffectBase)(other)).MustNoBattle)).Clone());
					goto IL_107d;
				case 60:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).AddStatusEffetInfo = (Cfg.Commoneffect.AddStatusEffetInfo)(((Cfg.Commoneffect.AddStatusEffetInfo)(((Cfg.Commoneffect.CultivationEffectBase)(other)).AddStatusEffetInfo)).Clone());
					goto IL_107d;
				case 12:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatClearNegtiveStatus = (Cfg.Commoneffect.NightChatClearNegtiveStatus)(((Cfg.Commoneffect.NightChatClearNegtiveStatus)(((Cfg.Commoneffect.CultivationEffectBase)(other)).NightChatClearNegtiveStatus)).Clone());
					goto IL_107d;
				case 9:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).IAmFreeByStory = (Cfg.Commoneffect.IAmFreeByStory)(((Cfg.Commoneffect.IAmFreeByStory)(((Cfg.Commoneffect.CultivationEffectBase)(other)).IAmFreeByStory)).Clone());
					goto IL_107d;
				case 36:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyStatusTime = (Cfg.Commoneffect.ModifyStatusTime)(((Cfg.Commoneffect.ModifyStatusTime)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ModifyStatusTime)).Clone());
					goto IL_107d;
				case 19:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).DisableSchedule = (Cfg.Commoneffect.DisableSchedule)(((Cfg.Commoneffect.DisableSchedule)(((Cfg.Commoneffect.CultivationEffectBase)(other)).DisableSchedule)).Clone());
					goto IL_107d;
				case 62:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).MustScheduleOnly = (Cfg.Commoneffect.MustScheduleOnly)(((Cfg.Commoneffect.MustScheduleOnly)(((Cfg.Commoneffect.CultivationEffectBase)(other)).MustScheduleOnly)).Clone());
					goto IL_107d;
				case 11:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveMemmerCount = (Cfg.Commoneffect.LiveMemmerCount)(((Cfg.Commoneffect.LiveMemmerCount)(((Cfg.Commoneffect.CultivationEffectBase)(other)).LiveMemmerCount)).Clone());
					goto IL_107d;
				case 31:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardWeeklyFreeUpgrade = (Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ChessCardWeeklyFreeUpgrade)).Clone());
					goto IL_107d;
				case 32:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).GossipTogether = (Cfg.Commoneffect.GossipTogether)(((Cfg.Commoneffect.GossipTogether)(((Cfg.Commoneffect.CultivationEffectBase)(other)).GossipTogether)).Clone());
					goto IL_107d;
				case 74:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardBatchBuyDiscount = (Cfg.Commoneffect.ChessCardBatchBuyDiscount)(((Cfg.Commoneffect.ChessCardBatchBuyDiscount)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ChessCardBatchBuyDiscount)).Clone());
					goto IL_107d;
				case 43:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).GainObjBeforeStart = (Cfg.Commoneffect.GainObjBeforeStart)(((Cfg.Commoneffect.GainObjBeforeStart)(((Cfg.Commoneffect.CultivationEffectBase)(other)).GainObjBeforeStart)).Clone());
					goto IL_107d;
				case 0:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).TraningExralPercentModification = (Cfg.Commoneffect.TraningExralPercentModification)(((Cfg.Commoneffect.TraningExralPercentModification)(((Cfg.Commoneffect.CultivationEffectBase)(other)).TraningExralPercentModification)).Clone());
					goto IL_107d;
				case 2:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).FishingEffect = (Cfg.Commoneffect.FishingEffect)(((Cfg.Commoneffect.FishingEffect)(((Cfg.Commoneffect.CultivationEffectBase)(other)).FishingEffect)).Clone());
					goto IL_107d;
				case 63:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).MustBattle = (Cfg.Commoneffect.MustBattle)(((Cfg.Commoneffect.MustBattle)(((Cfg.Commoneffect.CultivationEffectBase)(other)).MustBattle)).Clone());
					goto IL_107d;
				case 65:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyScheduleCharacterAttr = (Cfg.Commoneffect.ModifyScheduleCharacterAttr)(((Cfg.Commoneffect.ModifyScheduleCharacterAttr)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ModifyScheduleCharacterAttr)).Clone());
					goto IL_107d;
				case 68:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).AddOrRemoveStatus = (Cfg.Commoneffect.AddOrRemoveStatus)(((Cfg.Commoneffect.AddOrRemoveStatus)(((Cfg.Commoneffect.CultivationEffectBase)(other)).AddOrRemoveStatus)).Clone());
					goto IL_107d;
				case 16:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).TeamLiveTrainProbModifyReward = (Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(((Cfg.Commoneffect.CultivationEffectBase)(other)).TeamLiveTrainProbModifyReward)).Clone());
					goto IL_107d;
				case 73:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveDisposable = (Cfg.Commoneffect.LiveDisposable)(((Cfg.Commoneffect.LiveDisposable)(((Cfg.Commoneffect.CultivationEffectBase)(other)).LiveDisposable)).Clone());
					goto IL_107d;
				case 29:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).TrainDisposable = (Cfg.Commoneffect.TrainDisposable)(((Cfg.Commoneffect.TrainDisposable)(((Cfg.Commoneffect.CultivationEffectBase)(other)).TrainDisposable)).Clone());
					goto IL_107d;
				case 17:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).MemoryCardInit = (Cfg.Commoneffect.MemoryCardInit)(((Cfg.Commoneffect.MemoryCardInit)(((Cfg.Commoneffect.CultivationEffectBase)(other)).MemoryCardInit)).Clone());
					goto IL_107d;
				case 33:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ScheduleStressModification = (Cfg.Commoneffect.ScheduleStressModification)(((Cfg.Commoneffect.ScheduleStressModification)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ScheduleStressModification)).Clone());
					goto IL_107d;
				case 52:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleResultRewardModification = (Cfg.Commoneffect.BattleResultRewardModification)(((Cfg.Commoneffect.BattleResultRewardModification)(((Cfg.Commoneffect.CultivationEffectBase)(other)).BattleResultRewardModification)).Clone());
					goto IL_107d;
				case 49:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).AddRandomStatusFromList = (Cfg.Commoneffect.AddRandomStatusFromList)(((Cfg.Commoneffect.AddRandomStatusFromList)(((Cfg.Commoneffect.CultivationEffectBase)(other)).AddRandomStatusFromList)).Clone());
					goto IL_107d;
				case 37:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyTeamStats = (Cfg.Commoneffect.ModifyTeamStats)(((Cfg.Commoneffect.ModifyTeamStats)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ModifyTeamStats)).Clone());
					goto IL_107d;
				case 71:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).MemoryCardAura = (Cfg.Commoneffect.MemoryCardAura)(((Cfg.Commoneffect.MemoryCardAura)(((Cfg.Commoneffect.CultivationEffectBase)(other)).MemoryCardAura)).Clone());
					goto IL_107d;
				case 50:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyScheduleReward = (Cfg.Commoneffect.ModifyScheduleReward)(((Cfg.Commoneffect.ModifyScheduleReward)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ModifyScheduleReward)).Clone());
					goto IL_107d;
				case 40:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).AddStageStory = (Cfg.Commoneffect.AddStageStory)(((Cfg.Commoneffect.AddStageStory)(((Cfg.Commoneffect.CultivationEffectBase)(other)).AddStageStory)).Clone());
					goto IL_107d;
				case 30:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).SetStoryVariable = (Cfg.Commoneffect.SetStoryVariable)(((Cfg.Commoneffect.SetStoryVariable)(((Cfg.Commoneffect.CultivationEffectBase)(other)).SetStoryVariable)).Clone());
					goto IL_107d;
				case 1:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).HealingMeeting = (Cfg.Commoneffect.HealingMeeting)(((Cfg.Commoneffect.HealingMeeting)(((Cfg.Commoneffect.CultivationEffectBase)(other)).HealingMeeting)).Clone());
					goto IL_107d;
				case 22:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopInitLevel = (Cfg.Commoneffect.ShopInitLevel)(((Cfg.Commoneffect.ShopInitLevel)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ShopInitLevel)).Clone());
					goto IL_107d;
				case 70:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).IAmFree = (Cfg.Commoneffect.IAmFree)(((Cfg.Commoneffect.IAmFree)(((Cfg.Commoneffect.CultivationEffectBase)(other)).IAmFree)).Clone());
					goto IL_107d;
				case 14:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleSkill = (Cfg.Commoneffect.BattleSkill)(((Cfg.Commoneffect.BattleSkill)(((Cfg.Commoneffect.CultivationEffectBase)(other)).BattleSkill)).Clone());
					goto IL_107d;
				case 3:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).PressureBlastTrigger = (Cfg.Commoneffect.PressureBlastTrigger)(((Cfg.Commoneffect.PressureBlastTrigger)(((Cfg.Commoneffect.CultivationEffectBase)(other)).PressureBlastTrigger)).Clone());
					goto IL_107d;
				default:
				{
					this..ctor();
					ValueOneofCase valueOneofCase = ((Cfg.Commoneffect.CultivationEffectBase)(other)).ValueCase;
					switch (ExprUtility.Subtract(((int)valueOneofCase), (ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
					case 0:
						num = 19;
						goto end_IL_0007;
					case 15:
						num = 14;
						goto end_IL_0007;
					case 30:
						num = 72;
						goto end_IL_0007;
					case 25:
						num = 65;
						goto end_IL_0007;
					case 17:
						num = 75;
						goto end_IL_0007;
					case 29:
						num = 20;
						goto end_IL_0007;
					case 7:
						num = 63;
						goto end_IL_0007;
					case 47:
						num = 23;
						goto end_IL_0007;
					case 20:
						num = 33;
						goto end_IL_0007;
					case 28:
						num = 5;
						goto end_IL_0007;
					case 38:
						num = 74;
						goto end_IL_0007;
					case 44:
						num = 11;
						goto end_IL_0007;
					case 62:
						num = 1;
						goto end_IL_0007;
					case 16:
						num = 58;
						goto end_IL_0007;
					case 57:
						num = 27;
						goto end_IL_0007;
					case 6:
						num = 77;
						goto end_IL_0007;
					case 33:
						num = 17;
						goto end_IL_0007;
					case 49:
						num = 53;
						goto end_IL_0007;
					case 66:
						num = 44;
						goto end_IL_0007;
					case 58:
						num = 4;
						goto end_IL_0007;
					case 37:
						num = 9;
						goto end_IL_0007;
					case 73:
						num = 16;
						goto end_IL_0007;
					case 59:
						num = 70;
						goto end_IL_0007;
					case 48:
						num = 43;
						goto end_IL_0007;
					case 63:
						num = 2;
						goto end_IL_0007;
					case 70:
						num = 31;
						goto end_IL_0007;
					case 1:
						num = 34;
						goto end_IL_0007;
					case 9:
						num = 61;
						goto end_IL_0007;
					case 74:
						num = 62;
						goto end_IL_0007;
					case 69:
						num = 39;
						goto end_IL_0007;
					case 4:
						num = 73;
						goto end_IL_0007;
					case 46:
						num = 47;
						goto end_IL_0007;
					case 34:
						num = 71;
						goto end_IL_0007;
					case 60:
						num = 60;
						goto end_IL_0007;
					case 24:
						num = 42;
						goto end_IL_0007;
					case 50:
						num = 67;
						goto end_IL_0007;
					case 52:
						num = 28;
						goto end_IL_0007;
					case 11:
						num = 35;
						goto end_IL_0007;
					case 13:
						num = 59;
						goto end_IL_0007;
					case 71:
						num = 13;
						goto end_IL_0007;
					case 40:
						num = 22;
						goto end_IL_0007;
					case 3:
						num = 41;
						goto end_IL_0007;
					case 68:
						num = 8;
						goto end_IL_0007;
					case 75:
						num = 45;
						goto end_IL_0007;
					case 8:
						num = 56;
						goto end_IL_0007;
					case 19:
						num = 49;
						goto end_IL_0007;
					case 5:
						num = 29;
						goto end_IL_0007;
					case 39:
						num = 25;
						goto end_IL_0007;
					case 51:
						num = 21;
						goto end_IL_0007;
					case 41:
						num = 52;
						goto end_IL_0007;
					case 26:
						num = 0;
						goto end_IL_0007;
					case 54:
						num = 12;
						goto end_IL_0007;
					case 35:
						num = 30;
						goto end_IL_0007;
					case 10:
						num = 37;
						goto end_IL_0007;
					case 14:
						num = 69;
						goto end_IL_0007;
					case 18:
						num = 68;
						goto end_IL_0007;
					case 31:
						num = 66;
						goto end_IL_0007;
					case 21:
						num = 51;
						goto end_IL_0007;
					case 12:
						num = 54;
						goto end_IL_0007;
					case 32:
						num = 15;
						goto end_IL_0007;
					case 43:
						num = 10;
						goto end_IL_0007;
					case 53:
						num = 26;
						goto end_IL_0007;
					case 2:
						num = 18;
						goto end_IL_0007;
					case 45:
						num = 64;
						goto end_IL_0007;
					case 72:
						num = 7;
						goto end_IL_0007;
					case 67:
						num = 32;
						goto end_IL_0007;
					case 23:
						num = 36;
						goto end_IL_0007;
					case 65:
						num = 55;
						goto end_IL_0007;
					case 64:
						num = 46;
						goto end_IL_0007;
					case 36:
						num = 40;
						goto end_IL_0007;
					case 55:
						num = 6;
						goto end_IL_0007;
					case 61:
						num = 3;
						goto end_IL_0007;
					case 27:
						num = 48;
						goto end_IL_0007;
					case 22:
						num = 50;
						goto end_IL_0007;
					case 42:
						num = 76;
						goto end_IL_0007;
					case 56:
						num = 38;
						goto end_IL_0007;
					}
					goto IL_107d;
				}
				case 20:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).IntelExtraCountInfo = (Cfg.Commoneffect.IntelExtraCountInfo)(((Cfg.Commoneffect.IntelExtraCountInfo)(((Cfg.Commoneffect.CultivationEffectBase)(other)).IntelExtraCountInfo)).Clone());
					goto IL_107d;
				case 21:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).GainCellBoxBeforeStart = (Cfg.Commoneffect.GainCellBoxBeforeStart)(((Cfg.Commoneffect.GainCellBoxBeforeStart)(((Cfg.Commoneffect.CultivationEffectBase)(other)).GainCellBoxBeforeStart)).Clone());
					goto IL_107d;
				case 13:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardUpgradeExtraTimes = (Cfg.Commoneffect.ChessCardUpgradeExtraTimes)(((Cfg.Commoneffect.ChessCardUpgradeExtraTimes)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ChessCardUpgradeExtraTimes)).Clone());
					goto IL_107d;
				case 72:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).AuraCopyStatusWhenGetNewToOther = (Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(((Cfg.Commoneffect.CultivationEffectBase)(other)).AuraCopyStatusWhenGetNewToOther)).Clone());
					goto IL_107d;
				case 46:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveGuestAssistEffect = (Cfg.Commoneffect.LiveGuestAssistEffect)(((Cfg.Commoneffect.LiveGuestAssistEffect)(((Cfg.Commoneffect.CultivationEffectBase)(other)).LiveGuestAssistEffect)).Clone());
					goto IL_107d;
				case 54:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardRarity = (Cfg.Commoneffect.ShopCardRarity)(((Cfg.Commoneffect.ShopCardRarity)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ShopCardRarity)).Clone());
					goto IL_107d;
				case 4:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).DateDay = (Cfg.Commoneffect.DateDay)(((Cfg.Commoneffect.DateDay)(((Cfg.Commoneffect.CultivationEffectBase)(other)).DateDay)).Clone());
					goto IL_107d;
				case 41:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).OverPressure = (Cfg.Commoneffect.OverPressure)(((Cfg.Commoneffect.OverPressure)(((Cfg.Commoneffect.CultivationEffectBase)(other)).OverPressure)).Clone());
					goto IL_107d;
				case 34:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).MustSchedule = (Cfg.Commoneffect.MustSchedule)(((Cfg.Commoneffect.MustSchedule)(((Cfg.Commoneffect.CultivationEffectBase)(other)).MustSchedule)).Clone());
					goto IL_107d;
				case 39:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraArrangement = (Cfg.Commoneffect.ExtraArrangement)(((Cfg.Commoneffect.ExtraArrangement)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ExtraArrangement)).Clone());
					goto IL_107d;
				case 55:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleFailCompensation = (Cfg.Commoneffect.BattleFailCompensation)(((Cfg.Commoneffect.BattleFailCompensation)(((Cfg.Commoneffect.CultivationEffectBase)(other)).BattleFailCompensation)).Clone());
					goto IL_107d;
				case 18:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).IncreasePressure = (Cfg.Commoneffect.IncreasePressure)(((Cfg.Commoneffect.IncreasePressure)(((Cfg.Commoneffect.CultivationEffectBase)(other)).IncreasePressure)).Clone());
					goto IL_107d;
				case 69:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardExtra = (Cfg.Commoneffect.ShopCardExtra)(((Cfg.Commoneffect.ShopCardExtra)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ShopCardExtra)).Clone());
					goto IL_107d;
				case 75:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).EnemyP1ExtraSkill = (Cfg.Commoneffect.EnemyP1ExtraSkill)(((Cfg.Commoneffect.EnemyP1ExtraSkill)(((Cfg.Commoneffect.CultivationEffectBase)(other)).EnemyP1ExtraSkill)).Clone());
					goto IL_107d;
				case 61:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).CopyStatus = (Cfg.Commoneffect.CopyStatus)(((Cfg.Commoneffect.CopyStatus)(((Cfg.Commoneffect.CultivationEffectBase)(other)).CopyStatus)).Clone());
					goto IL_107d;
				case 7:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).TeamMateProbModifyReward = (Cfg.Commoneffect.TeamMateProbModifyReward)(((Cfg.Commoneffect.TeamMateProbModifyReward)(((Cfg.Commoneffect.CultivationEffectBase)(other)).TeamMateProbModifyReward)).Clone());
					goto IL_107d;
				case 10:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ScriptCompleteFavorabilityModification = (Cfg.Commoneffect.ScriptCompleteFavorabilityModification)(((Cfg.Commoneffect.ScriptCompleteFavorabilityModification)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ScriptCompleteFavorabilityModification)).Clone());
					goto IL_107d;
				case 23:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).GainMercenaryBeforeStart = (Cfg.Commoneffect.GainMercenaryBeforeStart)(((Cfg.Commoneffect.GainMercenaryBeforeStart)(((Cfg.Commoneffect.CultivationEffectBase)(other)).GainMercenaryBeforeStart)).Clone());
					goto IL_107d;
				case 35:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardPrice = (Cfg.Commoneffect.ShopCardPrice)(((Cfg.Commoneffect.ShopCardPrice)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ShopCardPrice)).Clone());
					goto IL_107d;
				case 5:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatPressureDecreaseModification = (Cfg.Commoneffect.NightChatPressureDecreaseModification)(((Cfg.Commoneffect.NightChatPressureDecreaseModification)(((Cfg.Commoneffect.CultivationEffectBase)(other)).NightChatPressureDecreaseModification)).Clone());
					goto IL_107d;
				case 28:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).RemainTimesIncreasement = (Cfg.Commoneffect.RemainTimesIncreasement)(((Cfg.Commoneffect.RemainTimesIncreasement)(((Cfg.Commoneffect.CultivationEffectBase)(other)).RemainTimesIncreasement)).Clone());
					goto IL_107d;
				case 59:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardGroup = (Cfg.Commoneffect.ShopCardGroup)(((Cfg.Commoneffect.ShopCardGroup)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ShopCardGroup)).Clone());
					goto IL_107d;
				case 8:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).NightBattle = (Cfg.Commoneffect.NightBattle)(((Cfg.Commoneffect.NightBattle)(((Cfg.Commoneffect.CultivationEffectBase)(other)).NightBattle)).Clone());
					goto IL_107d;
				case 45:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveExralPercentModification = (Cfg.Commoneffect.LiveExralPercentModification)(((Cfg.Commoneffect.LiveExralPercentModification)(((Cfg.Commoneffect.CultivationEffectBase)(other)).LiveExralPercentModification)).Clone());
					goto IL_107d;
				case 58:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).AddNumericSkill = (Cfg.Commoneffect.AddNumericSkill)(((Cfg.Commoneffect.AddNumericSkill)(((Cfg.Commoneffect.CultivationEffectBase)(other)).AddNumericSkill)).Clone());
					goto IL_107d;
				case 77:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatDisposable = (Cfg.Commoneffect.NightChatDisposable)(((Cfg.Commoneffect.NightChatDisposable)(((Cfg.Commoneffect.CultivationEffectBase)(other)).NightChatDisposable)).Clone());
					goto IL_107d;
				case 64:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).PreviewOpponentInfo = (Cfg.Commoneffect.PreviewOpponentInfo)(((Cfg.Commoneffect.PreviewOpponentInfo)(((Cfg.Commoneffect.CultivationEffectBase)(other)).PreviewOpponentInfo)).Clone());
					goto IL_107d;
				case 44:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).StockInvestmentEffect = (Cfg.Commoneffect.StockInvestmentEffect)(((Cfg.Commoneffect.StockInvestmentEffect)(((Cfg.Commoneffect.CultivationEffectBase)(other)).StockInvestmentEffect)).Clone());
					goto IL_107d;
				case 76:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleResultExtraChessCard = (Cfg.Commoneffect.BattleResultExtraChessCard)(((Cfg.Commoneffect.BattleResultExtraChessCard)(((Cfg.Commoneffect.CultivationEffectBase)(other)).BattleResultExtraChessCard)).Clone());
					goto IL_107d;
				case 6:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraLiveId = (Cfg.Commoneffect.ExtraLiveId)(((Cfg.Commoneffect.ExtraLiveId)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ExtraLiveId)).Clone());
					goto IL_107d;
				case 38:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).OversleepEffect = (Cfg.Commoneffect.OversleepEffect)(((Cfg.Commoneffect.OversleepEffect)(((Cfg.Commoneffect.CultivationEffectBase)(other)).OversleepEffect)).Clone());
					goto IL_107d;
				case 25:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardUpgradeCostModification = (Cfg.Commoneffect.ChessCardUpgradeCostModification)(((Cfg.Commoneffect.ChessCardUpgradeCostModification)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ChessCardUpgradeCostModification)).Clone());
					goto IL_107d;
				case 51:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ScheduleAddCard = (Cfg.Commoneffect.ScheduleAddCard)(((Cfg.Commoneffect.ScheduleAddCard)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ScheduleAddCard)).Clone());
					goto IL_107d;
				case 53:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).GainChessBeforeStart = (Cfg.Commoneffect.GainChessBeforeStart)(((Cfg.Commoneffect.GainChessBeforeStart)(((Cfg.Commoneffect.CultivationEffectBase)(other)).GainChessBeforeStart)).Clone());
					goto IL_107d;
				case 67:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).GainRandomChessBeforeStart = (Cfg.Commoneffect.GainRandomChessBeforeStart)(((Cfg.Commoneffect.GainRandomChessBeforeStart)(((Cfg.Commoneffect.CultivationEffectBase)(other)).GainRandomChessBeforeStart)).Clone());
					goto IL_107d;
				case 15:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).MustNotFollowSchedule = (Cfg.Commoneffect.MustNotFollowSchedule)(((Cfg.Commoneffect.MustNotFollowSchedule)(((Cfg.Commoneffect.CultivationEffectBase)(other)).MustNotFollowSchedule)).Clone());
					goto IL_107d;
				case 26:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ReducePressurePill = (Cfg.Commoneffect.ReducePressurePill)(((Cfg.Commoneffect.ReducePressurePill)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ReducePressurePill)).Clone());
					goto IL_107d;
				case 24:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_107d:
					num = 24;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public CultivationEffectBase Clone()
		{
			return new CultivationEffectBase(this);
		}

		[DebuggerNonUserCode]
		public void ClearValue()
		{
			valueCase_ = (ValueOneofCase)(0);
			value_ = null;
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.CultivationEffectBase)(this)).Equals((Cfg.Commoneffect.CultivationEffectBase)(other as CultivationEffectBase));
		}

		[DebuggerNonUserCode]
		public bool Equals(CultivationEffectBase other)
		{
			int num = ((other == null) ? 22 : 13);
			while (true)
			{
				switch (num)
				{
				case 83:
					return (byte)(0) != 0;
				case 79:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyScheduleReward, ((Cfg.Commoneffect.CultivationEffectBase)(other)).ModifyScheduleReward)) ? 88 : 80);
					break;
				case 16:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveGuestAssistEffect, ((Cfg.Commoneffect.CultivationEffectBase)(other)).LiveGuestAssistEffect) ? 95 : 100);
					break;
				case 107:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 99:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).SetStoryVariable, ((Cfg.Commoneffect.CultivationEffectBase)(other)).SetStoryVariable)) ? 75 : 137);
					break;
				case 137:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).DateDay, ((Cfg.Commoneffect.CultivationEffectBase)(other)).DateDay) ? 47 : 128);
					break;
				case 149:
					return (byte)(0) != 0;
				case 43:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleResultRewardModification, ((Cfg.Commoneffect.CultivationEffectBase)(other)).BattleResultRewardModification) ? 141 : 144);
					break;
				case 33:
					return (byte)(0) != 0;
				case 28:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).IAmFree, ((Cfg.Commoneffect.CultivationEffectBase)(other)).IAmFree)) ? 97 : 123);
					break;
				case 36:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).ScriptCompleteFavorabilityModification, ((Cfg.Commoneffect.CultivationEffectBase)(other)).ScriptCompleteFavorabilityModification) ? 154 : 66);
					break;
				case 133:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).GossipTogether, ((Cfg.Commoneffect.CultivationEffectBase)(other)).GossipTogether) ? 113 : 70);
					break;
				case 92:
					return (byte)(0) != 0;
				case 23:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 134:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).TraningExralPercentModification, ((Cfg.Commoneffect.CultivationEffectBase)(other)).TraningExralPercentModification) ? 7 : 111);
					break;
				case 148:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 141:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).AuraCopyStatusWhenGetNewToOther, ((Cfg.Commoneffect.CultivationEffectBase)(other)).AuraCopyStatusWhenGetNewToOther)) ? 52 : 133);
					break;
				case 139:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatClearNegtiveStatus, ((Cfg.Commoneffect.CultivationEffectBase)(other)).NightChatClearNegtiveStatus)) ? 145 : 134);
					break;
				case 31:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopInitLevel, ((Cfg.Commoneffect.CultivationEffectBase)(other)).ShopInitLevel)) ? 29 : 71);
					break;
				case 77:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).MemoryCardInit, ((Cfg.Commoneffect.CultivationEffectBase)(other)).MemoryCardInit)) ? 143 : 96);
					break;
				case 3:
					num = ((((Cfg.Commoneffect.CultivationEffectBase)(this)).ValueCase != ((Cfg.Commoneffect.CultivationEffectBase)(other)).ValueCase) ? 140 : 45);
					break;
				case 82:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyStatusTime, ((Cfg.Commoneffect.CultivationEffectBase)(other)).ModifyStatusTime)) ? 44 : 139);
					break;
				case 34:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).TeamLiveTrainProbModifyReward, ((Cfg.Commoneffect.CultivationEffectBase)(other)).TeamLiveTrainProbModifyReward)) ? 2 : 116);
					break;
				case 8:
					return (byte)(0) != 0;
				case 129:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).GainChessBeforeStart, ((Cfg.Commoneffect.CultivationEffectBase)(other)).GainChessBeforeStart)) ? 33 : 118);
					break;
				case 81:
					return (byte)(0) != 0;
				case 38:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).AddOrRemoveStatus, ((Cfg.Commoneffect.CultivationEffectBase)(other)).AddOrRemoveStatus) ? 15 : 150);
					break;
				case 35:
					return (byte)(0) != 0;
				case 150:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 73:
					return (byte)(0) != 0;
				case 122:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).GainObjBeforeStart, ((Cfg.Commoneffect.CultivationEffectBase)(other)).GainObjBeforeStart)) ? 81 : 56);
					break;
				case 21:
					return (byte)(0) != 0;
				case 135:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleFailCompensation, ((Cfg.Commoneffect.CultivationEffectBase)(other)).BattleFailCompensation) ? 82 : 132);
					break;
				case 20:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopRefreshPTDecreasement, ((Cfg.Commoneffect.CultivationEffectBase)(other)).ShopRefreshPTDecreasement)) ? 156 : 69);
					break;
				case 104:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 55:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).IAmFreeByStory, ((Cfg.Commoneffect.CultivationEffectBase)(other)).IAmFreeByStory)) ? 63 : 31);
					break;
				case 118:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatDisposable, ((Cfg.Commoneffect.CultivationEffectBase)(other)).NightChatDisposable)) ? 109 : 79);
					break;
				case 117:
					return (byte)(0) != 0;
				case 152:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveExralPercentModification, ((Cfg.Commoneffect.CultivationEffectBase)(other)).LiveExralPercentModification)) ? 41 : 9);
					break;
				case 138:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 26:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveDisposable, ((Cfg.Commoneffect.CultivationEffectBase)(other)).LiveDisposable)) ? 142 : 129);
					break;
				case 115:
					return (byte)(0) != 0;
				case 91:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 49:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 62:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraArrangement, ((Cfg.Commoneffect.CultivationEffectBase)(other)).ExtraArrangement)) ? 14 : 126);
					break;
				case 39:
					return (byte)(0) != 0;
				case 44:
					return (byte)(0) != 0;
				case 153:
					return (byte)(0) != 0;
				case 71:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).ScheduleAddCard, ((Cfg.Commoneffect.CultivationEffectBase)(other)).ScheduleAddCard) ? 5 : 148);
					break;
				case 76:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraRewardCondition, ((Cfg.Commoneffect.CultivationEffectBase)(other)).ExtraRewardCondition) ? 90 : 120);
					break;
				case 143:
					return (byte)(0) != 0;
				case 37:
					return (byte)(0) != 0;
				case 90:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).TrainDisposable, ((Cfg.Commoneffect.CultivationEffectBase)(other)).TrainDisposable) ? 85 : 46);
					break;
				case 147:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).MustNoBattle, ((Cfg.Commoneffect.CultivationEffectBase)(other)).MustNoBattle)) ? 51 : 11);
					break;
				case 27:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).AddRandomStatusFromList, ((Cfg.Commoneffect.CultivationEffectBase)(other)).AddRandomStatusFromList)) ? 138 : 147);
					break;
				case 9:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyTeamStats, ((Cfg.Commoneffect.CultivationEffectBase)(other)).ModifyTeamStats)) ? 42 : 16);
					break;
				case 75:
					return (byte)(0) != 0;
				case 142:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 145:
					return (byte)(0) != 0;
				case 40:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).DisableSchedule, ((Cfg.Commoneffect.CultivationEffectBase)(other)).DisableSchedule) ? 4 : 48);
					break;
				case 106:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).MustSchedule, ((Cfg.Commoneffect.CultivationEffectBase)(other)).MustSchedule) ? 89 : 58);
					break;
				case 48:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 155:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardGroup, ((Cfg.Commoneffect.CultivationEffectBase)(other)).ShopCardGroup) ? 72 : 19);
					break;
				case 87:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).PreviewOpponentInfo, ((Cfg.Commoneffect.CultivationEffectBase)(other)).PreviewOpponentInfo) ? 38 : 125);
					break;
				case 17:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardWeeklyFreeUpgrade, ((Cfg.Commoneffect.CultivationEffectBase)(other)).ChessCardWeeklyFreeUpgrade) ? 53 : 103);
					break;
				case 114:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).IntelExtraCountInfo, ((Cfg.Commoneffect.CultivationEffectBase)(other)).IntelExtraCountInfo) ? 87 : 64);
					break;
				case 119:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).AddNumericSkill, ((Cfg.Commoneffect.CultivationEffectBase)(other)).AddNumericSkill) ? 20 : 68);
					break;
				case 25:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleResultExtraChessCard, ((Cfg.Commoneffect.CultivationEffectBase)(other)).BattleResultExtraChessCard) ? 40 : 157);
					break;
				case 156:
					return (byte)(0) != 0;
				case 64:
					return (byte)(0) != 0;
				case 89:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).MustBattle, ((Cfg.Commoneffect.CultivationEffectBase)(other)).MustBattle)) ? 6 : 98);
					break;
				case 108:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).PressureBlastTrigger, ((Cfg.Commoneffect.CultivationEffectBase)(other)).PressureBlastTrigger) ? 55 : 12);
					break;
				case 103:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 51:
					return (byte)(0) != 0;
				case 41:
					return (byte)(0) != 0;
				case 125:
					return (byte)(0) != 0;
				case 53:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveMemmerCount, ((Cfg.Commoneffect.CultivationEffectBase)(other)).LiveMemmerCount)) ? 115 : 152);
					break;
				case 29:
					return (byte)(0) != 0;
				case 112:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 58:
					return (byte)(0) != 0;
				case 24:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleSkill, ((Cfg.Commoneffect.CultivationEffectBase)(other)).BattleSkill) ? 84 : 127);
					break;
				case 98:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).ReducePressurePill, ((Cfg.Commoneffect.CultivationEffectBase)(other)).ReducePressurePill)) ? 67 : 76);
					break;
				case 52:
					return (byte)(0) != 0;
				case 46:
					return (byte)(0) != 0;
				case 116:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyScheduleCharacterAttr, ((Cfg.Commoneffect.CultivationEffectBase)(other)).ModifyScheduleCharacterAttr)) ? 124 : 105);
					break;
				case 30:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardUpgradeCostModification, ((Cfg.Commoneffect.CultivationEffectBase)(other)).ChessCardUpgradeCostModification)) ? 73 : 106);
					break;
				case 130:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).AddStatusEffetInfo, ((Cfg.Commoneffect.CultivationEffectBase)(other)).AddStatusEffetInfo)) ? 91 : 155);
					break;
				case 157:
					return (byte)(0) != 0;
				case 7:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).StockInvestmentEffect, ((Cfg.Commoneffect.CultivationEffectBase)(other)).StockInvestmentEffect)) ? 59 : 94);
					break;
				case 54:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 60:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 19:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					return (byte)(0) != 0;
				case 57:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).MustNotFollowSchedule, ((Cfg.Commoneffect.CultivationEffectBase)(other)).MustNotFollowSchedule) ? 122 : 10);
					break;
				case 128:
					return (byte)(0) != 0;
				case 78:
					return (byte)(1) != 0;
				case 14:
					return (byte)(0) != 0;
				case 4:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).MustScheduleOnly, ((Cfg.Commoneffect.CultivationEffectBase)(other)).MustScheduleOnly) ? 27 : 92);
					break;
				case 47:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).IncreasePressure, ((Cfg.Commoneffect.CultivationEffectBase)(other)).IncreasePressure)) ? 1 : 24);
					break;
				case 86:
					return (byte)(0) != 0;
				case 96:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).SpecialityModification, ((Cfg.Commoneffect.CultivationEffectBase)(other)).SpecialityModification)) ? 54 : 136);
					break;
				case 111:
					return (byte)(0) != 0;
				case 131:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).OversleepEffect, ((Cfg.Commoneffect.CultivationEffectBase)(other)).OversleepEffect)) ? 60 : 151);
					break;
				case 110:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).GainCellBoxBeforeStart, ((Cfg.Commoneffect.CultivationEffectBase)(other)).GainCellBoxBeforeStart) ? 28 : 39);
					break;
				case 105:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatPressureDecreaseModification, ((Cfg.Commoneffect.CultivationEffectBase)(other)).NightChatPressureDecreaseModification)) ? 35 : 36);
					break;
				case 95:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardUpgradeExtraTimes, ((Cfg.Commoneffect.CultivationEffectBase)(other)).ChessCardUpgradeExtraTimes) ? 0 : 49);
					break;
				case 70:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraLiveId, ((Cfg.Commoneffect.CultivationEffectBase)(other)).ExtraLiveId) ? 3 : 112);
					break;
				case 42:
					return (byte)(0) != 0;
				case 32:
					return (byte)(0) != 0;
				case 63:
					return (byte)(0) != 0;
				case 140:
					return (byte)(0) != 0;
				case 124:
					return (byte)(0) != 0;
				case 109:
					return (byte)(0) != 0;
				case 97:
					return (byte)(0) != 0;
				case 136:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).GainMercenaryBeforeStart, ((Cfg.Commoneffect.CultivationEffectBase)(other)).GainMercenaryBeforeStart) ? 25 : 101);
					break;
				case 59:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 69:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).NightBattle, ((Cfg.Commoneffect.CultivationEffectBase)(other)).NightBattle) ? 102 : 8);
					break;
				case 80:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).CopyStatus, ((Cfg.Commoneffect.CultivationEffectBase)(other)).CopyStatus)) ? 32 : 119);
					break;
				case 84:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).AuraCopyStatusWhenGetNewFromOther, ((Cfg.Commoneffect.CultivationEffectBase)(other)).AuraCopyStatusWhenGetNewFromOther) ? 34 : 149);
					break;
				case 5:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardExtra, ((Cfg.Commoneffect.CultivationEffectBase)(other)).ShopCardExtra)) ? 21 : 130);
					break;
				case 120:
					return (byte)(0) != 0;
				case 50:
					return (byte)(0) != 0;
				case 123:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).MemoryCardAura, ((Cfg.Commoneffect.CultivationEffectBase)(other)).MemoryCardAura)) ? 86 : 77);
					break;
				case 113:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardRarity, ((Cfg.Commoneffect.CultivationEffectBase)(other)).ShopCardRarity)) ? 121 : 131);
					break;
				case 66:
					return (byte)(0) != 0;
				case 100:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					num = ((other == this) ? 78 : 57);
					break;
				case 72:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardPrice, ((Cfg.Commoneffect.CultivationEffectBase)(other)).ShopCardPrice)) ? 83 : 110);
					break;
				case 15:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).GainRandomChessBeforeStart, ((Cfg.Commoneffect.CultivationEffectBase)(other)).GainRandomChessBeforeStart)) ? 107 : 43);
					break;
				case 93:
					return (byte)(0) != 0;
				case 102:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).OverPressure, ((Cfg.Commoneffect.CultivationEffectBase)(other)).OverPressure)) ? 153 : 30);
					break;
				case 146:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 151:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).EnemyP1ExtraSkill, ((Cfg.Commoneffect.CultivationEffectBase)(other)).EnemyP1ExtraSkill)) ? 74 : 17);
					break;
				case 101:
					return (byte)(0) != 0;
				case 61:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).FishingEffect, ((Cfg.Commoneffect.CultivationEffectBase)(other)).FishingEffect)) ? 37 : 114);
					break;
				case 132:
					return (byte)(0) != 0;
				case 18:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardBatchBuyDiscount, ((Cfg.Commoneffect.CultivationEffectBase)(other)).ChessCardBatchBuyDiscount)) ? 93 : 62);
					break;
				case 94:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).PleasantVirtueModification, ((Cfg.Commoneffect.CultivationEffectBase)(other)).PleasantVirtueModification) ? 99 : 104);
					break;
				case 154:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).TeamMateProbModifyReward, ((Cfg.Commoneffect.CultivationEffectBase)(other)).TeamMateProbModifyReward) ? 61 : 146);
					break;
				case 126:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).AddStageStory, ((Cfg.Commoneffect.CultivationEffectBase)(other)).AddStageStory)) ? 50 : 135);
					break;
				case 88:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).ScheduleStressModification, ((Cfg.Commoneffect.CultivationEffectBase)(other)).ScheduleStressModification)) ? 23 : 18);
					break;
				case 68:
					return (byte)(0) != 0;
				case 121:
					return (byte)(0) != 0;
				case 144:
					return (byte)(0) != 0;
				case 67:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 65:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 56:
					num = (object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).RemainTimesIncreasement, ((Cfg.Commoneffect.CultivationEffectBase)(other)).RemainTimesIncreasement) ? 26 : 117);
					break;
				case 1:
					return (byte)(0) != 0;
				case 74:
					return (byte)(0) != 0;
				case 85:
					num = ((!object.Equals(((Cfg.Commoneffect.CultivationEffectBase)(this)).HealingMeeting, ((Cfg.Commoneffect.CultivationEffectBase)(other)).HealingMeeting)) ? 65 : 108);
					break;
				case 127:
					return (byte)(0) != 0;
				case 45:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 140;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).OverPressure.GetHashCode();
					goto IL_08bc;
				case 45:
					if (valueCase_ == (ValueOneofCase)56)
					{
						num = 114;
						continue;
					}
					goto IL_05aa;
				case 143:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardRarity.GetHashCode()));
					goto IL_1251;
				case 146:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).MustNotFollowSchedule.GetHashCode();
					goto IL_09d6;
				case 57:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).PleasantVirtueModification.GetHashCode()));
					goto IL_0e61;
				case 53:
					if (valueCase_ == (ValueOneofCase)(71))
					{
						num = 94;
						continue;
					}
					goto IL_14a1;
				case 16:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).PreviewOpponentInfo.GetHashCode();
					goto IL_13a3;
				case 86:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardBatchBuyDiscount.GetHashCode();
					goto IL_0e00;
				case 93:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatPressureDecreaseModification.GetHashCode();
					goto IL_0dd7;
				case 26:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleResultExtraChessCard.GetHashCode();
					goto IL_0775;
				case 139:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleResultRewardModification.GetHashCode();
					goto IL_105c;
				case 61:
					if (valueCase_ == (ValueOneofCase)(35))
					{
						num = 63;
						continue;
					}
					goto IL_04ee;
				case 127:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).GainCellBoxBeforeStart.GetHashCode()));
					goto IL_179b;
				case 12:
					if (valueCase_ == (ValueOneofCase)5)
					{
						num = 123;
						continue;
					}
					goto IL_09e1;
				case 80:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-1372218489), (-1372218429)))
					{
						num = 109;
						continue;
					}
					goto IL_0883;
				case 5:
					if (valueCase_ == (ValueOneofCase)55)
					{
						num = 144;
						continue;
					}
					goto IL_030b;
				case 60:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyScheduleCharacterAttr.GetHashCode()));
					goto IL_0a76;
				case 38:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2093228793), (-2093228723)))
					{
						num = 35;
						continue;
					}
					goto IL_036a;
				case 75:
					if (valueCase_ == (ValueOneofCase)16)
					{
						num = 83;
						continue;
					}
					goto IL_1528;
				case 69:
					if (valueCase_ == (ValueOneofCase)(14))
					{
						num = 142;
						continue;
					}
					goto IL_0b1b;
				case 27:
					if (valueCase_ == (ValueOneofCase)(0x663CB294 ^ 1715253903))
					{
						num = 104;
						continue;
					}
					goto IL_18cd;
				case 18:
					if (valueCase_ == (ValueOneofCase)73)
					{
						num = 67;
						continue;
					}
					goto IL_0ce4;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (valueCase_ == (ValueOneofCase)(33))
					{
						num = 146;
						continue;
					}
					goto IL_09d6;
				case 0:
					if (valueCase_ == (ValueOneofCase)38)
					{
						num = 3;
						continue;
					}
					goto IL_07b1;
				case 145:
					if (valueCase_ == (ValueOneofCase)28)
					{
						num = 121;
						continue;
					}
					goto IL_0398;
				case 89:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-875938825), (1760768908)))
					{
						num = 135;
						continue;
					}
					goto IL_0bd0;
				case 55:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 129;
						continue;
					}
					goto IL_18d8;
				case 20:
					if (valueCase_ == (ValueOneofCase)7)
					{
						num = 118;
						continue;
					}
					goto IL_15c9;
				case 47:
					if (valueCase_ == (ValueOneofCase)37)
					{
						num = 49;
						continue;
					}
					goto IL_10e6;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).NightBattle.GetHashCode()));
					goto IL_08a6;
				case 31:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 128;
						continue;
					}
					goto IL_0f20;
				case 87:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopInitLevel.GetHashCode();
					goto IL_059f;
				case 74:
					if (valueCase_ == (ValueOneofCase)(63))
					{
						num = 96;
						continue;
					}
					goto IL_180e;
				case 109:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).GossipTogether.GetHashCode();
					goto IL_0883;
				case 102:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).GainMercenaryBeforeStart.GetHashCode();
					goto IL_0c14;
				case 17:
					if (valueCase_ == (ValueOneofCase)(50))
					{
						num = 6;
						continue;
					}
					goto IL_0969;
				case 6:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).GainChessBeforeStart.GetHashCode();
					goto IL_0969;
				case 106:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).IncreasePressure.GetHashCode()));
					goto IL_03a3;
				case 42:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 19:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).MustNoBattle.GetHashCode()));
					goto IL_0558;
				case 121:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).SpecialityModification.GetHashCode();
					goto IL_0398;
				case 81:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardUpgradeExtraTimes.GetHashCode()));
					goto IL_1733;
				case 142:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardGroup.GetHashCode();
					goto IL_0b1b;
				case 132:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-225272162), (225272183)))
					{
						num = 41;
						continue;
					}
					goto IL_1564;
				case 108:
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 8;
						continue;
					}
					goto IL_08bc;
				case 151:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardPrice.GetHashCode();
					goto IL_0448;
				case 41:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).ScheduleStressModification.GetHashCode();
					goto IL_1564;
				case 84:
					if (valueCase_ == (ValueOneofCase)64)
					{
						num = 101;
						continue;
					}
					goto IL_04b7;
				case 123:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveDisposable.GetHashCode()));
					goto IL_09e1;
				case 67:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).TeamMateProbModifyReward.GetHashCode()));
					goto IL_0ce4;
				case 100:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).DisableSchedule.GetHashCode();
					goto IL_0903;
				case 78:
					if (valueCase_ == (ValueOneofCase)(52))
					{
						num = 127;
						continue;
					}
					goto IL_179b;
				case 58:
					if (valueCase_ == (ValueOneofCase)(26))
					{
						num = 60;
						continue;
					}
					goto IL_0a76;
				case 129:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).MustSchedule.GetHashCode();
					goto IL_18d8;
				case 68:
					if (valueCase_ == (ValueOneofCase)(43))
					{
						num = 26;
						continue;
					}
					goto IL_0775;
				case 82:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).MustScheduleOnly.GetHashCode();
					goto IL_04e3;
				case 137:
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 100;
						continue;
					}
					goto IL_0903;
				case 10:
					if (valueCase_ == (ValueOneofCase)(45))
					{
						num = 11;
						continue;
					}
					goto IL_0e56;
				case 1:
					if (valueCase_ == (ValueOneofCase)(31))
					{
						num = 107;
						continue;
					}
					goto IL_06d1;
				case 9:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).SetStoryVariable.GetHashCode();
					goto IL_170d;
				case 62:
					if (valueCase_ == (ValueOneofCase)8)
					{
						num = 24;
						continue;
					}
					goto IL_0a60;
				case 37:
					if (valueCase_ == (ValueOneofCase)32)
					{
						num = 125;
						continue;
					}
					goto IL_043d;
				case 149:
					if (valueCase_ == (ValueOneofCase)60)
					{
						num = 88;
						continue;
					}
					goto IL_0d32;
				case 15:
					if (valueCase_ == (ValueOneofCase)76)
					{
						num = 40;
						continue;
					}
					goto IL_0bdb;
				case 91:
					if (valueCase_ == (ValueOneofCase)47)
					{
						num = 29;
						continue;
					}
					goto IL_02c7;
				case 150:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).ScriptCompleteFavorabilityModification.GetHashCode();
					goto IL_118c;
				case 22:
					if (valueCase_ == (ValueOneofCase)(0x21E7AF9D ^ 568831959))
					{
						num = 36;
						continue;
					}
					goto IL_0594;
				case 66:
					if (valueCase_ == (ValueOneofCase)(46))
					{
						num = 16;
						continue;
					}
					goto IL_13a3;
				case 119:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleFailCompensation.GetHashCode()));
					goto IL_1036;
				case 114:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraLiveId.GetHashCode()));
					goto IL_05aa;
				case 118:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatDisposable.GetHashCode();
					goto IL_15c9;
				case 48:
					if (valueCase_ == (ValueOneofCase)72)
					{
						num = 81;
						continue;
					}
					goto IL_1733;
				case 64:
					if (valueCase_ == (ValueOneofCase)(69))
					{
						num = 4;
						continue;
					}
					goto IL_08a6;
				case 79:
					if (valueCase_ == (ValueOneofCase)34)
					{
						num = 70;
						continue;
					}
					goto IL_02b1;
				case 153:
					if (valueCase_ == (ValueOneofCase)(58))
					{
						num = 57;
						continue;
					}
					goto IL_0e61;
				case 117:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).IntelExtraCountInfo.GetHashCode();
					goto IL_0a0f;
				case 44:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardExtra.GetHashCode()));
					goto IL_15fa;
				case 11:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveMemmerCount.GetHashCode()));
					goto IL_0e56;
				case 110:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).GainObjBeforeStart.GetHashCode();
					goto IL_1904;
				case 141:
					if (valueCase_ == (ValueOneofCase)(41))
					{
						num = 87;
						continue;
					}
					goto IL_059f;
				case 2:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraRewardCondition.GetHashCode();
					goto IL_0cd9;
				case 111:
					if (valueCase_ == (ValueOneofCase)18)
					{
						num = 30;
						continue;
					}
					goto IL_1067;
				case 144:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatClearNegtiveStatus.GetHashCode()));
					goto IL_030b;
				case 116:
					if (valueCase_ == (ValueOneofCase)(39))
					{
						num = 86;
						continue;
					}
					goto IL_0e00;
				case 125:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).AuraCopyStatusWhenGetNewFromOther.GetHashCode()));
					goto IL_043d;
				case 51:
					if (valueCase_ == (ValueOneofCase)(40))
					{
						num = 77;
						continue;
					}
					goto IL_04ac;
				case 59:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).ReducePressurePill.GetHashCode();
					goto IL_0c2a;
				case 113:
					if (valueCase_ == (ValueOneofCase)(61))
					{
						num = 43;
						continue;
					}
					goto IL_07d4;
				case 25:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((982239153), (-982239091)))
					{
						num = 73;
						continue;
					}
					goto IL_153e;
				case 122:
					if (valueCase_ == (ValueOneofCase)75)
					{
						num = 82;
						continue;
					}
					goto IL_04e3;
				case 133:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-2022886147), (-1018384833)))
					{
						num = 46;
						continue;
					}
					goto IL_0fff;
				case 124:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyScheduleReward.GetHashCode()));
					goto IL_0d6d;
				case 39:
					if (valueCase_ == (ValueOneofCase)(54))
					{
						num = 59;
						continue;
					}
					goto IL_0c2a;
				case 90:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).DateDay.GetHashCode()));
					goto IL_131c;
				case 73:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).PressureBlastTrigger.GetHashCode();
					goto IL_153e;
				case 95:
					if (valueCase_ == (ValueOneofCase)(24))
					{
						num = 92;
						continue;
					}
					goto IL_075f;
				case 32:
					if (valueCase_ == (ValueOneofCase)9)
					{
						num = 2;
						continue;
					}
					goto IL_0cd9;
				case 98:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).OversleepEffect.GetHashCode();
					goto IL_0b73;
				case 104:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).TraningExralPercentModification.GetHashCode();
					goto IL_18cd;
				case 13:
					if (valueCase_ == (ValueOneofCase)66)
					{
						num = 119;
						continue;
					}
					goto IL_1036;
				case 35:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraArrangement.GetHashCode();
					goto IL_036a;
				case 29:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopRefreshPTDecreasement.GetHashCode();
					goto IL_02c7;
				case 14:
					if (valueCase_ == (ValueOneofCase)(65))
					{
						num = 148;
						continue;
					}
					goto IL_1631;
				case 23:
					if (valueCase_ == (ValueOneofCase)36)
					{
						num = 9;
						continue;
					}
					goto IL_170d;
				case 43:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).AddStatusEffetInfo.GetHashCode();
					goto IL_07d4;
				case 72:
					if (valueCase_ == (ValueOneofCase)23)
					{
						num = 124;
						continue;
					}
					goto IL_0d6d;
				case 71:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-913963586), (-913963637)))
					{
						num = 134;
						continue;
					}
					goto IL_13f1;
				case 33:
					if (valueCase_ == (ValueOneofCase)(0x23965891 ^ 597055631))
					{
						num = 117;
						continue;
					}
					goto IL_0a0f;
				case 99:
					if (valueCase_ == (ValueOneofCase)(10))
					{
						num = 65;
						continue;
					}
					goto IL_0cce;
				case 135:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).AddRandomStatusFromList.GetHashCode();
					goto IL_0bd0;
				case 56:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 106;
						continue;
					}
					goto IL_03a3;
				case 76:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).AddOrRemoveStatus.GetHashCode()));
					goto IL_1873;
				case 63:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).MemoryCardAura.GetHashCode();
					goto IL_04ee;
				case 50:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).GainRandomChessBeforeStart.GetHashCode();
					goto IL_1761;
				case 21:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1705688535), (-2088206810)))
					{
						num = 34;
						continue;
					}
					goto IL_056e;
				case 30:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).EnemyP1ExtraSkill.GetHashCode()));
					goto IL_1067;
				case 94:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardWeeklyFreeUpgrade.GetHashCode()));
					goto IL_14a1;
				case 70:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).MemoryCardInit.GetHashCode();
					goto IL_02b1;
				case 120:
					if (valueCase_ == (ValueOneofCase)57)
					{
						num = 98;
						continue;
					}
					goto IL_0b73;
				case 112:
					if (valueCase_ == (ValueOneofCase)(49))
					{
						num = 110;
						continue;
					}
					goto IL_1904;
				case 52:
					if (valueCase_ == (ValueOneofCase)17)
					{
						num = 28;
						continue;
					}
					goto IL_078b;
				case 138:
					if (valueCase_ == (ValueOneofCase)(44))
					{
						num = 150;
						continue;
					}
					goto IL_118c;
				case 103:
					num2 = ExprUtility.Xor((num2), ((int)valueCase_));
					if (_unknownFields != null)
					{
						num = 42;
						continue;
					}
					break;
				case 131:
					if (valueCase_ == (ValueOneofCase)51)
					{
						num = 50;
						continue;
					}
					goto IL_1761;
				case 77:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardUpgradeCostModification.GetHashCode();
					goto IL_04ac;
				case 115:
					if (valueCase_ == (ValueOneofCase)(0x7D30D9B4 ^ 2100353423))
					{
						num = 90;
						continue;
					}
					goto IL_131c;
				case 85:
					if (valueCase_ == (ValueOneofCase)(42))
					{
						num = 139;
						continue;
					}
					goto IL_105c;
				case 40:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveExralPercentModification.GetHashCode();
					goto IL_0bdb;
				case 49:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).AddStageStory.GetHashCode();
					goto IL_10e6;
				case 7:
					if (valueCase_ == (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
					{
						num = 44;
						continue;
					}
					goto IL_15fa;
				case 126:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyTeamStats.GetHashCode()));
					goto IL_0992;
				case 54:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 151;
						continue;
					}
					goto IL_0448;
				case 96:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).HealingMeeting.GetHashCode();
					goto IL_180e;
				case 130:
					if (valueCase_ == (ValueOneofCase)(2107430259 ^ 0x7D9CD543))
					{
						num = 102;
						continue;
					}
					goto IL_0c14;
				case 101:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).FishingEffect.GetHashCode()));
					goto IL_04b7;
				case 92:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyStatusTime.GetHashCode();
					goto IL_075f;
				case 34:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).ScheduleAddCard.GetHashCode()));
					goto IL_056e;
				case 105:
					if (valueCase_ == (ValueOneofCase)(19))
					{
						num = 76;
						continue;
					}
					goto IL_1873;
				case 88:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).IAmFree.GetHashCode()));
					goto IL_0d32;
				case 148:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveGuestAssistEffect.GetHashCode()));
					goto IL_1631;
				case 128:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).TrainDisposable.GetHashCode();
					goto IL_0f20;
				case 46:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).StockInvestmentEffect.GetHashCode();
					goto IL_0fff;
				case 136:
					if (valueCase_ == (ValueOneofCase)(11))
					{
						num = 126;
						continue;
					}
					goto IL_0992;
				case 36:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).TeamLiveTrainProbModifyReward.GetHashCode();
					goto IL_0594;
				case 97:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((1470916642), (1470916667)))
					{
						num = 19;
						continue;
					}
					goto IL_0558;
				case 152:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((886044102), (886044123)))
					{
						num = 93;
						continue;
					}
					goto IL_0dd7;
				case 83:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleSkill.GetHashCode();
					goto IL_1528;
				case 107:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).AuraCopyStatusWhenGetNewToOther.GetHashCode()));
					goto IL_06d1;
				case 28:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).AddNumericSkill.GetHashCode()));
					goto IL_078b;
				case 24:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).MustBattle.GetHashCode();
					goto IL_0a60;
				case 65:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).CopyStatus.GetHashCode()));
					goto IL_0cce;
				case 134:
					num2 ^= ((Cfg.Commoneffect.CultivationEffectBase)(this)).RemainTimesIncreasement.GetHashCode();
					goto IL_13f1;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CultivationEffectBase)(this)).IAmFreeByStory.GetHashCode()));
					goto IL_07b1;
				case 147:
					{
						if (valueCase_ == (ValueOneofCase)13)
						{
							num = 143;
							continue;
						}
						goto IL_1251;
					}
					IL_08a6:
					num = 108;
					continue;
					IL_10e6:
					num = 13;
					continue;
					IL_0e00:
					num = 38;
					continue;
					IL_0992:
					num = 14;
					continue;
					IL_15c9:
					num = 72;
					continue;
					IL_18d8:
					num = 62;
					continue;
					IL_13a3:
					num = 105;
					continue;
					IL_0bd0:
					num = 97;
					continue;
					IL_078b:
					num = 91;
					continue;
					IL_0398:
					num = 130;
					continue;
					IL_056e:
					num = 7;
					continue;
					IL_1761:
					num = 85;
					continue;
					IL_1873:
					num = 131;
					continue;
					IL_0cce:
					num = 52;
					continue;
					IL_07b1:
					num = 141;
					continue;
					IL_13f1:
					num = 12;
					continue;
					IL_14a1:
					num = 10;
					continue;
					IL_1631:
					num = 48;
					continue;
					IL_0ce4:
					num = 84;
					continue;
					IL_0b73:
					num = 111;
					continue;
					IL_0e61:
					num = 23;
					continue;
					IL_075f:
					num = 5;
					continue;
					IL_131c:
					num = 56;
					continue;
					IL_18cd:
					num = 133;
					continue;
					IL_0d6d:
					num = 99;
					continue;
					IL_0fff:
					num = 153;
					continue;
					IL_0b1b:
					num = 54;
					continue;
					IL_153e:
					num = 0;
					continue;
					IL_07d4:
					num = 69;
					continue;
					IL_0c2a:
					num = 32;
					continue;
					IL_09d6:
					num = 112;
					continue;
					IL_04ac:
					num = 55;
					continue;
					IL_1528:
					num = 37;
					continue;
					IL_1067:
					num = 53;
					continue;
					IL_0cd9:
					num = 31;
					continue;
					IL_1904:
					num = 71;
					continue;
					IL_15fa:
					num = 113;
					continue;
					IL_0a0f:
					num = 66;
					continue;
					IL_036a:
					num = 47;
					continue;
					IL_02b1:
					num = 145;
					continue;
					IL_0a76:
					num = 152;
					continue;
					IL_1036:
					num = 95;
					continue;
					IL_1251:
					num = 120;
					continue;
					IL_030b:
					num = 27;
					continue;
					IL_0594:
					num = 58;
					continue;
					IL_118c:
					num = 18;
					continue;
					IL_02c7:
					num = 64;
					continue;
					IL_0bdb:
					num = 136;
					continue;
					IL_0883:
					num = 147;
					continue;
					IL_0d32:
					num = 61;
					continue;
					IL_043d:
					num = 22;
					continue;
					IL_08bc:
					num = 51;
					continue;
					IL_0a60:
					num = 39;
					continue;
					IL_170d:
					num = 115;
					continue;
					IL_09e1:
					num = 17;
					continue;
					IL_06d1:
					num = 80;
					continue;
					IL_0e56:
					num = 15;
					continue;
					IL_179b:
					num = 149;
					continue;
					IL_04e3:
					num = 89;
					continue;
					IL_05aa:
					num = 103;
					continue;
					IL_04ee:
					num = 79;
					continue;
					IL_0903:
					num = 122;
					continue;
					IL_04b7:
					num = 33;
					continue;
					IL_0448:
					num = 78;
					continue;
					IL_105c:
					num = 1;
					continue;
					IL_1564:
					num = 116;
					continue;
					IL_1733:
					num = 45;
					continue;
					IL_0558:
					num = 132;
					continue;
					IL_03a3:
					num = 75;
					continue;
					IL_0775:
					num = 137;
					continue;
					IL_0969:
					num = 20;
					continue;
					IL_0c14:
					num = 68;
					continue;
					IL_180e:
					num = 25;
					continue;
					IL_059f:
					num = 21;
					continue;
					IL_0dd7:
					num = 138;
					continue;
					IL_0f20:
					num = 74;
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
						goto __obf_state_1058_default;
			__obf_state_1058_55:
				if (valueCase_ == (ValueOneofCase)(14))
				{
					goto __obf_state_1058_67;
				}
				goto IL_0d21;
			__obf_state_1058_108:
				if (valueCase_ == (ValueOneofCase)(58))
				{
					goto __obf_state_1058_68;
				}
				goto IL_1961;
			__obf_state_1058_96:
				if (valueCase_ == (ValueOneofCase)(43))
				{
					goto __obf_state_1058_10;
				}
				goto IL_13f0;
			__obf_state_1058_26:
				if (valueCase_ == (ValueOneofCase)(22))
				{
					goto __obf_state_1058_57;
				}
				goto IL_0c9b;
			__obf_state_1058_9:
				if (valueCase_ == (ValueOneofCase)13)
				{
					goto __obf_state_1058_17;
				}
				goto IL_0687;
			__obf_state_1058_149:
				if (valueCase_ == (ValueOneofCase)(53))
				{
					goto __obf_state_1058_144;
				}
				goto IL_141c;
			__obf_state_1058_119:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(154))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AddOrRemoveStatus));
				goto IL_1dea;
			__obf_state_1058_35:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)202)), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).TeamMateProbModifyReward));
				goto IL_0b34;
			__obf_state_1058_46:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(178))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ReducePressurePill));
				goto IL_0840;
			__obf_state_1058_5:
				if (valueCase_ == (ValueOneofCase)(39))
				{
					goto __obf_state_1058_11;
				}
				goto IL_0438;
			__obf_state_1058_70:
				if (valueCase_ == (ValueOneofCase)56)
				{
					goto __obf_state_1058_139;
				}
				goto IL_1c49;
			__obf_state_1058_103:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)82)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).CopyStatus));
				goto IL_0bb7;
			__obf_state_1058_138:
				if (valueCase_ == (ValueOneofCase)(0x21E7AF9D ^ 568831959))
				{
					goto __obf_state_1058_40;
				}
				goto IL_14fd;
			__obf_state_1058_101:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(130))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).GainMercenaryBeforeStart));
				goto IL_1585;
			__obf_state_1058_91:
				if (valueCase_ == (ValueOneofCase)34)
				{
					goto __obf_state_1058_14;
				}
				goto IL_1c33;
			__obf_state_1058_56:
				if (valueCase_ == (ValueOneofCase)2)
				{
					goto __obf_state_1058_8;
				}
				goto IL_20da;
			__obf_state_1058_110:
				if (valueCase_ == (ValueOneofCase)(50))
				{
					goto __obf_state_1058_140;
				}
				goto IL_1027;
			__obf_state_1058_89:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(154))), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).StockInvestmentEffect));
				goto IL_101c;
			__obf_state_1058_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).NightBattle));
				goto IL_1e7f;
			__obf_state_1058_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)106)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardRarity));
				goto IL_0687;
			__obf_state_1058_66:
				if (_unknownFields != null)
				{
					goto __obf_state_1058_145;
				}
				return;
			__obf_state_1058_107:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-420831899), (-420831849)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).IntelExtraCountInfo));
				goto IL_1d26;
			__obf_state_1058_79:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((2145438344), (2145438343)))
				{
					goto __obf_state_1058_15;
				}
				goto IL_12ad;
			__obf_state_1058_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(122))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardExtra));
				goto IL_12ad;
			__obf_state_1058_129:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(194))), (((byte)ExprUtility.Add((2018297415), (-2018297411)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardUpgradeExtraTimes));
				goto IL_0d00;
			__obf_state_1058_21:
				if (valueCase_ == (ValueOneofCase)5)
				{
					goto __obf_state_1058_42;
				}
				goto IL_09b6;
			__obf_state_1058_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardBatchBuyDiscount));
				goto IL_0438;
			__obf_state_1058_78:
				if (valueCase_ == (ValueOneofCase)(0x663CB294 ^ 1715253903))
				{
					goto __obf_state_1058_151;
				}
				goto IL_0a23;
			__obf_state_1058_127:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)162)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).SetStoryVariable));
				goto IL_0e39;
			__obf_state_1058_86:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)250)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).HealingMeeting));
				goto IL_1362;
			__obf_state_1058_118:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(242))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).PreviewOpponentInfo));
				goto IL_0a02;
			__obf_state_1058_145:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1058_131:
				if (valueCase_ == (ValueOneofCase)75)
				{
					goto __obf_state_1058_65;
				}
				goto IL_2126;
			__obf_state_1058_121:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)234)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AddStatusEffetInfo));
				goto IL_2011;
			__obf_state_1058_125:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(154))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MemoryCardAura));
				goto IL_0c13;
			__obf_state_1058_95:
				if (valueCase_ == (ValueOneofCase)36)
				{
					goto __obf_state_1058_127;
				}
				goto IL_0e39;
			__obf_state_1058_39:
				if (valueCase_ == (ValueOneofCase)(71))
				{
					goto __obf_state_1058_134;
				}
				goto IL_20e5;
			__obf_state_1058_105:
				if (valueCase_ == (ValueOneofCase)(21))
				{
					goto __obf_state_1058_28;
				}
				goto IL_1936;
			__obf_state_1058_82:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyScheduleReward));
				goto IL_2032;
			__obf_state_1058_100:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)202)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).OversleepEffect));
				goto IL_033c;
			__obf_state_1058_122:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatClearNegtiveStatus));
				goto IL_1c8e;
			__obf_state_1058_141:
				if (valueCase_ == (ValueOneofCase)57)
				{
					goto __obf_state_1058_100;
				}
				goto IL_033c;
			__obf_state_1058_68:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-1880000955), (1940949930)))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).PleasantVirtueModification));
				goto IL_1961;
			__obf_state_1058_2:
				if (valueCase_ == (ValueOneofCase)(62))
				{
					goto __obf_state_1058_41;
				}
				goto IL_14e7;
			__obf_state_1058_94:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).TrainDisposable));
				goto IL_1427;
			__obf_state_1058_116:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x21E7AF9D ^ 568831959))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraRewardCondition));
				goto IL_0dc7;
			__obf_state_1058_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(210))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleResultRewardModification));
				goto IL_09ab;
			__obf_state_1058_64:
				if (valueCase_ == (ValueOneofCase)(49))
				{
					goto __obf_state_1058_18;
				}
				goto IL_1c83;
			__obf_state_1058_97:
				if (valueCase_ == (ValueOneofCase)(40))
				{
					goto __obf_state_1058_109;
				}
				goto IL_201c;
			__obf_state_1058_132:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)202)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MustNoBattle));
				goto IL_1fba;
			__obf_state_1058_75:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).DisableSchedule));
				goto IL_1d10;
			__obf_state_1058_92:
				if (valueCase_ == (ValueOneofCase)66)
				{
					goto __obf_state_1058_37;
				}
				goto IL_02aa;
			__obf_state_1058_41:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(242))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).PressureBlastTrigger));
				goto IL_14e7;
			__obf_state_1058_1:
				if (valueCase_ == (ValueOneofCase)(29))
				{
					goto __obf_state_1058_111;
				}
				goto IL_0ebf;
			__obf_state_1058_50:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((460106741), (-460106515)))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).IAmFree));
				goto IL_1411;
			__obf_state_1058_60:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(226))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ScriptCompleteFavorabilityModification));
				goto IL_0b3f;
			__obf_state_1058_130:
				if (valueCase_ == (ValueOneofCase)(68))
				{
					goto __obf_state_1058_24;
				}
				goto IL_136d;
			__obf_state_1058_74:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(210))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyScheduleCharacterAttr));
				goto IL_07f4;
			__obf_state_1058_23:
				if (valueCase_ == (ValueOneofCase)(33))
				{
					goto __obf_state_1058_22;
				}
				goto IL_11df;
			__obf_state_1058_83:
				if (valueCase_ == (ValueOneofCase)(52))
				{
					goto __obf_state_1058_29;
				}
				goto IL_09f7;
			__obf_state_1058_59:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(130))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AuraCopyStatusWhenGetNewFromOther));
				goto IL_0882;
			__obf_state_1058_102:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(130))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleSkill));
				goto IL_0877;
			__obf_state_1058_47:
				if (valueCase_ == (ValueOneofCase)51)
				{
					goto __obf_state_1058_106;
				}
				goto IL_0c44;
			__obf_state_1058_38:
				if (valueCase_ == (ValueOneofCase)(65))
				{
					goto __obf_state_1058_33;
				}
				goto IL_1ff0;
			__obf_state_1058_33:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x17CF41DD ^ 399458647))), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveGuestAssistEffect));
				goto IL_1ff0;
			__obf_state_1058_36:
				if (valueCase_ == (ValueOneofCase)(24))
				{
					goto __obf_state_1058_117;
				}
				goto IL_1faf;
			__obf_state_1058_114:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1493720069), (-1493719923)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).EnemyP1ExtraSkill));
				goto IL_1bb0;
			__obf_state_1058_146:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)234)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveMemmerCount));
				goto IL_0603;
			__obf_state_1058_137:
				if (valueCase_ == (ValueOneofCase)(0x7D30D9B4 ^ 2100353423))
				{
					goto __obf_state_1058_143;
				}
				goto IL_1062;
			__obf_state_1058_104:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((460106741), (-460106515)))), (((byte)ExprUtility.Add((2018297415), (-2018297411)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveExralPercentModification));
				goto IL_157a;
			__obf_state_1058_65:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-785232755), (-785232809)))), (((byte)ExprUtility.Add((2018297415), (-2018297411)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MustScheduleOnly));
				goto IL_2126;
			__obf_state_1058_98:
				if (valueCase_ == (ValueOneofCase)73)
				{
					goto __obf_state_1058_35;
				}
				goto IL_0b34;
			__obf_state_1058_default:
				if (valueCase_ == (ValueOneofCase)(1))
				{
					goto __obf_state_1058_75;
				}
				goto IL_1d10;
			__obf_state_1058_77:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatDisposable));
				goto IL_1a04;
			__obf_state_1058_115:
				if (valueCase_ == (ValueOneofCase)(26))
				{
					goto __obf_state_1058_74;
				}
				goto IL_07f4;
			__obf_state_1058_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x17CF41DD ^ 399458647))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).GainObjBeforeStart));
				goto IL_1c83;
			__obf_state_1058_28:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ScheduleStressModification));
				goto IL_1936;
			__obf_state_1058_20:
				if (valueCase_ == (ValueOneofCase)(0x23965891 ^ 597055631))
				{
					goto __obf_state_1058_107;
				}
				goto IL_1d26;
			__obf_state_1058_40:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(210))), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).TeamLiveTrainProbModifyReward));
				goto IL_14fd;
			__obf_state_1058_58:
				if (valueCase_ == (ValueOneofCase)(35))
				{
					goto __obf_state_1058_125;
				}
				goto IL_0c13;
			__obf_state_1058_117:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1014709461), (-1014709267)))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyStatusTime));
				goto IL_1faf;
			__obf_state_1058_93:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(178))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).IAmFreeByStory));
				goto IL_1816;
			__obf_state_1058_133:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-890109571), (890109613)))
				{
					goto __obf_state_1058_13;
				}
				goto IL_09ab;
			__obf_state_1058_124:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-1358065151), (-1358065105)))
				{
					goto __obf_state_1058_118;
				}
				goto IL_0a02;
			__obf_state_1058_51:
				if (valueCase_ == (ValueOneofCase)7)
				{
					goto __obf_state_1058_77;
				}
				goto IL_1a04;
			__obf_state_1058_69:
				if (valueCase_ == (ValueOneofCase)(4))
				{
					goto __obf_state_1058_49;
				}
				goto IL_091e;
			__obf_state_1058_37:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1493720069), (-1493719923)))), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleFailCompensation));
				goto IL_02aa;
			__obf_state_1058_27:
				if (valueCase_ == (ValueOneofCase)(12))
				{
					goto __obf_state_1058_48;
				}
				goto IL_0a0d;
			__obf_state_1058_32:
				if (valueCase_ == (ValueOneofCase)(11))
				{
					goto __obf_state_1058_76;
				}
				goto IL_039e;
			__obf_state_1058_142:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-201418147), (201418157)))
				{
					goto __obf_state_1058_103;
				}
				goto IL_0bb7;
			__obf_state_1058_71:
				if (valueCase_ == (ValueOneofCase)(31))
				{
					goto __obf_state_1058_0;
				}
				goto IL_1162;
			__obf_state_1058_143:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(218))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).DateDay));
				goto IL_1062;
			__obf_state_1058_73:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)162)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AddRandomStatusFromList));
				goto IL_1680;
			__obf_state_1058_148:
				if (valueCase_ == (ValueOneofCase)3)
				{
					goto __obf_state_1058_12;
				}
				goto IL_0cf5;
			__obf_state_1058_61:
				if (valueCase_ == (ValueOneofCase)(54))
				{
					goto __obf_state_1058_46;
				}
				goto IL_0840;
			__obf_state_1058_134:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardWeeklyFreeUpgrade));
				goto IL_20e5;
			__obf_state_1058_112:
				if (valueCase_ == (ValueOneofCase)8)
				{
					goto __obf_state_1058_120;
				}
				goto IL_1157;
			__obf_state_1058_19:
				if (valueCase_ == (ValueOneofCase)37)
				{
					goto __obf_state_1058_25;
				}
				goto IL_203d;
			__obf_state_1058_34:
				if (valueCase_ == (ValueOneofCase)47)
				{
					goto __obf_state_1058_87;
				}
				goto IL_11d4;
			__obf_state_1058_147:
				if (valueCase_ == (ValueOneofCase)17)
				{
					goto __obf_state_1058_135;
				}
				goto IL_0ac4;
			__obf_state_1058_57:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(178))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ScheduleAddCard));
				goto IL_0c9b;
			__obf_state_1058_63:
				if (valueCase_ == (ValueOneofCase)60)
				{
					goto __obf_state_1058_50;
				}
				goto IL_1411;
			__obf_state_1058_81:
				if (valueCase_ == (ValueOneofCase)38)
				{
					goto __obf_state_1058_93;
				}
				goto IL_1816;
			__obf_state_1058_128:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(226))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).SpecialityModification));
				goto IL_07e9;
			__obf_state_1058_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(218))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleResultExtraChessCard));
				goto IL_13f0;
			__obf_state_1058_52:
				if (valueCase_ == (ValueOneofCase)(20))
				{
					goto __obf_state_1058_73;
				}
				goto IL_1680;
			__obf_state_1058_43:
				if (valueCase_ == (ValueOneofCase)(61))
				{
					goto __obf_state_1058_121;
				}
				goto IL_2011;
			__obf_state_1058_120:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)66)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MustBattle));
				goto IL_1157;
			__obf_state_1058_111:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)234)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatPressureDecreaseModification));
				goto IL_0ebf;
			__obf_state_1058_6:
				if (valueCase_ == (ValueOneofCase)9)
				{
					goto __obf_state_1058_116;
				}
				goto IL_0dc7;
			__obf_state_1058_153:
				if (valueCase_ == (ValueOneofCase)18)
				{
					goto __obf_state_1058_114;
				}
				goto IL_1bb0;
			__obf_state_1058_24:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)162)), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).GossipTogether));
				goto IL_136d;
			__obf_state_1058_67:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1108619749), (-1108619635)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardGroup));
				goto IL_0d21;
			__obf_state_1058_113:
				if (valueCase_ == (ValueOneofCase)(63))
				{
					goto __obf_state_1058_86;
				}
				goto IL_1362;
			__obf_state_1058_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((399458781), (399458647)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MustNotFollowSchedule));
				goto IL_11df;
			__obf_state_1058_30:
				if (valueCase_ == (ValueOneofCase)32)
				{
					goto __obf_state_1058_59;
				}
				goto IL_0882;
			__obf_state_1058_135:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x17CF41DD ^ 399458647))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AddNumericSkill));
				goto IL_0ac4;
			__obf_state_1058_126:
				if (valueCase_ == (ValueOneofCase)(19))
				{
					goto __obf_state_1058_119;
				}
				goto IL_1dea;
			__obf_state_1058_88:
				if (valueCase_ == (ValueOneofCase)55)
				{
					goto __obf_state_1058_122;
				}
				goto IL_1c8e;
			__obf_state_1058_90:
				if (valueCase_ == (ValueOneofCase)64)
				{
					goto __obf_state_1058_123;
				}
				goto IL_0576;
			__obf_state_1058_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MustSchedule));
				goto IL_20da;
			__obf_state_1058_151:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-785232755), (-785232809)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).TraningExralPercentModification));
				goto IL_0a23;
			__obf_state_1058_3:
				if (valueCase_ == (ValueOneofCase)(70))
				{
					goto __obf_state_1058_54;
				}
				goto IL_1b85;
			__obf_state_1058_136:
				if (valueCase_ == (ValueOneofCase)(69))
				{
					goto __obf_state_1058_7;
				}
				goto IL_1e7f;
			__obf_state_1058_72:
				if (valueCase_ == (ValueOneofCase)28)
				{
					goto __obf_state_1058_128;
				}
				goto IL_07e9;
			__obf_state_1058_31:
				if (valueCase_ == (ValueOneofCase)(25))
				{
					goto __obf_state_1058_132;
				}
				goto IL_1fba;
			__obf_state_1058_76:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyTeamStats));
				goto IL_039e;
			__obf_state_1058_139:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1014709461), (-1014709267)))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraLiveId));
				goto IL_1c49;
			__obf_state_1058_53:
				if (valueCase_ == (ValueOneofCase)6)
				{
					goto __obf_state_1058_94;
				}
				goto IL_1427;
			__obf_state_1058_42:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveDisposable));
				goto IL_09b6;
			__obf_state_1058_123:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(130))), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).FishingEffect));
				goto IL_0576;
			__obf_state_1058_45:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-2142949513), (1299177083)))
				{
					goto __obf_state_1058_146;
				}
				goto IL_0603;
			__obf_state_1058_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)250)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AuraCopyStatusWhenGetNewToOther));
				goto IL_1162;
			__obf_state_1058_109:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(194))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardUpgradeCostModification));
				goto IL_201c;
			__obf_state_1058_44:
				if (valueCase_ == (ValueOneofCase)23)
				{
					goto __obf_state_1058_82;
				}
				goto IL_2032;
			__obf_state_1058_99:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-1719841873), (-1719841917)))
				{
					goto __obf_state_1058_60;
				}
				goto IL_0b3f;
			__obf_state_1058_29:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)162)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).GainCellBoxBeforeStart));
				goto IL_09f7;
			__obf_state_1058_4:
				if (valueCase_ == (ValueOneofCase)76)
				{
					goto __obf_state_1058_104;
				}
				goto IL_157a;
			__obf_state_1058_80:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)202)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopInitLevel));
				goto IL_0d62;
			__obf_state_1058_48:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardPrice));
				goto IL_0a0d;
			__obf_state_1058_150:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((589979090), (-589979049)))
				{
					goto __obf_state_1058_80;
				}
				goto IL_0d62;
			__obf_state_1058_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AddStageStory));
				goto IL_203d;
			__obf_state_1058_84:
				if (valueCase_ == (ValueOneofCase)72)
				{
					goto __obf_state_1058_129;
				}
				goto IL_0d00;
			__obf_state_1058_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(146))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MemoryCardInit));
				goto IL_1c33;
			__obf_state_1058_87:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)250)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopRefreshPTDecreasement));
				goto IL_11d4;
			__obf_state_1058_140:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1493720069), (-1493719923)))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).GainChessBeforeStart));
				goto IL_1027;
			__obf_state_1058_54:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(178))), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraArrangement));
				goto IL_1b85;
			__obf_state_1058_16:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-2022886147), (-1018384833)))
				{
					goto __obf_state_1058_89;
				}
				goto IL_101c;
			__obf_state_1058_49:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).OverPressure));
				goto IL_091e;
			__obf_state_1058_144:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).RemainTimesIncreasement));
				goto IL_141c;
			__obf_state_1058_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).IncreasePressure));
				goto IL_0cf5;
			__obf_state_1058_152:
				if (valueCase_ == (ValueOneofCase)(2107430259 ^ 0x7D9CD543))
				{
					goto __obf_state_1058_101;
				}
				goto IL_1585;
			__obf_state_1058_106:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(154))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).GainRandomChessBeforeStart));
				goto IL_0c44;
			__obf_state_1058_85:
				{
					if (valueCase_ == (ValueOneofCase)16)
					{
						goto __obf_state_1058_102;
					}
					goto IL_0877;
				}
			IL_2126:
				goto __obf_state_1058_4;
			IL_0a02:
				goto __obf_state_1058_34;
			IL_0d62:
				goto __obf_state_1058_133;
			IL_1362:
				goto __obf_state_1058_90;
			IL_0e39:
				goto __obf_state_1058_19;
			IL_141c:
				goto __obf_state_1058_61;
			IL_0a23:
				goto __obf_state_1058_72;
			IL_1b85:
				goto __obf_state_1058_39;
			IL_0576:
				goto __obf_state_1058_38;
			IL_09b6:
				goto __obf_state_1058_53;
			IL_0d00:
				goto __obf_state_1058_98;
			IL_0d21:
				goto __obf_state_1058_79;
			IL_12ad:
				goto __obf_state_1058_85;
			IL_07e9:
				goto __obf_state_1058_1;
			IL_1d26:
				goto __obf_state_1058_71;
			IL_0687:
				goto __obf_state_1058_55;
			IL_0ac4:
				goto __obf_state_1058_153;
			IL_11d4:
				goto __obf_state_1058_152;
			IL_203d:
				goto __obf_state_1058_81;
			IL_1e7f:
				goto __obf_state_1058_3;
			IL_1157:
				goto __obf_state_1058_6;
			IL_101c:
				goto __obf_state_1058_130;
			IL_0cf5:
				goto __obf_state_1058_69;
			IL_1680:
				goto __obf_state_1058_105;
			IL_1162:
				goto __obf_state_1058_30;
			IL_1027:
				goto __obf_state_1058_47;
			IL_039e:
				goto __obf_state_1058_27;
			IL_0a0d:
				goto __obf_state_1058_9;
			IL_1961:
				goto __obf_state_1058_137;
			IL_091e:
				goto __obf_state_1058_21;
			IL_20da:
				goto __obf_state_1058_148;
			IL_0c9b:
				goto __obf_state_1058_44;
			IL_1816:
				goto __obf_state_1058_5;
			IL_1c33:
				goto __obf_state_1058_58;
			IL_1585:
				goto __obf_state_1058_64;
			IL_1a04:
				goto __obf_state_1058_112;
			IL_157a:
				goto __obf_state_1058_66;
			IL_14fd:
				goto __obf_state_1058_131;
			IL_1062:
				goto __obf_state_1058_63;
			IL_0603:
				goto __obf_state_1058_124;
			IL_1bb0:
				goto __obf_state_1058_126;
			IL_1faf:
				goto __obf_state_1058_31;
			IL_0bb7:
				goto __obf_state_1058_32;
			IL_1ff0:
				goto __obf_state_1058_92;
			IL_0c44:
				goto __obf_state_1058_83;
			IL_0877:
				goto __obf_state_1058_147;
			IL_0882:
				goto __obf_state_1058_23;
			IL_09f7:
				goto __obf_state_1058_149;
			IL_1c49:
				goto __obf_state_1058_141;
			IL_11df:
				goto __obf_state_1058_91;
			IL_07f4:
				goto __obf_state_1058_78;
			IL_136d:
				goto __obf_state_1058_136;
			IL_0b3f:
				goto __obf_state_1058_45;
			IL_1411:
				goto __obf_state_1058_43;
			IL_13f0:
				goto __obf_state_1058_99;
			IL_0ebf:
				goto __obf_state_1058_20;
			IL_0438:
				goto __obf_state_1058_97;
			IL_02aa:
				goto __obf_state_1058_16;
			IL_1d10:
				goto __obf_state_1058_56;
			IL_1fba:
				goto __obf_state_1058_115;
			IL_201c:
				goto __obf_state_1058_150;
			IL_0840:
				goto __obf_state_1058_88;
			IL_1c83:
				goto __obf_state_1058_110;
			IL_09ab:
				goto __obf_state_1058_96;
			IL_0dc7:
				goto __obf_state_1058_142;
			IL_1427:
				goto __obf_state_1058_51;
			IL_14e7:
				goto __obf_state_1058_113;
			IL_0b34:
				goto __obf_state_1058_138;
			IL_1c8e:
				goto __obf_state_1058_70;
			IL_033c:
				goto __obf_state_1058_108;
			IL_2032:
				goto __obf_state_1058_36;
			IL_1936:
				goto __obf_state_1058_26;
			IL_1dea:
				goto __obf_state_1058_52;
			IL_20e5:
				goto __obf_state_1058_84;
			IL_0c13:
				goto __obf_state_1058_95;
			IL_2011:
				goto __obf_state_1058_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 51;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 100:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardExtra))))));
					goto IL_0a82;
				case 55:
					if (valueCase_ == (ValueOneofCase)(10))
					{
						num = 110;
						continue;
					}
					goto IL_07b7;
				case 73:
					if (valueCase_ == (ValueOneofCase)32)
					{
						num = 16;
						continue;
					}
					goto IL_12c5;
				case 72:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AddRandomStatusFromList))));
					goto IL_0a77;
				case 52:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).DisableSchedule))));
					goto IL_0284;
				case 85:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((982239153), (-982239091)))
					{
						num = 93;
						continue;
					}
					goto IL_0a2d;
				case 66:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).PreviewOpponentInfo))))));
					goto IL_1a35;
				case 32:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).RemainTimesIncreasement));
					goto IL_1ce2;
				case 104:
					if (valueCase_ == (ValueOneofCase)(29))
					{
						num = 120;
						continue;
					}
					goto IL_02f0;
				case 50:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MustNotFollowSchedule));
					goto IL_0d65;
				case 46:
					if (_unknownFields != null)
					{
						num = 126;
						continue;
					}
					break;
				case 117:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).IncreasePressure));
					goto IL_0e50;
				case 23:
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 102;
						continue;
					}
					goto IL_09a4;
				case 107:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ReducePressurePill));
					goto IL_1a63;
				case 57:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((597055633), (597055631)))
					{
						num = 121;
						continue;
					}
					goto IL_1889;
				case 37:
					if (valueCase_ == (ValueOneofCase)(19))
					{
						num = 64;
						continue;
					}
					goto IL_0c0a;
				case 27:
					if (valueCase_ == (ValueOneofCase)(44))
					{
						num = 60;
						continue;
					}
					goto IL_15bc;
				case 8:
					if (valueCase_ == (ValueOneofCase)73)
					{
						num = 11;
						continue;
					}
					goto IL_0deb;
				case 79:
					if (valueCase_ == (ValueOneofCase)(26))
					{
						num = 135;
						continue;
					}
					goto IL_0a22;
				case 127:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).TraningExralPercentModification));
					goto IL_0ca6;
				case 4:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MemoryCardAura));
					goto IL_0ecd;
				case 58:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveDisposable))))));
					goto IL_1714;
				case 89:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardRarity));
					goto IL_1c45;
				case 61:
					if (valueCase_ == (ValueOneofCase)9)
					{
						num = 119;
						continue;
					}
					goto IL_197e;
				case 82:
					if (valueCase_ == (ValueOneofCase)57)
					{
						num = 136;
						continue;
					}
					goto IL_1ced;
				case 141:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-246486711), (-246486657)))
					{
						num = 107;
						continue;
					}
					goto IL_1a63;
				case 128:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleFailCompensation))));
					goto IL_1570;
				case 12:
					if (valueCase_ == (ValueOneofCase)56)
					{
						num = 21;
						continue;
					}
					goto IL_08d3;
				case 14:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).GainChessBeforeStart));
					goto IL_1989;
				case 15:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-239410172), (-239410129)))
					{
						num = 18;
						continue;
					}
					goto IL_0b12;
				case 62:
					if (valueCase_ == (ValueOneofCase)8)
					{
						num = 29;
						continue;
					}
					goto IL_1210;
				default:
					num2 = 0;
					if (valueCase_ == (ValueOneofCase)(33))
					{
						num = 50;
						continue;
					}
					goto IL_0d65;
				case 90:
					if (valueCase_ == (ValueOneofCase)(39))
					{
						num = 10;
						continue;
					}
					goto IL_0663;
				case 88:
					if (valueCase_ == (ValueOneofCase)37)
					{
						num = 139;
						continue;
					}
					goto IL_0bc3;
				case 60:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ScriptCompleteFavorabilityModification))))));
					goto IL_15bc;
				case 99:
					if (valueCase_ == (ValueOneofCase)28)
					{
						num = 54;
						continue;
					}
					goto IL_0984;
				case 80:
					if (valueCase_ == (ValueOneofCase)(31))
					{
						num = 78;
						continue;
					}
					goto IL_1b74;
				case 33:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).GainMercenaryBeforeStart))))));
					goto IL_031b;
				case 2:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 52;
						continue;
					}
					goto IL_0284;
				case 138:
					if (valueCase_ == (ValueOneofCase)5)
					{
						num = 58;
						continue;
					}
					goto IL_1714;
				case 65:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardWeeklyFreeUpgrade))));
					goto IL_0fb3;
				case 11:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).TeamMateProbModifyReward));
					goto IL_0deb;
				case 24:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((2100353460), (2100353423)))
					{
						num = 3;
						continue;
					}
					goto IL_02fb;
				case 63:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyTeamStats));
					goto IL_1c3a;
				case 125:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).IAmFree));
					goto IL_13d6;
				case 3:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).DateDay))));
					goto IL_02fb;
				case 18:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleResultExtraChessCard));
					goto IL_0b12;
				case 9:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveGuestAssistEffect));
					goto IL_10d4;
				case 139:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AddStageStory))));
					goto IL_0bc3;
				case 67:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).FishingEffect))));
					goto IL_08e9;
				case 101:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).StockInvestmentEffect));
					goto IL_0d3f;
				case 13:
					if (valueCase_ == (ValueOneofCase)(70))
					{
						num = 17;
						continue;
					}
					goto IL_0d34;
				case 151:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).IAmFreeByStory))));
					goto IL_0f5e;
				case 22:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MustNoBattle))));
					goto IL_105d;
				case 109:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ScheduleAddCard));
					goto IL_0b07;
				case 121:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).IntelExtraCountInfo))));
					goto IL_1889;
				case 96:
					if (valueCase_ == (ValueOneofCase)(65))
					{
						num = 9;
						continue;
					}
					goto IL_10d4;
				case 97:
					if (valueCase_ == (ValueOneofCase)(69))
					{
						num = 118;
						continue;
					}
					goto IL_0a38;
				case 108:
					if (valueCase_ == (ValueOneofCase)(61))
					{
						num = 92;
						continue;
					}
					goto IL_08ad;
				case 64:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AddOrRemoveStatus))));
					goto IL_0c0a;
				case 129:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).GainRandomChessBeforeStart))));
					goto IL_15c7;
				case 5:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopRefreshPTDecreasement));
					goto IL_123b;
				case 47:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ScheduleStressModification));
					goto IL_094a;
				case 150:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyScheduleReward))));
					goto IL_11c4;
				case 146:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).PleasantVirtueModification));
					goto IL_154a;
				case 44:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleResultRewardModification));
					goto IL_1126;
				case 54:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).SpecialityModification))));
					goto IL_0984;
				case 118:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).NightBattle))));
					goto IL_0a38;
				case 6:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MemoryCardInit));
					goto IL_03e6;
				case 119:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraRewardCondition));
					goto IL_197e;
				case 134:
					if (valueCase_ == (ValueOneofCase)23)
					{
						num = 150;
						continue;
					}
					goto IL_11c4;
				case 102:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).OverPressure));
					goto IL_09a4;
				case 48:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 112;
						continue;
					}
					goto IL_1a99;
				case 103:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MustScheduleOnly))));
					goto IL_053f;
				case 69:
					if (valueCase_ == (ValueOneofCase)38)
					{
						num = 151;
						continue;
					}
					goto IL_0f5e;
				case 41:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveExralPercentModification))));
					goto IL_02ca;
				case 105:
					if (valueCase_ == (ValueOneofCase)13)
					{
						num = 89;
						continue;
					}
					goto IL_1c45;
				case 40:
					if (valueCase_ == (ValueOneofCase)60)
					{
						num = 125;
						continue;
					}
					goto IL_13d6;
				case 122:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).GainCellBoxBeforeStart))));
					goto IL_177e;
				case 147:
					if (valueCase_ == (ValueOneofCase)(2107430259 ^ 0x7D9CD543))
					{
						num = 33;
						continue;
					}
					goto IL_031b;
				case 116:
					if (valueCase_ == (ValueOneofCase)(22))
					{
						num = 109;
						continue;
					}
					goto IL_0b07;
				case 140:
					if (valueCase_ == (ValueOneofCase)(35))
					{
						num = 4;
						continue;
					}
					goto IL_0ecd;
				case 95:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-2142949513), (1299177083)))
					{
						num = 36;
						continue;
					}
					goto IL_13cb;
				case 74:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).TeamLiveTrainProbModifyReward));
					goto IL_0fa8;
				case 77:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleSkill))));
					goto IL_0842;
				case 25:
					if (valueCase_ == (ValueOneofCase)76)
					{
						num = 41;
						continue;
					}
					goto IL_02ca;
				case 68:
					if (valueCase_ == (ValueOneofCase)7)
					{
						num = 56;
						continue;
					}
					goto IL_187e;
				case 130:
					if (valueCase_ == (ValueOneofCase)(25))
					{
						num = 22;
						continue;
					}
					goto IL_105d;
				case 1:
					if (valueCase_ == (ValueOneofCase)(0x663CB294 ^ 1715253903))
					{
						num = 127;
						continue;
					}
					goto IL_0ca6;
				case 131:
					if (valueCase_ == (ValueOneofCase)(21))
					{
						num = 47;
						continue;
					}
					goto IL_094a;
				case 135:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyScheduleCharacterAttr));
					goto IL_0a22;
				case 94:
					if (valueCase_ == (ValueOneofCase)(63))
					{
						num = 35;
						continue;
					}
					goto IL_1894;
				case 153:
					if (valueCase_ == (ValueOneofCase)(53))
					{
						num = 32;
						continue;
					}
					goto IL_1ce2;
				case 86:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyStatusTime));
					goto IL_0bff;
				case 28:
					if (valueCase_ == (ValueOneofCase)(42))
					{
						num = 44;
						continue;
					}
					goto IL_1126;
				case 16:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AuraCopyStatusWhenGetNewFromOther))));
					goto IL_12c5;
				case 30:
					if (valueCase_ == (ValueOneofCase)(52))
					{
						num = 122;
						continue;
					}
					goto IL_177e;
				case 76:
					if (valueCase_ == (ValueOneofCase)66)
					{
						num = 128;
						continue;
					}
					goto IL_1570;
				case 87:
					if (valueCase_ == (ValueOneofCase)16)
					{
						num = 77;
						continue;
					}
					goto IL_0842;
				case 145:
					if (valueCase_ == (ValueOneofCase)(24))
					{
						num = 86;
						continue;
					}
					goto IL_0bff;
				case 110:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).CopyStatus));
					goto IL_07b7;
				case 111:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardPrice));
					goto IL_1167;
				case 34:
					if (valueCase_ == (ValueOneofCase)36)
					{
						num = 20;
						continue;
					}
					goto IL_16fe;
				case 21:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraLiveId));
					goto IL_08d3;
				case 43:
					if (valueCase_ == (ValueOneofCase)(20))
					{
						num = 72;
						continue;
					}
					goto IL_0a77;
				case 38:
					if (valueCase_ == (ValueOneofCase)(67))
					{
						num = 101;
						continue;
					}
					goto IL_0d3f;
				case 42:
					if (valueCase_ == (ValueOneofCase)72)
					{
						num = 26;
						continue;
					}
					goto IL_0445;
				case 17:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraArrangement))))));
					goto IL_0d34;
				case 81:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).GossipTogether));
					goto IL_0801;
				case 31:
					if (valueCase_ == (ValueOneofCase)(12))
					{
						num = 111;
						continue;
					}
					goto IL_1167;
				case 106:
					if (valueCase_ == (ValueOneofCase)47)
					{
						num = 5;
						continue;
					}
					goto IL_123b;
				case 120:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatPressureDecreaseModification))));
					goto IL_02f0;
				case 35:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).HealingMeeting))));
					goto IL_1894;
				case 10:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardBatchBuyDiscount));
					goto IL_0663;
				case 114:
					if (valueCase_ == (ValueOneofCase)(68))
					{
						num = 81;
						continue;
					}
					goto IL_0801;
				case 36:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveMemmerCount));
					goto IL_13cb;
				case 84:
					if (valueCase_ == (ValueOneofCase)(49))
					{
						num = 124;
						continue;
					}
					goto IL_1858;
				case 92:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AddStatusEffetInfo))));
					goto IL_08ad;
				case 70:
					if (valueCase_ == (ValueOneofCase)55)
					{
						num = 45;
						continue;
					}
					goto IL_05a0;
				case 20:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).SetStoryVariable))));
					goto IL_16fe;
				case 148:
					if (valueCase_ == (ValueOneofCase)(71))
					{
						num = 65;
						continue;
					}
					goto IL_0fb3;
				case 144:
					if (valueCase_ == (ValueOneofCase)(41))
					{
						num = 19;
						continue;
					}
					goto IL_08a2;
				case 149:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 63;
						continue;
					}
					goto IL_1c3a;
				case 137:
					if (valueCase_ == (ValueOneofCase)18)
					{
						num = 49;
						continue;
					}
					goto IL_1297;
				case 7:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AddNumericSkill));
					goto IL_0658;
				case 132:
					if (valueCase_ == (ValueOneofCase)34)
					{
						num = 6;
						continue;
					}
					goto IL_03e6;
				case 98:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 117;
						continue;
					}
					goto IL_0e50;
				case 133:
					if (valueCase_ == (ValueOneofCase)(14))
					{
						num = 59;
						continue;
					}
					goto IL_10b4;
				case 0:
					if (valueCase_ == (ValueOneofCase)(58))
					{
						num = 146;
						continue;
					}
					goto IL_154a;
				case 126:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 45:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatClearNegtiveStatus));
					goto IL_05a0;
				case 19:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopInitLevel));
					goto IL_08a2;
				case 91:
					if (valueCase_ == (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
					{
						num = 100;
						continue;
					}
					goto IL_0a82;
				case 115:
					if (valueCase_ == (ValueOneofCase)75)
					{
						num = 103;
						continue;
					}
					goto IL_053f;
				case 29:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MustBattle))));
					goto IL_1210;
				case 56:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatDisposable));
					goto IL_187e;
				case 112:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).TrainDisposable));
					goto IL_1a99;
				case 78:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AuraCopyStatusWhenGetNewToOther));
					goto IL_1b74;
				case 83:
					if (valueCase_ == (ValueOneofCase)51)
					{
						num = 129;
						continue;
					}
					goto IL_15c7;
				case 113:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((568831901), (568831959)))
					{
						num = 74;
						continue;
					}
					goto IL_0fa8;
				case 59:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardGroup));
					goto IL_10b4;
				case 26:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardUpgradeExtraTimes))));
					goto IL_0445;
				case 152:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 123;
						continue;
					}
					goto IL_041f;
				case 75:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-1358065151), (-1358065105)))
					{
						num = 66;
						continue;
					}
					goto IL_1a35;
				case 53:
					if (valueCase_ == (ValueOneofCase)17)
					{
						num = 7;
						continue;
					}
					goto IL_0658;
				case 143:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardUpgradeCostModification))))));
					goto IL_1306;
				case 136:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).OversleepEffect));
					goto IL_1ced;
				case 93:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).PressureBlastTrigger))));
					goto IL_0a2d;
				case 123:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MustSchedule))));
					goto IL_041f;
				case 39:
					if (valueCase_ == (ValueOneofCase)64)
					{
						num = 67;
						continue;
					}
					goto IL_08e9;
				case 49:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).EnemyP1ExtraSkill))));
					goto IL_1297;
				case 71:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((204414885), (71198922)))
					{
						num = 14;
						continue;
					}
					goto IL_1989;
				case 124:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CultivationEffectBase)(this)).GainObjBeforeStart));
					goto IL_1858;
				case 142:
					{
						if (valueCase_ == (ValueOneofCase)(40))
						{
							num = 143;
							continue;
						}
						goto IL_1306;
					}
					IL_1210:
					num = 141;
					continue;
					IL_1306:
					num = 152;
					continue;
					IL_1a35:
					num = 37;
					continue;
					IL_0b12:
					num = 2;
					continue;
					IL_041f:
					num = 62;
					continue;
					IL_1989:
					num = 68;
					continue;
					IL_08d3:
					num = 46;
					continue;
					IL_10b4:
					num = 31;
					continue;
					IL_1570:
					num = 145;
					continue;
					IL_0658:
					num = 106;
					continue;
					IL_07b7:
					num = 53;
					continue;
					IL_1297:
					num = 148;
					continue;
					IL_0a2d:
					num = 69;
					continue;
					IL_08a2:
					num = 116;
					continue;
					IL_1ced:
					num = 137;
					continue;
					IL_05a0:
					num = 1;
					continue;
					IL_1858:
					num = 153;
					continue;
					IL_197e:
					num = 48;
					continue;
					IL_1c45:
					num = 82;
					continue;
					IL_0801:
					num = 105;
					continue;
					IL_0445:
					num = 12;
					continue;
					IL_1714:
					num = 71;
					continue;
					IL_0ecd:
					num = 132;
					continue;
					IL_16fe:
					num = 24;
					continue;
					IL_1167:
					num = 30;
					continue;
					IL_0ca6:
					num = 38;
					continue;
					IL_0284:
					num = 115;
					continue;
					IL_0a22:
					num = 104;
					continue;
					IL_0bff:
					num = 70;
					continue;
					IL_1894:
					num = 85;
					continue;
					IL_0deb:
					num = 39;
					continue;
					IL_0a77:
					num = 130;
					continue;
					IL_15bc:
					num = 8;
					continue;
					IL_187e:
					num = 134;
					continue;
					IL_0842:
					num = 73;
					continue;
					IL_0fa8:
					num = 79;
					continue;
					IL_13cb:
					num = 25;
					continue;
					IL_0c0a:
					num = 83;
					continue;
					IL_177e:
					num = 40;
					continue;
					IL_1889:
					num = 75;
					continue;
					IL_02ca:
					num = 149;
					continue;
					IL_1a63:
					num = 61;
					continue;
					IL_053f:
					num = 43;
					continue;
					IL_1a99:
					num = 94;
					continue;
					IL_12c5:
					num = 113;
					continue;
					IL_03e6:
					num = 99;
					continue;
					IL_1126:
					num = 80;
					continue;
					IL_154a:
					num = 34;
					continue;
					IL_11c4:
					num = 55;
					continue;
					IL_094a:
					num = 90;
					continue;
					IL_123b:
					num = 97;
					continue;
					IL_15c7:
					num = 28;
					continue;
					IL_09a4:
					num = 142;
					continue;
					IL_08ad:
					num = 133;
					continue;
					IL_0a38:
					num = 23;
					continue;
					IL_0e50:
					num = 87;
					continue;
					IL_0b07:
					num = 91;
					continue;
					IL_105d:
					num = 131;
					continue;
					IL_0f5e:
					num = 144;
					continue;
					IL_0d34:
					num = 88;
					continue;
					IL_0d3f:
					num = 0;
					continue;
					IL_08e9:
					num = 57;
					continue;
					IL_10d4:
					num = 42;
					continue;
					IL_13d6:
					num = 140;
					continue;
					IL_1c3a:
					num = 96;
					continue;
					IL_02fb:
					num = 98;
					continue;
					IL_0fb3:
					num = 95;
					continue;
					IL_0d65:
					num = 84;
					continue;
					IL_031b:
					num = 15;
					continue;
					IL_1b74:
					num = 114;
					continue;
					IL_0a82:
					num = 108;
					continue;
					IL_0984:
					num = 147;
					continue;
					IL_02f0:
					num = 27;
					continue;
					IL_0bc3:
					num = 76;
					continue;
					IL_0663:
					num = 13;
					continue;
					IL_1ce2:
					num = 138;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CultivationEffectBase other)
		{
			if (other == null)
			{
				return;
			}
			int num = 175;
			while (true)
			{
				switch (num)
				{
				case 15:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardWeeklyFreeUpgrade = (Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(new ChessCardWeeklyFreeUpgrade());
					goto IL_1670;
				case 71:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatDisposable = (Cfg.Commoneffect.NightChatDisposable)(new NightChatDisposable());
					goto IL_25b5;
				case 2:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).TeamMateProbModifyReward = (Cfg.Commoneffect.TeamMateProbModifyReward)(new TeamMateProbModifyReward());
					goto IL_0e99;
				case 107:
					((Cfg.Commoneffect.PreviewOpponentInfo)(((Cfg.Commoneffect.CultivationEffectBase)(this)).PreviewOpponentInfo)).MergeFrom((Cfg.Commoneffect.PreviewOpponentInfo)(((Cfg.Commoneffect.CultivationEffectBase)(other)).PreviewOpponentInfo));
					goto IL_11b3;
				case 4:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyScheduleCharacterAttr = (Cfg.Commoneffect.ModifyScheduleCharacterAttr)(new ModifyScheduleCharacterAttr());
					goto IL_1d8a;
				case 52:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveMemmerCount == null)
					{
						num = 53;
						break;
					}
					goto IL_1598;
				case 19:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).AuraCopyStatusWhenGetNewFromOther = (Cfg.Commoneffect.AuraCopyStatusWhenGetNewFromOther)(new AuraCopyStatusWhenGetNewFromOther());
					goto IL_0b07;
				case 179:
					((Cfg.Commoneffect.OversleepEffect)(((Cfg.Commoneffect.CultivationEffectBase)(this)).OversleepEffect)).MergeFrom((Cfg.Commoneffect.OversleepEffect)(((Cfg.Commoneffect.CultivationEffectBase)(other)).OversleepEffect));
					goto IL_11b3;
				case 60:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyStatusTime = (Cfg.Commoneffect.ModifyStatusTime)(new ModifyStatusTime());
					goto IL_18ae;
				case 225:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).PressureBlastTrigger == null)
					{
						num = 205;
						break;
					}
					goto IL_14ac;
				case 77:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardUpgradeCostModification = (Cfg.Commoneffect.ChessCardUpgradeCostModification)(new ChessCardUpgradeCostModification());
					goto IL_0742;
				case 194:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleSkill == null)
					{
						num = 189;
						break;
					}
					goto IL_09f2;
				case 75:
					((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(((Cfg.Commoneffect.CultivationEffectBase)(this)).TeamLiveTrainProbModifyReward)).MergeFrom((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(((Cfg.Commoneffect.CultivationEffectBase)(other)).TeamLiveTrainProbModifyReward));
					goto IL_11b3;
				case 55:
					((Cfg.Commoneffect.SpecialityModification)(((Cfg.Commoneffect.CultivationEffectBase)(this)).SpecialityModification)).MergeFrom((Cfg.Commoneffect.SpecialityModification)(((Cfg.Commoneffect.CultivationEffectBase)(other)).SpecialityModification));
					goto IL_11b3;
				case 219:
					((Cfg.Commoneffect.ModifyStatusTime)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyStatusTime)).MergeFrom((Cfg.Commoneffect.ModifyStatusTime)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ModifyStatusTime));
					goto IL_11b3;
				case 118:
					((Cfg.Commoneffect.ScheduleAddCard)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ScheduleAddCard)).MergeFrom((Cfg.Commoneffect.ScheduleAddCard)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ScheduleAddCard));
					goto IL_11b3;
				case 46:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).MustSchedule = (Cfg.Commoneffect.MustSchedule)(new MustSchedule());
					goto IL_11a8;
				case 16:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).RemainTimesIncreasement == null)
					{
						num = 92;
						break;
					}
					goto IL_1764;
				case 25:
					((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardWeeklyFreeUpgrade)).MergeFrom((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ChessCardWeeklyFreeUpgrade));
					goto IL_11b3;
				case 152:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyScheduleReward = (Cfg.Commoneffect.ModifyScheduleReward)(new ModifyScheduleReward());
					goto IL_04e3;
				case 91:
					((Cfg.Commoneffect.GainMercenaryBeforeStart)(((Cfg.Commoneffect.CultivationEffectBase)(this)).GainMercenaryBeforeStart)).MergeFrom((Cfg.Commoneffect.GainMercenaryBeforeStart)(((Cfg.Commoneffect.CultivationEffectBase)(other)).GainMercenaryBeforeStart));
					goto IL_11b3;
				case 22:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).AddStageStory == null)
					{
						num = 93;
						break;
					}
					goto IL_2222;
				case 130:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).GainCellBoxBeforeStart = (Cfg.Commoneffect.GainCellBoxBeforeStart)(new GainCellBoxBeforeStart());
					goto IL_1118;
				case 204:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).StockInvestmentEffect = (Cfg.Commoneffect.StockInvestmentEffect)(new StockInvestmentEffect());
					goto IL_0caa;
				case 208:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).MustScheduleOnly = (Cfg.Commoneffect.MustScheduleOnly)(new MustScheduleOnly());
					goto IL_138a;
				case 193:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).TrainDisposable == null)
					{
						num = 69;
						break;
					}
					goto IL_1f15;
				case 192:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardUpgradeExtraTimes = (Cfg.Commoneffect.ChessCardUpgradeExtraTimes)(new ChessCardUpgradeExtraTimes());
					goto IL_1aeb;
				case 170:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).FishingEffect = (Cfg.Commoneffect.FishingEffect)(new FishingEffect());
					goto IL_1d3e;
				case 31:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).ReducePressurePill == null)
					{
						num = 89;
						break;
					}
					goto IL_07f5;
				case 10:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraRewardCondition == null)
					{
						num = 161;
						break;
					}
					goto IL_237c;
				case 221:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardPrice == null)
					{
						num = 164;
						break;
					}
					goto IL_1b3b;
				case 218:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).AddNumericSkill = (Cfg.Commoneffect.AddNumericSkill)(new AddNumericSkill());
					goto IL_0dda;
				case 153:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).MemoryCardAura == null)
					{
						num = 121;
						break;
					}
					goto IL_06a2;
				case 17:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraLiveId = (Cfg.Commoneffect.ExtraLiveId)(new ExtraLiveId());
					goto IL_176f;
				case 66:
					((Cfg.Commoneffect.NightChatDisposable)(((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatDisposable)).MergeFrom((Cfg.Commoneffect.NightChatDisposable)(((Cfg.Commoneffect.CultivationEffectBase)(other)).NightChatDisposable));
					goto IL_11b3;
				case 187:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).SpecialityModification == null)
					{
						num = 165;
						break;
					}
					goto IL_11fd;
				case 190:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).IAmFree == null)
					{
						num = 109;
						break;
					}
					goto IL_219c;
				case 51:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).CopyStatus == null)
					{
						num = 203;
						break;
					}
					goto IL_0f2f;
				case 32:
					((Cfg.Commoneffect.TrainDisposable)(((Cfg.Commoneffect.CultivationEffectBase)(this)).TrainDisposable)).MergeFrom((Cfg.Commoneffect.TrainDisposable)(((Cfg.Commoneffect.CultivationEffectBase)(other)).TrainDisposable));
					goto IL_11b3;
				case 164:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardPrice = (Cfg.Commoneffect.ShopCardPrice)(new ShopCardPrice());
					goto IL_1b3b;
				case 104:
					((Cfg.Commoneffect.GainChessBeforeStart)(((Cfg.Commoneffect.CultivationEffectBase)(this)).GainChessBeforeStart)).MergeFrom((Cfg.Commoneffect.GainChessBeforeStart)(((Cfg.Commoneffect.CultivationEffectBase)(other)).GainChessBeforeStart));
					goto IL_11b3;
				case 43:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).MustBattle == null)
					{
						num = 112;
						break;
					}
					goto IL_15a3;
				case 50:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatDisposable == null)
					{
						num = 71;
						break;
					}
					goto IL_25b5;
				case 29:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardRarity == null)
					{
						num = 181;
						break;
					}
					goto IL_110d;
				case 167:
					((Cfg.Commoneffect.TeamMateProbModifyReward)(((Cfg.Commoneffect.CultivationEffectBase)(this)).TeamMateProbModifyReward)).MergeFrom((Cfg.Commoneffect.TeamMateProbModifyReward)(((Cfg.Commoneffect.CultivationEffectBase)(other)).TeamMateProbModifyReward));
					goto IL_11b3;
				case 26:
					((Cfg.Commoneffect.BattleFailCompensation)(((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleFailCompensation)).MergeFrom((Cfg.Commoneffect.BattleFailCompensation)(((Cfg.Commoneffect.CultivationEffectBase)(other)).BattleFailCompensation));
					goto IL_11b3;
				case 206:
					((Cfg.Commoneffect.MustNotFollowSchedule)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MustNotFollowSchedule)).MergeFrom((Cfg.Commoneffect.MustNotFollowSchedule)(((Cfg.Commoneffect.CultivationEffectBase)(other)).MustNotFollowSchedule));
					goto IL_11b3;
				case 147:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).AddStatusEffetInfo = (Cfg.Commoneffect.AddStatusEffetInfo)(new AddStatusEffetInfo());
					goto IL_0cb5;
				case 228:
					((Cfg.Commoneffect.LiveGuestAssistEffect)(((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveGuestAssistEffect)).MergeFrom((Cfg.Commoneffect.LiveGuestAssistEffect)(((Cfg.Commoneffect.CultivationEffectBase)(other)).LiveGuestAssistEffect));
					goto IL_11b3;
				case 215:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardGroup == null)
					{
						num = 49;
						break;
					}
					goto IL_15e8;
				case 158:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ScheduleAddCard = (Cfg.Commoneffect.ScheduleAddCard)(new ScheduleAddCard());
					goto IL_1ed4;
				case 100:
					((Cfg.Commoneffect.ChessCardUpgradeCostModification)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardUpgradeCostModification)).MergeFrom((Cfg.Commoneffect.ChessCardUpgradeCostModification)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ChessCardUpgradeCostModification));
					goto IL_11b3;
				case 216:
					((Cfg.Commoneffect.HealingMeeting)(((Cfg.Commoneffect.CultivationEffectBase)(this)).HealingMeeting)).MergeFrom((Cfg.Commoneffect.HealingMeeting)(((Cfg.Commoneffect.CultivationEffectBase)(other)).HealingMeeting));
					goto IL_11b3;
				case 162:
					((Cfg.Commoneffect.LiveDisposable)(((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveDisposable)).MergeFrom((Cfg.Commoneffect.LiveDisposable)(((Cfg.Commoneffect.CultivationEffectBase)(other)).LiveDisposable));
					goto IL_11b3;
				case 9:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).AddOrRemoveStatus = (Cfg.Commoneffect.AddOrRemoveStatus)(new AddOrRemoveStatus());
					goto IL_1446;
				case 98:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraLiveId == null)
					{
						num = 17;
						break;
					}
					goto IL_176f;
				case 39:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).IncreasePressure == null)
					{
						num = 62;
						break;
					}
					goto IL_0e64;
				case 99:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).NightBattle = (Cfg.Commoneffect.NightBattle)(new NightBattle());
					goto IL_0c38;
				case 113:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).TraningExralPercentModification == null)
					{
						num = 163;
						break;
					}
					goto IL_2080;
				case 70:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).MustNotFollowSchedule == null)
					{
						num = 58;
						break;
					}
					goto IL_08dc;
				case 65:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).SetStoryVariable == null)
					{
						num = 82;
						break;
					}
					goto IL_25d5;
				case 83:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).AuraCopyStatusWhenGetNewToOther == null)
					{
						num = 21;
						break;
					}
					goto IL_1e99;
				case 59:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardBatchBuyDiscount == null)
					{
						num = 217;
						break;
					}
					goto IL_0ea4;
				case 101:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).GainChessBeforeStart = (Cfg.Commoneffect.GainChessBeforeStart)(new GainChessBeforeStart());
					goto IL_1650;
				case 210:
					((Cfg.Commoneffect.ScriptCompleteFavorabilityModification)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ScriptCompleteFavorabilityModification)).MergeFrom((Cfg.Commoneffect.ScriptCompleteFavorabilityModification)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ScriptCompleteFavorabilityModification));
					goto IL_11b3;
				case 183:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleResultExtraChessCard = (Cfg.Commoneffect.BattleResultExtraChessCard)(new BattleResultExtraChessCard());
					goto IL_0697;
				case 150:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).AddNumericSkill == null)
					{
						num = 218;
						break;
					}
					goto IL_0dda;
				case 133:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveGuestAssistEffect == null)
					{
						num = 74;
						break;
					}
					goto IL_1d74;
				case 146:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).DisableSchedule == null)
					{
						num = 132;
						break;
					}
					goto IL_05c8;
				case 154:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).MustNoBattle = (Cfg.Commoneffect.MustNoBattle)(new MustNoBattle());
					goto IL_0d45;
				case 173:
					((Cfg.Commoneffect.ModifyScheduleReward)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyScheduleReward)).MergeFrom((Cfg.Commoneffect.ModifyScheduleReward)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ModifyScheduleReward));
					goto IL_11b3;
				case 97:
					((Cfg.Commoneffect.ChessCardBatchBuyDiscount)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardBatchBuyDiscount)).MergeFrom((Cfg.Commoneffect.ChessCardBatchBuyDiscount)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ChessCardBatchBuyDiscount));
					goto IL_11b3;
				case 149:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).TeamLiveTrainProbModifyReward == null)
					{
						num = 227;
						break;
					}
					goto IL_1645;
				case 212:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).OverPressure = (Cfg.Commoneffect.OverPressure)(new OverPressure());
					goto IL_217c;
				case 44:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyStatusTime == null)
					{
						num = 60;
						break;
					}
					goto IL_18ae;
				case 121:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).MemoryCardAura = (Cfg.Commoneffect.MemoryCardAura)(new MemoryCardAura());
					goto IL_06a2;
				case 82:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).SetStoryVariable = (Cfg.Commoneffect.SetStoryVariable)(new SetStoryVariable());
					goto IL_25d5;
				case 110:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).HealingMeeting == null)
					{
						num = 202;
						break;
					}
					goto IL_153d;
				case 186:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).GainMercenaryBeforeStart == null)
					{
						num = 198;
						break;
					}
					goto IL_0dcf;
				case 86:
					((Cfg.Commoneffect.AuraCopyStatusWhenGetNewFromOther)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AuraCopyStatusWhenGetNewFromOther)).MergeFrom((Cfg.Commoneffect.AuraCopyStatusWhenGetNewFromOther)(((Cfg.Commoneffect.CultivationEffectBase)(other)).AuraCopyStatusWhenGetNewFromOther));
					goto IL_11b3;
				case 138:
					((Cfg.Commoneffect.AddNumericSkill)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AddNumericSkill)).MergeFrom((Cfg.Commoneffect.AddNumericSkill)(((Cfg.Commoneffect.CultivationEffectBase)(other)).AddNumericSkill));
					goto IL_11b3;
				case 112:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).MustBattle = (Cfg.Commoneffect.MustBattle)(new MustBattle());
					goto IL_15a3;
				case 174:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).GainRandomChessBeforeStart = (Cfg.Commoneffect.GainRandomChessBeforeStart)(new GainRandomChessBeforeStart());
					goto IL_1d33;
				case 123:
					((Cfg.Commoneffect.IAmFree)(((Cfg.Commoneffect.CultivationEffectBase)(this)).IAmFree)).MergeFrom((Cfg.Commoneffect.IAmFree)(((Cfg.Commoneffect.CultivationEffectBase)(other)).IAmFree));
					goto IL_11b3;
				case 122:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).FishingEffect == null)
					{
						num = 170;
						break;
					}
					goto IL_1d3e;
				case 159:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardUpgradeCostModification == null)
					{
						num = 77;
						break;
					}
					goto IL_0742;
				case 95:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).MustSchedule == null)
					{
						num = 46;
						break;
					}
					goto IL_11a8;
				case 142:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveDisposable = (Cfg.Commoneffect.LiveDisposable)(new LiveDisposable());
					goto IL_2322;
				case 28:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).MemoryCardInit == null)
					{
						num = 41;
						break;
					}
					goto IL_211a;
				case 57:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).OverPressure == null)
					{
						num = 212;
						break;
					}
					goto IL_217c;
				case 116:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatPressureDecreaseModification == null)
					{
						num = 223;
						break;
					}
					goto IL_255f;
				case 195:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).AuraCopyStatusWhenGetNewFromOther == null)
					{
						num = 19;
						break;
					}
					goto IL_0b07;
				case 94:
					((Cfg.Commoneffect.AddRandomStatusFromList)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AddRandomStatusFromList)).MergeFrom((Cfg.Commoneffect.AddRandomStatusFromList)(((Cfg.Commoneffect.CultivationEffectBase)(other)).AddRandomStatusFromList));
					goto IL_11b3;
				case 197:
					((Cfg.Commoneffect.ScheduleStressModification)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ScheduleStressModification)).MergeFrom((Cfg.Commoneffect.ScheduleStressModification)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ScheduleStressModification));
					goto IL_11b3;
				case 189:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleSkill = (Cfg.Commoneffect.BattleSkill)(new BattleSkill());
					goto IL_09f2;
				case 120:
					((Cfg.Commoneffect.LiveMemmerCount)(((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveMemmerCount)).MergeFrom((Cfg.Commoneffect.LiveMemmerCount)(((Cfg.Commoneffect.CultivationEffectBase)(other)).LiveMemmerCount));
					goto IL_11b3;
				case 53:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveMemmerCount = (Cfg.Commoneffect.LiveMemmerCount)(new LiveMemmerCount());
					goto IL_1598;
				case 143:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyScheduleReward == null)
					{
						num = 152;
						break;
					}
					goto IL_04e3;
				case 47:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).IAmFreeByStory == null)
					{
						num = 61;
						break;
					}
					goto IL_0d70;
				case 62:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).IncreasePressure = (Cfg.Commoneffect.IncreasePressure)(new IncreasePressure());
					goto IL_0e64;
				case 126:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).GainCellBoxBeforeStart == null)
					{
						num = 130;
						break;
					}
					goto IL_1118;
				case 61:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).IAmFreeByStory = (Cfg.Commoneffect.IAmFreeByStory)(new IAmFreeByStory());
					goto IL_0d70;
				case 67:
					((Cfg.Commoneffect.IncreasePressure)(((Cfg.Commoneffect.CultivationEffectBase)(this)).IncreasePressure)).MergeFrom((Cfg.Commoneffect.IncreasePressure)(((Cfg.Commoneffect.CultivationEffectBase)(other)).IncreasePressure));
					goto IL_11b3;
				case 141:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveDisposable == null)
					{
						num = 142;
						break;
					}
					goto IL_2322;
				case 185:
					((Cfg.Commoneffect.NightBattle)(((Cfg.Commoneffect.CultivationEffectBase)(this)).NightBattle)).MergeFrom((Cfg.Commoneffect.NightBattle)(((Cfg.Commoneffect.CultivationEffectBase)(other)).NightBattle));
					goto IL_11b3;
				case 131:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).AddRandomStatusFromList == null)
					{
						num = 48;
						break;
					}
					goto IL_0aad;
				case 14:
					((Cfg.Commoneffect.GainRandomChessBeforeStart)(((Cfg.Commoneffect.CultivationEffectBase)(this)).GainRandomChessBeforeStart)).MergeFrom((Cfg.Commoneffect.GainRandomChessBeforeStart)(((Cfg.Commoneffect.CultivationEffectBase)(other)).GainRandomChessBeforeStart));
					goto IL_11b3;
				case 181:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardRarity = (Cfg.Commoneffect.ShopCardRarity)(new ShopCardRarity());
					goto IL_110d;
				case 171:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardUpgradeExtraTimes == null)
					{
						num = 192;
						break;
					}
					goto IL_1aeb;
				case 163:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).TraningExralPercentModification = (Cfg.Commoneffect.TraningExralPercentModification)(new TraningExralPercentModification());
					goto IL_2080;
				case 129:
					((Cfg.Commoneffect.MustNoBattle)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MustNoBattle)).MergeFrom((Cfg.Commoneffect.MustNoBattle)(((Cfg.Commoneffect.CultivationEffectBase)(other)).MustNoBattle));
					goto IL_11b3;
				case 207:
					((Cfg.Commoneffect.DateDay)(((Cfg.Commoneffect.CultivationEffectBase)(this)).DateDay)).MergeFrom((Cfg.Commoneffect.DateDay)(((Cfg.Commoneffect.CultivationEffectBase)(other)).DateDay));
					goto IL_11b3;
				case 184:
					((Cfg.Commoneffect.AddStageStory)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AddStageStory)).MergeFrom((Cfg.Commoneffect.AddStageStory)(((Cfg.Commoneffect.CultivationEffectBase)(other)).AddStageStory));
					goto IL_11b3;
				case 76:
					((Cfg.Commoneffect.BattleSkill)(((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleSkill)).MergeFrom((Cfg.Commoneffect.BattleSkill)(((Cfg.Commoneffect.CultivationEffectBase)(other)).BattleSkill));
					goto IL_11b3;
				case 155:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).GainObjBeforeStart == null)
					{
						num = 148;
						break;
					}
					goto IL_1690;
				case 196:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).AddStatusEffetInfo == null)
					{
						num = 147;
						break;
					}
					goto IL_0cb5;
				case 1:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatClearNegtiveStatus = (Cfg.Commoneffect.NightChatClearNegtiveStatus)(new NightChatClearNegtiveStatus());
					goto IL_1f0a;
				case 168:
					((Cfg.Commoneffect.ShopCardPrice)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardPrice)).MergeFrom((Cfg.Commoneffect.ShopCardPrice)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ShopCardPrice));
					goto IL_11b3;
				case 108:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).ScriptCompleteFavorabilityModification == null)
					{
						num = 105;
						break;
					}
					goto IL_1553;
				case 229:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).EnemyP1ExtraSkill == null)
					{
						num = 191;
						break;
					}
					goto IL_1548;
				case 85:
					((Cfg.Commoneffect.CopyStatus)(((Cfg.Commoneffect.CultivationEffectBase)(this)).CopyStatus)).MergeFrom((Cfg.Commoneffect.CopyStatus)(((Cfg.Commoneffect.CultivationEffectBase)(other)).CopyStatus));
					goto IL_11b3;
				case 182:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).IntelExtraCountInfo == null)
					{
						num = 36;
						break;
					}
					goto IL_0d65;
				case 227:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).TeamLiveTrainProbModifyReward = (Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(new TeamLiveTrainProbModifyReward());
					goto IL_1645;
				case 24:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).AddOrRemoveStatus == null)
					{
						num = 9;
						break;
					}
					goto IL_1446;
				case 13:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardExtra = (Cfg.Commoneffect.ShopCardExtra)(new ShopCardExtra());
					goto IL_086c;
				case 166:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyTeamStats = (Cfg.Commoneffect.ModifyTeamStats)(new ModifyTeamStats());
					goto IL_20b0;
				case 92:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).RemainTimesIncreasement = (Cfg.Commoneffect.RemainTimesIncreasement)(new RemainTimesIncreasement());
					goto IL_1764;
				case 211:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).ScheduleAddCard == null)
					{
						num = 158;
						break;
					}
					goto IL_1ed4;
				case 156:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).PreviewOpponentInfo = (Cfg.Commoneffect.PreviewOpponentInfo)(new PreviewOpponentInfo());
					goto IL_1c79;
				case 102:
					((Cfg.Commoneffect.NightChatPressureDecreaseModification)(((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatPressureDecreaseModification)).MergeFrom((Cfg.Commoneffect.NightChatPressureDecreaseModification)(((Cfg.Commoneffect.CultivationEffectBase)(other)).NightChatPressureDecreaseModification));
					goto IL_11b3;
				case 33:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraArrangement == null)
					{
						num = 37;
						break;
					}
					goto IL_205f;
				case 73:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyTeamStats == null)
					{
						num = 166;
						break;
					}
					goto IL_20b0;
				case 199:
					((Cfg.Commoneffect.ExtraArrangement)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraArrangement)).MergeFrom((Cfg.Commoneffect.ExtraArrangement)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ExtraArrangement));
					goto IL_11b3;
				case 90:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardExtra == null)
					{
						num = 13;
						break;
					}
					goto IL_086c;
				case 203:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).CopyStatus = (Cfg.Commoneffect.CopyStatus)(new CopyStatus());
					goto IL_0f2f;
				case 200:
					((Cfg.Commoneffect.NightChatClearNegtiveStatus)(((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatClearNegtiveStatus)).MergeFrom((Cfg.Commoneffect.NightChatClearNegtiveStatus)(((Cfg.Commoneffect.CultivationEffectBase)(other)).NightChatClearNegtiveStatus));
					goto IL_11b3;
				case 48:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).AddRandomStatusFromList = (Cfg.Commoneffect.AddRandomStatusFromList)(new AddRandomStatusFromList());
					goto IL_0aad;
				case 63:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).GainChessBeforeStart == null)
					{
						num = 101;
						break;
					}
					goto IL_1650;
				case 41:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).MemoryCardInit = (Cfg.Commoneffect.MemoryCardInit)(new MemoryCardInit());
					goto IL_211a;
				case 169:
					((Cfg.Commoneffect.ExtraLiveId)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraLiveId)).MergeFrom((Cfg.Commoneffect.ExtraLiveId)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ExtraLiveId));
					goto IL_11b3;
				case 54:
					((Cfg.Commoneffect.ModifyTeamStats)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyTeamStats)).MergeFrom((Cfg.Commoneffect.ModifyTeamStats)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ModifyTeamStats));
					goto IL_11b3;
				case 145:
					((Cfg.Commoneffect.EnemyP1ExtraSkill)(((Cfg.Commoneffect.CultivationEffectBase)(this)).EnemyP1ExtraSkill)).MergeFrom((Cfg.Commoneffect.EnemyP1ExtraSkill)(((Cfg.Commoneffect.CultivationEffectBase)(other)).EnemyP1ExtraSkill));
					goto IL_11b3;
				case 81:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatClearNegtiveStatus == null)
					{
						num = 1;
						break;
					}
					goto IL_1f0a;
				case 134:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).StockInvestmentEffect == null)
					{
						num = 204;
						break;
					}
					goto IL_0caa;
				case 78:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleFailCompensation = (Cfg.Commoneffect.BattleFailCompensation)(new BattleFailCompensation());
					goto IL_1eff;
				case 213:
					((Cfg.Commoneffect.ShopInitLevel)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopInitLevel)).MergeFrom((Cfg.Commoneffect.ShopInitLevel)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ShopInitLevel));
					goto IL_11b3;
				default:
				{
					ValueOneofCase valueOneofCase = ((Cfg.Commoneffect.CultivationEffectBase)(other)).ValueCase;
					switch (valueOneofCase - (1))
					{
					case ValueOneofCase.DisableSchedule:
						num = 95;
						goto end_IL_000c;
					case ValueOneofCase.TrainDisposable:
						num = 50;
						goto end_IL_000c;
					case ValueOneofCase.NightBattle:
						num = 33;
						goto end_IL_000c;
					case ValueOneofCase.ChessCardUpgradeExtraTimes:
						num = 7;
						goto end_IL_000c;
					case ValueOneofCase.MemoryCardAura:
						num = 65;
						goto end_IL_000c;
					case ValueOneofCase.GossipTogether:
						num = 180;
						goto end_IL_000c;
					case ValueOneofCase.IncreasePressure:
						num = 57;
						goto end_IL_000c;
					case ValueOneofCase.GainObjBeforeStart:
						num = 63;
						goto end_IL_000c;
					case ValueOneofCase.MustNotFollowSchedule:
						num = 28;
						goto end_IL_000c;
					case ValueOneofCase.PreviewOpponentInfo:
						num = 27;
						goto end_IL_000c;
					case ValueOneofCase.ExtraLiveId:
						num = 96;
						goto end_IL_000c;
					case ValueOneofCase.SetStoryVariable:
						num = 22;
						goto end_IL_000c;
					case ValueOneofCase.NightChatPressureDecreaseModification:
						num = 182;
						goto end_IL_000c;
					case ValueOneofCase.DateDay:
						num = 190;
						goto end_IL_000c;
					case ValueOneofCase.None:
						num = 146;
						goto end_IL_000c;
					case ValueOneofCase.OversleepEffect:
						num = 79;
						goto end_IL_000c;
					case ValueOneofCase.ModifyStatusTime:
						num = 12;
						goto end_IL_000c;
					case ValueOneofCase.LiveGuestAssistEffect:
						num = 127;
						goto end_IL_000c;
					case ValueOneofCase.FishingEffect:
						num = 133;
						goto end_IL_000c;
					case ValueOneofCase.MustBattle:
						num = 10;
						goto end_IL_000c;
					case ValueOneofCase.EnemyP1ExtraSkill:
						num = 24;
						goto end_IL_000c;
					case ValueOneofCase.GainRandomChessBeforeStart:
						num = 126;
						goto end_IL_000c;
					case ValueOneofCase.AddNumericSkill:
						num = 229;
						goto end_IL_000c;
					case ValueOneofCase.ModifyScheduleReward:
						num = 44;
						goto end_IL_000c;
					case ValueOneofCase.LiveMemmerCount:
						num = 209;
						goto end_IL_000c;
					case ValueOneofCase.AddStageStory:
						num = 47;
						goto end_IL_000c;
					case ValueOneofCase.BattleResultExtraChessCard:
						num = 108;
						goto end_IL_000c;
					case ValueOneofCase.ChessCardUpgradeCostModification:
						num = 144;
						goto end_IL_000c;
					case ValueOneofCase.SpecialityModification:
						num = 116;
						goto end_IL_000c;
					case ValueOneofCase.AuraCopyStatusWhenGetNewFromOther:
						num = 70;
						goto end_IL_000c;
					case ValueOneofCase.CopyStatus:
						num = 73;
						goto end_IL_000c;
					case ValueOneofCase.GainMercenaryBeforeStart:
						num = 155;
						goto end_IL_000c;
					case ValueOneofCase.AuraCopyStatusWhenGetNewToOther:
						num = 195;
						goto end_IL_000c;
					case ValueOneofCase.ChessCardWeeklyFreeUpgrade:
						num = 171;
						goto end_IL_000c;
					case ValueOneofCase.MustNoBattle:
						num = 151;
						goto end_IL_000c;
					case ValueOneofCase.ChessCardBatchBuyDiscount:
						num = 159;
						goto end_IL_000c;
					case ValueOneofCase.MustSchedule:
						num = 39;
						goto end_IL_000c;
					case ValueOneofCase.ScheduleAddCard:
						num = 143;
						goto end_IL_000c;
					case ValueOneofCase.ExtraRewardCondition:
						num = 51;
						goto end_IL_000c;
					case ValueOneofCase.PleasantVirtueModification:
						num = 84;
						goto end_IL_000c;
					case ValueOneofCase.MemoryCardInit:
						num = 153;
						goto end_IL_000c;
					case ValueOneofCase.TraningExralPercentModification:
						num = 187;
						goto end_IL_000c;
					case ValueOneofCase.OverPressure:
						num = 141;
						goto end_IL_000c;
					case ValueOneofCase.AddOrRemoveStatus:
						num = 131;
						goto end_IL_000c;
					case ValueOneofCase.ScriptCompleteFavorabilityModification:
						num = 52;
						goto end_IL_000c;
					case ValueOneofCase.ReducePressurePill:
						num = 81;
						goto end_IL_000c;
					case ValueOneofCase.BattleFailCompensation:
						num = 134;
						goto end_IL_000c;
					case ValueOneofCase.AddRandomStatusFromList:
						num = 224;
						goto end_IL_000c;
					case ValueOneofCase.ShopRefreshPTDecreasement:
						num = 186;
						goto end_IL_000c;
					case ValueOneofCase.NightChatClearNegtiveStatus:
						num = 98;
						goto end_IL_000c;
					case ValueOneofCase.IntelExtraCountInfo:
						num = 83;
						goto end_IL_000c;
					case ValueOneofCase.ExtraArrangement:
						num = 111;
						goto end_IL_000c;
					case ValueOneofCase.AddStatusEffetInfo:
						num = 225;
						goto end_IL_000c;
					case ValueOneofCase.GainCellBoxBeforeStart:
						num = 16;
						goto end_IL_000c;
					case ValueOneofCase.TeamMateProbModifyReward:
						num = 149;
						goto end_IL_000c;
					case ValueOneofCase.ShopInitLevel:
						num = 124;
						goto end_IL_000c;
					case ValueOneofCase.PressureBlastTrigger:
						num = 110;
						goto end_IL_000c;
					case ValueOneofCase.ShopCardExtra:
						num = 194;
						goto end_IL_000c;
					case ValueOneofCase.NightChatDisposable:
						num = 43;
						goto end_IL_000c;
					case ValueOneofCase.BattleSkill:
						num = 150;
						goto end_IL_000c;
					case ValueOneofCase.ScheduleStressModification:
						num = 211;
						goto end_IL_000c;
					case ValueOneofCase.RemainTimesIncreasement:
						num = 31;
						goto end_IL_000c;
					case ValueOneofCase.ShopCardGroup:
						num = 90;
						goto end_IL_000c;
					case ValueOneofCase.IAmFree:
						num = 196;
						goto end_IL_000c;
					case ValueOneofCase.StockInvestmentEffect:
						num = 128;
						goto end_IL_000c;
					case ValueOneofCase.IAmFreeByStory:
						num = 59;
						goto end_IL_000c;
					case ValueOneofCase.LiveDisposable:
						num = 193;
						goto end_IL_000c;
					case ValueOneofCase.BattleResultRewardModification:
						num = 34;
						goto end_IL_000c;
					case ValueOneofCase.ShopCardPrice:
						num = 29;
						goto end_IL_000c;
					case ValueOneofCase.GainChessBeforeStart:
						num = 72;
						goto end_IL_000c;
					case ValueOneofCase.ModifyTeamStats:
						num = 221;
						goto end_IL_000c;
					case ValueOneofCase.HealingMeeting:
						num = 122;
						goto end_IL_000c;
					case ValueOneofCase.ModifyScheduleCharacterAttr:
						num = 113;
						goto end_IL_000c;
					case ValueOneofCase.TeamLiveTrainProbModifyReward:
						num = 64;
						goto end_IL_000c;
					case ValueOneofCase.MustScheduleOnly:
						num = 220;
						goto end_IL_000c;
					case ValueOneofCase.ShopCardRarity:
						num = 215;
						goto end_IL_000c;
					}
					goto IL_11b3;
				}
				case 224:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).ScheduleStressModification == null)
					{
						num = 136;
						break;
					}
					goto IL_0717;
				case 136:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ScheduleStressModification = (Cfg.Commoneffect.ScheduleStressModification)(new ScheduleStressModification());
					goto IL_0717;
				case 148:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).GainObjBeforeStart = (Cfg.Commoneffect.GainObjBeforeStart)(new GainObjBeforeStart());
					goto IL_1690;
				case 20:
					((Cfg.Commoneffect.DisableSchedule)(((Cfg.Commoneffect.CultivationEffectBase)(this)).DisableSchedule)).MergeFrom((Cfg.Commoneffect.DisableSchedule)(((Cfg.Commoneffect.CultivationEffectBase)(other)).DisableSchedule));
					goto IL_11b3;
				case 226:
					((Cfg.Commoneffect.BattleResultRewardModification)(((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleResultRewardModification)).MergeFrom((Cfg.Commoneffect.BattleResultRewardModification)(((Cfg.Commoneffect.CultivationEffectBase)(other)).BattleResultRewardModification));
					goto IL_11b3;
				case 180:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).NightBattle == null)
					{
						num = 99;
						break;
					}
					goto IL_0c38;
				case 177:
					((Cfg.Commoneffect.MemoryCardAura)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MemoryCardAura)).MergeFrom((Cfg.Commoneffect.MemoryCardAura)(((Cfg.Commoneffect.CultivationEffectBase)(other)).MemoryCardAura));
					goto IL_11b3;
				case 42:
					((Cfg.Commoneffect.AddStatusEffetInfo)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AddStatusEffetInfo)).MergeFrom((Cfg.Commoneffect.AddStatusEffetInfo)(((Cfg.Commoneffect.CultivationEffectBase)(other)).AddStatusEffetInfo));
					goto IL_11b3;
				case 68:
					((Cfg.Commoneffect.ShopCardExtra)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardExtra)).MergeFrom((Cfg.Commoneffect.ShopCardExtra)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ShopCardExtra));
					goto IL_11b3;
				case 103:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).DateDay = (Cfg.Commoneffect.DateDay)(new DateDay());
					goto IL_08e7;
				case 140:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).OversleepEffect = (Cfg.Commoneffect.OversleepEffect)(new OversleepEffect());
					goto IL_2033;
				case 18:
					((Cfg.Commoneffect.PressureBlastTrigger)(((Cfg.Commoneffect.CultivationEffectBase)(this)).PressureBlastTrigger)).MergeFrom((Cfg.Commoneffect.PressureBlastTrigger)(((Cfg.Commoneffect.CultivationEffectBase)(other)).PressureBlastTrigger));
					goto IL_11b3;
				case 89:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ReducePressurePill = (Cfg.Commoneffect.ReducePressurePill)(new ReducePressurePill());
					goto IL_07f5;
				case 106:
					((Cfg.Commoneffect.RemainTimesIncreasement)(((Cfg.Commoneffect.CultivationEffectBase)(this)).RemainTimesIncreasement)).MergeFrom((Cfg.Commoneffect.RemainTimesIncreasement)(((Cfg.Commoneffect.CultivationEffectBase)(other)).RemainTimesIncreasement));
					goto IL_11b3;
				case 137:
					((Cfg.Commoneffect.LiveExralPercentModification)(((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveExralPercentModification)).MergeFrom((Cfg.Commoneffect.LiveExralPercentModification)(((Cfg.Commoneffect.CultivationEffectBase)(other)).LiveExralPercentModification));
					goto IL_11b3;
				case 34:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleResultExtraChessCard == null)
					{
						num = 183;
						break;
					}
					goto IL_0697;
				case 64:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).MustScheduleOnly == null)
					{
						num = 208;
						break;
					}
					goto IL_138a;
				case 84:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).DateDay == null)
					{
						num = 103;
						break;
					}
					goto IL_08e7;
				case 127:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleFailCompensation == null)
					{
						num = 78;
						break;
					}
					goto IL_1eff;
				case 151:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyScheduleCharacterAttr == null)
					{
						num = 4;
						break;
					}
					goto IL_1d8a;
				case 23:
					((Cfg.Commoneffect.MustScheduleOnly)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MustScheduleOnly)).MergeFrom((Cfg.Commoneffect.MustScheduleOnly)(((Cfg.Commoneffect.CultivationEffectBase)(other)).MustScheduleOnly));
					goto IL_11b3;
				case 96:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).OversleepEffect == null)
					{
						num = 140;
						break;
					}
					goto IL_2033;
				case 214:
					((Cfg.Commoneffect.ShopCardGroup)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardGroup)).MergeFrom((Cfg.Commoneffect.ShopCardGroup)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ShopCardGroup));
					goto IL_11b3;
				case 161:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraRewardCondition = (Cfg.Commoneffect.ExtraRewardCondition)(new ExtraRewardCondition());
					goto IL_237c;
				case 124:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleResultRewardModification == null)
					{
						num = 157;
						break;
					}
					goto IL_185e;
				case 222:
					((Cfg.Commoneffect.StockInvestmentEffect)(((Cfg.Commoneffect.CultivationEffectBase)(this)).StockInvestmentEffect)).MergeFrom((Cfg.Commoneffect.StockInvestmentEffect)(((Cfg.Commoneffect.CultivationEffectBase)(other)).StockInvestmentEffect));
					goto IL_11b3;
				case 45:
					((Cfg.Commoneffect.IAmFreeByStory)(((Cfg.Commoneffect.CultivationEffectBase)(this)).IAmFreeByStory)).MergeFrom((Cfg.Commoneffect.IAmFreeByStory)(((Cfg.Commoneffect.CultivationEffectBase)(other)).IAmFreeByStory));
					goto IL_11b3;
				case 3:
					((Cfg.Commoneffect.GossipTogether)(((Cfg.Commoneffect.CultivationEffectBase)(this)).GossipTogether)).MergeFrom((Cfg.Commoneffect.GossipTogether)(((Cfg.Commoneffect.CultivationEffectBase)(other)).GossipTogether));
					goto IL_11b3;
				case 11:
					((Cfg.Commoneffect.PleasantVirtueModification)(((Cfg.Commoneffect.CultivationEffectBase)(this)).PleasantVirtueModification)).MergeFrom((Cfg.Commoneffect.PleasantVirtueModification)(((Cfg.Commoneffect.CultivationEffectBase)(other)).PleasantVirtueModification));
					goto IL_11b3;
				case 160:
					((Cfg.Commoneffect.SetStoryVariable)(((Cfg.Commoneffect.CultivationEffectBase)(this)).SetStoryVariable)).MergeFrom((Cfg.Commoneffect.SetStoryVariable)(((Cfg.Commoneffect.CultivationEffectBase)(other)).SetStoryVariable));
					goto IL_11b3;
				case 12:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).MustNoBattle == null)
					{
						num = 154;
						break;
					}
					goto IL_0d45;
				case 144:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopInitLevel == null)
					{
						num = 119;
						break;
					}
					goto IL_0897;
				case 27:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopRefreshPTDecreasement == null)
					{
						num = 87;
						break;
					}
					goto IL_13c5;
				case 132:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).DisableSchedule = (Cfg.Commoneffect.DisableSchedule)(new DisableSchedule());
					goto IL_05c8;
				case 178:
					((Cfg.Commoneffect.OverPressure)(((Cfg.Commoneffect.CultivationEffectBase)(this)).OverPressure)).MergeFrom((Cfg.Commoneffect.OverPressure)(((Cfg.Commoneffect.CultivationEffectBase)(other)).OverPressure));
					goto IL_11b3;
				case 7:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).TeamMateProbModifyReward == null)
					{
						num = 2;
						break;
					}
					goto IL_0e99;
				case 209:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).PreviewOpponentInfo == null)
					{
						num = 156;
						break;
					}
					goto IL_1c79;
				case 69:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).TrainDisposable = (Cfg.Commoneffect.TrainDisposable)(new TrainDisposable());
					goto IL_1f15;
				case 93:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).AddStageStory = (Cfg.Commoneffect.AddStageStory)(new AddStageStory());
					goto IL_2222;
				case 117:
					((Cfg.Commoneffect.GainCellBoxBeforeStart)(((Cfg.Commoneffect.CultivationEffectBase)(this)).GainCellBoxBeforeStart)).MergeFrom((Cfg.Commoneffect.GainCellBoxBeforeStart)(((Cfg.Commoneffect.CultivationEffectBase)(other)).GainCellBoxBeforeStart));
					goto IL_11b3;
				case 125:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveExralPercentModification = (Cfg.Commoneffect.LiveExralPercentModification)(new LiveExralPercentModification());
					goto IL_261a;
				case 88:
					((Cfg.Commoneffect.AddOrRemoveStatus)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AddOrRemoveStatus)).MergeFrom((Cfg.Commoneffect.AddOrRemoveStatus)(((Cfg.Commoneffect.CultivationEffectBase)(other)).AddOrRemoveStatus));
					goto IL_11b3;
				case 115:
					((Cfg.Commoneffect.MustBattle)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MustBattle)).MergeFrom((Cfg.Commoneffect.MustBattle)(((Cfg.Commoneffect.CultivationEffectBase)(other)).MustBattle));
					goto IL_11b3;
				case 0:
					((Cfg.Commoneffect.ReducePressurePill)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ReducePressurePill)).MergeFrom((Cfg.Commoneffect.ReducePressurePill)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ReducePressurePill));
					goto IL_11b3;
				case 128:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).GossipTogether == null)
					{
						num = 114;
						break;
					}
					goto IL_0b78;
				case 165:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).SpecialityModification = (Cfg.Commoneffect.SpecialityModification)(new SpecialityModification());
					goto IL_11fd;
				case 109:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).IAmFree = (Cfg.Commoneffect.IAmFree)(new IAmFree());
					goto IL_219c;
				case 79:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).PleasantVirtueModification == null)
					{
						num = 35;
						break;
					}
					goto IL_18ee;
				case 205:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).PressureBlastTrigger = (Cfg.Commoneffect.PressureBlastTrigger)(new PressureBlastTrigger());
					goto IL_14ac;
				case 49:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardGroup = (Cfg.Commoneffect.ShopCardGroup)(new ShopCardGroup());
					goto IL_15e8;
				case 111:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardWeeklyFreeUpgrade == null)
					{
						num = 15;
						break;
					}
					goto IL_1670;
				case 8:
					((Cfg.Commoneffect.ShopCardRarity)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardRarity)).MergeFrom((Cfg.Commoneffect.ShopCardRarity)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ShopCardRarity));
					goto IL_11b3;
				case 220:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveExralPercentModification == null)
					{
						num = 125;
						break;
					}
					goto IL_261a;
				case 40:
					((Cfg.Commoneffect.GainObjBeforeStart)(((Cfg.Commoneffect.CultivationEffectBase)(this)).GainObjBeforeStart)).MergeFrom((Cfg.Commoneffect.GainObjBeforeStart)(((Cfg.Commoneffect.CultivationEffectBase)(other)).GainObjBeforeStart));
					goto IL_11b3;
				case 139:
					((Cfg.Commoneffect.BattleResultExtraChessCard)(((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleResultExtraChessCard)).MergeFrom((Cfg.Commoneffect.BattleResultExtraChessCard)(((Cfg.Commoneffect.CultivationEffectBase)(other)).BattleResultExtraChessCard));
					goto IL_11b3;
				case 201:
					((Cfg.Commoneffect.IntelExtraCountInfo)(((Cfg.Commoneffect.CultivationEffectBase)(this)).IntelExtraCountInfo)).MergeFrom((Cfg.Commoneffect.IntelExtraCountInfo)(((Cfg.Commoneffect.CultivationEffectBase)(other)).IntelExtraCountInfo));
					goto IL_11b3;
				case 56:
					((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AuraCopyStatusWhenGetNewToOther)).MergeFrom((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(((Cfg.Commoneffect.CultivationEffectBase)(other)).AuraCopyStatusWhenGetNewToOther));
					goto IL_11b3;
				case 21:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).AuraCopyStatusWhenGetNewToOther = (Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(new AuraCopyStatusWhenGetNewToOther());
					goto IL_1e99;
				case 176:
					((Cfg.Commoneffect.ExtraRewardCondition)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraRewardCondition)).MergeFrom((Cfg.Commoneffect.ExtraRewardCondition)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ExtraRewardCondition));
					goto IL_11b3;
				case 114:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).GossipTogether = (Cfg.Commoneffect.GossipTogether)(new GossipTogether());
					goto IL_0b78;
				case 223:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatPressureDecreaseModification = (Cfg.Commoneffect.NightChatPressureDecreaseModification)(new NightChatPressureDecreaseModification());
					goto IL_255f;
				case 5:
					((Cfg.Commoneffect.MustSchedule)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MustSchedule)).MergeFrom((Cfg.Commoneffect.MustSchedule)(((Cfg.Commoneffect.CultivationEffectBase)(other)).MustSchedule));
					goto IL_11b3;
				case 135:
					((Cfg.Commoneffect.MemoryCardInit)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MemoryCardInit)).MergeFrom((Cfg.Commoneffect.MemoryCardInit)(((Cfg.Commoneffect.CultivationEffectBase)(other)).MemoryCardInit));
					goto IL_11b3;
				case 6:
					((Cfg.Commoneffect.ModifyScheduleCharacterAttr)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyScheduleCharacterAttr)).MergeFrom((Cfg.Commoneffect.ModifyScheduleCharacterAttr)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ModifyScheduleCharacterAttr));
					goto IL_11b3;
				case 172:
					((Cfg.Commoneffect.ShopRefreshPTDecreasement)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopRefreshPTDecreasement)).MergeFrom((Cfg.Commoneffect.ShopRefreshPTDecreasement)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ShopRefreshPTDecreasement));
					goto IL_11b3;
				case 74:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveGuestAssistEffect = (Cfg.Commoneffect.LiveGuestAssistEffect)(new LiveGuestAssistEffect());
					goto IL_1d74;
				case 198:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).GainMercenaryBeforeStart = (Cfg.Commoneffect.GainMercenaryBeforeStart)(new GainMercenaryBeforeStart());
					goto IL_0dcf;
				case 217:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardBatchBuyDiscount = (Cfg.Commoneffect.ChessCardBatchBuyDiscount)(new ChessCardBatchBuyDiscount());
					goto IL_0ea4;
				case 37:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraArrangement = (Cfg.Commoneffect.ExtraArrangement)(new ExtraArrangement());
					goto IL_205f;
				case 38:
					((Cfg.Commoneffect.FishingEffect)(((Cfg.Commoneffect.CultivationEffectBase)(this)).FishingEffect)).MergeFrom((Cfg.Commoneffect.FishingEffect)(((Cfg.Commoneffect.CultivationEffectBase)(other)).FishingEffect));
					goto IL_11b3;
				case 119:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopInitLevel = (Cfg.Commoneffect.ShopInitLevel)(new ShopInitLevel());
					goto IL_0897;
				case 35:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).PleasantVirtueModification = (Cfg.Commoneffect.PleasantVirtueModification)(new PleasantVirtueModification());
					goto IL_18ee;
				case 105:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ScriptCompleteFavorabilityModification = (Cfg.Commoneffect.ScriptCompleteFavorabilityModification)(new ScriptCompleteFavorabilityModification());
					goto IL_1553;
				case 72:
					if (((Cfg.Commoneffect.CultivationEffectBase)(this)).GainRandomChessBeforeStart == null)
					{
						num = 174;
						break;
					}
					goto IL_1d33;
				case 58:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).MustNotFollowSchedule = (Cfg.Commoneffect.MustNotFollowSchedule)(new MustNotFollowSchedule());
					goto IL_08dc;
				case 36:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).IntelExtraCountInfo = (Cfg.Commoneffect.IntelExtraCountInfo)(new IntelExtraCountInfo());
					goto IL_0d65;
				case 191:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).EnemyP1ExtraSkill = (Cfg.Commoneffect.EnemyP1ExtraSkill)(new EnemyP1ExtraSkill());
					goto IL_1548;
				case 202:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).HealingMeeting = (Cfg.Commoneffect.HealingMeeting)(new HealingMeeting());
					goto IL_153d;
				case 87:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopRefreshPTDecreasement = (Cfg.Commoneffect.ShopRefreshPTDecreasement)(new ShopRefreshPTDecreasement());
					goto IL_13c5;
				case 30:
					((Cfg.Commoneffect.ChessCardUpgradeExtraTimes)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardUpgradeExtraTimes)).MergeFrom((Cfg.Commoneffect.ChessCardUpgradeExtraTimes)(((Cfg.Commoneffect.CultivationEffectBase)(other)).ChessCardUpgradeExtraTimes));
					goto IL_11b3;
				case 157:
					((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleResultRewardModification = (Cfg.Commoneffect.BattleResultRewardModification)(new BattleResultRewardModification());
					goto IL_185e;
				case 188:
					((Cfg.Commoneffect.TraningExralPercentModification)(((Cfg.Commoneffect.CultivationEffectBase)(this)).TraningExralPercentModification)).MergeFrom((Cfg.Commoneffect.TraningExralPercentModification)(((Cfg.Commoneffect.CultivationEffectBase)(other)).TraningExralPercentModification));
					goto IL_11b3;
				case 80:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_219c:
					num = 123;
					break;
					IL_1598:
					num = 120;
					break;
					IL_11fd:
					num = 55;
					break;
					IL_18ee:
					num = 11;
					break;
					IL_0b78:
					num = 3;
					break;
					IL_261a:
					num = 137;
					break;
					IL_176f:
					num = 169;
					break;
					IL_13c5:
					num = 172;
					break;
					IL_0897:
					num = 213;
					break;
					IL_06a2:
					num = 177;
					break;
					IL_185e:
					num = 226;
					break;
					IL_0dda:
					num = 138;
					break;
					IL_1d8a:
					num = 6;
					break;
					IL_1b3b:
					num = 168;
					break;
					IL_2033:
					num = 179;
					break;
					IL_08e7:
					num = 207;
					break;
					IL_237c:
					num = 176;
					break;
					IL_0717:
					num = 197;
					break;
					IL_1eff:
					num = 26;
					break;
					IL_11b3:
					num = 80;
					break;
					IL_07f5:
					num = 0;
					break;
					IL_1d3e:
					num = 38;
					break;
					IL_1aeb:
					num = 30;
					break;
					IL_205f:
					num = 199;
					break;
					IL_1c79:
					num = 107;
					break;
					IL_20b0:
					num = 54;
					break;
					IL_086c:
					num = 68;
					break;
					IL_1f15:
					num = 32;
					break;
					IL_0d65:
					num = 201;
					break;
					IL_1548:
					num = 145;
					break;
					IL_138a:
					num = 23;
					break;
					IL_1553:
					num = 210;
					break;
					IL_1f0a:
					num = 200;
					break;
					IL_0caa:
					num = 222;
					break;
					IL_1690:
					num = 40;
					break;
					IL_1118:
					num = 117;
					break;
					IL_0aad:
					num = 94;
					break;
					IL_0e99:
					num = 167;
					break;
					IL_2222:
					num = 184;
					break;
					IL_0d70:
					num = 45;
					break;
					IL_04e3:
					num = 173;
					break;
					IL_255f:
					num = 102;
					break;
					IL_211a:
					num = 135;
					break;
					IL_2322:
					num = 162;
					break;
					IL_1764:
					num = 106;
					break;
					IL_1d33:
					num = 14;
					break;
					IL_11a8:
					num = 5;
					break;
					IL_0dcf:
					num = 91;
					break;
					IL_153d:
					num = 216;
					break;
					IL_217c:
					num = 178;
					break;
					IL_1645:
					num = 75;
					break;
					IL_0d45:
					num = 129;
					break;
					IL_05c8:
					num = 20;
					break;
					IL_1d74:
					num = 228;
					break;
					IL_25b5:
					num = 66;
					break;
					IL_0697:
					num = 139;
					break;
					IL_1650:
					num = 104;
					break;
					IL_09f2:
					num = 76;
					break;
					IL_0ea4:
					num = 97;
					break;
					IL_1e99:
					num = 56;
					break;
					IL_0742:
					num = 100;
					break;
					IL_25d5:
					num = 160;
					break;
					IL_08dc:
					num = 206;
					break;
					IL_2080:
					num = 188;
					break;
					IL_0c38:
					num = 185;
					break;
					IL_14ac:
					num = 18;
					break;
					IL_0e64:
					num = 67;
					break;
					IL_1446:
					num = 88;
					break;
					IL_1ed4:
					num = 118;
					break;
					IL_18ae:
					num = 219;
					break;
					IL_15e8:
					num = 214;
					break;
					IL_0cb5:
					num = 42;
					break;
					IL_110d:
					num = 8;
					break;
					IL_0b07:
					num = 86;
					break;
					IL_15a3:
					num = 115;
					break;
					IL_0f2f:
					num = 85;
					break;
					IL_1670:
					num = 25;
					break;
					end_IL_000c:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			ShopRefreshPTDecreasement shopRefreshPTDecreasement = default;
			uint num2 = default;
			ExtraRewardCondition extraRewardCondition = default;
			StockInvestmentEffect stockInvestmentEffect = default;
			IAmFreeByStory amFreeByStory = default;
			OverPressure overPressure = default;
			IntelExtraCountInfo intelExtraCountInfo = default;
			ScheduleAddCard scheduleAddCard = default;
			ReducePressurePill reducePressurePill = default;
			BattleSkill battleSkill = default;
			GainCellBoxBeforeStart gainCellBoxBeforeStart = default;
			AddRandomStatusFromList addRandomStatusFromList = default;
			GainRandomChessBeforeStart gainRandomChessBeforeStart = default;
			GainMercenaryBeforeStart gainMercenaryBeforeStart = default;
			LiveDisposable liveDisposable = default;
			BattleResultExtraChessCard battleResultExtraChessCard = default;
			IncreasePressure increasePressure = default;
			NightBattle nightBattle = default;
			ChessCardBatchBuyDiscount chessCardBatchBuyDiscount = default;
			GainChessBeforeStart gainChessBeforeStart = default;
			LiveMemmerCount liveMemmerCount = default;
			ScheduleStressModification scheduleStressModification = default;
			MustBattle mustBattle = default;
			AddOrRemoveStatus addOrRemoveStatus = default;
			BattleResultRewardModification battleResultRewardModification = default;
			AuraCopyStatusWhenGetNewFromOther auraCopyStatusWhenGetNewFromOther = default;
			AddNumericSkill addNumericSkill = default;
			MemoryCardAura memoryCardAura = default;
			ShopCardGroup shopCardGroup = default;
			ShopCardPrice shopCardPrice = default;
			MemoryCardInit memoryCardInit = default;
			ModifyStatusTime modifyStatusTime = default;
			NightChatClearNegtiveStatus nightChatClearNegtiveStatus = default;
			NightChatDisposable nightChatDisposable = default;
			IAmFree amFree = default;
			MustScheduleOnly mustScheduleOnly = default;
			AuraCopyStatusWhenGetNewToOther auraCopyStatusWhenGetNewToOther = default;
			ChessCardWeeklyFreeUpgrade chessCardWeeklyFreeUpgrade = default;
			HealingMeeting healingMeeting = default;
			ModifyTeamStats modifyTeamStats = default;
			ExtraLiveId extraLiveId = default;
			TrainDisposable trainDisposable = default;
			AddStatusEffetInfo addStatusEffetInfo = default;
			PreviewOpponentInfo previewOpponentInfo = default;
			AddStageStory addStageStory = default;
			CopyStatus copyStatus = default;
			TeamMateProbModifyReward teamMateProbModifyReward = default;
			ChessCardUpgradeExtraTimes chessCardUpgradeExtraTimes = default;
			ModifyScheduleReward modifyScheduleReward = default;
			MustNoBattle mustNoBattle = default;
			BattleFailCompensation battleFailCompensation = default;
			GainObjBeforeStart gainObjBeforeStart = default;
			LiveGuestAssistEffect liveGuestAssistEffect = default;
			ShopInitLevel shopInitLevel = default;
			RemainTimesIncreasement remainTimesIncreasement = default;
			OversleepEffect oversleepEffect = default;
			MustSchedule mustSchedule = default;
			ChessCardUpgradeCostModification chessCardUpgradeCostModification = default;
			ShopCardRarity shopCardRarity = default;
			SetStoryVariable setStoryVariable = default;
			TraningExralPercentModification traningExralPercentModification = default;
			DisableSchedule disableSchedule = default;
			TeamLiveTrainProbModifyReward teamLiveTrainProbModifyReward = default;
			GossipTogether gossipTogether = default;
			ExtraArrangement extraArrangement = default;
			MustNotFollowSchedule mustNotFollowSchedule = default;
			ScriptCompleteFavorabilityModification scriptCompleteFavorabilityModification = default;
			PressureBlastTrigger pressureBlastTrigger = default;
			FishingEffect fishingEffect = default;
			DateDay dateDay = default;
			PleasantVirtueModification pleasantVirtueModification = default;
			ShopCardExtra shopCardExtra = default;
			EnemyP1ExtraSkill enemyP1ExtraSkill = default;
			LiveExralPercentModification liveExralPercentModification = default;
			SpecialityModification specialityModification = default;
			NightChatPressureDecreaseModification nightChatPressureDecreaseModification = default;
			ModifyScheduleCharacterAttr modifyScheduleCharacterAttr = default;
			while (true)
			{
				int num = 109;
				while (true)
				{
					switch (num)
					{
					case 156:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(shopRefreshPTDecreasement));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopRefreshPTDecreasement = (Cfg.Commoneffect.ShopRefreshPTDecreasement)(shopRefreshPTDecreasement);
						break;
					case 185:
						if (num2 != (uint)530)
						{
							goto IL_15f7;
						}
						num = 299;
						continue;
					case 261:
						num = ((num2 <= (uint)(242)) ? 135 : 241);
						continue;
					case 214:
						((Cfg.Commoneffect.ExtraRewardCondition)(extraRewardCondition)).MergeFrom((Cfg.Commoneffect.ExtraRewardCondition)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraRewardCondition));
						goto IL_39b2;
					case 243:
						num = ((num2 > (uint)(130)) ? 312 : 150);
						continue;
					case 303:
						if (num2 != (uint)(0x21E7AF9D ^ 568831959))
						{
							goto IL_15f7;
						}
						num = 305;
						continue;
					case 174:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(stockInvestmentEffect));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).StockInvestmentEffect = (Cfg.Commoneffect.StockInvestmentEffect)(stockInvestmentEffect);
						break;
					case 246:
						num = ((num2 > (uint)(50)) ? 307 : 65);
						continue;
					case 125:
						num = ((num2 == (uint)(178)) ? 18 : 263);
						continue;
					case 140:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(amFreeByStory));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).IAmFreeByStory = (Cfg.Commoneffect.IAmFreeByStory)(amFreeByStory);
						break;
					case 195:
						((Cfg.Commoneffect.OverPressure)(overPressure)).MergeFrom((Cfg.Commoneffect.OverPressure)(((Cfg.Commoneffect.CultivationEffectBase)(this)).OverPressure));
						goto IL_195f;
					case 94:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(intelExtraCountInfo));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).IntelExtraCountInfo = (Cfg.Commoneffect.IntelExtraCountInfo)(intelExtraCountInfo);
						break;
					case 201:
						((Cfg.Commoneffect.ScheduleAddCard)(scheduleAddCard)).MergeFrom((Cfg.Commoneffect.ScheduleAddCard)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ScheduleAddCard));
						goto IL_3641;
					case 271:
						reducePressurePill = new ReducePressurePill();
						if (valueCase_ == (ValueOneofCase)(54))
						{
							num = 196;
							continue;
						}
						goto IL_346d;
					case 75:
						((Cfg.Commoneffect.BattleSkill)(battleSkill)).MergeFrom((Cfg.Commoneffect.BattleSkill)(((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleSkill));
						goto IL_1395;
					case 115:
						num = ((num2 <= (uint)ExprUtility.Xor((-1605769131), (-1605768937))) ? 336 : 73);
						continue;
					case 238:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(gainCellBoxBeforeStart));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).GainCellBoxBeforeStart = (Cfg.Commoneffect.GainCellBoxBeforeStart)(gainCellBoxBeforeStart);
						break;
					case 249:
						num = ((num2 > (uint)(394)) ? 127 : 51);
						continue;
					case 146:
						((Cfg.Commoneffect.AddRandomStatusFromList)(addRandomStatusFromList)).MergeFrom((Cfg.Commoneffect.AddRandomStatusFromList)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AddRandomStatusFromList));
						goto IL_2fcf;
					case 101:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(battleSkill));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleSkill = (Cfg.Commoneffect.BattleSkill)(battleSkill);
						break;
					case 24:
						num = ((num2 != (uint)ExprUtility.Multiply((-35779707), (369167466))) ? 59 : 283);
						continue;
					case 120:
						((Cfg.Commoneffect.GainRandomChessBeforeStart)(gainRandomChessBeforeStart)).MergeFrom((Cfg.Commoneffect.GainRandomChessBeforeStart)(((Cfg.Commoneffect.CultivationEffectBase)(this)).GainRandomChessBeforeStart));
						goto IL_32ba;
					case 322:
						num = ((num2 == (uint)ExprUtility.Xor((973564181), (973564695))) ? 248 : 63);
						continue;
					case 1:
						if (num2 != (uint)(130))
						{
							goto IL_15f7;
						}
						num = 118;
						continue;
					case 44:
						if (num2 != (uint)474)
						{
							goto IL_15f7;
						}
						num = 215;
						continue;
					case 90:
						((Cfg.Commoneffect.GainMercenaryBeforeStart)(gainMercenaryBeforeStart)).MergeFrom((Cfg.Commoneffect.GainMercenaryBeforeStart)(((Cfg.Commoneffect.CultivationEffectBase)(this)).GainMercenaryBeforeStart));
						goto IL_1166;
					case 102:
						if (num2 != (uint)(586))
						{
							goto IL_15f7;
						}
						num = 163;
						continue;
					case 311:
						num = ((num2 == (uint)(298)) ? 61 : 147);
						continue;
					case 73:
						num = ((num2 != (uint)330) ? 190 : 60);
						continue;
					case 63:
						num = ((num2 != (uint)522) ? 185 : 126);
						continue;
					case 152:
						if (num2 != (uint)(418))
						{
							goto IL_15f7;
						}
						num = 231;
						continue;
					case 41:
						liveDisposable = new LiveDisposable();
						if (valueCase_ == (ValueOneofCase)5)
						{
							num = 237;
							continue;
						}
						goto IL_176b;
					case 173:
						battleResultExtraChessCard = new BattleResultExtraChessCard();
						if (valueCase_ == (ValueOneofCase)(43))
						{
							num = 72;
							continue;
						}
						goto IL_3212;
					case 46:
						num = ((num2 != (uint)(210)) ? 20 : 129);
						continue;
					case 244:
						increasePressure = new IncreasePressure();
						if (valueCase_ == (ValueOneofCase)3)
						{
							num = 204;
							continue;
						}
						goto IL_15ad;
					case 314:
						nightBattle = new NightBattle();
						if (valueCase_ == (ValueOneofCase)(69))
						{
							num = 47;
							continue;
						}
						goto IL_2de1;
					case 226:
						if (num2 == (uint)266)
						{
							num = 10;
							continue;
						}
						goto IL_15f7;
					case 27:
						((Cfg.Commoneffect.ChessCardBatchBuyDiscount)(chessCardBatchBuyDiscount)).MergeFrom((Cfg.Commoneffect.ChessCardBatchBuyDiscount)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardBatchBuyDiscount));
						goto IL_1947;
					case 241:
						num = ((num2 == (uint)250) ? 284 : 172);
						continue;
					case 222:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(gainChessBeforeStart));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).GainChessBeforeStart = (Cfg.Commoneffect.GainChessBeforeStart)(gainChessBeforeStart);
						break;
					case 240:
						num = ((num2 == (uint)(290)) ? 96 : 311);
						continue;
					case 21:
						if (num2 != (uint)570)
						{
							goto IL_15f7;
						}
						num = 128;
						continue;
					case 91:
						liveMemmerCount = new LiveMemmerCount();
						if (valueCase_ == (ValueOneofCase)(45))
						{
							num = 270;
							continue;
						}
						goto IL_2c66;
					case 142:
						scheduleStressModification = new ScheduleStressModification();
						if (valueCase_ == (ValueOneofCase)(21))
						{
							num = 206;
							continue;
						}
						goto IL_2c0d;
					case 265:
						mustBattle = new MustBattle();
						if (valueCase_ == (ValueOneofCase)8)
						{
							num = 250;
							continue;
						}
						goto IL_385d;
					case 105:
						((Cfg.Commoneffect.AddOrRemoveStatus)(addOrRemoveStatus)).MergeFrom((Cfg.Commoneffect.AddOrRemoveStatus)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AddOrRemoveStatus));
						goto IL_23b4;
					case 330:
						if (num2 == (uint)34)
						{
							num = 131;
							continue;
						}
						goto IL_15f7;
					case 270:
						((Cfg.Commoneffect.LiveMemmerCount)(liveMemmerCount)).MergeFrom((Cfg.Commoneffect.LiveMemmerCount)(((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveMemmerCount));
						goto IL_2c66;
					case 82:
						((Cfg.Commoneffect.BattleResultRewardModification)(battleResultRewardModification)).MergeFrom((Cfg.Commoneffect.BattleResultRewardModification)(((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleResultRewardModification));
						goto IL_28b0;
					case 336:
						num = ((num2 == (uint)314) ? 177 : 268);
						continue;
					case 87:
						battleResultRewardModification = new BattleResultRewardModification();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-890109571), (890109613)))
						{
							num = 82;
							continue;
						}
						goto IL_28b0;
					case 68:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(auraCopyStatusWhenGetNewFromOther));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).AuraCopyStatusWhenGetNewFromOther = (Cfg.Commoneffect.AuraCopyStatusWhenGetNewFromOther)(auraCopyStatusWhenGetNewFromOther);
						break;
					case 281:
						addNumericSkill = new AddNumericSkill();
						if (valueCase_ == (ValueOneofCase)17)
						{
							num = 255;
							continue;
						}
						goto IL_1834;
					case 331:
						memoryCardAura = new MemoryCardAura();
						if (valueCase_ == (ValueOneofCase)(35))
						{
							num = 45;
							continue;
						}
						goto IL_06c9;
					case 292:
						if (num2 != (uint)ExprUtility.Multiply((-255192403), (-1033403614)))
						{
							goto IL_15f7;
						}
						num = 267;
						continue;
					case 310:
						shopCardGroup = new ShopCardGroup();
						if (valueCase_ == (ValueOneofCase)(14))
						{
							num = 320;
							continue;
						}
						goto IL_08d7;
					case 76:
						num = ((num2 != (uint)(410)) ? 152 : 202);
						continue;
					case 317:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(shopCardPrice));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardPrice = (Cfg.Commoneffect.ShopCardPrice)(shopCardPrice);
						break;
					case 54:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(gainRandomChessBeforeStart));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).GainRandomChessBeforeStart = (Cfg.Commoneffect.GainRandomChessBeforeStart)(gainRandomChessBeforeStart);
						break;
					case 290:
						num = ((num2 > (uint)(378)) ? 83 : 325);
						continue;
					case 283:
						memoryCardInit = new MemoryCardInit();
						if (valueCase_ == (ValueOneofCase)34)
						{
							num = 137;
							continue;
						}
						goto IL_2f92;
					case 334:
						modifyStatusTime = new ModifyStatusTime();
						if (valueCase_ == (ValueOneofCase)(24))
						{
							num = 22;
							continue;
						}
						goto IL_25e3;
					case 235:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(modifyStatusTime));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyStatusTime = (Cfg.Commoneffect.ModifyStatusTime)(modifyStatusTime);
						break;
					case 196:
						((Cfg.Commoneffect.ReducePressurePill)(reducePressurePill)).MergeFrom((Cfg.Commoneffect.ReducePressurePill)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ReducePressurePill));
						goto IL_346d;
					case 16:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(addRandomStatusFromList));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).AddRandomStatusFromList = (Cfg.Commoneffect.AddRandomStatusFromList)(addRandomStatusFromList);
						break;
					case 301:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(battleResultRewardModification));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleResultRewardModification = (Cfg.Commoneffect.BattleResultRewardModification)(battleResultRewardModification);
						break;
					case 234:
						((Cfg.Commoneffect.NightChatClearNegtiveStatus)(nightChatClearNegtiveStatus)).MergeFrom((Cfg.Commoneffect.NightChatClearNegtiveStatus)(((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatClearNegtiveStatus));
						goto IL_2079;
					case 316:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(nightChatDisposable));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatDisposable = (Cfg.Commoneffect.NightChatDisposable)(nightChatDisposable);
						break;
					case 143:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(amFree));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).IAmFree = (Cfg.Commoneffect.IAmFree)(amFree);
						break;
					case 112:
						num = ((num2 <= (uint)546) ? 154 : 25);
						continue;
					case 74:
						((Cfg.Commoneffect.MustScheduleOnly)(mustScheduleOnly)).MergeFrom((Cfg.Commoneffect.MustScheduleOnly)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MustScheduleOnly));
						goto IL_21b4;
					case 324:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(auraCopyStatusWhenGetNewToOther));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).AuraCopyStatusWhenGetNewToOther = (Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(auraCopyStatusWhenGetNewToOther);
						break;
					case 128:
						chessCardWeeklyFreeUpgrade = new ChessCardWeeklyFreeUpgrade();
						if (valueCase_ == (ValueOneofCase)(71))
						{
							num = 183;
							continue;
						}
						goto IL_0f19;
					case 179:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(healingMeeting));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).HealingMeeting = (Cfg.Commoneffect.HealingMeeting)(healingMeeting);
						break;
					case 117:
						((Cfg.Commoneffect.GainCellBoxBeforeStart)(gainCellBoxBeforeStart)).MergeFrom((Cfg.Commoneffect.GainCellBoxBeforeStart)(((Cfg.Commoneffect.CultivationEffectBase)(this)).GainCellBoxBeforeStart));
						goto IL_20ad;
					case 133:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(modifyTeamStats));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyTeamStats = (Cfg.Commoneffect.ModifyTeamStats)(modifyTeamStats);
						break;
					case 134:
						num = ((num2 == (uint)370) ? 42 : 306);
						continue;
					case 282:
						extraLiveId = new ExtraLiveId();
						if (valueCase_ == (ValueOneofCase)56)
						{
							num = 50;
							continue;
						}
						goto IL_1d5b;
					case 18:
						scheduleAddCard = new ScheduleAddCard();
						if (valueCase_ == (ValueOneofCase)(22))
						{
							num = 201;
							continue;
						}
						goto IL_3641;
					case 72:
						((Cfg.Commoneffect.BattleResultExtraChessCard)(battleResultExtraChessCard)).MergeFrom((Cfg.Commoneffect.BattleResultExtraChessCard)(((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleResultExtraChessCard));
						goto IL_3212;
					case 108:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(trainDisposable));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).TrainDisposable = (Cfg.Commoneffect.TrainDisposable)(trainDisposable);
						break;
					case 85:
						if (num2 != (uint)202)
						{
							goto IL_15f7;
						}
						num = 36;
						continue;
					case 293:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(scheduleAddCard));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).ScheduleAddCard = (Cfg.Commoneffect.ScheduleAddCard)(scheduleAddCard);
						break;
					case 219:
						addStatusEffetInfo = new AddStatusEffetInfo();
						if (valueCase_ == (ValueOneofCase)(61))
						{
							num = 224;
							continue;
						}
						goto IL_0924;
					case 295:
						((Cfg.Commoneffect.PreviewOpponentInfo)(previewOpponentInfo)).MergeFrom((Cfg.Commoneffect.PreviewOpponentInfo)(((Cfg.Commoneffect.CultivationEffectBase)(this)).PreviewOpponentInfo));
						goto IL_1b2b;
					case 319:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(addStageStory));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).AddStageStory = (Cfg.Commoneffect.AddStageStory)(addStageStory);
						break;
					case 229:
						copyStatus = new CopyStatus();
						if (valueCase_ == (ValueOneofCase)(10))
						{
							num = 159;
							continue;
						}
						goto IL_193b;
					case 138:
						if (num2 != (uint)(610))
						{
							goto IL_15f7;
						}
						num = 225;
						continue;
					case 163:
						teamMateProbModifyReward = new TeamMateProbModifyReward();
						if (valueCase_ == (ValueOneofCase)73)
						{
							num = 124;
							continue;
						}
						goto IL_260b;
					case 228:
						((Cfg.Commoneffect.ChessCardUpgradeExtraTimes)(chessCardUpgradeExtraTimes)).MergeFrom((Cfg.Commoneffect.ChessCardUpgradeExtraTimes)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardUpgradeExtraTimes));
						goto IL_31db;
					case 35:
						if (num2 != (uint)170)
						{
							goto IL_15f7;
						}
						num = 142;
						continue;
					case 178:
						if (num2 != (uint)546)
						{
							goto IL_15f7;
						}
						num = 34;
						continue;
					case 210:
						((Cfg.Commoneffect.ModifyScheduleReward)(modifyScheduleReward)).MergeFrom((Cfg.Commoneffect.ModifyScheduleReward)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyScheduleReward));
						goto IL_2a84;
					case 131:
						overPressure = new OverPressure();
						if (valueCase_ == (ValueOneofCase)(4))
						{
							num = 195;
							continue;
						}
						goto IL_195f;
					case 159:
						((Cfg.Commoneffect.CopyStatus)(copyStatus)).MergeFrom((Cfg.Commoneffect.CopyStatus)(((Cfg.Commoneffect.CultivationEffectBase)(this)).CopyStatus));
						goto IL_193b;
					case 217:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(mustNoBattle));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).MustNoBattle = (Cfg.Commoneffect.MustNoBattle)(mustNoBattle);
						break;
					case 161:
						nightChatClearNegtiveStatus = new NightChatClearNegtiveStatus();
						if (valueCase_ == (ValueOneofCase)55)
						{
							num = 234;
							continue;
						}
						goto IL_2079;
					case 61:
						addStageStory = new AddStageStory();
						if (valueCase_ == (ValueOneofCase)37)
						{
							num = 197;
							continue;
						}
						goto IL_3534;
					case 200:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(previewOpponentInfo));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).PreviewOpponentInfo = (Cfg.Commoneffect.PreviewOpponentInfo)(previewOpponentInfo);
						break;
					case 135:
						num = ((num2 == (uint)234) ? 168 : 148);
						continue;
					case 286:
						num = ((num2 == (uint)(26)) ? 244 : 330);
						continue;
					case 299:
						battleFailCompensation = new BattleFailCompensation();
						if (valueCase_ == (ValueOneofCase)66)
						{
							num = 269;
							continue;
						}
						goto IL_3943;
					case 203:
						gainObjBeforeStart = new GainObjBeforeStart();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((1701099547), (-457783901)))
						{
							num = 2;
							continue;
						}
						goto IL_23a8;
					case 194:
						modifyScheduleReward = new ModifyScheduleReward();
						if (valueCase_ == (ValueOneofCase)23)
						{
							num = 210;
							continue;
						}
						goto IL_2a84;
					case 284:
						auraCopyStatusWhenGetNewToOther = new AuraCopyStatusWhenGetNewToOther();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-883016648), (883016679)))
						{
							num = 86;
							continue;
						}
						goto IL_160f;
					case 144:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(nightBattle));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).NightBattle = (Cfg.Commoneffect.NightBattle)(nightBattle);
						break;
					case 276:
						num = ((num2 > (uint)354) ? 13 : 145);
						continue;
					case 298:
						num = ((num2 != (uint)ExprUtility.Xor((1034375949), (1034375511))) ? 138 : 272);
						continue;
					case 162:
						num = ((num2 == (uint)162) ? 169 : 35);
						continue;
					case 202:
						gainRandomChessBeforeStart = new GainRandomChessBeforeStart();
						if (valueCase_ == (ValueOneofCase)51)
						{
							num = 120;
							continue;
						}
						goto IL_32ba;
					case 50:
						((Cfg.Commoneffect.ExtraLiveId)(extraLiveId)).MergeFrom((Cfg.Commoneffect.ExtraLiveId)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraLiveId));
						goto IL_1d5b;
					case 165:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(addStatusEffetInfo));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).AddStatusEffetInfo = (Cfg.Commoneffect.AddStatusEffetInfo)(addStatusEffetInfo);
						break;
					case 264:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(liveGuestAssistEffect));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveGuestAssistEffect = (Cfg.Commoneffect.LiveGuestAssistEffect)(liveGuestAssistEffect);
						break;
					case 132:
						stockInvestmentEffect = new StockInvestmentEffect();
						if (valueCase_ == (ValueOneofCase)(67))
						{
							num = 12;
							continue;
						}
						goto IL_2850;
					case 211:
						((Cfg.Commoneffect.ShopRefreshPTDecreasement)(shopRefreshPTDecreasement)).MergeFrom((Cfg.Commoneffect.ShopRefreshPTDecreasement)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopRefreshPTDecreasement));
						goto IL_05da;
					case 78:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(shopInitLevel));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopInitLevel = (Cfg.Commoneffect.ShopInitLevel)(shopInitLevel);
						break;
					case 62:
						num = ((num2 != (uint)98) ? 329 : 5);
						continue;
					case 33:
						remainTimesIncreasement = new RemainTimesIncreasement();
						if (valueCase_ == (ValueOneofCase)(53))
						{
							num = 107;
							continue;
						}
						goto IL_25d7;
					case 81:
						num = ((num2 > (uint)ExprUtility.Xor((-1305929315), (-1305928745))) ? 193 : 335);
						continue;
					case 190:
						if (num2 != (uint)(338))
						{
							goto IL_15f7;
						}
						num = 87;
						continue;
					case 277:
						if (num2 != (uint)(154))
						{
							goto IL_15f7;
						}
						num = 232;
						continue;
					case 145:
						num = ((num2 != (uint)(346)) ? 157 : 173);
						continue;
					case 6:
						oversleepEffect = new OversleepEffect();
						if (valueCase_ == (ValueOneofCase)57)
						{
							num = 170;
							continue;
						}
						goto IL_3495;
					case 148:
						if (num2 != (uint)ExprUtility.Xor((-420831899), (-420831849)))
						{
							goto IL_15f7;
						}
						num = 333;
						continue;
					case 147:
						if (num2 != (uint)ExprUtility.Add((-724322651), (724322957)))
						{
							goto IL_15f7;
						}
						num = 40;
						continue;
					case 332:
						num = ((num2 <= (uint)570) ? 112 : 81);
						continue;
					case 164:
						num = ((num2 != (uint)(562)) ? 21 : 64);
						continue;
					case 139:
						((Cfg.Commoneffect.GainChessBeforeStart)(gainChessBeforeStart)).MergeFrom((Cfg.Commoneffect.GainChessBeforeStart)(((Cfg.Commoneffect.CultivationEffectBase)(this)).GainChessBeforeStart));
						goto IL_184c;
					case 59:
						if (num2 == (uint)282)
						{
							num = 331;
							continue;
						}
						goto IL_15f7;
					case 188:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(shopCardGroup));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardGroup = (Cfg.Commoneffect.ShopCardGroup)(shopCardGroup);
						break;
					case 149:
						mustSchedule = new MustSchedule();
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 287;
							continue;
						}
						goto IL_38bf;
					case 251:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(chessCardUpgradeCostModification));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardUpgradeCostModification = (Cfg.Commoneffect.ChessCardUpgradeCostModification)(chessCardUpgradeCostModification);
						break;
					case 58:
						((Cfg.Commoneffect.ShopCardRarity)(shopCardRarity)).MergeFrom((Cfg.Commoneffect.ShopCardRarity)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardRarity));
						goto IL_2adc;
					case 103:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(setStoryVariable));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).SetStoryVariable = (Cfg.Commoneffect.SetStoryVariable)(setStoryVariable);
						break;
					case 313:
						num = ((num2 <= (uint)(506)) ? 23 : 322);
						continue;
					case 71:
						gainMercenaryBeforeStart = new GainMercenaryBeforeStart();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((2107430259), (2107430211)))
						{
							num = 90;
							continue;
						}
						goto IL_1166;
					case 269:
						((Cfg.Commoneffect.BattleFailCompensation)(battleFailCompensation)).MergeFrom((Cfg.Commoneffect.BattleFailCompensation)(((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleFailCompensation));
						goto IL_3943;
					case 306:
						if (num2 != (uint)(378))
						{
							goto IL_15f7;
						}
						num = 315;
						continue;
					case 84:
						num = ((num2 <= (uint)(154)) ? 155 : 323);
						continue;
					case 77:
						((Cfg.Commoneffect.TraningExralPercentModification)(traningExralPercentModification)).MergeFrom((Cfg.Commoneffect.TraningExralPercentModification)(((Cfg.Commoneffect.CultivationEffectBase)(this)).TraningExralPercentModification));
						goto IL_073e;
					case 315:
						shopRefreshPTDecreasement = new ShopRefreshPTDecreasement();
						if (valueCase_ == (ValueOneofCase)47)
						{
							num = 211;
							continue;
						}
						goto IL_05da;
					case 255:
						((Cfg.Commoneffect.AddNumericSkill)(addNumericSkill)).MergeFrom((Cfg.Commoneffect.AddNumericSkill)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AddNumericSkill));
						goto IL_1834;
					case 242:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(modifyScheduleReward));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyScheduleReward = (Cfg.Commoneffect.ModifyScheduleReward)(modifyScheduleReward);
						break;
					case 154:
						num = ((num2 != (uint)ExprUtility.Xor((-809518643), (-809518121))) ? 178 : 132);
						continue;
					case 36:
						mustNoBattle = new MustNoBattle();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((1470916642), (1470916667)))
						{
							num = 327;
							continue;
						}
						goto IL_315e;
					case 262:
						disableSchedule = new DisableSchedule();
						if (valueCase_ == (ValueOneofCase)(1))
						{
							num = 258;
							continue;
						}
						goto IL_1603;
					case 22:
						((Cfg.Commoneffect.ModifyStatusTime)(modifyStatusTime)).MergeFrom((Cfg.Commoneffect.ModifyStatusTime)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyStatusTime));
						goto IL_25e3;
					case 279:
						teamLiveTrainProbModifyReward = new TeamLiveTrainProbModifyReward();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((568831901), (568831959)))
						{
							num = 153;
							continue;
						}
						goto IL_1a0e;
					case 14:
						num = ((num2 > (uint)186) ? 220 : 158);
						continue;
					case 93:
						num = ((num2 != (uint)(10)) ? 110 : 262);
						continue;
					case 320:
						((Cfg.Commoneffect.ShopCardGroup)(shopCardGroup)).MergeFrom((Cfg.Commoneffect.ShopCardGroup)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardGroup));
						goto IL_08d7;
					case 231:
						gainCellBoxBeforeStart = new GainCellBoxBeforeStart();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((582985239), (-582985187)))
						{
							num = 117;
							continue;
						}
						goto IL_20ad;
					case 122:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(gainMercenaryBeforeStart));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).GainMercenaryBeforeStart = (Cfg.Commoneffect.GainMercenaryBeforeStart)(gainMercenaryBeforeStart);
						break;
					case 114:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(gossipTogether));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).GossipTogether = (Cfg.Commoneffect.GossipTogether)(gossipTogether);
						break;
					case 64:
						extraArrangement = new ExtraArrangement();
						if (valueCase_ == (ValueOneofCase)(70))
						{
							num = 29;
							continue;
						}
						goto IL_2116;
					case 333:
						intelExtraCountInfo = new IntelExtraCountInfo();
						if (valueCase_ == (ValueOneofCase)(0x23965891 ^ 597055631))
						{
							num = 304;
							continue;
						}
						goto IL_05c2;
					case 302:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(extraLiveId));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraLiveId = (Cfg.Commoneffect.ExtraLiveId)(extraLiveId);
						break;
					case 65:
						num = ((num2 != (uint)(42)) ? 100 : 41);
						continue;
					case 289:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(battleResultExtraChessCard));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleResultExtraChessCard = (Cfg.Commoneffect.BattleResultExtraChessCard)(battleResultExtraChessCard);
						break;
					case 110:
						if (num2 != (uint)18)
						{
							goto IL_15f7;
						}
						num = 149;
						continue;
					case 10:
						mustNotFollowSchedule = new MustNotFollowSchedule();
						if (valueCase_ == (ValueOneofCase)(33))
						{
							num = 28;
							continue;
						}
						goto IL_2b04;
					case 69:
						if (num2 != (uint)(0x654CD93D ^ 1699535063))
						{
							goto IL_15f7;
						}
						num = 219;
						continue;
					case 109:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 223:
						num = ((num2 != (uint)ExprUtility.Add((588497653), (-588497171))) ? 69 : 176);
						continue;
					case 267:
						healingMeeting = new HealingMeeting();
						if (valueCase_ == (ValueOneofCase)(63))
						{
							num = 56;
							continue;
						}
						goto IL_1671;
					case 89:
						modifyTeamStats = new ModifyTeamStats();
						if (valueCase_ == (ValueOneofCase)(11))
						{
							num = 136;
							continue;
						}
						goto IL_2a44;
					case 15:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(copyStatus));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).CopyStatus = (Cfg.Commoneffect.CopyStatus)(copyStatus);
						break;
					case 104:
						((Cfg.Commoneffect.ShopInitLevel)(shopInitLevel)).MergeFrom((Cfg.Commoneffect.ShopInitLevel)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopInitLevel));
						goto IL_16e6;
					case 260:
						num = ((num2 > (uint)266) ? 212 : 261);
						continue;
					case 176:
						amFree = new IAmFree();
						if (valueCase_ == (ValueOneofCase)60)
						{
							num = 297;
							continue;
						}
						goto IL_24e5;
					case 308:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(scriptCompleteFavorabilityModification));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).ScriptCompleteFavorabilityModification = (Cfg.Commoneffect.ScriptCompleteFavorabilityModification)(scriptCompleteFavorabilityModification);
						break;
					case 232:
						addOrRemoveStatus = new AddOrRemoveStatus();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-603827156), (603827175)))
						{
							num = 105;
							continue;
						}
						goto IL_23b4;
					case 34:
						gossipTogether = new GossipTogether();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-1372218489), (-1372218429)))
						{
							num = 187;
							continue;
						}
						goto IL_12c7;
					case 227:
						num = ((num2 == (uint)(426)) ? 33 : 218);
						continue;
					case 11:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(gainObjBeforeStart));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).GainObjBeforeStart = (Cfg.Commoneffect.GainObjBeforeStart)(gainObjBeforeStart);
						break;
					case 209:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(pressureBlastTrigger));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).PressureBlastTrigger = (Cfg.Commoneffect.PressureBlastTrigger)(pressureBlastTrigger);
						break;
					case 221:
						if (num2 != (uint)90)
						{
							goto IL_15f7;
						}
						num = 89;
						continue;
					case 280:
						if (num2 != (uint)ExprUtility.Add((1108619749), (-1108619635)))
						{
							goto IL_15f7;
						}
						num = 310;
						continue;
					case 205:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(reducePressurePill));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).ReducePressurePill = (Cfg.Commoneffect.ReducePressurePill)(reducePressurePill);
						break;
					case 86:
						((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(auraCopyStatusWhenGetNewToOther)).MergeFrom((Cfg.Commoneffect.AuraCopyStatusWhenGetNewToOther)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AuraCopyStatusWhenGetNewToOther));
						goto IL_160f;
					case 45:
						((Cfg.Commoneffect.MemoryCardAura)(memoryCardAura)).MergeFrom((Cfg.Commoneffect.MemoryCardAura)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MemoryCardAura));
						goto IL_06c9;
					case 233:
						num = ((num2 == (uint)466) ? 99 : 44);
						continue;
					case 113:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(fishingEffect));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).FishingEffect = (Cfg.Commoneffect.FishingEffect)(fishingEffect);
						break;
					case 288:
						((Cfg.Commoneffect.LiveGuestAssistEffect)(liveGuestAssistEffect)).MergeFrom((Cfg.Commoneffect.LiveGuestAssistEffect)(((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveGuestAssistEffect));
						goto IL_0930;
					case 335:
						num = ((num2 != (uint)(578)) ? 102 : 160);
						continue;
					case 160:
						chessCardUpgradeExtraTimes = new ChessCardUpgradeExtraTimes();
						if (valueCase_ == (ValueOneofCase)72)
						{
							num = 228;
							continue;
						}
						goto IL_31db;
					case 245:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(teamMateProbModifyReward));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).TeamMateProbModifyReward = (Cfg.Commoneffect.TeamMateProbModifyReward)(teamMateProbModifyReward);
						break;
					case 184:
						if (num2 != (uint)458)
						{
							goto IL_15f7;
						}
						num = 6;
						continue;
					case 48:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(mustBattle));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).MustBattle = (Cfg.Commoneffect.MustBattle)(mustBattle);
						break;
					case 47:
						((Cfg.Commoneffect.NightBattle)(nightBattle)).MergeFrom((Cfg.Commoneffect.NightBattle)(((Cfg.Commoneffect.CultivationEffectBase)(this)).NightBattle));
						goto IL_2de1;
					case 177:
						chessCardBatchBuyDiscount = new ChessCardBatchBuyDiscount();
						if (valueCase_ == (ValueOneofCase)(39))
						{
							num = 27;
							continue;
						}
						goto IL_1947;
					case 254:
						num = ((num2 != (uint)66) ? 303 : 265);
						continue;
					case 312:
						num = ((num2 == (uint)ExprUtility.Xor((399458781), (399458647))) ? 281 : 92);
						continue;
					case 304:
						((Cfg.Commoneffect.IntelExtraCountInfo)(intelExtraCountInfo)).MergeFrom((Cfg.Commoneffect.IntelExtraCountInfo)(((Cfg.Commoneffect.CultivationEffectBase)(this)).IntelExtraCountInfo));
						goto IL_05c2;
					case 53:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(oversleepEffect));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).OversleepEffect = (Cfg.Commoneffect.OversleepEffect)(oversleepEffect);
						break;
					case 297:
						((Cfg.Commoneffect.IAmFree)(amFree)).MergeFrom((Cfg.Commoneffect.IAmFree)(((Cfg.Commoneffect.CultivationEffectBase)(this)).IAmFree));
						goto IL_24e5;
					case 183:
						((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(chessCardWeeklyFreeUpgrade)).MergeFrom((Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardWeeklyFreeUpgrade));
						goto IL_0f19;
					case 215:
						dateDay = new DateDay();
						if (valueCase_ == (ValueOneofCase)(0x7D30D9B4 ^ 2100353423))
						{
							num = 130;
							continue;
						}
						goto IL_247f;
					case 67:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(memoryCardAura));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).MemoryCardAura = (Cfg.Commoneffect.MemoryCardAura)(memoryCardAura);
						break;
					case 171:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(extraArrangement));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraArrangement = (Cfg.Commoneffect.ExtraArrangement)(extraArrangement);
						break;
					case 266:
						((Cfg.Commoneffect.AuraCopyStatusWhenGetNewFromOther)(auraCopyStatusWhenGetNewFromOther)).MergeFrom((Cfg.Commoneffect.AuraCopyStatusWhenGetNewFromOther)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AuraCopyStatusWhenGetNewFromOther));
						goto IL_2a50;
					case 99:
						pleasantVirtueModification = new PleasantVirtueModification();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((1449687789), (-2044524574)))
						{
							num = 17;
							continue;
						}
						goto IL_1be6;
					case 80:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(chessCardUpgradeExtraTimes));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardUpgradeExtraTimes = (Cfg.Commoneffect.ChessCardUpgradeExtraTimes)(chessCardUpgradeExtraTimes);
						break;
					case 285:
						shopCardRarity = new ShopCardRarity();
						if (valueCase_ == (ValueOneofCase)13)
						{
							num = 58;
							continue;
						}
						goto IL_2adc;
					case 116:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(liveDisposable));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveDisposable = (Cfg.Commoneffect.LiveDisposable)(liveDisposable);
						break;
					case 327:
						((Cfg.Commoneffect.MustNoBattle)(mustNoBattle)).MergeFrom((Cfg.Commoneffect.MustNoBattle)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MustNoBattle));
						goto IL_315e;
					case 287:
						((Cfg.Commoneffect.MustSchedule)(mustSchedule)).MergeFrom((Cfg.Commoneffect.MustSchedule)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MustSchedule));
						goto IL_38bf;
					case 4:
						shopCardExtra = new ShopCardExtra();
						if (valueCase_ == (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
						{
							num = 213;
							continue;
						}
						goto IL_219c;
					case 56:
						((Cfg.Commoneffect.HealingMeeting)(healingMeeting)).MergeFrom((Cfg.Commoneffect.HealingMeeting)(((Cfg.Commoneffect.CultivationEffectBase)(this)).HealingMeeting));
						goto IL_1671;
					case 191:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(mustSchedule));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).MustSchedule = (Cfg.Commoneffect.MustSchedule)(mustSchedule);
						break;
					case 213:
						((Cfg.Commoneffect.ShopCardExtra)(shopCardExtra)).MergeFrom((Cfg.Commoneffect.ShopCardExtra)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardExtra));
						goto IL_219c;
					case 119:
						enemyP1ExtraSkill = new EnemyP1ExtraSkill();
						if (valueCase_ == (ValueOneofCase)18)
						{
							num = 182;
							continue;
						}
						goto IL_3176;
					case 137:
						((Cfg.Commoneffect.MemoryCardInit)(memoryCardInit)).MergeFrom((Cfg.Commoneffect.MemoryCardInit)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MemoryCardInit));
						goto IL_2f92;
					case 268:
						if (num2 == (uint)(322))
						{
							num = 309;
							continue;
						}
						goto IL_15f7;
					case 155:
						num = ((num2 <= (uint)ExprUtility.Xor((568831901), (568831959))) ? 37 : 141);
						continue;
					case 51:
						num = ((num2 == (uint)(386)) ? 71 : 208);
						continue;
					case 329:
						num = ((num2 == (uint)106) ? 285 : 280);
						continue;
					case 187:
						((Cfg.Commoneffect.GossipTogether)(gossipTogether)).MergeFrom((Cfg.Commoneffect.GossipTogether)(((Cfg.Commoneffect.CultivationEffectBase)(this)).GossipTogether));
						goto IL_12c7;
					case 172:
						num = ((num2 != (uint)ExprUtility.Add((1918948885), (-1918948627))) ? 226 : 66);
						continue;
					case 158:
						num = ((num2 <= (uint)170) ? 162 : 125);
						continue;
					case 30:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(liveExralPercentModification));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveExralPercentModification = (Cfg.Commoneffect.LiveExralPercentModification)(liveExralPercentModification);
						break;
					case 17:
						((Cfg.Commoneffect.PleasantVirtueModification)(pleasantVirtueModification)).MergeFrom((Cfg.Commoneffect.PleasantVirtueModification)(((Cfg.Commoneffect.CultivationEffectBase)(this)).PleasantVirtueModification));
						goto IL_1be6;
					case 192:
						((Cfg.Commoneffect.TrainDisposable)(trainDisposable)).MergeFrom((Cfg.Commoneffect.TrainDisposable)(((Cfg.Commoneffect.CultivationEffectBase)(this)).TrainDisposable));
						goto IL_1b70;
					case 31:
						num = ((num2 != (uint)450) ? 184 : 282);
						continue;
					case 2:
						((Cfg.Commoneffect.GainObjBeforeStart)(gainObjBeforeStart)).MergeFrom((Cfg.Commoneffect.GainObjBeforeStart)(((Cfg.Commoneffect.CultivationEffectBase)(this)).GainObjBeforeStart));
						goto IL_23a8;
					case 296:
						((Cfg.Commoneffect.LiveExralPercentModification)(liveExralPercentModification)).MergeFrom((Cfg.Commoneffect.LiveExralPercentModification)(((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveExralPercentModification));
						goto IL_0c74;
					case 250:
						((Cfg.Commoneffect.MustBattle)(mustBattle)).MergeFrom((Cfg.Commoneffect.MustBattle)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MustBattle));
						goto IL_385d;
					case 224:
						((Cfg.Commoneffect.AddStatusEffetInfo)(addStatusEffetInfo)).MergeFrom((Cfg.Commoneffect.AddStatusEffetInfo)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AddStatusEffetInfo));
						goto IL_0924;
					case 259:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(chessCardBatchBuyDiscount));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardBatchBuyDiscount = (Cfg.Commoneffect.ChessCardBatchBuyDiscount)(chessCardBatchBuyDiscount);
						break;
					case 118:
						battleSkill = new BattleSkill();
						if (valueCase_ == (ValueOneofCase)16)
						{
							num = 75;
							continue;
						}
						goto IL_1395;
					case 323:
						num = ((num2 > (uint)(226)) ? 260 : 14);
						continue;
					case 49:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(mustNotFollowSchedule));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).MustNotFollowSchedule = (Cfg.Commoneffect.MustNotFollowSchedule)(mustNotFollowSchedule);
						break;
					case 88:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(specialityModification));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).SpecialityModification = (Cfg.Commoneffect.SpecialityModification)(specialityModification);
						break;
					case 321:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(addOrRemoveStatus));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).AddOrRemoveStatus = (Cfg.Commoneffect.AddOrRemoveStatus)(addOrRemoveStatus);
						break;
					case 273:
						num = ((num2 <= (uint)(434)) ? 227 : 230);
						continue;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(teamLiveTrainProbModifyReward));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).TeamLiveTrainProbModifyReward = (Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(teamLiveTrainProbModifyReward);
						break;
					case 130:
						((Cfg.Commoneffect.DateDay)(dateDay)).MergeFrom((Cfg.Commoneffect.DateDay)(((Cfg.Commoneffect.CultivationEffectBase)(this)).DateDay));
						goto IL_247f;
					case 83:
						num = ((num2 > (uint)(418)) ? 273 : 249);
						continue;
					case 208:
						if (num2 == (uint)(394))
						{
							num = 203;
							continue;
						}
						goto IL_15f7;
					case 167:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 166:
						num = ((num2 > (uint)458) ? 175 : 290);
						continue;
					case 189:
						((Cfg.Commoneffect.PressureBlastTrigger)(pressureBlastTrigger)).MergeFrom((Cfg.Commoneffect.PressureBlastTrigger)(((Cfg.Commoneffect.CultivationEffectBase)(this)).PressureBlastTrigger));
						goto IL_0b5c;
					case 19:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(nightChatPressureDecreaseModification));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatPressureDecreaseModification = (Cfg.Commoneffect.NightChatPressureDecreaseModification)(nightChatPressureDecreaseModification);
						break;
					case 182:
						((Cfg.Commoneffect.EnemyP1ExtraSkill)(enemyP1ExtraSkill)).MergeFrom((Cfg.Commoneffect.EnemyP1ExtraSkill)(((Cfg.Commoneffect.CultivationEffectBase)(this)).EnemyP1ExtraSkill));
						goto IL_3176;
					case 151:
						traningExralPercentModification = new TraningExralPercentModification();
						if (valueCase_ == (ValueOneofCase)(0x663CB294 ^ 1715253903))
						{
							num = 77;
							continue;
						}
						goto IL_073e;
					case 97:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(mustScheduleOnly));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).MustScheduleOnly = (Cfg.Commoneffect.MustScheduleOnly)(mustScheduleOnly);
						break;
					case 126:
						liveGuestAssistEffect = new LiveGuestAssistEffect();
						if (valueCase_ == (ValueOneofCase)(65))
						{
							num = 288;
							continue;
						}
						goto IL_0930;
					case 157:
						if (num2 != (uint)354)
						{
							goto IL_15f7;
						}
						num = 55;
						continue;
					case 274:
						specialityModification = new SpecialityModification();
						if (valueCase_ == (ValueOneofCase)28)
						{
							num = 326;
							continue;
						}
						goto IL_0acb;
					case 220:
						num = ((num2 > (uint)202) ? 46 : 207);
						continue;
					case 325:
						num = ((num2 > (uint)(338)) ? 276 : 115);
						continue;
					case 92:
						num = ((num2 != (uint)(146)) ? 277 : 119);
						continue;
					case 123:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(remainTimesIncreasement));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).RemainTimesIncreasement = (Cfg.Commoneffect.RemainTimesIncreasement)(remainTimesIncreasement);
						break;
					case 127:
						num = ((num2 == (uint)(402)) ? 239 : 76);
						continue;
					case 199:
						((Cfg.Commoneffect.ScriptCompleteFavorabilityModification)(scriptCompleteFavorabilityModification)).MergeFrom((Cfg.Commoneffect.ScriptCompleteFavorabilityModification)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ScriptCompleteFavorabilityModification));
						goto IL_2002;
					case 95:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(dateDay));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).DateDay = (Cfg.Commoneffect.DateDay)(dateDay);
						break;
					case 136:
						((Cfg.Commoneffect.ModifyTeamStats)(modifyTeamStats)).MergeFrom((Cfg.Commoneffect.ModifyTeamStats)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyTeamStats));
						goto IL_2a44;
					case 5:
						shopCardPrice = new ShopCardPrice();
						if (valueCase_ == (ValueOneofCase)(12))
						{
							num = 9;
							continue;
						}
						goto IL_3414;
					case 236:
						num = ((num2 > (uint)90) ? 62 : 247);
						continue;
					case 153:
						((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(teamLiveTrainProbModifyReward)).MergeFrom((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(((Cfg.Commoneffect.CultivationEffectBase)(this)).TeamLiveTrainProbModifyReward));
						goto IL_1a0e;
					case 26:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(overPressure));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).OverPressure = (Cfg.Commoneffect.OverPressure)(overPressure);
						break;
					case 66:
						auraCopyStatusWhenGetNewFromOther = new AuraCopyStatusWhenGetNewFromOther();
						if (valueCase_ == (ValueOneofCase)32)
						{
							num = 266;
							continue;
						}
						goto IL_2a50;
					case 275:
						((Cfg.Commoneffect.FishingEffect)(fishingEffect)).MergeFrom((Cfg.Commoneffect.FishingEffect)(((Cfg.Commoneffect.CultivationEffectBase)(this)).FishingEffect));
						goto IL_1b43;
					case 263:
						if (num2 == (uint)186)
						{
							num = 194;
							continue;
						}
						goto IL_15f7;
					case 9:
						((Cfg.Commoneffect.ShopCardPrice)(shopCardPrice)).MergeFrom((Cfg.Commoneffect.ShopCardPrice)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardPrice));
						goto IL_3414;
					case 253:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(scheduleStressModification));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).ScheduleStressModification = (Cfg.Commoneffect.ScheduleStressModification)(scheduleStressModification);
						break;
					case 43:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(shopCardExtra));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardExtra = (Cfg.Commoneffect.ShopCardExtra)(shopCardExtra);
						break;
					case 258:
						((Cfg.Commoneffect.DisableSchedule)(disableSchedule)).MergeFrom((Cfg.Commoneffect.DisableSchedule)(((Cfg.Commoneffect.CultivationEffectBase)(this)).DisableSchedule));
						goto IL_1603;
					case 216:
						((Cfg.Commoneffect.IAmFreeByStory)(amFreeByStory)).MergeFrom((Cfg.Commoneffect.IAmFreeByStory)(((Cfg.Commoneffect.CultivationEffectBase)(this)).IAmFreeByStory));
						goto IL_0dbb;
					case 37:
						num = ((num2 > (uint)34) ? 246 : 257);
						continue;
					case 197:
						((Cfg.Commoneffect.AddStageStory)(addStageStory)).MergeFrom((Cfg.Commoneffect.AddStageStory)(((Cfg.Commoneffect.CultivationEffectBase)(this)).AddStageStory));
						goto IL_3534;
					case 256:
						trainDisposable = new TrainDisposable();
						if (valueCase_ == (ValueOneofCase)6)
						{
							num = 192;
							continue;
						}
						goto IL_1b70;
					case 79:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(shopCardRarity));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).ShopCardRarity = (Cfg.Commoneffect.ShopCardRarity)(shopCardRarity);
						break;
					case 257:
						num = ((num2 > (uint)18) ? 286 : 93);
						continue;
					case 111:
						((Cfg.Commoneffect.NightChatPressureDecreaseModification)(nightChatPressureDecreaseModification)).MergeFrom((Cfg.Commoneffect.NightChatPressureDecreaseModification)(((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatPressureDecreaseModification));
						goto IL_17e9;
					case 25:
						num = ((num2 == (uint)(554)) ? 314 : 164);
						continue;
					case 207:
						num = ((num2 != (uint)ExprUtility.Add((1014709461), (-1014709267))) ? 85 : 334);
						continue;
					case 237:
						((Cfg.Commoneffect.LiveDisposable)(liveDisposable)).MergeFrom((Cfg.Commoneffect.LiveDisposable)(((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveDisposable));
						goto IL_176b;
					case 121:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(chessCardWeeklyFreeUpgrade));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardWeeklyFreeUpgrade = (Cfg.Commoneffect.ChessCardWeeklyFreeUpgrade)(chessCardWeeklyFreeUpgrade);
						break;
					case 32:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(nightChatClearNegtiveStatus));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatClearNegtiveStatus = (Cfg.Commoneffect.NightChatClearNegtiveStatus)(nightChatClearNegtiveStatus);
						break;
					case 98:
						num = ((num2 <= (uint)ExprUtility.Xor((1699535165), (1699535063))) ? 181 : 313);
						continue;
					case 70:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(battleFailCompensation));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).BattleFailCompensation = (Cfg.Commoneffect.BattleFailCompensation)(battleFailCompensation);
						break;
					case 278:
						((Cfg.Commoneffect.ChessCardUpgradeCostModification)(chessCardUpgradeCostModification)).MergeFrom((Cfg.Commoneffect.ChessCardUpgradeCostModification)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ChessCardUpgradeCostModification));
						goto IL_2c7e;
					case 218:
						if (num2 != (uint)ExprUtility.Xor((2023776805), (2023777175)))
						{
							goto IL_15f7;
						}
						num = 271;
						continue;
					case 230:
						num = ((num2 == (uint)(442)) ? 161 : 31);
						continue;
					case 129:
						modifyScheduleCharacterAttr = new ModifyScheduleCharacterAttr();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2138361805), (-2138361779)))
						{
							num = 39;
							continue;
						}
						goto IL_060a;
					case 247:
						num = ((num2 == (uint)82) ? 229 : 221);
						continue;
					case 55:
						scriptCompleteFavorabilityModification = new ScriptCompleteFavorabilityModification();
						if (valueCase_ == (ValueOneofCase)(44))
						{
							num = 199;
							continue;
						}
						goto IL_2002;
					case 239:
						gainChessBeforeStart = new GainChessBeforeStart();
						if (valueCase_ == (ValueOneofCase)(50))
						{
							num = 139;
							continue;
						}
						goto IL_184c;
					case 300:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(liveMemmerCount));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).LiveMemmerCount = (Cfg.Commoneffect.LiveMemmerCount)(liveMemmerCount);
						break;
					case 204:
						((Cfg.Commoneffect.IncreasePressure)(increasePressure)).MergeFrom((Cfg.Commoneffect.IncreasePressure)(((Cfg.Commoneffect.CultivationEffectBase)(this)).IncreasePressure));
						goto IL_15ad;
					case 124:
						((Cfg.Commoneffect.TeamMateProbModifyReward)(teamMateProbModifyReward)).MergeFrom((Cfg.Commoneffect.TeamMateProbModifyReward)(((Cfg.Commoneffect.CultivationEffectBase)(this)).TeamMateProbModifyReward));
						goto IL_260b;
					case 180:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(memoryCardInit));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).MemoryCardInit = (Cfg.Commoneffect.MemoryCardInit)(memoryCardInit);
						break;
					case 309:
						chessCardUpgradeCostModification = new ChessCardUpgradeCostModification();
						if (valueCase_ == (ValueOneofCase)(40))
						{
							num = 278;
							continue;
						}
						goto IL_2c7e;
					case 38:
						nightChatDisposable = new NightChatDisposable();
						if (valueCase_ == (ValueOneofCase)7)
						{
							num = 57;
							continue;
						}
						goto IL_3577;
					case 193:
						num = ((num2 == (uint)594) ? 279 : 298);
						continue;
					case 12:
						((Cfg.Commoneffect.StockInvestmentEffect)(stockInvestmentEffect)).MergeFrom((Cfg.Commoneffect.StockInvestmentEffect)(((Cfg.Commoneffect.CultivationEffectBase)(this)).StockInvestmentEffect));
						goto IL_2850;
					case 107:
						((Cfg.Commoneffect.RemainTimesIncreasement)(remainTimesIncreasement)).MergeFrom((Cfg.Commoneffect.RemainTimesIncreasement)(((Cfg.Commoneffect.CultivationEffectBase)(this)).RemainTimesIncreasement));
						goto IL_25d7;
					case 186:
						((Cfg.Commoneffect.SetStoryVariable)(setStoryVariable)).MergeFrom((Cfg.Commoneffect.SetStoryVariable)(((Cfg.Commoneffect.CultivationEffectBase)(this)).SetStoryVariable));
						goto IL_1d89;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(increasePressure));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).IncreasePressure = (Cfg.Commoneffect.IncreasePressure)(increasePressure);
						break;
					case 28:
						((Cfg.Commoneffect.MustNotFollowSchedule)(mustNotFollowSchedule)).MergeFrom((Cfg.Commoneffect.MustNotFollowSchedule)(((Cfg.Commoneffect.CultivationEffectBase)(this)).MustNotFollowSchedule));
						goto IL_2b04;
					case 307:
						num = ((num2 != (uint)ExprUtility.Multiply((1449687789), (-2044524574))) ? 254 : 38);
						continue;
					case 169:
						addRandomStatusFromList = new AddRandomStatusFromList();
						if (valueCase_ == (ValueOneofCase)(20))
						{
							num = 146;
							continue;
						}
						goto IL_2fcf;
					case 181:
						num = ((num2 > (uint)474) ? 223 : 233);
						continue;
					case 305:
						extraRewardCondition = new ExtraRewardCondition();
						if (valueCase_ == (ValueOneofCase)9)
						{
							num = 214;
							continue;
						}
						goto IL_39b2;
					case 57:
						((Cfg.Commoneffect.NightChatDisposable)(nightChatDisposable)).MergeFrom((Cfg.Commoneffect.NightChatDisposable)(((Cfg.Commoneffect.CultivationEffectBase)(this)).NightChatDisposable));
						goto IL_3577;
					case 100:
						if (num2 != (uint)ExprUtility.Multiply((204414885), (71198922)))
						{
							goto IL_15f7;
						}
						num = 256;
						continue;
					case 248:
						fishingEffect = new FishingEffect();
						if (valueCase_ == (ValueOneofCase)64)
						{
							num = 275;
							continue;
						}
						goto IL_1b43;
					case 175:
						num = ((num2 > (uint)530) ? 332 : 98);
						continue;
					case 168:
						nightChatPressureDecreaseModification = new NightChatPressureDecreaseModification();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((886044102), (886044123)))
						{
							num = 111;
							continue;
						}
						goto IL_17e9;
					case 291:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(traningExralPercentModification));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).TraningExralPercentModification = (Cfg.Commoneffect.TraningExralPercentModification)(traningExralPercentModification);
						break;
					case 60:
						shopInitLevel = new ShopInitLevel();
						if (valueCase_ == (ValueOneofCase)(41))
						{
							num = 104;
							continue;
						}
						goto IL_16e6;
					case 252:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(enemyP1ExtraSkill));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).EnemyP1ExtraSkill = (Cfg.Commoneffect.EnemyP1ExtraSkill)(enemyP1ExtraSkill);
						break;
					case 141:
						num = ((num2 <= (uint)(114)) ? 236 : 243);
						continue;
					case 212:
						num = ((num2 <= (uint)282) ? 24 : 240);
						continue;
					case 294:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(addNumericSkill));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).AddNumericSkill = (Cfg.Commoneffect.AddNumericSkill)(addNumericSkill);
						break;
					case 29:
						((Cfg.Commoneffect.ExtraArrangement)(extraArrangement)).MergeFrom((Cfg.Commoneffect.ExtraArrangement)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraArrangement));
						goto IL_2116;
					case 170:
						((Cfg.Commoneffect.OversleepEffect)(oversleepEffect)).MergeFrom((Cfg.Commoneffect.OversleepEffect)(((Cfg.Commoneffect.CultivationEffectBase)(this)).OversleepEffect));
						goto IL_3495;
					case 42:
						previewOpponentInfo = new PreviewOpponentInfo();
						if (valueCase_ == (ValueOneofCase)(46))
						{
							num = 295;
							continue;
						}
						goto IL_1b2b;
					case 198:
						pressureBlastTrigger = new PressureBlastTrigger();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((982239153), (-982239091)))
						{
							num = 189;
							continue;
						}
						goto IL_0b5c;
					case 326:
						((Cfg.Commoneffect.SpecialityModification)(specialityModification)).MergeFrom((Cfg.Commoneffect.SpecialityModification)(((Cfg.Commoneffect.CultivationEffectBase)(this)).SpecialityModification));
						goto IL_0acb;
					default:
						num = ((num2 > (uint)(306)) ? 166 : 84);
						continue;
					case 150:
						num = ((num2 == (uint)(122)) ? 4 : 1);
						continue;
					case 206:
						((Cfg.Commoneffect.ScheduleStressModification)(scheduleStressModification)).MergeFrom((Cfg.Commoneffect.ScheduleStressModification)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ScheduleStressModification));
						goto IL_2c0d;
					case 39:
						((Cfg.Commoneffect.ModifyScheduleCharacterAttr)(modifyScheduleCharacterAttr)).MergeFrom((Cfg.Commoneffect.ModifyScheduleCharacterAttr)(((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyScheduleCharacterAttr));
						goto IL_060a;
					case 106:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(modifyScheduleCharacterAttr));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).ModifyScheduleCharacterAttr = (Cfg.Commoneffect.ModifyScheduleCharacterAttr)(modifyScheduleCharacterAttr);
						break;
					case 40:
						amFreeByStory = new IAmFreeByStory();
						if (valueCase_ == (ValueOneofCase)38)
						{
							num = 216;
							continue;
						}
						goto IL_0dbb;
					case 318:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(disableSchedule));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).DisableSchedule = (Cfg.Commoneffect.DisableSchedule)(disableSchedule);
						break;
					case 96:
						setStoryVariable = new SetStoryVariable();
						if (valueCase_ == (ValueOneofCase)36)
						{
							num = 186;
							continue;
						}
						goto IL_1d89;
					case 225:
						liveExralPercentModification = new LiveExralPercentModification();
						if (valueCase_ == (ValueOneofCase)76)
						{
							num = 296;
							continue;
						}
						goto IL_0c74;
					case 272:
						mustScheduleOnly = new MustScheduleOnly();
						if (valueCase_ == (ValueOneofCase)75)
						{
							num = 74;
							continue;
						}
						goto IL_21b4;
					case 13:
						num = ((num2 != (uint)(362)) ? 134 : 91);
						continue;
					case 52:
						if (num2 == (uint)(226))
						{
							num = 274;
							continue;
						}
						goto IL_15f7;
					case 23:
						num = ((num2 != (uint)ExprUtility.Add((-1366739867), (1366740365))) ? 292 : 198);
						continue;
					case 328:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(pleasantVirtueModification));
						((Cfg.Commoneffect.CultivationEffectBase)(this)).PleasantVirtueModification = (Cfg.Commoneffect.PleasantVirtueModification)(pleasantVirtueModification);
						break;
					case 20:
						num = ((num2 != (uint)(218)) ? 52 : 151);
						continue;
					case 0:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(extraRewardCondition));
							((Cfg.Commoneffect.CultivationEffectBase)(this)).ExtraRewardCondition = (Cfg.Commoneffect.ExtraRewardCondition)(extraRewardCondition);
							break;
						}
						IL_2fcf:
						num = 16;
						continue;
						IL_25d7:
						num = 123;
						continue;
						IL_05da:
						num = 156;
						continue;
						IL_2850:
						num = 174;
						continue;
						IL_1947:
						num = 259;
						continue;
						IL_1d89:
						num = 103;
						continue;
						IL_160f:
						num = 324;
						continue;
						IL_3577:
						num = 316;
						continue;
						IL_2de1:
						num = 144;
						continue;
						IL_23a8:
						num = 11;
						continue;
						IL_15f7:
						num = 167;
						continue;
						IL_060a:
						num = 106;
						continue;
						IL_3943:
						num = 70;
						continue;
						IL_15ad:
						num = 7;
						continue;
						IL_2c7e:
						num = 251;
						continue;
						IL_17e9:
						num = 19;
						continue;
						IL_3534:
						num = 319;
						continue;
						IL_1395:
						num = 101;
						continue;
						IL_0dbb:
						num = 140;
						continue;
						IL_1b43:
						num = 113;
						continue;
						IL_3212:
						num = 289;
						continue;
						IL_2a84:
						num = 242;
						continue;
						IL_3414:
						num = 317;
						continue;
						IL_2002:
						num = 308;
						continue;
						IL_31db:
						num = 80;
						continue;
						IL_176b:
						num = 116;
						continue;
						IL_260b:
						num = 245;
						continue;
						IL_0acb:
						num = 88;
						continue;
						IL_0b5c:
						num = 209;
						continue;
						IL_193b:
						num = 15;
						continue;
						IL_1b2b:
						num = 200;
						continue;
						IL_0924:
						num = 165;
						continue;
						IL_0c74:
						num = 30;
						continue;
						IL_346d:
						num = 205;
						continue;
						IL_1b70:
						num = 108;
						continue;
						IL_1d5b:
						num = 302;
						continue;
						IL_3641:
						num = 293;
						continue;
						IL_20ad:
						num = 238;
						continue;
						IL_3176:
						num = 252;
						continue;
						IL_219c:
						num = 43;
						continue;
						IL_1be6:
						num = 328;
						continue;
						IL_2a50:
						num = 68;
						continue;
						IL_0f19:
						num = 121;
						continue;
						IL_247f:
						num = 95;
						continue;
						IL_21b4:
						num = 97;
						continue;
						IL_195f:
						num = 26;
						continue;
						IL_0930:
						num = 264;
						continue;
						IL_2079:
						num = 32;
						continue;
						IL_12c7:
						num = 114;
						continue;
						IL_25e3:
						num = 235;
						continue;
						IL_24e5:
						num = 143;
						continue;
						IL_2f92:
						num = 180;
						continue;
						IL_16e6:
						num = 78;
						continue;
						IL_2a44:
						num = 133;
						continue;
						IL_1671:
						num = 179;
						continue;
						IL_1166:
						num = 122;
						continue;
						IL_2b04:
						num = 49;
						continue;
						IL_08d7:
						num = 188;
						continue;
						IL_05c2:
						num = 94;
						continue;
						IL_2116:
						num = 171;
						continue;
						IL_06c9:
						num = 67;
						continue;
						IL_1a0e:
						num = 8;
						continue;
						IL_1834:
						num = 294;
						continue;
						IL_1603:
						num = 318;
						continue;
						IL_315e:
						num = 217;
						continue;
						IL_073e:
						num = 291;
						continue;
						IL_32ba:
						num = 54;
						continue;
						IL_28b0:
						num = 301;
						continue;
						IL_2adc:
						num = 79;
						continue;
						IL_38bf:
						num = 191;
						continue;
						IL_184c:
						num = 222;
						continue;
						IL_23b4:
						num = 321;
						continue;
						IL_39b2:
						num = 0;
						continue;
						IL_385d:
						num = 48;
						continue;
						IL_2c0d:
						num = 253;
						continue;
						IL_3495:
						num = 53;
						continue;
						IL_2c66:
						num = 300;
						continue;
					}
					break;
				}
			}
		}
	}
}
