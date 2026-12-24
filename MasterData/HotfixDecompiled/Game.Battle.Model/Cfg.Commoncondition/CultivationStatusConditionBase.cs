namespace Cfg.Commoncondition
{
	public sealed class CultivationStatusConditionBase : IMessage<CultivationStatusConditionBase>, IMessage, IEquatable<CultivationStatusConditionBase>, IDeepCloneable<CultivationStatusConditionBase>, IBufferMessage
	{
		public enum ValueOneofCase
		{
			None = 0,
			AssistEffectExist = 40,
			DayInitPoint = 16,
			CompleteTxtBubble = 38,
			CharacterRelationInRangeByShowPos = 29,
			LeaderRelationChanged = 6,
			ScheduleFestivalBonus = 23,
			CycleScheduleDay = 39,
			ScheduleWeatherBonus = 22,
			TargetDifficulty = 46,
			IsHealTarget = 24,
			CompleteLogicIDInScript = 15,
			TeamChangeType = 14,
			CharacterHasStatus = 31,
			SameScheduleAsSrc = 4,
			CharacterUnlockRP = 44,
			UIClose = 35,
			HasStatusByTag = 13,
			LeaderRelationInRange = 8,
			CompleteBubbleLogic = 30,
			TargetPosition = 20,
			CharacterInTeam = 32,
			PressureValue = 26,
			CharacterRelationInRange = 28,
			GlobalStoryField = 27,
			RelationTogether = 9,
			CharacterDayArrange = 43,
			ScheduleDayCnt = 3,
			ScheduleIDMatch = 21,
			DayShopSpend = 17,
			TargetScript = 19,
			IsSameWithFree = 25,
			TargetIpId = 18,
			NotInStage = 42,
			HasStatus = 11,
			CompleteStoryIDInScript = 37,
			ScheduleParticipation = 2,
			TeammateRelationChanged = 5,
			CharacterArrange = 36,
			ConditionBattleLastBattleResult = 45,
			BattleParticipation = 10,
			HasStatusByBuffType = 12,
			PressureInRange = 1,
			BattleCharacterAppear = 34,
			DungeonBattleResult = 33,
			CharacterPressureHighest = 41,
			TeammateRelationInRange = 7
		}

		private static readonly MessageParser<CultivationStatusConditionBase> _parser = new MessageParser<CultivationStatusConditionBase>(() => new CultivationStatusConditionBase());

		private UnknownFieldSet _unknownFields;

		public const int AssistEffectExistFieldNumber = 40;

		public const int DayInitPointFieldNumber = 16;

		public const int CompleteTxtBubbleFieldNumber = 38;

		public const int CharacterRelationInRangeByShowPosFieldNumber = 29;

		public const int LeaderRelationChangedFieldNumber = 6;

		public const int ScheduleFestivalBonusFieldNumber = 23;

		public const int CycleScheduleDayFieldNumber = 39;

		public const int ScheduleWeatherBonusFieldNumber = 22;

		public const int TargetDifficultyFieldNumber = 46;

		public const int IsHealTargetFieldNumber = 24;

		public const int CompleteLogicIDInScriptFieldNumber = 15;

		public const int TeamChangeTypeFieldNumber = 14;

		public const int CharacterHasStatusFieldNumber = 31;

		public const int SameScheduleAsSrcFieldNumber = 4;

		public const int CharacterUnlockRPFieldNumber = 44;

		public const int UICloseFieldNumber = 35;

		public const int HasStatusByTagFieldNumber = 13;

		public const int LeaderRelationInRangeFieldNumber = 8;

		public const int CompleteBubbleLogicFieldNumber = 30;

		public const int TargetPositionFieldNumber = 20;

		public const int CharacterInTeamFieldNumber = 32;

		public const int PressureValueFieldNumber = 26;

		public const int CharacterRelationInRangeFieldNumber = 28;

		public const int GlobalStoryFieldFieldNumber = 27;

		public const int RelationTogetherFieldNumber = 9;

		public const int CharacterDayArrangeFieldNumber = 43;

		public const int ScheduleDayCntFieldNumber = 3;

		public const int ScheduleIDMatchFieldNumber = 21;

		public const int DayShopSpendFieldNumber = 17;

		public const int TargetScriptFieldNumber = 19;

		public const int IsSameWithFreeFieldNumber = 25;

		public const int TargetIpIdFieldNumber = 18;

		public const int NotInStageFieldNumber = 42;

		public const int HasStatusFieldNumber = 11;

		public const int CompleteStoryIDInScriptFieldNumber = 37;

		public const int ScheduleParticipationFieldNumber = 2;

		public const int TeammateRelationChangedFieldNumber = 5;

		public const int CharacterArrangeFieldNumber = 36;

		public const int ConditionBattleLastBattleResultFieldNumber = 45;

		public const int BattleParticipationFieldNumber = 10;

		public const int HasStatusByBuffTypeFieldNumber = 12;

		public const int PressureInRangeFieldNumber = 1;

		public const int BattleCharacterAppearFieldNumber = 34;

		public const int DungeonBattleResultFieldNumber = 33;

		public const int CharacterPressureHighestFieldNumber = 41;

		public const int TeammateRelationInRangeFieldNumber = 7;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<CultivationStatusConditionBase> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[36];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.CultivationStatusConditionBase.Descriptor;

		[DebuggerNonUserCode]
		public AssistEffectExist AssistEffectExist
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(40))
						{
							return null;
						}
						break;
					case 0:
						return (AssistEffectExist)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 40;
						goto IL_0061;
					case 3:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 1:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 2;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public DayInitPoint DayInitPoint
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
						return (DayInitPoint)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 16;
						goto IL_005b;
					case 2:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CompleteTxtBubble CompleteTxtBubble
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
						return (CompleteTxtBubble)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 38;
						goto IL_0064;
					case 0:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CharacterRelationInRangeByShowPos CharacterRelationInRangeByShowPos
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
						return (CharacterRelationInRangeByShowPos)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_006a;
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = ExprUtility.Xor((886044102), (886044123));
						goto IL_006a;
					case 0:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public LeaderRelationChanged LeaderRelationChanged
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
						return (LeaderRelationChanged)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 6;
						goto IL_005b;
					case 2:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 0:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 3;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ScheduleFestivalBonus ScheduleFestivalBonus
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
						return (ScheduleFestivalBonus)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 23;
						goto IL_005b;
					case 2:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CycleScheduleDay CycleScheduleDay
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
						return (CycleScheduleDay)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 39;
						goto IL_006a;
					case 0:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ScheduleWeatherBonus ScheduleWeatherBonus
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(22))
						{
							return null;
						}
						break;
					case 0:
						return (ScheduleWeatherBonus)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 22;
						goto IL_0061;
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TargetDifficulty TargetDifficulty
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(46))
						{
							return null;
						}
						break;
					case 0:
						return (TargetDifficulty)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 46;
						goto IL_0061;
					case 2:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public IsHealTarget IsHealTarget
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
						return (IsHealTarget)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 2:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 24;
						goto IL_0061;
					case 0:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 2;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CompleteLogicIDInScript CompleteLogicIDInScript
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
						{
							return null;
						}
						break;
					case 0:
						return (CompleteLogicIDInScript)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = ExprUtility.Xor((2145438344), (2145438343));
						goto IL_006a;
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_006a;
					case 2:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 3;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TeamChangeType TeamChangeType
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((1343776737), (-1343776723)))
						{
							return null;
						}
						break;
					case 0:
						return (TeamChangeType)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 14;
						goto IL_006a;
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 0:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 3;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CharacterHasStatus CharacterHasStatus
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
						return (CharacterHasStatus)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 31;
						goto IL_0061;
					case 3:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 0:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public SameScheduleAsSrc SameScheduleAsSrc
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
						return (SameScheduleAsSrc)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = ExprUtility.Add((2018297415), (-2018297411));
						goto IL_006a;
					case 2:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_006a;
					case 0:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 3;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CharacterUnlockRP CharacterUnlockRP
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(44))
						{
							return null;
						}
						break;
					case 0:
						return (CharacterUnlockRP)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_006a;
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = ExprUtility.Xor((-1719841873), (-1719841917));
						goto IL_006a;
					case 2:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public UIClose UIClose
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
						return (UIClose)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 35;
						goto IL_0061;
					case 2:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public HasStatusByTag HasStatusByTag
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
						return (HasStatusByTag)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 13;
						goto IL_005b;
					case 3:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 2:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public LeaderRelationInRange LeaderRelationInRange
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
						return (LeaderRelationInRange)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 2:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 8;
						goto IL_0064;
					case 0:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 2;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CompleteBubbleLogic CompleteBubbleLogic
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
						return (CompleteBubbleLogic)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0x23965891 ^ 597055631;
						goto IL_0061;
					case 3:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 0:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TargetPosition TargetPosition
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(20))
						{
							return null;
						}
						break;
					case 0:
						return (TargetPosition)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 20;
						goto IL_0061;
					case 2:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CharacterInTeam CharacterInTeam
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
						return (CharacterInTeam)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 32;
						goto IL_005b;
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 2;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public PressureValue PressureValue
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(26))
						{
							return null;
						}
						break;
					case 0:
						return (PressureValue)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 26;
						goto IL_0061;
					case 2:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CharacterRelationInRange CharacterRelationInRange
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
						return (CharacterRelationInRange)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 28;
						goto IL_005b;
					case 0:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public GlobalStoryField GlobalStoryField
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
						return (GlobalStoryField)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0x663CB294 ^ 1715253903;
						goto IL_0061;
					case 2:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public RelationTogether RelationTogether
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
						return (RelationTogether)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 9;
						goto IL_0064;
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 3:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 2;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CharacterDayArrange CharacterDayArrange
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((-239410172), (-239410129)))
						{
							return null;
						}
						break;
					case 0:
						return (CharacterDayArrange)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 43;
						goto IL_0061;
					case 2:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ScheduleDayCnt ScheduleDayCnt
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
						return (ScheduleDayCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 3;
						goto IL_005b;
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ScheduleIDMatch ScheduleIDMatch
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
						return (ScheduleIDMatch)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 21;
						goto IL_006a;
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 3:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 2;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public DayShopSpend DayShopSpend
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
						return (DayShopSpend)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 17;
						goto IL_005b;
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TargetScript TargetScript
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
						return (TargetScript)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 19;
						goto IL_0061;
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 2:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 3;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public IsSameWithFree IsSameWithFree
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
						return (IsSameWithFree)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = ExprUtility.Xor((1470916642), (1470916667));
						goto IL_0073;
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0073;
					case 3:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0073:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 2;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TargetIpId TargetIpId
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
						return (TargetIpId)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 18;
						goto IL_005b;
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 2;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public NotInStage NotInStage
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(42))
						{
							return null;
						}
						break;
					case 0:
						return (NotInStage)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = ExprUtility.Add((-890109571), (890109613));
						goto IL_006a;
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_006a;
					case 2:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 3;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public HasStatus HasStatus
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
						return (HasStatus)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 11;
						goto IL_0061;
					case 2:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CompleteStoryIDInScript CompleteStoryIDInScript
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
						return (CompleteStoryIDInScript)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 2:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 37;
						goto IL_005b;
					case 0:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 2;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ScheduleParticipation ScheduleParticipation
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
						return (ScheduleParticipation)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 2;
						goto IL_0064;
					case 3:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 2:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TeammateRelationChanged TeammateRelationChanged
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
						return (TeammateRelationChanged)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 5;
						goto IL_005b;
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 2:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 3;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CharacterArrange CharacterArrange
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
						return (CharacterArrange)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 36;
						goto IL_005b;
					case 2:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionBattleLastBattleResult ConditionBattleLastBattleResult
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
						return (ConditionBattleLastBattleResult)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 45;
						goto IL_0061;
					case 0:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public BattleParticipation BattleParticipation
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
						return (BattleParticipation)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 10;
						goto IL_0061;
					case 3:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 2:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public HasStatusByBuffType HasStatusByBuffType
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((-2121671537), (-2121671549)))
						{
							return null;
						}
						break;
					case 0:
						return (HasStatusByBuffType)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 12;
						goto IL_006a;
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 0:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 3;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public PressureInRange PressureInRange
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
						return (PressureInRange)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 1;
						goto IL_0061;
					case 2:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public BattleCharacterAppear BattleCharacterAppear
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
						return (BattleCharacterAppear)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 34;
						goto IL_005b;
					case 2:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public DungeonBattleResult DungeonBattleResult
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
						return (DungeonBattleResult)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = ExprUtility.Add((-1712765078), (1712765111));
						goto IL_006a;
					case 3:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_006a;
					case 2:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CharacterPressureHighest CharacterPressureHighest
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
						return (CharacterPressureHighest)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 41;
						goto IL_0061;
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 2;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TeammateRelationInRange TeammateRelationInRange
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
						return (TeammateRelationInRange)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationStatusConditionBase cultivationStatusConditionBase3 = default;
				CultivationStatusConditionBase cultivationStatusConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationStatusConditionBase cultivationStatusConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = 7;
						goto IL_0064;
					case 2:
						cultivationStatusConditionBase2 = cultivationStatusConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 3:
						{
							cultivationStatusConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cultivationStatusConditionBase = cultivationStatusConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationStatusConditionBase3 = this;
						num = 0;
					}
					else
					{
						cultivationStatusConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public CultivationStatusConditionBase()
		{
		}

		[DebuggerNonUserCode]
		public CultivationStatusConditionBase(CultivationStatusConditionBase other)
		{
			int num = 21;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterHasStatus = (Cfg.Commoncondition.CharacterHasStatus)(((Cfg.Commoncondition.CharacterHasStatus)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CharacterHasStatus)).Clone());
					goto IL_0a34;
				case 32:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeammateRelationInRange = (Cfg.Commoncondition.TeammateRelationInRange)(((Cfg.Commoncondition.TeammateRelationInRange)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).TeammateRelationInRange)).Clone());
					goto IL_0a34;
				case 14:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DayShopSpend = (Cfg.Commoncondition.DayShopSpend)(((Cfg.Commoncondition.DayShopSpend)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).DayShopSpend)).Clone());
					goto IL_0a34;
				case 43:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).LeaderRelationChanged = (Cfg.Commoncondition.LeaderRelationChanged)(((Cfg.Commoncondition.LeaderRelationChanged)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).LeaderRelationChanged)).Clone());
					goto IL_0a34;
				case 37:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteTxtBubble = (Cfg.Commoncondition.CompleteTxtBubble)(((Cfg.Commoncondition.CompleteTxtBubble)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CompleteTxtBubble)).Clone());
					goto IL_0a34;
				case 46:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleWeatherBonus = (Cfg.Commoncondition.ScheduleWeatherBonus)(((Cfg.Commoncondition.ScheduleWeatherBonus)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).ScheduleWeatherBonus)).Clone());
					goto IL_0a34;
				case 38:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CycleScheduleDay = (Cfg.Commoncondition.CycleScheduleDay)(((Cfg.Commoncondition.CycleScheduleDay)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CycleScheduleDay)).Clone());
					goto IL_0a34;
				case 44:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeammateRelationChanged = (Cfg.Commoncondition.TeammateRelationChanged)(((Cfg.Commoncondition.TeammateRelationChanged)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).TeammateRelationChanged)).Clone());
					goto IL_0a34;
				case 39:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetScript = (Cfg.Commoncondition.TargetScript)(((Cfg.Commoncondition.TargetScript)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).TargetScript)).Clone());
					goto IL_0a34;
				case 22:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).LeaderRelationInRange = (Cfg.Commoncondition.LeaderRelationInRange)(((Cfg.Commoncondition.LeaderRelationInRange)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).LeaderRelationInRange)).Clone());
					goto IL_0a34;
				case 30:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleDayCnt = (Cfg.Commoncondition.ScheduleDayCnt)(((Cfg.Commoncondition.ScheduleDayCnt)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).ScheduleDayCnt)).Clone());
					goto IL_0a34;
				case 31:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetPosition = (Cfg.Commoncondition.TargetPosition)(((Cfg.Commoncondition.TargetPosition)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).TargetPosition)).Clone());
					goto IL_0a34;
				case 42:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ConditionBattleLastBattleResult = (Cfg.Commoncondition.ConditionBattleLastBattleResult)(((Cfg.Commoncondition.ConditionBattleLastBattleResult)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).ConditionBattleLastBattleResult)).Clone());
					goto IL_0a34;
				case 11:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DayInitPoint = (Cfg.Commoncondition.DayInitPoint)(((Cfg.Commoncondition.DayInitPoint)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).DayInitPoint)).Clone());
					goto IL_0a34;
				case 40:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).BattleParticipation = (Cfg.Commoncondition.BattleParticipation)(((Cfg.Commoncondition.BattleParticipation)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).BattleParticipation)).Clone());
					goto IL_0a34;
				case 4:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeamChangeType = (Cfg.Commoncondition.TeamChangeType)(((Cfg.Commoncondition.TeamChangeType)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).TeamChangeType)).Clone());
					goto IL_0a34;
				case 41:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).PressureValue = (Cfg.Commoncondition.PressureValue)(((Cfg.Commoncondition.PressureValue)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).PressureValue)).Clone());
					goto IL_0a34;
				case 15:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterRelationInRangeByShowPos = (Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CharacterRelationInRangeByShowPos)).Clone());
					goto IL_0a34;
				case 47:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleFestivalBonus = (Cfg.Commoncondition.ScheduleFestivalBonus)(((Cfg.Commoncondition.ScheduleFestivalBonus)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).ScheduleFestivalBonus)).Clone());
					goto IL_0a34;
				case 28:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatusByTag = (Cfg.Commoncondition.HasStatusByTag)(((Cfg.Commoncondition.HasStatusByTag)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).HasStatusByTag)).Clone());
					goto IL_0a34;
				case 12:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).IsSameWithFree = (Cfg.Commoncondition.IsSameWithFree)(((Cfg.Commoncondition.IsSameWithFree)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).IsSameWithFree)).Clone());
					goto IL_0a34;
				case 13:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteStoryIDInScript = (Cfg.Commoncondition.CompleteStoryIDInScript)(((Cfg.Commoncondition.CompleteStoryIDInScript)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CompleteStoryIDInScript)).Clone());
					goto IL_0a34;
				case 19:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).GlobalStoryField = (Cfg.Commoncondition.GlobalStoryField)(((Cfg.Commoncondition.GlobalStoryField)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).GlobalStoryField)).Clone());
					goto IL_0a34;
				case 26:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterArrange = (Cfg.Commoncondition.CharacterArrange)(((Cfg.Commoncondition.CharacterArrange)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CharacterArrange)).Clone());
					goto IL_0a34;
				case 0:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteLogicIDInScript = (Cfg.Commoncondition.CompleteLogicIDInScript)(((Cfg.Commoncondition.CompleteLogicIDInScript)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CompleteLogicIDInScript)).Clone());
					goto IL_0a34;
				case 36:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).BattleCharacterAppear = (Cfg.Commoncondition.BattleCharacterAppear)(((Cfg.Commoncondition.BattleCharacterAppear)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).BattleCharacterAppear)).Clone());
					goto IL_0a34;
				default:
				{
					this..ctor();
					ValueOneofCase valueOneofCase = ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).ValueCase;
					switch (valueOneofCase - (1))
					{
					case ValueOneofCase.CharacterArrange:
						num = 13;
						goto end_IL_0007;
					case ValueOneofCase.CharacterRelationInRangeByShowPos:
						num = 27;
						goto end_IL_0007;
					case ValueOneofCase.ScheduleDayCnt:
						num = 16;
						goto end_IL_0007;
					case ValueOneofCase.CharacterUnlockRP:
						num = 42;
						goto end_IL_0007;
					case ValueOneofCase.CompleteTxtBubble:
						num = 38;
						goto end_IL_0007;
					case ValueOneofCase.DungeonBattleResult:
						num = 36;
						goto end_IL_0007;
					case ValueOneofCase.ConditionBattleLastBattleResult:
						num = 24;
						goto end_IL_0007;
					case ValueOneofCase.TargetIpId:
						num = 39;
						goto end_IL_0007;
					case ValueOneofCase.PressureInRange:
						num = 17;
						goto end_IL_0007;
					case ValueOneofCase.TeammateRelationChanged:
						num = 43;
						goto end_IL_0007;
					case ValueOneofCase.TeammateRelationInRange:
						num = 22;
						goto end_IL_0007;
					case ValueOneofCase.ScheduleParticipation:
						num = 30;
						goto end_IL_0007;
					case ValueOneofCase.GlobalStoryField:
						num = 10;
						goto end_IL_0007;
					case ValueOneofCase.HasStatusByTag:
						num = 4;
						goto end_IL_0007;
					case ValueOneofCase.LeaderRelationChanged:
						num = 32;
						goto end_IL_0007;
					case ValueOneofCase.DayInitPoint:
						num = 14;
						goto end_IL_0007;
					case ValueOneofCase.TargetScript:
						num = 31;
						goto end_IL_0007;
					case ValueOneofCase.LeaderRelationInRange:
						num = 29;
						goto end_IL_0007;
					case ValueOneofCase.CharacterRelationInRange:
						num = 15;
						goto end_IL_0007;
					case ValueOneofCase.AssistEffectExist:
						num = 23;
						goto end_IL_0007;
					case ValueOneofCase.None:
						num = 45;
						goto end_IL_0007;
					case ValueOneofCase.TeamChangeType:
						num = 0;
						goto end_IL_0007;
					case ValueOneofCase.IsHealTarget:
						num = 12;
						goto end_IL_0007;
					case ValueOneofCase.UIClose:
						num = 26;
						goto end_IL_0007;
					case ValueOneofCase.CycleScheduleDay:
						num = 8;
						goto end_IL_0007;
					case ValueOneofCase.CharacterHasStatus:
						num = 5;
						goto end_IL_0007;
					case ValueOneofCase.SameScheduleAsSrc:
						num = 44;
						goto end_IL_0007;
					case ValueOneofCase.ScheduleIDMatch:
						num = 46;
						goto end_IL_0007;
					case ValueOneofCase.BattleParticipation:
						num = 18;
						goto end_IL_0007;
					case ValueOneofCase.TargetPosition:
						num = 7;
						goto end_IL_0007;
					case ValueOneofCase.DayShopSpend:
						num = 25;
						goto end_IL_0007;
					case ValueOneofCase.BattleCharacterAppear:
						num = 2;
						goto end_IL_0007;
					case ValueOneofCase.HasStatus:
						num = 9;
						goto end_IL_0007;
					case ValueOneofCase.HasStatusByBuffType:
						num = 28;
						goto end_IL_0007;
					case ValueOneofCase.CompleteLogicIDInScript:
						num = 11;
						goto end_IL_0007;
					case ValueOneofCase.PressureValue:
						num = 19;
						goto end_IL_0007;
					case ValueOneofCase.CharacterDayArrange:
						num = 35;
						goto end_IL_0007;
					case ValueOneofCase.ScheduleWeatherBonus:
						num = 47;
						goto end_IL_0007;
					case ValueOneofCase.NotInStage:
						num = 34;
						goto end_IL_0007;
					case ValueOneofCase.CharacterPressureHighest:
						num = 33;
						goto end_IL_0007;
					case ValueOneofCase.CharacterInTeam:
						num = 20;
						goto end_IL_0007;
					case ValueOneofCase.CompleteStoryIDInScript:
						num = 37;
						goto end_IL_0007;
					case ValueOneofCase.CompleteBubbleLogic:
						num = 1;
						goto end_IL_0007;
					case ValueOneofCase.IsSameWithFree:
						num = 41;
						goto end_IL_0007;
					case ValueOneofCase.ScheduleFestivalBonus:
						num = 6;
						goto end_IL_0007;
					case ValueOneofCase.RelationTogether:
						num = 40;
						goto end_IL_0007;
					}
					goto IL_0a34;
				}
				case 29:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).RelationTogether = (Cfg.Commoncondition.RelationTogether)(((Cfg.Commoncondition.RelationTogether)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).RelationTogether)).Clone());
					goto IL_0a34;
				case 6:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).IsHealTarget = (Cfg.Commoncondition.IsHealTarget)(((Cfg.Commoncondition.IsHealTarget)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).IsHealTarget)).Clone());
					goto IL_0a34;
				case 45:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).PressureInRange = (Cfg.Commoncondition.PressureInRange)(((Cfg.Commoncondition.PressureInRange)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).PressureInRange)).Clone());
					goto IL_0a34;
				case 34:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterDayArrange = (Cfg.Commoncondition.CharacterDayArrange)(((Cfg.Commoncondition.CharacterDayArrange)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CharacterDayArrange)).Clone());
					goto IL_0a34;
				case 25:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetIpId = (Cfg.Commoncondition.TargetIpId)(((Cfg.Commoncondition.TargetIpId)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).TargetIpId)).Clone());
					goto IL_0a34;
				case 7:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleIDMatch = (Cfg.Commoncondition.ScheduleIDMatch)(((Cfg.Commoncondition.ScheduleIDMatch)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).ScheduleIDMatch)).Clone());
					goto IL_0a34;
				case 20:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DungeonBattleResult = (Cfg.Commoncondition.DungeonBattleResult)(((Cfg.Commoncondition.DungeonBattleResult)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).DungeonBattleResult)).Clone());
					goto IL_0a34;
				case 5:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterInTeam = (Cfg.Commoncondition.CharacterInTeam)(((Cfg.Commoncondition.CharacterInTeam)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CharacterInTeam)).Clone());
					goto IL_0a34;
				case 18:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatus = (Cfg.Commoncondition.HasStatus)(((Cfg.Commoncondition.HasStatus)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).HasStatus)).Clone());
					goto IL_0a34;
				case 8:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).AssistEffectExist = (Cfg.Commoncondition.AssistEffectExist)(((Cfg.Commoncondition.AssistEffectExist)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).AssistEffectExist)).Clone());
					goto IL_0a34;
				case 9:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatusByBuffType = (Cfg.Commoncondition.HasStatusByBuffType)(((Cfg.Commoncondition.HasStatusByBuffType)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).HasStatusByBuffType)).Clone());
					goto IL_0a34;
				case 24:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetDifficulty = (Cfg.Commoncondition.TargetDifficulty)(((Cfg.Commoncondition.TargetDifficulty)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).TargetDifficulty)).Clone());
					goto IL_0a34;
				case 27:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteBubbleLogic = (Cfg.Commoncondition.CompleteBubbleLogic)(((Cfg.Commoncondition.CompleteBubbleLogic)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CompleteBubbleLogic)).Clone());
					goto IL_0a34;
				case 33:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).NotInStage = (Cfg.Commoncondition.NotInStage)(((Cfg.Commoncondition.NotInStage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).NotInStage)).Clone());
					goto IL_0a34;
				case 2:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).UIClose = (Cfg.Commoncondition.UIClose)(((Cfg.Commoncondition.UIClose)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).UIClose)).Clone());
					goto IL_0a34;
				case 17:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleParticipation = (Cfg.Commoncondition.ScheduleParticipation)(((Cfg.Commoncondition.ScheduleParticipation)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).ScheduleParticipation)).Clone());
					goto IL_0a34;
				case 16:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).SameScheduleAsSrc = (Cfg.Commoncondition.SameScheduleAsSrc)(((Cfg.Commoncondition.SameScheduleAsSrc)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).SameScheduleAsSrc)).Clone());
					goto IL_0a34;
				case 35:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterUnlockRP = (Cfg.Commoncondition.CharacterUnlockRP)(((Cfg.Commoncondition.CharacterUnlockRP)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CharacterUnlockRP)).Clone());
					goto IL_0a34;
				case 10:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterRelationInRange = (Cfg.Commoncondition.CharacterRelationInRange)(((Cfg.Commoncondition.CharacterRelationInRange)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CharacterRelationInRange)).Clone());
					goto IL_0a34;
				case 23:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterPressureHighest = (Cfg.Commoncondition.CharacterPressureHighest)(((Cfg.Commoncondition.CharacterPressureHighest)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CharacterPressureHighest)).Clone());
					goto IL_0a34;
				case 3:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0a34:
					num = 3;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public CultivationStatusConditionBase Clone()
		{
			return new CultivationStatusConditionBase(this);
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
			return ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).Equals((Cfg.Commoncondition.CultivationStatusConditionBase)(other as CultivationStatusConditionBase));
		}

		[DebuggerNonUserCode]
		public bool Equals(CultivationStatusConditionBase other)
		{
			int num = ((other == null) ? 85 : 11);
			while (true)
			{
				switch (num)
				{
				case 81:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 25:
					num = (object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterArrange, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CharacterArrange) ? 94 : 5);
					break;
				case 17:
					num = (object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterHasStatus, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CharacterHasStatus) ? 32 : 60);
					break;
				case 72:
					return (byte)(0) != 0;
				case 36:
					num = (object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeamChangeType, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).TeamChangeType) ? 17 : 44);
					break;
				case 12:
					return (byte)(0) != 0;
				case 95:
					return (byte)(0) != 0;
				case 49:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterDayArrange, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CharacterDayArrange)) ? 79 : 53);
					break;
				case 55:
					return (byte)(0) != 0;
				case 23:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 29:
					return (byte)(0) != 0;
				case 76:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).AssistEffectExist, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).AssistEffectExist)) ? 72 : 6);
					break;
				case 70:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterRelationInRangeByShowPos, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CharacterRelationInRangeByShowPos)) ? 23 : 83);
					break;
				case 66:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 92:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CycleScheduleDay, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CycleScheduleDay)) ? 2 : 65);
					break;
				case 67:
					return (byte)(0) != 0;
				case 31:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).PressureInRange, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).PressureInRange)) ? 96 : 40);
					break;
				case 4:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteStoryIDInScript, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CompleteStoryIDInScript)) ? 34 : 47);
					break;
				case 84:
					return (byte)(0) != 0;
				case 6:
					num = (object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DayInitPoint, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).DayInitPoint) ? 71 : 75);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 44:
					return (byte)(0) != 0;
				case 40:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).BattleCharacterAppear, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).BattleCharacterAppear)) ? 61 : 97);
					break;
				case 97:
					num = (object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DungeonBattleResult, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).DungeonBattleResult) ? 69 : 12);
					break;
				case 89:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).UIClose, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).UIClose)) ? 50 : 90);
					break;
				case 37:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 80:
					return (byte)(0) != 0;
				case 91:
					return (byte)(0) != 0;
				case 69:
					num = (object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterPressureHighest, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CharacterPressureHighest) ? 59 : 37);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 38:
					return (byte)(0) != 0;
				case 21:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).IsSameWithFree, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).IsSameWithFree)) ? 28 : 93);
					break;
				case 90:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatusByTag, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).HasStatusByTag)) ? 18 : 26);
					break;
				case 56:
					return (byte)(0) != 0;
				case 65:
					num = (object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleWeatherBonus, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).ScheduleWeatherBonus) ? 77 : 91);
					break;
				case 51:
					return (byte)(0) != 0;
				case 88:
					return (byte)(1) != 0;
				case 50:
					return (byte)(0) != 0;
				case 71:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteTxtBubble, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CompleteTxtBubble)) ? 7 : 70);
					break;
				case 82:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeammateRelationChanged, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).TeammateRelationChanged)) ? 52 : 25);
					break;
				case 10:
					return (byte)(0) != 0;
				case 26:
					num = (object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).LeaderRelationInRange, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).LeaderRelationInRange) ? 68 : 16);
					break;
				case 63:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).BattleParticipation, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).BattleParticipation)) ? 87 : 78);
					break;
				case 73:
					num = (object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetScript, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).TargetScript) ? 21 : 1);
					break;
				case 79:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 39:
					return (byte)(0) != 0;
				case 24:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 77:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetDifficulty, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).TargetDifficulty)) ? 20 : 30);
					break;
				case 28:
					return (byte)(0) != 0;
				case 22:
					return (byte)(0) != 0;
				case 53:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleDayCnt, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).ScheduleDayCnt)) ? 81 : 9);
					break;
				case 83:
					num = (object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).LeaderRelationChanged, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).LeaderRelationChanged) ? 35 : 46);
					break;
				case 58:
					num = (object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).NotInStage, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).NotInStage) ? 41 : 3);
					break;
				case 13:
					num = (object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetPosition, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).TargetPosition) ? 0 : 48);
					break;
				case 68:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteBubbleLogic, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CompleteBubbleLogic)) ? 67 : 13);
					break;
				case 94:
					num = (object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ConditionBattleLastBattleResult, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).ConditionBattleLastBattleResult) ? 63 : 39);
					break;
				case 45:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).PressureValue, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).PressureValue)) ? 10 : 27);
					break;
				case 74:
					return (byte)(0) != 0;
				case 75:
					return (byte)(0) != 0;
				case 42:
					num = (object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).RelationTogether, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).RelationTogether) ? 49 : 95);
					break;
				case 3:
					return (byte)(0) != 0;
				case 61:
					return (byte)(0) != 0;
				case 86:
					num = ((((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ValueCase == ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).ValueCase) ? 33 : 51);
					break;
				case 20:
					return (byte)(0) != 0;
				case 16:
					return (byte)(0) != 0;
				case 93:
					num = (object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetIpId, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).TargetIpId) ? 58 : 56);
					break;
				case 48:
					return (byte)(0) != 0;
				case 43:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 47:
					num = (object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleParticipation, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).ScheduleParticipation) ? 82 : 80);
					break;
				case 46:
					return (byte)(0) != 0;
				case 87:
					return (byte)(0) != 0;
				case 34:
					return (byte)(0) != 0;
				case 30:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).IsHealTarget, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).IsHealTarget)) ? 62 : 64);
					break;
				case 27:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterRelationInRange, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CharacterRelationInRange)) ? 19 : 8);
					break;
				case 41:
					num = (object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatus, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).HasStatus) ? 4 : 14);
					break;
				case 8:
					num = (object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).GlobalStoryField, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).GlobalStoryField) ? 42 : 29);
					break;
				case 57:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 35:
					num = (object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleFestivalBonus, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).ScheduleFestivalBonus) ? 92 : 84);
					break;
				case 9:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleIDMatch, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).ScheduleIDMatch)) ? 43 : 54);
					break;
				case 15:
					num = (object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterUnlockRP, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CharacterUnlockRP) ? 89 : 66);
					break;
				case 59:
					num = (object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeammateRelationInRange, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).TeammateRelationInRange) ? 86 : 22);
					break;
				case 11:
					num = ((other == this) ? 88 : 76);
					break;
				case 54:
					num = (object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DayShopSpend, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).DayShopSpend) ? 73 : 38);
					break;
				case 64:
					num = (object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteLogicIDInScript, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CompleteLogicIDInScript) ? 36 : 55);
					break;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 96:
					return (byte)(0) != 0;
				case 32:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).SameScheduleAsSrc, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).SameScheduleAsSrc)) ? 57 : 15);
					break;
				case 78:
					num = (object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatusByBuffType, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).HasStatusByBuffType) ? 31 : 74);
					break;
				case 0:
					num = (object.Equals(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterInTeam, ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CharacterInTeam) ? 45 : 24);
					break;
				case 19:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 60:
					return (byte)(0) != 0;
				case 52:
					return (byte)(0) != 0;
				case 18:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 62:
					return (byte)(0) != 0;
				case 33:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 35;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeammateRelationInRange.GetHashCode();
					goto IL_04c7;
				case 87:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).LeaderRelationChanged.GetHashCode();
					goto IL_05d1;
				case 52:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetDifficulty.GetHashCode();
					goto IL_0194;
				case 91:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).SameScheduleAsSrc.GetHashCode();
					goto IL_0c2d;
				case 30:
					if (valueCase_ == (ValueOneofCase)13)
					{
						num = 28;
						continue;
					}
					goto IL_05c6;
				case 81:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).IsSameWithFree.GetHashCode()));
					goto IL_0650;
				case 15:
					if (valueCase_ == (ValueOneofCase)(39))
					{
						num = 90;
						continue;
					}
					goto IL_0323;
				case 34:
					num2 ^= (int)valueCase_;
					if (_unknownFields != null)
					{
						num = 29;
						continue;
					}
					break;
				case 50:
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 91;
						continue;
					}
					goto IL_0c2d;
				case 24:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).GlobalStoryField.GetHashCode()));
					goto IL_0e74;
				case 70:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-883016648), (883016679)))
					{
						num = 44;
						continue;
					}
					goto IL_0344;
				case 46:
					if (valueCase_ == (ValueOneofCase)(43))
					{
						num = 80;
						continue;
					}
					goto IL_0f1c;
				case 38:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleDayCnt.GetHashCode();
					goto IL_0c58;
				case 57:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 78;
						continue;
					}
					goto IL_0516;
				case 45:
					if (valueCase_ == (ValueOneofCase)(21))
					{
						num = 43;
						continue;
					}
					goto IL_0e1b;
				case 78:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleParticipation.GetHashCode();
					goto IL_0516;
				case 29:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 32:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).IsHealTarget.GetHashCode()));
					goto IL_03d5;
				case 37:
					if (valueCase_ == (ValueOneofCase)36)
					{
						num = 63;
						continue;
					}
					goto IL_0ada;
				case 74:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).RelationTogether.GetHashCode();
					goto IL_0d3f;
				case 22:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterRelationInRange.GetHashCode()));
					goto IL_0b57;
				case 12:
					if (valueCase_ == (ValueOneofCase)(41))
					{
						num = 8;
						continue;
					}
					goto IL_02f7;
				case 23:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).BattleCharacterAppear.GetHashCode();
					goto IL_06c7;
				case 64:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteStoryIDInScript.GetHashCode()));
					goto IL_0f4a;
				case 61:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DungeonBattleResult.GetHashCode();
					goto IL_02ec;
				case 72:
					if (valueCase_ == (ValueOneofCase)(35))
					{
						num = 68;
						continue;
					}
					goto IL_0258;
				case 75:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((1470916642), (1470916667)))
					{
						num = 81;
						continue;
					}
					goto IL_0650;
				case 1:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatus.GetHashCode();
					goto IL_05a0;
				case 33:
					if (valueCase_ == (ValueOneofCase)9)
					{
						num = 74;
						continue;
					}
					goto IL_0d3f;
				case 27:
					if (valueCase_ == (ValueOneofCase)(0x23965891 ^ 597055631))
					{
						num = 31;
						continue;
					}
					goto IL_0ead;
				case 39:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteLogicIDInScript.GetHashCode();
					goto IL_0e69;
				case 58:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleFestivalBonus.GetHashCode()));
					goto IL_0b90;
				case 49:
					if (valueCase_ == (ValueOneofCase)(29))
					{
						num = 48;
						continue;
					}
					goto IL_0a0e;
				case 7:
					if (valueCase_ == (ValueOneofCase)23)
					{
						num = 58;
						continue;
					}
					goto IL_0b90;
				case 54:
					if (valueCase_ == (ValueOneofCase)8)
					{
						num = 17;
						continue;
					}
					goto IL_0bb3;
				case 69:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).BattleParticipation.GetHashCode();
					goto IL_02e1;
				case 16:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeammateRelationChanged.GetHashCode()));
					goto IL_0a71;
				case 92:
					if (valueCase_ == (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
					{
						num = 39;
						continue;
					}
					goto IL_0e69;
				case 86:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 87;
						continue;
					}
					goto IL_05d1;
				case 5:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 38;
						continue;
					}
					goto IL_0c58;
				case 67:
					if (valueCase_ == (ValueOneofCase)(44))
					{
						num = 19;
						continue;
					}
					goto IL_0339;
				case 0:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1705688535), (-2088206810)))
					{
						num = 25;
						continue;
					}
					goto IL_0f27;
				case 65:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetPosition.GetHashCode()));
					goto IL_0e26;
				case 4:
					if (valueCase_ == (ValueOneofCase)28)
					{
						num = 22;
						continue;
					}
					goto IL_0b57;
				case 66:
					if (valueCase_ == (ValueOneofCase)(14))
					{
						num = 56;
						continue;
					}
					goto IL_050b;
				case 36:
					if (valueCase_ == (ValueOneofCase)38)
					{
						num = 62;
						continue;
					}
					goto IL_0a24;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetScript.GetHashCode()));
					goto IL_06d2;
				case 83:
					if (valueCase_ == (ValueOneofCase)(0x663CB294 ^ 1715253903))
					{
						num = 24;
						continue;
					}
					goto IL_0e74;
				case 47:
					if (valueCase_ == (ValueOneofCase)(19))
					{
						num = 2;
						continue;
					}
					goto IL_06d2;
				case 76:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).NotInStage.GetHashCode();
					goto IL_0d92;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((878968331), (-878968291)))
					{
						num = 77;
						continue;
					}
					goto IL_069b;
				case 18:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).PressureInRange.GetHashCode();
					goto IL_0a9c;
				case 63:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterArrange.GetHashCode();
					goto IL_0ada;
				case 93:
					if (valueCase_ == (ValueOneofCase)16)
					{
						num = 85;
						continue;
					}
					goto IL_07f3;
				case 85:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DayInitPoint.GetHashCode();
					goto IL_07f3;
				case 82:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-201418147), (201418157)))
					{
						num = 69;
						continue;
					}
					goto IL_02e1;
				case 42:
					if (valueCase_ == (ValueOneofCase)37)
					{
						num = 64;
						continue;
					}
					goto IL_0f4a;
				case 26:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2138361805), (-2138361779)))
					{
						num = 89;
						continue;
					}
					goto IL_02cb;
				case 55:
					if (valueCase_ == (ValueOneofCase)5)
					{
						num = 16;
						continue;
					}
					goto IL_0a71;
				case 44:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterHasStatus.GetHashCode();
					goto IL_0344;
				case 17:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).LeaderRelationInRange.GetHashCode()));
					goto IL_0bb3;
				case 19:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterUnlockRP.GetHashCode()));
					goto IL_0339;
				case 21:
					if (valueCase_ == (ValueOneofCase)7)
					{
						num = 14;
						continue;
					}
					goto IL_04c7;
				case 8:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterPressureHighest.GetHashCode();
					goto IL_02f7;
				case 3:
					if (valueCase_ == (ValueOneofCase)(12))
					{
						num = 53;
						continue;
					}
					goto IL_0595;
				case 28:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatusByTag.GetHashCode()));
					goto IL_05c6;
				case 77:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).AssistEffectExist.GetHashCode();
					goto IL_069b;
				case 71:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterInTeam.GetHashCode();
					goto IL_02d6;
				case 80:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterDayArrange.GetHashCode();
					goto IL_0f1c;
				case 11:
					if (valueCase_ == (ValueOneofCase)(33))
					{
						num = 61;
						continue;
					}
					goto IL_02ec;
				case 51:
					if (valueCase_ == (ValueOneofCase)(24))
					{
						num = 32;
						continue;
					}
					goto IL_03d5;
				case 48:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterRelationInRangeByShowPos.GetHashCode();
					goto IL_0a0e;
				case 6:
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 18;
						continue;
					}
					goto IL_0a9c;
				case 59:
					if (valueCase_ == (ValueOneofCase)18)
					{
						num = 20;
						continue;
					}
					goto IL_0bbe;
				case 31:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteBubbleLogic.GetHashCode()));
					goto IL_0ead;
				case 60:
					if (valueCase_ == (ValueOneofCase)(42))
					{
						num = 76;
						continue;
					}
					goto IL_0d92;
				case 56:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeamChangeType.GetHashCode();
					goto IL_050b;
				case 90:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CycleScheduleDay.GetHashCode();
					goto IL_0323;
				case 20:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetIpId.GetHashCode()));
					goto IL_0bbe;
				case 9:
					if (valueCase_ == (ValueOneofCase)(11))
					{
						num = 1;
						continue;
					}
					goto IL_05a0;
				case 79:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-1358065151), (-1358065105)))
					{
						num = 52;
						continue;
					}
					goto IL_0194;
				case 41:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-875938825), (1760768908)))
					{
						num = 65;
						continue;
					}
					goto IL_0e26;
				case 40:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DayShopSpend.GetHashCode()));
					goto IL_0bef;
				case 25:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleWeatherBonus.GetHashCode()));
					goto IL_0f27;
				case 53:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatusByBuffType.GetHashCode();
					goto IL_0595;
				case 13:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-2142949513), (1299177083)))
					{
						num = 10;
						continue;
					}
					goto IL_09d5;
				case 89:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).PressureValue.GetHashCode();
					goto IL_02cb;
				case 73:
					if (valueCase_ == (ValueOneofCase)32)
					{
						num = 71;
						continue;
					}
					goto IL_02d6;
				case 10:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ConditionBattleLastBattleResult.GetHashCode();
					goto IL_09d5;
				case 43:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleIDMatch.GetHashCode();
					goto IL_0e1b;
				case 84:
					if (valueCase_ == (ValueOneofCase)34)
					{
						num = 23;
						continue;
					}
					goto IL_06c7;
				case 62:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteTxtBubble.GetHashCode()));
					goto IL_0a24;
				case 68:
					num2 ^= ((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).UIClose.GetHashCode();
					goto IL_0258;
				case 88:
					{
						if (valueCase_ == (ValueOneofCase)17)
						{
							num = 40;
							continue;
						}
						goto IL_0bef;
					}
					IL_0b57:
					num = 83;
					continue;
					IL_0d3f:
					num = 46;
					continue;
					IL_09d5:
					num = 82;
					continue;
					IL_0bef:
					num = 47;
					continue;
					IL_05c6:
					num = 54;
					continue;
					IL_0ada:
					num = 13;
					continue;
					IL_03d5:
					num = 92;
					continue;
					IL_0bbe:
					num = 60;
					continue;
					IL_02d6:
					num = 26;
					continue;
					IL_0595:
					num = 6;
					continue;
					IL_0e1b:
					num = 88;
					continue;
					IL_0c2d:
					num = 67;
					continue;
					IL_02cb:
					num = 4;
					continue;
					IL_0516:
					num = 55;
					continue;
					IL_0c58:
					num = 45;
					continue;
					IL_07f3:
					num = 36;
					continue;
					IL_0a9c:
					num = 84;
					continue;
					IL_069b:
					num = 93;
					continue;
					IL_0d92:
					num = 9;
					continue;
					IL_0f1c:
					num = 5;
					continue;
					IL_06d2:
					num = 75;
					continue;
					IL_0a24:
					num = 49;
					continue;
					IL_0194:
					num = 51;
					continue;
					IL_050b:
					num = 70;
					continue;
					IL_0344:
					num = 50;
					continue;
					IL_0e26:
					num = 73;
					continue;
					IL_0f27:
					num = 79;
					continue;
					IL_0e74:
					num = 33;
					continue;
					IL_0339:
					num = 72;
					continue;
					IL_0a71:
					num = 37;
					continue;
					IL_02e1:
					num = 3;
					continue;
					IL_05d1:
					num = 7;
					continue;
					IL_0bb3:
					num = 27;
					continue;
					IL_0a0e:
					num = 86;
					continue;
					IL_0b90:
					num = 15;
					continue;
					IL_0e69:
					num = 66;
					continue;
					IL_0323:
					num = 0;
					continue;
					IL_0ead:
					num = 41;
					continue;
					IL_05a0:
					num = 42;
					continue;
					IL_0650:
					num = 59;
					continue;
					IL_0258:
					num = 30;
					continue;
					IL_02ec:
					num = 12;
					continue;
					IL_0f4a:
					num = 57;
					continue;
					IL_06c7:
					num = 11;
					continue;
					IL_04c7:
					num = 34;
					continue;
					IL_02f7:
					num = 21;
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
						goto __obf_state_1243_default;
			__obf_state_1243_67:
				if (valueCase_ == (ValueOneofCase)23)
				{
					goto __obf_state_1243_70;
				}
				goto IL_093d;
			__obf_state_1243_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)250)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterHasStatus));
				goto IL_05b4;
			__obf_state_1243_72:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(194))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).AssistEffectExist));
				goto IL_0330;
			__obf_state_1243_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1493720069), (-1493719923)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetIpId));
				goto IL_03be;
			__obf_state_1243_24:
				if (valueCase_ == (ValueOneofCase)13)
				{
					goto __obf_state_1243_87;
				}
				goto IL_0dd1;
			__obf_state_1243_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatus));
				goto IL_08b1;
			__obf_state_1243_82:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteStoryIDInScript));
				goto IL_0457;
			__obf_state_1243_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((204414885), (71198922)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).LeaderRelationChanged));
				goto IL_138c;
			__obf_state_1243_65:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeammateRelationInRange));
				goto IL_09f3;
			__obf_state_1243_92:
				if (valueCase_ == (ValueOneofCase)(4))
				{
					goto __obf_state_1243_91;
				}
				goto IL_07b1;
			__obf_state_1243_46:
				if (valueCase_ == (ValueOneofCase)(14))
				{
					goto __obf_state_1243_28;
				}
				goto IL_061b;
			__obf_state_1243_74:
				if (valueCase_ == (ValueOneofCase)(11))
				{
					goto __obf_state_1243_10;
				}
				goto IL_08b1;
			__obf_state_1243_61:
				if (valueCase_ == (ValueOneofCase)(40))
				{
					goto __obf_state_1243_72;
				}
				goto IL_0330;
			__obf_state_1243_66:
				if (valueCase_ == (ValueOneofCase)(45))
				{
					goto __obf_state_1243_58;
				}
				goto IL_098f;
			__obf_state_1243_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)162)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterArrange));
				goto IL_0bf7;
			__obf_state_1243_86:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((589979090), (-589979049)))
				{
					goto __obf_state_1243_12;
				}
				goto IL_0610;
			__obf_state_1243_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-785232755), (-785232809)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).GlobalStoryField));
				goto IL_078b;
			__obf_state_1243_35:
				if (valueCase_ == (ValueOneofCase)3)
				{
					goto __obf_state_1243_62;
				}
				goto IL_036c;
			__obf_state_1243_32:
				if (_unknownFields != null)
				{
					goto __obf_state_1243_20;
				}
				return;
			__obf_state_1243_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(146))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).BattleCharacterAppear));
				goto IL_0382;
			__obf_state_1243_75:
				if (valueCase_ == (ValueOneofCase)(25))
				{
					goto __obf_state_1243_89;
				}
				goto IL_0bd6;
			__obf_state_1243_33:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((568831901), (568831959)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).RelationTogether));
				goto IL_02a5;
			__obf_state_1243_56:
				if (valueCase_ == (ValueOneofCase)(26))
				{
					goto __obf_state_1243_60;
				}
				goto IL_0846;
			__obf_state_1243_63:
				if (valueCase_ == (ValueOneofCase)7)
				{
					goto __obf_state_1243_65;
				}
				goto IL_09f3;
			__obf_state_1243_73:
				if (valueCase_ == (ValueOneofCase)2)
				{
					goto __obf_state_1243_23;
				}
				goto IL_117a;
			__obf_state_1243_60:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(210))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).PressureValue));
				goto IL_0846;
			__obf_state_1243_40:
				if (valueCase_ == (ValueOneofCase)36)
				{
					goto __obf_state_1243_14;
				}
				goto IL_0bf7;
			__obf_state_1243_47:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1325544667), (1325544845)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleWeatherBonus));
				goto IL_03f5;
			__obf_state_1243_78:
				if (valueCase_ == (ValueOneofCase)(43))
				{
					goto __obf_state_1243_53;
				}
				goto IL_0866;
			__obf_state_1243_44:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleIDMatch));
				goto IL_03d4;
			__obf_state_1243_9:
				if (valueCase_ == (ValueOneofCase)34)
				{
					goto __obf_state_1243_17;
				}
				goto IL_0382;
			__obf_state_1243_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((460106741), (-460106515)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterUnlockRP));
				goto IL_1376;
			__obf_state_1243_19:
				if (valueCase_ == (ValueOneofCase)6)
				{
					goto __obf_state_1243_0;
				}
				goto IL_138c;
			__obf_state_1243_79:
				if (valueCase_ == (ValueOneofCase)9)
				{
					goto __obf_state_1243_33;
				}
				goto IL_02a5;
			__obf_state_1243_38:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatusByBuffType));
				goto IL_1340;
			__obf_state_1243_77:
				if (valueCase_ == (ValueOneofCase)(44))
				{
					goto __obf_state_1243_13;
				}
				goto IL_1376;
			__obf_state_1243_3:
				if (valueCase_ == (ValueOneofCase)(39))
				{
					goto __obf_state_1243_11;
				}
				goto IL_0626;
			__obf_state_1243_26:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(154))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).UIClose));
				goto IL_1381;
			__obf_state_1243_88:
				if (valueCase_ == (ValueOneofCase)28)
				{
					goto __obf_state_1243_45;
				}
				goto IL_059e;
			__obf_state_1243_36:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(154))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetScript));
				goto IL_0462;
			__obf_state_1243_51:
				if (valueCase_ == (ValueOneofCase)(46))
				{
					goto __obf_state_1243_85;
				}
				goto IL_0441;
			__obf_state_1243_71:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x17CF41DD ^ 399458647))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DungeonBattleResult));
				goto IL_09e8;
			__obf_state_1243_8:
				if (valueCase_ == (ValueOneofCase)(10))
				{
					goto __obf_state_1243_1;
				}
				goto IL_0c26;
			__obf_state_1243_30:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x17CF41DD ^ 399458647))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DayShopSpend));
				goto IL_0de7;
			__obf_state_1243_42:
				if (valueCase_ == (ValueOneofCase)5)
				{
					goto __obf_state_1243_84;
				}
				goto IL_0493;
			__obf_state_1243_76:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)66)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).LeaderRelationInRange));
				goto IL_0f8c;
			__obf_state_1243_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CycleScheduleDay));
				goto IL_0626;
			__obf_state_1243_27:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((1715253908), (1715253903)))
				{
					goto __obf_state_1243_21;
				}
				goto IL_078b;
			__obf_state_1243_43:
				if (valueCase_ == (ValueOneofCase)(42))
				{
					goto __obf_state_1243_2;
				}
				goto IL_0488;
			__obf_state_1243_31:
				if (valueCase_ == (ValueOneofCase)(21))
				{
					goto __obf_state_1243_44;
				}
				goto IL_03d4;
			__obf_state_1243_90:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((886044102), (886044123)))
				{
					goto __obf_state_1243_52;
				}
				goto IL_114f;
			__obf_state_1243_89:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)202)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).IsSameWithFree));
				goto IL_0bd6;
			__obf_state_1243_49:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-1461353317), (-1461353341)))
				{
					goto __obf_state_1243_68;
				}
				goto IL_0398;
			__obf_state_1243_58:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)234)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ConditionBattleLastBattleResult));
				goto IL_098f;
			__obf_state_1243_25:
				if (valueCase_ == (ValueOneofCase)(33))
				{
					goto __obf_state_1243_71;
				}
				goto IL_09e8;
			__obf_state_1243_93:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-603827156), (603827175)))
				{
					goto __obf_state_1243_36;
				}
				goto IL_0462;
			__obf_state_1243_34:
				if (valueCase_ == (ValueOneofCase)(31))
				{
					goto __obf_state_1243_22;
				}
				goto IL_05b4;
			__obf_state_1243_18:
				if (valueCase_ == (ValueOneofCase)18)
				{
					goto __obf_state_1243_6;
				}
				goto IL_03be;
			__obf_state_1243_37:
				if (valueCase_ == (ValueOneofCase)16)
				{
					goto __obf_state_1243_5;
				}
				goto IL_01d4;
			__obf_state_1243_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)82)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).BattleParticipation));
				goto IL_0c26;
			__obf_state_1243_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)202)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterPressureHighest));
				goto IL_0610;
			__obf_state_1243_16:
				if (valueCase_ == (ValueOneofCase)38)
				{
					goto __obf_state_1243_81;
				}
				goto IL_0c31;
			__obf_state_1243_48:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-420831899), (-420831849)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteBubbleLogic));
				goto IL_12de;
			__obf_state_1243_57:
				if (valueCase_ == (ValueOneofCase)37)
				{
					goto __obf_state_1243_82;
				}
				goto IL_0457;
			__obf_state_1243_default:
				if (valueCase_ == (ValueOneofCase)(1))
				{
					goto __obf_state_1243_7;
				}
				goto IL_0b33;
			__obf_state_1243_53:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(218))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterDayArrange));
				goto IL_0866;
			__obf_state_1243_54:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1705688535), (-2088206810)))
				{
					goto __obf_state_1243_47;
				}
				goto IL_03f5;
			__obf_state_1243_45:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(226))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterRelationInRange));
				goto IL_059e;
			__obf_state_1243_55:
				if (valueCase_ == (ValueOneofCase)(12))
				{
					goto __obf_state_1243_38;
				}
				goto IL_1340;
			__obf_state_1243_52:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)234)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterRelationInRangeByShowPos));
				goto IL_114f;
			__obf_state_1243_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-1880000955), (1940949930)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).NotInStage));
				goto IL_0488;
			__obf_state_1243_64:
				if (valueCase_ == (ValueOneofCase)(20))
				{
					goto __obf_state_1243_80;
				}
				goto IL_049e;
			__obf_state_1243_68:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(194))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).IsHealTarget));
				goto IL_0398;
			__obf_state_1243_50:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1468429859), (1466438143)))
				{
					goto __obf_state_1243_26;
				}
				goto IL_1381;
			__obf_state_1243_28:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1108619749), (-1108619635)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeamChangeType));
				goto IL_061b;
			__obf_state_1243_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(130))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DayInitPoint));
				goto IL_01d4;
			__obf_state_1243_81:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1325544667), (1325544845)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteTxtBubble));
				goto IL_0c31;
			__obf_state_1243_41:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(130))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterInTeam));
				goto IL_1397;
			__obf_state_1243_69:
				if (valueCase_ == (ValueOneofCase)(0x23965891 ^ 597055631))
				{
					goto __obf_state_1243_48;
				}
				goto IL_12de;
			__obf_state_1243_91:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).SameScheduleAsSrc));
				goto IL_07b1;
			__obf_state_1243_83:
				if (valueCase_ == (ValueOneofCase)8)
				{
					goto __obf_state_1243_76;
				}
				goto IL_0f8c;
			__obf_state_1243_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).PressureInRange));
				goto IL_0b33;
			__obf_state_1243_39:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(122))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteLogicIDInScript));
				goto IL_057d;
			__obf_state_1243_84:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeammateRelationChanged));
				goto IL_0493;
			__obf_state_1243_80:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)162)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetPosition));
				goto IL_049e;
			__obf_state_1243_85:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(242))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetDifficulty));
				goto IL_0441;
			__obf_state_1243_4:
				if (valueCase_ == (ValueOneofCase)17)
				{
					goto __obf_state_1243_30;
				}
				goto IL_0de7;
			__obf_state_1243_15:
				if (valueCase_ == (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
				{
					goto __obf_state_1243_39;
				}
				goto IL_057d;
			__obf_state_1243_70:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleFestivalBonus));
				goto IL_093d;
			__obf_state_1243_87:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)106)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatusByTag));
				goto IL_0dd1;
			__obf_state_1243_20:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1243_62:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleDayCnt));
				goto IL_036c;
			__obf_state_1243_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleParticipation));
				goto IL_117a;
			__obf_state_1243_59:
				{
					if (valueCase_ == (ValueOneofCase)32)
					{
						goto __obf_state_1243_41;
					}
					goto IL_1397;
				}
			IL_0382:
				goto __obf_state_1243_50;
			IL_057d:
				goto __obf_state_1243_37;
			IL_0dd1:
				goto __obf_state_1243_46;
			IL_1397:
				goto __obf_state_1243_25;
			IL_036c:
				goto __obf_state_1243_92;
			IL_049e:
				goto __obf_state_1243_31;
			IL_078b:
				goto __obf_state_1243_88;
			IL_0b33:
				goto __obf_state_1243_73;
			IL_03be:
				goto __obf_state_1243_93;
			IL_12de:
				goto __obf_state_1243_34;
			IL_0610:
				goto __obf_state_1243_43;
			IL_0c31:
				goto __obf_state_1243_3;
			IL_01d4:
				goto __obf_state_1243_4;
			IL_0bf7:
				goto __obf_state_1243_57;
			IL_098f:
				goto __obf_state_1243_51;
			IL_0398:
				goto __obf_state_1243_75;
			IL_0330:
				goto __obf_state_1243_86;
			IL_114f:
				goto __obf_state_1243_69;
			IL_0488:
				goto __obf_state_1243_78;
			IL_0f8c:
				goto __obf_state_1243_79;
			IL_05b4:
				goto __obf_state_1243_59;
			IL_0493:
				goto __obf_state_1243_19;
			IL_0de7:
				goto __obf_state_1243_18;
			IL_061b:
				goto __obf_state_1243_15;
			IL_0c26:
				goto __obf_state_1243_74;
			IL_09e8:
				goto __obf_state_1243_9;
			IL_0441:
				goto __obf_state_1243_32;
			IL_0462:
				goto __obf_state_1243_64;
			IL_059e:
				goto __obf_state_1243_90;
			IL_1381:
				goto __obf_state_1243_40;
			IL_07b1:
				goto __obf_state_1243_42;
			IL_0626:
				goto __obf_state_1243_61;
			IL_1340:
				goto __obf_state_1243_24;
			IL_09f3:
				goto __obf_state_1243_83;
			IL_1376:
				goto __obf_state_1243_66;
			IL_138c:
				goto __obf_state_1243_63;
			IL_03d4:
				goto __obf_state_1243_54;
			IL_0866:
				goto __obf_state_1243_77;
			IL_03f5:
				goto __obf_state_1243_67;
			IL_0457:
				goto __obf_state_1243_16;
			IL_117a:
				goto __obf_state_1243_35;
			IL_08b1:
				goto __obf_state_1243_55;
			IL_0846:
				goto __obf_state_1243_27;
			IL_02a5:
				goto __obf_state_1243_8;
			IL_093d:
				goto __obf_state_1243_49;
			IL_0bd6:
				goto __obf_state_1243_56;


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
				case 76:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterUnlockRP))));
					goto IL_0495;
				case 50:
					if (valueCase_ == (ValueOneofCase)(0x663CB294 ^ 1715253903))
					{
						num = 53;
						continue;
					}
					goto IL_0b27;
				case 61:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetDifficulty));
					goto IL_07d0;
				case 90:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatus));
					goto IL_09ed;
				case 65:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-2142949513), (1299177083)))
					{
						num = 3;
						continue;
					}
					goto IL_0770;
				case 24:
					if (valueCase_ == (ValueOneofCase)36)
					{
						num = 48;
						continue;
					}
					goto IL_0662;
				case 7:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteTxtBubble));
					goto IL_0a0e;
				case 32:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 58;
						continue;
					}
					goto IL_0401;
				case 15:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DayShopSpend))));
					goto IL_11d1;
				case 12:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).LeaderRelationInRange))));
					goto IL_113d;
				case 54:
					if (valueCase_ == (ValueOneofCase)32)
					{
						num = 10;
						continue;
					}
					goto IL_0189;
				case 19:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleParticipation));
					goto IL_0b3d;
				case 4:
					if (valueCase_ == (ValueOneofCase)(19))
					{
						num = 39;
						continue;
					}
					goto IL_01e1;
				case 6:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-225272162), (225272183)))
					{
						num = 43;
						continue;
					}
					goto IL_10b7;
				case 78:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).IsSameWithFree))));
					goto IL_0461;
				case 85:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatusByTag))));
					goto IL_09f8;
				case 87:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleDayCnt))));
					goto IL_0d52;
				case 9:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).PressureValue));
					goto IL_10a1;
				case 0:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterPressureHighest))));
					goto IL_0f4b;
				case 13:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetPosition));
					goto IL_020d;
				case 52:
					if (valueCase_ == (ValueOneofCase)(42))
					{
						num = 38;
						continue;
					}
					goto IL_0c8a;
				case 43:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleIDMatch))));
					goto IL_10b7;
				case 89:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DayInitPoint))));
					goto IL_0ce3;
				case 3:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ConditionBattleLastBattleResult))));
					goto IL_0770;
				case 68:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 87;
						continue;
					}
					goto IL_0d52;
				case 51:
					if (valueCase_ == (ValueOneofCase)34)
					{
						num = 33;
						continue;
					}
					goto IL_09c5;
				case 75:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).BattleParticipation));
					goto IL_0f40;
				case 91:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).SameScheduleAsSrc));
					goto IL_028a;
				case 34:
					if (valueCase_ == (ValueOneofCase)(22))
					{
						num = 23;
						continue;
					}
					goto IL_01cb;
				default:
					num2 = 0;
					if (valueCase_ == (ValueOneofCase)(40))
					{
						num = 8;
						continue;
					}
					goto IL_0b69;
				case 21:
					if (valueCase_ == (ValueOneofCase)(44))
					{
						num = 76;
						continue;
					}
					goto IL_0495;
				case 37:
					if (valueCase_ == (ValueOneofCase)37)
					{
						num = 57;
						continue;
					}
					goto IL_07a2;
				case 67:
					if (valueCase_ == (ValueOneofCase)9)
					{
						num = 72;
						continue;
					}
					goto IL_10ac;
				case 38:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).NotInStage));
					goto IL_0c8a;
				case 33:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).BattleCharacterAppear));
					goto IL_09c5;
				case 83:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 19;
						continue;
					}
					goto IL_0b3d;
				case 59:
					if (valueCase_ == (ValueOneofCase)(10))
					{
						num = 75;
						continue;
					}
					goto IL_0f40;
				case 48:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterArrange))));
					goto IL_0662;
				case 29:
					if (valueCase_ == (ValueOneofCase)(29))
					{
						num = 14;
						continue;
					}
					goto IL_0fb3;
				case 73:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 14:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterRelationInRangeByShowPos))))));
					goto IL_0fb3;
				case 60:
					if (valueCase_ == (ValueOneofCase)16)
					{
						num = 89;
						continue;
					}
					goto IL_0ce3;
				case 1:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleFestivalBonus))));
					goto IL_040c;
				case 20:
					if (valueCase_ == (ValueOneofCase)(46))
					{
						num = 61;
						continue;
					}
					goto IL_07d0;
				case 16:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).PressureInRange))));
					goto IL_0e66;
				case 44:
					if (valueCase_ == (ValueOneofCase)17)
					{
						num = 15;
						continue;
					}
					goto IL_11d1;
				case 49:
					if (valueCase_ == (ValueOneofCase)18)
					{
						num = 11;
						continue;
					}
					goto IL_0a03;
				case 53:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).GlobalStoryField));
					goto IL_0b27;
				case 10:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterInTeam))));
					goto IL_0189;
				case 41:
					if (valueCase_ == (ValueOneofCase)(35))
					{
						num = 47;
						continue;
					}
					goto IL_0202;
				case 25:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeamChangeType));
					goto IL_0d78;
				case 81:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteLogicIDInScript))));
					goto IL_11f1;
				case 84:
					if (valueCase_ == (ValueOneofCase)8)
					{
						num = 12;
						continue;
					}
					goto IL_113d;
				case 93:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-1461353317), (-1461353341)))
					{
						num = 77;
						continue;
					}
					goto IL_107b;
				case 92:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((1470916642), (1470916667)))
					{
						num = 78;
						continue;
					}
					goto IL_0461;
				case 36:
					if (valueCase_ == (ValueOneofCase)5)
					{
						num = 55;
						continue;
					}
					goto IL_0a68;
				case 42:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterRelationInRange))));
					goto IL_0870;
				case 5:
					if (valueCase_ == (ValueOneofCase)(43))
					{
						num = 45;
						continue;
					}
					goto IL_0e71;
				case 82:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DungeonBattleResult));
					goto IL_0a99;
				case 35:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 81;
						continue;
					}
					goto IL_11f1;
				case 30:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CycleScheduleDay));
					goto IL_08ae;
				case 56:
					if (_unknownFields != null)
					{
						num = 73;
						continue;
					}
					break;
				case 46:
					if (valueCase_ == (ValueOneofCase)(20))
					{
						num = 13;
						continue;
					}
					goto IL_020d;
				case 27:
					if (valueCase_ == (ValueOneofCase)(11))
					{
						num = 90;
						continue;
					}
					goto IL_09ed;
				case 74:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeammateRelationInRange));
					goto IL_05d3;
				case 26:
					if (valueCase_ == (ValueOneofCase)23)
					{
						num = 1;
						continue;
					}
					goto IL_040c;
				case 64:
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 91;
						continue;
					}
					goto IL_028a;
				case 58:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).LeaderRelationChanged))))));
					goto IL_0401;
				case 66:
					if (valueCase_ == (ValueOneofCase)(39))
					{
						num = 30;
						continue;
					}
					goto IL_08ae;
				case 23:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleWeatherBonus))));
					goto IL_01cb;
				case 69:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-1712765078), (1712765111)))
					{
						num = 82;
						continue;
					}
					goto IL_0a99;
				case 45:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterDayArrange))))));
					goto IL_0e71;
				case 31:
					if (valueCase_ == (ValueOneofCase)28)
					{
						num = 42;
						continue;
					}
					goto IL_0870;
				case 8:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).AssistEffectExist));
					goto IL_0b69;
				case 22:
					if (valueCase_ == (ValueOneofCase)7)
					{
						num = 74;
						continue;
					}
					goto IL_05d3;
				case 71:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteBubbleLogic))));
					goto IL_1153;
				case 77:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).IsHealTarget))))));
					goto IL_107b;
				case 47:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).UIClose));
					goto IL_0202;
				case 63:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-883016648), (883016679)))
					{
						num = 28;
						continue;
					}
					goto IL_03f6;
				case 55:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeammateRelationChanged))));
					goto IL_0a68;
				case 80:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 16;
						continue;
					}
					goto IL_0e66;
				case 70:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatusByBuffType))));
					goto IL_0e87;
				case 11:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetIpId))));
					goto IL_0a03;
				case 86:
					if (valueCase_ == (ValueOneofCase)(14))
					{
						num = 25;
						continue;
					}
					goto IL_0d78;
				case 18:
					if (valueCase_ == (ValueOneofCase)38)
					{
						num = 7;
						continue;
					}
					goto IL_0a0e;
				case 79:
					if (valueCase_ == (ValueOneofCase)(41))
					{
						num = 0;
						continue;
					}
					goto IL_0f4b;
				case 28:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterHasStatus))))));
					goto IL_03f6;
				case 88:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((597055633), (597055631)))
					{
						num = 71;
						continue;
					}
					goto IL_1153;
				case 39:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetScript));
					goto IL_01e1;
				case 17:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2138361805), (-2138361779)))
					{
						num = 9;
						continue;
					}
					goto IL_10a1;
				case 62:
					if (valueCase_ == (ValueOneofCase)13)
					{
						num = 85;
						continue;
					}
					goto IL_09f8;
				case 72:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).RelationTogether));
					goto IL_10ac;
				case 57:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteStoryIDInScript));
					goto IL_07a2;
				case 40:
					{
						if (valueCase_ == (ValueOneofCase)(12))
						{
							num = 70;
							continue;
						}
						goto IL_0e87;
					}
					IL_020d:
					num = 54;
					continue;
					IL_0f4b:
					num = 22;
					continue;
					IL_10a1:
					num = 31;
					continue;
					IL_0e87:
					num = 80;
					continue;
					IL_0d52:
					num = 6;
					continue;
					IL_03f6:
					num = 64;
					continue;
					IL_1153:
					num = 46;
					continue;
					IL_09f8:
					num = 84;
					continue;
					IL_0461:
					num = 49;
					continue;
					IL_10b7:
					num = 44;
					continue;
					IL_05d3:
					num = 56;
					continue;
					IL_07d0:
					num = 93;
					continue;
					IL_01e1:
					num = 92;
					continue;
					IL_08ae:
					num = 34;
					continue;
					IL_0a99:
					num = 79;
					continue;
					IL_0b3d:
					num = 36;
					continue;
					IL_0e71:
					num = 68;
					continue;
					IL_0870:
					num = 50;
					continue;
					IL_0a68:
					num = 24;
					continue;
					IL_0189:
					num = 17;
					continue;
					IL_107b:
					num = 35;
					continue;
					IL_11f1:
					num = 86;
					continue;
					IL_0d78:
					num = 63;
					continue;
					IL_113d:
					num = 88;
					continue;
					IL_0202:
					num = 62;
					continue;
					IL_0a03:
					num = 52;
					continue;
					IL_11d1:
					num = 4;
					continue;
					IL_0e66:
					num = 51;
					continue;
					IL_040c:
					num = 66;
					continue;
					IL_0495:
					num = 41;
					continue;
					IL_0401:
					num = 26;
					continue;
					IL_0fb3:
					num = 32;
					continue;
					IL_0a0e:
					num = 29;
					continue;
					IL_10ac:
					num = 5;
					continue;
					IL_0b27:
					num = 67;
					continue;
					IL_07a2:
					num = 83;
					continue;
					IL_0662:
					num = 65;
					continue;
					IL_0b69:
					num = 60;
					continue;
					IL_01cb:
					num = 20;
					continue;
					IL_028a:
					num = 21;
					continue;
					IL_0f40:
					num = 40;
					continue;
					IL_0770:
					num = 59;
					continue;
					IL_09c5:
					num = 69;
					continue;
					IL_0ce3:
					num = 18;
					continue;
					IL_09ed:
					num = 37;
					continue;
					IL_0c8a:
					num = 27;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CultivationStatusConditionBase other)
		{
			if (other == null)
			{
				return;
			}
			int num = 56;
			while (true)
			{
				switch (num)
				{
				case 77:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleIDMatch = (Cfg.Commoncondition.ScheduleIDMatch)(new ScheduleIDMatch());
					goto IL_11d6;
				case 11:
					((Cfg.Commoncondition.AssistEffectExist)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).AssistEffectExist)).MergeFrom((Cfg.Commoncondition.AssistEffectExist)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).AssistEffectExist));
					goto IL_0cb1;
				case 55:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).IsHealTarget = (Cfg.Commoncondition.IsHealTarget)(new IsHealTarget());
					goto IL_0a7d;
				case 71:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterRelationInRangeByShowPos == null)
					{
						num = 13;
						break;
					}
					goto IL_11e1;
				case 1:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).BattleCharacterAppear == null)
					{
						num = 12;
						break;
					}
					goto IL_0440;
				case 54:
					((Cfg.Commoncondition.IsHealTarget)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).IsHealTarget)).MergeFrom((Cfg.Commoncondition.IsHealTarget)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).IsHealTarget));
					goto IL_0cb1;
				case 23:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeammateRelationInRange == null)
					{
						num = 29;
						break;
					}
					goto IL_0c9b;
				case 37:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeammateRelationChanged == null)
					{
						num = 40;
						break;
					}
					goto IL_025b;
				case 92:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteTxtBubble == null)
					{
						num = 83;
						break;
					}
					goto IL_0cd1;
				case 6:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterPressureHighest = (Cfg.Commoncondition.CharacterPressureHighest)(new CharacterPressureHighest());
					goto IL_0c02;
				case 4:
					((Cfg.Commoncondition.TargetPosition)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetPosition)).MergeFrom((Cfg.Commoncondition.TargetPosition)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).TargetPosition));
					goto IL_0cb1;
				case 65:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetPosition = (Cfg.Commoncondition.TargetPosition)(new TargetPosition());
					goto IL_06cf;
				case 57:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CycleScheduleDay == null)
					{
						num = 0;
						break;
					}
					goto IL_118e;
				case 83:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteTxtBubble = (Cfg.Commoncondition.CompleteTxtBubble)(new CompleteTxtBubble());
					goto IL_0cd1;
				case 20:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterInTeam == null)
					{
						num = 47;
						break;
					}
					goto IL_166b;
				case 68:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteBubbleLogic = (Cfg.Commoncondition.CompleteBubbleLogic)(new CompleteBubbleLogic());
					goto IL_16bb;
				case 42:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).GlobalStoryField == null)
					{
						num = 109;
						break;
					}
					goto IL_0a9e;
				case 86:
					((Cfg.Commoncondition.CharacterUnlockRP)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterUnlockRP)).MergeFrom((Cfg.Commoncondition.CharacterUnlockRP)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CharacterUnlockRP));
					goto IL_0cb1;
				case 63:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterRelationInRange == null)
					{
						num = 67;
						break;
					}
					goto IL_060d;
				case 91:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).PressureInRange = (Cfg.Commoncondition.PressureInRange)(new PressureInRange());
					goto IL_08a0;
				case 96:
					((Cfg.Commoncondition.LeaderRelationChanged)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).LeaderRelationChanged)).MergeFrom((Cfg.Commoncondition.LeaderRelationChanged)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).LeaderRelationChanged));
					goto IL_0cb1;
				case 74:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).IsHealTarget == null)
					{
						num = 55;
						break;
					}
					goto IL_0a7d;
				case 88:
					((Cfg.Commoncondition.RelationTogether)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).RelationTogether)).MergeFrom((Cfg.Commoncondition.RelationTogether)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).RelationTogether));
					goto IL_0cb1;
				case 24:
					((Cfg.Commoncondition.IsSameWithFree)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).IsSameWithFree)).MergeFrom((Cfg.Commoncondition.IsSameWithFree)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).IsSameWithFree));
					goto IL_0cb1;
				case 80:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleDayCnt = (Cfg.Commoncondition.ScheduleDayCnt)(new ScheduleDayCnt());
					goto IL_13ca;
				case 50:
					((Cfg.Commoncondition.DungeonBattleResult)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DungeonBattleResult)).MergeFrom((Cfg.Commoncondition.DungeonBattleResult)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).DungeonBattleResult));
					goto IL_0cb1;
				case 95:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetPosition == null)
					{
						num = 65;
						break;
					}
					goto IL_06cf;
				case 64:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatus = (Cfg.Commoncondition.HasStatus)(new HasStatus());
					goto IL_06c4;
				case 105:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetDifficulty == null)
					{
						num = 114;
						break;
					}
					goto IL_097c;
				case 61:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DayShopSpend == null)
					{
						num = 34;
						break;
					}
					goto IL_11cb;
				case 82:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).PressureValue = (Cfg.Commoncondition.PressureValue)(new PressureValue());
					goto IL_0b44;
				case 108:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterHasStatus == null)
					{
						num = 58;
						break;
					}
					goto IL_031a;
				case 40:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeammateRelationChanged = (Cfg.Commoncondition.TeammateRelationChanged)(new TeammateRelationChanged());
					goto IL_025b;
				case 49:
					((Cfg.Commoncondition.TargetDifficulty)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetDifficulty)).MergeFrom((Cfg.Commoncondition.TargetDifficulty)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).TargetDifficulty));
					goto IL_0cb1;
				case 124:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterUnlockRP = (Cfg.Commoncondition.CharacterUnlockRP)(new CharacterUnlockRP());
					goto IL_1324;
				case 99:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).SameScheduleAsSrc == null)
					{
						num = 134;
						break;
					}
					goto IL_1016;
				default:
				{
					ValueOneofCase valueOneofCase = ((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).ValueCase;
					switch (valueOneofCase - (1))
					{
					case ValueOneofCase.TargetScript:
						num = 95;
						goto end_IL_000c;
					case ValueOneofCase.CharacterHasStatus:
						num = 20;
						goto end_IL_000c;
					case ValueOneofCase.NotInStage:
						num = 69;
						goto end_IL_000c;
					case ValueOneofCase.GlobalStoryField:
						num = 63;
						goto end_IL_000c;
					case ValueOneofCase.AssistEffectExist:
						num = 59;
						goto end_IL_000c;
					case ValueOneofCase.CharacterPressureHighest:
						num = 97;
						goto end_IL_000c;
					case ValueOneofCase.ScheduleParticipation:
						num = 26;
						goto end_IL_000c;
					case ValueOneofCase.DayInitPoint:
						num = 61;
						goto end_IL_000c;
					case ValueOneofCase.CycleScheduleDay:
						num = 14;
						goto end_IL_000c;
					case ValueOneofCase.BattleCharacterAppear:
						num = 122;
						goto end_IL_000c;
					case ValueOneofCase.BattleParticipation:
						num = 136;
						goto end_IL_000c;
					case ValueOneofCase.LeaderRelationInRange:
						num = 51;
						goto end_IL_000c;
					case ValueOneofCase.ConditionBattleLastBattleResult:
						num = 105;
						goto end_IL_000c;
					case ValueOneofCase.TeammateRelationChanged:
						num = 8;
						goto end_IL_000c;
					case ValueOneofCase.CharacterArrange:
						num = 90;
						goto end_IL_000c;
					case ValueOneofCase.PressureValue:
						num = 42;
						goto end_IL_000c;
					case ValueOneofCase.SameScheduleAsSrc:
						num = 37;
						goto end_IL_000c;
					case ValueOneofCase.HasStatusByBuffType:
						num = 135;
						goto end_IL_000c;
					case ValueOneofCase.UIClose:
						num = 98;
						goto end_IL_000c;
					case ValueOneofCase.HasStatusByTag:
						num = 76;
						goto end_IL_000c;
					case ValueOneofCase.CompleteTxtBubble:
						num = 57;
						goto end_IL_000c;
					case ValueOneofCase.LeaderRelationChanged:
						num = 23;
						goto end_IL_000c;
					case ValueOneofCase.CharacterInTeam:
						num = 126;
						goto end_IL_000c;
					case ValueOneofCase.CharacterDayArrange:
						num = 107;
						goto end_IL_000c;
					case ValueOneofCase.RelationTogether:
						num = 133;
						goto end_IL_000c;
					case ValueOneofCase.PressureInRange:
						num = 41;
						goto end_IL_000c;
					case ValueOneofCase.None:
						num = 70;
						goto end_IL_000c;
					case ValueOneofCase.CharacterRelationInRangeByShowPos:
						num = 45;
						goto end_IL_000c;
					case ValueOneofCase.TeamChangeType:
						num = 39;
						goto end_IL_000c;
					case ValueOneofCase.TargetPosition:
						num = 3;
						goto end_IL_000c;
					case ValueOneofCase.ScheduleDayCnt:
						num = 99;
						goto end_IL_000c;
					case ValueOneofCase.DungeonBattleResult:
						num = 1;
						goto end_IL_000c;
					case ValueOneofCase.TargetIpId:
						num = 89;
						goto end_IL_000c;
					case ValueOneofCase.IsHealTarget:
						num = 113;
						goto end_IL_000c;
					case ValueOneofCase.CompleteBubbleLogic:
						num = 108;
						goto end_IL_000c;
					case ValueOneofCase.CharacterUnlockRP:
						num = 35;
						goto end_IL_000c;
					case ValueOneofCase.DayShopSpend:
						num = 93;
						goto end_IL_000c;
					case ValueOneofCase.TeammateRelationInRange:
						num = 87;
						goto end_IL_000c;
					case ValueOneofCase.CharacterRelationInRange:
						num = 71;
						goto end_IL_000c;
					case ValueOneofCase.CompleteStoryIDInScript:
						num = 92;
						goto end_IL_000c;
					case ValueOneofCase.ScheduleIDMatch:
						num = 85;
						goto end_IL_000c;
					case ValueOneofCase.CompleteLogicIDInScript:
						num = 28;
						goto end_IL_000c;
					case ValueOneofCase.ScheduleFestivalBonus:
						num = 74;
						goto end_IL_000c;
					case ValueOneofCase.HasStatus:
						num = 66;
						goto end_IL_000c;
					case ValueOneofCase.IsSameWithFree:
						num = 16;
						goto end_IL_000c;
					case ValueOneofCase.ScheduleWeatherBonus:
						num = 139;
						goto end_IL_000c;
					}
					goto IL_0cb1;
				}
				case 120:
					((Cfg.Commoncondition.CharacterHasStatus)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterHasStatus)).MergeFrom((Cfg.Commoncondition.CharacterHasStatus)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CharacterHasStatus));
					goto IL_0cb1;
				case 41:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleParticipation == null)
					{
						num = 116;
						break;
					}
					goto IL_0ea2;
				case 129:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterDayArrange = (Cfg.Commoncondition.CharacterDayArrange)(new CharacterDayArrange());
					goto IL_0afe;
				case 112:
					((Cfg.Commoncondition.ScheduleIDMatch)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleIDMatch)).MergeFrom((Cfg.Commoncondition.ScheduleIDMatch)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).ScheduleIDMatch));
					goto IL_0cb1;
				case 104:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatusByBuffType = (Cfg.Commoncondition.HasStatusByBuffType)(new HasStatusByBuffType());
					goto IL_1090;
				case 107:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterUnlockRP == null)
					{
						num = 124;
						break;
					}
					goto IL_1324;
				case 81:
					((Cfg.Commoncondition.ScheduleWeatherBonus)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleWeatherBonus)).MergeFrom((Cfg.Commoncondition.ScheduleWeatherBonus)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).ScheduleWeatherBonus));
					goto IL_0cb1;
				case 32:
					((Cfg.Commoncondition.TeammateRelationInRange)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeammateRelationInRange)).MergeFrom((Cfg.Commoncondition.TeammateRelationInRange)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).TeammateRelationInRange));
					goto IL_0cb1;
				case 25:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeamChangeType = (Cfg.Commoncondition.TeamChangeType)(new TeamChangeType());
					goto IL_076a;
				case 111:
					((Cfg.Commoncondition.LeaderRelationInRange)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).LeaderRelationInRange)).MergeFrom((Cfg.Commoncondition.LeaderRelationInRange)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).LeaderRelationInRange));
					goto IL_0cb1;
				case 115:
					((Cfg.Commoncondition.DayInitPoint)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DayInitPoint)).MergeFrom((Cfg.Commoncondition.DayInitPoint)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).DayInitPoint));
					goto IL_0cb1;
				case 100:
					((Cfg.Commoncondition.CharacterInTeam)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterInTeam)).MergeFrom((Cfg.Commoncondition.CharacterInTeam)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CharacterInTeam));
					goto IL_0cb1;
				case 78:
					((Cfg.Commoncondition.SameScheduleAsSrc)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).SameScheduleAsSrc)).MergeFrom((Cfg.Commoncondition.SameScheduleAsSrc)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).SameScheduleAsSrc));
					goto IL_0cb1;
				case 30:
					((Cfg.Commoncondition.ScheduleParticipation)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleParticipation)).MergeFrom((Cfg.Commoncondition.ScheduleParticipation)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).ScheduleParticipation));
					goto IL_0cb1;
				case 5:
					((Cfg.Commoncondition.ScheduleFestivalBonus)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleFestivalBonus)).MergeFrom((Cfg.Commoncondition.ScheduleFestivalBonus)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).ScheduleFestivalBonus));
					goto IL_0cb1;
				case 16:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).PressureValue == null)
					{
						num = 82;
						break;
					}
					goto IL_0b44;
				case 109:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).GlobalStoryField = (Cfg.Commoncondition.GlobalStoryField)(new GlobalStoryField());
					goto IL_0a9e;
				case 121:
					((Cfg.Commoncondition.CharacterRelationInRange)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterRelationInRange)).MergeFrom((Cfg.Commoncondition.CharacterRelationInRange)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CharacterRelationInRange));
					goto IL_0cb1;
				case 90:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteStoryIDInScript == null)
					{
						num = 79;
						break;
					}
					goto IL_04c2;
				case 117:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).UIClose = (Cfg.Commoncondition.UIClose)(new UIClose());
					goto IL_134f;
				case 31:
					((Cfg.Commoncondition.BattleParticipation)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).BattleParticipation)).MergeFrom((Cfg.Commoncondition.BattleParticipation)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).BattleParticipation));
					goto IL_0cb1;
				case 45:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteBubbleLogic == null)
					{
						num = 68;
						break;
					}
					goto IL_16bb;
				case 84:
					((Cfg.Commoncondition.PressureInRange)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).PressureInRange)).MergeFrom((Cfg.Commoncondition.PressureInRange)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).PressureInRange));
					goto IL_0cb1;
				case 59:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterPressureHighest == null)
					{
						num = 6;
						break;
					}
					goto IL_0c02;
				case 118:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleFestivalBonus = (Cfg.Commoncondition.ScheduleFestivalBonus)(new ScheduleFestivalBonus());
					goto IL_0528;
				case 48:
					((Cfg.Commoncondition.TargetScript)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetScript)).MergeFrom((Cfg.Commoncondition.TargetScript)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).TargetScript));
					goto IL_0cb1;
				case 137:
					((Cfg.Commoncondition.CycleScheduleDay)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CycleScheduleDay)).MergeFrom((Cfg.Commoncondition.CycleScheduleDay)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CycleScheduleDay));
					goto IL_0cb1;
				case 97:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).NotInStage == null)
					{
						num = 18;
						break;
					}
					goto IL_03e9;
				case 106:
					((Cfg.Commoncondition.CompleteLogicIDInScript)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteLogicIDInScript)).MergeFrom((Cfg.Commoncondition.CompleteLogicIDInScript)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CompleteLogicIDInScript));
					goto IL_0cb1;
				case 15:
					((Cfg.Commoncondition.HasStatusByTag)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatusByTag)).MergeFrom((Cfg.Commoncondition.HasStatusByTag)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).HasStatusByTag));
					goto IL_0cb1;
				case 10:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ConditionBattleLastBattleResult = (Cfg.Commoncondition.ConditionBattleLastBattleResult)(new ConditionBattleLastBattleResult());
					goto IL_16eb;
				case 101:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterArrange = (Cfg.Commoncondition.CharacterArrange)(new CharacterArrange());
					goto IL_15c8;
				case 75:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DayInitPoint = (Cfg.Commoncondition.DayInitPoint)(new DayInitPoint());
					goto IL_0678;
				case 29:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeammateRelationInRange = (Cfg.Commoncondition.TeammateRelationInRange)(new TeammateRelationInRange());
					goto IL_0c9b;
				case 122:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).UIClose == null)
					{
						num = 117;
						break;
					}
					goto IL_134f;
				case 85:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleWeatherBonus == null)
					{
						num = 19;
						break;
					}
					goto IL_0a88;
				case 22:
					((Cfg.Commoncondition.HasStatus)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatus)).MergeFrom((Cfg.Commoncondition.HasStatus)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).HasStatus));
					goto IL_0cb1;
				case 52:
					((Cfg.Commoncondition.TeammateRelationChanged)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeammateRelationChanged)).MergeFrom((Cfg.Commoncondition.TeammateRelationChanged)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).TeammateRelationChanged));
					goto IL_0cb1;
				case 67:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterRelationInRange = (Cfg.Commoncondition.CharacterRelationInRange)(new CharacterRelationInRange());
					goto IL_060d;
				case 136:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatus == null)
					{
						num = 64;
						break;
					}
					goto IL_06c4;
				case 14:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).AssistEffectExist == null)
					{
						num = 130;
						break;
					}
					goto IL_0bf7;
				case 8:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).LeaderRelationChanged == null)
					{
						num = 103;
						break;
					}
					goto IL_073f;
				case 94:
					((Cfg.Commoncondition.CompleteBubbleLogic)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteBubbleLogic)).MergeFrom((Cfg.Commoncondition.CompleteBubbleLogic)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CompleteBubbleLogic));
					goto IL_0cb1;
				case 103:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).LeaderRelationChanged = (Cfg.Commoncondition.LeaderRelationChanged)(new LeaderRelationChanged());
					goto IL_073f;
				case 12:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).BattleCharacterAppear = (Cfg.Commoncondition.BattleCharacterAppear)(new BattleCharacterAppear());
					goto IL_0440;
				case 69:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterDayArrange == null)
					{
						num = 129;
						break;
					}
					goto IL_0afe;
				case 93:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetIpId == null)
					{
						num = 36;
						break;
					}
					goto IL_0a12;
				case 113:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).IsSameWithFree == null)
					{
						num = 72;
						break;
					}
					goto IL_1104;
				case 19:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleWeatherBonus = (Cfg.Commoncondition.ScheduleWeatherBonus)(new ScheduleWeatherBonus());
					goto IL_0a88;
				case 21:
					((Cfg.Commoncondition.CharacterPressureHighest)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterPressureHighest)).MergeFrom((Cfg.Commoncondition.CharacterPressureHighest)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CharacterPressureHighest));
					goto IL_0cb1;
				case 36:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetIpId = (Cfg.Commoncondition.TargetIpId)(new TargetIpId());
					goto IL_0a12;
				case 79:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteStoryIDInScript = (Cfg.Commoncondition.CompleteStoryIDInScript)(new CompleteStoryIDInScript());
					goto IL_04c2;
				case 139:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleFestivalBonus == null)
					{
						num = 118;
						break;
					}
					goto IL_0528;
				case 128:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DungeonBattleResult = (Cfg.Commoncondition.DungeonBattleResult)(new DungeonBattleResult());
					goto IL_0ed2;
				case 70:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).PressureInRange == null)
					{
						num = 91;
						break;
					}
					goto IL_08a0;
				case 76:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeamChangeType == null)
					{
						num = 25;
						break;
					}
					goto IL_076a;
				case 114:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetDifficulty = (Cfg.Commoncondition.TargetDifficulty)(new TargetDifficulty());
					goto IL_097c;
				case 130:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).AssistEffectExist = (Cfg.Commoncondition.AssistEffectExist)(new AssistEffectExist());
					goto IL_0bf7;
				case 127:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatusByTag = (Cfg.Commoncondition.HasStatusByTag)(new HasStatusByTag());
					goto IL_0d63;
				case 123:
					((Cfg.Commoncondition.CompleteStoryIDInScript)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteStoryIDInScript)).MergeFrom((Cfg.Commoncondition.CompleteStoryIDInScript)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CompleteStoryIDInScript));
					goto IL_0cb1;
				case 125:
					((Cfg.Commoncondition.TargetIpId)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetIpId)).MergeFrom((Cfg.Commoncondition.TargetIpId)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).TargetIpId));
					goto IL_0cb1;
				case 27:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).BattleParticipation = (Cfg.Commoncondition.BattleParticipation)(new BattleParticipation());
					goto IL_028b;
				case 66:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatusByBuffType == null)
					{
						num = 104;
						break;
					}
					goto IL_1090;
				case 0:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CycleScheduleDay = (Cfg.Commoncondition.CycleScheduleDay)(new CycleScheduleDay());
					goto IL_118e;
				case 33:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).RelationTogether = (Cfg.Commoncondition.RelationTogether)(new RelationTogether());
					goto IL_0d43;
				case 9:
					((Cfg.Commoncondition.NotInStage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).NotInStage)).MergeFrom((Cfg.Commoncondition.NotInStage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).NotInStage));
					goto IL_0cb1;
				case 28:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DayInitPoint == null)
					{
						num = 75;
						break;
					}
					goto IL_0678;
				case 39:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteLogicIDInScript == null)
					{
						num = 43;
						break;
					}
					goto IL_0d13;
				case 43:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteLogicIDInScript = (Cfg.Commoncondition.CompleteLogicIDInScript)(new CompleteLogicIDInScript());
					goto IL_0d13;
				case 72:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).IsSameWithFree = (Cfg.Commoncondition.IsSameWithFree)(new IsSameWithFree());
					goto IL_1104;
				case 131:
					((Cfg.Commoncondition.ConditionBattleLastBattleResult)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ConditionBattleLastBattleResult)).MergeFrom((Cfg.Commoncondition.ConditionBattleLastBattleResult)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).ConditionBattleLastBattleResult));
					goto IL_0cb1;
				case 2:
					((Cfg.Commoncondition.DayShopSpend)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DayShopSpend)).MergeFrom((Cfg.Commoncondition.DayShopSpend)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).DayShopSpend));
					goto IL_0cb1;
				case 133:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).BattleParticipation == null)
					{
						num = 27;
						break;
					}
					goto IL_028b;
				case 98:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterArrange == null)
					{
						num = 101;
						break;
					}
					goto IL_15c8;
				case 18:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).NotInStage = (Cfg.Commoncondition.NotInStage)(new NotInStage());
					goto IL_03e9;
				case 135:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatusByTag == null)
					{
						num = 127;
						break;
					}
					goto IL_0d63;
				case 132:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetScript = (Cfg.Commoncondition.TargetScript)(new TargetScript());
					goto IL_0683;
				case 110:
					((Cfg.Commoncondition.PressureValue)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).PressureValue)).MergeFrom((Cfg.Commoncondition.PressureValue)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).PressureValue));
					goto IL_0cb1;
				case 116:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleParticipation = (Cfg.Commoncondition.ScheduleParticipation)(new ScheduleParticipation());
					goto IL_0ea2;
				case 44:
					((Cfg.Commoncondition.UIClose)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).UIClose)).MergeFrom((Cfg.Commoncondition.UIClose)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).UIClose));
					goto IL_0cb1;
				case 34:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DayShopSpend = (Cfg.Commoncondition.DayShopSpend)(new DayShopSpend());
					goto IL_11cb;
				case 89:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetScript == null)
					{
						num = 132;
						break;
					}
					goto IL_0683;
				case 3:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleIDMatch == null)
					{
						num = 77;
						break;
					}
					goto IL_11d6;
				case 38:
					((Cfg.Commoncondition.ScheduleDayCnt)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleDayCnt)).MergeFrom((Cfg.Commoncondition.ScheduleDayCnt)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).ScheduleDayCnt));
					goto IL_0cb1;
				case 51:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).RelationTogether == null)
					{
						num = 33;
						break;
					}
					goto IL_0d43;
				case 35:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ConditionBattleLastBattleResult == null)
					{
						num = 10;
						break;
					}
					goto IL_16eb;
				case 53:
					((Cfg.Commoncondition.BattleCharacterAppear)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).BattleCharacterAppear)).MergeFrom((Cfg.Commoncondition.BattleCharacterAppear)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).BattleCharacterAppear));
					goto IL_0cb1;
				case 119:
					((Cfg.Commoncondition.TeamChangeType)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeamChangeType)).MergeFrom((Cfg.Commoncondition.TeamChangeType)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).TeamChangeType));
					goto IL_0cb1;
				case 138:
					((Cfg.Commoncondition.HasStatusByBuffType)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatusByBuffType)).MergeFrom((Cfg.Commoncondition.HasStatusByBuffType)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).HasStatusByBuffType));
					goto IL_0cb1;
				case 102:
					((Cfg.Commoncondition.CharacterArrange)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterArrange)).MergeFrom((Cfg.Commoncondition.CharacterArrange)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CharacterArrange));
					goto IL_0cb1;
				case 58:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterHasStatus = (Cfg.Commoncondition.CharacterHasStatus)(new CharacterHasStatus());
					goto IL_031a;
				case 26:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleDayCnt == null)
					{
						num = 80;
						break;
					}
					goto IL_13ca;
				case 73:
					((Cfg.Commoncondition.CompleteTxtBubble)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteTxtBubble)).MergeFrom((Cfg.Commoncondition.CompleteTxtBubble)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CompleteTxtBubble));
					goto IL_0cb1;
				case 62:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).LeaderRelationInRange = (Cfg.Commoncondition.LeaderRelationInRange)(new LeaderRelationInRange());
					goto IL_044b;
				case 47:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterInTeam = (Cfg.Commoncondition.CharacterInTeam)(new CharacterInTeam());
					goto IL_166b;
				case 87:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).LeaderRelationInRange == null)
					{
						num = 62;
						break;
					}
					goto IL_044b;
				case 60:
					((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterRelationInRangeByShowPos)).MergeFrom((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CharacterRelationInRangeByShowPos));
					goto IL_0cb1;
				case 134:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).SameScheduleAsSrc = (Cfg.Commoncondition.SameScheduleAsSrc)(new SameScheduleAsSrc());
					goto IL_1016;
				case 46:
					((Cfg.Commoncondition.CharacterDayArrange)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterDayArrange)).MergeFrom((Cfg.Commoncondition.CharacterDayArrange)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).CharacterDayArrange));
					goto IL_0cb1;
				case 126:
					if (((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DungeonBattleResult == null)
					{
						num = 128;
						break;
					}
					goto IL_0ed2;
				case 7:
					((Cfg.Commoncondition.GlobalStoryField)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).GlobalStoryField)).MergeFrom((Cfg.Commoncondition.GlobalStoryField)(((Cfg.Commoncondition.CultivationStatusConditionBase)(other)).GlobalStoryField));
					goto IL_0cb1;
				case 13:
					((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterRelationInRangeByShowPos = (Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(new CharacterRelationInRangeByShowPos());
					goto IL_11e1;
				case 17:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_044b:
					num = 111;
					break;
					IL_08a0:
					num = 84;
					break;
					IL_060d:
					num = 121;
					break;
					IL_0683:
					num = 48;
					break;
					IL_11d6:
					num = 112;
					break;
					IL_0a9e:
					num = 7;
					break;
					IL_0d13:
					num = 106;
					break;
					IL_16bb:
					num = 94;
					break;
					IL_0d43:
					num = 88;
					break;
					IL_028b:
					num = 31;
					break;
					IL_0d63:
					num = 15;
					break;
					IL_11e1:
					num = 60;
					break;
					IL_166b:
					num = 100;
					break;
					IL_0ed2:
					num = 50;
					break;
					IL_1104:
					num = 24;
					break;
					IL_0a12:
					num = 125;
					break;
					IL_118e:
					num = 137;
					break;
					IL_073f:
					num = 96;
					break;
					IL_06cf:
					num = 4;
					break;
					IL_0bf7:
					num = 11;
					break;
					IL_0a88:
					num = 81;
					break;
					IL_0c02:
					num = 21;
					break;
					IL_0678:
					num = 115;
					break;
					IL_15c8:
					num = 102;
					break;
					IL_16eb:
					num = 131;
					break;
					IL_03e9:
					num = 9;
					break;
					IL_0528:
					num = 5;
					break;
					IL_0a7d:
					num = 54;
					break;
					IL_0cd1:
					num = 73;
					break;
					IL_134f:
					num = 44;
					break;
					IL_04c2:
					num = 123;
					break;
					IL_076a:
					num = 119;
					break;
					IL_025b:
					num = 52;
					break;
					IL_1090:
					num = 138;
					break;
					IL_0afe:
					num = 46;
					break;
					IL_0ea2:
					num = 30;
					break;
					IL_0cb1:
					num = 17;
					break;
					IL_1016:
					num = 78;
					break;
					IL_1324:
					num = 86;
					break;
					IL_0c9b:
					num = 32;
					break;
					IL_031a:
					num = 120;
					break;
					IL_0b44:
					num = 110;
					break;
					IL_11cb:
					num = 2;
					break;
					IL_097c:
					num = 49;
					break;
					IL_06c4:
					num = 22;
					break;
					IL_13ca:
					num = 38;
					break;
					IL_0440:
					num = 53;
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
			NotInStage notInStage = default;
			AssistEffectExist assistEffectExist = default;
			uint num2 = default;
			CharacterArrange characterArrange = default;
			CharacterHasStatus characterHasStatus = default;
			LeaderRelationInRange leaderRelationInRange = default;
			PressureInRange pressureInRange = default;
			DayShopSpend dayShopSpend = default;
			DayInitPoint dayInitPoint = default;
			BattleCharacterAppear battleCharacterAppear = default;
			LeaderRelationChanged leaderRelationChanged = default;
			UIClose uIClose = default;
			TeammateRelationChanged teammateRelationChanged = default;
			TargetIpId targetIpId = default;
			TargetDifficulty targetDifficulty = default;
			TargetPosition targetPosition = default;
			CharacterUnlockRP characterUnlockRP = default;
			CompleteTxtBubble completeTxtBubble = default;
			CharacterInTeam characterInTeam = default;
			CharacterRelationInRange characterRelationInRange = default;
			IsSameWithFree isSameWithFree = default;
			TeamChangeType teamChangeType = default;
			PressureValue pressureValue = default;
			BattleParticipation battleParticipation = default;
			IsHealTarget isHealTarget = default;
			ScheduleWeatherBonus scheduleWeatherBonus = default;
			GlobalStoryField globalStoryField = default;
			CycleScheduleDay cycleScheduleDay = default;
			HasStatusByBuffType hasStatusByBuffType = default;
			HasStatusByTag hasStatusByTag = default;
			ScheduleParticipation scheduleParticipation = default;
			CompleteStoryIDInScript completeStoryIDInScript = default;
			ScheduleDayCnt scheduleDayCnt = default;
			ScheduleFestivalBonus scheduleFestivalBonus = default;
			ScheduleIDMatch scheduleIDMatch = default;
			CharacterDayArrange characterDayArrange = default;
			CharacterPressureHighest characterPressureHighest = default;
			CompleteBubbleLogic completeBubbleLogic = default;
			TeammateRelationInRange teammateRelationInRange = default;
			HasStatus hasStatus = default;
			CompleteLogicIDInScript completeLogicIDInScript = default;
			CharacterRelationInRangeByShowPos characterRelationInRangeByShowPos = default;
			DungeonBattleResult dungeonBattleResult = default;
			TargetScript targetScript = default;
			SameScheduleAsSrc sameScheduleAsSrc = default;
			ConditionBattleLastBattleResult conditionBattleLastBattleResult = default;
			RelationTogether relationTogether = default;
			while (true)
			{
				int num = 122;
				while (true)
				{
					switch (num)
					{
					case 56:
						notInStage = new NotInStage();
						if (valueCase_ == (ValueOneofCase)(42))
						{
							num = 149;
							continue;
						}
						goto IL_1da6;
					case 108:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(assistEffectExist));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).AssistEffectExist = (Cfg.Commoncondition.AssistEffectExist)(assistEffectExist);
						break;
					case 111:
						num = ((num2 != (uint)(218)) ? 55 : 196);
						continue;
					case 69:
						((Cfg.Commoncondition.AssistEffectExist)(assistEffectExist)).MergeFrom((Cfg.Commoncondition.AssistEffectExist)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).AssistEffectExist));
						goto IL_1420;
					case 137:
						characterArrange = new CharacterArrange();
						if (valueCase_ == (ValueOneofCase)36)
						{
							num = 102;
							continue;
						}
						goto IL_1905;
					case 46:
						num = ((num2 != (uint)(146)) ? 54 : 141);
						continue;
					case 191:
						num = ((num2 != (uint)(306)) ? 120 : 87);
						continue;
					case 148:
						((Cfg.Commoncondition.CharacterHasStatus)(characterHasStatus)).MergeFrom((Cfg.Commoncondition.CharacterHasStatus)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterHasStatus));
						goto IL_144c;
					case 47:
						leaderRelationInRange = new LeaderRelationInRange();
						if (valueCase_ == (ValueOneofCase)8)
						{
							num = 140;
							continue;
						}
						goto IL_1642;
					case 99:
						pressureInRange = new PressureInRange();
						if (valueCase_ == (ValueOneofCase)(1))
						{
							num = 174;
							continue;
						}
						goto IL_116f;
					case 170:
						((Cfg.Commoncondition.DayShopSpend)(dayShopSpend)).MergeFrom((Cfg.Commoncondition.DayShopSpend)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DayShopSpend));
						goto IL_04c1;
					case 28:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(dayInitPoint));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DayInitPoint = (Cfg.Commoncondition.DayInitPoint)(dayInitPoint);
						break;
					case 90:
						battleCharacterAppear = new BattleCharacterAppear();
						if (valueCase_ == (ValueOneofCase)34)
						{
							num = 48;
							continue;
						}
						goto IL_1032;
					case 143:
						((Cfg.Commoncondition.DayInitPoint)(dayInitPoint)).MergeFrom((Cfg.Commoncondition.DayInitPoint)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DayInitPoint));
						goto IL_1546;
					case 158:
						leaderRelationChanged = new LeaderRelationChanged();
						if (valueCase_ == (ValueOneofCase)6)
						{
							num = 167;
							continue;
						}
						goto IL_1a0f;
					case 37:
						uIClose = new UIClose();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1468429859), (1466438143)))
						{
							num = 159;
							continue;
						}
						goto IL_0dfd;
					case 17:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(teammateRelationChanged));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeammateRelationChanged = (Cfg.Commoncondition.TeammateRelationChanged)(teammateRelationChanged);
						break;
					case 35:
						num = ((num2 > (uint)(322)) ? 130 : 60);
						continue;
					case 141:
						targetIpId = new TargetIpId();
						if (valueCase_ == (ValueOneofCase)18)
						{
							num = 152;
							continue;
						}
						goto IL_2234;
					case 199:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(dayShopSpend));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DayShopSpend = (Cfg.Commoncondition.DayShopSpend)(dayShopSpend);
						break;
					case 188:
						num = ((num2 == (uint)ExprUtility.Multiply((1449687789), (-2044524574))) ? 68 : 26);
						continue;
					case 181:
						num = ((num2 == (uint)(290)) ? 137 : 126);
						continue;
					case 83:
						if (num2 != (uint)202)
						{
							goto IL_0f5e;
						}
						num = 80;
						continue;
					case 167:
						((Cfg.Commoncondition.LeaderRelationChanged)(leaderRelationChanged)).MergeFrom((Cfg.Commoncondition.LeaderRelationChanged)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).LeaderRelationChanged));
						goto IL_1a0f;
					case 41:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(battleCharacterAppear));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).BattleCharacterAppear = (Cfg.Commoncondition.BattleCharacterAppear)(battleCharacterAppear);
						break;
					case 117:
						targetDifficulty = new TargetDifficulty();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-1358065151), (-1358065105)))
						{
							num = 178;
							continue;
						}
						goto IL_04ee;
					case 36:
						targetPosition = new TargetPosition();
						if (valueCase_ == (ValueOneofCase)(20))
						{
							num = 78;
							continue;
						}
						goto IL_1f2a;
					case 130:
						num = ((num2 <= (uint)ExprUtility.Multiply((1962948621), (-342473150))) ? 132 : 88);
						continue;
					case 164:
						characterUnlockRP = new CharacterUnlockRP();
						if (valueCase_ == (ValueOneofCase)(44))
						{
							num = 50;
							continue;
						}
						goto IL_1233;
					case 193:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(completeTxtBubble));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteTxtBubble = (Cfg.Commoncondition.CompleteTxtBubble)(completeTxtBubble);
						break;
					case 190:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(characterInTeam));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterInTeam = (Cfg.Commoncondition.CharacterInTeam)(characterInTeam);
						break;
					case 60:
						num = ((num2 <= (uint)(298)) ? 92 : 191);
						continue;
					case 124:
						characterRelationInRange = new CharacterRelationInRange();
						if (valueCase_ == (ValueOneofCase)28)
						{
							num = 75;
							continue;
						}
						goto IL_1bb7;
					case 34:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(isSameWithFree));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).IsSameWithFree = (Cfg.Commoncondition.IsSameWithFree)(isSameWithFree);
						break;
					case 125:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(teamChangeType));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeamChangeType = (Cfg.Commoncondition.TeamChangeType)(teamChangeType);
						break;
					case 49:
						((Cfg.Commoncondition.PressureValue)(pressureValue)).MergeFrom((Cfg.Commoncondition.PressureValue)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).PressureValue));
						goto IL_188c;
					case 171:
						if (num2 != (uint)(42))
						{
							goto IL_0f5e;
						}
						num = 95;
						continue;
					case 182:
						num = ((num2 == (uint)(338)) ? 56 : 168);
						continue;
					case 2:
						if (num2 != (uint)186)
						{
							goto IL_0f5e;
						}
						num = 105;
						continue;
					case 163:
						((Cfg.Commoncondition.BattleParticipation)(battleParticipation)).MergeFrom((Cfg.Commoncondition.BattleParticipation)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).BattleParticipation));
						goto IL_17d9;
					case 161:
						if (num2 != (uint)370)
						{
							goto IL_0f5e;
						}
						num = 117;
						continue;
					case 67:
						((Cfg.Commoncondition.IsHealTarget)(isHealTarget)).MergeFrom((Cfg.Commoncondition.IsHealTarget)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).IsHealTarget));
						goto IL_167d;
					case 112:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(uIClose));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).UIClose = (Cfg.Commoncondition.UIClose)(uIClose);
						break;
					case 74:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(scheduleWeatherBonus));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleWeatherBonus = (Cfg.Commoncondition.ScheduleWeatherBonus)(scheduleWeatherBonus);
						break;
					case 196:
						globalStoryField = new GlobalStoryField();
						if (valueCase_ == (ValueOneofCase)(0x663CB294 ^ 1715253903))
						{
							num = 165;
							continue;
						}
						goto IL_17a6;
					case 23:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cycleScheduleDay));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CycleScheduleDay = (Cfg.Commoncondition.CycleScheduleDay)(cycleScheduleDay);
						break;
					case 32:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(characterRelationInRange));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterRelationInRange = (Cfg.Commoncondition.CharacterRelationInRange)(characterRelationInRange);
						break;
					case 172:
						dayInitPoint = new DayInitPoint();
						if (valueCase_ == (ValueOneofCase)16)
						{
							num = 143;
							continue;
						}
						goto IL_1546;
					case 64:
						((Cfg.Commoncondition.HasStatusByBuffType)(hasStatusByBuffType)).MergeFrom((Cfg.Commoncondition.HasStatusByBuffType)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatusByBuffType));
						goto IL_1a1b;
					case 76:
						num = ((num2 > (uint)162) ? 89 : 46);
						continue;
					case 101:
						hasStatusByTag = new HasStatusByTag();
						if (valueCase_ == (ValueOneofCase)13)
						{
							num = 84;
							continue;
						}
						goto IL_219b;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(notInStage));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).NotInStage = (Cfg.Commoncondition.NotInStage)(notInStage);
						break;
					case 121:
						num = ((num2 == (uint)(210)) ? 59 : 111);
						continue;
					case 52:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(battleParticipation));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).BattleParticipation = (Cfg.Commoncondition.BattleParticipation)(battleParticipation);
						break;
					case 153:
						((Cfg.Commoncondition.ScheduleWeatherBonus)(scheduleWeatherBonus)).MergeFrom((Cfg.Commoncondition.ScheduleWeatherBonus)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleWeatherBonus));
						goto IL_07f3;
					case 107:
						battleParticipation = new BattleParticipation();
						if (valueCase_ == (ValueOneofCase)(10))
						{
							num = 163;
							continue;
						}
						goto IL_17d9;
					case 19:
						num = ((num2 != (uint)34) ? 171 : 133);
						continue;
					case 12:
						scheduleParticipation = new ScheduleParticipation();
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 72;
							continue;
						}
						goto IL_1286;
					case 187:
						if (num2 == (uint)90)
						{
							num = 22;
							continue;
						}
						goto IL_0f5e;
					case 115:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(completeStoryIDInScript));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteStoryIDInScript = (Cfg.Commoncondition.CompleteStoryIDInScript)(completeStoryIDInScript);
						break;
					case 61:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(leaderRelationChanged));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).LeaderRelationChanged = (Cfg.Commoncondition.LeaderRelationChanged)(leaderRelationChanged);
						break;
					case 104:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(scheduleDayCnt));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleDayCnt = (Cfg.Commoncondition.ScheduleDayCnt)(scheduleDayCnt);
						break;
					case 156:
						((Cfg.Commoncondition.TeammateRelationChanged)(teammateRelationChanged)).MergeFrom((Cfg.Commoncondition.TeammateRelationChanged)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeammateRelationChanged));
						goto IL_1f12;
					case 159:
						((Cfg.Commoncondition.UIClose)(uIClose)).MergeFrom((Cfg.Commoncondition.UIClose)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).UIClose));
						goto IL_0dfd;
					case 87:
						completeTxtBubble = new CompleteTxtBubble();
						if (valueCase_ == (ValueOneofCase)38)
						{
							num = 38;
							continue;
						}
						goto IL_1fa4;
					case 160:
						num = ((num2 != (uint)(122)) ? 98 : 114);
						continue;
					case 31:
						((Cfg.Commoncondition.CharacterInTeam)(characterInTeam)).MergeFrom((Cfg.Commoncondition.CharacterInTeam)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterInTeam));
						goto IL_1ffc;
					case 194:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(scheduleFestivalBonus));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleFestivalBonus = (Cfg.Commoncondition.ScheduleFestivalBonus)(scheduleFestivalBonus);
						break;
					case 27:
						((Cfg.Commoncondition.ScheduleIDMatch)(scheduleIDMatch)).MergeFrom((Cfg.Commoncondition.ScheduleIDMatch)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleIDMatch));
						goto IL_17e5;
					case 123:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(targetDifficulty));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetDifficulty = (Cfg.Commoncondition.TargetDifficulty)(targetDifficulty);
						break;
					case 135:
						((Cfg.Commoncondition.CharacterDayArrange)(characterDayArrange)).MergeFrom((Cfg.Commoncondition.CharacterDayArrange)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterDayArrange));
						goto IL_218f;
					case 91:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(pressureValue));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).PressureValue = (Cfg.Commoncondition.PressureValue)(pressureValue);
						break;
					case 179:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(characterPressureHighest));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterPressureHighest = (Cfg.Commoncondition.CharacterPressureHighest)(characterPressureHighest);
						break;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(scheduleIDMatch));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleIDMatch = (Cfg.Commoncondition.ScheduleIDMatch)(scheduleIDMatch);
						break;
					case 80:
						isSameWithFree = new IsSameWithFree();
						if (valueCase_ == (ValueOneofCase)(25))
						{
							num = 106;
							continue;
						}
						goto IL_0821;
					case 129:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(completeBubbleLogic));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteBubbleLogic = (Cfg.Commoncondition.CompleteBubbleLogic)(completeBubbleLogic);
						break;
					case 152:
						((Cfg.Commoncondition.TargetIpId)(targetIpId)).MergeFrom((Cfg.Commoncondition.TargetIpId)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetIpId));
						goto IL_2234;
					case 82:
						hasStatusByBuffType = new HasStatusByBuffType();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2121671537), (-2121671549)))
						{
							num = 64;
							continue;
						}
						goto IL_1a1b;
					case 93:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(teammateRelationInRange));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeammateRelationInRange = (Cfg.Commoncondition.TeammateRelationInRange)(teammateRelationInRange);
						break;
					case 144:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(characterDayArrange));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterDayArrange = (Cfg.Commoncondition.CharacterDayArrange)(characterDayArrange);
						break;
					case 113:
						((Cfg.Commoncondition.ScheduleFestivalBonus)(scheduleFestivalBonus)).MergeFrom((Cfg.Commoncondition.ScheduleFestivalBonus)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleFestivalBonus));
						goto IL_0e25;
					case 168:
						if (num2 != (uint)(346))
						{
							goto IL_0f5e;
						}
						num = 7;
						continue;
					case 79:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(hasStatus));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatus = (Cfg.Commoncondition.HasStatus)(hasStatus);
						break;
					case 118:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(completeLogicIDInScript));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteLogicIDInScript = (Cfg.Commoncondition.CompleteLogicIDInScript)(completeLogicIDInScript);
						break;
					case 103:
						num = ((num2 <= (uint)18) ? 197 : 136);
						continue;
					case 119:
						num = ((num2 != (uint)234) ? 44 : 25);
						continue;
					case 58:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(targetIpId));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetIpId = (Cfg.Commoncondition.TargetIpId)(targetIpId);
						break;
					case 128:
						((Cfg.Commoncondition.ScheduleDayCnt)(scheduleDayCnt)).MergeFrom((Cfg.Commoncondition.ScheduleDayCnt)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleDayCnt));
						goto IL_2166;
					case 198:
						if (num2 != (uint)ExprUtility.Multiply((-35779707), (369167466)))
						{
							goto IL_0f5e;
						}
						num = 90;
						continue;
					case 30:
						num = ((num2 == (uint)(258)) ? 134 : 9);
						continue;
					case 138:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(targetPosition));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetPosition = (Cfg.Commoncondition.TargetPosition)(targetPosition);
						break;
					case 72:
						((Cfg.Commoncondition.ScheduleParticipation)(scheduleParticipation)).MergeFrom((Cfg.Commoncondition.ScheduleParticipation)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleParticipation));
						goto IL_1286;
					case 149:
						((Cfg.Commoncondition.NotInStage)(notInStage)).MergeFrom((Cfg.Commoncondition.NotInStage)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).NotInStage));
						goto IL_1da6;
					case 189:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(characterRelationInRangeByShowPos));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterRelationInRangeByShowPos = (Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(characterRelationInRangeByShowPos);
						break;
					case 42:
						if (num2 == (uint)162)
						{
							num = 36;
							continue;
						}
						goto IL_0f5e;
					case 62:
						num = ((num2 > (uint)66) ? 81 : 185);
						continue;
					case 78:
						((Cfg.Commoncondition.TargetPosition)(targetPosition)).MergeFrom((Cfg.Commoncondition.TargetPosition)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetPosition));
						goto IL_1f2a;
					case 169:
						characterPressureHighest = new CharacterPressureHighest();
						if (valueCase_ == (ValueOneofCase)(41))
						{
							num = 63;
							continue;
						}
						goto IL_2183;
					case 145:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(globalStoryField));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).GlobalStoryField = (Cfg.Commoncondition.GlobalStoryField)(globalStoryField);
						break;
					case 57:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(dungeonBattleResult));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DungeonBattleResult = (Cfg.Commoncondition.DungeonBattleResult)(dungeonBattleResult);
						break;
					case 114:
						completeLogicIDInScript = new CompleteLogicIDInScript();
						if (valueCase_ == (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
						{
							num = 176;
							continue;
						}
						goto IL_1208;
					case 15:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(isHealTarget));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).IsHealTarget = (Cfg.Commoncondition.IsHealTarget)(isHealTarget);
						break;
					case 65:
						assistEffectExist = new AssistEffectExist();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((878968331), (-878968291)))
						{
							num = 69;
							continue;
						}
						goto IL_1420;
					case 140:
						((Cfg.Commoncondition.LeaderRelationInRange)(leaderRelationInRange)).MergeFrom((Cfg.Commoncondition.LeaderRelationInRange)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).LeaderRelationInRange));
						goto IL_1642;
					case 54:
						num = ((num2 != (uint)ExprUtility.Xor((-481641651), (-481641513))) ? 42 : 155);
						continue;
					case 94:
						num = ((num2 > (uint)202) ? 121 : 29);
						continue;
					case 162:
						((Cfg.Commoncondition.TargetScript)(targetScript)).MergeFrom((Cfg.Commoncondition.TargetScript)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetScript));
						goto IL_2117;
					case 177:
						num = ((num2 == (uint)ExprUtility.Xor((-1048678979), (-1048679209))) ? 157 : 161);
						continue;
					case 77:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(characterHasStatus));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterHasStatus = (Cfg.Commoncondition.CharacterHasStatus)(characterHasStatus);
						break;
					case 70:
						num = ((num2 > (uint)ExprUtility.Add((460106741), (-460106515))) ? 73 : 94);
						continue;
					case 84:
						((Cfg.Commoncondition.HasStatusByTag)(hasStatusByTag)).MergeFrom((Cfg.Commoncondition.HasStatusByTag)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatusByTag));
						goto IL_219b;
					case 45:
						num = ((num2 > (uint)90) ? 139 : 175);
						continue;
					case 63:
						((Cfg.Commoncondition.CharacterPressureHighest)(characterPressureHighest)).MergeFrom((Cfg.Commoncondition.CharacterPressureHighest)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterPressureHighest));
						goto IL_2183;
					case 131:
						if (num2 != (uint)250)
						{
							goto IL_0f5e;
						}
						num = 151;
						continue;
					case 92:
						num = ((num2 != (uint)282) ? 181 : 37);
						continue;
					case 146:
						if (num2 == (uint)ExprUtility.Xor((-1605769131), (-1605768937)))
						{
							num = 65;
							continue;
						}
						goto IL_0f5e;
					case 43:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(hasStatusByTag));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatusByTag = (Cfg.Commoncondition.HasStatusByTag)(hasStatusByTag);
						break;
					case 175:
						num = ((num2 <= (uint)(42)) ? 103 : 62);
						continue;
					case 10:
						((Cfg.Commoncondition.SameScheduleAsSrc)(sameScheduleAsSrc)).MergeFrom((Cfg.Commoncondition.SameScheduleAsSrc)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).SameScheduleAsSrc));
						goto IL_11fc;
					case 29:
						num = ((num2 != (uint)(194)) ? 83 : 183);
						continue;
					case 173:
						if (num2 == (uint)18)
						{
							num = 12;
							continue;
						}
						goto IL_0f5e;
					case 151:
						characterHasStatus = new CharacterHasStatus();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-883016648), (883016679)))
						{
							num = 148;
							continue;
						}
						goto IL_144c;
					case 136:
						num = ((num2 != (uint)(26)) ? 19 : 21);
						continue;
					case 25:
						characterRelationInRangeByShowPos = new CharacterRelationInRangeByShowPos();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((886044102), (886044123)))
						{
							num = 14;
							continue;
						}
						goto IL_1b89;
					case 3:
						((Cfg.Commoncondition.DungeonBattleResult)(dungeonBattleResult)).MergeFrom((Cfg.Commoncondition.DungeonBattleResult)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).DungeonBattleResult));
						goto IL_11c5;
					case 1:
						num = ((num2 == (uint)ExprUtility.Add((-1325544667), (1325544845))) ? 4 : 2);
						continue;
					case 26:
						if (num2 == (uint)66)
						{
							num = 47;
							continue;
						}
						goto IL_0f5e;
					case 96:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionBattleLastBattleResult));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ConditionBattleLastBattleResult = (Cfg.Commoncondition.ConditionBattleLastBattleResult)(conditionBattleLastBattleResult);
						break;
					case 89:
						num = ((num2 != (uint)170) ? 1 : 16);
						continue;
					case 98:
						num = ((num2 == (uint)ExprUtility.Multiply((-846042475), (-2037088262))) ? 172 : 192);
						continue;
					case 0:
						completeStoryIDInScript = new CompleteStoryIDInScript();
						if (valueCase_ == (ValueOneofCase)37)
						{
							num = 184;
							continue;
						}
						goto IL_1a67;
					case 20:
						((Cfg.Commoncondition.TeamChangeType)(teamChangeType)).MergeFrom((Cfg.Commoncondition.TeamChangeType)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeamChangeType));
						goto IL_07bc;
					case 4:
						scheduleWeatherBonus = new ScheduleWeatherBonus();
						if (valueCase_ == (ValueOneofCase)(22))
						{
							num = 153;
							continue;
						}
						goto IL_07f3;
					case 166:
						teamChangeType = new TeamChangeType();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((1343776737), (-1343776723)))
						{
							num = 20;
							continue;
						}
						goto IL_07bc;
					case 21:
						scheduleDayCnt = new ScheduleDayCnt();
						if (valueCase_ == (ValueOneofCase)3)
						{
							num = 128;
							continue;
						}
						goto IL_2166;
					case 13:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(leaderRelationInRange));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).LeaderRelationInRange = (Cfg.Commoncondition.LeaderRelationInRange)(leaderRelationInRange);
						break;
					case 44:
						num = ((num2 != (uint)(242)) ? 131 : 110);
						continue;
					case 59:
						pressureValue = new PressureValue();
						if (valueCase_ == (ValueOneofCase)(26))
						{
							num = 49;
							continue;
						}
						goto IL_188c;
					case 185:
						num = ((num2 == (uint)ExprUtility.Multiply((204414885), (71198922))) ? 158 : 188);
						continue;
					case 14:
						((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(characterRelationInRangeByShowPos)).MergeFrom((Cfg.Commoncondition.CharacterRelationInRangeByShowPos)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterRelationInRangeByShowPos));
						goto IL_1b89;
					case 40:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(relationTogether));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).RelationTogether = (Cfg.Commoncondition.RelationTogether)(relationTogether);
						break;
					case 39:
						((Cfg.Commoncondition.CompleteBubbleLogic)(completeBubbleLogic)).MergeFrom((Cfg.Commoncondition.CompleteBubbleLogic)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteBubbleLogic));
						goto IL_09f1;
					case 95:
						teammateRelationChanged = new TeammateRelationChanged();
						if (valueCase_ == (ValueOneofCase)5)
						{
							num = 156;
							continue;
						}
						goto IL_1f12;
					case 110:
						completeBubbleLogic = new CompleteBubbleLogic();
						if (valueCase_ == (ValueOneofCase)(0x23965891 ^ 597055631))
						{
							num = 39;
							continue;
						}
						goto IL_09f1;
					case 24:
						((Cfg.Commoncondition.RelationTogether)(relationTogether)).MergeFrom((Cfg.Commoncondition.RelationTogether)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).RelationTogether));
						goto IL_04fa;
					case 97:
						num = ((num2 == (uint)106) ? 101 : 127);
						continue;
					case 120:
						num = ((num2 == (uint)314) ? 186 : 146);
						continue;
					case 192:
						if (num2 != (uint)(0x17CF41DD ^ 399458647))
						{
							goto IL_0f5e;
						}
						num = 109;
						continue;
					case 109:
						dayShopSpend = new DayShopSpend();
						if (valueCase_ == (ValueOneofCase)17)
						{
							num = 170;
							continue;
						}
						goto IL_04c1;
					case 85:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(pressureInRange));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).PressureInRange = (Cfg.Commoncondition.PressureInRange)(pressureInRange);
						break;
					case 73:
						num = ((num2 <= (uint)250) ? 119 : 30);
						continue;
					case 66:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(characterArrange));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterArrange = (Cfg.Commoncondition.CharacterArrange)(characterArrange);
						break;
					case 55:
						if (num2 == (uint)(226))
						{
							num = 124;
							continue;
						}
						goto IL_0f5e;
					case 100:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 68:
						teammateRelationInRange = new TeammateRelationInRange();
						if (valueCase_ == (ValueOneofCase)7)
						{
							num = 71;
							continue;
						}
						goto IL_10ed;
					case 142:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(scheduleParticipation));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ScheduleParticipation = (Cfg.Commoncondition.ScheduleParticipation)(scheduleParticipation);
						break;
					case 88:
						num = ((num2 != (uint)354) ? 177 : 164);
						continue;
					case 180:
						num = ((num2 > (uint)(114)) ? 160 : 154);
						continue;
					case 150:
						((Cfg.Commoncondition.ConditionBattleLastBattleResult)(conditionBattleLastBattleResult)).MergeFrom((Cfg.Commoncondition.ConditionBattleLastBattleResult)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).ConditionBattleLastBattleResult));
						goto IL_1ad2;
					case 155:
						targetScript = new TargetScript();
						if (valueCase_ == (ValueOneofCase)(19))
						{
							num = 162;
							continue;
						}
						goto IL_2117;
					case 16:
						scheduleIDMatch = new ScheduleIDMatch();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-225272162), (225272183)))
						{
							num = 27;
							continue;
						}
						goto IL_17e5;
					case 116:
						dungeonBattleResult = new DungeonBattleResult();
						if (valueCase_ == (ValueOneofCase)(33))
						{
							num = 3;
							continue;
						}
						goto IL_11c5;
					case 86:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(sameScheduleAsSrc));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).SameScheduleAsSrc = (Cfg.Commoncondition.SameScheduleAsSrc)(sameScheduleAsSrc);
						break;
					case 102:
						((Cfg.Commoncondition.CharacterArrange)(characterArrange)).MergeFrom((Cfg.Commoncondition.CharacterArrange)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterArrange));
						goto IL_1905;
					case 81:
						num = ((num2 == (uint)ExprUtility.Xor((568831901), (568831959))) ? 147 : 33);
						continue;
					case 7:
						characterDayArrange = new CharacterDayArrange();
						if (valueCase_ == (ValueOneofCase)(43))
						{
							num = 135;
							continue;
						}
						goto IL_218f;
					case 75:
						((Cfg.Commoncondition.CharacterRelationInRange)(characterRelationInRange)).MergeFrom((Cfg.Commoncondition.CharacterRelationInRange)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterRelationInRange));
						goto IL_1bb7;
					case 18:
						num = ((num2 > (uint)ExprUtility.Multiply((-35779707), (369167466))) ? 35 : 70);
						continue;
					case 127:
						if (num2 == (uint)ExprUtility.Add((1108619749), (-1108619635)))
						{
							num = 166;
							continue;
						}
						goto IL_0f5e;
					case 195:
						((Cfg.Commoncondition.HasStatus)(hasStatus)).MergeFrom((Cfg.Commoncondition.HasStatus)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatus));
						goto IL_21c2;
					default:
						num = ((num2 > (uint)186) ? 18 : 45);
						continue;
					case 9:
						num = ((num2 != (uint)266) ? 198 : 116);
						continue;
					case 51:
						((Cfg.Commoncondition.CycleScheduleDay)(cycleScheduleDay)).MergeFrom((Cfg.Commoncondition.CycleScheduleDay)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CycleScheduleDay));
						goto IL_0c26;
					case 106:
						((Cfg.Commoncondition.IsSameWithFree)(isSameWithFree)).MergeFrom((Cfg.Commoncondition.IsSameWithFree)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).IsSameWithFree));
						goto IL_0821;
					case 48:
						((Cfg.Commoncondition.BattleCharacterAppear)(battleCharacterAppear)).MergeFrom((Cfg.Commoncondition.BattleCharacterAppear)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).BattleCharacterAppear));
						goto IL_1032;
					case 139:
						num = ((num2 > (uint)(0x17CF41DD ^ 399458647)) ? 76 : 180);
						continue;
					case 33:
						num = ((num2 == (uint)82) ? 107 : 187);
						continue;
					case 178:
						((Cfg.Commoncondition.TargetDifficulty)(targetDifficulty)).MergeFrom((Cfg.Commoncondition.TargetDifficulty)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetDifficulty));
						goto IL_04ee;
					case 165:
						((Cfg.Commoncondition.GlobalStoryField)(globalStoryField)).MergeFrom((Cfg.Commoncondition.GlobalStoryField)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).GlobalStoryField));
						goto IL_17a6;
					case 200:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(characterUnlockRP));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterUnlockRP = (Cfg.Commoncondition.CharacterUnlockRP)(characterUnlockRP);
						break;
					case 134:
						characterInTeam = new CharacterInTeam();
						if (valueCase_ == (ValueOneofCase)32)
						{
							num = 31;
							continue;
						}
						goto IL_1ffc;
					case 11:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(targetScript));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TargetScript = (Cfg.Commoncondition.TargetScript)(targetScript);
						break;
					case 126:
						if (num2 != (uint)(298))
						{
							goto IL_0f5e;
						}
						num = 0;
						continue;
					case 184:
						((Cfg.Commoncondition.CompleteStoryIDInScript)(completeStoryIDInScript)).MergeFrom((Cfg.Commoncondition.CompleteStoryIDInScript)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteStoryIDInScript));
						goto IL_1a67;
					case 176:
						((Cfg.Commoncondition.CompleteLogicIDInScript)(completeLogicIDInScript)).MergeFrom((Cfg.Commoncondition.CompleteLogicIDInScript)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteLogicIDInScript));
						goto IL_1208;
					case 147:
						relationTogether = new RelationTogether();
						if (valueCase_ == (ValueOneofCase)9)
						{
							num = 24;
							continue;
						}
						goto IL_04fa;
					case 186:
						cycleScheduleDay = new CycleScheduleDay();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((211491680), (-211491641)))
						{
							num = 51;
							continue;
						}
						goto IL_0c26;
					case 154:
						num = ((num2 != (uint)98) ? 97 : 82);
						continue;
					case 71:
						((Cfg.Commoncondition.TeammateRelationInRange)(teammateRelationInRange)).MergeFrom((Cfg.Commoncondition.TeammateRelationInRange)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).TeammateRelationInRange));
						goto IL_10ed;
					case 157:
						conditionBattleLastBattleResult = new ConditionBattleLastBattleResult();
						if (valueCase_ == (ValueOneofCase)(45))
						{
							num = 150;
							continue;
						}
						goto IL_1ad2;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(hasStatusByBuffType));
						((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).HasStatusByBuffType = (Cfg.Commoncondition.HasStatusByBuffType)(hasStatusByBuffType);
						break;
					case 22:
						hasStatus = new HasStatus();
						if (valueCase_ == (ValueOneofCase)(11))
						{
							num = 195;
							continue;
						}
						goto IL_21c2;
					case 38:
						((Cfg.Commoncondition.CompleteTxtBubble)(completeTxtBubble)).MergeFrom((Cfg.Commoncondition.CompleteTxtBubble)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CompleteTxtBubble));
						goto IL_1fa4;
					case 183:
						isHealTarget = new IsHealTarget();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							num = 67;
							continue;
						}
						goto IL_167d;
					case 174:
						((Cfg.Commoncondition.PressureInRange)(pressureInRange)).MergeFrom((Cfg.Commoncondition.PressureInRange)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).PressureInRange));
						goto IL_116f;
					case 50:
						((Cfg.Commoncondition.CharacterUnlockRP)(characterUnlockRP)).MergeFrom((Cfg.Commoncondition.CharacterUnlockRP)(((Cfg.Commoncondition.CultivationStatusConditionBase)(this)).CharacterUnlockRP));
						goto IL_1233;
					case 197:
						num = ((num2 != (uint)(10)) ? 173 : 99);
						continue;
					case 105:
						scheduleFestivalBonus = new ScheduleFestivalBonus();
						if (valueCase_ == (ValueOneofCase)23)
						{
							num = 113;
							continue;
						}
						goto IL_0e25;
					case 133:
						sameScheduleAsSrc = new SameScheduleAsSrc();
						if (valueCase_ == (ValueOneofCase)(4))
						{
							num = 10;
							continue;
						}
						goto IL_11fc;
					case 132:
						num = ((num2 == (uint)330) ? 169 : 182);
						continue;
					case 122:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 53;
								continue;
							}
							return;
						}
						IL_218f:
						num = 144;
						continue;
						IL_17e5:
						num = 8;
						continue;
						IL_1ffc:
						num = 190;
						continue;
						IL_1420:
						num = 108;
						continue;
						IL_1fa4:
						num = 193;
						continue;
						IL_1f12:
						num = 17;
						continue;
						IL_0c26:
						num = 23;
						continue;
						IL_21c2:
						num = 79;
						continue;
						IL_2234:
						num = 58;
						continue;
						IL_1286:
						num = 142;
						continue;
						IL_1ad2:
						num = 96;
						continue;
						IL_07f3:
						num = 74;
						continue;
						IL_10ed:
						num = 93;
						continue;
						IL_1da6:
						num = 5;
						continue;
						IL_219b:
						num = 43;
						continue;
						IL_0dfd:
						num = 112;
						continue;
						IL_04fa:
						num = 40;
						continue;
						IL_1a1b:
						num = 6;
						continue;
						IL_09f1:
						num = 129;
						continue;
						IL_1a0f:
						num = 61;
						continue;
						IL_17a6:
						num = 145;
						continue;
						IL_07bc:
						num = 125;
						continue;
						IL_1a67:
						num = 115;
						continue;
						IL_167d:
						num = 15;
						continue;
						IL_17d9:
						num = 52;
						continue;
						IL_1546:
						num = 28;
						continue;
						IL_11c5:
						num = 57;
						continue;
						IL_1b89:
						num = 189;
						continue;
						IL_1032:
						num = 41;
						continue;
						IL_188c:
						num = 91;
						continue;
						IL_11fc:
						num = 86;
						continue;
						IL_1bb7:
						num = 32;
						continue;
						IL_04c1:
						num = 199;
						continue;
						IL_2117:
						num = 11;
						continue;
						IL_1233:
						num = 200;
						continue;
						IL_1905:
						num = 66;
						continue;
						IL_116f:
						num = 85;
						continue;
						IL_1208:
						num = 118;
						continue;
						IL_1f2a:
						num = 138;
						continue;
						IL_2183:
						num = 179;
						continue;
						IL_04ee:
						num = 123;
						continue;
						IL_2166:
						num = 104;
						continue;
						IL_0f5e:
						num = 100;
						continue;
						IL_1642:
						num = 13;
						continue;
						IL_144c:
						num = 77;
						continue;
						IL_0e25:
						num = 194;
						continue;
						IL_0821:
						num = 34;
						continue;
					}
					break;
				}
			}
		}
	}
}
