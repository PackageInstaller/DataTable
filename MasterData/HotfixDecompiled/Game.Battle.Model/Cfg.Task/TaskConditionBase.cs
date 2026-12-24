namespace Cfg.Task
{
	public sealed class TaskConditionBase : IMessage<TaskConditionBase>, IMessage, IEquatable<TaskConditionBase>, IDeepCloneable<TaskConditionBase>, IBufferMessage
	{
		public enum ValueOneofCase
		{
			None = 0,
			TaskConditionBattleRebornCharacterCnt = 42,
			TaskConditionGloryMemory = 57,
			TaskConditionGetVtuberFavorCnt = 14,
			TaskConditionScriptRefreshShopCnt = 10,
			TaskConditionBattleOnlyOneOnFieldCharacter = 44,
			TaskConditionCultivateTwoCharacterRelationLevel = 34,
			TaskConditionGloryMemoryBattleContinueWinCnt = 54,
			TaskConditionGloryMemoryTower = 52,
			TaskConditionStoryUnlockAchievement = 21,
			TaskConditionBattleUseUltimateSkillCnt = 31,
			TaskConditionUnlockVtuberCnt = 3,
			TaskConditionInheritCultivateCard = 11,
			TaskConditionBattleVtypeUltimateSkillCnt = 45,
			TaskConditionTotalPvpArenaCharactorWinCnt = 19,
			TaskConditionDefeatStreamer = 47,
			TaskConditionBattleStalementAmount = 39,
			TaskConditionGetStoryInquiryClue = 22,
			TaskConditionCultivateActivateFrequency = 28,
			TaskConditionCultivatePointCnt = 27,
			TaskConditionClientActionPlayStory = 49,
			TaskConditionCollectPlot = 48,
			TaskConditionCultivateFirstOverPressure = 29,
			TaskConditionCultivateActivateSpecialFrequency = 30,
			TaskConditionGetVtuberCaptainMemoryCardCnt = 15,
			TaskConditionCultivateResultLevel = 8,
			TaskConditionBattleSubKeyEnoughValue = 41,
			TaskConditionBattleOnFieldCharacterCnt = 38,
			TaskConditionUpgradeAssistCardStar = 26,
			TaskConditionDungeonWinCnt = 6,
			TaskConditionCultivateBuyCardCnt = 16,
			TaskConditionBattleVtypeDungeonCnt = 46,
			TaskConditionUpgradeAssistCardLevel = 25,
			TaskConditionUnlockVtuberAndStar = 2,
			TaskConditionStartCultivateScript = 12,
			TaskConditionTotalPvpArenaWinCnt = 18,
			TaskConditionBattleOneRoundDodgeCnt = 35,
			TaskConditionFinishScriptResultIDs = 51,
			TaskConditionBattleOneHitDamageCnt = 36,
			TaskConditionCultivateLoseRecoverCnt = 20,
			TaskConditionGloryMemoryBattleTotalWinCnt = 53,
			TaskConditionDungeonResultCnt = 7,
			TaskConditionBattleTeamDamageTaken = 37,
			TaskConditionBattleUseTacticCardCnt = 32,
			TaskConditionBattleUsePauseCnt = 33,
			TaskConditionUnlockAssistCardCnt = 24,
			TaskConditionBattleSummonSurvivalCnt = 43,
			TaskConditionCompleteScriptCnt = 4,
			TaskConditionGetVtuberFavorLevel = 5,
			TaskConditionUnlockScriptID = 50,
			TaskConditionNone = 1,
			TaskConditionGetItemCnt = 9,
			TaskConditionGloryMemoryCircleStoryEnd = 56,
			TaskConditionBattleHealthAmount = 40,
			TaskConditionStartPvpArenaCnt = 17,
			TaskConditionGloryMemoryCircleStoryPass = 55,
			TaskConditionGetStoryInquiryTarget = 23,
			TaskConditionCultivateCardCollect = 13
		}

		private static readonly MessageParser<TaskConditionBase> _parser = new MessageParser<TaskConditionBase>(() => new TaskConditionBase());

		private UnknownFieldSet _unknownFields;

		public const int TaskConditionBattleRebornCharacterCntFieldNumber = 42;

		public const int TaskConditionGloryMemoryFieldNumber = 57;

		public const int TaskConditionGetVtuberFavorCntFieldNumber = 14;

		public const int TaskConditionScriptRefreshShopCntFieldNumber = 10;

		public const int TaskConditionBattleOnlyOneOnFieldCharacterFieldNumber = 44;

		public const int TaskConditionCultivateTwoCharacterRelationLevelFieldNumber = 34;

		public const int TaskConditionGloryMemoryBattleContinueWinCntFieldNumber = 54;

		public const int TaskConditionGloryMemoryTowerFieldNumber = 52;

		public const int TaskConditionStoryUnlockAchievementFieldNumber = 21;

		public const int TaskConditionBattleUseUltimateSkillCntFieldNumber = 31;

		public const int TaskConditionUnlockVtuberCntFieldNumber = 3;

		public const int TaskConditionInheritCultivateCardFieldNumber = 11;

		public const int TaskConditionBattleVtypeUltimateSkillCntFieldNumber = 45;

		public const int TaskConditionTotalPvpArenaCharactorWinCntFieldNumber = 19;

		public const int TaskConditionDefeatStreamerFieldNumber = 47;

		public const int TaskConditionBattleStalementAmountFieldNumber = 39;

		public const int TaskConditionGetStoryInquiryClueFieldNumber = 22;

		public const int TaskConditionCultivateActivateFrequencyFieldNumber = 28;

		public const int TaskConditionCultivatePointCntFieldNumber = 27;

		public const int TaskConditionClientActionPlayStoryFieldNumber = 49;

		public const int TaskConditionCollectPlotFieldNumber = 48;

		public const int TaskConditionCultivateFirstOverPressureFieldNumber = 29;

		public const int TaskConditionCultivateActivateSpecialFrequencyFieldNumber = 30;

		public const int TaskConditionGetVtuberCaptainMemoryCardCntFieldNumber = 15;

		public const int TaskConditionCultivateResultLevelFieldNumber = 8;

		public const int TaskConditionBattleSubKeyEnoughValueFieldNumber = 41;

		public const int TaskConditionBattleOnFieldCharacterCntFieldNumber = 38;

		public const int TaskConditionUpgradeAssistCardStarFieldNumber = 26;

		public const int TaskConditionDungeonWinCntFieldNumber = 6;

		public const int TaskConditionCultivateBuyCardCntFieldNumber = 16;

		public const int TaskConditionBattleVtypeDungeonCntFieldNumber = 46;

		public const int TaskConditionUpgradeAssistCardLevelFieldNumber = 25;

		public const int TaskConditionUnlockVtuberAndStarFieldNumber = 2;

		public const int TaskConditionStartCultivateScriptFieldNumber = 12;

		public const int TaskConditionTotalPvpArenaWinCntFieldNumber = 18;

		public const int TaskConditionBattleOneRoundDodgeCntFieldNumber = 35;

		public const int TaskConditionFinishScriptResultIDsFieldNumber = 51;

		public const int TaskConditionBattleOneHitDamageCntFieldNumber = 36;

		public const int TaskConditionCultivateLoseRecoverCntFieldNumber = 20;

		public const int TaskConditionGloryMemoryBattleTotalWinCntFieldNumber = 53;

		public const int TaskConditionDungeonResultCntFieldNumber = 7;

		public const int TaskConditionBattleTeamDamageTakenFieldNumber = 37;

		public const int TaskConditionBattleUseTacticCardCntFieldNumber = 32;

		public const int TaskConditionBattleUsePauseCntFieldNumber = 33;

		public const int TaskConditionUnlockAssistCardCntFieldNumber = 24;

		public const int TaskConditionBattleSummonSurvivalCntFieldNumber = 43;

		public const int TaskConditionCompleteScriptCntFieldNumber = 4;

		public const int TaskConditionGetVtuberFavorLevelFieldNumber = 5;

		public const int TaskConditionUnlockScriptIDFieldNumber = 50;

		public const int TaskConditionNoneFieldNumber = 1;

		public const int TaskConditionGetItemCntFieldNumber = 9;

		public const int TaskConditionGloryMemoryCircleStoryEndFieldNumber = 56;

		public const int TaskConditionBattleHealthAmountFieldNumber = 40;

		public const int TaskConditionStartPvpArenaCntFieldNumber = 17;

		public const int TaskConditionGloryMemoryCircleStoryPassFieldNumber = 55;

		public const int TaskConditionGetStoryInquiryTargetFieldNumber = 23;

		public const int TaskConditionCultivateCardCollectFieldNumber = 13;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskConditionBase> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskConditionBase.Descriptor;

		[DebuggerNonUserCode]
		public TaskCondition_BattleRebornCharacterCnt TaskConditionBattleRebornCharacterCnt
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
						return (TaskCondition_BattleRebornCharacterCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Add((-890109571), (890109613));
						goto IL_006a;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_006a;
					case 3:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 0;
					}
					else
					{
						taskConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemory TaskConditionGloryMemory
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
						return (TaskCondition_GloryMemory)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 57;
						goto IL_005b;
					case 0:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 2:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 3;
					}
					else
					{
						taskConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_GetVtuberFavorCnt TaskConditionGetVtuberFavorCnt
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
						return (TaskCondition_GetVtuberFavorCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						taskConditionBase2 = taskConditionBase3;
						num3 = 14;
						goto IL_0061;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 0;
					}
					else
					{
						taskConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_ScriptRefreshShopCnt TaskConditionScriptRefreshShopCnt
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
						return (TaskCondition_ScriptRefreshShopCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Add((-201418147), (201418157));
						goto IL_0073;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0073;
					case 3:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0073:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 0;
					}
					else
					{
						taskConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleOnlyOneOnFieldCharacter TaskConditionBattleOnlyOneOnFieldCharacter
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
						return (TaskCondition_BattleOnlyOneOnFieldCharacter)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = 44;
						goto IL_0061;
					case 0:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 2;
					}
					else
					{
						taskConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateTwoCharacterRelationLevel TaskConditionCultivateTwoCharacterRelationLevel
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
						return (TaskCondition_CultivateTwoCharacterRelationLevel)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = 34;
						goto IL_005b;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 2;
					}
					else
					{
						taskConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryBattleContinueWinCnt TaskConditionGloryMemoryBattleContinueWinCnt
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
						return (TaskCondition_GloryMemoryBattleContinueWinCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0073;
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Xor((-246486711), (-246486657));
						goto IL_0073;
					case 0:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0073:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 2;
					}
					else
					{
						taskConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryTower TaskConditionGloryMemoryTower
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
						return (TaskCondition_GloryMemoryTower)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = 52;
						goto IL_0061;
					case 0:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 2;
					}
					else
					{
						taskConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_StoryUnlockAchievement TaskConditionStoryUnlockAchievement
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
						return (TaskCondition_StoryUnlockAchievement)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 21;
						goto IL_0061;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 0:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 1;
					}
					else
					{
						taskConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleUseUltimateSkillCnt TaskConditionBattleUseUltimateSkillCnt
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((-883016648), (883016679)))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_BattleUseUltimateSkillCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = 31;
						goto IL_006a;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 1:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 2;
					}
					else
					{
						taskConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_UnlockVtuberCnt TaskConditionUnlockVtuberCnt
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
						return (TaskCondition_UnlockVtuberCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 3;
						goto IL_005b;
					case 0:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 1;
					}
					else
					{
						taskConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_InheritCultivateCard TaskConditionInheritCultivateCard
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
						return (TaskCondition_InheritCultivateCard)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = 11;
						goto IL_0061;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 1:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 2;
					}
					else
					{
						taskConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleVtypeUltimateSkillCnt TaskConditionBattleVtypeUltimateSkillCnt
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
						return (TaskCondition_BattleVtypeUltimateSkillCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 45;
						goto IL_0061;
					case 0:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 2:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 3;
					}
					else
					{
						taskConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_TotalPvpArenaCharactorWinCnt TaskConditionTotalPvpArenaCharactorWinCnt
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((-603827156), (603827175)))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_TotalPvpArenaCharactorWinCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0073;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Add((-603827156), (603827175));
						goto IL_0073;
					case 2:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0073:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 1;
					}
					else
					{
						taskConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_DefeatStreamer TaskConditionDefeatStreamer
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
						return (TaskCondition_DefeatStreamer)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 47;
						goto IL_005b;
					case 0:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 3;
					}
					else
					{
						taskConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleStalementAmount TaskConditionBattleStalementAmount
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(39))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_BattleStalementAmount)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = 39;
						goto IL_006a;
					case 0:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 3:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 2;
					}
					else
					{
						taskConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_GetStoryInquiryClue TaskConditionGetStoryInquiryClue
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
						return (TaskCondition_GetStoryInquiryClue)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 22;
						goto IL_0061;
					case 0:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 2:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 3;
					}
					else
					{
						taskConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateActivateFrequency TaskConditionCultivateActivateFrequency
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
						return (TaskCondition_CultivateActivateFrequency)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						taskConditionBase2 = taskConditionBase3;
						num3 = 28;
						goto IL_0064;
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 3:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 0;
					}
					else
					{
						taskConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivatePointCnt TaskConditionCultivatePointCnt
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((1715253908), (1715253903)))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_CultivatePointCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0x663CB294 ^ 1715253903;
						goto IL_0061;
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 0:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 3;
					}
					else
					{
						taskConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_ClientActionPlayStory TaskConditionClientActionPlayStory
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
						return (TaskCondition_ClientActionPlayStory)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 49;
						goto IL_0061;
					case 0:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 3;
					}
					else
					{
						taskConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CollectPlot TaskConditionCollectPlot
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
						return (TaskCondition_CollectPlot)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 2107430259 ^ 0x7D9CD543;
						goto IL_0061;
					case 2:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 3;
					}
					else
					{
						taskConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateFirstOverPressure TaskConditionCultivateFirstOverPressure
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
						return (TaskCondition_CultivateFirstOverPressure)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 29;
						goto IL_0061;
					case 0:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 1;
					}
					else
					{
						taskConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateActivateSpecialFrequency TaskConditionCultivateActivateSpecialFrequency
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
						return (TaskCondition_CultivateActivateSpecialFrequency)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Xor((597055633), (597055631));
						goto IL_006a;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_006a;
					case 0:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 3;
					}
					else
					{
						taskConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_GetVtuberCaptainMemoryCardCnt TaskConditionGetVtuberCaptainMemoryCardCnt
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
						return (TaskCondition_GetVtuberCaptainMemoryCardCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0x7FE0CA88 ^ 2145438343;
						goto IL_0061;
					case 0:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 2;
					}
					else
					{
						taskConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateResultLevel TaskConditionCultivateResultLevel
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
						return (TaskCondition_CultivateResultLevel)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = 8;
						goto IL_0064;
					case 1:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 2;
					}
					else
					{
						taskConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleSubKeyEnoughValue TaskConditionBattleSubKeyEnoughValue
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((589979090), (-589979049)))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_BattleSubKeyEnoughValue)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0073;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Add((589979090), (-589979049));
						goto IL_0073;
					case 0:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0073:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 1;
					}
					else
					{
						taskConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleOnFieldCharacterCnt TaskConditionBattleOnFieldCharacterCnt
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
						return (TaskCondition_BattleOnFieldCharacterCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = 38;
						goto IL_0064;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 1:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 2;
					}
					else
					{
						taskConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_UpgradeAssistCardStar TaskConditionUpgradeAssistCardStar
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
						return (TaskCondition_UpgradeAssistCardStar)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0073;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Add((2138361805), (-2138361779));
						goto IL_0073;
					case 2:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0073:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 3;
					}
					else
					{
						taskConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_DungeonWinCnt TaskConditionDungeonWinCnt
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
						return (TaskCondition_DungeonWinCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 6;
						goto IL_005b;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 2:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 1;
					}
					else
					{
						taskConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateBuyCardCnt TaskConditionCultivateBuyCardCnt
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
						return (TaskCondition_CultivateBuyCardCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						taskConditionBase2 = taskConditionBase3;
						num3 = 16;
						goto IL_005b;
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 0;
					}
					else
					{
						taskConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleVtypeDungeonCnt TaskConditionBattleVtypeDungeonCnt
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
						return (TaskCondition_BattleVtypeDungeonCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 46;
						goto IL_0061;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 2:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 1;
					}
					else
					{
						taskConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_UpgradeAssistCardLevel TaskConditionUpgradeAssistCardLevel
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
						return (TaskCondition_UpgradeAssistCardLevel)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 25;
						goto IL_0061;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 0:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 1;
					}
					else
					{
						taskConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_UnlockVtuberAndStar TaskConditionUnlockVtuberAndStar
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
						return (TaskCondition_UnlockVtuberAndStar)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 2;
						goto IL_005b;
					case 2:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 3;
					}
					else
					{
						taskConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_StartCultivateScript TaskConditionStartCultivateScript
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
						return (TaskCondition_StartCultivateScript)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Xor((-2121671537), (-2121671549));
						goto IL_0073;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0073;
					case 0:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0073:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 1;
					}
					else
					{
						taskConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_TotalPvpArenaWinCnt TaskConditionTotalPvpArenaWinCnt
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
						return (TaskCondition_TotalPvpArenaWinCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = 18;
						goto IL_0064;
					case 1:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 2;
					}
					else
					{
						taskConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleOneRoundDodgeCnt TaskConditionBattleOneRoundDodgeCnt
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
						return (TaskCondition_BattleOneRoundDodgeCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 35;
						goto IL_006a;
					case 0:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 3;
					}
					else
					{
						taskConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_FinishScriptResultIDs TaskConditionFinishScriptResultIDs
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
						return (TaskCondition_FinishScriptResultIDs)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						taskConditionBase2 = taskConditionBase3;
						num3 = 51;
						goto IL_005b;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 0;
					}
					else
					{
						taskConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleOneHitDamageCnt TaskConditionBattleOneHitDamageCnt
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
						return (TaskCondition_BattleOneHitDamageCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 36;
						goto IL_005b;
					case 0:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 1;
					}
					else
					{
						taskConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateLoseRecoverCnt TaskConditionCultivateLoseRecoverCnt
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
						return (TaskCondition_CultivateLoseRecoverCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_006a;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-875938825), (1760768908));
						goto IL_006a;
					case 2:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 1;
					}
					else
					{
						taskConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryBattleTotalWinCnt TaskConditionGloryMemoryBattleTotalWinCnt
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
						return (TaskCondition_GloryMemoryBattleTotalWinCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = 53;
						goto IL_0061;
					case 0:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 2;
					}
					else
					{
						taskConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_DungeonResultCnt TaskConditionDungeonResultCnt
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
						return (TaskCondition_DungeonResultCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 7;
						goto IL_005b;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 0:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 1;
					}
					else
					{
						taskConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleTeamDamageTaken TaskConditionBattleTeamDamageTaken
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
						return (TaskCondition_BattleTeamDamageTaken)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = 37;
						goto IL_005b;
					case 0:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 2;
					}
					else
					{
						taskConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleUseTacticCardCnt TaskConditionBattleUseTacticCardCnt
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
						return (TaskCondition_BattleUseTacticCardCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = 32;
						goto IL_0064;
					case 1:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 2;
					}
					else
					{
						taskConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleUsePauseCnt TaskConditionBattleUsePauseCnt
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
						return (TaskCondition_BattleUsePauseCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Add((-1712765078), (1712765111));
						goto IL_006a;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_006a;
					case 0:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 3;
					}
					else
					{
						taskConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_UnlockAssistCardCnt TaskConditionUnlockAssistCardCnt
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
						return (TaskCondition_UnlockAssistCardCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = 24;
						goto IL_006a;
					case 0:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 2;
					}
					else
					{
						taskConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleSummonSurvivalCnt TaskConditionBattleSummonSurvivalCnt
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
						return (TaskCondition_BattleSummonSurvivalCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						taskConditionBase2 = taskConditionBase3;
						num3 = 43;
						goto IL_006a;
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 3:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 0;
					}
					else
					{
						taskConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CompleteScriptCnt TaskConditionCompleteScriptCnt
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_CompleteScriptCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0073;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Add((2018297415), (-2018297411));
						goto IL_0073;
					case 2:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0073:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 3;
					}
					else
					{
						taskConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_GetVtuberFavorLevel TaskConditionGetVtuberFavorLevel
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
						return (TaskCondition_GetVtuberFavorLevel)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 5;
						goto IL_005b;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 0:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 1;
					}
					else
					{
						taskConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_UnlockScriptID TaskConditionUnlockScriptID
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
						return (TaskCondition_UnlockScriptID)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = 50;
						goto IL_0061;
					case 0:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 2;
					}
					else
					{
						taskConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_None TaskConditionNone
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_None)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 1;
						goto IL_0061;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 0:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 3;
					}
					else
					{
						taskConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_GetItemCnt TaskConditionGetItemCnt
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
						return (TaskCondition_GetItemCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 9;
						goto IL_0064;
					case 0:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 1;
					}
					else
					{
						taskConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryCircleStoryEnd TaskConditionGloryMemoryCircleStoryEnd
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
						return (TaskCondition_GloryMemoryCircleStoryEnd)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 56;
						goto IL_005b;
					case 0:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 1;
					}
					else
					{
						taskConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleHealthAmount TaskConditionBattleHealthAmount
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
						return (TaskCondition_BattleHealthAmount)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						taskConditionBase2 = taskConditionBase3;
						num3 = 40;
						goto IL_006a;
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 3:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 0;
					}
					else
					{
						taskConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_StartPvpArenaCnt TaskConditionStartPvpArenaCnt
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
						return (TaskCondition_StartPvpArenaCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = 17;
						goto IL_005b;
					case 0:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 2;
					}
					else
					{
						taskConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryCircleStoryPass TaskConditionGloryMemoryCircleStoryPass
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
						return (TaskCondition_GloryMemoryCircleStoryPass)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = 55;
						goto IL_005b;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 2;
					}
					else
					{
						taskConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_GetStoryInquiryTarget TaskConditionGetStoryInquiryTarget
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
						return (TaskCondition_GetStoryInquiryTarget)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 23;
						goto IL_0064;
					case 0:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 1;
					}
					else
					{
						taskConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateCardCollect TaskConditionCultivateCardCollect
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
						return (TaskCondition_CultivateCardCollect)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				TaskConditionBase taskConditionBase3 = default;
				TaskConditionBase taskConditionBase = default;
				int num2 = default;
				while (true)
				{
					TaskConditionBase taskConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = 13;
						goto IL_0064;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 1:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						taskConditionBase = taskConditionBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						taskConditionBase3 = this;
						num = 2;
					}
					else
					{
						taskConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public TaskConditionBase()
		{
		}

		[DebuggerNonUserCode]
		public TaskConditionBase(TaskConditionBase other)
		{
			int num = 13;
			while (true)
			{
				switch (num)
				{
				case 48:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryEnd = (Cfg.Task.TaskCondition_GloryMemoryCircleStoryEnd)(((Cfg.Task.TaskCondition_GloryMemoryCircleStoryEnd)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionGloryMemoryCircleStoryEnd)).Clone());
					goto IL_091d;
				case 8:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionCollectPlot = (Cfg.Task.TaskCondition_CollectPlot)(((Cfg.Task.TaskCondition_CollectPlot)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionCollectPlot)).Clone());
					goto IL_091d;
				case 16:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUseTacticCardCnt = (TaskCondition_BattleUseTacticCardCnt)(((TaskCondition_BattleUseTacticCardCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleUseTacticCardCnt)).Clone());
					goto IL_091d;
				case 46:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleSubKeyEnoughValue = (Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleSubKeyEnoughValue)).Clone());
					goto IL_091d;
				case 25:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionNone = (Cfg.Task.TaskCondition_None)(((Cfg.Task.TaskCondition_None)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionNone)).Clone());
					goto IL_091d;
				case 47:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionDungeonWinCnt = (Cfg.Task.TaskCondition_DungeonWinCnt)(((Cfg.Task.TaskCondition_DungeonWinCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionDungeonWinCnt)).Clone());
					goto IL_091d;
				case 22:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateLoseRecoverCnt = (Cfg.Task.TaskCondition_CultivateLoseRecoverCnt)(((Cfg.Task.TaskCondition_CultivateLoseRecoverCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivateLoseRecoverCnt)).Clone());
					goto IL_091d;
				case 49:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryPass = (Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionGloryMemoryCircleStoryPass)).Clone());
					goto IL_091d;
				case 15:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionScriptRefreshShopCnt = (Cfg.Task.TaskCondition_ScriptRefreshShopCnt)(((Cfg.Task.TaskCondition_ScriptRefreshShopCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionScriptRefreshShopCnt)).Clone());
					goto IL_091d;
				case 43:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionCompleteScriptCnt = (Cfg.Task.TaskCondition_CompleteScriptCnt)(((Cfg.Task.TaskCondition_CompleteScriptCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionCompleteScriptCnt)).Clone());
					goto IL_091d;
				case 28:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemory = (TaskCondition_GloryMemory)(((TaskCondition_GloryMemory)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionGloryMemory)).Clone());
					goto IL_091d;
				case 29:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionTotalPvpArenaCharactorWinCnt = (TaskCondition_TotalPvpArenaCharactorWinCnt)(((TaskCondition_TotalPvpArenaCharactorWinCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionTotalPvpArenaCharactorWinCnt)).Clone());
					goto IL_091d;
				default:
				{
					this..ctor();
					ValueOneofCase valueOneofCase = ((Cfg.Task.TaskConditionBase)(other)).ValueCase;
					switch (ExprUtility.Subtract(((int)valueOneofCase), (1)))
					{
					case 45:
						num = 41;
						goto end_IL_0007;
					case 51:
						num = 35;
						goto end_IL_0007;
					case 17:
						num = 23;
						goto end_IL_0007;
					case 50:
						num = 52;
						goto end_IL_0007;
					case 3:
						num = 43;
						goto end_IL_0007;
					case 16:
						num = 58;
						goto end_IL_0007;
					case 47:
						num = 8;
						goto end_IL_0007;
					case 42:
						num = 10;
						goto end_IL_0007;
					case 38:
						num = 24;
						goto end_IL_0007;
					case 11:
						num = 0;
						goto end_IL_0007;
					case 54:
						num = 49;
						goto end_IL_0007;
					case 13:
						num = 39;
						goto end_IL_0007;
					case 48:
						num = 9;
						goto end_IL_0007;
					case 52:
						num = 27;
						goto end_IL_0007;
					case 34:
						num = 5;
						goto end_IL_0007;
					case 23:
						num = 17;
						goto end_IL_0007;
					case 29:
						num = 31;
						goto end_IL_0007;
					case 5:
						num = 47;
						goto end_IL_0007;
					case 39:
						num = 40;
						goto end_IL_0007;
					case 10:
						num = 6;
						goto end_IL_0007;
					case 0:
						num = 25;
						goto end_IL_0007;
					case 9:
						num = 15;
						goto end_IL_0007;
					case 35:
						num = 54;
						goto end_IL_0007;
					case 12:
						num = 2;
						goto end_IL_0007;
					case 56:
						num = 28;
						goto end_IL_0007;
					case 44:
						num = 34;
						goto end_IL_0007;
					case 2:
						num = 53;
						goto end_IL_0007;
					case 37:
						num = 12;
						goto end_IL_0007;
					case 43:
						num = 37;
						goto end_IL_0007;
					case 18:
						num = 29;
						goto end_IL_0007;
					case 53:
						num = 51;
						goto end_IL_0007;
					case 19:
						num = 22;
						goto end_IL_0007;
					case 26:
						num = 21;
						goto end_IL_0007;
					case 14:
						num = 11;
						goto end_IL_0007;
					case 55:
						num = 48;
						goto end_IL_0007;
					case 22:
						num = 45;
						goto end_IL_0007;
					case 21:
						num = 32;
						goto end_IL_0007;
					case 36:
						num = 56;
						goto end_IL_0007;
					case 20:
						num = 20;
						goto end_IL_0007;
					case 41:
						num = 50;
						goto end_IL_0007;
					case 27:
						num = 38;
						goto end_IL_0007;
					case 33:
						num = 57;
						goto end_IL_0007;
					case 28:
						num = 36;
						goto end_IL_0007;
					case 4:
						num = 26;
						goto end_IL_0007;
					case 49:
						num = 42;
						goto end_IL_0007;
					case 8:
						num = 44;
						goto end_IL_0007;
					case 40:
						num = 46;
						goto end_IL_0007;
					case 25:
						num = 30;
						goto end_IL_0007;
					case 31:
						num = 16;
						goto end_IL_0007;
					case 24:
						num = 14;
						goto end_IL_0007;
					case 32:
						num = 33;
						goto end_IL_0007;
					case 30:
						num = 1;
						goto end_IL_0007;
					case 7:
						num = 18;
						goto end_IL_0007;
					case 15:
						num = 3;
						goto end_IL_0007;
					case 6:
						num = 7;
						goto end_IL_0007;
					case 46:
						num = 55;
						goto end_IL_0007;
					case 1:
						num = 4;
						goto end_IL_0007;
					}
					goto IL_091d;
				}
				case 36:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateFirstOverPressure = (Cfg.Task.TaskCondition_CultivateFirstOverPressure)(((Cfg.Task.TaskCondition_CultivateFirstOverPressure)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivateFirstOverPressure)).Clone());
					goto IL_091d;
				case 1:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUseUltimateSkillCnt = (Cfg.Task.TaskCondition_BattleUseUltimateSkillCnt)(((Cfg.Task.TaskCondition_BattleUseUltimateSkillCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleUseUltimateSkillCnt)).Clone());
					goto IL_091d;
				case 5:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOneRoundDodgeCnt = (Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleOneRoundDodgeCnt)).Clone());
					goto IL_091d;
				case 52:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionFinishScriptResultIDs = (Cfg.Task.TaskCondition_FinishScriptResultIDs)(((Cfg.Task.TaskCondition_FinishScriptResultIDs)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionFinishScriptResultIDs)).Clone());
					goto IL_091d;
				case 11:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberCaptainMemoryCardCnt = (Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionGetVtuberCaptainMemoryCardCnt)).Clone());
					goto IL_091d;
				case 40:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleHealthAmount = (Cfg.Task.TaskCondition_BattleHealthAmount)(((Cfg.Task.TaskCondition_BattleHealthAmount)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleHealthAmount)).Clone());
					goto IL_091d;
				case 4:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockVtuberAndStar = (Cfg.Task.TaskCondition_UnlockVtuberAndStar)(((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionUnlockVtuberAndStar)).Clone());
					goto IL_091d;
				case 32:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetStoryInquiryClue = (Cfg.Task.TaskCondition_GetStoryInquiryClue)(((Cfg.Task.TaskCondition_GetStoryInquiryClue)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionGetStoryInquiryClue)).Clone());
					goto IL_091d;
				case 55:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionDefeatStreamer = (Cfg.Task.TaskCondition_DefeatStreamer)(((Cfg.Task.TaskCondition_DefeatStreamer)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionDefeatStreamer)).Clone());
					goto IL_091d;
				case 23:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionTotalPvpArenaWinCnt = (Cfg.Task.TaskCondition_TotalPvpArenaWinCnt)(((Cfg.Task.TaskCondition_TotalPvpArenaWinCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionTotalPvpArenaWinCnt)).Clone());
					goto IL_091d;
				case 21:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivatePointCnt = (Cfg.Task.TaskCondition_CultivatePointCnt)(((Cfg.Task.TaskCondition_CultivatePointCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivatePointCnt)).Clone());
					goto IL_091d;
				case 58:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionStartPvpArenaCnt = (Cfg.Task.TaskCondition_StartPvpArenaCnt)(((Cfg.Task.TaskCondition_StartPvpArenaCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionStartPvpArenaCnt)).Clone());
					goto IL_091d;
				case 41:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleVtypeDungeonCnt = (Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleVtypeDungeonCnt)).Clone());
					goto IL_091d;
				case 20:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionStoryUnlockAchievement = (Cfg.Task.TaskCondition_StoryUnlockAchievement)(((Cfg.Task.TaskCondition_StoryUnlockAchievement)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionStoryUnlockAchievement)).Clone());
					goto IL_091d;
				case 24:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleStalementAmount = (Cfg.Task.TaskCondition_BattleStalementAmount)(((Cfg.Task.TaskCondition_BattleStalementAmount)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleStalementAmount)).Clone());
					goto IL_091d;
				case 33:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUsePauseCnt = (Cfg.Task.TaskCondition_BattleUsePauseCnt)(((Cfg.Task.TaskCondition_BattleUsePauseCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleUsePauseCnt)).Clone());
					goto IL_091d;
				case 57:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateTwoCharacterRelationLevel = (Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivateTwoCharacterRelationLevel)).Clone());
					goto IL_091d;
				case 37:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOnlyOneOnFieldCharacter = (Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleOnlyOneOnFieldCharacter)).Clone());
					goto IL_091d;
				case 42:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockScriptID = (Cfg.Task.TaskCondition_UnlockScriptID)(((Cfg.Task.TaskCondition_UnlockScriptID)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionUnlockScriptID)).Clone());
					goto IL_091d;
				case 2:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateCardCollect = (Cfg.Task.TaskCondition_CultivateCardCollect)(((Cfg.Task.TaskCondition_CultivateCardCollect)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivateCardCollect)).Clone());
					goto IL_091d;
				case 17:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockAssistCardCnt = (Cfg.Task.TaskCondition_UnlockAssistCardCnt)(((Cfg.Task.TaskCondition_UnlockAssistCardCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionUnlockAssistCardCnt)).Clone());
					goto IL_091d;
				case 9:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionClientActionPlayStory = (Cfg.Task.TaskCondition_ClientActionPlayStory)(((Cfg.Task.TaskCondition_ClientActionPlayStory)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionClientActionPlayStory)).Clone());
					goto IL_091d;
				case 26:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberFavorLevel = (Cfg.Task.TaskCondition_GetVtuberFavorLevel)(((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionGetVtuberFavorLevel)).Clone());
					goto IL_091d;
				case 27:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleTotalWinCnt = (Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionGloryMemoryBattleTotalWinCnt)).Clone());
					goto IL_091d;
				case 54:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOneHitDamageCnt = (Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleOneHitDamageCnt)).Clone());
					goto IL_091d;
				case 7:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionDungeonResultCnt = (Cfg.Task.TaskCondition_DungeonResultCnt)(((Cfg.Task.TaskCondition_DungeonResultCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionDungeonResultCnt)).Clone());
					goto IL_091d;
				case 30:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardStar = (Cfg.Task.TaskCondition_UpgradeAssistCardStar)(((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionUpgradeAssistCardStar)).Clone());
					goto IL_091d;
				case 39:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberFavorCnt = (Cfg.Task.TaskCondition_GetVtuberFavorCnt)(((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionGetVtuberFavorCnt)).Clone());
					goto IL_091d;
				case 14:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardLevel = (Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionUpgradeAssistCardLevel)).Clone());
					goto IL_091d;
				case 45:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetStoryInquiryTarget = (Cfg.Task.TaskCondition_GetStoryInquiryTarget)(((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionGetStoryInquiryTarget)).Clone());
					goto IL_091d;
				case 18:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateResultLevel = (Cfg.Task.TaskCondition_CultivateResultLevel)(((Cfg.Task.TaskCondition_CultivateResultLevel)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivateResultLevel)).Clone());
					goto IL_091d;
				case 31:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateActivateSpecialFrequency = (TaskCondition_CultivateActivateSpecialFrequency)(((TaskCondition_CultivateActivateSpecialFrequency)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivateActivateSpecialFrequency)).Clone());
					goto IL_091d;
				case 3:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateBuyCardCnt = (Cfg.Task.TaskCondition_CultivateBuyCardCnt)(((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivateBuyCardCnt)).Clone());
					goto IL_091d;
				case 0:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionStartCultivateScript = (Cfg.Task.TaskCondition_StartCultivateScript)(((Cfg.Task.TaskCondition_StartCultivateScript)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionStartCultivateScript)).Clone());
					goto IL_091d;
				case 53:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockVtuberCnt = (Cfg.Task.TaskCondition_UnlockVtuberCnt)(((Cfg.Task.TaskCondition_UnlockVtuberCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionUnlockVtuberCnt)).Clone());
					goto IL_091d;
				case 10:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleSummonSurvivalCnt = (Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleSummonSurvivalCnt)).Clone());
					goto IL_091d;
				case 12:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOnFieldCharacterCnt = (Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleOnFieldCharacterCnt)).Clone());
					goto IL_091d;
				case 56:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleTeamDamageTaken = (Cfg.Task.TaskCondition_BattleTeamDamageTaken)(((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleTeamDamageTaken)).Clone());
					goto IL_091d;
				case 44:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetItemCnt = (Cfg.Task.TaskCondition_GetItemCnt)(((Cfg.Task.TaskCondition_GetItemCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionGetItemCnt)).Clone());
					goto IL_091d;
				case 6:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionInheritCultivateCard = (Cfg.Task.TaskCondition_InheritCultivateCard)(((Cfg.Task.TaskCondition_InheritCultivateCard)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionInheritCultivateCard)).Clone());
					goto IL_091d;
				case 35:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryTower = (Cfg.Task.TaskCondition_GloryMemoryTower)(((Cfg.Task.TaskCondition_GloryMemoryTower)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionGloryMemoryTower)).Clone());
					goto IL_091d;
				case 38:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateActivateFrequency = (TaskCondition_CultivateActivateFrequency)(((TaskCondition_CultivateActivateFrequency)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivateActivateFrequency)).Clone());
					goto IL_091d;
				case 50:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleRebornCharacterCnt = (Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleRebornCharacterCnt)).Clone());
					goto IL_091d;
				case 34:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleVtypeUltimateSkillCnt = (Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleVtypeUltimateSkillCnt)).Clone());
					goto IL_091d;
				case 51:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleContinueWinCnt = (Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionGloryMemoryBattleContinueWinCnt)).Clone());
					goto IL_091d;
				case 19:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_091d:
					num = 19;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskConditionBase Clone()
		{
			return new TaskConditionBase(this);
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
			return ((Cfg.Task.TaskConditionBase)(this)).Equals((Cfg.Task.TaskConditionBase)(other as TaskConditionBase));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskConditionBase other)
		{
			int num = ((other == null) ? 2 : 83);
			while (true)
			{
				switch (num)
				{
				case 97:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateActivateFrequency, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivateActivateFrequency)) ? 14 : 6);
					break;
				case 52:
					return (byte)(0) != 0;
				case 98:
					return (byte)(0) != 0;
				case 107:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberFavorLevel, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionGetVtuberFavorLevel)) ? 85 : 17);
					break;
				case 43:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionInheritCultivateCard, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionInheritCultivateCard)) ? 32 : 29);
					break;
				case 4:
					return (byte)(0) != 0;
				case 90:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionDefeatStreamer, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionDefeatStreamer)) ? 99 : 109);
					break;
				case 60:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardLevel, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionUpgradeAssistCardLevel) ? 40 : 91);
					break;
				case 40:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockVtuberAndStar, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionUnlockVtuberAndStar)) ? 34 : 87);
					break;
				case 116:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionDungeonWinCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionDungeonWinCnt) ? 96 : 103);
					break;
				case 105:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleTeamDamageTaken, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleTeamDamageTaken)) ? 16 : 76);
					break;
				case 16:
					return (byte)(0) != 0;
				case 22:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 100:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateFirstOverPressure, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivateFirstOverPressure)) ? 72 : 80);
					break;
				case 48:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOnlyOneOnFieldCharacter, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleOnlyOneOnFieldCharacter) ? 82 : 26);
					break;
				case 94:
					return (byte)(0) != 0;
				case 55:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 101:
					return (byte)(0) != 0;
				case 93:
					return (byte)(0) != 0;
				case 103:
					return (byte)(0) != 0;
				case 51:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					return (byte)(0) != 0;
				case 95:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockAssistCardCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionUnlockAssistCardCnt) ? 13 : 64);
					break;
				case 39:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 117:
					return (byte)(0) != 0;
				case 99:
					return (byte)(0) != 0;
				case 63:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryPass, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionGloryMemoryCircleStoryPass) ? 119 : 55);
					break;
				case 91:
					return (byte)(0) != 0;
				case 65:
					return (byte)(0) != 0;
				case 71:
					return (byte)(0) != 0;
				case 58:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 89:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleRebornCharacterCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleRebornCharacterCnt)) ? 23 : 102);
					break;
				case 85:
					return (byte)(0) != 0;
				case 80:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateActivateSpecialFrequency, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivateActivateSpecialFrequency) ? 35 : 58);
					break;
				case 9:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUseUltimateSkillCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleUseUltimateSkillCnt)) ? 5 : 67);
					break;
				case 113:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCollectPlot, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionCollectPlot) ? 100 : 110);
					break;
				case 110:
					return (byte)(0) != 0;
				case 29:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleVtypeUltimateSkillCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleVtypeUltimateSkillCnt)) ? 50 : 31);
					break;
				case 72:
					return (byte)(0) != 0;
				case 76:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUseTacticCardCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleUseTacticCardCnt)) ? 47 : 88);
					break;
				case 119:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetStoryInquiryTarget, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionGetStoryInquiryTarget)) ? 51 : 30);
					break;
				case 34:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)(0) != 0;
				case 75:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleSubKeyEnoughValue, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleSubKeyEnoughValue) ? 0 : 54);
					break;
				case 13:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleSummonSurvivalCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleSummonSurvivalCnt)) ? 117 : 20);
					break;
				case 118:
					return (byte)(0) != 0;
				case 27:
					return (byte)(0) != 0;
				case 30:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateCardCollect, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivateCardCollect)) ? 93 : 12);
					break;
				case 41:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionTotalPvpArenaWinCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionTotalPvpArenaWinCnt)) ? 3 : 92);
					break;
				case 82:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateTwoCharacterRelationLevel, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivateTwoCharacterRelationLevel) ? 115 : 38);
					break;
				case 1:
					return (byte)(0) != 0;
				case 12:
					num = ((((Cfg.Task.TaskConditionBase)(this)).ValueCase != ((Cfg.Task.TaskConditionBase)(other)).ValueCase) ? 18 : 81);
					break;
				case 88:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUsePauseCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleUsePauseCnt)) ? 10 : 95);
					break;
				case 106:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionClientActionPlayStory, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionClientActionPlayStory)) ? 4 : 113);
					break;
				case 104:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 57:
					return (byte)(0) != 0;
				case 59:
					return (byte)(0) != 0;
				case 18:
					return (byte)(0) != 0;
				case 23:
					return (byte)(0) != 0;
				case 53:
					return (byte)(0) != 0;
				case 42:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryEnd, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionGloryMemoryCircleStoryEnd)) ? 69 : 45);
					break;
				case 67:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockVtuberCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionUnlockVtuberCnt) ? 43 : 15);
					break;
				case 66:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 77:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetItemCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionGetItemCnt) ? 42 : 101);
					break;
				case 92:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOneRoundDodgeCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleOneRoundDodgeCnt) ? 73 : 94);
					break;
				case 69:
					return (byte)(0) != 0;
				case 28:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberFavorCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionGetVtuberFavorCnt)) ? 79 : 61);
					break;
				case 87:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionStartCultivateScript, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionStartCultivateScript)) ? 71 : 41);
					break;
				case 17:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockScriptID, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionUnlockScriptID) ? 68 : 39);
					break;
				case 68:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionNone, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionNone) ? 77 : 59);
					break;
				case 54:
					return (byte)(0) != 0;
				case 50:
					return (byte)(0) != 0;
				case 70:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateLoseRecoverCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivateLoseRecoverCnt)) ? 86 : 62);
					break;
				case 46:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 64:
					return (byte)(0) != 0;
				case 21:
					return (byte)(0) != 0;
				case 44:
					return (byte)(0) != 0;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 84:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardStar, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionUpgradeAssistCardStar) ? 116 : 52);
					break;
				case 35:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberCaptainMemoryCardCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionGetVtuberCaptainMemoryCardCnt) ? 56 : 111);
					break;
				case 74:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionDungeonResultCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionDungeonResultCnt) ? 105 : 33);
					break;
				case 0:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOnFieldCharacterCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleOnFieldCharacterCnt)) ? 22 : 84);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 26:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 33:
					return (byte)(0) != 0;
				case 37:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleVtypeDungeonCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleVtypeDungeonCnt)) ? 19 : 60);
					break;
				case 111:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 115:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleContinueWinCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionGloryMemoryBattleContinueWinCnt)) ? 108 : 78);
					break;
				case 36:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)(0) != 0;
				case 49:
					return (byte)(0) != 0;
				case 62:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleTotalWinCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionGloryMemoryBattleTotalWinCnt)) ? 118 : 74);
					break;
				case 86:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOneHitDamageCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleOneHitDamageCnt) ? 70 : 112);
					break;
				case 47:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 32:
					return (byte)(0) != 0;
				case 114:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetStoryInquiryClue, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionGetStoryInquiryClue)) ? 11 : 97);
					break;
				case 38:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 102:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemory, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionGloryMemory) ? 28 : 44);
					break;
				case 56:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateResultLevel, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivateResultLevel) ? 75 : 49);
					break;
				case 45:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleHealthAmount, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleHealthAmount) ? 25 : 98);
					break;
				case 20:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCompleteScriptCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionCompleteScriptCnt) ? 107 : 36);
					break;
				case 96:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateBuyCardCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivateBuyCardCnt)) ? 21 : 37);
					break;
				case 78:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryTower, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionGloryMemoryTower) ? 24 : 46);
					break;
				case 83:
					num = ((other != this) ? 89 : 104);
					break;
				case 73:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionFinishScriptResultIDs, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionFinishScriptResultIDs) ? 8 : 7);
					break;
				case 31:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionTotalPvpArenaCharactorWinCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionTotalPvpArenaCharactorWinCnt)) ? 65 : 90);
					break;
				case 6:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivatePointCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivatePointCnt) ? 106 : 53);
					break;
				case 109:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleStalementAmount, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleStalementAmount)) ? 1 : 114);
					break;
				case 24:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionStoryUnlockAchievement, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionStoryUnlockAchievement) ? 9 : 66);
					break;
				case 61:
					num = ((!object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionScriptRefreshShopCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionScriptRefreshShopCnt)) ? 57 : 48);
					break;
				case 19:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 108:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 25:
					num = (object.Equals(((Cfg.Task.TaskConditionBase)(this)).TaskConditionStartPvpArenaCnt, ((Cfg.Task.TaskConditionBase)(other)).TaskConditionStartPvpArenaCnt) ? 63 : 27);
					break;
				case 79:
					return (byte)(0) != 0;
				case 112:
					return (byte)(0) != 0;
				case 81:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 98;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 18:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 21;
						continue;
					}
					goto IL_035d;
				case 32:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionNone.GetHashCode();
					goto IL_0a1c;
				case 68:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionDungeonResultCnt.GetHashCode();
					goto IL_0cad;
				case 104:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberCaptainMemoryCardCnt.GetHashCode();
					goto IL_0581;
				case 6:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionInheritCultivateCard.GetHashCode();
					goto IL_0d05;
				case 21:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockVtuberAndStar.GetHashCode();
					goto IL_035d;
				case 76:
					if (valueCase_ == (ValueOneofCase)(14))
					{
						num = 41;
						continue;
					}
					goto IL_03a6;
				case 27:
					if (valueCase_ == (ValueOneofCase)38)
					{
						num = 26;
						continue;
					}
					goto IL_0826;
				case 93:
					if (valueCase_ == (ValueOneofCase)(54))
					{
						num = 45;
						continue;
					}
					goto IL_049e;
				case 83:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockScriptID.GetHashCode();
					goto IL_068b;
				case 65:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleTotalWinCnt.GetHashCode();
					goto IL_0538;
				case 111:
					if (valueCase_ == (ValueOneofCase)(12))
					{
						num = 36;
						continue;
					}
					goto IL_0217;
				case 81:
					if (valueCase_ == (ValueOneofCase)(20))
					{
						num = 56;
						continue;
					}
					goto IL_0af3;
				case 24:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryTower.GetHashCode();
					goto IL_106b;
				case 100:
					if (valueCase_ == (ValueOneofCase)(45))
					{
						num = 102;
						continue;
					}
					goto IL_0a27;
				case 31:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateCardCollect.GetHashCode();
					goto IL_0635;
				case 77:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleTeamDamageTaken.GetHashCode();
					goto IL_0b9a;
				case 3:
					if (valueCase_ == (ValueOneofCase)(11))
					{
						num = 6;
						continue;
					}
					goto IL_0d05;
				case 23:
					if (valueCase_ == (ValueOneofCase)37)
					{
						num = 77;
						continue;
					}
					goto IL_0b9a;
				case 1:
					if (valueCase_ == (ValueOneofCase)34)
					{
						num = 59;
						continue;
					}
					goto IL_0402;
				case 29:
					if (valueCase_ == (ValueOneofCase)(41))
					{
						num = 89;
						continue;
					}
					goto IL_0fcb;
				case 84:
					if (valueCase_ == (ValueOneofCase)(46))
					{
						num = 22;
						continue;
					}
					goto IL_11cd;
				case 66:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionDungeonWinCnt.GetHashCode();
					goto IL_0b8f;
				case 13:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleRebornCharacterCnt.GetHashCode();
					goto IL_075c;
				case 92:
					if (valueCase_ == (ValueOneofCase)(19))
					{
						num = 17;
						continue;
					}
					goto IL_06f8;
				case 22:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleVtypeDungeonCnt.GetHashCode();
					goto IL_11cd;
				case 10:
					if (valueCase_ == (ValueOneofCase)8)
					{
						num = 87;
						continue;
					}
					goto IL_0273;
				case 75:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberFavorLevel.GetHashCode();
					goto IL_058c;
				case 39:
					if (valueCase_ == (ValueOneofCase)23)
					{
						num = 47;
						continue;
					}
					goto IL_022d;
				case 97:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1468429859), (1466438143)))
					{
						num = 57;
						continue;
					}
					goto IL_0ebf;
				case 51:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionScriptRefreshShopCnt.GetHashCode();
					goto IL_01ec;
				case 101:
					if (valueCase_ == (ValueOneofCase)(10))
					{
						num = 51;
						continue;
					}
					goto IL_01ec;
				case 87:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateResultLevel.GetHashCode();
					goto IL_0273;
				case 56:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateLoseRecoverCnt.GetHashCode();
					goto IL_0af3;
				case 34:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 82:
					if (valueCase_ == (ValueOneofCase)(31))
					{
						num = 42;
						continue;
					}
					goto IL_0ad3;
				case 40:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUsePauseCnt.GetHashCode();
					goto IL_07d1;
				case 58:
					if (valueCase_ == (ValueOneofCase)(49))
					{
						num = 99;
						continue;
					}
					goto IL_0f94;
				case 69:
					if (valueCase_ == (ValueOneofCase)(0x663CB294 ^ 1715253903))
					{
						num = 60;
						continue;
					}
					goto IL_1126;
				case 64:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 32;
						continue;
					}
					goto IL_0a1c;
				case 9:
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 61;
						continue;
					}
					goto IL_1210;
				case 114:
					if (valueCase_ == (ValueOneofCase)18)
					{
						num = 44;
						continue;
					}
					goto IL_03c7;
				case 26:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOnFieldCharacterCnt.GetHashCode();
					goto IL_0826;
				case 30:
					if (valueCase_ == (ValueOneofCase)28)
					{
						num = 7;
						continue;
					}
					goto IL_0b19;
				case 85:
					if (valueCase_ == (ValueOneofCase)7)
					{
						num = 68;
						continue;
					}
					goto IL_0cad;
				case 73:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateFirstOverPressure.GetHashCode()));
					goto IL_121b;
				case 2:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetStoryInquiryClue.GetHashCode();
					goto IL_0eed;
				case 50:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateBuyCardCnt.GetHashCode();
					goto IL_04a9;
				case 19:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryEnd.GetHashCode();
					goto IL_0380;
				case 96:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionDefeatStreamer.GetHashCode();
					goto IL_0289;
				case 5:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((1470916642), (1470916667)))
					{
						num = 43;
						continue;
					}
					goto IL_0c1d;
				case 105:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockVtuberCnt.GetHashCode();
					goto IL_0238;
				case 47:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetStoryInquiryTarget.GetHashCode();
					goto IL_022d;
				case 79:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemory.GetHashCode();
					goto IL_0d9f;
				case 52:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleStalementAmount.GetHashCode()));
					goto IL_11c2;
				case 89:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleSubKeyEnoughValue.GetHashCode()));
					goto IL_0fcb;
				case 4:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-1712765078), (1712765111)))
					{
						num = 40;
						continue;
					}
					goto IL_07d1;
				case 54:
					if (valueCase_ == (ValueOneofCase)47)
					{
						num = 96;
						continue;
					}
					goto IL_0289;
				case 109:
					if (valueCase_ == (ValueOneofCase)57)
					{
						num = 79;
						continue;
					}
					goto IL_0d9f;
				case 17:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionTotalPvpArenaCharactorWinCnt.GetHashCode();
					goto IL_06f8;
				case 42:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUseUltimateSkillCnt.GetHashCode()));
					goto IL_0ad3;
				case 70:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleHealthAmount.GetHashCode();
					goto IL_098c;
				default:
					num2 = 1;
					if (valueCase_ == (ValueOneofCase)(42))
					{
						num = 13;
						continue;
					}
					goto IL_075c;
				case 107:
					if (valueCase_ == (ValueOneofCase)51)
					{
						num = 113;
						continue;
					}
					goto IL_0f9f;
				case 33:
					if (valueCase_ == (ValueOneofCase)(2107430259 ^ 0x7D9CD543))
					{
						num = 72;
						continue;
					}
					goto IL_090f;
				case 62:
					if (valueCase_ == (ValueOneofCase)(24))
					{
						num = 112;
						continue;
					}
					goto IL_11b7;
				case 57:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOneRoundDodgeCnt.GetHashCode();
					goto IL_0ebf;
				case 38:
					if (valueCase_ == (ValueOneofCase)36)
					{
						num = 16;
						continue;
					}
					goto IL_06ed;
				case 108:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetItemCnt.GetHashCode();
					goto IL_0c12;
				case 12:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-1719841873), (-1719841917)))
					{
						num = 67;
						continue;
					}
					goto IL_031f;
				case 106:
					if (valueCase_ == (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
					{
						num = 104;
						continue;
					}
					goto IL_0581;
				case 86:
					if (valueCase_ == (ValueOneofCase)(26))
					{
						num = 48;
						continue;
					}
					goto IL_07a6;
				case 0:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1705688535), (-2088206810)))
					{
						num = 2;
						continue;
					}
					goto IL_0eed;
				case 102:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleVtypeUltimateSkillCnt.GetHashCode();
					goto IL_0a27;
				case 53:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUseTacticCardCnt.GetHashCode();
					goto IL_0d89;
				case 35:
					if (valueCase_ == (ValueOneofCase)(39))
					{
						num = 52;
						continue;
					}
					goto IL_11c2;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateActivateFrequency.GetHashCode()));
					goto IL_0b19;
				case 103:
					if (valueCase_ == (ValueOneofCase)16)
					{
						num = 50;
						continue;
					}
					goto IL_04a9;
				case 41:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberFavorCnt.GetHashCode()));
					goto IL_03a6;
				case 91:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionStoryUnlockAchievement.GetHashCode();
					goto IL_01e1;
				case 28:
					if (valueCase_ == (ValueOneofCase)55)
					{
						num = 49;
						continue;
					}
					goto IL_1081;
				case 80:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleSummonSurvivalCnt.GetHashCode()));
					goto IL_0c07;
				case 25:
					if (valueCase_ == (ValueOneofCase)(43))
					{
						num = 80;
						continue;
					}
					goto IL_0c07;
				case 71:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 105;
						continue;
					}
					goto IL_0238;
				case 60:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivatePointCnt.GetHashCode();
					goto IL_1126;
				case 113:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionFinishScriptResultIDs.GetHashCode();
					goto IL_0f9f;
				case 88:
					if (valueCase_ == (ValueOneofCase)13)
					{
						num = 31;
						continue;
					}
					goto IL_0635;
				case 90:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 66;
						continue;
					}
					goto IL_0b8f;
				case 49:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryPass.GetHashCode()));
					goto IL_1081;
				case 74:
					if (valueCase_ == (ValueOneofCase)(53))
					{
						num = 65;
						continue;
					}
					goto IL_0538;
				case 55:
					if (valueCase_ == (ValueOneofCase)(29))
					{
						num = 73;
						continue;
					}
					goto IL_121b;
				case 43:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardLevel.GetHashCode();
					goto IL_0c1d;
				case 63:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-225272162), (225272183)))
					{
						num = 91;
						continue;
					}
					goto IL_01e1;
				case 37:
					if (valueCase_ == (ValueOneofCase)32)
					{
						num = 53;
						continue;
					}
					goto IL_0d89;
				case 20:
					num2 ^= (int)valueCase_;
					if (_unknownFields != null)
					{
						num = 34;
						continue;
					}
					break;
				case 48:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardStar.GetHashCode()));
					goto IL_07a6;
				case 61:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskConditionBase)(this)).TaskConditionCompleteScriptCnt.GetHashCode()));
					goto IL_1210;
				case 72:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionCollectPlot.GetHashCode();
					goto IL_090f;
				case 110:
					if (valueCase_ == (ValueOneofCase)(52))
					{
						num = 24;
						continue;
					}
					goto IL_106b;
				case 14:
					if (valueCase_ == (ValueOneofCase)56)
					{
						num = 19;
						continue;
					}
					goto IL_0380;
				case 44:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskConditionBase)(this)).TaskConditionTotalPvpArenaWinCnt.GetHashCode()));
					goto IL_03c7;
				case 15:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((204414885), (71198922)))
					{
						num = 83;
						continue;
					}
					goto IL_068b;
				case 99:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionClientActionPlayStory.GetHashCode();
					goto IL_0f94;
				case 78:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((878968331), (-878968291)))
					{
						num = 70;
						continue;
					}
					goto IL_098c;
				case 45:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleContinueWinCnt.GetHashCode();
					goto IL_049e;
				case 16:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOneHitDamageCnt.GetHashCode();
					goto IL_06ed;
				case 59:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateTwoCharacterRelationLevel.GetHashCode();
					goto IL_0402;
				case 95:
					if (valueCase_ == (ValueOneofCase)(0x23965891 ^ 597055631))
					{
						num = 46;
						continue;
					}
					goto IL_0ca2;
				case 46:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateActivateSpecialFrequency.GetHashCode();
					goto IL_0ca2;
				case 8:
					if (valueCase_ == (ValueOneofCase)9)
					{
						num = 108;
						continue;
					}
					goto IL_0c12;
				case 94:
					if (valueCase_ == (ValueOneofCase)17)
					{
						num = 11;
						continue;
					}
					goto IL_05af;
				case 112:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockAssistCardCnt.GetHashCode();
					goto IL_11b7;
				case 36:
					num2 ^= ((Cfg.Task.TaskConditionBase)(this)).TaskConditionStartCultivateScript.GetHashCode();
					goto IL_0217;
				case 67:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOnlyOneOnFieldCharacter.GetHashCode()));
					goto IL_031f;
				case 11:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskConditionBase)(this)).TaskConditionStartPvpArenaCnt.GetHashCode()));
					goto IL_05af;
				case 115:
					{
						if (valueCase_ == (ValueOneofCase)5)
						{
							num = 75;
							continue;
						}
						goto IL_058c;
					}
					IL_06f8:
					num = 54;
					continue;
					IL_05af:
					num = 28;
					continue;
					IL_075c:
					num = 109;
					continue;
					IL_0ca2:
					num = 106;
					continue;
					IL_0b8f:
					num = 103;
					continue;
					IL_11cd:
					num = 5;
					continue;
					IL_0fcb:
					num = 27;
					continue;
					IL_0d05:
					num = 100;
					continue;
					IL_0402:
					num = 93;
					continue;
					IL_0c07:
					num = 9;
					continue;
					IL_0581:
					num = 10;
					continue;
					IL_1081:
					num = 39;
					continue;
					IL_01e1:
					num = 82;
					continue;
					IL_0b9a:
					num = 37;
					continue;
					IL_0d89:
					num = 4;
					continue;
					IL_0635:
					num = 20;
					continue;
					IL_07a6:
					num = 90;
					continue;
					IL_031f:
					num = 1;
					continue;
					IL_0c12:
					num = 14;
					continue;
					IL_0a27:
					num = 92;
					continue;
					IL_06ed:
					num = 81;
					continue;
					IL_11b7:
					num = 25;
					continue;
					IL_106b:
					num = 63;
					continue;
					IL_090f:
					num = 55;
					continue;
					IL_0f9f:
					num = 38;
					continue;
					IL_0cad:
					num = 23;
					continue;
					IL_098c:
					num = 94;
					continue;
					IL_0af3:
					num = 74;
					continue;
					IL_11c2:
					num = 0;
					continue;
					IL_0d9f:
					num = 76;
					continue;
					IL_0238:
					num = 3;
					continue;
					IL_0217:
					num = 114;
					continue;
					IL_0c1d:
					num = 18;
					continue;
					IL_0289:
					num = 35;
					continue;
					IL_0380:
					num = 78;
					continue;
					IL_04a9:
					num = 84;
					continue;
					IL_0eed:
					num = 30;
					continue;
					IL_121b:
					num = 95;
					continue;
					IL_0538:
					num = 85;
					continue;
					IL_0b19:
					num = 69;
					continue;
					IL_03c7:
					num = 97;
					continue;
					IL_068b:
					num = 64;
					continue;
					IL_1210:
					num = 115;
					continue;
					IL_0a1c:
					num = 8;
					continue;
					IL_1126:
					num = 58;
					continue;
					IL_049e:
					num = 110;
					continue;
					IL_0f94:
					num = 33;
					continue;
					IL_07d1:
					num = 62;
					continue;
					IL_0ad3:
					num = 71;
					continue;
					IL_01ec:
					num = 12;
					continue;
					IL_0826:
					num = 86;
					continue;
					IL_0ebf:
					num = 107;
					continue;
					IL_022d:
					num = 88;
					continue;
					IL_058c:
					num = 15;
					continue;
					IL_035d:
					num = 111;
					continue;
					IL_0273:
					num = 29;
					continue;
					IL_03a6:
					num = 101;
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
						goto __obf_state_260_default;
			__obf_state_260_43:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(218))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleSummonSurvivalCnt));
				goto IL_1244;
			__obf_state_260_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((460106741), (-460106515)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOnlyOneOnFieldCharacter));
				goto IL_066c;
			__obf_state_260_68:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1325544667), (1325544845)))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleContinueWinCnt));
				goto IL_1135;
			__obf_state_260_108:
				if (valueCase_ == (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
				{
					goto __obf_state_260_105;
				}
				goto IL_048e;
			__obf_state_260_37:
				if (valueCase_ == (ValueOneofCase)56)
				{
					goto __obf_state_260_17;
				}
				goto IL_0f9e;
			__obf_state_260_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(226))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateActivateFrequency));
				goto IL_15e4;
			__obf_state_260_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1325544667), (1325544845)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetStoryInquiryClue));
				goto IL_1505;
			__obf_state_260_70:
				if (valueCase_ == (ValueOneofCase)(49))
				{
					goto __obf_state_260_2;
				}
				goto IL_088c;
			__obf_state_260_58:
				if (valueCase_ == (ValueOneofCase)(25))
				{
					goto __obf_state_260_23;
				}
				goto IL_05c1;
			__obf_state_260_54:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionStoryUnlockAchievement));
				goto IL_1840;
			__obf_state_260_76:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)162)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateLoseRecoverCnt));
				goto IL_0677;
			__obf_state_260_88:
				if (valueCase_ == (ValueOneofCase)(41))
				{
					goto __obf_state_260_60;
				}
				goto IL_121e;
			__obf_state_260_69:
				if (valueCase_ == (ValueOneofCase)7)
				{
					goto __obf_state_260_50;
				}
				goto IL_1835;
			__obf_state_260_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1493720069), (-1493719923)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionTotalPvpArenaWinCnt));
				goto IL_0845;
			__obf_state_260_113:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionNone));
				goto IL_10de;
			__obf_state_260_44:
				if (valueCase_ == (ValueOneofCase)(45))
				{
					goto __obf_state_260_36;
				}
				goto IL_108f;
			__obf_state_260_81:
				if (valueCase_ == (ValueOneofCase)(0x23965891 ^ 597055631))
				{
					goto __obf_state_260_59;
				}
				goto IL_1381;
			__obf_state_260_74:
				if (valueCase_ == (ValueOneofCase)32)
				{
					goto __obf_state_260_31;
				}
				goto IL_0850;
			__obf_state_260_62:
				if (valueCase_ == (ValueOneofCase)(10))
				{
					goto __obf_state_260_34;
				}
				goto IL_032b;
			__obf_state_260_61:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-846042475), (-2037088262)))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCollectPlot));
				goto IL_0509;
			__obf_state_260_86:
				if (valueCase_ == (ValueOneofCase)(39))
				{
					goto __obf_state_260_91;
				}
				goto IL_125a;
			__obf_state_260_3:
				if (valueCase_ == (ValueOneofCase)(12))
				{
					goto __obf_state_260_22;
				}
				goto IL_0755;
			__obf_state_260_24:
				if (valueCase_ == (ValueOneofCase)28)
				{
					goto __obf_state_260_4;
				}
				goto IL_15e4;
			__obf_state_260_41:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleTotalWinCnt));
				goto IL_03b7;
			__obf_state_260_50:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionDungeonResultCnt));
				goto IL_1835;
			__obf_state_260_82:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)250)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUseUltimateSkillCnt));
				goto IL_11d2;
			__obf_state_260_78:
				if (valueCase_ == (ValueOneofCase)(0x663CB294 ^ 1715253903))
				{
					goto __obf_state_260_12;
				}
				goto IL_0bd5;
			__obf_state_260_85:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-883016648), (883016679)))
				{
					goto __obf_state_260_82;
				}
				goto IL_11d2;
			__obf_state_260_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((399458781), (399458647)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUsePauseCnt));
				goto IL_03e8;
			__obf_state_260_105:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(122))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberCaptainMemoryCardCnt));
				goto IL_048e;
			__obf_state_260_47:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)162)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOneHitDamageCnt));
				goto IL_0661;
			__obf_state_260_106:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionDungeonWinCnt));
				goto IL_03ac;
			__obf_state_260_93:
				if (valueCase_ == (ValueOneofCase)57)
				{
					goto __obf_state_260_67;
				}
				goto IL_12b9;
			__obf_state_260_8:
				if (valueCase_ == (ValueOneofCase)(50))
				{
					goto __obf_state_260_94;
				}
				goto IL_0f22;
			__obf_state_260_115:
				if (valueCase_ == (ValueOneofCase)34)
				{
					goto __obf_state_260_65;
				}
				goto IL_13c3;
			__obf_state_260_52:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetStoryInquiryTarget));
				goto IL_0d93;
			__obf_state_260_6:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((582985239), (-582985187)))
				{
					goto __obf_state_260_84;
				}
				goto IL_17c1;
			__obf_state_260_87:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleTeamDamageTaken));
				goto IL_1546;
			__obf_state_260_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)106)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateCardCollect));
				goto IL_12df;
			__obf_state_260_112:
				if (valueCase_ == (ValueOneofCase)3)
				{
					goto __obf_state_260_13;
				}
				goto IL_184b;
			__obf_state_260_45:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(210))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardStar));
				goto IL_16d0;
			__obf_state_260_14:
				if (_unknownFields != null)
				{
					goto __obf_state_260_103;
				}
				return;
			__obf_state_260_95:
				if (valueCase_ == (ValueOneofCase)55)
				{
					goto __obf_state_260_19;
				}
				goto IL_0f17;
			__obf_state_260_73:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(194))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockAssistCardCnt));
				goto IL_112a;
			__obf_state_260_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionStartCultivateScript));
				goto IL_0755;
			__obf_state_260_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-785232755), (-785232809)))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivatePointCnt));
				goto IL_0bd5;
			__obf_state_260_40:
				if (valueCase_ == (ValueOneofCase)(22))
				{
					goto __obf_state_260_21;
				}
				goto IL_1505;
			__obf_state_260_10:
				if (valueCase_ == (ValueOneofCase)(4))
				{
					goto __obf_state_260_92;
				}
				goto IL_03dd;
			__obf_state_260_default:
				if (valueCase_ == (ValueOneofCase)(1))
				{
					goto __obf_state_260_113;
				}
				goto IL_10de;
			__obf_state_260_90:
				if (valueCase_ == (ValueOneofCase)(19))
				{
					goto __obf_state_260_96;
				}
				goto IL_0c00;
			__obf_state_260_49:
				if (valueCase_ == (ValueOneofCase)23)
				{
					goto __obf_state_260_52;
				}
				goto IL_0d93;
			__obf_state_260_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockVtuberCnt));
				goto IL_184b;
			__obf_state_260_79:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockVtuberAndStar));
				goto IL_097c;
			__obf_state_260_72:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(178))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOnFieldCharacterCnt));
				goto IL_138c;
			__obf_state_260_38:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x21E7AF9D ^ 568831959))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetItemCnt));
				goto IL_141e;
			__obf_state_260_28:
				if (valueCase_ == (ValueOneofCase)2)
				{
					goto __obf_state_260_79;
				}
				goto IL_097c;
			__obf_state_260_83:
				if (valueCase_ == (ValueOneofCase)(14))
				{
					goto __obf_state_260_51;
				}
				goto IL_09bd;
			__obf_state_260_18:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((878968331), (-878968291)))
				{
					goto __obf_state_260_9;
				}
				goto IL_13ad;
			__obf_state_260_102:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(154))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOneRoundDodgeCnt));
				goto IL_0f93;
			__obf_state_260_35:
				if (valueCase_ == (ValueOneofCase)18)
				{
					goto __obf_state_260_25;
				}
				goto IL_0845;
			__obf_state_260_100:
				if (valueCase_ == (ValueOneofCase)(44))
				{
					goto __obf_state_260_0;
				}
				goto IL_066c;
			__obf_state_260_36:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)234)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleVtypeUltimateSkillCnt));
				goto IL_108f;
			__obf_state_260_60:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)202)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleSubKeyEnoughValue));
				goto IL_121e;
			__obf_state_260_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryPass));
				goto IL_0f17;
			__obf_state_260_104:
				if (valueCase_ == (ValueOneofCase)17)
				{
					goto __obf_state_260_46;
				}
				goto IL_0b2a;
			__obf_state_260_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberFavorLevel));
				goto IL_03f3;
			__obf_state_260_31:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(130))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUseTacticCardCnt));
				goto IL_0850;
			__obf_state_260_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)202)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardLevel));
				goto IL_05c1;
			__obf_state_260_7:
				if (valueCase_ == (ValueOneofCase)51)
				{
					goto __obf_state_260_30;
				}
				goto IL_0a7a;
			__obf_state_260_94:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1493720069), (-1493719923)))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockScriptID));
				goto IL_0f22;
			__obf_state_260_97:
				if (valueCase_ == (ValueOneofCase)5)
				{
					goto __obf_state_260_11;
				}
				goto IL_03f3;
			__obf_state_260_59:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-420831899), (-420831849)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateActivateSpecialFrequency));
				goto IL_1381;
			__obf_state_260_15:
				if (valueCase_ == (ValueOneofCase)(46))
				{
					goto __obf_state_260_110;
				}
				goto IL_0b66;
			__obf_state_260_63:
				if (valueCase_ == (ValueOneofCase)(43))
				{
					goto __obf_state_260_43;
				}
				goto IL_1244;
			__obf_state_260_5:
				if (valueCase_ == (ValueOneofCase)8)
				{
					goto __obf_state_260_114;
				}
				goto IL_0b8c;
			__obf_state_260_71:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)250)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionDefeatStreamer));
				goto IL_0656;
			__obf_state_260_64:
				if (valueCase_ == (ValueOneofCase)(24))
				{
					goto __obf_state_260_73;
				}
				goto IL_112a;
			__obf_state_260_109:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((886044102), (886044123)))
				{
					goto __obf_state_260_29;
				}
				goto IL_082f;
			__obf_state_260_107:
				if (valueCase_ == (ValueOneofCase)37)
				{
					goto __obf_state_260_87;
				}
				goto IL_1546;
			__obf_state_260_92:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCompleteScriptCnt));
				goto IL_03dd;
			__obf_state_260_56:
				if (valueCase_ == (ValueOneofCase)(2107430259 ^ 0x7D9CD543))
				{
					goto __obf_state_260_61;
				}
				goto IL_0509;
			__obf_state_260_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(210))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleRebornCharacterCnt));
				goto IL_0a9b;
			__obf_state_260_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(194))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleHealthAmount));
				goto IL_13ad;
			__obf_state_260_77:
				if (valueCase_ == (ValueOneofCase)36)
				{
					goto __obf_state_260_47;
				}
				goto IL_0661;
			__obf_state_260_98:
				if (valueCase_ == (ValueOneofCase)(26))
				{
					goto __obf_state_260_45;
				}
				goto IL_16d0;
			__obf_state_260_67:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)202)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemory));
				goto IL_12b9;
			__obf_state_260_48:
				if (valueCase_ == (ValueOneofCase)13)
				{
					goto __obf_state_260_1;
				}
				goto IL_12df;
			__obf_state_260_101:
				if (valueCase_ == (ValueOneofCase)9)
				{
					goto __obf_state_260_38;
				}
				goto IL_141e;
			__obf_state_260_111:
				if (valueCase_ == (ValueOneofCase)(42))
				{
					goto __obf_state_260_20;
				}
				goto IL_0a9b;
			__obf_state_260_114:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)66)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateResultLevel));
				goto IL_0b8c;
			__obf_state_260_32:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionInheritCultivateCard));
				goto IL_083a;
			__obf_state_260_30:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(154))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionFinishScriptResultIDs));
				goto IL_0a7a;
			__obf_state_260_57:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1468429859), (1466438143)))
				{
					goto __obf_state_260_102;
				}
				goto IL_0f93;
			__obf_state_260_103:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_260_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(194))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryEnd));
				goto IL_0f9e;
			__obf_state_260_84:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)162)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryTower));
				goto IL_17c1;
			__obf_state_260_91:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleStalementAmount));
				goto IL_125a;
			__obf_state_260_75:
				if (valueCase_ == (ValueOneofCase)(53))
				{
					goto __obf_state_260_41;
				}
				goto IL_03b7;
			__obf_state_260_80:
				if (valueCase_ == (ValueOneofCase)6)
				{
					goto __obf_state_260_106;
				}
				goto IL_03ac;
			__obf_state_260_29:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)234)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateFirstOverPressure));
				goto IL_082f;
			__obf_state_260_51:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(114))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberFavorCnt));
				goto IL_09bd;
			__obf_state_260_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x17CF41DD ^ 399458647))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionClientActionPlayStory));
				goto IL_088c;
			__obf_state_260_42:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-225272162), (225272183)))
				{
					goto __obf_state_260_54;
				}
				goto IL_1840;
			__obf_state_260_27:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-1712765078), (1712765111)))
				{
					goto __obf_state_260_16;
				}
				goto IL_03e8;
			__obf_state_260_65:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(146))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateTwoCharacterRelationLevel));
				goto IL_13c3;
			__obf_state_260_96:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(154))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionTotalPvpArenaCharactorWinCnt));
				goto IL_0c00;
			__obf_state_260_33:
				if (valueCase_ == (ValueOneofCase)(11))
				{
					goto __obf_state_260_32;
				}
				goto IL_083a;
			__obf_state_260_110:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-420831899), (-420831849)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleVtypeDungeonCnt));
				goto IL_0b66;
			__obf_state_260_55:
				if (valueCase_ == (ValueOneofCase)38)
				{
					goto __obf_state_260_72;
				}
				goto IL_138c;
			__obf_state_260_34:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)82)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionScriptRefreshShopCnt));
				goto IL_032b;
			__obf_state_260_53:
				if (valueCase_ == (ValueOneofCase)47)
				{
					goto __obf_state_260_71;
				}
				goto IL_0656;
			__obf_state_260_46:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((399458781), (399458647)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionStartPvpArenaCnt));
				goto IL_0b2a;
			__obf_state_260_89:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-246486711), (-246486657)))
				{
					goto __obf_state_260_68;
				}
				goto IL_1135;
			__obf_state_260_26:
				if (valueCase_ == (ValueOneofCase)(20))
				{
					goto __obf_state_260_76;
				}
				goto IL_0677;
			__obf_state_260_99:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-846042475), (-2037088262)))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateBuyCardCnt));
				goto IL_16c5;
			__obf_state_260_39:
				{
					if (valueCase_ == (ValueOneofCase)16)
					{
						goto __obf_state_260_99;
					}
					goto IL_16c5;
				}
			IL_16c5:
				goto __obf_state_260_104;
			IL_15e4:
				goto __obf_state_260_109;
			IL_0755:
				goto __obf_state_260_48;
			IL_125a:
				goto __obf_state_260_18;
			IL_0509:
				goto __obf_state_260_70;
			IL_083a:
				goto __obf_state_260_3;
			IL_0f9e:
				goto __obf_state_260_93;
			IL_032b:
				goto __obf_state_260_33;
			IL_0850:
				goto __obf_state_260_27;
			IL_0a9b:
				goto __obf_state_260_63;
			IL_1244:
				goto __obf_state_260_100;
			IL_1381:
				goto __obf_state_260_85;
			IL_082f:
				goto __obf_state_260_81;
			IL_0656:
				goto __obf_state_260_56;
			IL_048e:
				goto __obf_state_260_39;
			IL_0b8c:
				goto __obf_state_260_101;
			IL_108f:
				goto __obf_state_260_15;
			IL_0b66:
				goto __obf_state_260_53;
			IL_10de:
				goto __obf_state_260_28;
			IL_0a7a:
				goto __obf_state_260_6;
			IL_03f3:
				goto __obf_state_260_80;
			IL_0845:
				goto __obf_state_260_90;
			IL_0b2a:
				goto __obf_state_260_35;
			IL_0f93:
				goto __obf_state_260_77;
			IL_1835:
				goto __obf_state_260_5;
			IL_13ad:
				goto __obf_state_260_88;
			IL_09bd:
				goto __obf_state_260_108;
			IL_1135:
				goto __obf_state_260_95;
			IL_141e:
				goto __obf_state_260_62;
			IL_138c:
				goto __obf_state_260_86;
			IL_097c:
				goto __obf_state_260_112;
			IL_121e:
				goto __obf_state_260_111;
			IL_0c00:
				goto __obf_state_260_26;
			IL_0677:
				goto __obf_state_260_42;
			IL_03dd:
				goto __obf_state_260_97;
			IL_1840:
				goto __obf_state_260_40;
			IL_112a:
				goto __obf_state_260_58;
			IL_0f17:
				goto __obf_state_260_37;
			IL_16d0:
				goto __obf_state_260_78;
			IL_05c1:
				goto __obf_state_260_98;
			IL_184b:
				goto __obf_state_260_10;
			IL_12df:
				goto __obf_state_260_83;
			IL_1546:
				goto __obf_state_260_55;
			IL_17c1:
				goto __obf_state_260_75;
			IL_0d93:
				goto __obf_state_260_64;
			IL_066c:
				goto __obf_state_260_44;
			IL_13c3:
				goto __obf_state_260_57;
			IL_088c:
				goto __obf_state_260_8;
			IL_0f22:
				goto __obf_state_260_7;
			IL_12b9:
				goto __obf_state_260_14;
			IL_03ac:
				goto __obf_state_260_69;
			IL_0661:
				goto __obf_state_260_107;
			IL_03e8:
				goto __obf_state_260_115;
			IL_1505:
				goto __obf_state_260_49;
			IL_0bd5:
				goto __obf_state_260_24;
			IL_11d2:
				goto __obf_state_260_74;
			IL_03b7:
				goto __obf_state_260_89;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 69;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 86:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 20;
						continue;
					}
					goto IL_0501;
				case 57:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((589979090), (-589979049)))
					{
						num = 54;
						continue;
					}
					goto IL_0c32;
				case 68:
					if (valueCase_ == (ValueOneofCase)51)
					{
						num = 19;
						continue;
					}
					goto IL_042f;
				case 92:
					if (valueCase_ == (ValueOneofCase)(46))
					{
						num = 8;
						continue;
					}
					goto IL_07eb;
				case 50:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCollectPlot))))));
					goto IL_05d5;
				case 67:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleRebornCharacterCnt))));
					goto IL_0c3d;
				case 102:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateCardCollect));
					goto IL_15af;
				case 88:
					if (valueCase_ == (ValueOneofCase)(19))
					{
						num = 105;
						continue;
					}
					goto IL_1395;
				case 49:
					if (valueCase_ == (ValueOneofCase)(31))
					{
						num = 37;
						continue;
					}
					goto IL_1505;
				case 6:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivatePointCnt));
					goto IL_1367;
				case 112:
					if (valueCase_ == (ValueOneofCase)(50))
					{
						num = 55;
						continue;
					}
					goto IL_10c1;
				case 90:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleContinueWinCnt));
					goto IL_111b;
				case 80:
					if (valueCase_ == (ValueOneofCase)18)
					{
						num = 1;
						continue;
					}
					goto IL_04bb;
				case 45:
					if (valueCase_ == (ValueOneofCase)(43))
					{
						num = 25;
						continue;
					}
					goto IL_0c48;
				case 81:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberFavorLevel));
					goto IL_08db;
				case 39:
					if (valueCase_ == (ValueOneofCase)28)
					{
						num = 11;
						continue;
					}
					goto IL_146d;
				case 72:
					if (valueCase_ == (ValueOneofCase)(40))
					{
						num = 51;
						continue;
					}
					goto IL_0d9a;
				case 89:
					if (valueCase_ == (ValueOneofCase)56)
					{
						num = 35;
						continue;
					}
					goto IL_099b;
				case 42:
					if (valueCase_ == (ValueOneofCase)38)
					{
						num = 29;
						continue;
					}
					goto IL_03f6;
				case 100:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetItemCnt))));
					goto IL_0397;
				case 9:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockAssistCardCnt))));
					goto IL_13a0;
				case 1:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionTotalPvpArenaWinCnt))));
					goto IL_04bb;
				case 61:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 82;
						continue;
					}
					goto IL_0621;
				case 43:
					if (valueCase_ == (ValueOneofCase)16)
					{
						num = 64;
						continue;
					}
					goto IL_11f3;
				case 16:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleTeamDamageTaken))));
					goto IL_0985;
				case 27:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionDungeonResultCnt))));
					goto IL_0caa;
				case 24:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionInheritCultivateCard))))));
					goto IL_07f6;
				case 111:
					if (valueCase_ == (ValueOneofCase)23)
					{
						num = 7;
						continue;
					}
					goto IL_0a08;
				case 98:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUsePauseCnt));
					goto IL_1478;
				case 33:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionStartPvpArenaCnt));
					goto IL_043a;
				case 73:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleStalementAmount));
					goto IL_03a2;
				case 93:
					if (valueCase_ == (ValueOneofCase)(2107430259 ^ 0x7D9CD543))
					{
						num = 50;
						continue;
					}
					goto IL_05d5;
				case 25:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleSummonSurvivalCnt))));
					goto IL_0c48;
				case 44:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionNone));
					goto IL_1552;
				case 8:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleVtypeDungeonCnt));
					goto IL_07eb;
				case 104:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateFirstOverPressure));
					goto IL_155d;
				case 20:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionDungeonWinCnt));
					goto IL_0501;
				case 85:
					if (valueCase_ == (ValueOneofCase)(25))
					{
						num = 113;
						continue;
					}
					goto IL_0401;
				case 19:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionFinishScriptResultIDs));
					goto IL_042f;
				case 77:
					if (valueCase_ == (ValueOneofCase)(0x663CB294 ^ 1715253903))
					{
						num = 6;
						continue;
					}
					goto IL_1367;
				case 51:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleHealthAmount));
					goto IL_0d9a;
				case 70:
					if (valueCase_ == (ValueOneofCase)34)
					{
						num = 40;
						continue;
					}
					goto IL_0637;
				case 94:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleVtypeUltimateSkillCnt))));
					goto IL_09a6;
				case 109:
					if (valueCase_ == (ValueOneofCase)(45))
					{
						num = 94;
						continue;
					}
					goto IL_09a6;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockVtuberAndStar));
					goto IL_10d7;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockVtuberCnt))));
					goto IL_0909;
				case 59:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleTotalWinCnt))));
					goto IL_035b;
				case 12:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOnlyOneOnFieldCharacter))));
					goto IL_02cc;
				case 74:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCompleteScriptCnt))))));
					goto IL_0af2;
				case 60:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetStoryInquiryClue));
					goto IL_0705;
				case 83:
					if (valueCase_ == (ValueOneofCase)(26))
					{
						num = 2;
						continue;
					}
					goto IL_15cf;
				case 63:
					if (valueCase_ == (ValueOneofCase)(0x23965891 ^ 597055631))
					{
						num = 87;
						continue;
					}
					goto IL_1510;
				case 48:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-1719841873), (-1719841917)))
					{
						num = 12;
						continue;
					}
					goto IL_02cc;
				case 52:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-246486711), (-246486657)))
					{
						num = 90;
						continue;
					}
					goto IL_111b;
				case 22:
					if (valueCase_ == (ValueOneofCase)(35))
					{
						num = 17;
						continue;
					}
					goto IL_0dd9;
				case 41:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 13;
						continue;
					}
					goto IL_10d7;
				case 95:
					if (valueCase_ == (ValueOneofCase)8)
					{
						num = 36;
						continue;
					}
					goto IL_0a13;
				case 113:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardLevel))));
					goto IL_0401;
				case 11:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateActivateFrequency));
					goto IL_146d;
				case 66:
					if (valueCase_ == (ValueOneofCase)7)
					{
						num = 27;
						continue;
					}
					goto IL_0caa;
				case 101:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-1461353317), (-1461353341)))
					{
						num = 9;
						continue;
					}
					goto IL_13a0;
				case 0:
					if (valueCase_ == (ValueOneofCase)(52))
					{
						num = 79;
						continue;
					}
					goto IL_0371;
				case 53:
					if (valueCase_ == (ValueOneofCase)32)
					{
						num = 56;
						continue;
					}
					goto IL_062c;
				default:
					num2 = 0;
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-890109571), (890109613)))
					{
						num = 67;
						continue;
					}
					goto IL_0c3d;
				case 36:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateResultLevel));
					goto IL_0a13;
				case 58:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-225272162), (225272183)))
					{
						num = 4;
						continue;
					}
					goto IL_1126;
				case 71:
					if (valueCase_ == (ValueOneofCase)(22))
					{
						num = 60;
						continue;
					}
					goto IL_0705;
				case 65:
					if (_unknownFields != null)
					{
						num = 14;
						continue;
					}
					break;
				case 97:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((1701099547), (-457783901)))
					{
						num = 5;
						continue;
					}
					goto IL_0601;
				case 64:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateBuyCardCnt))));
					goto IL_11f3;
				case 18:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryPass));
					goto IL_0a52;
				case 21:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionStartCultivateScript));
					goto IL_06fa;
				case 26:
					if (valueCase_ == (ValueOneofCase)55)
					{
						num = 18;
						continue;
					}
					goto IL_0a52;
				case 23:
					if (valueCase_ == (ValueOneofCase)13)
					{
						num = 102;
						continue;
					}
					goto IL_15af;
				case 87:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateActivateSpecialFrequency));
					goto IL_1510;
				case 82:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberCaptainMemoryCardCnt));
					goto IL_0621;
				case 84:
					if (valueCase_ == (ValueOneofCase)5)
					{
						num = 81;
						continue;
					}
					goto IL_08db;
				case 46:
					if (valueCase_ == (ValueOneofCase)(14))
					{
						num = 91;
						continue;
					}
					goto IL_03eb;
				case 110:
					if (valueCase_ == (ValueOneofCase)(53))
					{
						num = 59;
						continue;
					}
					goto IL_035b;
				case 32:
					if (valueCase_ == (ValueOneofCase)(12))
					{
						num = 21;
						continue;
					}
					goto IL_06fa;
				case 78:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateLoseRecoverCnt));
					goto IL_093a;
				case 47:
					if (valueCase_ == (ValueOneofCase)36)
					{
						num = 76;
						continue;
					}
					goto IL_0f72;
				case 30:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 44;
						continue;
					}
					goto IL_1552;
				case 107:
					if (valueCase_ == (ValueOneofCase)47)
					{
						num = 114;
						continue;
					}
					goto IL_0968;
				case 7:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetStoryInquiryTarget));
					goto IL_0a08;
				case 96:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 24;
						continue;
					}
					goto IL_07f6;
				case 108:
					if (valueCase_ == (ValueOneofCase)57)
					{
						num = 99;
						continue;
					}
					goto IL_0fdf;
				case 34:
					if (valueCase_ == (ValueOneofCase)(20))
					{
						num = 78;
						continue;
					}
					goto IL_093a;
				case 5:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionClientActionPlayStory))));
					goto IL_0601;
				case 31:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((886044102), (886044123)))
					{
						num = 104;
						continue;
					}
					goto IL_155d;
				case 99:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemory));
					goto IL_0fdf;
				case 106:
					if (valueCase_ == (ValueOneofCase)9)
					{
						num = 100;
						continue;
					}
					goto IL_0397;
				case 75:
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 74;
						continue;
					}
					goto IL_0af2;
				case 114:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionDefeatStreamer));
					goto IL_0968;
				case 40:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateTwoCharacterRelationLevel))));
					goto IL_0637;
				case 105:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionTotalPvpArenaCharactorWinCnt))));
					goto IL_1395;
				case 115:
					if (valueCase_ == (ValueOneofCase)17)
					{
						num = 33;
						continue;
					}
					goto IL_043a;
				case 29:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOnFieldCharacterCnt))));
					goto IL_03f6;
				case 37:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUseUltimateSkillCnt))));
					goto IL_1505;
				case 56:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUseTacticCardCnt));
					goto IL_062c;
				case 4:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionStoryUnlockAchievement));
					goto IL_1126;
				case 15:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionScriptRefreshShopCnt));
					goto IL_028c;
				case 54:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleSubKeyEnoughValue))));
					goto IL_0c32;
				case 91:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberFavorCnt));
					goto IL_03eb;
				case 103:
					if (valueCase_ == (ValueOneofCase)(33))
					{
						num = 98;
						continue;
					}
					goto IL_1478;
				case 35:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryEnd))));
					goto IL_099b;
				case 76:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOneHitDamageCnt))));
					goto IL_0f72;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardStar))))));
					goto IL_15cf;
				case 79:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryTower))));
					goto IL_0371;
				case 17:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOneRoundDodgeCnt))));
					goto IL_0dd9;
				case 28:
					if (valueCase_ == (ValueOneofCase)(10))
					{
						num = 15;
						continue;
					}
					goto IL_028c;
				case 10:
					if (valueCase_ == (ValueOneofCase)37)
					{
						num = 16;
						continue;
					}
					goto IL_0985;
				case 55:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockScriptID));
					goto IL_10c1;
				case 62:
					if (valueCase_ == (ValueOneofCase)(39))
					{
						num = 73;
						continue;
					}
					goto IL_03a2;
				case 38:
					{
						if (valueCase_ == (ValueOneofCase)3)
						{
							num = 3;
							continue;
						}
						goto IL_0909;
					}
					IL_0621:
					num = 95;
					continue;
					IL_13a0:
					num = 45;
					continue;
					IL_028c:
					num = 48;
					continue;
					IL_0397:
					num = 89;
					continue;
					IL_03f6:
					num = 83;
					continue;
					IL_0fdf:
					num = 46;
					continue;
					IL_099b:
					num = 72;
					continue;
					IL_0968:
					num = 62;
					continue;
					IL_07eb:
					num = 85;
					continue;
					IL_0d9a:
					num = 115;
					continue;
					IL_0f72:
					num = 34;
					continue;
					IL_093a:
					num = 110;
					continue;
					IL_146d:
					num = 77;
					continue;
					IL_03eb:
					num = 28;
					continue;
					IL_08db:
					num = 112;
					continue;
					IL_06fa:
					num = 80;
					continue;
					IL_0a52:
					num = 111;
					continue;
					IL_0601:
					num = 93;
					continue;
					IL_0c48:
					num = 75;
					continue;
					IL_042f:
					num = 47;
					continue;
					IL_1126:
					num = 49;
					continue;
					IL_04bb:
					num = 22;
					continue;
					IL_062c:
					num = 103;
					continue;
					IL_111b:
					num = 0;
					continue;
					IL_0371:
					num = 58;
					continue;
					IL_10c1:
					num = 30;
					continue;
					IL_0a13:
					num = 57;
					continue;
					IL_1367:
					num = 97;
					continue;
					IL_0dd9:
					num = 68;
					continue;
					IL_0501:
					num = 43;
					continue;
					IL_1505:
					num = 38;
					continue;
					IL_1510:
					num = 61;
					continue;
					IL_15cf:
					num = 86;
					continue;
					IL_0705:
					num = 39;
					continue;
					IL_0af2:
					num = 84;
					continue;
					IL_02cc:
					num = 70;
					continue;
					IL_035b:
					num = 66;
					continue;
					IL_0909:
					num = 96;
					continue;
					IL_10d7:
					num = 32;
					continue;
					IL_0c32:
					num = 42;
					continue;
					IL_09a6:
					num = 88;
					continue;
					IL_1395:
					num = 107;
					continue;
					IL_0637:
					num = 52;
					continue;
					IL_15af:
					num = 65;
					continue;
					IL_0401:
					num = 41;
					continue;
					IL_155d:
					num = 63;
					continue;
					IL_1552:
					num = 106;
					continue;
					IL_03a2:
					num = 71;
					continue;
					IL_043a:
					num = 26;
					continue;
					IL_1478:
					num = 101;
					continue;
					IL_0c3d:
					num = 108;
					continue;
					IL_0a08:
					num = 23;
					continue;
					IL_07f6:
					num = 109;
					continue;
					IL_0caa:
					num = 10;
					continue;
					IL_0985:
					num = 53;
					continue;
					IL_11f3:
					num = 92;
					continue;
					IL_05d5:
					num = 31;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskConditionBase other)
		{
			if (other == null)
			{
				return;
			}
			int num = 154;
			while (true)
			{
				switch (num)
				{
				case 22:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateTwoCharacterRelationLevel = (Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(new TaskCondition_CultivateTwoCharacterRelationLevel());
					goto IL_10f0;
				case 83:
					((Cfg.Task.TaskCondition_UnlockVtuberCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockVtuberCnt)).MergeFrom((Cfg.Task.TaskCondition_UnlockVtuberCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionUnlockVtuberCnt));
					goto IL_1ae4;
				case 116:
					((TaskCondition_GloryMemory)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemory)).MergeFrom((TaskCondition_GloryMemory)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionGloryMemory));
					goto IL_1ae4;
				case 108:
					((Cfg.Task.TaskCondition_DungeonResultCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionDungeonResultCnt)).MergeFrom((Cfg.Task.TaskCondition_DungeonResultCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionDungeonResultCnt));
					goto IL_1ae4;
				case 97:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberFavorCnt == null)
					{
						num = 71;
						break;
					}
					goto IL_1a71;
				case 53:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberFavorLevel = (Cfg.Task.TaskCondition_GetVtuberFavorLevel)(new TaskCondition_GetVtuberFavorLevel());
					goto IL_0bfe;
				case 168:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryEnd = (Cfg.Task.TaskCondition_GloryMemoryCircleStoryEnd)(new TaskCondition_GloryMemoryCircleStoryEnd());
					goto IL_039a;
				case 109:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleHealthAmount == null)
					{
						num = 121;
						break;
					}
					goto IL_15fb;
				case 10:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardLevel == null)
					{
						num = 155;
						break;
					}
					goto IL_1964;
				case 46:
					((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberFavorCnt)).MergeFrom((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionGetVtuberFavorCnt));
					goto IL_1ae4;
				case 157:
					((Cfg.Task.TaskCondition_CultivatePointCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivatePointCnt)).MergeFrom((Cfg.Task.TaskCondition_CultivatePointCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivatePointCnt));
					goto IL_1ae4;
				case 165:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOnFieldCharacterCnt == null)
					{
						num = 74;
						break;
					}
					goto IL_1b1a;
				case 63:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberCaptainMemoryCardCnt = (Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(new TaskCondition_GetVtuberCaptainMemoryCardCnt());
					goto IL_0e7d;
				case 25:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateCardCollect == null)
					{
						num = 132;
						break;
					}
					goto IL_1650;
				case 60:
					((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleTeamDamageTaken)).MergeFrom((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleTeamDamageTaken));
					goto IL_1ae4;
				case 139:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivatePointCnt == null)
					{
						num = 123;
						break;
					}
					goto IL_15a5;
				case 96:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateResultLevel == null)
					{
						num = 147;
						break;
					}
					goto IL_196f;
				case 106:
					((Cfg.Task.TaskCondition_ClientActionPlayStory)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionClientActionPlayStory)).MergeFrom((Cfg.Task.TaskCondition_ClientActionPlayStory)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionClientActionPlayStory));
					goto IL_1ae4;
				case 93:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionCompleteScriptCnt == null)
					{
						num = 149;
						break;
					}
					goto IL_0fb6;
				case 44:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetItemCnt = (Cfg.Task.TaskCondition_GetItemCnt)(new TaskCondition_GetItemCnt());
					goto IL_1842;
				case 18:
					((Cfg.Task.TaskCondition_CollectPlot)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCollectPlot)).MergeFrom((Cfg.Task.TaskCondition_CollectPlot)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionCollectPlot));
					goto IL_1ae4;
				case 58:
					((Cfg.Task.TaskCondition_GetStoryInquiryClue)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetStoryInquiryClue)).MergeFrom((Cfg.Task.TaskCondition_GetStoryInquiryClue)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionGetStoryInquiryClue));
					goto IL_1ae4;
				case 152:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemory = (TaskCondition_GloryMemory)(new TaskCondition_GloryMemory());
					goto IL_09c4;
				case 126:
					((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardLevel)).MergeFrom((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionUpgradeAssistCardLevel));
					goto IL_1ae4;
				case 120:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateBuyCardCnt = (Cfg.Task.TaskCondition_CultivateBuyCardCnt)(new TaskCondition_CultivateBuyCardCnt());
					goto IL_03d0;
				case 7:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUsePauseCnt = (Cfg.Task.TaskCondition_BattleUsePauseCnt)(new TaskCondition_BattleUsePauseCnt());
					goto IL_0a4f;
				case 119:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleVtypeDungeonCnt == null)
					{
						num = 82;
						break;
					}
					goto IL_04a3;
				case 94:
					((Cfg.Task.TaskCondition_BattleStalementAmount)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleStalementAmount)).MergeFrom((Cfg.Task.TaskCondition_BattleStalementAmount)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleStalementAmount));
					goto IL_1ae4;
				case 56:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionDungeonResultCnt == null)
					{
						num = 105;
						break;
					}
					goto IL_1352;
				case 150:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUsePauseCnt == null)
					{
						num = 7;
						break;
					}
					goto IL_0a4f;
				case 84:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleTeamDamageTaken = (Cfg.Task.TaskCondition_BattleTeamDamageTaken)(new TaskCondition_BattleTeamDamageTaken());
					goto IL_10e5;
				case 19:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateTwoCharacterRelationLevel == null)
					{
						num = 22;
						break;
					}
					goto IL_10f0;
				case 65:
					((Cfg.Task.TaskCondition_InheritCultivateCard)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionInheritCultivateCard)).MergeFrom((Cfg.Task.TaskCondition_InheritCultivateCard)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionInheritCultivateCard));
					goto IL_1ae4;
				case 24:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateActivateFrequency = (TaskCondition_CultivateActivateFrequency)(new TaskCondition_CultivateActivateFrequency());
					goto IL_18f9;
				case 3:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionDefeatStreamer == null)
					{
						num = 111;
						break;
					}
					goto IL_05cf;
				case 36:
					((Cfg.Task.TaskCondition_UnlockScriptID)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockScriptID)).MergeFrom((Cfg.Task.TaskCondition_UnlockScriptID)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionUnlockScriptID));
					goto IL_1ae4;
				case 13:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleTeamDamageTaken == null)
					{
						num = 84;
						break;
					}
					goto IL_10e5;
				case 136:
					((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleContinueWinCnt)).MergeFrom((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionGloryMemoryBattleContinueWinCnt));
					goto IL_1ae4;
				case 2:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetStoryInquiryTarget = (Cfg.Task.TaskCondition_GetStoryInquiryTarget)(new TaskCondition_GetStoryInquiryTarget());
					goto IL_1514;
				case 49:
					((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateTwoCharacterRelationLevel)).MergeFrom((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivateTwoCharacterRelationLevel));
					goto IL_1ae4;
				case 125:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionInheritCultivateCard = (Cfg.Task.TaskCondition_InheritCultivateCard)(new TaskCondition_InheritCultivateCard());
					goto IL_055e;
				case 143:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOneRoundDodgeCnt = (Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(new TaskCondition_BattleOneRoundDodgeCnt());
					goto IL_13d8;
				case 121:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleHealthAmount = (Cfg.Task.TaskCondition_BattleHealthAmount)(new TaskCondition_BattleHealthAmount());
					goto IL_15fb;
				case 8:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleTotalWinCnt = (Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(new TaskCondition_GloryMemoryBattleTotalWinCnt());
					goto IL_130c;
				case 23:
					((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOneHitDamageCnt)).MergeFrom((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleOneHitDamageCnt));
					goto IL_1ae4;
				case 100:
					((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetStoryInquiryTarget)).MergeFrom((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionGetStoryInquiryTarget));
					goto IL_1ae4;
				case 15:
					((Cfg.Task.TaskCondition_GloryMemoryCircleStoryEnd)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryEnd)).MergeFrom((Cfg.Task.TaskCondition_GloryMemoryCircleStoryEnd)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionGloryMemoryCircleStoryEnd));
					goto IL_1ae4;
				case 26:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOneHitDamageCnt == null)
					{
						num = 11;
						break;
					}
					goto IL_0548;
				case 134:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionFinishScriptResultIDs = (Cfg.Task.TaskCondition_FinishScriptResultIDs)(new TaskCondition_FinishScriptResultIDs());
					goto IL_040d;
				case 5:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleContinueWinCnt = (Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(new TaskCondition_GloryMemoryBattleContinueWinCnt());
					goto IL_159a;
				case 166:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionCollectPlot == null)
					{
						num = 45;
						break;
					}
					goto IL_03db;
				case 66:
					((Cfg.Task.TaskCondition_ScriptRefreshShopCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionScriptRefreshShopCnt)).MergeFrom((Cfg.Task.TaskCondition_ScriptRefreshShopCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionScriptRefreshShopCnt));
					goto IL_1ae4;
				case 34:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOnlyOneOnFieldCharacter == null)
					{
						num = 69;
						break;
					}
					goto IL_184d;
				case 114:
					((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberFavorLevel)).MergeFrom((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionGetVtuberFavorLevel));
					goto IL_1ae4;
				case 117:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockVtuberCnt = (Cfg.Task.TaskCondition_UnlockVtuberCnt)(new TaskCondition_UnlockVtuberCnt());
					goto IL_0dc7;
				case 75:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateActivateSpecialFrequency == null)
					{
						num = 30;
						break;
					}
					goto IL_155a;
				case 54:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUseUltimateSkillCnt = (Cfg.Task.TaskCondition_BattleUseUltimateSkillCnt)(new TaskCondition_BattleUseUltimateSkillCnt());
					goto IL_1291;
				case 32:
					((Cfg.Task.TaskCondition_GloryMemoryTower)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryTower)).MergeFrom((Cfg.Task.TaskCondition_GloryMemoryTower)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionGloryMemoryTower));
					goto IL_1ae4;
				case 146:
					((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateBuyCardCnt)).MergeFrom((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivateBuyCardCnt));
					goto IL_1ae4;
				case 133:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionScriptRefreshShopCnt == null)
					{
						num = 113;
						break;
					}
					goto IL_14ae;
				case 155:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardLevel = (Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(new TaskCondition_UpgradeAssistCardLevel());
					goto IL_1964;
				case 144:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateFirstOverPressure = (Cfg.Task.TaskCondition_CultivateFirstOverPressure)(new TaskCondition_CultivateFirstOverPressure());
					goto IL_06e8;
				case 64:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleContinueWinCnt == null)
					{
						num = 5;
						break;
					}
					goto IL_159a;
				default:
				{
					ValueOneofCase valueOneofCase = ((Cfg.Task.TaskConditionBase)(other)).ValueCase;
					switch (ExprUtility.Subtract(((int)valueOneofCase), (1)))
					{
					case 11:
						num = 0;
						goto end_IL_000c;
					case 46:
						num = 3;
						goto end_IL_000c;
					case 5:
						num = 153;
						goto end_IL_000c;
					case 31:
						num = 1;
						goto end_IL_000c;
					case 18:
						num = 167;
						goto end_IL_000c;
					case 49:
						num = 91;
						goto end_IL_000c;
					case 41:
						num = 135;
						goto end_IL_000c;
					case 45:
						num = 119;
						goto end_IL_000c;
					case 17:
						num = 151;
						goto end_IL_000c;
					case 6:
						num = 56;
						goto end_IL_000c;
					case 23:
						num = 161;
						goto end_IL_000c;
					case 53:
						num = 64;
						goto end_IL_000c;
					case 54:
						num = 9;
						goto end_IL_000c;
					case 50:
						num = 35;
						goto end_IL_000c;
					case 21:
						num = 6;
						goto end_IL_000c;
					case 33:
						num = 19;
						goto end_IL_000c;
					case 36:
						num = 13;
						goto end_IL_000c;
					case 13:
						num = 97;
						goto end_IL_000c;
					case 40:
						num = 12;
						goto end_IL_000c;
					case 25:
						num = 156;
						goto end_IL_000c;
					case 26:
						num = 139;
						goto end_IL_000c;
					case 8:
						num = 43;
						goto end_IL_000c;
					case 37:
						num = 165;
						goto end_IL_000c;
					case 10:
						num = 124;
						goto end_IL_000c;
					case 42:
						num = 40;
						goto end_IL_000c;
					case 14:
						num = 138;
						goto end_IL_000c;
					case 32:
						num = 150;
						goto end_IL_000c;
					case 3:
						num = 93;
						goto end_IL_000c;
					case 16:
						num = 78;
						goto end_IL_000c;
					case 55:
						num = 86;
						goto end_IL_000c;
					case 4:
						num = 52;
						goto end_IL_000c;
					case 28:
						num = 87;
						goto end_IL_000c;
					case 44:
						num = 81;
						goto end_IL_000c;
					case 7:
						num = 96;
						goto end_IL_000c;
					case 47:
						num = 166;
						goto end_IL_000c;
					case 20:
						num = 148;
						goto end_IL_000c;
					case 51:
						num = 107;
						goto end_IL_000c;
					case 24:
						num = 10;
						goto end_IL_000c;
					case 1:
						num = 4;
						goto end_IL_000c;
					case 9:
						num = 133;
						goto end_IL_000c;
					case 30:
						num = 37;
						goto end_IL_000c;
					case 22:
						num = 72;
						goto end_IL_000c;
					case 48:
						num = 98;
						goto end_IL_000c;
					case 27:
						num = 57;
						goto end_IL_000c;
					case 38:
						num = 27;
						goto end_IL_000c;
					case 35:
						num = 26;
						goto end_IL_000c;
					case 12:
						num = 25;
						goto end_IL_000c;
					case 39:
						num = 109;
						goto end_IL_000c;
					case 0:
						num = 92;
						goto end_IL_000c;
					case 43:
						num = 34;
						goto end_IL_000c;
					case 19:
						num = 118;
						goto end_IL_000c;
					case 29:
						num = 75;
						goto end_IL_000c;
					case 2:
						num = 104;
						goto end_IL_000c;
					case 34:
						num = 77;
						goto end_IL_000c;
					case 56:
						num = 31;
						goto end_IL_000c;
					case 52:
						num = 128;
						goto end_IL_000c;
					case 15:
						num = 99;
						goto end_IL_000c;
					}
					goto IL_1ae4;
				}
				case 160:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetStoryInquiryClue = (Cfg.Task.TaskCondition_GetStoryInquiryClue)(new TaskCondition_GetStoryInquiryClue());
					goto IL_105f;
				case 50:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionStoryUnlockAchievement = (Cfg.Task.TaskCondition_StoryUnlockAchievement)(new TaskCondition_StoryUnlockAchievement());
					goto IL_1aef;
				case 153:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionDungeonWinCnt == null)
					{
						num = 33;
						break;
					}
					goto IL_1735;
				case 111:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionDefeatStreamer = (Cfg.Task.TaskCondition_DefeatStreamer)(new TaskCondition_DefeatStreamer());
					goto IL_05cf;
				case 71:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberFavorCnt = (Cfg.Task.TaskCondition_GetVtuberFavorCnt)(new TaskCondition_GetVtuberFavorCnt());
					goto IL_1a71;
				case 98:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionClientActionPlayStory == null)
					{
						num = 171;
						break;
					}
					goto IL_074e;
				case 80:
					((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleSummonSurvivalCnt)).MergeFrom((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleSummonSurvivalCnt));
					goto IL_1ae4;
				case 151:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionTotalPvpArenaWinCnt == null)
					{
						num = 29;
						break;
					}
					goto IL_0fcc;
				case 72:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetStoryInquiryTarget == null)
					{
						num = 2;
						break;
					}
					goto IL_1514;
				case 55:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleSummonSurvivalCnt = (Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(new TaskCondition_BattleSummonSurvivalCnt());
					goto IL_1a7c;
				case 113:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionScriptRefreshShopCnt = (Cfg.Task.TaskCondition_ScriptRefreshShopCnt)(new TaskCondition_ScriptRefreshShopCnt());
					goto IL_14ae;
				case 87:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateFirstOverPressure == null)
					{
						num = 144;
						break;
					}
					goto IL_06e8;
				case 90:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleStalementAmount = (Cfg.Task.TaskCondition_BattleStalementAmount)(new TaskCondition_BattleStalementAmount());
					goto IL_135d;
				case 159:
					((Cfg.Task.TaskCondition_BattleHealthAmount)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleHealthAmount)).MergeFrom((Cfg.Task.TaskCondition_BattleHealthAmount)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleHealthAmount));
					goto IL_1ae4;
				case 135:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleRebornCharacterCnt == null)
					{
						num = 73;
						break;
					}
					goto IL_17ff;
				case 6:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetStoryInquiryClue == null)
					{
						num = 160;
						break;
					}
					goto IL_105f;
				case 123:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivatePointCnt = (Cfg.Task.TaskCondition_CultivatePointCnt)(new TaskCondition_CultivatePointCnt());
					goto IL_15a5;
				case 28:
					((Cfg.Task.TaskCondition_None)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionNone)).MergeFrom((Cfg.Task.TaskCondition_None)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionNone));
					goto IL_1ae4;
				case 69:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOnlyOneOnFieldCharacter = (Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(new TaskCondition_BattleOnlyOneOnFieldCharacter());
					goto IL_184d;
				case 35:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionFinishScriptResultIDs == null)
					{
						num = 134;
						break;
					}
					goto IL_040d;
				case 31:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemory == null)
					{
						num = 152;
						break;
					}
					goto IL_09c4;
				case 88:
					((Cfg.Task.TaskCondition_BattleUseUltimateSkillCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUseUltimateSkillCnt)).MergeFrom((Cfg.Task.TaskCondition_BattleUseUltimateSkillCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleUseUltimateSkillCnt));
					goto IL_1ae4;
				case 131:
					((Cfg.Task.TaskCondition_CultivateLoseRecoverCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateLoseRecoverCnt)).MergeFrom((Cfg.Task.TaskCondition_CultivateLoseRecoverCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivateLoseRecoverCnt));
					goto IL_1ae4;
				case 169:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionNone = (Cfg.Task.TaskCondition_None)(new TaskCondition_None());
					goto IL_1054;
				case 16:
					((Cfg.Task.TaskCondition_CultivateFirstOverPressure)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateFirstOverPressure)).MergeFrom((Cfg.Task.TaskCondition_CultivateFirstOverPressure)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivateFirstOverPressure));
					goto IL_1ae4;
				case 76:
					((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleVtypeUltimateSkillCnt)).MergeFrom((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleVtypeUltimateSkillCnt));
					goto IL_1ae4;
				case 29:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionTotalPvpArenaWinCnt = (Cfg.Task.TaskCondition_TotalPvpArenaWinCnt)(new TaskCondition_TotalPvpArenaWinCnt());
					goto IL_0fcc;
				case 132:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateCardCollect = (Cfg.Task.TaskCondition_CultivateCardCollect)(new TaskCondition_CultivateCardCollect());
					goto IL_1650;
				case 17:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUseTacticCardCnt = (TaskCondition_BattleUseTacticCardCnt)(new TaskCondition_BattleUseTacticCardCnt());
					goto IL_0be8;
				case 162:
					((TaskCondition_CultivateActivateFrequency)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateActivateFrequency)).MergeFrom((TaskCondition_CultivateActivateFrequency)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivateActivateFrequency));
					goto IL_1ae4;
				case 27:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleStalementAmount == null)
					{
						num = 90;
						break;
					}
					goto IL_135d;
				case 112:
					((Cfg.Task.TaskCondition_CompleteScriptCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCompleteScriptCnt)).MergeFrom((Cfg.Task.TaskCondition_CompleteScriptCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionCompleteScriptCnt));
					goto IL_1ae4;
				case 74:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOnFieldCharacterCnt = (Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(new TaskCondition_BattleOnFieldCharacterCnt());
					goto IL_1b1a;
				case 92:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionNone == null)
					{
						num = 169;
						break;
					}
					goto IL_1054;
				case 105:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionDungeonResultCnt = (Cfg.Task.TaskCondition_DungeonResultCnt)(new TaskCondition_DungeonResultCnt());
					goto IL_1352;
				case 59:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateLoseRecoverCnt = (Cfg.Task.TaskCondition_CultivateLoseRecoverCnt)(new TaskCondition_CultivateLoseRecoverCnt());
					goto IL_048d;
				case 128:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleTotalWinCnt == null)
					{
						num = 8;
						break;
					}
					goto IL_130c;
				case 110:
					((Cfg.Task.TaskCondition_CultivateCardCollect)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateCardCollect)).MergeFrom((Cfg.Task.TaskCondition_CultivateCardCollect)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivateCardCollect));
					goto IL_1ae4;
				case 21:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryTower = (Cfg.Task.TaskCondition_GloryMemoryTower)(new TaskCondition_GloryMemoryTower());
					goto IL_11cf;
				case 156:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardStar == null)
					{
						num = 140;
						break;
					}
					goto IL_0723;
				case 86:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryEnd == null)
					{
						num = 168;
						break;
					}
					goto IL_039a;
				case 124:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionInheritCultivateCard == null)
					{
						num = 125;
						break;
					}
					goto IL_055e;
				case 73:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleRebornCharacterCnt = (Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(new TaskCondition_BattleRebornCharacterCnt());
					goto IL_17ff;
				case 70:
					((TaskCondition_CultivateActivateSpecialFrequency)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateActivateSpecialFrequency)).MergeFrom((TaskCondition_CultivateActivateSpecialFrequency)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivateActivateSpecialFrequency));
					goto IL_1ae4;
				case 127:
					((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOnlyOneOnFieldCharacter)).MergeFrom((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleOnlyOneOnFieldCharacter));
					goto IL_1ae4;
				case 39:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionTotalPvpArenaCharactorWinCnt = (TaskCondition_TotalPvpArenaCharactorWinCnt)(new TaskCondition_TotalPvpArenaCharactorWinCnt());
					goto IL_1019;
				case 20:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockVtuberAndStar = (Cfg.Task.TaskCondition_UnlockVtuberAndStar)(new TaskCondition_UnlockVtuberAndStar());
					goto IL_078f;
				case 47:
					((Cfg.Task.TaskCondition_FinishScriptResultIDs)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionFinishScriptResultIDs)).MergeFrom((Cfg.Task.TaskCondition_FinishScriptResultIDs)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionFinishScriptResultIDs));
					goto IL_1ae4;
				case 149:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionCompleteScriptCnt = (Cfg.Task.TaskCondition_CompleteScriptCnt)(new TaskCondition_CompleteScriptCnt());
					goto IL_0fb6;
				case 40:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleSummonSurvivalCnt == null)
					{
						num = 55;
						break;
					}
					goto IL_1a7c;
				case 171:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionClientActionPlayStory = (Cfg.Task.TaskCondition_ClientActionPlayStory)(new TaskCondition_ClientActionPlayStory());
					goto IL_074e;
				case 122:
					((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockVtuberAndStar)).MergeFrom((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionUnlockVtuberAndStar));
					goto IL_1ae4;
				case 115:
					((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleRebornCharacterCnt)).MergeFrom((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleRebornCharacterCnt));
					goto IL_1ae4;
				case 81:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleVtypeUltimateSkillCnt == null)
					{
						num = 145;
						break;
					}
					goto IL_178a;
				case 170:
					((Cfg.Task.TaskCondition_StartCultivateScript)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionStartCultivateScript)).MergeFrom((Cfg.Task.TaskCondition_StartCultivateScript)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionStartCultivateScript));
					goto IL_1ae4;
				case 14:
					((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleTotalWinCnt)).MergeFrom((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionGloryMemoryBattleTotalWinCnt));
					goto IL_1ae4;
				case 52:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberFavorLevel == null)
					{
						num = 53;
						break;
					}
					goto IL_0bfe;
				case 104:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockVtuberCnt == null)
					{
						num = 117;
						break;
					}
					goto IL_0dc7;
				case 68:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockScriptID = (Cfg.Task.TaskCondition_UnlockScriptID)(new TaskCondition_UnlockScriptID());
					goto IL_13cd;
				case 91:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockScriptID == null)
					{
						num = 68;
						break;
					}
					goto IL_13cd;
				case 77:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOneRoundDodgeCnt == null)
					{
						num = 143;
						break;
					}
					goto IL_13d8;
				case 89:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockAssistCardCnt = (Cfg.Task.TaskCondition_UnlockAssistCardCnt)(new TaskCondition_UnlockAssistCardCnt());
					goto IL_0a0f;
				case 145:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleVtypeUltimateSkillCnt = (Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(new TaskCondition_BattleVtypeUltimateSkillCnt());
					goto IL_178a;
				case 103:
					((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberCaptainMemoryCardCnt)).MergeFrom((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionGetVtuberCaptainMemoryCardCnt));
					goto IL_1ae4;
				case 9:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryPass == null)
					{
						num = 130;
						break;
					}
					goto IL_0779;
				case 129:
					((Cfg.Task.TaskCondition_UnlockAssistCardCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockAssistCardCnt)).MergeFrom((Cfg.Task.TaskCondition_UnlockAssistCardCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionUnlockAssistCardCnt));
					goto IL_1ae4;
				case 161:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockAssistCardCnt == null)
					{
						num = 89;
						break;
					}
					goto IL_0a0f;
				case 48:
					((Cfg.Task.TaskCondition_DefeatStreamer)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionDefeatStreamer)).MergeFrom((Cfg.Task.TaskCondition_DefeatStreamer)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionDefeatStreamer));
					goto IL_1ae4;
				case 167:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionTotalPvpArenaCharactorWinCnt == null)
					{
						num = 39;
						break;
					}
					goto IL_1019;
				case 138:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberCaptainMemoryCardCnt == null)
					{
						num = 63;
						break;
					}
					goto IL_0e7d;
				case 130:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryPass = (Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(new TaskCondition_GloryMemoryCircleStoryPass());
					goto IL_0779;
				case 41:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleSubKeyEnoughValue = (Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(new TaskCondition_BattleSubKeyEnoughValue());
					goto IL_1cb8;
				case 79:
					((Cfg.Task.TaskCondition_BattleUsePauseCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUsePauseCnt)).MergeFrom((Cfg.Task.TaskCondition_BattleUsePauseCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleUsePauseCnt));
					goto IL_1ae4;
				case 82:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleVtypeDungeonCnt = (Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(new TaskCondition_BattleVtypeDungeonCnt());
					goto IL_04a3;
				case 85:
					((Cfg.Task.TaskCondition_StoryUnlockAchievement)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionStoryUnlockAchievement)).MergeFrom((Cfg.Task.TaskCondition_StoryUnlockAchievement)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionStoryUnlockAchievement));
					goto IL_1ae4;
				case 43:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetItemCnt == null)
					{
						num = 44;
						break;
					}
					goto IL_1842;
				case 67:
					((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryPass)).MergeFrom((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionGloryMemoryCircleStoryPass));
					goto IL_1ae4;
				case 42:
					((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOneRoundDodgeCnt)).MergeFrom((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleOneRoundDodgeCnt));
					goto IL_1ae4;
				case 4:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockVtuberAndStar == null)
					{
						num = 20;
						break;
					}
					goto IL_078f;
				case 158:
					((TaskCondition_BattleUseTacticCardCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUseTacticCardCnt)).MergeFrom((TaskCondition_BattleUseTacticCardCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleUseTacticCardCnt));
					goto IL_1ae4;
				case 163:
					((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardStar)).MergeFrom((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionUpgradeAssistCardStar));
					goto IL_1ae4;
				case 57:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateActivateFrequency == null)
					{
						num = 24;
						break;
					}
					goto IL_18f9;
				case 141:
					((Cfg.Task.TaskCondition_GetItemCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetItemCnt)).MergeFrom((Cfg.Task.TaskCondition_GetItemCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionGetItemCnt));
					goto IL_1ae4;
				case 38:
					((Cfg.Task.TaskCondition_TotalPvpArenaWinCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionTotalPvpArenaWinCnt)).MergeFrom((Cfg.Task.TaskCondition_TotalPvpArenaWinCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionTotalPvpArenaWinCnt));
					goto IL_1ae4;
				case 172:
					((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleSubKeyEnoughValue)).MergeFrom((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleSubKeyEnoughValue));
					goto IL_1ae4;
				case 95:
					((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleVtypeDungeonCnt)).MergeFrom((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleVtypeDungeonCnt));
					goto IL_1ae4;
				case 147:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateResultLevel = (Cfg.Task.TaskCondition_CultivateResultLevel)(new TaskCondition_CultivateResultLevel());
					goto IL_196f;
				case 37:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUseUltimateSkillCnt == null)
					{
						num = 54;
						break;
					}
					goto IL_1291;
				case 1:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUseTacticCardCnt == null)
					{
						num = 17;
						break;
					}
					goto IL_0be8;
				case 11:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOneHitDamageCnt = (Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(new TaskCondition_BattleOneHitDamageCnt());
					goto IL_0548;
				case 142:
					((TaskCondition_TotalPvpArenaCharactorWinCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionTotalPvpArenaCharactorWinCnt)).MergeFrom((TaskCondition_TotalPvpArenaCharactorWinCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionTotalPvpArenaCharactorWinCnt));
					goto IL_1ae4;
				case 148:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionStoryUnlockAchievement == null)
					{
						num = 50;
						break;
					}
					goto IL_1aef;
				case 118:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateLoseRecoverCnt == null)
					{
						num = 59;
						break;
					}
					goto IL_048d;
				case 45:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionCollectPlot = (Cfg.Task.TaskCondition_CollectPlot)(new TaskCondition_CollectPlot());
					goto IL_03db;
				case 33:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionDungeonWinCnt = (Cfg.Task.TaskCondition_DungeonWinCnt)(new TaskCondition_DungeonWinCnt());
					goto IL_1735;
				case 99:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateBuyCardCnt == null)
					{
						num = 120;
						break;
					}
					goto IL_03d0;
				case 137:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionStartCultivateScript = (Cfg.Task.TaskCondition_StartCultivateScript)(new TaskCondition_StartCultivateScript());
					goto IL_0e47;
				case 12:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleSubKeyEnoughValue == null)
					{
						num = 41;
						break;
					}
					goto IL_1cb8;
				case 101:
					((Cfg.Task.TaskCondition_StartPvpArenaCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionStartPvpArenaCnt)).MergeFrom((Cfg.Task.TaskCondition_StartPvpArenaCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionStartPvpArenaCnt));
					goto IL_1ae4;
				case 102:
					((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOnFieldCharacterCnt)).MergeFrom((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionBattleOnFieldCharacterCnt));
					goto IL_1ae4;
				case 51:
					((Cfg.Task.TaskCondition_CultivateResultLevel)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateResultLevel)).MergeFrom((Cfg.Task.TaskCondition_CultivateResultLevel)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionCultivateResultLevel));
					goto IL_1ae4;
				case 107:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryTower == null)
					{
						num = 21;
						break;
					}
					goto IL_11cf;
				case 140:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardStar = (Cfg.Task.TaskCondition_UpgradeAssistCardStar)(new TaskCondition_UpgradeAssistCardStar());
					goto IL_0723;
				case 0:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionStartCultivateScript == null)
					{
						num = 137;
						break;
					}
					goto IL_0e47;
				case 78:
					if (((Cfg.Task.TaskConditionBase)(this)).TaskConditionStartPvpArenaCnt == null)
					{
						num = 62;
						break;
					}
					goto IL_0bc8;
				case 61:
					((Cfg.Task.TaskCondition_DungeonWinCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionDungeonWinCnt)).MergeFrom((Cfg.Task.TaskCondition_DungeonWinCnt)(((Cfg.Task.TaskConditionBase)(other)).TaskConditionDungeonWinCnt));
					goto IL_1ae4;
				case 62:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionStartPvpArenaCnt = (Cfg.Task.TaskCondition_StartPvpArenaCnt)(new TaskCondition_StartPvpArenaCnt());
					goto IL_0bc8;
				case 30:
					((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateActivateSpecialFrequency = (TaskCondition_CultivateActivateSpecialFrequency)(new TaskCondition_CultivateActivateSpecialFrequency());
					goto IL_155a;
				case 164:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0bfe:
					num = 114;
					break;
					IL_0bc8:
					num = 101;
					break;
					IL_1352:
					num = 108;
					break;
					IL_0e47:
					num = 170;
					break;
					IL_04a3:
					num = 95;
					break;
					IL_0a4f:
					num = 79;
					break;
					IL_03d0:
					num = 146;
					break;
					IL_1cb8:
					num = 172;
					break;
					IL_09c4:
					num = 116;
					break;
					IL_0779:
					num = 67;
					break;
					IL_0a0f:
					num = 129;
					break;
					IL_1842:
					num = 141;
					break;
					IL_13cd:
					num = 36;
					break;
					IL_10f0:
					num = 49;
					break;
					IL_0fb6:
					num = 112;
					break;
					IL_178a:
					num = 76;
					break;
					IL_078f:
					num = 122;
					break;
					IL_1019:
					num = 142;
					break;
					IL_1a71:
					num = 46;
					break;
					IL_196f:
					num = 51;
					break;
					IL_0723:
					num = 163;
					break;
					IL_11cf:
					num = 32;
					break;
					IL_048d:
					num = 131;
					break;
					IL_15a5:
					num = 157;
					break;
					IL_0be8:
					num = 158;
					break;
					IL_1054:
					num = 28;
					break;
					IL_1650:
					num = 110;
					break;
					IL_17ff:
					num = 115;
					break;
					IL_135d:
					num = 94;
					break;
					IL_0e7d:
					num = 103;
					break;
					IL_1a7c:
					num = 80;
					break;
					IL_0fcc:
					num = 38;
					break;
					IL_1b1a:
					num = 102;
					break;
					IL_074e:
					num = 106;
					break;
					IL_1735:
					num = 61;
					break;
					IL_1aef:
					num = 85;
					break;
					IL_105f:
					num = 58;
					break;
					IL_06e8:
					num = 16;
					break;
					IL_14ae:
					num = 66;
					break;
					IL_1291:
					num = 88;
					break;
					IL_1ae4:
					num = 164;
					break;
					IL_155a:
					num = 70;
					break;
					IL_0dc7:
					num = 83;
					break;
					IL_1964:
					num = 126;
					break;
					IL_184d:
					num = 127;
					break;
					IL_03db:
					num = 18;
					break;
					IL_159a:
					num = 136;
					break;
					IL_040d:
					num = 47;
					break;
					IL_0548:
					num = 23;
					break;
					IL_130c:
					num = 14;
					break;
					IL_13d8:
					num = 42;
					break;
					IL_055e:
					num = 65;
					break;
					IL_1514:
					num = 100;
					break;
					IL_15fb:
					num = 159;
					break;
					IL_05cf:
					num = 48;
					break;
					IL_18f9:
					num = 162;
					break;
					IL_039a:
					num = 15;
					break;
					IL_10e5:
					num = 60;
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
			uint num2 = default;
			TaskCondition_UpgradeAssistCardStar taskCondition_UpgradeAssistCardStar = default;
			TaskCondition_CultivateResultLevel taskCondition_CultivateResultLevel = default;
			TaskCondition_GloryMemoryTower taskCondition_GloryMemoryTower = default;
			TaskCondition_BattleStalementAmount taskCondition_BattleStalementAmount = default;
			TaskCondition_CultivateActivateSpecialFrequency taskCondition_CultivateActivateSpecialFrequency = default;
			TaskCondition_InheritCultivateCard taskCondition_InheritCultivateCard = default;
			TaskCondition_ClientActionPlayStory taskCondition_ClientActionPlayStory = default;
			TaskCondition_BattleSummonSurvivalCnt taskCondition_BattleSummonSurvivalCnt = default;
			TaskCondition_BattleOnlyOneOnFieldCharacter taskCondition_BattleOnlyOneOnFieldCharacter = default;
			TaskCondition_GloryMemoryCircleStoryPass taskCondition_GloryMemoryCircleStoryPass = default;
			TaskCondition_CultivateFirstOverPressure taskCondition_CultivateFirstOverPressure = default;
			TaskCondition_GloryMemoryBattleTotalWinCnt taskCondition_GloryMemoryBattleTotalWinCnt = default;
			TaskCondition_GetVtuberCaptainMemoryCardCnt taskCondition_GetVtuberCaptainMemoryCardCnt = default;
			TaskCondition_GloryMemoryCircleStoryEnd taskCondition_GloryMemoryCircleStoryEnd = default;
			TaskCondition_TotalPvpArenaWinCnt taskCondition_TotalPvpArenaWinCnt = default;
			TaskCondition_CultivateActivateFrequency taskCondition_CultivateActivateFrequency = default;
			TaskCondition_CultivateCardCollect taskCondition_CultivateCardCollect = default;
			TaskCondition_FinishScriptResultIDs taskCondition_FinishScriptResultIDs = default;
			TaskCondition_StoryUnlockAchievement taskCondition_StoryUnlockAchievement = default;
			TaskCondition_BattleUseUltimateSkillCnt taskCondition_BattleUseUltimateSkillCnt = default;
			TaskCondition_UnlockScriptID taskCondition_UnlockScriptID = default;
			TaskCondition_DefeatStreamer taskCondition_DefeatStreamer = default;
			TaskCondition_CultivateTwoCharacterRelationLevel taskCondition_CultivateTwoCharacterRelationLevel = default;
			TaskCondition_GetStoryInquiryClue taskCondition_GetStoryInquiryClue = default;
			TaskCondition_UnlockAssistCardCnt taskCondition_UnlockAssistCardCnt = default;
			TaskCondition_BattleOnFieldCharacterCnt taskCondition_BattleOnFieldCharacterCnt = default;
			TaskCondition_CollectPlot taskCondition_CollectPlot = default;
			TaskCondition_BattleHealthAmount taskCondition_BattleHealthAmount = default;
			TaskCondition_UpgradeAssistCardLevel taskCondition_UpgradeAssistCardLevel = default;
			TaskCondition_BattleRebornCharacterCnt taskCondition_BattleRebornCharacterCnt = default;
			TaskCondition_None taskCondition_None = default;
			TaskCondition_BattleOneHitDamageCnt taskCondition_BattleOneHitDamageCnt = default;
			TaskCondition_StartPvpArenaCnt taskCondition_StartPvpArenaCnt = default;
			TaskCondition_GetVtuberFavorCnt taskCondition_GetVtuberFavorCnt = default;
			TaskCondition_CompleteScriptCnt taskCondition_CompleteScriptCnt = default;
			TaskCondition_CultivateLoseRecoverCnt taskCondition_CultivateLoseRecoverCnt = default;
			TaskCondition_StartCultivateScript taskCondition_StartCultivateScript = default;
			TaskCondition_CultivatePointCnt taskCondition_CultivatePointCnt = default;
			TaskCondition_UnlockVtuberCnt taskCondition_UnlockVtuberCnt = default;
			TaskCondition_GetVtuberFavorLevel taskCondition_GetVtuberFavorLevel = default;
			TaskCondition_BattleVtypeDungeonCnt taskCondition_BattleVtypeDungeonCnt = default;
			TaskCondition_TotalPvpArenaCharactorWinCnt taskCondition_TotalPvpArenaCharactorWinCnt = default;
			TaskCondition_GloryMemoryBattleContinueWinCnt taskCondition_GloryMemoryBattleContinueWinCnt = default;
			TaskCondition_BattleUsePauseCnt taskCondition_BattleUsePauseCnt = default;
			TaskCondition_GetItemCnt taskCondition_GetItemCnt = default;
			TaskCondition_DungeonWinCnt taskCondition_DungeonWinCnt = default;
			TaskCondition_BattleSubKeyEnoughValue taskCondition_BattleSubKeyEnoughValue = default;
			TaskCondition_GloryMemory taskCondition_GloryMemory = default;
			TaskCondition_ScriptRefreshShopCnt taskCondition_ScriptRefreshShopCnt = default;
			TaskCondition_CultivateBuyCardCnt taskCondition_CultivateBuyCardCnt = default;
			TaskCondition_GetStoryInquiryTarget taskCondition_GetStoryInquiryTarget = default;
			TaskCondition_BattleTeamDamageTaken taskCondition_BattleTeamDamageTaken = default;
			TaskCondition_BattleVtypeUltimateSkillCnt taskCondition_BattleVtypeUltimateSkillCnt = default;
			TaskCondition_BattleUseTacticCardCnt taskCondition_BattleUseTacticCardCnt = default;
			TaskCondition_BattleOneRoundDodgeCnt taskCondition_BattleOneRoundDodgeCnt = default;
			TaskCondition_DungeonResultCnt taskCondition_DungeonResultCnt = default;
			TaskCondition_UnlockVtuberAndStar taskCondition_UnlockVtuberAndStar = default;
			while (true)
			{
				int num = 42;
				while (true)
				{
					switch (num)
					{
					case 99:
						num = ((num2 == (uint)234) ? 228 : 128);
						continue;
					case 107:
						if (num2 != (uint)(410))
						{
							goto IL_26e9;
						}
						num = 211;
						continue;
					case 202:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_UpgradeAssistCardStar));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardStar = (Cfg.Task.TaskCondition_UpgradeAssistCardStar)(taskCondition_UpgradeAssistCardStar);
						break;
					case 34:
						taskCondition_CultivateResultLevel = new TaskCondition_CultivateResultLevel();
						if (valueCase_ == (ValueOneofCase)8)
						{
							num = 193;
							continue;
						}
						goto IL_08ab;
					case 220:
						num = ((num2 > (uint)98) ? 166 : 116);
						continue;
					case 151:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_GloryMemoryTower));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryTower = (Cfg.Task.TaskCondition_GloryMemoryTower)(taskCondition_GloryMemoryTower);
						break;
					case 10:
						taskCondition_BattleStalementAmount = new TaskCondition_BattleStalementAmount();
						if (valueCase_ == (ValueOneofCase)(39))
						{
							num = 133;
							continue;
						}
						goto IL_2568;
					case 191:
						taskCondition_CultivateActivateSpecialFrequency = new TaskCondition_CultivateActivateSpecialFrequency();
						if (valueCase_ == (ValueOneofCase)(0x23965891 ^ 597055631))
						{
							num = 243;
							continue;
						}
						goto IL_1c8e;
					case 123:
						((Cfg.Task.TaskCondition_InheritCultivateCard)(taskCondition_InheritCultivateCard)).MergeFrom((Cfg.Task.TaskCondition_InheritCultivateCard)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionInheritCultivateCard));
						goto IL_0c27;
					case 250:
						num = ((num2 == (uint)ExprUtility.Xor((-1774797419), (-1774797801))) ? 85 : 241);
						continue;
					case 157:
						((Cfg.Task.TaskCondition_ClientActionPlayStory)(taskCondition_ClientActionPlayStory)).MergeFrom((Cfg.Task.TaskCondition_ClientActionPlayStory)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionClientActionPlayStory));
						goto IL_1499;
					case 96:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleSummonSurvivalCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleSummonSurvivalCnt = (Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(taskCondition_BattleSummonSurvivalCnt);
						break;
					case 121:
						taskCondition_BattleOnlyOneOnFieldCharacter = new TaskCondition_BattleOnlyOneOnFieldCharacter();
						if (valueCase_ == (ValueOneofCase)(44))
						{
							num = 81;
							continue;
						}
						goto IL_2837;
					case 188:
						if (num2 != (uint)(322))
						{
							goto IL_26e9;
						}
						num = 54;
						continue;
					case 71:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_GloryMemoryCircleStoryPass));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryPass = (Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(taskCondition_GloryMemoryCircleStoryPass);
						break;
					case 56:
						num = ((num2 <= (uint)(394)) ? 40 : 155);
						continue;
					case 143:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CultivateFirstOverPressure));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateFirstOverPressure = (Cfg.Task.TaskCondition_CultivateFirstOverPressure)(taskCondition_CultivateFirstOverPressure);
						break;
					case 209:
						((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(taskCondition_GloryMemoryBattleTotalWinCnt)).MergeFrom((Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleTotalWinCnt));
						goto IL_0fe0;
					case 225:
						taskCondition_ClientActionPlayStory = new TaskCondition_ClientActionPlayStory();
						if (valueCase_ == (ValueOneofCase)(49))
						{
							num = 157;
							continue;
						}
						goto IL_1499;
					case 63:
						((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(taskCondition_GetVtuberCaptainMemoryCardCnt)).MergeFrom((Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberCaptainMemoryCardCnt));
						goto IL_20f4;
					case 175:
						taskCondition_GloryMemoryCircleStoryEnd = new TaskCondition_GloryMemoryCircleStoryEnd();
						if (valueCase_ == (ValueOneofCase)56)
						{
							num = 64;
							continue;
						}
						goto IL_2af9;
					case 58:
						((Cfg.Task.TaskCondition_TotalPvpArenaWinCnt)(taskCondition_TotalPvpArenaWinCnt)).MergeFrom((Cfg.Task.TaskCondition_TotalPvpArenaWinCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionTotalPvpArenaWinCnt));
						goto IL_1513;
					case 216:
						taskCondition_CultivateActivateFrequency = new TaskCondition_CultivateActivateFrequency();
						if (valueCase_ == (ValueOneofCase)28)
						{
							num = 234;
							continue;
						}
						goto IL_1ab4;
					case 235:
						if (num2 != (uint)ExprUtility.Multiply((1449687789), (-2044524574)))
						{
							goto IL_26e9;
						}
						num = 14;
						continue;
					case 130:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CultivateCardCollect));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateCardCollect = (Cfg.Task.TaskCondition_CultivateCardCollect)(taskCondition_CultivateCardCollect);
						break;
					case 90:
						num = ((num2 > (uint)170) ? 161 : 47);
						continue;
					case 211:
						taskCondition_FinishScriptResultIDs = new TaskCondition_FinishScriptResultIDs();
						if (valueCase_ == (ValueOneofCase)51)
						{
							num = 134;
							continue;
						}
						goto IL_0fec;
					case 45:
						if (num2 != (uint)82)
						{
							goto IL_26e9;
						}
						num = 131;
						continue;
					case 136:
						((Cfg.Task.TaskCondition_GloryMemoryTower)(taskCondition_GloryMemoryTower)).MergeFrom((Cfg.Task.TaskCondition_GloryMemoryTower)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryTower));
						goto IL_11f2;
					case 205:
						num = ((num2 == (uint)ExprUtility.Multiply((-846042475), (-2037088262))) ? 111 : 208);
						continue;
					case 185:
						num = ((num2 > (uint)(306)) ? 187 : 106);
						continue;
					case 75:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 224:
						num = ((num2 > (uint)250) ? 94 : 99);
						continue;
					case 38:
						if (num2 != (uint)266)
						{
							goto IL_26e9;
						}
						num = 195;
						continue;
					case 80:
						num = ((num2 > (uint)(442)) ? 100 : 149);
						continue;
					case 193:
						((Cfg.Task.TaskCondition_CultivateResultLevel)(taskCondition_CultivateResultLevel)).MergeFrom((Cfg.Task.TaskCondition_CultivateResultLevel)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateResultLevel));
						goto IL_08ab;
					case 18:
						if (num2 != (uint)170)
						{
							goto IL_26e9;
						}
						num = 223;
						continue;
					case 160:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_GloryMemoryCircleStoryEnd));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryEnd = (Cfg.Task.TaskCondition_GloryMemoryCircleStoryEnd)(taskCondition_GloryMemoryCircleStoryEnd);
						break;
					case 43:
						if (num2 != (uint)(194))
						{
							goto IL_26e9;
						}
						num = 165;
						continue;
					case 223:
						taskCondition_StoryUnlockAchievement = new TaskCondition_StoryUnlockAchievement();
						if (valueCase_ == (ValueOneofCase)(21))
						{
							num = 200;
							continue;
						}
						goto IL_124d;
					case 95:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_ClientActionPlayStory));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionClientActionPlayStory = (Cfg.Task.TaskCondition_ClientActionPlayStory)(taskCondition_ClientActionPlayStory);
						break;
					case 1:
						num = ((num2 == (uint)(146)) ? 154 : 170);
						continue;
					case 138:
						((Cfg.Task.TaskCondition_BattleUseUltimateSkillCnt)(taskCondition_BattleUseUltimateSkillCnt)).MergeFrom((Cfg.Task.TaskCondition_BattleUseUltimateSkillCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUseUltimateSkillCnt));
						goto IL_0e5d;
					case 215:
						taskCondition_UnlockScriptID = new TaskCondition_UnlockScriptID();
						if (valueCase_ == (ValueOneofCase)(50))
						{
							num = 20;
							continue;
						}
						goto IL_0e08;
					case 159:
						taskCondition_DefeatStreamer = new TaskCondition_DefeatStreamer();
						if (valueCase_ == (ValueOneofCase)47)
						{
							num = 55;
							continue;
						}
						goto IL_0f58;
					case 52:
						((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(taskCondition_CultivateTwoCharacterRelationLevel)).MergeFrom((Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateTwoCharacterRelationLevel));
						goto IL_1ae8;
					case 233:
						num = ((num2 != (uint)(50)) ? 235 : 66);
						continue;
					case 76:
						num = ((num2 <= (uint)(26)) ? 221 : 8);
						continue;
					case 105:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_GetStoryInquiryClue));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetStoryInquiryClue = (Cfg.Task.TaskCondition_GetStoryInquiryClue)(taskCondition_GetStoryInquiryClue);
						break;
					case 200:
						((Cfg.Task.TaskCondition_StoryUnlockAchievement)(taskCondition_StoryUnlockAchievement)).MergeFrom((Cfg.Task.TaskCondition_StoryUnlockAchievement)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionStoryUnlockAchievement));
						goto IL_124d;
					case 253:
						num = ((num2 == (uint)(418)) ? 167 : 135);
						continue;
					case 0:
						((Cfg.Task.TaskCondition_UnlockAssistCardCnt)(taskCondition_UnlockAssistCardCnt)).MergeFrom((Cfg.Task.TaskCondition_UnlockAssistCardCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockAssistCardCnt));
						goto IL_2033;
					case 77:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_GloryMemoryBattleTotalWinCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleTotalWinCnt = (Cfg.Task.TaskCondition_GloryMemoryBattleTotalWinCnt)(taskCondition_GloryMemoryBattleTotalWinCnt);
						break;
					case 78:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleOnFieldCharacterCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOnFieldCharacterCnt = (Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(taskCondition_BattleOnFieldCharacterCnt);
						break;
					case 170:
						if (num2 != (uint)(154))
						{
							goto IL_26e9;
						}
						num = 70;
						continue;
					case 243:
						((TaskCondition_CultivateActivateSpecialFrequency)(taskCondition_CultivateActivateSpecialFrequency)).MergeFrom((TaskCondition_CultivateActivateSpecialFrequency)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateActivateSpecialFrequency));
						goto IL_1c8e;
					case 73:
						((Cfg.Task.TaskCondition_CollectPlot)(taskCondition_CollectPlot)).MergeFrom((Cfg.Task.TaskCondition_CollectPlot)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCollectPlot));
						goto IL_0597;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleHealthAmount));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleHealthAmount = (Cfg.Task.TaskCondition_BattleHealthAmount)(taskCondition_BattleHealthAmount);
						break;
					case 186:
						if (num2 != (uint)(26))
						{
							goto IL_26e9;
						}
						num = 23;
						continue;
					case 182:
						num = ((num2 > (uint)(410)) ? 253 : 113);
						continue;
					case 229:
						((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(taskCondition_UpgradeAssistCardLevel)).MergeFrom((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardLevel));
						goto IL_25d5;
					case 189:
						if (num2 != (uint)ExprUtility.Add((-724322651), (724322957)))
						{
							goto IL_26e9;
						}
						num = 60;
						continue;
					case 87:
						((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(taskCondition_BattleRebornCharacterCnt)).MergeFrom((Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleRebornCharacterCnt));
						goto IL_15e4;
					case 49:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_None));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionNone = (Cfg.Task.TaskCondition_None)(taskCondition_None);
						break;
					case 28:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleStalementAmount));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleStalementAmount = (Cfg.Task.TaskCondition_BattleStalementAmount)(taskCondition_BattleStalementAmount);
						break;
					case 81:
						((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(taskCondition_BattleOnlyOneOnFieldCharacter)).MergeFrom((Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOnlyOneOnFieldCharacter));
						goto IL_2837;
					case 154:
						taskCondition_TotalPvpArenaWinCnt = new TaskCondition_TotalPvpArenaWinCnt();
						if (valueCase_ == (ValueOneofCase)18)
						{
							num = 58;
							continue;
						}
						goto IL_1513;
					case 226:
						if (num2 == (uint)(378))
						{
							num = 159;
							continue;
						}
						goto IL_26e9;
					case 64:
						((Cfg.Task.TaskCondition_GloryMemoryCircleStoryEnd)(taskCondition_GloryMemoryCircleStoryEnd)).MergeFrom((Cfg.Task.TaskCondition_GloryMemoryCircleStoryEnd)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryEnd));
						goto IL_2af9;
					case 197:
						taskCondition_CultivateCardCollect = new TaskCondition_CultivateCardCollect();
						if (valueCase_ == (ValueOneofCase)13)
						{
							num = 140;
							continue;
						}
						goto IL_1759;
					case 208:
						if (num2 != (uint)(0x17CF41DD ^ 399458647))
						{
							goto IL_26e9;
						}
						num = 199;
						continue;
					case 206:
						taskCondition_GetVtuberCaptainMemoryCardCnt = new TaskCondition_GetVtuberCaptainMemoryCardCnt();
						if (valueCase_ == (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
						{
							num = 63;
							continue;
						}
						goto IL_20f4;
					case 15:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleOneHitDamageCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOneHitDamageCnt = (Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(taskCondition_BattleOneHitDamageCnt);
						break;
					case 139:
						num = ((num2 != (uint)(258)) ? 38 : 26);
						continue;
					case 115:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_StartPvpArenaCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionStartPvpArenaCnt = (Cfg.Task.TaskCondition_StartPvpArenaCnt)(taskCondition_StartPvpArenaCnt);
						break;
					case 184:
						((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(taskCondition_GetVtuberFavorCnt)).MergeFrom((Cfg.Task.TaskCondition_GetVtuberFavorCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberFavorCnt));
						goto IL_25bd;
					case 8:
						num = ((num2 <= (uint)ExprUtility.Add((-890109571), (890109613))) ? 168 : 233);
						continue;
					case 44:
						taskCondition_CompleteScriptCnt = new TaskCondition_CompleteScriptCnt();
						if (valueCase_ == (ValueOneofCase)(4))
						{
							num = 4;
							continue;
						}
						goto IL_1667;
					case 86:
						num = ((num2 > (uint)ExprUtility.Multiply((1449687789), (-2044524574))) ? 82 : 76);
						continue;
					case 82:
						num = ((num2 <= (uint)82) ? 183 : 220);
						continue;
					case 40:
						num = ((num2 > (uint)ExprUtility.Xor((-1048678979), (-1048679209))) ? 203 : 5);
						continue;
					case 135:
						if (num2 == (uint)(426))
						{
							num = 146;
							continue;
						}
						goto IL_26e9;
					case 129:
						if (num2 != (uint)(338))
						{
							goto IL_26e9;
						}
						num = 232;
						continue;
					case 62:
						taskCondition_CultivateLoseRecoverCnt = new TaskCondition_CultivateLoseRecoverCnt();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-875938825), (1760768908)))
						{
							num = 192;
							continue;
						}
						goto IL_2911;
					case 147:
						((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(taskCondition_BattleOneHitDamageCnt)).MergeFrom((Cfg.Task.TaskCondition_BattleOneHitDamageCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOneHitDamageCnt));
						goto IL_09c6;
					case 236:
						taskCondition_UpgradeAssistCardLevel = new TaskCondition_UpgradeAssistCardLevel();
						if (valueCase_ == (ValueOneofCase)(25))
						{
							num = 229;
							continue;
						}
						goto IL_25d5;
					case 19:
						((Cfg.Task.TaskCondition_StartCultivateScript)(taskCondition_StartCultivateScript)).MergeFrom((Cfg.Task.TaskCondition_StartCultivateScript)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionStartCultivateScript));
						goto IL_2a3f;
					case 5:
						num = ((num2 != (uint)(346)) ? 59 : 13);
						continue;
					case 179:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CultivateLoseRecoverCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateLoseRecoverCnt = (Cfg.Task.TaskCondition_CultivateLoseRecoverCnt)(taskCondition_CultivateLoseRecoverCnt);
						break;
					case 161:
						num = ((num2 <= (uint)(194)) ? 180 : 91);
						continue;
					case 119:
						taskCondition_CultivateTwoCharacterRelationLevel = new TaskCondition_CultivateTwoCharacterRelationLevel();
						if (valueCase_ == (ValueOneofCase)34)
						{
							num = 52;
							continue;
						}
						goto IL_1ae8;
					case 198:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_GetVtuberFavorCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberFavorCnt = (Cfg.Task.TaskCondition_GetVtuberFavorCnt)(taskCondition_GetVtuberFavorCnt);
						break;
					case 228:
						taskCondition_CultivateFirstOverPressure = new TaskCondition_CultivateFirstOverPressure();
						if (valueCase_ == (ValueOneofCase)(29))
						{
							num = 176;
							continue;
						}
						goto IL_1933;
					case 48:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CultivatePointCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivatePointCnt = (Cfg.Task.TaskCondition_CultivatePointCnt)(taskCondition_CultivatePointCnt);
						break;
					case 141:
						taskCondition_StartCultivateScript = new TaskCondition_StartCultivateScript();
						if (valueCase_ == (ValueOneofCase)(12))
						{
							num = 19;
							continue;
						}
						goto IL_2a3f;
					case 39:
						taskCondition_None = new TaskCondition_None();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 35;
							continue;
						}
						goto IL_1323;
					case 237:
						((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(taskCondition_BattleSummonSurvivalCnt)).MergeFrom((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleSummonSurvivalCnt));
						goto IL_16e2;
					case 88:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_UnlockVtuberCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockVtuberCnt = (Cfg.Task.TaskCondition_UnlockVtuberCnt)(taskCondition_UnlockVtuberCnt);
						break;
					case 174:
						num = ((num2 != (uint)314) ? 188 : 10);
						continue;
					case 61:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_GetVtuberFavorLevel));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberFavorLevel = (Cfg.Task.TaskCondition_GetVtuberFavorLevel)(taskCondition_GetVtuberFavorLevel);
						break;
					case 93:
						num = ((num2 == (uint)ExprUtility.Add((-1835968387), (1835968685))) ? 210 : 189);
						continue;
					case 22:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_UnlockAssistCardCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockAssistCardCnt = (Cfg.Task.TaskCondition_UnlockAssistCardCnt)(taskCondition_UnlockAssistCardCnt);
						break;
					case 222:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleUseUltimateSkillCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUseUltimateSkillCnt = (Cfg.Task.TaskCondition_BattleUseUltimateSkillCnt)(taskCondition_BattleUseUltimateSkillCnt);
						break;
					case 29:
						num = ((num2 > (uint)282) ? 185 : 224);
						continue;
					case 31:
						((Cfg.Task.TaskCondition_BattleHealthAmount)(taskCondition_BattleHealthAmount)).MergeFrom((Cfg.Task.TaskCondition_BattleHealthAmount)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleHealthAmount));
						goto IL_23d4;
					case 27:
						taskCondition_BattleVtypeDungeonCnt = new TaskCondition_BattleVtypeDungeonCnt();
						if (valueCase_ == (ValueOneofCase)(46))
						{
							num = 150;
							continue;
						}
						goto IL_130b;
					case 221:
						num = ((num2 != (uint)(10)) ? 152 : 39);
						continue;
					case 70:
						taskCondition_TotalPvpArenaCharactorWinCnt = new TaskCondition_TotalPvpArenaCharactorWinCnt();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-603827156), (603827175)))
						{
							num = 21;
							continue;
						}
						goto IL_1a5e;
					case 164:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleRebornCharacterCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleRebornCharacterCnt = (Cfg.Task.TaskCondition_BattleRebornCharacterCnt)(taskCondition_BattleRebornCharacterCnt);
						break;
					case 120:
						taskCondition_GloryMemoryBattleContinueWinCnt = new TaskCondition_GloryMemoryBattleContinueWinCnt();
						if (valueCase_ == (ValueOneofCase)(54))
						{
							num = 17;
							continue;
						}
						goto IL_1719;
					case 177:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleUsePauseCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUsePauseCnt = (Cfg.Task.TaskCondition_BattleUsePauseCnt)(taskCondition_BattleUsePauseCnt);
						break;
					case 187:
						num = ((num2 > (uint)(322)) ? 231 : 174);
						continue;
					case 127:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_TotalPvpArenaCharactorWinCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionTotalPvpArenaCharactorWinCnt = (TaskCondition_TotalPvpArenaCharactorWinCnt)(taskCondition_TotalPvpArenaCharactorWinCnt);
						break;
					case 113:
						num = ((num2 == (uint)ExprUtility.Add((1638725381), (-1638724979))) ? 215 : 107);
						continue;
					case 165:
						taskCondition_UnlockAssistCardCnt = new TaskCondition_UnlockAssistCardCnt();
						if (valueCase_ == (ValueOneofCase)(24))
						{
							num = 0;
							continue;
						}
						goto IL_2033;
					case 150:
						((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(taskCondition_BattleVtypeDungeonCnt)).MergeFrom((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleVtypeDungeonCnt));
						goto IL_130b;
					case 55:
						((Cfg.Task.TaskCondition_DefeatStreamer)(taskCondition_DefeatStreamer)).MergeFrom((Cfg.Task.TaskCondition_DefeatStreamer)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionDefeatStreamer));
						goto IL_0f58;
					case 12:
						((Cfg.Task.TaskCondition_GetItemCnt)(taskCondition_GetItemCnt)).MergeFrom((Cfg.Task.TaskCondition_GetItemCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetItemCnt));
						goto IL_121d;
					case 66:
						taskCondition_DungeonWinCnt = new TaskCondition_DungeonWinCnt();
						if (valueCase_ == (ValueOneofCase)6)
						{
							num = 240;
							continue;
						}
						goto IL_2b11;
					case 57:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleSubKeyEnoughValue));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleSubKeyEnoughValue = (Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(taskCondition_BattleSubKeyEnoughValue);
						break;
					case 41:
						num = ((num2 > (uint)ExprUtility.Xor((-481641651), (-481641513))) ? 3 : 1);
						continue;
					case 109:
						taskCondition_GloryMemory = new TaskCondition_GloryMemory();
						if (valueCase_ == (ValueOneofCase)57)
						{
							num = 248;
							continue;
						}
						goto IL_06ea;
					case 2:
						((Cfg.Task.TaskCondition_ScriptRefreshShopCnt)(taskCondition_ScriptRefreshShopCnt)).MergeFrom((Cfg.Task.TaskCondition_ScriptRefreshShopCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionScriptRefreshShopCnt));
						goto IL_1ed6;
					case 204:
						if (num2 != (uint)98)
						{
							goto IL_26e9;
						}
						num = 141;
						continue;
					case 219:
						if (num2 == (uint)(114))
						{
							num = 67;
							continue;
						}
						goto IL_26e9;
					case 195:
						taskCondition_BattleUsePauseCnt = new TaskCondition_BattleUsePauseCnt();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-1712765078), (1712765111)))
						{
							num = 16;
							continue;
						}
						goto IL_2226;
					case 118:
						((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(taskCondition_BattleOnFieldCharacterCnt)).MergeFrom((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOnFieldCharacterCnt));
						goto IL_05cb;
					case 30:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_GetItemCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetItemCnt = (Cfg.Task.TaskCondition_GetItemCnt)(taskCondition_GetItemCnt);
						break;
					case 145:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_UpgradeAssistCardLevel));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardLevel = (Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(taskCondition_UpgradeAssistCardLevel);
						break;
					case 21:
						((TaskCondition_TotalPvpArenaCharactorWinCnt)(taskCondition_TotalPvpArenaCharactorWinCnt)).MergeFrom((TaskCondition_TotalPvpArenaCharactorWinCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionTotalPvpArenaCharactorWinCnt));
						goto IL_1a5e;
					case 144:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CultivateActivateSpecialFrequency));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateActivateSpecialFrequency = (TaskCondition_CultivateActivateSpecialFrequency)(taskCondition_CultivateActivateSpecialFrequency);
						break;
					case 162:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CultivateBuyCardCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateBuyCardCnt = (Cfg.Task.TaskCondition_CultivateBuyCardCnt)(taskCondition_CultivateBuyCardCnt);
						break;
					case 251:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_DungeonWinCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionDungeonWinCnt = (Cfg.Task.TaskCondition_DungeonWinCnt)(taskCondition_DungeonWinCnt);
						break;
					case 42:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 245;
							continue;
						}
						return;
					case 246:
						((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(taskCondition_GetStoryInquiryTarget)).MergeFrom((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetStoryInquiryTarget));
						goto IL_2a14;
					case 122:
						if (num2 != (uint)(442))
						{
							goto IL_26e9;
						}
						num = 125;
						continue;
					case 230:
						taskCondition_GetVtuberFavorLevel = new TaskCondition_GetVtuberFavorLevel();
						if (valueCase_ == (ValueOneofCase)5)
						{
							num = 53;
							continue;
						}
						goto IL_0dd8;
					case 9:
						if (num2 != (uint)(226))
						{
							goto IL_26e9;
						}
						num = 216;
						continue;
					case 134:
						((Cfg.Task.TaskCondition_FinishScriptResultIDs)(taskCondition_FinishScriptResultIDs)).MergeFrom((Cfg.Task.TaskCondition_FinishScriptResultIDs)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionFinishScriptResultIDs));
						goto IL_0fec;
					case 194:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_ScriptRefreshShopCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionScriptRefreshShopCnt = (Cfg.Task.TaskCondition_ScriptRefreshShopCnt)(taskCondition_ScriptRefreshShopCnt);
						break;
					case 183:
						num = ((num2 == (uint)66) ? 34 : 172);
						continue;
					case 91:
						num = ((num2 <= (uint)(210)) ? 196 : 36);
						continue;
					case 51:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_StartCultivateScript));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionStartCultivateScript = (Cfg.Task.TaskCondition_StartCultivateScript)(taskCondition_StartCultivateScript);
						break;
					case 192:
						((Cfg.Task.TaskCondition_CultivateLoseRecoverCnt)(taskCondition_CultivateLoseRecoverCnt)).MergeFrom((Cfg.Task.TaskCondition_CultivateLoseRecoverCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateLoseRecoverCnt));
						goto IL_2911;
					case 155:
						num = ((num2 > (uint)(426)) ? 80 : 182);
						continue;
					case 210:
						taskCondition_BattleTeamDamageTaken = new TaskCondition_BattleTeamDamageTaken();
						if (valueCase_ == (ValueOneofCase)37)
						{
							num = 249;
							continue;
						}
						goto IL_28bb;
					case 16:
						((Cfg.Task.TaskCondition_BattleUsePauseCnt)(taskCondition_BattleUsePauseCnt)).MergeFrom((Cfg.Task.TaskCondition_BattleUsePauseCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUsePauseCnt));
						goto IL_2226;
					case 72:
						((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(taskCondition_BattleVtypeUltimateSkillCnt)).MergeFrom((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleVtypeUltimateSkillCnt));
						goto IL_04ad;
					case 83:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleUseTacticCardCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUseTacticCardCnt = (TaskCondition_BattleUseTacticCardCnt)(taskCondition_BattleUseTacticCardCnt);
						break;
					case 92:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_GetVtuberCaptainMemoryCardCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberCaptainMemoryCardCnt = (Cfg.Task.TaskCondition_GetVtuberCaptainMemoryCardCnt)(taskCondition_GetVtuberCaptainMemoryCardCnt);
						break;
					case 125:
						taskCondition_GloryMemoryCircleStoryPass = new TaskCondition_GloryMemoryCircleStoryPass();
						if (valueCase_ == (ValueOneofCase)55)
						{
							num = 24;
							continue;
						}
						goto IL_1507;
					case 11:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleOneRoundDodgeCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOneRoundDodgeCnt = (Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(taskCondition_BattleOneRoundDodgeCnt);
						break;
					case 32:
						((Cfg.Task.TaskCondition_GetStoryInquiryClue)(taskCondition_GetStoryInquiryClue)).MergeFrom((Cfg.Task.TaskCondition_GetStoryInquiryClue)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetStoryInquiryClue));
						goto IL_0e51;
					case 110:
						taskCondition_BattleOneRoundDodgeCnt = new TaskCondition_BattleOneRoundDodgeCnt();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1468429859), (1466438143)))
						{
							num = 103;
							continue;
						}
						goto IL_142c;
					case 14:
						taskCondition_DungeonResultCnt = new TaskCondition_DungeonResultCnt();
						if (valueCase_ == (ValueOneofCase)7)
						{
							num = 213;
							continue;
						}
						goto IL_073a;
					case 196:
						num = ((num2 == (uint)202) ? 236 : 181);
						continue;
					case 181:
						if (num2 != (uint)ExprUtility.Multiply((-1880000955), (1940949930)))
						{
							goto IL_26e9;
						}
						num = 114;
						continue;
					case 190:
						taskCondition_GetStoryInquiryTarget = new TaskCondition_GetStoryInquiryTarget();
						if (valueCase_ == (ValueOneofCase)23)
						{
							num = 246;
							continue;
						}
						goto IL_2a14;
					case 112:
						if (num2 == (uint)282)
						{
							num = 110;
							continue;
						}
						goto IL_26e9;
					case 180:
						num = ((num2 == (uint)ExprUtility.Add((-1325544667), (1325544845))) ? 126 : 50);
						continue;
					case 140:
						((Cfg.Task.TaskCondition_CultivateCardCollect)(taskCondition_CultivateCardCollect)).MergeFrom((Cfg.Task.TaskCondition_CultivateCardCollect)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateCardCollect));
						goto IL_1759;
					case 166:
						num = ((num2 != (uint)106) ? 219 : 197);
						continue;
					case 156:
						if (num2 != (uint)(42))
						{
							goto IL_26e9;
						}
						num = 230;
						continue;
					case 207:
						taskCondition_BattleUseUltimateSkillCnt = new TaskCondition_BattleUseUltimateSkillCnt();
						if (valueCase_ == (ValueOneofCase)(31))
						{
							num = 138;
							continue;
						}
						goto IL_0e5d;
					case 106:
						num = ((num2 != (uint)(290)) ? 93 : 104);
						continue;
					case 158:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_StoryUnlockAchievement));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionStoryUnlockAchievement = (Cfg.Task.TaskCondition_StoryUnlockAchievement)(taskCondition_StoryUnlockAchievement);
						break;
					case 50:
						num = ((num2 == (uint)186) ? 190 : 43);
						continue;
					case 59:
						num = ((num2 != (uint)354) ? 108 : 121);
						continue;
					case 54:
						taskCondition_BattleHealthAmount = new TaskCondition_BattleHealthAmount();
						if (valueCase_ == (ValueOneofCase)(40))
						{
							num = 31;
							continue;
						}
						goto IL_23d4;
					case 60:
						taskCondition_BattleOnFieldCharacterCnt = new TaskCondition_BattleOnFieldCharacterCnt();
						if (valueCase_ == (ValueOneofCase)38)
						{
							num = 118;
							continue;
						}
						goto IL_05cb;
					case 17:
						((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(taskCondition_GloryMemoryBattleContinueWinCnt)).MergeFrom((Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleContinueWinCnt));
						goto IL_1719;
					case 178:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleVtypeUltimateSkillCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleVtypeUltimateSkillCnt = (Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(taskCondition_BattleVtypeUltimateSkillCnt);
						break;
					case 116:
						num = ((num2 != (uint)90) ? 204 : 124);
						continue;
					case 240:
						((Cfg.Task.TaskCondition_DungeonWinCnt)(taskCondition_DungeonWinCnt)).MergeFrom((Cfg.Task.TaskCondition_DungeonWinCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionDungeonWinCnt));
						goto IL_2b11;
					case 238:
						((Cfg.Task.TaskCondition_StartPvpArenaCnt)(taskCondition_StartPvpArenaCnt)).MergeFrom((Cfg.Task.TaskCondition_StartPvpArenaCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionStartPvpArenaCnt));
						goto IL_22a7;
					case 241:
						if (num2 != (uint)(394))
						{
							goto IL_26e9;
						}
						num = 225;
						continue;
					case 201:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_UnlockScriptID));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockScriptID = (Cfg.Task.TaskCondition_UnlockScriptID)(taskCondition_UnlockScriptID);
						break;
					case 67:
						taskCondition_GetVtuberFavorCnt = new TaskCondition_GetVtuberFavorCnt();
						if (valueCase_ == (ValueOneofCase)(14))
						{
							num = 184;
							continue;
						}
						goto IL_25bd;
					case 172:
						num = ((num2 != (uint)(0x21E7AF9D ^ 568831959)) ? 45 : 101);
						continue;
					case 248:
						((TaskCondition_GloryMemory)(taskCondition_GloryMemory)).MergeFrom((TaskCondition_GloryMemory)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemory));
						goto IL_06ea;
					case 232:
						taskCondition_BattleRebornCharacterCnt = new TaskCondition_BattleRebornCharacterCnt();
						if (valueCase_ == (ValueOneofCase)(42))
						{
							num = 87;
							continue;
						}
						goto IL_15e4;
					case 84:
						taskCondition_BattleSubKeyEnoughValue = new TaskCondition_BattleSubKeyEnoughValue();
						if (valueCase_ == (ValueOneofCase)(41))
						{
							num = 33;
							continue;
						}
						goto IL_1169;
					case 3:
						num = ((num2 != (uint)162) ? 18 : 62);
						continue;
					case 176:
						((Cfg.Task.TaskCondition_CultivateFirstOverPressure)(taskCondition_CultivateFirstOverPressure)).MergeFrom((Cfg.Task.TaskCondition_CultivateFirstOverPressure)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateFirstOverPressure));
						goto IL_1933;
					case 249:
						((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(taskCondition_BattleTeamDamageTaken)).MergeFrom((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleTeamDamageTaken));
						goto IL_28bb;
					case 212:
						((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(taskCondition_UnlockVtuberAndStar)).MergeFrom((Cfg.Task.TaskCondition_UnlockVtuberAndStar)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockVtuberAndStar));
						goto IL_1ebe;
					case 101:
						taskCondition_GetItemCnt = new TaskCondition_GetItemCnt();
						if (valueCase_ == (ValueOneofCase)9)
						{
							num = 12;
							continue;
						}
						goto IL_121d;
					case 242:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CultivateActivateFrequency));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateActivateFrequency = (TaskCondition_CultivateActivateFrequency)(taskCondition_CultivateActivateFrequency);
						break;
					case 102:
						if (num2 != (uint)250)
						{
							goto IL_26e9;
						}
						num = 207;
						continue;
					case 167:
						taskCondition_GloryMemoryTower = new TaskCondition_GloryMemoryTower();
						if (valueCase_ == (ValueOneofCase)(52))
						{
							num = 136;
							continue;
						}
						goto IL_11f2;
					case 124:
						taskCondition_InheritCultivateCard = new TaskCondition_InheritCultivateCard();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1698596379), (-1555418321)))
						{
							num = 123;
							continue;
						}
						goto IL_0c27;
					case 152:
						num = ((num2 == (uint)18) ? 239 : 186);
						continue;
					case 94:
						num = ((num2 <= (uint)266) ? 139 : 252);
						continue;
					case 128:
						num = ((num2 != (uint)ExprUtility.Xor((-420831899), (-420831849))) ? 102 : 191);
						continue;
					case 234:
						((TaskCondition_CultivateActivateFrequency)(taskCondition_CultivateActivateFrequency)).MergeFrom((TaskCondition_CultivateActivateFrequency)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateActivateFrequency));
						goto IL_1ab4;
					case 131:
						taskCondition_ScriptRefreshShopCnt = new TaskCondition_ScriptRefreshShopCnt();
						if (valueCase_ == (ValueOneofCase)(10))
						{
							num = 2;
							continue;
						}
						goto IL_1ed6;
					case 37:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_InheritCultivateCard));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionInheritCultivateCard = (Cfg.Task.TaskCondition_InheritCultivateCard)(taskCondition_InheritCultivateCard);
						break;
					case 68:
						taskCondition_CultivatePointCnt = new TaskCondition_CultivatePointCnt();
						if (valueCase_ == (ValueOneofCase)(0x663CB294 ^ 1715253903))
						{
							num = 153;
							continue;
						}
						goto IL_0712;
					case 47:
						num = ((num2 <= (uint)(0x17CF41DD ^ 399458647)) ? 171 : 41);
						continue;
					case 98:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CompleteScriptCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionCompleteScriptCnt = (Cfg.Task.TaskCondition_CompleteScriptCnt)(taskCondition_CompleteScriptCnt);
						break;
					case 244:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_TotalPvpArenaWinCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionTotalPvpArenaWinCnt = (Cfg.Task.TaskCondition_TotalPvpArenaWinCnt)(taskCondition_TotalPvpArenaWinCnt);
						break;
					case 217:
						num = ((num2 <= (uint)ExprUtility.Multiply((868736453), (2025853738))) ? 29 : 56);
						continue;
					case 213:
						((Cfg.Task.TaskCondition_DungeonResultCnt)(taskCondition_DungeonResultCnt)).MergeFrom((Cfg.Task.TaskCondition_DungeonResultCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionDungeonResultCnt));
						goto IL_073a;
					case 20:
						((Cfg.Task.TaskCondition_UnlockScriptID)(taskCondition_UnlockScriptID)).MergeFrom((Cfg.Task.TaskCondition_UnlockScriptID)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockScriptID));
						goto IL_0e08;
					case 169:
						num = ((num2 <= (uint)(114)) ? 86 : 90);
						continue;
					case 97:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleOnlyOneOnFieldCharacter));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOnlyOneOnFieldCharacter = (Cfg.Task.TaskCondition_BattleOnlyOneOnFieldCharacter)(taskCondition_BattleOnlyOneOnFieldCharacter);
						break;
					case 74:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_UnlockVtuberAndStar));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockVtuberAndStar = (Cfg.Task.TaskCondition_UnlockVtuberAndStar)(taskCondition_UnlockVtuberAndStar);
						break;
					case 24:
						((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(taskCondition_GloryMemoryCircleStoryPass)).MergeFrom((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryPass));
						goto IL_1507;
					case 23:
						taskCondition_UnlockVtuberCnt = new TaskCondition_UnlockVtuberCnt();
						if (valueCase_ == (ValueOneofCase)3)
						{
							num = 247;
							continue;
						}
						goto IL_08b7;
					case 199:
						taskCondition_StartPvpArenaCnt = new TaskCondition_StartPvpArenaCnt();
						if (valueCase_ == (ValueOneofCase)17)
						{
							num = 238;
							continue;
						}
						goto IL_22a7;
					case 149:
						num = ((num2 == (uint)(434)) ? 120 : 122);
						continue;
					case 163:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CultivateResultLevel));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateResultLevel = (Cfg.Task.TaskCondition_CultivateResultLevel)(taskCondition_CultivateResultLevel);
						break;
					case 65:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleVtypeDungeonCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleVtypeDungeonCnt = (Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(taskCondition_BattleVtypeDungeonCnt);
						break;
					case 100:
						num = ((num2 != (uint)450) ? 173 : 175);
						continue;
					case 203:
						num = ((num2 > (uint)ExprUtility.Xor((1291167533), (1291167319))) ? 250 : 46);
						continue;
					case 13:
						taskCondition_BattleSummonSurvivalCnt = new TaskCondition_BattleSummonSurvivalCnt();
						if (valueCase_ == (ValueOneofCase)(43))
						{
							num = 237;
							continue;
						}
						goto IL_16e2;
					case 35:
						((Cfg.Task.TaskCondition_None)(taskCondition_None)).MergeFrom((Cfg.Task.TaskCondition_None)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionNone));
						goto IL_1323;
					case 89:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CollectPlot));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionCollectPlot = (Cfg.Task.TaskCondition_CollectPlot)(taskCondition_CollectPlot);
						break;
					case 117:
						((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(taskCondition_CultivateBuyCardCnt)).MergeFrom((Cfg.Task.TaskCondition_CultivateBuyCardCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateBuyCardCnt));
						goto IL_2371;
					case 227:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleTeamDamageTaken));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleTeamDamageTaken = (Cfg.Task.TaskCondition_BattleTeamDamageTaken)(taskCondition_BattleTeamDamageTaken);
						break;
					case 146:
						taskCondition_GloryMemoryBattleTotalWinCnt = new TaskCondition_GloryMemoryBattleTotalWinCnt();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-913963586), (-913963637)))
						{
							num = 209;
							continue;
						}
						goto IL_0fe0;
					case 126:
						taskCondition_GetStoryInquiryClue = new TaskCondition_GetStoryInquiryClue();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1705688535), (-2088206810)))
						{
							num = 32;
							continue;
						}
						goto IL_0e51;
					case 218:
						((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(taskCondition_UpgradeAssistCardStar)).MergeFrom((Cfg.Task.TaskCondition_UpgradeAssistCardStar)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardStar));
						goto IL_1287;
					case 33:
						((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(taskCondition_BattleSubKeyEnoughValue)).MergeFrom((Cfg.Task.TaskCondition_BattleSubKeyEnoughValue)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleSubKeyEnoughValue));
						goto IL_1169;
					case 132:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_GloryMemory));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemory = (TaskCondition_GloryMemory)(taskCondition_GloryMemory);
						break;
					case 137:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CultivateTwoCharacterRelationLevel));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivateTwoCharacterRelationLevel = (Cfg.Task.TaskCondition_CultivateTwoCharacterRelationLevel)(taskCondition_CultivateTwoCharacterRelationLevel);
						break;
					case 114:
						taskCondition_UpgradeAssistCardStar = new TaskCondition_UpgradeAssistCardStar();
						if (valueCase_ == (ValueOneofCase)(26))
						{
							num = 218;
							continue;
						}
						goto IL_1287;
					case 69:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_GloryMemoryBattleContinueWinCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleContinueWinCnt = (Cfg.Task.TaskCondition_GloryMemoryBattleContinueWinCnt)(taskCondition_GloryMemoryBattleContinueWinCnt);
						break;
					case 173:
						if (num2 == (uint)458)
						{
							num = 109;
							continue;
						}
						goto IL_26e9;
					case 247:
						((Cfg.Task.TaskCondition_UnlockVtuberCnt)(taskCondition_UnlockVtuberCnt)).MergeFrom((Cfg.Task.TaskCondition_UnlockVtuberCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionUnlockVtuberCnt));
						goto IL_08b7;
					case 103:
						((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(taskCondition_BattleOneRoundDodgeCnt)).MergeFrom((Cfg.Task.TaskCondition_BattleOneRoundDodgeCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleOneRoundDodgeCnt));
						goto IL_142c;
					case 85:
						taskCondition_CollectPlot = new TaskCondition_CollectPlot();
						if (valueCase_ == (ValueOneofCase)(2107430259 ^ 0x7D9CD543))
						{
							num = 73;
							continue;
						}
						goto IL_0597;
					case 231:
						num = ((num2 != (uint)330) ? 129 : 84);
						continue;
					case 108:
						if (num2 != (uint)(362))
						{
							goto IL_26e9;
						}
						num = 79;
						continue;
					case 26:
						taskCondition_BattleUseTacticCardCnt = new TaskCondition_BattleUseTacticCardCnt();
						if (valueCase_ == (ValueOneofCase)32)
						{
							num = 6;
							continue;
						}
						goto IL_2b85;
					default:
						num = ((num2 > (uint)(226)) ? 217 : 169);
						continue;
					case 142:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_DungeonResultCnt));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionDungeonResultCnt = (Cfg.Task.TaskCondition_DungeonResultCnt)(taskCondition_DungeonResultCnt);
						break;
					case 104:
						taskCondition_BattleOneHitDamageCnt = new TaskCondition_BattleOneHitDamageCnt();
						if (valueCase_ == (ValueOneofCase)36)
						{
							num = 147;
							continue;
						}
						goto IL_09c6;
					case 239:
						taskCondition_UnlockVtuberAndStar = new TaskCondition_UnlockVtuberAndStar();
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 212;
							continue;
						}
						goto IL_1ebe;
					case 36:
						num = ((num2 != (uint)(218)) ? 9 : 68);
						continue;
					case 168:
						num = ((num2 != (uint)34) ? 156 : 44);
						continue;
					case 53:
						((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(taskCondition_GetVtuberFavorLevel)).MergeFrom((Cfg.Task.TaskCondition_GetVtuberFavorLevel)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetVtuberFavorLevel));
						goto IL_0dd8;
					case 111:
						taskCondition_CultivateBuyCardCnt = new TaskCondition_CultivateBuyCardCnt();
						if (valueCase_ == (ValueOneofCase)16)
						{
							num = 117;
							continue;
						}
						goto IL_2371;
					case 214:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_FinishScriptResultIDs));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionFinishScriptResultIDs = (Cfg.Task.TaskCondition_FinishScriptResultIDs)(taskCondition_FinishScriptResultIDs);
						break;
					case 148:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_GetStoryInquiryTarget));
						((Cfg.Task.TaskConditionBase)(this)).TaskConditionGetStoryInquiryTarget = (Cfg.Task.TaskCondition_GetStoryInquiryTarget)(taskCondition_GetStoryInquiryTarget);
						break;
					case 4:
						((Cfg.Task.TaskCondition_CompleteScriptCnt)(taskCondition_CompleteScriptCnt)).MergeFrom((Cfg.Task.TaskCondition_CompleteScriptCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCompleteScriptCnt));
						goto IL_1667;
					case 79:
						taskCondition_BattleVtypeUltimateSkillCnt = new TaskCondition_BattleVtypeUltimateSkillCnt();
						if (valueCase_ == (ValueOneofCase)(45))
						{
							num = 72;
							continue;
						}
						goto IL_04ad;
					case 171:
						num = ((num2 == (uint)ExprUtility.Add((-2075063251), (2075063373))) ? 206 : 205);
						continue;
					case 133:
						((Cfg.Task.TaskCondition_BattleStalementAmount)(taskCondition_BattleStalementAmount)).MergeFrom((Cfg.Task.TaskCondition_BattleStalementAmount)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleStalementAmount));
						goto IL_2568;
					case 153:
						((Cfg.Task.TaskCondition_CultivatePointCnt)(taskCondition_CultivatePointCnt)).MergeFrom((Cfg.Task.TaskCondition_CultivatePointCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionCultivatePointCnt));
						goto IL_0712;
					case 6:
						((TaskCondition_BattleUseTacticCardCnt)(taskCondition_BattleUseTacticCardCnt)).MergeFrom((TaskCondition_BattleUseTacticCardCnt)(((Cfg.Task.TaskConditionBase)(this)).TaskConditionBattleUseTacticCardCnt));
						goto IL_2b85;
					case 252:
						num = ((num2 == (uint)(274)) ? 119 : 112);
						continue;
					case 46:
						num = ((num2 != (uint)370) ? 226 : 27);
						continue;
					case 25:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_DefeatStreamer));
							((Cfg.Task.TaskConditionBase)(this)).TaskConditionDefeatStreamer = (Cfg.Task.TaskCondition_DefeatStreamer)(taskCondition_DefeatStreamer);
							break;
						}
						IL_1499:
						num = 95;
						continue;
						IL_2a3f:
						num = 51;
						continue;
						IL_09c6:
						num = 15;
						continue;
						IL_2b85:
						num = 83;
						continue;
						IL_2911:
						num = 179;
						continue;
						IL_1287:
						num = 202;
						continue;
						IL_2371:
						num = 162;
						continue;
						IL_11f2:
						num = 151;
						continue;
						IL_0c27:
						num = 37;
						continue;
						IL_0fec:
						num = 214;
						continue;
						IL_08b7:
						num = 88;
						continue;
						IL_1667:
						num = 98;
						continue;
						IL_25bd:
						num = 198;
						continue;
						IL_0712:
						num = 48;
						continue;
						IL_08ab:
						num = 163;
						continue;
						IL_1c8e:
						num = 144;
						continue;
						IL_1759:
						num = 130;
						continue;
						IL_1ebe:
						num = 74;
						continue;
						IL_1169:
						num = 57;
						continue;
						IL_1ab4:
						num = 242;
						continue;
						IL_22a7:
						num = 115;
						continue;
						IL_15e4:
						num = 164;
						continue;
						IL_25d5:
						num = 145;
						continue;
						IL_1513:
						num = 244;
						continue;
						IL_0597:
						num = 89;
						continue;
						IL_2af9:
						num = 160;
						continue;
						IL_2033:
						num = 22;
						continue;
						IL_073a:
						num = 142;
						continue;
						IL_142c:
						num = 11;
						continue;
						IL_0e51:
						num = 105;
						continue;
						IL_20f4:
						num = 92;
						continue;
						IL_1507:
						num = 71;
						continue;
						IL_04ad:
						num = 178;
						continue;
						IL_28bb:
						num = 227;
						continue;
						IL_2568:
						num = 28;
						continue;
						IL_0fe0:
						num = 77;
						continue;
						IL_0dd8:
						num = 61;
						continue;
						IL_1ae8:
						num = 137;
						continue;
						IL_2a14:
						num = 148;
						continue;
						IL_05cb:
						num = 78;
						continue;
						IL_2226:
						num = 177;
						continue;
						IL_0f58:
						num = 25;
						continue;
						IL_1ed6:
						num = 194;
						continue;
						IL_06ea:
						num = 132;
						continue;
						IL_0e08:
						num = 201;
						continue;
						IL_0e5d:
						num = 222;
						continue;
						IL_2b11:
						num = 251;
						continue;
						IL_121d:
						num = 30;
						continue;
						IL_1719:
						num = 69;
						continue;
						IL_124d:
						num = 158;
						continue;
						IL_1a5e:
						num = 127;
						continue;
						IL_130b:
						num = 65;
						continue;
						IL_23d4:
						num = 7;
						continue;
						IL_26e9:
						num = 75;
						continue;
						IL_16e2:
						num = 96;
						continue;
						IL_1323:
						num = 49;
						continue;
						IL_2837:
						num = 97;
						continue;
						IL_1933:
						num = 143;
						continue;
					}
					break;
				}
			}
		}
	}
}
