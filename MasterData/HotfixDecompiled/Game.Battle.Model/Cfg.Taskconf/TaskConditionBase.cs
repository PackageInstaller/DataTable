namespace Cfg.Taskconf
{
	public sealed class TaskConditionBase : IMessage<TaskConditionBase>, IMessage, IEquatable<TaskConditionBase>, IDeepCloneable<TaskConditionBase>, IBufferMessage
	{
		public enum ValueOneofCase
		{
			None = 0,
			TaskConditionBattleOnlyOneOnFieldCharacter = 40,
			TaskConditionIpUltimateSkillCnt = 81,
			TaskConditionDungeonWinCnt = 6,
			TaskConditionGloryMemoryCircleStoryEnd = 56,
			TaskConditionGetVtuberFavorLevel = 5,
			TaskConditionCompleteBattle = 69,
			TaskConditionBattleWinWithExactVTypeStyle = 97,
			TaskConditionVtuberChallengeCount = 102,
			TaskConditionCompleteDifficultyScript = 65,
			TaskConditionUsedIPIDFinshScript = 68,
			TaskConditionSendStreamerLetter = 77,
			TaskConditionCultivateLoseRecoverCnt = 19,
			TaskConditionVtuberChallengeUltimateSkillCnt = 105,
			TaskConditionPlayerLevel = 98,
			TaskConditionBattleSubKeyACC = 95,
			TaskConditionBattleSubKeyGTE = 94,
			TaskConditionVtuberChallengeAllSumDamage = 104,
			TaskConditionTeamNum = 59,
			TaskConditionScriptSettleCellBoxStar = 93,
			TaskConditionCoachPassNum = 87,
			TaskConditionClientActionScriptUnlockPresent = 50,
			TaskConditionInheritCultivateCard = 11,
			TaskConditionVtuberStar = 86,
			TaskConditionBattleStalementAmount = 35,
			TaskConditionCultivateFirstOverPressure = 27,
			TaskConditionDefeatStreamer = 43,
			TaskConditionActBlessLike = 100,
			TaskConditionBattleSummonSurvivalCnt = 39,
			TaskConditionClientActionPlayStory = 47,
			TaskConditionBattleSubKeyUniqueIPID = 96,
			TaskConditionBattleVtypeUltimateSkillCnt = 41,
			TaskConditionStartPVP = 101,
			TaskConditionCultivateResultLevelRecord = 111,
			TaskConditionVtuberChallengePassAllVtuber = 73,
			TaskConditionCompletePvpArenaTimes = 110,
			TaskConditionCultivatePointCnt = 26,
			TaskConditionShopBuyCard = 63,
			TaskConditionBombPressure = 67,
			TaskConditionCardLevel = 91,
			TaskConditionBattleUseUltimateSkillCnt = 28,
			TaskConditionWatchReturnGiftStory = 108,
			TaskConditionTeamScore = 61,
			TaskConditionFinishInquiryPreTaskNum = 58,
			TaskConditionGetVtuberCaptainMemoryCardCnt = 15,
			TaskConditionUnlockCoachPrivilegeNum = 78,
			TaskConditionUpgradeAssistCardStar = 25,
			TaskConditionDungeonResultCnt = 7,
			TaskConditionStoryUnlockAchievement = 20,
			TaskConditionCultivateResultLevel = 8,
			TaskConditionCultivateTwoCharacterRelationLevel = 30,
			TaskConditionBattleVtypeDungeonCnt = 42,
			TaskConditionCollectPlot = 44,
			TaskConditionUseItem = 76,
			TaskConditionStartPvpLadderCnt = 83,
			TaskConditionGloryMemoryBattleContinueWinCnt = 54,
			TaskConditionBattleRebornCharacterCnt = 38,
			TaskConditionVtuberChallengeGlobalPassCnt = 72,
			TaskConditionCultivateRating = 60,
			TaskConditionFinishScriptResultIDs = 46,
			TaskConditionBattleOneHitDamageCnt = 32,
			TaskConditionEquipAssist = 90,
			TaskConditionStartPvpArenaCnt = 17,
			TaskConditionGetStoryInquiryClue = 21,
			TaskConditionStartCultivateScript = 12,
			TaskConditionFollowNum = 85,
			TaskConditionActLoginDay = 71,
			TaskConditionUsedCardCommonBattle = 64,
			TaskConditionUnlockVtuberCnt = 3,
			TaskConditionVtuberChallengeSpecifiedCount = 106,
			TaskConditionBattleTeamDamageTaken = 33,
			TaskConditionClientActionFunctionUnlockPresent = 49,
			TaskConditionCompleteCultivate = 66,
			TaskConditionBattleOnFieldCharacterCnt = 34,
			TaskConditionVtuberChallengeWinCount = 103,
			TaskConditionSettleScript = 82,
			TaskConditionFinishInquiryTask = 80,
			TaskConditionVtuberChallengeFinalBoss = 74,
			TaskConditionClientActionGuide = 48,
			TaskConditionBattleUsePauseCnt = 29,
			TaskConditionGloryMemoryMvpCnt = 57,
			TaskConditionGloryMemoryCircleStoryPass = 55,
			TaskConditionGetItemCnt = 9,
			TaskConditionNone = 1,
			TaskConditionVtuberChallengeSpecifiedWinCount = 107,
			TaskConditionGloryMemoryGrade = 84,
			TaskConditionGloryMemoryTower = 52,
			TaskConditionGetStoryInquiryTarget = 22,
			TaskConditionCompleteScriptCnt = 4,
			TaskConditionUnlockCoachPrivilege = 79,
			TaskConditionStatusCharacterPressure = 70,
			TaskConditionCultivateBuyCardCnt = 16,
			TaskConditionCompleteCumulativeCultivate = 62,
			TaskConditionUnlockScriptID = 45,
			TaskConditionWillPowerNum = 88,
			TaskConditionUnlockVtuberAndStar = 2,
			TaskConditionParticipateCoach = 99,
			TaskConditionTotalPvpArenaWinCnt = 18,
			TaskConditionUnlockBattleVtypeStyle = 92,
			TaskConditionUpgradeAssistCardLevel = 24,
			TaskConditionBattleHealthAmount = 36,
			TaskConditionCultivateCardCollect = 13,
			TaskConditionFinishNewBieGuideidList = 51,
			TaskConditionGloryMemoryBattleTotalWinCnt = 53,
			TaskConditionBattleSubKeyEnoughValue = 37,
			TaskConditionCellBoxUnlockGrid = 89,
			TaskConditionBattleOneRoundDodgeCnt = 31,
			TaskConditionBoardStarNum = 75,
			TaskConditionVtuberChallengeBossCount = 109,
			TaskConditionScriptRefreshShopCnt = 10,
			TaskConditionGetVtuberFavorCnt = 14,
			TaskConditionUnlockAssistCardCnt = 23
		}

		private static readonly MessageParser<TaskConditionBase> _parser = new MessageParser<TaskConditionBase>(() => new TaskConditionBase());

		private UnknownFieldSet _unknownFields;

		public const int TaskConditionBattleOnlyOneOnFieldCharacterFieldNumber = 40;

		public const int TaskConditionIpUltimateSkillCntFieldNumber = 81;

		public const int TaskConditionDungeonWinCntFieldNumber = 6;

		public const int TaskConditionGloryMemoryCircleStoryEndFieldNumber = 56;

		public const int TaskConditionGetVtuberFavorLevelFieldNumber = 5;

		public const int TaskConditionCompleteBattleFieldNumber = 69;

		public const int TaskConditionBattleWinWithExactVTypeStyleFieldNumber = 97;

		public const int TaskConditionVtuberChallengeCountFieldNumber = 102;

		public const int TaskConditionCompleteDifficultyScriptFieldNumber = 65;

		public const int TaskConditionUsedIPIDFinshScriptFieldNumber = 68;

		public const int TaskConditionSendStreamerLetterFieldNumber = 77;

		public const int TaskConditionCultivateLoseRecoverCntFieldNumber = 19;

		public const int TaskConditionVtuberChallengeUltimateSkillCntFieldNumber = 105;

		public const int TaskConditionPlayerLevelFieldNumber = 98;

		public const int TaskConditionBattleSubKeyACCFieldNumber = 95;

		public const int TaskConditionBattleSubKeyGTEFieldNumber = 94;

		public const int TaskConditionVtuberChallengeAllSumDamageFieldNumber = 104;

		public const int TaskConditionTeamNumFieldNumber = 59;

		public const int TaskConditionScriptSettleCellBoxStarFieldNumber = 93;

		public const int TaskConditionCoachPassNumFieldNumber = 87;

		public const int TaskConditionClientActionScriptUnlockPresentFieldNumber = 50;

		public const int TaskConditionInheritCultivateCardFieldNumber = 11;

		public const int TaskConditionVtuberStarFieldNumber = 86;

		public const int TaskConditionBattleStalementAmountFieldNumber = 35;

		public const int TaskConditionCultivateFirstOverPressureFieldNumber = 27;

		public const int TaskConditionDefeatStreamerFieldNumber = 43;

		public const int TaskConditionActBlessLikeFieldNumber = 100;

		public const int TaskConditionBattleSummonSurvivalCntFieldNumber = 39;

		public const int TaskConditionClientActionPlayStoryFieldNumber = 47;

		public const int TaskConditionBattleSubKeyUniqueIPIDFieldNumber = 96;

		public const int TaskConditionBattleVtypeUltimateSkillCntFieldNumber = 41;

		public const int TaskConditionStartPVPFieldNumber = 101;

		public const int TaskConditionCultivateResultLevelRecordFieldNumber = 111;

		public const int TaskConditionVtuberChallengePassAllVtuberFieldNumber = 73;

		public const int TaskConditionCompletePvpArenaTimesFieldNumber = 110;

		public const int TaskConditionCultivatePointCntFieldNumber = 26;

		public const int TaskConditionShopBuyCardFieldNumber = 63;

		public const int TaskConditionBombPressureFieldNumber = 67;

		public const int TaskConditionCardLevelFieldNumber = 91;

		public const int TaskConditionBattleUseUltimateSkillCntFieldNumber = 28;

		public const int TaskConditionWatchReturnGiftStoryFieldNumber = 108;

		public const int TaskConditionTeamScoreFieldNumber = 61;

		public const int TaskConditionFinishInquiryPreTaskNumFieldNumber = 58;

		public const int TaskConditionGetVtuberCaptainMemoryCardCntFieldNumber = 15;

		public const int TaskConditionUnlockCoachPrivilegeNumFieldNumber = 78;

		public const int TaskConditionUpgradeAssistCardStarFieldNumber = 25;

		public const int TaskConditionDungeonResultCntFieldNumber = 7;

		public const int TaskConditionStoryUnlockAchievementFieldNumber = 20;

		public const int TaskConditionCultivateResultLevelFieldNumber = 8;

		public const int TaskConditionCultivateTwoCharacterRelationLevelFieldNumber = 30;

		public const int TaskConditionBattleVtypeDungeonCntFieldNumber = 42;

		public const int TaskConditionCollectPlotFieldNumber = 44;

		public const int TaskConditionUseItemFieldNumber = 76;

		public const int TaskConditionStartPvpLadderCntFieldNumber = 83;

		public const int TaskConditionGloryMemoryBattleContinueWinCntFieldNumber = 54;

		public const int TaskConditionBattleRebornCharacterCntFieldNumber = 38;

		public const int TaskConditionVtuberChallengeGlobalPassCntFieldNumber = 72;

		public const int TaskConditionCultivateRatingFieldNumber = 60;

		public const int TaskConditionFinishScriptResultIDsFieldNumber = 46;

		public const int TaskConditionBattleOneHitDamageCntFieldNumber = 32;

		public const int TaskConditionEquipAssistFieldNumber = 90;

		public const int TaskConditionStartPvpArenaCntFieldNumber = 17;

		public const int TaskConditionGetStoryInquiryClueFieldNumber = 21;

		public const int TaskConditionStartCultivateScriptFieldNumber = 12;

		public const int TaskConditionFollowNumFieldNumber = 85;

		public const int TaskConditionActLoginDayFieldNumber = 71;

		public const int TaskConditionUsedCardCommonBattleFieldNumber = 64;

		public const int TaskConditionUnlockVtuberCntFieldNumber = 3;

		public const int TaskConditionVtuberChallengeSpecifiedCountFieldNumber = 106;

		public const int TaskConditionBattleTeamDamageTakenFieldNumber = 33;

		public const int TaskConditionClientActionFunctionUnlockPresentFieldNumber = 49;

		public const int TaskConditionCompleteCultivateFieldNumber = 66;

		public const int TaskConditionBattleOnFieldCharacterCntFieldNumber = 34;

		public const int TaskConditionVtuberChallengeWinCountFieldNumber = 103;

		public const int TaskConditionSettleScriptFieldNumber = 82;

		public const int TaskConditionFinishInquiryTaskFieldNumber = 80;

		public const int TaskConditionVtuberChallengeFinalBossFieldNumber = 74;

		public const int TaskConditionClientActionGuideFieldNumber = 48;

		public const int TaskConditionBattleUsePauseCntFieldNumber = 29;

		public const int TaskConditionGloryMemoryMvpCntFieldNumber = 57;

		public const int TaskConditionGloryMemoryCircleStoryPassFieldNumber = 55;

		public const int TaskConditionGetItemCntFieldNumber = 9;

		public const int TaskConditionNoneFieldNumber = 1;

		public const int TaskConditionVtuberChallengeSpecifiedWinCountFieldNumber = 107;

		public const int TaskConditionGloryMemoryGradeFieldNumber = 84;

		public const int TaskConditionGloryMemoryTowerFieldNumber = 52;

		public const int TaskConditionGetStoryInquiryTargetFieldNumber = 22;

		public const int TaskConditionCompleteScriptCntFieldNumber = 4;

		public const int TaskConditionUnlockCoachPrivilegeFieldNumber = 79;

		public const int TaskConditionStatusCharacterPressureFieldNumber = 70;

		public const int TaskConditionCultivateBuyCardCntFieldNumber = 16;

		public const int TaskConditionCompleteCumulativeCultivateFieldNumber = 62;

		public const int TaskConditionUnlockScriptIDFieldNumber = 45;

		public const int TaskConditionWillPowerNumFieldNumber = 88;

		public const int TaskConditionUnlockVtuberAndStarFieldNumber = 2;

		public const int TaskConditionParticipateCoachFieldNumber = 99;

		public const int TaskConditionTotalPvpArenaWinCntFieldNumber = 18;

		public const int TaskConditionUnlockBattleVtypeStyleFieldNumber = 92;

		public const int TaskConditionUpgradeAssistCardLevelFieldNumber = 24;

		public const int TaskConditionBattleHealthAmountFieldNumber = 36;

		public const int TaskConditionCultivateCardCollectFieldNumber = 13;

		public const int TaskConditionFinishNewBieGuideidListFieldNumber = 51;

		public const int TaskConditionGloryMemoryBattleTotalWinCntFieldNumber = 53;

		public const int TaskConditionBattleSubKeyEnoughValueFieldNumber = 37;

		public const int TaskConditionCellBoxUnlockGridFieldNumber = 89;

		public const int TaskConditionBattleOneRoundDodgeCntFieldNumber = 31;

		public const int TaskConditionBoardStarNumFieldNumber = 75;

		public const int TaskConditionVtuberChallengeBossCountFieldNumber = 109;

		public const int TaskConditionScriptRefreshShopCntFieldNumber = 10;

		public const int TaskConditionGetVtuberFavorCntFieldNumber = 14;

		public const int TaskConditionUnlockAssistCardCntFieldNumber = 23;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskConditionBase> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskConditionBase.Descriptor;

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
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((878968331), (-878968291)))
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
						num3 = 0;
						goto IL_006a;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Add((878968331), (-878968291));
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
		public TaskCondition_IpUltimateSkillCnt TaskConditionIpUltimateSkillCnt
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(0x7C58273A ^ 2086152043))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_IpUltimateSkillCnt)value_;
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
						num3 = 0x7C58273A ^ 2086152043;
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
						num3 = 6;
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
						goto IL_0064;
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = 56;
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
						num3 = 0;
						goto IL_005b;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 5;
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
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CompleteBattle TaskConditionCompleteBattle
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
						return (TaskCondition_CompleteBattle)value_;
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
						num3 = 0;
						goto IL_0061;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 69;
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
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleWinWithExactVTypeStyle TaskConditionBattleWinWithExactVTypeStyle
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(97))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_BattleWinWithExactVTypeStyle)value_;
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
						num3 = 97;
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
		public TaskCondition_VtuberChallengeCount TaskConditionVtuberChallengeCount
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)102)
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_VtuberChallengeCount)value_;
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
						goto IL_0064;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 102;
						goto IL_0064;
					case 2:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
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
		public TaskCondition_CompleteDifficultyScript TaskConditionCompleteDifficultyScript
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(65))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_CompleteDifficultyScript)value_;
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
						goto IL_006a;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 65;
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
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_UsedIPIDFinshScript TaskConditionUsedIPIDFinshScript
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
						return (TaskCondition_UsedIPIDFinshScript)value_;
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
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 68;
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
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_SendStreamerLetter TaskConditionSendStreamerLetter
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Multiply((-1623632489), (-1807565381)))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_SendStreamerLetter)value_;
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
						num3 = 77;
						goto IL_006a;
					case 0:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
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
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((-603827156), (603827175)))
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
						goto IL_006a;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 19;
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
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengeUltimateSkillCnt TaskConditionVtuberChallengeUltimateSkillCnt
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)105)
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_VtuberChallengeUltimateSkillCnt)value_;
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
						num3 = 105;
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
		public TaskCondition_PlayerLevel TaskConditionPlayerLevel
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)98)
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_PlayerLevel)value_;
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
						num3 = 98;
						goto IL_0064;
					case 0:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 2:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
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
		public TaskCondition_BattleSubKeyACC TaskConditionBattleSubKeyACC
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Multiply((961009273), (-355420265)))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_BattleSubKeyACC)value_;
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
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 95;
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
		public TaskCondition_BattleSubKeyGTE TaskConditionBattleSubKeyGTE
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(94))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_BattleSubKeyGTE)value_;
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
						goto IL_0061;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 94;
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
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengeAllSumDamage TaskConditionVtuberChallengeAllSumDamage
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)104)
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_VtuberChallengeAllSumDamage)value_;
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
						num3 = 104;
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
		public TaskCondition_TeamNum TaskConditionTeamNum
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
						return (TaskCondition_TeamNum)value_;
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
						num3 = 0x7D30D9B4 ^ 2100353423;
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
		public TaskCondition_ScriptSettleCellBoxStar TaskConditionScriptSettleCellBoxStar
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(93))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_ScriptSettleCellBoxStar)value_;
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
						num3 = 93;
						goto IL_006a;
					case 1:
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
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CoachPassNum TaskConditionCoachPassNum
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)87)
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_CoachPassNum)value_;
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
						num3 = 87;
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
		public TaskCondition_ClientActionScriptUnlockPresent TaskConditionClientActionScriptUnlockPresent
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
						return (TaskCondition_ClientActionScriptUnlockPresent)value_;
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
						num3 = 50;
						goto IL_0061;
					case 2:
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
						num3 = ExprUtility.Multiply((-1698596379), (-1555418321));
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
		public TaskCondition_VtuberStar TaskConditionVtuberStar
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((-935193495), (935193581)))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_VtuberStar)value_;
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
						num3 = ExprUtility.Add((-935193495), (935193581));
						goto IL_0073;
					case 1:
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
						if (valueCase_ != (ValueOneofCase)(35))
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
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 35;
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
						if (valueCase_ != (ValueOneofCase)(0x663CB294 ^ 1715253903))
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
						num3 = ExprUtility.Xor((1715253908), (1715253903));
						goto IL_006a;
					case 0:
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
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((-239410172), (-239410129)))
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
						goto IL_0061;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 43;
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
		public TaskCondition_ActBlessLike TaskConditionActBlessLike
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(100))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_ActBlessLike)value_;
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
						num3 = ExprUtility.Add((-2060908889), (2060908989));
						goto IL_006a;
					case 0:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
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
						if (valueCase_ != (ValueOneofCase)(39))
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
						goto IL_006a;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 39;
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
						num = 0;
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
						if (valueCase_ != (ValueOneofCase)47)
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
						num3 = 47;
						goto IL_0064;
					case 1:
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
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleSubKeyUniqueIPID TaskConditionBattleSubKeyUniqueIPID
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(537900291 ^ 0x200FB563))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_BattleSubKeyUniqueIPID)value_;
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
						num3 = 537900291 ^ 0x200FB563;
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
						if (valueCase_ != (ValueOneofCase)(41))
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
					case 0:
						taskConditionBase2 = taskConditionBase3;
						num3 = 41;
						goto IL_0061;
					case 2:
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
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_StartPVP TaskConditionStartPVP
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(101))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_StartPVP)value_;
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
						num3 = 101;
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
		public TaskCondition_CultivateResultLevelRecord TaskConditionCultivateResultLevelRecord
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)111)
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_CultivateResultLevelRecord)value_;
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
						num3 = 111;
						goto IL_005b;
					case 0:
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
		public TaskCondition_VtuberChallengePassAllVtuber TaskConditionVtuberChallengePassAllVtuber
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
						return (TaskCondition_VtuberChallengePassAllVtuber)value_;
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
						num3 = 73;
						goto IL_0064;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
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
		public TaskCondition_CompletePvpArenaTimes TaskConditionCompletePvpArenaTimes
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)110)
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_CompletePvpArenaTimes)value_;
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
						num3 = 0;
						goto IL_005b;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 110;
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
						num = 0;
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
						if (valueCase_ != (ValueOneofCase)(26))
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
						num3 = ExprUtility.Add((2138361805), (-2138361779));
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
		public TaskCondition_ShopBuyCard TaskConditionShopBuyCard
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
						return (TaskCondition_ShopBuyCard)value_;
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
						num3 = 63;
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
		public TaskCondition_BombPressure TaskConditionBombPressure
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Multiply((-2022886147), (-1018384833)))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_BombPressure)value_;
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
						num3 = 67;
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
		public TaskCondition_CardLevel TaskConditionCardLevel
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(91))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_CardLevel)value_;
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
						num3 = 91;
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
						if (valueCase_ != (ValueOneofCase)28)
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
		public TaskCondition_WatchReturnGiftStory TaskConditionWatchReturnGiftStory
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)108)
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_WatchReturnGiftStory)value_;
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
						num3 = 108;
						goto IL_0064;
					case 0:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 2:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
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
		public TaskCondition_TeamScore TaskConditionTeamScore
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
						return (TaskCondition_TeamScore)value_;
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
						num3 = ExprUtility.Xor((331571430), (331571419));
						goto IL_0073;
					case 1:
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
		public TaskCondition_FinishInquiryPreTaskNum TaskConditionFinishInquiryPreTaskNum
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(58))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_FinishInquiryPreTaskNum)value_;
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
						num3 = 58;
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
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((2145438344), (2145438343)))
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
						num3 = 0x7FE0CA88 ^ 2145438343;
						goto IL_006a;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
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
		public TaskCondition_UnlockCoachPrivilegeNum TaskConditionUnlockCoachPrivilegeNum
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(78))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_UnlockCoachPrivilegeNum)value_;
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
						num3 = 0;
						goto IL_006a;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Xor((-2046740191), (-2046740113));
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
						if (valueCase_ != (ValueOneofCase)(25))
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
						num3 = 25;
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
						num3 = 7;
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
						if (valueCase_ != (ValueOneofCase)(20))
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
						num3 = 20;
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
						num3 = 8;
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
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((597055633), (597055631)))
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
						num3 = 0x23965891 ^ 597055631;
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
						if (valueCase_ != (ValueOneofCase)(42))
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
						num3 = 0;
						goto IL_0061;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 42;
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
						num = 0;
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
						if (valueCase_ != (ValueOneofCase)(44))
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
						num3 = 44;
						goto IL_0061;
					case 2:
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
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_UseItem TaskConditionUseItem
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
						return (TaskCondition_UseItem)value_;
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
						goto IL_005b;
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = 76;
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
		public TaskCondition_StartPvpLadderCnt TaskConditionStartPvpLadderCnt
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((317419116), (-317419033)))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_StartPvpLadderCnt)value_;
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
						goto IL_006a;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Add((317419116), (-317419033));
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
						if (valueCase_ != (ValueOneofCase)(54))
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
						num3 = 54;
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
						if (valueCase_ != (ValueOneofCase)38)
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
						num3 = 38;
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
		public TaskCondition_VtuberChallengeGlobalPassCnt TaskConditionVtuberChallengeGlobalPassCnt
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
						return (TaskCondition_VtuberChallengeGlobalPassCnt)value_;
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
						num3 = 72;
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
		public TaskCondition_CultivateRating TaskConditionCultivateRating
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
						return (TaskCondition_CultivateRating)value_;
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
						goto IL_0064;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 60;
						goto IL_0064;
					case 2:
						{
							taskConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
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
						if (valueCase_ != (ValueOneofCase)(46))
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
						num3 = 46;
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
						if (valueCase_ != (ValueOneofCase)32)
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
						num3 = 32;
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
		public TaskCondition_EquipAssist TaskConditionEquipAssist
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)90)
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_EquipAssist)value_;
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
						num3 = 90;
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
						num3 = 17;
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
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((-225272162), (225272183)))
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
					case 0:
						taskConditionBase2 = taskConditionBase3;
						num3 = 21;
						goto IL_0061;
					case 2:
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
						num = 2;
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
						num3 = 0;
						goto IL_0061;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 12;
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
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_FollowNum TaskConditionFollowNum
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)85)
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_FollowNum)value_;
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
						num3 = 85;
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
		public TaskCondition_ActLoginDay TaskConditionActLoginDay
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((1804370304), (-1804370233)))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_ActLoginDay)value_;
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
						num3 = 71;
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
		public TaskCondition_UsedCardCommonBattle TaskConditionUsedCardCommonBattle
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
						return (TaskCondition_UsedCardCommonBattle)value_;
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
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 64;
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
						num3 = 3;
						goto IL_0064;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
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
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengeSpecifiedCount TaskConditionVtuberChallengeSpecifiedCount
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)106)
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_VtuberChallengeSpecifiedCount)value_;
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
						goto IL_0064;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 106;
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
						if (valueCase_ != (ValueOneofCase)(33))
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
						num3 = ExprUtility.Add((-1712765078), (1712765111));
						goto IL_006a;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 0;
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
		public TaskCondition_ClientActionFunctionUnlockPresent TaskConditionClientActionFunctionUnlockPresent
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Multiply((1701099547), (-457783901)))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_ClientActionFunctionUnlockPresent)value_;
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
						num3 = 49;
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
		public TaskCondition_CompleteCultivate TaskConditionCompleteCultivate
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
						return (TaskCondition_CompleteCultivate)value_;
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
						num3 = 66;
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
						if (valueCase_ != (ValueOneofCase)34)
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
						num3 = 34;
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
		public TaskCondition_VtuberChallengeWinCount TaskConditionVtuberChallengeWinCount
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)103)
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_VtuberChallengeWinCount)value_;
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
						num3 = 103;
						goto IL_0064;
					case 1:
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
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_SettleScript TaskConditionSettleScript
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)82)
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_SettleScript)value_;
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
						num3 = 82;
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
		public TaskCondition_FinishInquiryTask TaskConditionFinishInquiryTask
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)80)
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_FinishInquiryTask)value_;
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
						num3 = 80;
						goto IL_005b;
					case 2:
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
		public TaskCondition_VtuberChallengeFinalBoss TaskConditionVtuberChallengeFinalBoss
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
						return (TaskCondition_VtuberChallengeFinalBoss)value_;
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
						goto IL_006a;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Xor((568831901), (568831959));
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
		public TaskCondition_ClientActionGuide TaskConditionClientActionGuide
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
						return (TaskCondition_ClientActionGuide)value_;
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
						num3 = 2107430259 ^ 0x7D9CD543;
						goto IL_0061;
					case 2:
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
						num = 2;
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
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((886044102), (886044123)))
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
						num3 = 29;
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
		public TaskCondition_GloryMemoryMvpCnt TaskConditionGloryMemoryMvpCnt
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
						return (TaskCondition_GloryMemoryMvpCnt)value_;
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
						num3 = 57;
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
						num3 = 55;
						goto IL_0064;
					case 1:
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
						num3 = 9;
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
						if (valueCase_ != (ValueOneofCase)(1))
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
						num3 = 1;
						goto IL_0061;
					case 2:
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
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengeSpecifiedWinCount TaskConditionVtuberChallengeSpecifiedWinCount
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)107)
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_VtuberChallengeSpecifiedWinCount)value_;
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
						num3 = 107;
						goto IL_005b;
					case 2:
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
		public TaskCondition_GloryMemoryGrade TaskConditionGloryMemoryGrade
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(84))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_GloryMemoryGrade)value_;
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
						num3 = 84;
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
						if (valueCase_ != (ValueOneofCase)(52))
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
						num3 = ExprUtility.Add((582985239), (-582985187));
						goto IL_0073;
					case 1:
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
						if (valueCase_ != (ValueOneofCase)ExprUtility.Multiply((-1705688535), (-2088206810)))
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
						goto IL_006a;
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 22;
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
						if (valueCase_ != (ValueOneofCase)(4))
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
						num3 = 4;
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
		public TaskCondition_UnlockCoachPrivilege TaskConditionUnlockCoachPrivilege
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((-1379296056), (-1379296121)))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_UnlockCoachPrivilege)value_;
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
						num3 = 79;
						goto IL_006a;
					case 1:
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
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_StatusCharacterPressure TaskConditionStatusCharacterPressure
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((2093228793), (-2093228723)))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_StatusCharacterPressure)value_;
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
						num3 = 70;
						goto IL_0061;
					case 2:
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
						num = 2;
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
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 16;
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
		public TaskCondition_CompleteCumulativeCultivate TaskConditionCompleteCumulativeCultivate
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(62))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_CompleteCumulativeCultivate)value_;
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
						num3 = 62;
						goto IL_006a;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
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
						if (valueCase_ != (ValueOneofCase)(45))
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
						num3 = 45;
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
		public TaskCondition_WillPowerNum TaskConditionWillPowerNum
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(88))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_WillPowerNum)value_;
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
						goto IL_006a;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Add((-1630708005), (1630708093));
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
						num3 = 2;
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
		public TaskCondition_ParticipateCoach TaskConditionParticipateCoach
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(99))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_ParticipateCoach)value_;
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
						num3 = 0;
						goto IL_006a;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1637440739), (-1612686977));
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
						num = 0;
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
						num3 = 18;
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
		public TaskCondition_UnlockBattleVtypeStyle TaskConditionUnlockBattleVtypeStyle
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(92))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_UnlockBattleVtypeStyle)value_;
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
						num3 = 92;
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
						if (valueCase_ != (ValueOneofCase)(24))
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
						num3 = 0;
						goto IL_006a;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Xor((-1461353317), (-1461353341));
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
						num = 0;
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
						if (valueCase_ != (ValueOneofCase)36)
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
						num3 = 36;
						goto IL_005b;
					case 1:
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
						num3 = 13;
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
		public TaskCondition_FinishNewBieGuideidList TaskConditionFinishNewBieGuideidList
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
						return (TaskCondition_FinishNewBieGuideidList)value_;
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
						num3 = 51;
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
						if (valueCase_ != (ValueOneofCase)(53))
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
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = 53;
						goto IL_006a;
					case 2:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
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
						num = 2;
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
						if (valueCase_ != (ValueOneofCase)37)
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
						num3 = 37;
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
		public TaskCondition_CellBoxUnlockGrid TaskConditionCellBoxUnlockGrid
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((-2053832094), (2053832183)))
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_CellBoxUnlockGrid)value_;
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
						num3 = 0;
						goto IL_0061;
					case 1:
						taskConditionBase2 = taskConditionBase3;
						num3 = 89;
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
						num = 0;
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
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((-883016648), (883016679)))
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
						num3 = 31;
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
		public TaskCondition_BoardStarNum TaskConditionBoardStarNum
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
						return (TaskCondition_BoardStarNum)value_;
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
						num3 = 75;
						goto IL_005b;
					case 2:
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
		public TaskCondition_VtuberChallengeBossCount TaskConditionVtuberChallengeBossCount
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)109)
						{
							return null;
						}
						break;
					case 0:
						return (TaskCondition_VtuberChallengeBossCount)value_;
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
						num3 = 109;
						goto IL_0064;
					case 0:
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
						num3 = 10;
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
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((1343776737), (-1343776723)))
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
					case 3:
						taskConditionBase2 = taskConditionBase3;
						num3 = ExprUtility.Add((1343776737), (-1343776723));
						goto IL_0073;
					case 1:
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
						if (valueCase_ != (ValueOneofCase)23)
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
						num3 = 23;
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
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public TaskConditionBase()
		{
		}

		[DebuggerNonUserCode]
		public TaskConditionBase(TaskConditionBase other)
		{
			int num = 93;
			while (true)
			{
				switch (num)
				{
				case 13:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockVtuberAndStar = (Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUnlockVtuberAndStar)).Clone());
					goto IL_09d2;
				case 78:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCardLevel = (TaskCondition_CardLevel)(((TaskCondition_CardLevel)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCardLevel)).Clone());
					goto IL_09d2;
				case 85:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUseItem = (TaskCondition_UseItem)(((TaskCondition_UseItem)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUseItem)).Clone());
					goto IL_09d2;
				case 3:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleUsePauseCnt = (Cfg.Taskconf.TaskCondition_BattleUsePauseCnt)(((Cfg.Taskconf.TaskCondition_BattleUsePauseCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleUsePauseCnt)).Clone());
					goto IL_09d2;
				case 29:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPvpArenaCnt = (Cfg.Taskconf.TaskCondition_StartPvpArenaCnt)(((Cfg.Taskconf.TaskCondition_StartPvpArenaCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionStartPvpArenaCnt)).Clone());
					goto IL_09d2;
				case 100:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompletePvpArenaTimes = (TaskCondition_CompletePvpArenaTimes)(((TaskCondition_CompletePvpArenaTimes)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCompletePvpArenaTimes)).Clone());
					goto IL_09d2;
				case 66:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleContinueWinCnt = (Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGloryMemoryBattleContinueWinCnt)).Clone());
					goto IL_09d2;
				case 25:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStoryUnlockAchievement = (Cfg.Taskconf.TaskCondition_StoryUnlockAchievement)(((Cfg.Taskconf.TaskCondition_StoryUnlockAchievement)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionStoryUnlockAchievement)).Clone());
					goto IL_09d2;
				case 80:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionEquipAssist = (TaskCondition_EquipAssist)(((TaskCondition_EquipAssist)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionEquipAssist)).Clone());
					goto IL_09d2;
				case 59:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateResultLevelRecord = (TaskCondition_CultivateResultLevelRecord)(((TaskCondition_CultivateResultLevelRecord)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivateResultLevelRecord)).Clone());
					goto IL_09d2;
				case 15:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUsedIPIDFinshScript = (TaskCondition_UsedIPIDFinshScript)(((TaskCondition_UsedIPIDFinshScript)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUsedIPIDFinshScript)).Clone());
					goto IL_09d2;
				case 39:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFollowNum = (TaskCondition_FollowNum)(((TaskCondition_FollowNum)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionFollowNum)).Clone());
					goto IL_09d2;
				case 95:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardLevel = (Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUpgradeAssistCardLevel)).Clone());
					goto IL_09d2;
				case 106:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionGuide = (TaskCondition_ClientActionGuide)(((TaskCondition_ClientActionGuide)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionClientActionGuide)).Clone());
					goto IL_09d2;
				case 19:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberFavorCnt = (Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGetVtuberFavorCnt)).Clone());
					goto IL_09d2;
				case 82:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivatePointCnt = (Cfg.Taskconf.TaskCondition_CultivatePointCnt)(((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivatePointCnt)).Clone());
					goto IL_09d2;
				case 23:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionScriptUnlockPresent = (TaskCondition_ClientActionScriptUnlockPresent)(((TaskCondition_ClientActionScriptUnlockPresent)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionClientActionScriptUnlockPresent)).Clone());
					goto IL_09d2;
				case 91:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateResultLevel = (Cfg.Taskconf.TaskCondition_CultivateResultLevel)(((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivateResultLevel)).Clone());
					goto IL_09d2;
				case 71:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockVtuberCnt = (Cfg.Taskconf.TaskCondition_UnlockVtuberCnt)(((Cfg.Taskconf.TaskCondition_UnlockVtuberCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUnlockVtuberCnt)).Clone());
					goto IL_09d2;
				case 88:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryMvpCnt = (TaskCondition_GloryMemoryMvpCnt)(((TaskCondition_GloryMemoryMvpCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGloryMemoryMvpCnt)).Clone());
					goto IL_09d2;
				case 18:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeGlobalPassCnt = (TaskCondition_VtuberChallengeGlobalPassCnt)(((TaskCondition_VtuberChallengeGlobalPassCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeGlobalPassCnt)).Clone());
					goto IL_09d2;
				case 12:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeSpecifiedCount = (TaskCondition_VtuberChallengeSpecifiedCount)(((TaskCondition_VtuberChallengeSpecifiedCount)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeSpecifiedCount)).Clone());
					goto IL_09d2;
				case 55:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleVtypeUltimateSkillCnt = (Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleVtypeUltimateSkillCnt)).Clone());
					goto IL_09d2;
				case 1:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleRebornCharacterCnt = (Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleRebornCharacterCnt)).Clone());
					goto IL_09d2;
				case 84:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateCardCollect = (Cfg.Taskconf.TaskCondition_CultivateCardCollect)(((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivateCardCollect)).Clone());
					goto IL_09d2;
				case 56:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteScriptCnt = (Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCompleteScriptCnt)).Clone());
					goto IL_09d2;
				case 68:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionWillPowerNum = (TaskCondition_WillPowerNum)(((TaskCondition_WillPowerNum)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionWillPowerNum)).Clone());
					goto IL_09d2;
				case 69:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBombPressure = (TaskCondition_BombPressure)(((TaskCondition_BombPressure)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBombPressure)).Clone());
					goto IL_09d2;
				case 43:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOnlyOneOnFieldCharacter = (Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleOnlyOneOnFieldCharacter)).Clone());
					goto IL_09d2;
				case 9:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCollectPlot = (Cfg.Taskconf.TaskCondition_CollectPlot)(((Cfg.Taskconf.TaskCondition_CollectPlot)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCollectPlot)).Clone());
					goto IL_09d2;
				case 47:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDungeonWinCnt = (Cfg.Taskconf.TaskCondition_DungeonWinCnt)(((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionDungeonWinCnt)).Clone());
					goto IL_09d2;
				case 44:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockAssistCardCnt = (Cfg.Taskconf.TaskCondition_UnlockAssistCardCnt)(((Cfg.Taskconf.TaskCondition_UnlockAssistCardCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUnlockAssistCardCnt)).Clone());
					goto IL_09d2;
				case 30:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPvpLadderCnt = (TaskCondition_StartPvpLadderCnt)(((TaskCondition_StartPvpLadderCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionStartPvpLadderCnt)).Clone());
					goto IL_09d2;
				case 27:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryTower = (Cfg.Taskconf.TaskCondition_GloryMemoryTower)(((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGloryMemoryTower)).Clone());
					goto IL_09d2;
				case 54:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionSendStreamerLetter = (TaskCondition_SendStreamerLetter)(((TaskCondition_SendStreamerLetter)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionSendStreamerLetter)).Clone());
					goto IL_09d2;
				case 4:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockScriptID = (Cfg.Taskconf.TaskCondition_UnlockScriptID)(((Cfg.Taskconf.TaskCondition_UnlockScriptID)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUnlockScriptID)).Clone());
					goto IL_09d2;
				case 53:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTeamNum = (TaskCondition_TeamNum)(((TaskCondition_TeamNum)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionTeamNum)).Clone());
					goto IL_09d2;
				case 45:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateBuyCardCnt = (Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivateBuyCardCnt)).Clone());
					goto IL_09d2;
				case 42:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTeamScore = (TaskCondition_TeamScore)(((TaskCondition_TeamScore)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionTeamScore)).Clone());
					goto IL_09d2;
				case 49:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetStoryInquiryClue = (Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGetStoryInquiryClue)).Clone());
					goto IL_09d2;
				case 103:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStatusCharacterPressure = (TaskCondition_StatusCharacterPressure)(((TaskCondition_StatusCharacterPressure)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionStatusCharacterPressure)).Clone());
					goto IL_09d2;
				case 11:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberStar = (TaskCondition_VtuberStar)(((TaskCondition_VtuberStar)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberStar)).Clone());
					goto IL_09d2;
				case 81:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionWatchReturnGiftStory = (TaskCondition_WatchReturnGiftStory)(((TaskCondition_WatchReturnGiftStory)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionWatchReturnGiftStory)).Clone());
					goto IL_09d2;
				case 36:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteBattle = (TaskCondition_CompleteBattle)(((TaskCondition_CompleteBattle)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCompleteBattle)).Clone());
					goto IL_09d2;
				case 46:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSummonSurvivalCnt = (Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleSummonSurvivalCnt)).Clone());
					goto IL_09d2;
				case 108:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardStar = (Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUpgradeAssistCardStar)).Clone());
					goto IL_09d2;
				case 7:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishNewBieGuideidList = (TaskCondition_FinishNewBieGuideidList)(((TaskCondition_FinishNewBieGuideidList)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionFinishNewBieGuideidList)).Clone());
					goto IL_09d2;
				case 99:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOneRoundDodgeCnt = (Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleOneRoundDodgeCnt)).Clone());
					goto IL_09d2;
				case 86:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockCoachPrivilege = (TaskCondition_UnlockCoachPrivilege)(((TaskCondition_UnlockCoachPrivilege)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUnlockCoachPrivilege)).Clone());
					goto IL_09d2;
				case 87:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionActBlessLike = (TaskCondition_ActBlessLike)(((TaskCondition_ActBlessLike)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionActBlessLike)).Clone());
					goto IL_09d2;
				case 76:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberCaptainMemoryCardCnt = (Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGetVtuberCaptainMemoryCardCnt)).Clone());
					goto IL_09d2;
				case 62:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishInquiryTask = (TaskCondition_FinishInquiryTask)(((TaskCondition_FinishInquiryTask)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionFinishInquiryTask)).Clone());
					goto IL_09d2;
				case 96:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionInheritCultivateCard = (Cfg.Taskconf.TaskCondition_InheritCultivateCard)(((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionInheritCultivateCard)).Clone());
					goto IL_09d2;
				case 89:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTotalPvpArenaWinCnt = (Cfg.Taskconf.TaskCondition_TotalPvpArenaWinCnt)(((Cfg.Taskconf.TaskCondition_TotalPvpArenaWinCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionTotalPvpArenaWinCnt)).Clone());
					goto IL_09d2;
				case 51:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPVP = (TaskCondition_StartPVP)(((TaskCondition_StartPVP)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionStartPVP)).Clone());
					goto IL_09d2;
				case 38:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetItemCnt = (Cfg.Taskconf.TaskCondition_GetItemCnt)(((Cfg.Taskconf.TaskCondition_GetItemCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGetItemCnt)).Clone());
					goto IL_09d2;
				case 61:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionIpUltimateSkillCnt = (TaskCondition_IpUltimateSkillCnt)(((TaskCondition_IpUltimateSkillCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionIpUltimateSkillCnt)).Clone());
					goto IL_09d2;
				case 70:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyEnoughValue = (Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleSubKeyEnoughValue)).Clone());
					goto IL_09d2;
				case 26:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengePassAllVtuber = (TaskCondition_VtuberChallengePassAllVtuber)(((TaskCondition_VtuberChallengePassAllVtuber)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengePassAllVtuber)).Clone());
					goto IL_09d2;
				case 107:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteCultivate = (TaskCondition_CompleteCultivate)(((TaskCondition_CompleteCultivate)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCompleteCultivate)).Clone());
					goto IL_09d2;
				case 67:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateRating = (TaskCondition_CultivateRating)(((TaskCondition_CultivateRating)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivateRating)).Clone());
					goto IL_09d2;
				case 90:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionNone = (Cfg.Taskconf.TaskCondition_None)(((Cfg.Taskconf.TaskCondition_None)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionNone)).Clone());
					goto IL_09d2;
				case 32:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCellBoxUnlockGrid = (TaskCondition_CellBoxUnlockGrid)(((TaskCondition_CellBoxUnlockGrid)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCellBoxUnlockGrid)).Clone());
					goto IL_09d2;
				case 24:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleStalementAmount = (Cfg.Taskconf.TaskCondition_BattleStalementAmount)(((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleStalementAmount)).Clone());
					goto IL_09d2;
				case 31:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeCount = (TaskCondition_VtuberChallengeCount)(((TaskCondition_VtuberChallengeCount)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeCount)).Clone());
					goto IL_09d2;
				case 72:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleTeamDamageTaken = (Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleTeamDamageTaken)).Clone());
					goto IL_09d2;
				case 63:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleHealthAmount = (Cfg.Taskconf.TaskCondition_BattleHealthAmount)(((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleHealthAmount)).Clone());
					goto IL_09d2;
				case 83:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeSpecifiedWinCount = (TaskCondition_VtuberChallengeSpecifiedWinCount)(((TaskCondition_VtuberChallengeSpecifiedWinCount)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeSpecifiedWinCount)).Clone());
					goto IL_09d2;
				case 50:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryEnd = (Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGloryMemoryCircleStoryEnd)).Clone());
					goto IL_09d2;
				case 97:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionParticipateCoach = (TaskCondition_ParticipateCoach)(((TaskCondition_ParticipateCoach)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionParticipateCoach)).Clone());
					goto IL_09d2;
				case 110:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteCumulativeCultivate = (TaskCondition_CompleteCumulativeCultivate)(((TaskCondition_CompleteCumulativeCultivate)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCompleteCumulativeCultivate)).Clone());
					goto IL_09d2;
				case 60:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDefeatStreamer = (Cfg.Taskconf.TaskCondition_DefeatStreamer)(((Cfg.Taskconf.TaskCondition_DefeatStreamer)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionDefeatStreamer)).Clone());
					goto IL_09d2;
				case 33:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUsedCardCommonBattle = (TaskCondition_UsedCardCommonBattle)(((TaskCondition_UsedCardCommonBattle)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUsedCardCommonBattle)).Clone());
					goto IL_09d2;
				case 79:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberFavorLevel = (Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGetVtuberFavorLevel)).Clone());
					goto IL_09d2;
				case 58:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionActLoginDay = (TaskCondition_ActLoginDay)(((TaskCondition_ActLoginDay)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionActLoginDay)).Clone());
					goto IL_09d2;
				case 14:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleWinWithExactVTypeStyle = (TaskCondition_BattleWinWithExactVTypeStyle)(((TaskCondition_BattleWinWithExactVTypeStyle)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleWinWithExactVTypeStyle)).Clone());
					goto IL_09d2;
				case 8:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateFirstOverPressure = (Cfg.Taskconf.TaskCondition_CultivateFirstOverPressure)(((Cfg.Taskconf.TaskCondition_CultivateFirstOverPressure)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivateFirstOverPressure)).Clone());
					goto IL_09d2;
				case 10:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionScriptRefreshShopCnt = (Cfg.Taskconf.TaskCondition_ScriptRefreshShopCnt)(((Cfg.Taskconf.TaskCondition_ScriptRefreshShopCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionScriptRefreshShopCnt)).Clone());
					goto IL_09d2;
				case 57:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeUltimateSkillCnt = (TaskCondition_VtuberChallengeUltimateSkillCnt)(((TaskCondition_VtuberChallengeUltimateSkillCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeUltimateSkillCnt)).Clone());
					goto IL_09d2;
				case 2:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCoachPassNum = (TaskCondition_CoachPassNum)(((TaskCondition_CoachPassNum)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCoachPassNum)).Clone());
					goto IL_09d2;
				case 34:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleUseUltimateSkillCnt = (Cfg.Taskconf.TaskCondition_BattleUseUltimateSkillCnt)(((Cfg.Taskconf.TaskCondition_BattleUseUltimateSkillCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleUseUltimateSkillCnt)).Clone());
					goto IL_09d2;
				case 109:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryPass = (Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGloryMemoryCircleStoryPass)).Clone());
					goto IL_09d2;
				case 73:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockBattleVtypeStyle = (TaskCondition_UnlockBattleVtypeStyle)(((TaskCondition_UnlockBattleVtypeStyle)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUnlockBattleVtypeStyle)).Clone());
					goto IL_09d2;
				case 65:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateLoseRecoverCnt = (Cfg.Taskconf.TaskCondition_CultivateLoseRecoverCnt)(((Cfg.Taskconf.TaskCondition_CultivateLoseRecoverCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivateLoseRecoverCnt)).Clone());
					goto IL_09d2;
				case 41:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeBossCount = (TaskCondition_VtuberChallengeBossCount)(((TaskCondition_VtuberChallengeBossCount)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeBossCount)).Clone());
					goto IL_09d2;
				case 74:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateTwoCharacterRelationLevel = (Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivateTwoCharacterRelationLevel)).Clone());
					goto IL_09d2;
				case 92:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockCoachPrivilegeNum = (TaskCondition_UnlockCoachPrivilegeNum)(((TaskCondition_UnlockCoachPrivilegeNum)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUnlockCoachPrivilegeNum)).Clone());
					goto IL_09d2;
				case 48:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleTotalWinCnt = (Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGloryMemoryBattleTotalWinCnt)).Clone());
					goto IL_09d2;
				case 105:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartCultivateScript = (Cfg.Taskconf.TaskCondition_StartCultivateScript)(((Cfg.Taskconf.TaskCondition_StartCultivateScript)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionStartCultivateScript)).Clone());
					goto IL_09d2;
				case 112:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionScriptSettleCellBoxStar = (TaskCondition_ScriptSettleCellBoxStar)(((TaskCondition_ScriptSettleCellBoxStar)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionScriptSettleCellBoxStar)).Clone());
					goto IL_09d2;
				case 98:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryGrade = (TaskCondition_GloryMemoryGrade)(((TaskCondition_GloryMemoryGrade)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGloryMemoryGrade)).Clone());
					goto IL_09d2;
				case 52:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeFinalBoss = (TaskCondition_VtuberChallengeFinalBoss)(((TaskCondition_VtuberChallengeFinalBoss)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeFinalBoss)).Clone());
					goto IL_09d2;
				case 35:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyUniqueIPID = (TaskCondition_BattleSubKeyUniqueIPID)(((TaskCondition_BattleSubKeyUniqueIPID)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleSubKeyUniqueIPID)).Clone());
					goto IL_09d2;
				case 77:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeWinCount = (TaskCondition_VtuberChallengeWinCount)(((TaskCondition_VtuberChallengeWinCount)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeWinCount)).Clone());
					goto IL_09d2;
				case 40:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionPlayerLevel = (TaskCondition_PlayerLevel)(((TaskCondition_PlayerLevel)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionPlayerLevel)).Clone());
					goto IL_09d2;
				case 5:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetStoryInquiryTarget = (Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGetStoryInquiryTarget)).Clone());
					goto IL_09d2;
				case 37:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionSettleScript = (TaskCondition_SettleScript)(((TaskCondition_SettleScript)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionSettleScript)).Clone());
					goto IL_09d2;
				case 16:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishInquiryPreTaskNum = (TaskCondition_FinishInquiryPreTaskNum)(((TaskCondition_FinishInquiryPreTaskNum)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionFinishInquiryPreTaskNum)).Clone());
					goto IL_09d2;
				case 28:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteDifficultyScript = (TaskCondition_CompleteDifficultyScript)(((TaskCondition_CompleteDifficultyScript)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCompleteDifficultyScript)).Clone());
					goto IL_09d2;
				case 22:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOneHitDamageCnt = (Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleOneHitDamageCnt)).Clone());
					goto IL_09d2;
				default:
				{
					this..ctor();
					ValueOneofCase valueOneofCase = ((Cfg.Taskconf.TaskConditionBase)(other)).ValueCase;
					switch (ExprUtility.Subtract(((int)valueOneofCase), (1)))
					{
					case 43:
						num = 9;
						goto end_IL_0007;
					case 5:
						num = 47;
						goto end_IL_0007;
					case 98:
						num = 97;
						goto end_IL_0007;
					case 84:
						num = 39;
						goto end_IL_0007;
					case 10:
						num = 96;
						goto end_IL_0007;
					case 22:
						num = 44;
						goto end_IL_0007;
					case 108:
						num = 41;
						goto end_IL_0007;
					case 63:
						num = 33;
						goto end_IL_0007;
					case 71:
						num = 18;
						goto end_IL_0007;
					case 65:
						num = 107;
						goto end_IL_0007;
					case 74:
						num = 75;
						goto end_IL_0007;
					case 51:
						num = 27;
						goto end_IL_0007;
					case 92:
						num = 112;
						goto end_IL_0007;
					case 44:
						num = 4;
						goto end_IL_0007;
					case 2:
						num = 71;
						goto end_IL_0007;
					case 37:
						num = 1;
						goto end_IL_0007;
					case 88:
						num = 32;
						goto end_IL_0007;
					case 75:
						num = 85;
						goto end_IL_0007;
					case 33:
						num = 20;
						goto end_IL_0007;
					case 27:
						num = 34;
						goto end_IL_0007;
					case 70:
						num = 58;
						goto end_IL_0007;
					case 83:
						num = 98;
						goto end_IL_0007;
					case 34:
						num = 24;
						goto end_IL_0007;
					case 81:
						num = 37;
						goto end_IL_0007;
					case 52:
						num = 48;
						goto end_IL_0007;
					case 15:
						num = 45;
						goto end_IL_0007;
					case 8:
						num = 38;
						goto end_IL_0007;
					case 103:
						num = 104;
						goto end_IL_0007;
					case 19:
						num = 25;
						goto end_IL_0007;
					case 91:
						num = 73;
						goto end_IL_0007;
					case 24:
						num = 108;
						goto end_IL_0007;
					case 0:
						num = 90;
						goto end_IL_0007;
					case 12:
						num = 84;
						goto end_IL_0007;
					case 36:
						num = 70;
						goto end_IL_0007;
					case 4:
						num = 79;
						goto end_IL_0007;
					case 102:
						num = 77;
						goto end_IL_0007;
					case 25:
						num = 82;
						goto end_IL_0007;
					case 109:
						num = 100;
						goto end_IL_0007;
					case 100:
						num = 51;
						goto end_IL_0007;
					case 23:
						num = 95;
						goto end_IL_0007;
					case 49:
						num = 23;
						goto end_IL_0007;
					case 86:
						num = 2;
						goto end_IL_0007;
					case 16:
						num = 29;
						goto end_IL_0007;
					case 79:
						num = 62;
						goto end_IL_0007;
					case 76:
						num = 54;
						goto end_IL_0007;
					case 89:
						num = 80;
						goto end_IL_0007;
					case 47:
						num = 106;
						goto end_IL_0007;
					case 26:
						num = 8;
						goto end_IL_0007;
					case 55:
						num = 50;
						goto end_IL_0007;
					case 82:
						num = 30;
						goto end_IL_0007;
					case 9:
						num = 10;
						goto end_IL_0007;
					case 32:
						num = 72;
						goto end_IL_0007;
					case 62:
						num = 94;
						goto end_IL_0007;
					case 110:
						num = 59;
						goto end_IL_0007;
					case 31:
						num = 22;
						goto end_IL_0007;
					case 77:
						num = 92;
						goto end_IL_0007;
					case 95:
						num = 35;
						goto end_IL_0007;
					case 105:
						num = 12;
						goto end_IL_0007;
					case 104:
						num = 57;
						goto end_IL_0007;
					case 29:
						num = 74;
						goto end_IL_0007;
					case 50:
						num = 7;
						goto end_IL_0007;
					case 87:
						num = 68;
						goto end_IL_0007;
					case 67:
						num = 15;
						goto end_IL_0007;
					case 85:
						num = 11;
						goto end_IL_0007;
					case 39:
						num = 43;
						goto end_IL_0007;
					case 48:
						num = 64;
						goto end_IL_0007;
					case 20:
						num = 49;
						goto end_IL_0007;
					case 107:
						num = 81;
						goto end_IL_0007;
					case 40:
						num = 55;
						goto end_IL_0007;
					case 17:
						num = 89;
						goto end_IL_0007;
					case 3:
						num = 56;
						goto end_IL_0007;
					case 93:
						num = 111;
						goto end_IL_0007;
					case 11:
						num = 105;
						goto end_IL_0007;
					case 90:
						num = 78;
						goto end_IL_0007;
					case 78:
						num = 86;
						goto end_IL_0007;
					case 68:
						num = 36;
						goto end_IL_0007;
					case 96:
						num = 14;
						goto end_IL_0007;
					case 80:
						num = 61;
						goto end_IL_0007;
					case 60:
						num = 42;
						goto end_IL_0007;
					case 53:
						num = 66;
						goto end_IL_0007;
					case 13:
						num = 19;
						goto end_IL_0007;
					case 30:
						num = 99;
						goto end_IL_0007;
					case 59:
						num = 67;
						goto end_IL_0007;
					case 45:
						num = 101;
						goto end_IL_0007;
					case 6:
						num = 17;
						goto end_IL_0007;
					case 73:
						num = 52;
						goto end_IL_0007;
					case 28:
						num = 3;
						goto end_IL_0007;
					case 14:
						num = 76;
						goto end_IL_0007;
					case 58:
						num = 53;
						goto end_IL_0007;
					case 57:
						num = 16;
						goto end_IL_0007;
					case 66:
						num = 69;
						goto end_IL_0007;
					case 7:
						num = 91;
						goto end_IL_0007;
					case 56:
						num = 88;
						goto end_IL_0007;
					case 21:
						num = 5;
						goto end_IL_0007;
					case 54:
						num = 109;
						goto end_IL_0007;
					case 46:
						num = 0;
						goto end_IL_0007;
					case 42:
						num = 60;
						goto end_IL_0007;
					case 99:
						num = 87;
						goto end_IL_0007;
					case 61:
						num = 110;
						goto end_IL_0007;
					case 106:
						num = 83;
						goto end_IL_0007;
					case 38:
						num = 46;
						goto end_IL_0007;
					case 69:
						num = 103;
						goto end_IL_0007;
					case 1:
						num = 13;
						goto end_IL_0007;
					case 64:
						num = 28;
						goto end_IL_0007;
					case 41:
						num = 6;
						goto end_IL_0007;
					case 97:
						num = 40;
						goto end_IL_0007;
					case 101:
						num = 31;
						goto end_IL_0007;
					case 35:
						num = 63;
						goto end_IL_0007;
					case 94:
						num = 102;
						goto end_IL_0007;
					case 72:
						num = 26;
						goto end_IL_0007;
					case 18:
						num = 65;
						goto end_IL_0007;
					}
					goto IL_09d2;
				}
				case 20:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOnFieldCharacterCnt = (Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleOnFieldCharacterCnt)).Clone());
					goto IL_09d2;
				case 101:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishScriptResultIDs = (Cfg.Taskconf.TaskCondition_FinishScriptResultIDs)(((Cfg.Taskconf.TaskCondition_FinishScriptResultIDs)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionFinishScriptResultIDs)).Clone());
					goto IL_09d2;
				case 64:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionFunctionUnlockPresent = (TaskCondition_ClientActionFunctionUnlockPresent)(((TaskCondition_ClientActionFunctionUnlockPresent)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionClientActionFunctionUnlockPresent)).Clone());
					goto IL_09d2;
				case 111:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyGTE = (TaskCondition_BattleSubKeyGTE)(((TaskCondition_BattleSubKeyGTE)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleSubKeyGTE)).Clone());
					goto IL_09d2;
				case 104:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeAllSumDamage = (TaskCondition_VtuberChallengeAllSumDamage)(((TaskCondition_VtuberChallengeAllSumDamage)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeAllSumDamage)).Clone());
					goto IL_09d2;
				case 94:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionShopBuyCard = (TaskCondition_ShopBuyCard)(((TaskCondition_ShopBuyCard)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionShopBuyCard)).Clone());
					goto IL_09d2;
				case 102:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyACC = (TaskCondition_BattleSubKeyACC)(((TaskCondition_BattleSubKeyACC)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleSubKeyACC)).Clone());
					goto IL_09d2;
				case 75:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBoardStarNum = (TaskCondition_BoardStarNum)(((TaskCondition_BoardStarNum)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBoardStarNum)).Clone());
					goto IL_09d2;
				case 6:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleVtypeDungeonCnt = (Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleVtypeDungeonCnt)).Clone());
					goto IL_09d2;
				case 0:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionPlayStory = (Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionClientActionPlayStory)).Clone());
					goto IL_09d2;
				case 17:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDungeonResultCnt = (Cfg.Taskconf.TaskCondition_DungeonResultCnt)(((Cfg.Taskconf.TaskCondition_DungeonResultCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionDungeonResultCnt)).Clone());
					goto IL_09d2;
				case 21:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_09d2:
					num = 21;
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
			valueCase_ = (ValueOneofCase)ExprUtility.Multiply((-1691519837), (0));
			value_ = null;
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TaskConditionBase)(this)).Equals((Cfg.Taskconf.TaskConditionBase)(other as TaskConditionBase));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskConditionBase other)
		{
			int num = ((other == null) ? 15 : 18);
			while (true)
			{
				switch (num)
				{
				case 67:
					return (byte)(0) != 0;
				case 219:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOnlyOneOnFieldCharacter, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleOnlyOneOnFieldCharacter) ? 90 : 156);
					break;
				case 186:
					return (byte)(0) != 0;
				case 136:
					return (byte)(0) != 0;
				case 13:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishNewBieGuideidList, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionFinishNewBieGuideidList)) ? 182 : 194);
					break;
				case 8:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCollectPlot, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCollectPlot)) ? 147 : 161);
					break;
				case 213:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberCaptainMemoryCardCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGetVtuberCaptainMemoryCardCnt)) ? 106 : 107);
					break;
				case 4:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteBattle, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCompleteBattle) ? 51 : 193);
					break;
				case 179:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 73:
					return (byte)(0) != 0;
				case 35:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 87:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 130:
					return (byte)(0) != 0;
				case 144:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateBuyCardCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivateBuyCardCnt)) ? 185 : 175);
					break;
				case 183:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartCultivateScript, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionStartCultivateScript)) ? 41 : 34);
					break;
				case 177:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateRating, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivateRating) ? 127 : 110);
					break;
				case 171:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 40:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryTower, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGloryMemoryTower) ? 6 : 128);
					break;
				case 79:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeFinalBoss, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeFinalBoss) ? 5 : 43);
					break;
				case 222:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)(0) != 0;
				case 114:
					return (byte)(0) != 0;
				case 168:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionSettleScript, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionSettleScript) ? 189 : 143);
					break;
				case 212:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionFunctionUnlockPresent, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionClientActionFunctionUnlockPresent) ? 53 : 129);
					break;
				case 47:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeCount, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeCount)) ? 60 : 52);
					break;
				case 205:
					return (byte)(0) != 0;
				case 109:
					return (byte)(0) != 0;
				case 150:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryEnd, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGloryMemoryCircleStoryEnd) ? 201 : 120);
					break;
				case 131:
					return (byte)(0) != 0;
				case 143:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 65:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateCardCollect, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivateCardCollect)) ? 162 : 13);
					break;
				case 53:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteCultivate, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCompleteCultivate)) ? 217 : 149);
					break;
				case 185:
					return (byte)(0) != 0;
				case 167:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardLevel, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUpgradeAssistCardLevel) ? 123 : 136);
					break;
				case 94:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStoryUnlockAchievement, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionStoryUnlockAchievement) ? 226 : 146);
					break;
				case 215:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockBattleVtypeStyle, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUnlockBattleVtypeStyle) ? 167 : 211);
					break;
				case 96:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionScriptRefreshShopCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionScriptRefreshShopCnt) ? 63 : 119);
					break;
				case 19:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTeamNum, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionTeamNum) ? 173 : 109);
					break;
				case 139:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 27:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateLoseRecoverCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivateLoseRecoverCnt)) ? 89 : 221);
					break;
				case 138:
					return (byte)(0) != 0;
				case 29:
					return (byte)(0) != 0;
				case 149:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOnFieldCharacterCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleOnFieldCharacterCnt)) ? 70 : 45);
					break;
				case 0:
					return (byte)(0) != 0;
				case 90:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionIpUltimateSkillCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionIpUltimateSkillCnt) ? 155 : 73);
					break;
				case 199:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 134:
					return (byte)(0) != 0;
				case 23:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateTwoCharacterRelationLevel, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivateTwoCharacterRelationLevel) ? 187 : 114);
					break;
				case 125:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleUsePauseCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleUsePauseCnt)) ? 159 : 122);
					break;
				case 115:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivatePointCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivatePointCnt)) ? 2 : 157);
					break;
				case 52:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteDifficultyScript, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCompleteDifficultyScript)) ? 80 : 116);
					break;
				case 159:
					return (byte)(0) != 0;
				case 44:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 110:
					return (byte)(0) != 0;
				case 36:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleVtypeUltimateSkillCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleVtypeUltimateSkillCnt)) ? 0 : 203);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 151:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishInquiryPreTaskNum, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionFinishInquiryPreTaskNum) ? 213 : 57);
					break;
				case 181:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOneRoundDodgeCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleOneRoundDodgeCnt) ? 10 : 210);
					break;
				case 31:
					return (byte)(0) != 0;
				case 155:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDungeonWinCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionDungeonWinCnt) ? 150 : 69);
					break;
				case 58:
					return (byte)(0) != 0;
				case 89:
					return (byte)(0) != 0;
				case 34:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFollowNum, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionFollowNum) ? 137 : 145);
					break;
				case 74:
					return (byte)(0) != 0;
				case 56:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyEnoughValue, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleSubKeyEnoughValue)) ? 191 : 95);
					break;
				case 210:
					return (byte)(0) != 0;
				case 153:
					return (byte)(0) != 0;
				case 33:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionScriptUnlockPresent, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionClientActionScriptUnlockPresent) ? 32 : 42);
					break;
				case 176:
					return (byte)(0) != 0;
				case 39:
					return (byte)(0) != 0;
				case 211:
					return (byte)(0) != 0;
				case 78:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleUseUltimateSkillCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleUseUltimateSkillCnt) ? 111 : 87);
					break;
				case 148:
					return (byte)(1) != 0;
				case 184:
					return (byte)(0) != 0;
				case 118:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengePassAllVtuber, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengePassAllVtuber)) ? 83 : 25);
					break;
				case 18:
					num = ((other != this) ? 219 : 148);
					break;
				case 82:
					return (byte)(0) != 0;
				case 21:
					return (byte)(0) != 0;
				case 204:
					return (byte)(0) != 0;
				case 140:
					return (byte)(0) != 0;
				case 182:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 198:
					return (byte)(0) != 0;
				case 25:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompletePvpArenaTimes, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCompletePvpArenaTimes)) ? 26 : 115);
					break;
				case 172:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleTeamDamageTaken, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleTeamDamageTaken) ? 212 : 3);
					break;
				case 221:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeUltimateSkillCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeUltimateSkillCnt) ? 108 : 117);
					break;
				case 12:
					return (byte)(0) != 0;
				case 84:
					return (byte)(0) != 0;
				case 224:
					return (byte)(0) != 0;
				case 24:
					return (byte)(0) != 0;
				case 91:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleRebornCharacterCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleRebornCharacterCnt)) ? 20 : 62);
					break;
				case 102:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStatusCharacterPressure, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionStatusCharacterPressure) ? 144 : 134);
					break;
				case 189:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishInquiryTask, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionFinishInquiryTask)) ? 223 : 79);
					break;
				case 54:
					return (byte)(0) != 0;
				case 6:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetStoryInquiryTarget, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGetStoryInquiryTarget)) ? 9 : 93);
					break;
				case 68:
					return (byte)(0) != 0;
				case 14:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockScriptID, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUnlockScriptID) ? 88 : 199);
					break;
				case 57:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 160:
					return (byte)(0) != 0;
				case 161:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUseItem, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUseItem) ? 178 : 153);
					break;
				case 128:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 170:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 93:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteScriptCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCompleteScriptCnt) ? 190 : 113);
					break;
				case 41:
					return (byte)(0) != 0;
				case 119:
					return (byte)(0) != 0;
				case 60:
					return (byte)(0) != 0;
				case 121:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryGrade, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGloryMemoryGrade) ? 40 : 170);
					break;
				case 86:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleStalementAmount, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleStalementAmount) ? 99 : 164);
					break;
				case 175:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteCumulativeCultivate, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCompleteCumulativeCultivate)) ? 196 : 14);
					break;
				case 46:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 129:
					return (byte)(0) != 0;
				case 165:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateResultLevelRecord, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivateResultLevelRecord)) ? 224 : 118);
					break;
				case 193:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 197:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionSendStreamerLetter, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionSendStreamerLetter) ? 27 : 131);
					break;
				case 98:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionEquipAssist, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionEquipAssist)) ? 1 : 30);
					break;
				case 97:
					return (byte)(0) != 0;
				case 120:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 112:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyUniqueIPID, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleSubKeyUniqueIPID) ? 36 : 227);
					break;
				case 223:
					return (byte)(0) != 0;
				case 45:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeWinCount, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeWinCount) ? 168 : 103);
					break;
				case 95:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCellBoxUnlockGrid, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCellBoxUnlockGrid)) ? 31 : 181);
					break;
				case 196:
					return (byte)(0) != 0;
				case 55:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyACC, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleSubKeyACC)) ? 160 : 214);
					break;
				case 22:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 38:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionNone, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionNone)) ? 46 : 141);
					break;
				case 17:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCardLevel, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCardLevel) ? 78 : 186);
					break;
				case 9:
					return (byte)(0) != 0;
				case 69:
					return (byte)(0) != 0;
				case 195:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetItemCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGetItemCnt) ? 38 : 61);
					break;
				case 64:
					return (byte)(0) != 0;
				case 206:
					return (byte)(0) != 0;
				case 209:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleContinueWinCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGloryMemoryBattleContinueWinCnt)) ? 68 : 91);
					break;
				case 141:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeSpecifiedWinCount, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeSpecifiedWinCount)) ? 35 : 121);
					break;
				case 214:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyGTE, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleSubKeyGTE)) ? 92 : 225);
					break;
				case 76:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 32:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionInheritCultivateCard, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionInheritCultivateCard)) ? 16 : 174);
					break;
				case 187:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleVtypeDungeonCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleVtypeDungeonCnt) ? 8 : 124);
					break;
				case 61:
					return (byte)(0) != 0;
				case 122:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryMvpCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGloryMemoryMvpCnt)) ? 24 : 81);
					break;
				case 49:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 63:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberFavorCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGetVtuberFavorCnt) ? 169 : 105);
					break;
				case 180:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDungeonResultCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionDungeonResultCnt) ? 94 : 21);
					break;
				case 133:
					return (byte)(0) != 0;
				case 72:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUsedCardCommonBattle, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUsedCardCommonBattle)) ? 101 : 192);
					break;
				case 28:
					return (byte)(0) != 0;
				case 169:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockAssistCardCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUnlockAssistCardCnt) ? 37 : 140);
					break;
				case 194:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleTotalWinCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGloryMemoryBattleTotalWinCnt)) ? 184 : 56);
					break;
				case 166:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionPlayStory, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionClientActionPlayStory)) ? 139 : 112);
					break;
				case 152:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTotalPvpArenaWinCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionTotalPvpArenaWinCnt)) ? 130 : 215);
					break;
				case 135:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOneHitDamageCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleOneHitDamageCnt) ? 98 : 97);
					break;
				case 162:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 77:
					return (byte)(0) != 0;
				case 50:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 111:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionWatchReturnGiftStory, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionWatchReturnGiftStory) ? 132 : 222);
					break;
				case 173:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionScriptSettleCellBoxStar, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionScriptSettleCellBoxStar) ? 163 : 179);
					break;
				case 124:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 83:
					return (byte)(0) != 0;
				case 156:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 174:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberStar, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberStar)) ? 74 : 86);
					break;
				case 43:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 106:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 104:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionParticipateCoach, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionParticipateCoach)) ? 39 : 152);
					break;
				case 59:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardStar, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUpgradeAssistCardStar)) ? 207 : 180);
					break;
				case 101:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBoardStarNum, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBoardStarNum)) ? 126 : 188);
					break;
				case 220:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDefeatStreamer, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionDefeatStreamer)) ? 77 : 100);
					break;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 157:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionShopBuyCard, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionShopBuyCard)) ? 54 : 158);
					break;
				case 51:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleWinWithExactVTypeStyle, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleWinWithExactVTypeStyle)) ? 216 : 47);
					break;
				case 30:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPvpArenaCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionStartPvpArenaCnt)) ? 28 : 208);
					break;
				case 201:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberFavorLevel, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGetVtuberFavorLevel)) ? 85 : 4);
					break;
				case 137:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionActLoginDay, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionActLoginDay) ? 72 : 12);
					break;
				case 203:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPVP, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionStartPVP)) ? 171 : 165);
					break;
				case 107:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockCoachPrivilegeNum, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUnlockCoachPrivilegeNum)) ? 67 : 59);
					break;
				case 100:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionActBlessLike, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionActBlessLike) ? 154 : 133);
					break;
				case 217:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 164:
					return (byte)(0) != 0;
				case 48:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeSpecifiedCount, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeSpecifiedCount)) ? 76 : 172);
					break;
				case 200:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 127:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishScriptResultIDs, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionFinishScriptResultIDs) ? 135 : 22);
					break;
				case 191:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 81:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryPass, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGloryMemoryCircleStoryPass)) ? 66 : 195);
					break;
				case 146:
					return (byte)(0) != 0;
				case 20:
					return (byte)(0) != 0;
				case 92:
					return (byte)(0) != 0;
				case 202:
					return (byte)(0) != 0;
				case 70:
					return (byte)(0) != 0;
				case 188:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeBossCount, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeBossCount)) ? 206 : 96);
					break;
				case 5:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionGuide, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionClientActionGuide) ? 125 : 75);
					break;
				case 108:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionPlayerLevel, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionPlayerLevel)) ? 204 : 55);
					break;
				case 26:
					return (byte)(0) != 0;
				case 163:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCoachPassNum, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCoachPassNum) ? 33 : 138);
					break;
				case 75:
					return (byte)(0) != 0;
				case 216:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 190:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockCoachPrivilege, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUnlockCoachPrivilege)) ? 7 : 102);
					break;
				case 103:
					return (byte)(0) != 0;
				case 88:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionWillPowerNum, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionWillPowerNum) ? 218 : 198);
					break;
				case 85:
					return (byte)(0) != 0;
				case 66:
					return (byte)(0) != 0;
				case 132:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTeamScore, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionTeamScore)) ? 71 : 151);
					break;
				case 80:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 105:
					return (byte)(0) != 0;
				case 116:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUsedIPIDFinshScript, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUsedIPIDFinshScript)) ? 50 : 197);
					break;
				case 37:
					num = ((((Cfg.Taskconf.TaskConditionBase)(this)).ValueCase != ((Cfg.Taskconf.TaskConditionBase)(other)).ValueCase) ? 11 : 142);
					break;
				case 71:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 208:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetStoryInquiryClue, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGetStoryInquiryClue) ? 183 : 64);
					break;
				case 113:
					return (byte)(0) != 0;
				case 147:
					return (byte)(0) != 0;
				case 42:
					return (byte)(0) != 0;
				case 126:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 225:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeAllSumDamage, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeAllSumDamage)) ? 82 : 19);
					break;
				case 207:
					return (byte)(0) != 0;
				case 154:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSummonSurvivalCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleSummonSurvivalCnt) ? 166 : 200);
					break;
				case 192:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockVtuberCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUnlockVtuberCnt) ? 48 : 44);
					break;
				case 226:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateResultLevel, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivateResultLevel)) ? 29 : 23);
					break;
				case 218:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockVtuberAndStar, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUnlockVtuberAndStar)) ? 58 : 104);
					break;
				case 158:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBombPressure, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBombPressure) ? 17 : 176);
					break;
				case 123:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleHealthAmount, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleHealthAmount) ? 65 : 49);
					break;
				case 99:
					num = (object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateFirstOverPressure, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivateFirstOverPressure) ? 220 : 205);
					break;
				case 145:
					return (byte)(0) != 0;
				case 117:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 62:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeGlobalPassCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeGlobalPassCnt)) ? 84 : 177);
					break;
				case 227:
					return (byte)(0) != 0;
				case 178:
					num = ((!object.Equals(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPvpLadderCnt, ((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionStartPvpLadderCnt)) ? 202 : 209);
					break;
				case 142:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 131;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 163:
					if (valueCase_ == (ValueOneofCase)64)
					{
						num = 195;
						continue;
					}
					goto IL_1467;
				case 212:
					if (valueCase_ == (ValueOneofCase)16)
					{
						num = 155;
						continue;
					}
					goto IL_1bb0;
				case 144:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleWinWithExactVTypeStyle.GetHashCode();
					goto IL_2414;
				case 166:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishScriptResultIDs.GetHashCode();
					goto IL_1789;
				case 48:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionEquipAssist.GetHashCode()));
					goto IL_1330;
				case 162:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((886044102), (886044123)))
					{
						num = 173;
						continue;
					}
					goto IL_082a;
				case 16:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-1461353317), (-1461353341)))
					{
						num = 90;
						continue;
					}
					goto IL_0730;
				case 49:
					if (valueCase_ == (ValueOneofCase)106)
					{
						num = 111;
						continue;
					}
					goto IL_0eb9;
				case 130:
					if (valueCase_ == (ValueOneofCase)(67))
					{
						num = 4;
						continue;
					}
					goto IL_202f;
				case 0:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeSpecifiedWinCount.GetHashCode();
					goto IL_133b;
				case 219:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCoachPassNum.GetHashCode();
					goto IL_084b;
				case 40:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockVtuberCnt.GetHashCode()));
					goto IL_097c;
				case 127:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleTotalWinCnt.GetHashCode();
					goto IL_0e30;
				case 222:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionWillPowerNum.GetHashCode();
					goto IL_1b64;
				case 159:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionFunctionUnlockPresent.GetHashCode();
					goto IL_2330;
				case 89:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-1358065151), (-1358065105)))
					{
						num = 166;
						continue;
					}
					goto IL_1789;
				case 190:
					if (valueCase_ == (ValueOneofCase)76)
					{
						num = 38;
						continue;
					}
					goto IL_1b8f;
				case 43:
					if (valueCase_ == (ValueOneofCase)13)
					{
						num = 53;
						continue;
					}
					goto IL_07da;
				case 47:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDungeonResultCnt.GetHashCode();
					goto IL_1159;
				case 176:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyACC.GetHashCode()));
					goto IL_1ed4;
				case 120:
					if (valueCase_ == (ValueOneofCase)37)
					{
						num = 170;
						continue;
					}
					goto IL_03e7;
				case 50:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeFinalBoss.GetHashCode()));
					goto IL_10a0;
				case 208:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionNone.GetHashCode();
					goto IL_0e25;
				case 11:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPvpLadderCnt.GetHashCode();
					goto IL_058f;
				case 24:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((982239153), (-982239091)))
					{
						num = 101;
						continue;
					}
					goto IL_06be;
				case 94:
					if (valueCase_ == (ValueOneofCase)90)
					{
						num = 48;
						continue;
					}
					goto IL_1330;
				case 18:
					if (valueCase_ == (ValueOneofCase)(21))
					{
						num = 9;
						continue;
					}
					goto IL_17f2;
				case 76:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengePassAllVtuber.GetHashCode();
					goto IL_0bdb;
				case 186:
					if (valueCase_ == (ValueOneofCase)9)
					{
						num = 154;
						continue;
					}
					goto IL_0f70;
				case 128:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOnFieldCharacterCnt.GetHashCode()));
					goto IL_1367;
				case 23:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 64;
						continue;
					}
					goto IL_1fc1;
				case 117:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-253563510), (253563575)))
					{
						num = 81;
						continue;
					}
					goto IL_1030;
				case 203:
					if (valueCase_ == (ValueOneofCase)(99))
					{
						num = 179;
						continue;
					}
					goto IL_19b3;
				case 93:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockVtuberAndStar.GetHashCode()));
					goto IL_2108;
				case 174:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((568831901), (568831959)))
					{
						num = 50;
						continue;
					}
					goto IL_10a0;
				case 137:
					if (valueCase_ == (ValueOneofCase)85)
					{
						num = 88;
						continue;
					}
					goto IL_0e46;
				case 195:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUsedCardCommonBattle.GetHashCode();
					goto IL_1467;
				case 37:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((331571430), (331571419)))
					{
						num = 223;
						continue;
					}
					goto IL_14c8;
				case 82:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTotalPvpArenaWinCnt.GetHashCode();
					goto IL_0e96;
				case 10:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateRating.GetHashCode();
					goto IL_22c3;
				case 185:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBoardStarNum.GetHashCode();
					goto IL_0856;
				case 13:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDungeonWinCnt.GetHashCode();
					goto IL_13c8;
				case 138:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishInquiryTask.GetHashCode()));
					goto IL_15f4;
				case 129:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-935193495), (935193581)))
					{
						num = 75;
						continue;
					}
					goto IL_0b52;
				case 52:
					if (valueCase_ == (ValueOneofCase)(78))
					{
						num = 215;
						continue;
					}
					goto IL_14d3;
				case 95:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((961009273), (-355420265)))
					{
						num = 176;
						continue;
					}
					goto IL_1ed4;
				case 33:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateFirstOverPressure.GetHashCode();
					goto IL_2367;
				case 26:
					if (valueCase_ == (ValueOneofCase)(94))
					{
						num = 6;
						continue;
					}
					goto IL_0e1a;
				case 143:
					if (valueCase_ == (ValueOneofCase)(91))
					{
						num = 62;
						continue;
					}
					goto IL_1202;
				case 7:
					if (valueCase_ == (ValueOneofCase)56)
					{
						num = 164;
						continue;
					}
					goto IL_1ba5;
				case 64:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteScriptCnt.GetHashCode()));
					goto IL_1fc1;
				case 165:
					if (valueCase_ == (ValueOneofCase)(35))
					{
						num = 102;
						continue;
					}
					goto IL_2227;
				case 119:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionIpUltimateSkillCnt.GetHashCode();
					goto IL_1ab1;
				case 210:
					if (valueCase_ == (ValueOneofCase)7)
					{
						num = 47;
						continue;
					}
					goto IL_1159;
				default:
					num2 = 1;
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((878968331), (-878968291)))
					{
						num = 73;
						continue;
					}
					goto IL_16e8;
				case 145:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockScriptID.GetHashCode();
					goto IL_114e;
				case 135:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryMvpCnt.GetHashCode();
					goto IL_177e;
				case 158:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberFavorCnt.GetHashCode();
					goto IL_0ce3;
				case 112:
					if (valueCase_ == (ValueOneofCase)(20))
					{
						num = 70;
						continue;
					}
					goto IL_184c;
				case 215:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockCoachPrivilegeNum.GetHashCode();
					goto IL_14d3;
				case 169:
					if (valueCase_ == (ValueOneofCase)(14))
					{
						num = 158;
						continue;
					}
					goto IL_0ce3;
				case 114:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCollectPlot.GetHashCode();
					goto IL_11e2;
				case 80:
					if (valueCase_ == (ValueOneofCase)51)
					{
						num = 175;
						continue;
					}
					goto IL_1903;
				case 179:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionParticipateCoach.GetHashCode()));
					goto IL_19b3;
				case 29:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleHealthAmount.GetHashCode();
					goto IL_214c;
				case 19:
					if (valueCase_ == (ValueOneofCase)(11))
					{
						num = 188;
						continue;
					}
					goto IL_12df;
				case 170:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyEnoughValue.GetHashCode();
					goto IL_03e7;
				case 223:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTeamScore.GetHashCode();
					goto IL_14c8;
				case 206:
					if (valueCase_ == (ValueOneofCase)(43))
					{
						num = 116;
						continue;
					}
					goto IL_207b;
				case 153:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 67;
						continue;
					}
					goto IL_15d3;
				case 194:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeAllSumDamage.GetHashCode();
					goto IL_0fbe;
				case 147:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockAssistCardCnt.GetHashCode();
					goto IL_1472;
				case 154:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetItemCnt.GetHashCode();
					goto IL_0f70;
				case 75:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberStar.GetHashCode();
					goto IL_0b52;
				case 14:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeBossCount.GetHashCode();
					goto IL_09c2;
				case 110:
					if (valueCase_ == (ValueOneofCase)104)
					{
						num = 194;
						continue;
					}
					goto IL_0fbe;
				case 116:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDefeatStreamer.GetHashCode();
					goto IL_207b;
				case 41:
					if (valueCase_ == (ValueOneofCase)(12))
					{
						num = 221;
						continue;
					}
					goto IL_1a65;
				case 3:
					if (valueCase_ == (ValueOneofCase)55)
					{
						num = 15;
						continue;
					}
					goto IL_2141;
				case 133:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					if (valueCase_ == (ValueOneofCase)(58))
					{
						num = 220;
						continue;
					}
					goto IL_1b6f;
				case 161:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionScriptRefreshShopCnt.GetHashCode();
					goto IL_0c67;
				case 207:
					if (valueCase_ == (ValueOneofCase)75)
					{
						num = 185;
						continue;
					}
					goto IL_0856;
				case 216:
					if (valueCase_ == (ValueOneofCase)(70))
					{
						num = 187;
						continue;
					}
					goto IL_20a1;
				case 213:
					if (valueCase_ == (ValueOneofCase)18)
					{
						num = 82;
						continue;
					}
					goto IL_0e96;
				case 142:
					if (valueCase_ == (ValueOneofCase)(63))
					{
						num = 86;
						continue;
					}
					goto IL_0fb3;
				case 22:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetStoryInquiryTarget.GetHashCode();
					goto IL_19be;
				case 91:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2138361805), (-2138361779)))
					{
						num = 205;
						continue;
					}
					goto IL_0d4d;
				case 152:
					if (valueCase_ == (ValueOneofCase)108)
					{
						num = 181;
						continue;
					}
					goto IL_1402;
				case 27:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockCoachPrivilege.GetHashCode()));
					goto IL_078c;
				case 198:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleVtypeDungeonCnt.GetHashCode()));
					goto IL_1f56;
				case 140:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompletePvpArenaTimes.GetHashCode();
					goto IL_0e3b;
				case 9:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetStoryInquiryClue.GetHashCode();
					goto IL_17f2;
				case 5:
					if (valueCase_ == (ValueOneofCase)(92))
					{
						num = 30;
						continue;
					}
					goto IL_16f3;
				case 46:
					if (valueCase_ == (ValueOneofCase)(77))
					{
						num = 109;
						continue;
					}
					goto IL_1025;
				case 69:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryTower.GetHashCode();
					goto IL_21c3;
				case 104:
					if (valueCase_ == (ValueOneofCase)(25))
					{
						num = 17;
						continue;
					}
					goto IL_1488;
				case 122:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionActBlessLike.GetHashCode();
					goto IL_1e35;
				case 164:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryEnd.GetHashCode();
					goto IL_1ba5;
				case 115:
					if (valueCase_ == (ValueOneofCase)5)
					{
						num = 141;
						continue;
					}
					goto IL_23c5;
				case 63:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionScriptSettleCellBoxStar.GetHashCode();
					goto IL_138d;
				case 21:
					if (valueCase_ == (ValueOneofCase)73)
					{
						num = 76;
						continue;
					}
					goto IL_0bdb;
				case 139:
					if (valueCase_ == (ValueOneofCase)(31))
					{
						num = 193;
						continue;
					}
					goto IL_065c;
				case 111:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeSpecifiedCount.GetHashCode();
					goto IL_0eb9;
				case 72:
					if (valueCase_ == (ValueOneofCase)(52))
					{
						num = 69;
						continue;
					}
					goto IL_21c3;
				case 78:
					if (valueCase_ == (ValueOneofCase)107)
					{
						num = 0;
						continue;
					}
					goto IL_133b;
				case 74:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeCount.GetHashCode()));
					goto IL_075b;
				case 187:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStatusCharacterPressure.GetHashCode();
					goto IL_20a1;
				case 90:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardLevel.GetHashCode();
					goto IL_0730;
				case 175:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishNewBieGuideidList.GetHashCode()));
					goto IL_1903;
				case 134:
					if (valueCase_ == (ValueOneofCase)(49))
					{
						num = 159;
						continue;
					}
					goto IL_2330;
				case 6:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyGTE.GetHashCode();
					goto IL_0e1a;
				case 4:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBombPressure.GetHashCode();
					goto IL_202f;
				case 191:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-1712765078), (1712765111)))
					{
						num = 32;
						continue;
					}
					goto IL_1794;
				case 100:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((1790217990), (-1790217897)))
					{
						num = 63;
						continue;
					}
					goto IL_138d;
				case 197:
					if (valueCase_ == (ValueOneofCase)98)
					{
						num = 167;
						continue;
					}
					goto IL_0959;
				case 96:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryGrade.GetHashCode();
					goto IL_129e;
				case 118:
					if (valueCase_ == (ValueOneofCase)23)
					{
						num = 147;
						continue;
					}
					goto IL_1472;
				case 20:
					if (valueCase_ == (ValueOneofCase)80)
					{
						num = 138;
						continue;
					}
					goto IL_15f4;
				case 217:
					if (valueCase_ == (ValueOneofCase)17)
					{
						num = 180;
						continue;
					}
					goto IL_1b9a;
				case 220:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishInquiryPreTaskNum.GetHashCode()));
					goto IL_1b6f;
				case 209:
					if (valueCase_ == (ValueOneofCase)(10))
					{
						num = 161;
						continue;
					}
					goto IL_0c67;
				case 180:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPvpArenaCnt.GetHashCode()));
					goto IL_1b9a;
				case 60:
					if (valueCase_ == (ValueOneofCase)36)
					{
						num = 29;
						continue;
					}
					goto IL_214c;
				case 182:
					if (valueCase_ == (ValueOneofCase)(83))
					{
						num = 11;
						continue;
					}
					goto IL_058f;
				case 45:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((2100353460), (2100353423)))
					{
						num = 97;
						continue;
					}
					goto IL_0cc2;
				case 150:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateResultLevel.GetHashCode();
					goto IL_151f;
				case 77:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 208;
						continue;
					}
					goto IL_0e25;
				case 113:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleVtypeUltimateSkillCnt.GetHashCode()));
					goto IL_18f8;
				case 160:
					if (valueCase_ == (ValueOneofCase)87)
					{
						num = 219;
						continue;
					}
					goto IL_084b;
				case 2:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSummonSurvivalCnt.GetHashCode();
					goto IL_0507;
				case 57:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOneHitDamageCnt.GetHashCode();
					goto IL_0f65;
				case 81:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteDifficultyScript.GetHashCode()));
					goto IL_1030;
				case 146:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPVP.GetHashCode()));
					goto IL_0766;
				case 172:
					if (valueCase_ == (ValueOneofCase)(2107430259 ^ 0x7D9CD543))
					{
						num = 92;
						continue;
					}
					goto IL_1555;
				case 83:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUsedIPIDFinshScript.GetHashCode();
					goto IL_21a3;
				case 108:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCellBoxUnlockGrid.GetHashCode();
					goto IL_23d0;
				case 199:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeGlobalPassCnt.GetHashCode();
					goto IL_15de;
				case 168:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionActLoginDay.GetHashCode()));
					goto IL_0aa2;
				case 38:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUseItem.GetHashCode();
					goto IL_1b8f;
				case 123:
					if (valueCase_ == (ValueOneofCase)(19))
					{
						num = 34;
						continue;
					}
					goto IL_166b;
				case 58:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-2142949513), (1299177083)))
					{
						num = 145;
						continue;
					}
					goto IL_114e;
				case 132:
					if (valueCase_ == (ValueOneofCase)8)
					{
						num = 150;
						continue;
					}
					goto IL_151f;
				case 36:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteCultivate.GetHashCode()));
					goto IL_1aa6;
				case 62:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCardLevel.GetHashCode();
					goto IL_1202;
				case 67:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberCaptainMemoryCardCnt.GetHashCode();
					goto IL_15d3;
				case 202:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeUltimateSkillCnt.GetHashCode();
					goto IL_0438;
				case 121:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyUniqueIPID.GetHashCode();
					goto IL_1bd3;
				case 200:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((204414885), (71198922)))
					{
						num = 31;
						continue;
					}
					goto IL_1d69;
				case 73:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOnlyOneOnFieldCharacter.GetHashCode();
					goto IL_16e8;
				case 149:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-808052565), (1334960931)))
					{
						num = 144;
						continue;
					}
					goto IL_2414;
				case 105:
					num2 ^= (int)valueCase_;
					if (_unknownFields != null)
					{
						num = 133;
						continue;
					}
					break;
				case 103:
					if (valueCase_ == (ValueOneofCase)(0x23965891 ^ 597055631))
					{
						num = 12;
						continue;
					}
					goto IL_0b5d;
				case 184:
					if (valueCase_ == (ValueOneofCase)(84))
					{
						num = 96;
						continue;
					}
					goto IL_129e;
				case 8:
					if (valueCase_ == (ValueOneofCase)(89))
					{
						num = 108;
						continue;
					}
					goto IL_23d0;
				case 99:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleRebornCharacterCnt.GetHashCode()));
					goto IL_14e9;
				case 205:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivatePointCnt.GetHashCode();
					goto IL_0d4d;
				case 15:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryPass.GetHashCode()));
					goto IL_2141;
				case 102:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleStalementAmount.GetHashCode();
					goto IL_2227;
				case 54:
					if (valueCase_ == (ValueOneofCase)(71))
					{
						num = 168;
						continue;
					}
					goto IL_0aa2;
				case 44:
					if (valueCase_ == (ValueOneofCase)(69))
					{
						num = 66;
						continue;
					}
					goto IL_1ea6;
				case 59:
					if (valueCase_ == (ValueOneofCase)32)
					{
						num = 57;
						continue;
					}
					goto IL_0f65;
				case 55:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleContinueWinCnt.GetHashCode();
					goto IL_14ff;
				case 39:
					if (valueCase_ == (ValueOneofCase)82)
					{
						num = 106;
						continue;
					}
					goto IL_1143;
				case 28:
					if (valueCase_ == (ValueOneofCase)72)
					{
						num = 199;
						continue;
					}
					goto IL_15de;
				case 156:
					if (valueCase_ == (ValueOneofCase)103)
					{
						num = 126;
						continue;
					}
					goto IL_14bd;
				case 183:
					if (valueCase_ == (ValueOneofCase)(39))
					{
						num = 2;
						continue;
					}
					goto IL_0507;
				case 173:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleUsePauseCnt.GetHashCode()));
					goto IL_082a;
				case 136:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((537900291), (537900387)))
					{
						num = 121;
						continue;
					}
					goto IL_1bd3;
				case 124:
					if (valueCase_ == (ValueOneofCase)110)
					{
						num = 140;
						continue;
					}
					goto IL_0e3b;
				case 221:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartCultivateScript.GetHashCode();
					goto IL_1a65;
				case 101:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteCumulativeCultivate.GetHashCode();
					goto IL_06be;
				case 196:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 13;
						continue;
					}
					goto IL_13c8;
				case 177:
					if (valueCase_ == (ValueOneofCase)38)
					{
						num = 99;
						continue;
					}
					goto IL_14e9;
				case 88:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFollowNum.GetHashCode();
					goto IL_0e46;
				case 157:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionPlayStory.GetHashCode();
					goto IL_1bde;
				case 204:
					if (valueCase_ == (ValueOneofCase)(44))
					{
						num = 114;
						continue;
					}
					goto IL_11e2;
				case 92:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionGuide.GetHashCode();
					goto IL_1555;
				case 126:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeWinCount.GetHashCode();
					goto IL_14bd;
				case 56:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 93;
						continue;
					}
					goto IL_2108;
				case 66:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteBattle.GetHashCode();
					goto IL_1ea6;
				case 35:
					if (valueCase_ == (ValueOneofCase)(0x7C58273A ^ 2086152043))
					{
						num = 119;
						continue;
					}
					goto IL_1ab1;
				case 65:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleUseUltimateSkillCnt.GetHashCode();
					goto IL_04c9;
				case 171:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1705688535), (-2088206810)))
					{
						num = 22;
						continue;
					}
					goto IL_19be;
				case 188:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionInheritCultivateCard.GetHashCode();
					goto IL_12df;
				case 86:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionShopBuyCard.GetHashCode();
					goto IL_0fb3;
				case 34:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateLoseRecoverCnt.GetHashCode()));
					goto IL_166b;
				case 125:
					if (valueCase_ == (ValueOneofCase)(42))
					{
						num = 198;
						continue;
					}
					goto IL_1f56;
				case 107:
					if (valueCase_ == (ValueOneofCase)(68))
					{
						num = 83;
						continue;
					}
					goto IL_21a3;
				case 211:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateResultLevelRecord.GetHashCode();
					goto IL_0692;
				case 192:
					if (valueCase_ == (ValueOneofCase)47)
					{
						num = 157;
						continue;
					}
					goto IL_1bde;
				case 189:
					if (valueCase_ == (ValueOneofCase)(54))
					{
						num = 55;
						continue;
					}
					goto IL_14ff;
				case 12:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateTwoCharacterRelationLevel.GetHashCode();
					goto IL_0b5d;
				case 32:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleTeamDamageTaken.GetHashCode();
					goto IL_1794;
				case 17:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardStar.GetHashCode()));
					goto IL_1488;
				case 214:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 40;
						continue;
					}
					goto IL_097c;
				case 71:
					if (valueCase_ == (ValueOneofCase)109)
					{
						num = 14;
						continue;
					}
					goto IL_09c2;
				case 109:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionSendStreamerLetter.GetHashCode()));
					goto IL_1025;
				case 178:
					if (valueCase_ == (ValueOneofCase)57)
					{
						num = 135;
						continue;
					}
					goto IL_177e;
				case 201:
					if (valueCase_ == (ValueOneofCase)(100))
					{
						num = 122;
						continue;
					}
					goto IL_1e35;
				case 181:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionWatchReturnGiftStory.GetHashCode()));
					goto IL_1402;
				case 98:
					if (valueCase_ == (ValueOneofCase)(0x663CB294 ^ 1715253903))
					{
						num = 33;
						continue;
					}
					goto IL_2367;
				case 42:
					if (valueCase_ == (ValueOneofCase)111)
					{
						num = 211;
						continue;
					}
					goto IL_0692;
				case 141:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberFavorLevel.GetHashCode();
					goto IL_23c5;
				case 25:
					if (valueCase_ == (ValueOneofCase)102)
					{
						num = 74;
						continue;
					}
					goto IL_075b;
				case 70:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStoryUnlockAchievement.GetHashCode()));
					goto IL_184c;
				case 51:
					if (valueCase_ == (ValueOneofCase)28)
					{
						num = 65;
						continue;
					}
					goto IL_04c9;
				case 31:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionScriptUnlockPresent.GetHashCode();
					goto IL_1d69;
				case 68:
					if (valueCase_ == (ValueOneofCase)34)
					{
						num = 128;
						continue;
					}
					goto IL_1367;
				case 97:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTeamNum.GetHashCode()));
					goto IL_0cc2;
				case 151:
					if (valueCase_ == (ValueOneofCase)60)
					{
						num = 10;
						continue;
					}
					goto IL_22c3;
				case 87:
					if (valueCase_ == (ValueOneofCase)(41))
					{
						num = 113;
						continue;
					}
					goto IL_18f8;
				case 193:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOneRoundDodgeCnt.GetHashCode()));
					goto IL_065c;
				case 167:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionPlayerLevel.GetHashCode();
					goto IL_0959;
				case 85:
					if (valueCase_ == (ValueOneofCase)66)
					{
						num = 36;
						continue;
					}
					goto IL_1aa6;
				case 84:
					if (valueCase_ == (ValueOneofCase)(53))
					{
						num = 127;
						continue;
					}
					goto IL_0e30;
				case 79:
					if (valueCase_ == (ValueOneofCase)(79))
					{
						num = 27;
						continue;
					}
					goto IL_078c;
				case 53:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateCardCollect.GetHashCode()));
					goto IL_07da;
				case 106:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionSettleScript.GetHashCode();
					goto IL_1143;
				case 155:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateBuyCardCnt.GetHashCode();
					goto IL_1bb0;
				case 30:
					num2 ^= ((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockBattleVtypeStyle.GetHashCode();
					goto IL_16f3;
				case 218:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1393431985), (-46309109)))
					{
						num = 146;
						continue;
					}
					goto IL_0766;
				case 148:
					if (valueCase_ == (ValueOneofCase)105)
					{
						num = 202;
						continue;
					}
					goto IL_0438;
				case 61:
					{
						if (valueCase_ == (ValueOneofCase)(88))
						{
							num = 222;
							continue;
						}
						goto IL_1b64;
					}
					IL_2367:
					num = 206;
					continue;
					IL_202f:
					num = 143;
					continue;
					IL_14d3:
					num = 104;
					continue;
					IL_0b52:
					num = 165;
					continue;
					IL_15f4:
					num = 174;
					continue;
					IL_13c8:
					num = 7;
					continue;
					IL_0856:
					num = 71;
					continue;
					IL_22c3:
					num = 89;
					continue;
					IL_0692:
					num = 21;
					continue;
					IL_0e96:
					num = 5;
					continue;
					IL_1467:
					num = 214;
					continue;
					IL_04c9:
					num = 152;
					continue;
					IL_14c8:
					num = 1;
					continue;
					IL_1bde:
					num = 136;
					continue;
					IL_0eb9:
					num = 191;
					continue;
					IL_0e46:
					num = 54;
					continue;
					IL_2108:
					num = 203;
					continue;
					IL_14bd:
					num = 39;
					continue;
					IL_1bb0:
					num = 24;
					continue;
					IL_1143:
					num = 20;
					continue;
					IL_14ff:
					num = 177;
					continue;
					IL_19b3:
					num = 213;
					continue;
					IL_1ea6:
					num = 149;
					continue;
					IL_0730:
					num = 60;
					continue;
					IL_14e9:
					num = 28;
					continue;
					IL_1030:
					num = 107;
					continue;
					IL_0b5d:
					num = 125;
					continue;
					IL_1fc1:
					num = 79;
					continue;
					IL_1367:
					num = 156;
					continue;
					IL_1d69:
					num = 19;
					continue;
					IL_1bd3:
					num = 87;
					continue;
					IL_0438:
					num = 197;
					continue;
					IL_1aa6:
					num = 68;
					continue;
					IL_0f70:
					num = 77;
					continue;
					IL_166b:
					num = 148;
					continue;
					IL_0aa2:
					num = 163;
					continue;
					IL_15de:
					num = 151;
					continue;
					IL_23d0:
					num = 139;
					continue;
					IL_21a3:
					num = 46;
					continue;
					IL_1555:
					num = 162;
					continue;
					IL_0766:
					num = 42;
					continue;
					IL_0f65:
					num = 94;
					continue;
					IL_0507:
					num = 192;
					continue;
					IL_0bdb:
					num = 124;
					continue;
					IL_18f8:
					num = 218;
					continue;
					IL_151f:
					num = 103;
					continue;
					IL_082a:
					num = 178;
					continue;
					IL_0cc2:
					num = 100;
					continue;
					IL_17f2:
					num = 41;
					continue;
					IL_1b9a:
					num = 18;
					continue;
					IL_1330:
					num = 217;
					continue;
					IL_06be:
					num = 58;
					continue;
					IL_129e:
					num = 72;
					continue;
					IL_0959:
					num = 95;
					continue;
					IL_058f:
					num = 189;
					continue;
					IL_1794:
					num = 134;
					continue;
					IL_0e25:
					num = 78;
					continue;
					IL_075b:
					num = 117;
					continue;
					IL_10a0:
					num = 172;
					continue;
					IL_065c:
					num = 207;
					continue;
					IL_138d:
					num = 160;
					continue;
					IL_03e7:
					num = 8;
					continue;
					IL_23c5:
					num = 44;
					continue;
					IL_1e35:
					num = 183;
					continue;
					IL_1488:
					num = 210;
					continue;
					IL_21c3:
					num = 171;
					continue;
					IL_1ed4:
					num = 26;
					continue;
					IL_1025:
					num = 123;
					continue;
					IL_16f3:
					num = 16;
					continue;
					IL_0e3b:
					num = 91;
					continue;
					IL_1f56:
					num = 204;
					continue;
					IL_078c:
					num = 216;
					continue;
					IL_1159:
					num = 112;
					continue;
					IL_1402:
					num = 37;
					continue;
					IL_0d4d:
					num = 142;
					continue;
					IL_19be:
					num = 23;
					continue;
					IL_1789:
					num = 59;
					continue;
					IL_0fb3:
					num = 130;
					continue;
					IL_07da:
					num = 80;
					continue;
					IL_20a1:
					num = 212;
					continue;
					IL_0c67:
					num = 169;
					continue;
					IL_1b8f:
					num = 182;
					continue;
					IL_1b6f:
					num = 153;
					continue;
					IL_2141:
					num = 186;
					continue;
					IL_2414:
					num = 25;
					continue;
					IL_1a65:
					num = 137;
					continue;
					IL_09c2:
					num = 209;
					continue;
					IL_1472:
					num = 105;
					continue;
					IL_0fbe:
					num = 45;
					continue;
					IL_2330:
					num = 85;
					continue;
					IL_15d3:
					num = 52;
					continue;
					IL_207b:
					num = 201;
					continue;
					IL_1b64:
					num = 56;
					continue;
					IL_12df:
					num = 129;
					continue;
					IL_214c:
					num = 43;
					continue;
					IL_1903:
					num = 84;
					continue;
					IL_11e2:
					num = 190;
					continue;
					IL_0e30:
					num = 120;
					continue;
					IL_184c:
					num = 132;
					continue;
					IL_0ce3:
					num = 118;
					continue;
					IL_177e:
					num = 3;
					continue;
					IL_114e:
					num = 61;
					continue;
					IL_097c:
					num = 49;
					continue;
					IL_16e8:
					num = 35;
					continue;
					IL_1ab1:
					num = 196;
					continue;
					IL_084b:
					num = 200;
					continue;
					IL_2227:
					num = 98;
					continue;
					IL_1ba5:
					num = 115;
					continue;
					IL_133b:
					num = 184;
					continue;
					IL_1202:
					num = 51;
					continue;
					IL_0e1a:
					num = 110;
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
						goto __obf_state_50_default;
			__obf_state_50_162:
				if (valueCase_ == (ValueOneofCase)57)
				{
					goto __obf_state_50_152;
				}
				goto IL_2f03;
			__obf_state_50_191:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2046740191), (-2046740113)))
				{
					goto __obf_state_50_205;
				}
				goto IL_1336;
			__obf_state_50_114:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(130))), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUsedCardCommonBattle));
				goto IL_05f7;
			__obf_state_50_189:
				if (valueCase_ == (ValueOneofCase)16)
				{
					goto __obf_state_50_106;
				}
				goto IL_0de9;
			__obf_state_50_48:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(154))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishNewBieGuideidList));
				goto IL_2aef;
			__obf_state_50_167:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(242))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateTwoCharacterRelationLevel));
				goto IL_2066;
			__obf_state_50_54:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSummonSurvivalCnt));
				goto IL_283b;
			__obf_state_50_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-846042475), (-2037088262)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOneHitDamageCnt));
				goto IL_2cfd;
			__obf_state_50_196:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(146))), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteCultivate));
				goto IL_22ce;
			__obf_state_50_47:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)250)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionPlayStory));
				goto IL_0cef;
			__obf_state_50_144:
				if (valueCase_ == (ValueOneofCase)7)
				{
					goto __obf_state_50_71;
				}
				goto IL_1fe0;
			__obf_state_50_211:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)5)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCoachPassNum));
				goto IL_25b8;
			__obf_state_50_138:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(218))), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBoardStarNum));
				goto IL_2149;
			__obf_state_50_204:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartCultivateScript));
				goto IL_1d59;
			__obf_state_50_215:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)234)), (((byte)5)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionScriptSettleCellBoxStar));
				goto IL_1391;
			__obf_state_50_59:
				if (valueCase_ == (ValueOneofCase)(71))
				{
					goto __obf_state_50_32;
				}
				goto IL_0618;
			__obf_state_50_83:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1325544667), (1325544845)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleRebornCharacterCnt));
				goto IL_2d13;
			__obf_state_50_157:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x17CF41DD ^ 399458647))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionFunctionUnlockPresent));
				goto IL_0d9f;
			__obf_state_50_117:
				if (valueCase_ == (ValueOneofCase)17)
				{
					goto __obf_state_50_41;
				}
				goto IL_07c6;
			__obf_state_50_140:
				if (valueCase_ == (ValueOneofCase)(22))
				{
					goto __obf_state_50_39;
				}
				goto IL_28a1;
			__obf_state_50_209:
				if (valueCase_ == (ValueOneofCase)51)
				{
					goto __obf_state_50_48;
				}
				goto IL_2aef;
			__obf_state_50_84:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)250)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOneRoundDodgeCnt));
				goto IL_1259;
			__obf_state_50_111:
				if (valueCase_ == (ValueOneofCase)64)
				{
					goto __obf_state_50_114;
				}
				goto IL_05f7;
			__obf_state_50_110:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(146))), (((byte)5)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionSettleScript));
				goto IL_1a52;
			__obf_state_50_139:
				if (valueCase_ == (ValueOneofCase)(29))
				{
					goto __obf_state_50_118;
				}
				goto IL_1e01;
			__obf_state_50_30:
				if (valueCase_ == (ValueOneofCase)(84))
				{
					goto __obf_state_50_31;
				}
				goto IL_2bbc;
			__obf_state_50_106:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(130))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateBuyCardCnt));
				goto IL_0de9;
			__obf_state_50_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(210))), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeFinalBoss));
				goto IL_244d;
			__obf_state_50_177:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1698596379), (-1555418321)))
				{
					goto __obf_state_50_6;
				}
				goto IL_0580;
			__obf_state_50_198:
				if (valueCase_ == (ValueOneofCase)98)
				{
					goto __obf_state_50_223;
				}
				goto IL_1e5c;
			__obf_state_50_179:
				if (valueCase_ == (ValueOneofCase)(70))
				{
					goto __obf_state_50_146;
				}
				goto IL_039c;
			__obf_state_50_217:
				if (valueCase_ == (ValueOneofCase)47)
				{
					goto __obf_state_50_47;
				}
				goto IL_0cef;
			__obf_state_50_220:
				if (valueCase_ == (ValueOneofCase)(101))
				{
					goto __obf_state_50_56;
				}
				goto IL_0427;
			__obf_state_50_205:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-420831899), (-420831849)))), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockCoachPrivilegeNum));
				goto IL_1336;
			__obf_state_50_62:
				if (valueCase_ == (ValueOneofCase)(537900291 ^ 0x200FB563))
				{
					goto __obf_state_50_57;
				}
				goto IL_0854;
			__obf_state_50_67:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)202)), (((byte)5)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCellBoxUnlockGrid));
				goto IL_1d95;
			__obf_state_50_132:
				if (valueCase_ == (ValueOneofCase)(62))
				{
					goto __obf_state_50_44;
				}
				goto IL_19d0;
			__obf_state_50_203:
				if (valueCase_ == (ValueOneofCase)2)
				{
					goto __obf_state_50_168;
				}
				goto IL_132b;
			__obf_state_50_123:
				if (valueCase_ == (ValueOneofCase)(4))
				{
					goto __obf_state_50_187;
				}
				goto IL_0bdf;
			__obf_state_50_206:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetStoryInquiryClue));
				goto IL_0eea;
			__obf_state_50_127:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((460106741), (-460106515)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCollectPlot));
				goto IL_2292;
			__obf_state_50_190:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((399458781), (399458647)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleTeamDamageTaken));
				goto IL_1c2c;
			__obf_state_50_129:
				if (valueCase_ == (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
				{
					goto __obf_state_50_159;
				}
				goto IL_151f;
			__obf_state_50_171:
				if (valueCase_ == (ValueOneofCase)(58))
				{
					goto __obf_state_50_18;
				}
				goto IL_2ca1;
			__obf_state_50_185:
				if (valueCase_ == (ValueOneofCase)(65))
				{
					goto __obf_state_50_125;
				}
				goto IL_0bc9;
			__obf_state_50_53:
				if (valueCase_ == (ValueOneofCase)(24))
				{
					goto __obf_state_50_218;
				}
				goto IL_0f75;
			__obf_state_50_197:
				if (valueCase_ == (ValueOneofCase)(35))
				{
					goto __obf_state_50_96;
				}
				goto IL_1a11;
			__obf_state_50_146:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1325544667), (1325544845)))), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStatusCharacterPressure));
				goto IL_039c;
			__obf_state_50_207:
				if (valueCase_ == (ValueOneofCase)(19))
				{
					goto __obf_state_50_77;
				}
				goto IL_231f;
			__obf_state_50_222:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(218))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTeamNum));
				goto IL_28d2;
			__obf_state_50_216:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((460106741), (-460106515)))), (((byte)ExprUtility.Add((2018297415), (-2018297411)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUseItem));
				goto IL_2ef8;
			__obf_state_50_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-481641651), (-481641513)))), (((byte)5)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPvpLadderCnt));
				goto IL_213e;
			__obf_state_50_26:
				if (valueCase_ == (ValueOneofCase)34)
				{
					goto __obf_state_50_25;
				}
				goto IL_0453;
			__obf_state_50_202:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(218))), (((byte)6)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeSpecifiedWinCount));
				goto IL_1ecc;
			__obf_state_50_38:
				if (valueCase_ == (ValueOneofCase)(20))
				{
					goto __obf_state_50_133;
				}
				goto IL_115a;
			__obf_state_50_145:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((460106741), (-460106515)))), (((byte)6)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionWatchReturnGiftStory));
				goto IL_2589;
			__obf_state_50_212:
				if (valueCase_ == (ValueOneofCase)(68))
				{
					goto __obf_state_50_34;
				}
				goto IL_18c3;
			__obf_state_50_115:
				if (valueCase_ == (ValueOneofCase)5)
				{
					goto __obf_state_50_50;
				}
				goto IL_10a1;
			__obf_state_50_213:
				if (valueCase_ == (ValueOneofCase)36)
				{
					goto __obf_state_50_97;
				}
				goto IL_060d;
			__obf_state_50_214:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1014709461), (-1014709267)))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryEnd));
				goto IL_25eb;
			__obf_state_50_109:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1493720069), (-1493719923)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTotalPvpArenaWinCnt));
				goto IL_2f19;
			__obf_state_50_195:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)202)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleVtypeUltimateSkillCnt));
				goto IL_2d1e;
			__obf_state_50_11:
				if (valueCase_ == (ValueOneofCase)(21))
				{
					goto __obf_state_50_206;
				}
				goto IL_0eea;
			__obf_state_50_98:
				if (valueCase_ == (ValueOneofCase)13)
				{
					goto __obf_state_50_112;
				}
				goto IL_1d8a;
			__obf_state_50_51:
				if (valueCase_ == (ValueOneofCase)108)
				{
					goto __obf_state_50_145;
				}
				goto IL_2589;
			__obf_state_50_182:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleTotalWinCnt));
				goto IL_0448;
			__obf_state_50_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((460106741), (-460106515)))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleUseUltimateSkillCnt));
				goto IL_0643;
			__obf_state_50_99:
				if (valueCase_ == (ValueOneofCase)9)
				{
					goto __obf_state_50_68;
				}
				goto IL_2e2c;
			__obf_state_50_60:
				if (valueCase_ == (ValueOneofCase)38)
				{
					goto __obf_state_50_83;
				}
				goto IL_2d13;
			__obf_state_50_223:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(146))), (((byte)6)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionPlayerLevel));
				goto IL_1e5c;
			__obf_state_50_178:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryPass));
				goto IL_28c7;
			__obf_state_50_187:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteScriptCnt));
				goto IL_0bdf;
			__obf_state_50_175:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-913963586), (-913963637)))
				{
					goto __obf_state_50_182;
				}
				goto IL_0448;
			__obf_state_50_44:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-420831899), (-420831849)))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteCumulativeCultivate));
				goto IL_19d0;
			__obf_state_50_176:
				if (valueCase_ == (ValueOneofCase)103)
				{
					goto __obf_state_50_173;
				}
				goto IL_1aec;
			__obf_state_50_95:
				if (valueCase_ == (ValueOneofCase)23)
				{
					goto __obf_state_50_188;
				}
				goto IL_0d05;
			__obf_state_50_135:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)234)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTeamScore));
				goto IL_2309;
			__obf_state_50_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(154))), (((byte)6)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionParticipateCoach));
				goto IL_184e;
			__obf_state_50_199:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteBattle));
				goto IL_1bfd;
			__obf_state_50_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-1880000955), (1940949930)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivatePointCnt));
				goto IL_0b40;
			__obf_state_50_219:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1014709461), (-1014709267)))), (((byte)5)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionWillPowerNum));
				goto IL_12df;
			__obf_state_50_188:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockAssistCardCnt));
				goto IL_0d05;
			__obf_state_50_149:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)234)), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionSendStreamerLetter));
				goto IL_1e0c;
			__obf_state_50_148:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyEnoughValue));
				goto IL_1682;
			__obf_state_50_165:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)5)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFollowNum));
				goto IL_1785;
			__obf_state_50_142:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)202)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardStar));
				goto IL_28f8;
			__obf_state_50_49:
				if (valueCase_ == (ValueOneofCase)(91))
				{
					goto __obf_state_50_136;
				}
				goto IL_1ae1;
			__obf_state_50_default:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_50_128;
				}
				goto IL_043d;
			__obf_state_50_210:
				if (valueCase_ == (ValueOneofCase)(52))
				{
					goto __obf_state_50_172;
				}
				goto IL_2fd0;
			__obf_state_50_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1493720069), (-1493719923)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOnFieldCharacterCnt));
				goto IL_0453;
			__obf_state_50_85:
				if (valueCase_ == (ValueOneofCase)(50))
				{
					goto __obf_state_50_121;
				}
				goto IL_0575;
			__obf_state_50_42:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(194))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOnlyOneOnFieldCharacter));
				goto IL_161c;
			__obf_state_50_147:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)250)), (((byte)6)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateResultLevelRecord));
				goto IL_1db5;
			__obf_state_50_156:
				if (valueCase_ == (ValueOneofCase)55)
				{
					goto __obf_state_50_178;
				}
				goto IL_28c7;
			__obf_state_50_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(226))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateRating));
				goto IL_2a79;
			__obf_state_50_65:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-1630708005), (1630708093)))
				{
					goto __obf_state_50_219;
				}
				goto IL_12df;
			__obf_state_50_159:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(122))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberCaptainMemoryCardCnt));
				goto IL_151f;
			__obf_state_50_29:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x17CF41DD ^ 399458647))), (((byte)5)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionIpUltimateSkillCnt));
				goto IL_07fe;
			__obf_state_50_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((204414885), (71198922)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDungeonWinCnt));
				goto IL_064e;
			__obf_state_50_76:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1325544667), (1325544845)))), (((byte)6)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeCount));
				goto IL_0ef5;
			__obf_state_50_107:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-890109571), (890109613)))
				{
					goto __obf_state_50_63;
				}
				goto IL_124e;
			__obf_state_50_168:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockVtuberAndStar));
				goto IL_132b;
			__obf_state_50_161:
				if (valueCase_ == (ValueOneofCase)28)
				{
					goto __obf_state_50_0;
				}
				goto IL_0643;
			__obf_state_50_45:
				if (valueCase_ == (ValueOneofCase)111)
				{
					goto __obf_state_50_147;
				}
				goto IL_1db5;
			__obf_state_50_3:
				if (valueCase_ == (ValueOneofCase)32)
				{
					goto __obf_state_50_10;
				}
				goto IL_2cfd;
			__obf_state_50_92:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((317419116), (-317419033)))
				{
					goto __obf_state_50_19;
				}
				goto IL_213e;
			__obf_state_50_58:
				if (valueCase_ == (ValueOneofCase)(14))
				{
					goto __obf_state_50_90;
				}
				goto IL_19db;
			__obf_state_50_16:
				if (valueCase_ == (ValueOneofCase)87)
				{
					goto __obf_state_50_211;
				}
				goto IL_25b8;
			__obf_state_50_5:
				if (valueCase_ == (ValueOneofCase)66)
				{
					goto __obf_state_50_196;
				}
				goto IL_22ce;
			__obf_state_50_75:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(210))), (((byte)6)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeSpecifiedCount));
				goto IL_0520;
			__obf_state_50_27:
				if (valueCase_ == (ValueOneofCase)105)
				{
					goto __obf_state_50_186;
				}
				goto IL_191e;
			__obf_state_50_112:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)106)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateCardCollect));
				goto IL_1d8a;
			__obf_state_50_151:
				if (valueCase_ == (ValueOneofCase)(26))
				{
					goto __obf_state_50_23;
				}
				goto IL_0b40;
			__obf_state_50_40:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_50_78:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((310342353), (1257113086)))
				{
					goto __obf_state_50_174;
				}
				goto IL_0930;
			__obf_state_50_91:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((575908696), (-575908633)))
				{
					goto __obf_state_50_94;
				}
				goto IL_0f00;
			__obf_state_50_37:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((1790217990), (-1790217897)))
				{
					goto __obf_state_50_215;
				}
				goto IL_1391;
			__obf_state_50_64:
				if (valueCase_ == (ValueOneofCase)107)
				{
					goto __obf_state_50_202;
				}
				goto IL_1ecc;
			__obf_state_50_46:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)250)), (((byte)5)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyACC));
				goto IL_3011;
			__obf_state_50_181:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)82)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionScriptRefreshShopCnt));
				goto IL_20ac;
			__obf_state_50_192:
				if (valueCase_ == (ValueOneofCase)80)
				{
					goto __obf_state_50_13;
				}
				goto IL_2784;
			__obf_state_50_163:
				if (valueCase_ == (ValueOneofCase)(77))
				{
					goto __obf_state_50_149;
				}
				goto IL_1e0c;
			__obf_state_50_166:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-2022886147), (-1018384833)))
				{
					goto __obf_state_50_105;
				}
				goto IL_1051;
			__obf_state_50_180:
				if (valueCase_ == (ValueOneofCase)8)
				{
					goto __obf_state_50_66;
				}
				goto IL_09e1;
			__obf_state_50_201:
				if (valueCase_ == (ValueOneofCase)(89))
				{
					goto __obf_state_50_67;
				}
				goto IL_1d95;
			__obf_state_50_79:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-2060908889), (2060908989)))
				{
					goto __obf_state_50_200;
				}
				goto IL_0ebf;
			__obf_state_50_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(210))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishInquiryPreTaskNum));
				goto IL_2ca1;
			__obf_state_50_100:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)234)), (((byte)6)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeBossCount));
				goto IL_2b56;
			__obf_state_50_102:
				if (valueCase_ == (ValueOneofCase)(40))
				{
					goto __obf_state_50_42;
				}
				goto IL_161c;
			__obf_state_50_28:
				if (valueCase_ == (ValueOneofCase)(41))
				{
					goto __obf_state_50_195;
				}
				goto IL_2d1e;
			__obf_state_50_89:
				if (valueCase_ == (ValueOneofCase)104)
				{
					goto __obf_state_50_137;
				}
				goto IL_1e3b;
			__obf_state_50_221:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(242))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishScriptResultIDs));
				goto IL_1af7;
			__obf_state_50_86:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((2107430259), (2107430211)))
				{
					goto __obf_state_50_87;
				}
				goto IL_2314;
			__obf_state_50_124:
				if (valueCase_ == (ValueOneofCase)(44))
				{
					goto __obf_state_50_127;
				}
				goto IL_2292;
			__obf_state_50_174:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-420831899), (-420831849)))), (((byte)5)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyGTE));
				goto IL_0930;
			__obf_state_50_97:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)162)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleHealthAmount));
				goto IL_060d;
			__obf_state_50_96:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(154))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleStalementAmount));
				goto IL_1a11;
			__obf_state_50_68:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x21E7AF9D ^ 568831959))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetItemCnt));
				goto IL_2e2c;
			__obf_state_50_34:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)162)), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUsedIPIDFinshScript));
				goto IL_18c3;
			__obf_state_50_9:
				if (valueCase_ == (ValueOneofCase)(99))
				{
					goto __obf_state_50_1;
				}
				goto IL_184e;
			__obf_state_50_93:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(226))), (((byte)5)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockBattleVtypeStyle));
				goto IL_1f6e;
			__obf_state_50_20:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-246486711), (-246486657)))
				{
					goto __obf_state_50_193;
				}
				goto IL_2569;
			__obf_state_50_94:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)250)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionShopBuyCard));
				goto IL_0f00;
			__obf_state_50_118:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)234)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleUsePauseCnt));
				goto IL_1e01;
			__obf_state_50_160:
				if (valueCase_ == (ValueOneofCase)(49))
				{
					goto __obf_state_50_157;
				}
				goto IL_0d9f;
			__obf_state_50_134:
				if (valueCase_ == (ValueOneofCase)(43))
				{
					goto __obf_state_50_43;
				}
				goto IL_1929;
			__obf_state_50_33:
				if (_unknownFields != null)
				{
					goto __obf_state_50_40;
				}
				return;
			__obf_state_50_108:
				if (valueCase_ == (ValueOneofCase)(61))
				{
					goto __obf_state_50_135;
				}
				goto IL_2309;
			__obf_state_50_218:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(194))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardLevel));
				goto IL_0f75;
			__obf_state_50_32:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)ExprUtility.Add((2018297415), (-2018297411)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionActLoginDay));
				goto IL_0618;
			__obf_state_50_141:
				if (valueCase_ == (ValueOneofCase)110)
				{
					goto __obf_state_50_170;
				}
				goto IL_1dc0;
			__obf_state_50_41:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x17CF41DD ^ 399458647))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPvpArenaCnt));
				goto IL_07c6;
			__obf_state_50_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionInheritCultivateCard));
				goto IL_0580;
			__obf_state_50_90:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(114))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberFavorCnt));
				goto IL_19db;
			__obf_state_50_172:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)162)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryTower));
				goto IL_2fd0;
			__obf_state_50_133:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)162)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStoryUnlockAchievement));
				goto IL_115a;
			__obf_state_50_15:
				if (valueCase_ == (ValueOneofCase)(97))
				{
					goto __obf_state_50_119;
				}
				goto IL_0f0b;
			__obf_state_50_88:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockVtuberCnt));
				goto IL_2071;
			__obf_state_50_101:
				if (valueCase_ == (ValueOneofCase)6)
				{
					goto __obf_state_50_22;
				}
				goto IL_064e;
			__obf_state_50_208:
				if (valueCase_ == (ValueOneofCase)(0x7D30D9B4 ^ 2100353423))
				{
					goto __obf_state_50_222;
				}
				goto IL_28d2;
			__obf_state_50_152:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)202)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryMvpCnt));
				goto IL_2f03;
			__obf_state_50_69:
				if (valueCase_ == (ValueOneofCase)76)
				{
					goto __obf_state_50_216;
				}
				goto IL_2ef8;
			__obf_state_50_186:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)202)), (((byte)6)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeUltimateSkillCnt));
				goto IL_191e;
			__obf_state_50_170:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(242))), (((byte)6)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompletePvpArenaTimes));
				goto IL_1dc0;
			__obf_state_50_130:
				if (valueCase_ == (ValueOneofCase)3)
				{
					goto __obf_state_50_88;
				}
				goto IL_2071;
			__obf_state_50_35:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-1880000955), (1940949930)))), (((byte)5)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionEquipAssist));
				goto IL_1739;
			__obf_state_50_14:
				if (valueCase_ == (ValueOneofCase)(12))
				{
					goto __obf_state_50_204;
				}
				goto IL_1d59;
			__obf_state_50_153:
				if (valueCase_ == (ValueOneofCase)(0x663CB294 ^ 1715253903))
				{
					goto __obf_state_50_155;
				}
				goto IL_2bc7;
			__obf_state_50_73:
				if (valueCase_ == (ValueOneofCase)85)
				{
					goto __obf_state_50_165;
				}
				goto IL_1785;
			__obf_state_50_55:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-2142949513), (1299177083)))
				{
					goto __obf_state_50_154;
				}
				goto IL_1a78;
			__obf_state_50_81:
				if (valueCase_ == (ValueOneofCase)56)
				{
					goto __obf_state_50_214;
				}
				goto IL_25eb;
			__obf_state_50_103:
				if (valueCase_ == (ValueOneofCase)(0x23965891 ^ 597055631))
				{
					goto __obf_state_50_167;
				}
				goto IL_2066;
			__obf_state_50_63:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(210))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleVtypeDungeonCnt));
				goto IL_124e;
			__obf_state_50_200:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)162)), (((byte)6)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionActBlessLike));
				goto IL_0ebf;
			__obf_state_50_193:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1325544667), (1325544845)))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleContinueWinCnt));
				goto IL_2569;
			__obf_state_50_24:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((1470916642), (1470916667)))
				{
					goto __obf_state_50_142;
				}
				goto IL_28f8;
			__obf_state_50_164:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-1379296056), (-1379296121)))
				{
					goto __obf_state_50_116;
				}
				goto IL_2493;
			__obf_state_50_169:
				if (valueCase_ == (ValueOneofCase)102)
				{
					goto __obf_state_50_76;
				}
				goto IL_0ef5;
			__obf_state_50_4:
				if (valueCase_ == (ValueOneofCase)(39))
				{
					goto __obf_state_50_54;
				}
				goto IL_283b;
			__obf_state_50_143:
				if (valueCase_ == (ValueOneofCase)(31))
				{
					goto __obf_state_50_84;
				}
				goto IL_1259;
			__obf_state_50_173:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)6)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeWinCount));
				goto IL_1aec;
			__obf_state_50_21:
				if (valueCase_ == (ValueOneofCase)(46))
				{
					goto __obf_state_50_221;
				}
				goto IL_1af7;
			__obf_state_50_104:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(178))), (((byte)5)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberStar));
				goto IL_1a06;
			__obf_state_50_155:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(218))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateFirstOverPressure));
				goto IL_2bc7;
			__obf_state_50_82:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((2086151994), (2086152043)))
				{
					goto __obf_state_50_29;
				}
				goto IL_07fe;
			__obf_state_50_183:
				if (valueCase_ == (ValueOneofCase)(92))
				{
					goto __obf_state_50_93;
				}
				goto IL_1f6e;
			__obf_state_50_194:
				if (valueCase_ == (ValueOneofCase)(95))
				{
					goto __obf_state_50_46;
				}
				goto IL_3011;
			__obf_state_50_105:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(154))), (((byte)ExprUtility.Add((2018297415), (-2018297411)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBombPressure));
				goto IL_1051;
			__obf_state_50_137:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(194))), (((byte)6)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeAllSumDamage));
				goto IL_1e3b;
			__obf_state_50_72:
				if (valueCase_ == (ValueOneofCase)73)
				{
					goto __obf_state_50_113;
				}
				goto IL_1790;
			__obf_state_50_70:
				if (valueCase_ == (ValueOneofCase)75)
				{
					goto __obf_state_50_138;
				}
				goto IL_2149;
			__obf_state_50_136:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(218))), (((byte)5)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCardLevel));
				goto IL_1ae1;
			__obf_state_50_52:
				if (valueCase_ == (ValueOneofCase)106)
				{
					goto __obf_state_50_75;
				}
				goto IL_0520;
			__obf_state_50_66:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)66)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateResultLevel));
				goto IL_09e1;
			__obf_state_50_122:
				if (valueCase_ == (ValueOneofCase)90)
				{
					goto __obf_state_50_35;
				}
				goto IL_1739;
			__obf_state_50_7:
				if (valueCase_ == (ValueOneofCase)(10))
				{
					goto __obf_state_50_181;
				}
				goto IL_20ac;
			__obf_state_50_120:
				if (valueCase_ == (ValueOneofCase)18)
				{
					goto __obf_state_50_109;
				}
				goto IL_2f19;
			__obf_state_50_125:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((399458781), (399458647)))), (((byte)ExprUtility.Add((2018297415), (-2018297411)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteDifficultyScript));
				goto IL_0bc9;
			__obf_state_50_158:
				if (valueCase_ == (ValueOneofCase)60)
				{
					goto __obf_state_50_12;
				}
				goto IL_2a79;
			__obf_state_50_150:
				if (valueCase_ == (ValueOneofCase)37)
				{
					goto __obf_state_50_148;
				}
				goto IL_1682;
			__obf_state_50_80:
				if (valueCase_ == (ValueOneofCase)(33))
				{
					goto __obf_state_50_190;
				}
				goto IL_1c2c;
			__obf_state_50_50:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-890109571), (890109613)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberFavorLevel));
				goto IL_10a1;
			__obf_state_50_121:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(146))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionScriptUnlockPresent));
				goto IL_0575;
			__obf_state_50_61:
				if (valueCase_ == (ValueOneofCase)72)
				{
					goto __obf_state_50_36;
				}
				goto IL_11cb;
			__obf_state_50_31:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)162)), (((byte)5)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryGrade));
				goto IL_2bbc;
			__obf_state_50_17:
				if (valueCase_ == (ValueOneofCase)109)
				{
					goto __obf_state_50_100;
				}
				goto IL_2b56;
			__obf_state_50_87:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-846042475), (-2037088262)))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionGuide));
				goto IL_2314;
			__obf_state_50_113:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)202)), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengePassAllVtuber));
				goto IL_1790;
			__obf_state_50_126:
				if (valueCase_ == (ValueOneofCase)(86))
				{
					goto __obf_state_50_104;
				}
				goto IL_1a06;
			__obf_state_50_56:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)6)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPVP));
				goto IL_0427;
			__obf_state_50_39:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1325544667), (1325544845)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetStoryInquiryTarget));
				goto IL_28a1;
			__obf_state_50_77:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(154))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateLoseRecoverCnt));
				goto IL_231f;
			__obf_state_50_36:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(194))), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeGlobalPassCnt));
				goto IL_11cb;
			__obf_state_50_57:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(130))), (((byte)6)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyUniqueIPID));
				goto IL_0854;
			__obf_state_50_43:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(218))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDefeatStreamer));
				goto IL_1929;
			__obf_state_50_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-846042475), (-2037088262)))), (((byte)5)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishInquiryTask));
				goto IL_2784;
			__obf_state_50_71:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((1449687789), (-2044524574)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDungeonResultCnt));
				goto IL_1fe0;
			__obf_state_50_119:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x17CF41DD ^ 399458647))), (((byte)6)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleWinWithExactVTypeStyle));
				goto IL_0f0b;
			__obf_state_50_128:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionNone));
				goto IL_043d;
			__obf_state_50_116:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)250)), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockCoachPrivilege));
				goto IL_2493;
			__obf_state_50_154:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)234)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockScriptID));
				goto IL_1a78;
			__obf_state_50_184:
				if (valueCase_ == (ValueOneofCase)(69))
				{
					goto __obf_state_50_199;
				}
				goto IL_1bfd;
			__obf_state_50_8:
				if (valueCase_ == (ValueOneofCase)82)
				{
					goto __obf_state_50_110;
				}
				goto IL_1a52;
			__obf_state_50_74:
				{
					if (valueCase_ == (ValueOneofCase)(0x21E7AF9D ^ 568831959))
					{
						goto __obf_state_50_2;
					}
					goto IL_244d;
				}
			IL_1a11:
				goto __obf_state_50_213;
			IL_1fe0:
				goto __obf_state_50_180;
			IL_0f75:
				goto __obf_state_50_24;
			IL_11cb:
				goto __obf_state_50_72;
			IL_0bc9:
				goto __obf_state_50_5;
			IL_0cef:
				goto __obf_state_50_86;
			IL_2ca1:
				goto __obf_state_50_208;
			IL_151f:
				goto __obf_state_50_189;
			IL_1c2c:
				goto __obf_state_50_26;
			IL_1790:
				goto __obf_state_50_74;
			IL_2292:
				goto __obf_state_50_55;
			IL_1a06:
				goto __obf_state_50_16;
			IL_0eea:
				goto __obf_state_50_140;
			IL_22ce:
				goto __obf_state_50_166;
			IL_0bdf:
				goto __obf_state_50_115;
			IL_2493:
				goto __obf_state_50_192;
			IL_132b:
				goto __obf_state_50_130;
			IL_2cfd:
				goto __obf_state_50_80;
			IL_1a78:
				goto __obf_state_50_21;
			IL_19d0:
				goto __obf_state_50_91;
			IL_2bc7:
				goto __obf_state_50_161;
			IL_1d95:
				goto __obf_state_50_122;
			IL_1739:
				goto __obf_state_50_49;
			IL_0854:
				goto __obf_state_50_15;
			IL_2071:
				goto __obf_state_50_123;
			IL_0f0b:
				goto __obf_state_50_198;
			IL_283b:
				goto __obf_state_50_102;
			IL_1dc0:
				goto __obf_state_50_45;
			IL_0427:
				goto __obf_state_50_169;
			IL_1929:
				goto __obf_state_50_124;
			IL_2066:
				goto __obf_state_50_143;
			IL_2569:
				goto __obf_state_50_156;
			IL_1f6e:
				goto __obf_state_50_37;
			IL_039c:
				goto __obf_state_50_59;
			IL_2314:
				goto __obf_state_50_160;
			IL_1af7:
				goto __obf_state_50_217;
			IL_1e5c:
				goto __obf_state_50_9;
			IL_1e3b:
				goto __obf_state_50_27;
			IL_2aef:
				goto __obf_state_50_210;
			IL_2b56:
				goto __obf_state_50_141;
			IL_0580:
				goto __obf_state_50_14;
			IL_0ebf:
				goto __obf_state_50_220;
			IL_244d:
				goto __obf_state_50_70;
			IL_09e1:
				goto __obf_state_50_99;
			IL_1051:
				goto __obf_state_50_212;
			IL_2784:
				goto __obf_state_50_82;
			IL_20ac:
				goto __obf_state_50_177;
			IL_3011:
				goto __obf_state_50_62;
			IL_2bbc:
				goto __obf_state_50_73;
			IL_0f00:
				goto __obf_state_50_111;
			IL_1e01:
				goto __obf_state_50_103;
			IL_0930:
				goto __obf_state_50_194;
			IL_1a52:
				goto __obf_state_50_92;
			IL_191e:
				goto __obf_state_50_52;
			IL_0520:
				goto __obf_state_50_64;
			IL_0de9:
				goto __obf_state_50_117;
			IL_19db:
				goto __obf_state_50_129;
			IL_1259:
				goto __obf_state_50_3;
			IL_05f7:
				goto __obf_state_50_185;
			IL_124e:
				goto __obf_state_50_134;
			IL_0ef5:
				goto __obf_state_50_176;
			IL_064e:
				goto __obf_state_50_144;
			IL_07fe:
				goto __obf_state_50_8;
			IL_28a1:
				goto __obf_state_50_95;
			IL_2a79:
				goto __obf_state_50_108;
			IL_1db5:
				goto __obf_state_50_33;
			IL_161c:
				goto __obf_state_50_28;
			IL_0575:
				goto __obf_state_50_209;
			IL_07c6:
				goto __obf_state_50_120;
			IL_2fd0:
				goto __obf_state_50_175;
			IL_043d:
				goto __obf_state_50_203;
			IL_0d9f:
				goto __obf_state_50_85;
			IL_1ae1:
				goto __obf_state_50_183;
			IL_28f8:
				goto __obf_state_50_151;
			IL_1785:
				goto __obf_state_50_126;
			IL_1682:
				goto __obf_state_50_60;
			IL_1e0c:
				goto __obf_state_50_191;
			IL_12df:
				goto __obf_state_50_201;
			IL_0b40:
				goto __obf_state_50_153;
			IL_1bfd:
				goto __obf_state_50_179;
			IL_184e:
				goto __obf_state_50_79;
			IL_2309:
				goto __obf_state_50_132;
			IL_0d05:
				goto __obf_state_50_53;
			IL_2d13:
				goto __obf_state_50_4;
			IL_1aec:
				goto __obf_state_50_89;
			IL_28c7:
				goto __obf_state_50_81;
			IL_2f03:
				goto __obf_state_50_171;
			IL_0618:
				goto __obf_state_50_61;
			IL_2e2c:
				goto __obf_state_50_7;
			IL_0643:
				goto __obf_state_50_139;
			IL_0448:
				goto __obf_state_50_20;
			IL_1391:
				goto __obf_state_50_78;
			IL_1d8a:
				goto __obf_state_50_58;
			IL_2d1e:
				goto __obf_state_50_107;
			IL_2f19:
				goto __obf_state_50_207;
			IL_25eb:
				goto __obf_state_50_162;
			IL_1d59:
				goto __obf_state_50_98;
			IL_060d:
				goto __obf_state_50_150;
			IL_10a1:
				goto __obf_state_50_101;
			IL_2149:
				goto __obf_state_50_69;
			IL_18c3:
				goto __obf_state_50_184;
			IL_2589:
				goto __obf_state_50_17;
			IL_115a:
				goto __obf_state_50_11;
			IL_1ecc:
				goto __obf_state_50_51;
			IL_25b8:
				goto __obf_state_50_65;
			IL_0453:
				goto __obf_state_50_197;
			IL_213e:
				goto __obf_state_50_30;
			IL_2ef8:
				goto __obf_state_50_163;
			IL_28d2:
				goto __obf_state_50_158;
			IL_231f:
				goto __obf_state_50_38;
			IL_1336:
				goto __obf_state_50_164;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 126;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (valueCase_ == (ValueOneofCase)(0x7D30D9B4 ^ 2100353423))
					{
						num = 184;
						continue;
					}
					goto IL_1e04;
				case 46:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleVtypeUltimateSkillCnt));
					goto IL_2a12;
				case 209:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-2142949513), (1299177083)))
					{
						num = 175;
						continue;
					}
					goto IL_0b69;
				case 39:
					if (valueCase_ == (ValueOneofCase)16)
					{
						num = 181;
						continue;
					}
					goto IL_1eae;
				case 195:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOnFieldCharacterCnt))));
					goto IL_135b;
				case 56:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionSendStreamerLetter));
					goto IL_131f;
				case 198:
					if (valueCase_ == (ValueOneofCase)85)
					{
						num = 41;
						continue;
					}
					goto IL_209a;
				case 70:
					if (valueCase_ == (ValueOneofCase)(101))
					{
						num = 119;
						continue;
					}
					goto IL_0391;
				case 184:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTeamNum));
					goto IL_1e04;
				case 0:
					if (valueCase_ == (ValueOneofCase)106)
					{
						num = 120;
						continue;
					}
					goto IL_26a0;
				case 114:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUsedCardCommonBattle))));
					goto IL_16d3;
				case 67:
					if (valueCase_ == (ValueOneofCase)(86))
					{
						num = 205;
						continue;
					}
					goto IL_0809;
				case 155:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetStoryInquiryClue))));
					goto IL_174c;
				case 172:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCardLevel));
					goto IL_2841;
				case 183:
					if (valueCase_ == (ValueOneofCase)(71))
					{
						num = 40;
						continue;
					}
					goto IL_06f1;
				case 25:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryGrade));
					goto IL_214e;
				case 11:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBoardStarNum));
					goto IL_1b81;
				case 151:
					if (valueCase_ == (ValueOneofCase)(20))
					{
						num = 6;
						continue;
					}
					goto IL_03b7;
				case 221:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeBossCount));
					goto IL_0595;
				case 66:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCollectPlot));
					goto IL_0b01;
				case 55:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivatePointCnt));
					goto IL_081f;
				case 161:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 208;
						continue;
					}
					goto IL_1bcd;
				case 217:
					if (valueCase_ == (ValueOneofCase)(61))
					{
						num = 154;
						continue;
					}
					goto IL_0dd3;
				case 72:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((597055633), (597055631)))
					{
						num = 14;
						continue;
					}
					goto IL_2ad3;
				case 222:
					if (valueCase_ == (ValueOneofCase)55)
					{
						num = 162;
						continue;
					}
					goto IL_26e2;
				case 21:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockVtuberAndStar))));
					goto IL_2899;
				case 20:
					if (valueCase_ == (ValueOneofCase)104)
					{
						num = 63;
						continue;
					}
					goto IL_1862;
				case 165:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStatusCharacterPressure))));
					goto IL_1eed;
				case 138:
					if (valueCase_ == (ValueOneofCase)(31))
					{
						num = 26;
						continue;
					}
					goto IL_1108;
				case 28:
					if (valueCase_ == (ValueOneofCase)(24))
					{
						num = 34;
						continue;
					}
					goto IL_2079;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((878968331), (-878968291)))
					{
						num = 211;
						continue;
					}
					goto IL_0f92;
				case 120:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeSpecifiedCount))));
					goto IL_26a0;
				case 57:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateResultLevelRecord))));
					goto IL_26ab;
				case 134:
					if (valueCase_ == (ValueOneofCase)(35))
					{
						num = 42;
						continue;
					}
					goto IL_1fc6;
				case 33:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUseItem))));
					goto IL_2a07;
				case 91:
					if (valueCase_ == (ValueOneofCase)(69))
					{
						num = 93;
						continue;
					}
					goto IL_0e0d;
				case 123:
					if (valueCase_ == (ValueOneofCase)(67))
					{
						num = 193;
						continue;
					}
					goto IL_1f1b;
				case 127:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengePassAllVtuber))))));
					goto IL_18b9;
				case 139:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteScriptCnt))));
					goto IL_1bc2;
				case 192:
					if (valueCase_ == (ValueOneofCase)109)
					{
						num = 221;
						continue;
					}
					goto IL_0595;
				case 101:
					if (valueCase_ == (ValueOneofCase)(0x7C58273A ^ 2086152043))
					{
						num = 31;
						continue;
					}
					goto IL_0860;
				case 190:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockBattleVtypeStyle))));
					goto IL_14a5;
				case 143:
					if (valueCase_ == (ValueOneofCase)(50))
					{
						num = 170;
						continue;
					}
					goto IL_0a39;
				case 100:
					if (valueCase_ == (ValueOneofCase)60)
					{
						num = 87;
						continue;
					}
					goto IL_04b9;
				case 122:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyUniqueIPID));
					goto IL_1cde;
				case 174:
					if (valueCase_ == (ValueOneofCase)87)
					{
						num = 9;
						continue;
					}
					goto IL_13a8;
				case 178:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1623632489), (-1807565381)))
					{
						num = 56;
						continue;
					}
					goto IL_131f;
				case 93:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteBattle));
					goto IL_0e0d;
				case 41:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFollowNum))));
					goto IL_209a;
				case 19:
					if (valueCase_ == (ValueOneofCase)(91))
					{
						num = 172;
						continue;
					}
					goto IL_2841;
				case 185:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((961009273), (-355420265)))
					{
						num = 199;
						continue;
					}
					goto IL_2634;
				case 64:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleVtypeDungeonCnt))));
					goto IL_2779;
				case 111:
					if (valueCase_ == (ValueOneofCase)(97))
					{
						num = 58;
						continue;
					}
					goto IL_0f18;
				case 58:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleWinWithExactVTypeStyle))));
					goto IL_0f18;
				case 166:
					if (valueCase_ == (ValueOneofCase)(25))
					{
						num = 105;
						continue;
					}
					goto IL_1619;
				case 148:
					if (valueCase_ == (ValueOneofCase)108)
					{
						num = 196;
						continue;
					}
					goto IL_1c06;
				case 137:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishInquiryTask));
					goto IL_07b6;
				case 177:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 139;
						continue;
					}
					goto IL_1bc2;
				case 187:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetItemCnt))));
					goto IL_1ee2;
				case 133:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionPlayerLevel));
					goto IL_1c62;
				case 29:
					if (valueCase_ == (ValueOneofCase)(33))
					{
						num = 180;
						continue;
					}
					goto IL_1181;
				case 211:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOnlyOneOnFieldCharacter))));
					goto IL_0f92;
				case 2:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-253563510), (253563575)))
					{
						num = 60;
						continue;
					}
					goto IL_04df;
				case 141:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleUseUltimateSkillCnt))));
					goto IL_1883;
				case 205:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberStar));
					goto IL_0809;
				case 78:
					if (valueCase_ == (ValueOneofCase)37)
					{
						num = 74;
						continue;
					}
					goto IL_24c1;
				case 116:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionGuide))))));
					goto IL_05d7;
				case 113:
					if (valueCase_ == (ValueOneofCase)57)
					{
						num = 167;
						continue;
					}
					goto IL_0925;
				case 52:
					if (valueCase_ == (ValueOneofCase)18)
					{
						num = 37;
						continue;
					}
					goto IL_0f23;
				case 112:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleContinueWinCnt));
					goto IL_172b;
				case 51:
					if (valueCase_ == (ValueOneofCase)(54))
					{
						num = 112;
						continue;
					}
					goto IL_172b;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStoryUnlockAchievement))))));
					goto IL_03b7;
				case 103:
					if (valueCase_ == (ValueOneofCase)9)
					{
						num = 187;
						continue;
					}
					goto IL_1ee2;
				case 119:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPVP))));
					goto IL_0391;
				case 200:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPvpLadderCnt))));
					goto IL_0409;
				case 110:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishScriptResultIDs))));
					goto IL_151e;
				case 76:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((2107430259), (2107430211)))
					{
						num = 116;
						continue;
					}
					goto IL_05d7;
				case 37:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTotalPvpArenaWinCnt));
					goto IL_0f23;
				case 136:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionPlayStory))))));
					goto IL_1335;
				case 80:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryTower))));
					goto IL_2728;
				case 95:
					if (valueCase_ == (ValueOneofCase)47)
					{
						num = 136;
						continue;
					}
					goto IL_1335;
				case 97:
					if (valueCase_ == (ValueOneofCase)76)
					{
						num = 33;
						continue;
					}
					goto IL_2a07;
				case 22:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompletePvpArenaTimes));
					goto IL_16c8;
				case 191:
					if (valueCase_ == (ValueOneofCase)102)
					{
						num = 124;
						continue;
					}
					goto IL_29e6;
				case 153:
					if (valueCase_ == (ValueOneofCase)28)
					{
						num = 141;
						continue;
					}
					goto IL_1883;
				case 158:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartCultivateScript))));
					goto IL_0c70;
				case 167:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryMvpCnt))));
					goto IL_0925;
				case 186:
					if (_unknownFields != null)
					{
						num = 50;
						continue;
					}
					break;
				case 34:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardLevel))));
					goto IL_2079;
				case 212:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 223;
						continue;
					}
					goto IL_288e;
				case 196:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionWatchReturnGiftStory));
					goto IL_1c06;
				case 150:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleTotalWinCnt))))));
					goto IL_0414;
				case 175:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockScriptID))))));
					goto IL_0b69;
				case 115:
					if (valueCase_ == (ValueOneofCase)105)
					{
						num = 71;
						continue;
					}
					goto IL_0692;
				case 85:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionParticipateCoach))));
					goto IL_0b0c;
				case 17:
					if (valueCase_ == (ValueOneofCase)110)
					{
						num = 22;
						continue;
					}
					goto IL_16c8;
				case 54:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeGlobalPassCnt));
					goto IL_2573;
				case 16:
					if (valueCase_ == (ValueOneofCase)(11))
					{
						num = 168;
						continue;
					}
					goto IL_1a52;
				case 7:
					if (valueCase_ == (ValueOneofCase)(44))
					{
						num = 66;
						continue;
					}
					goto IL_0b01;
				case 59:
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 88;
						continue;
					}
					goto IL_1a88;
				case 69:
					if (valueCase_ == (ValueOneofCase)13)
					{
						num = 129;
						continue;
					}
					goto IL_1911;
				case 44:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1637440739), (-1612686977)))
					{
						num = 85;
						continue;
					}
					goto IL_0b0c;
				case 173:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleHealthAmount))));
					goto IL_2568;
				case 12:
					if (valueCase_ == (ValueOneofCase)103)
					{
						num = 140;
						continue;
					}
					goto IL_1df9;
				case 109:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeSpecifiedWinCount))))));
					goto IL_1176;
				case 152:
					if (valueCase_ == (ValueOneofCase)(49))
					{
						num = 130;
						continue;
					}
					goto IL_1366;
				case 10:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2046740191), (-2046740113)))
					{
						num = 157;
						continue;
					}
					goto IL_2799;
				case 87:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateRating));
					goto IL_04b9;
				case 135:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetStoryInquiryTarget))));
					goto IL_24cc;
				case 147:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((968084791), (1396935756)))
					{
						num = 25;
						continue;
					}
					goto IL_214e;
				case 168:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionInheritCultivateCard));
					goto IL_1a52;
				case 43:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishNewBieGuideidList))));
					goto IL_1fd1;
				case 145:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockCoachPrivilege))))));
					goto IL_1d72;
				case 210:
					if (valueCase_ == (ValueOneofCase)(63))
					{
						num = 75;
						continue;
					}
					goto IL_26cc;
				case 182:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 84;
						continue;
					}
					goto IL_26c1;
				case 218:
					if (valueCase_ == (ValueOneofCase)75)
					{
						num = 11;
						continue;
					}
					goto IL_1b81;
				case 124:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeCount));
					goto IL_29e6;
				case 63:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeAllSumDamage));
					goto IL_1862;
				case 23:
					if (valueCase_ == (ValueOneofCase)(46))
					{
						num = 110;
						continue;
					}
					goto IL_151e;
				case 159:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberFavorLevel))));
					goto IL_26b6;
				case 32:
					if (valueCase_ == (ValueOneofCase)(88))
					{
						num = 132;
						continue;
					}
					goto IL_1d88;
				case 65:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-2053832094), (2053832183)))
					{
						num = 92;
						continue;
					}
					goto IL_1857;
				case 215:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionScriptSettleCellBoxStar))));
					goto IL_0fdd;
				case 31:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionIpUltimateSkillCnt));
					goto IL_0860;
				case 164:
					if (valueCase_ == (ValueOneofCase)98)
					{
						num = 133;
						continue;
					}
					goto IL_1c62;
				case 82:
					if (valueCase_ == (ValueOneofCase)107)
					{
						num = 109;
						continue;
					}
					goto IL_1176;
				case 99:
					if (valueCase_ == (ValueOneofCase)(83))
					{
						num = 200;
						continue;
					}
					goto IL_0409;
				case 89:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockAssistCardCnt))));
					goto IL_1340;
				case 9:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCoachPassNum))));
					goto IL_13a8;
				case 106:
					if (valueCase_ == (ValueOneofCase)5)
					{
						num = 159;
						continue;
					}
					goto IL_26b6;
				case 154:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTeamScore));
					goto IL_0dd3;
				case 128:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishInquiryPreTaskNum));
					goto IL_1878;
				case 60:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteDifficultyScript))));
					goto IL_04df;
				case 118:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((1139550335), (1714057636)))
					{
						num = 190;
						continue;
					}
					goto IL_14a5;
				case 5:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionActBlessLike))));
					goto IL_208f;
				case 13:
					if (valueCase_ == (ValueOneofCase)(10))
					{
						num = 108;
						continue;
					}
					goto IL_1d7d;
				case 179:
					if (valueCase_ == (ValueOneofCase)(94))
					{
						num = 96;
						continue;
					}
					goto IL_2606;
				case 121:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryEnd));
					goto IL_2959;
				case 108:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionScriptRefreshShopCnt))));
					goto IL_1d7d;
				case 156:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteCultivate));
					goto IL_1741;
				case 75:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionShopBuyCard));
					goto IL_26cc;
				case 15:
					if (valueCase_ == (ValueOneofCase)36)
					{
						num = 173;
						continue;
					}
					goto IL_2568;
				case 213:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((1449687789), (-2044524574)))
					{
						num = 128;
						continue;
					}
					goto IL_1878;
				case 45:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-239410172), (-239410129)))
					{
						num = 219;
						continue;
					}
					goto IL_06c3;
				case 24:
					if (valueCase_ == (ValueOneofCase)(53))
					{
						num = 150;
						continue;
					}
					goto IL_0414;
				case 197:
					if (valueCase_ == (ValueOneofCase)(12))
					{
						num = 158;
						continue;
					}
					goto IL_0c70;
				case 204:
					if (valueCase_ == (ValueOneofCase)(0x663CB294 ^ 1715253903))
					{
						num = 68;
						continue;
					}
					goto IL_048e;
				case 176:
					if (valueCase_ == (ValueOneofCase)(42))
					{
						num = 64;
						continue;
					}
					goto IL_2779;
				case 48:
					if (valueCase_ == (ValueOneofCase)34)
					{
						num = 195;
						continue;
					}
					goto IL_135b;
				case 4:
					if (valueCase_ == (ValueOneofCase)(0x21E7AF9D ^ 568831959))
					{
						num = 160;
						continue;
					}
					goto IL_0636;
				case 142:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-2060908889), (2060908989)))
					{
						num = 5;
						continue;
					}
					goto IL_208f;
				case 125:
					if (valueCase_ == (ValueOneofCase)(68))
					{
						num = 47;
						continue;
					}
					goto IL_08f4;
				case 14:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateTwoCharacterRelationLevel));
					goto IL_2ad3;
				case 193:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBombPressure))))));
					goto IL_1f1b;
				case 208:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockVtuberCnt));
					goto IL_1bcd;
				case 90:
					if (valueCase_ == (ValueOneofCase)(70))
					{
						num = 165;
						continue;
					}
					goto IL_1eed;
				case 219:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDefeatStreamer))));
					goto IL_06c3;
				case 132:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionWillPowerNum));
					goto IL_1d88;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateResultLevel))));
					goto IL_1008;
				case 50:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 169:
					if (valueCase_ == (ValueOneofCase)80)
					{
						num = 137;
						continue;
					}
					goto IL_07b6;
				case 38:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((537900291), (537900387)))
					{
						num = 122;
						continue;
					}
					goto IL_1cde;
				case 42:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleStalementAmount))));
					goto IL_1fc6;
				case 207:
					if (valueCase_ == (ValueOneofCase)8)
					{
						num = 8;
						continue;
					}
					goto IL_1008;
				case 40:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionActLoginDay))))));
					goto IL_06f1;
				case 201:
					if (valueCase_ == (ValueOneofCase)73)
					{
						num = 127;
						continue;
					}
					goto IL_18b9;
				case 105:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardStar));
					goto IL_1619;
				case 81:
					if (valueCase_ == (ValueOneofCase)(21))
					{
						num = 155;
						continue;
					}
					goto IL_174c;
				case 163:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((1790217990), (-1790217897)))
					{
						num = 215;
						continue;
					}
					goto IL_0fdd;
				case 162:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryPass))));
					goto IL_26e2;
				case 86:
					if (valueCase_ == (ValueOneofCase)72)
					{
						num = 54;
						continue;
					}
					goto IL_2573;
				case 35:
					if (valueCase_ == (ValueOneofCase)17)
					{
						num = 36;
						continue;
					}
					goto IL_0d33;
				case 36:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPvpArenaCnt));
					goto IL_0d33;
				case 88:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionNone));
					goto IL_1a88;
				case 47:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUsedIPIDFinshScript));
					goto IL_08f4;
				case 181:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateBuyCardCnt));
					goto IL_1eae;
				case 188:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleRebornCharacterCnt))));
					goto IL_1a7d;
				case 220:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((589979090), (-589979049)))
					{
						num = 46;
						continue;
					}
					goto IL_2a12;
				case 203:
					if (valueCase_ == (ValueOneofCase)(62))
					{
						num = 104;
						continue;
					}
					goto IL_24f7;
				case 107:
					if (valueCase_ == (ValueOneofCase)56)
					{
						num = 121;
						continue;
					}
					goto IL_2959;
				case 131:
					if (valueCase_ == (ValueOneofCase)7)
					{
						num = 83;
						continue;
					}
					goto IL_1f5d;
				case 98:
					if (valueCase_ == (ValueOneofCase)51)
					{
						num = 43;
						continue;
					}
					goto IL_1fd1;
				case 223:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberCaptainMemoryCardCnt))));
					goto IL_288e;
				case 71:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeUltimateSkillCnt));
					goto IL_0692;
				case 84:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDungeonWinCnt));
					goto IL_26c1;
				case 194:
					if (valueCase_ == (ValueOneofCase)(26))
					{
						num = 55;
						continue;
					}
					goto IL_081f;
				case 144:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateLoseRecoverCnt))))));
					goto IL_1d31;
				case 79:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionSettleScript));
					goto IL_2105;
				case 26:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOneRoundDodgeCnt));
					goto IL_1108;
				case 53:
					if (valueCase_ == (ValueOneofCase)90)
					{
						num = 61;
						continue;
					}
					goto IL_20b0;
				case 189:
					if (valueCase_ == (ValueOneofCase)(22))
					{
						num = 135;
						continue;
					}
					goto IL_24cc;
				case 73:
					if (valueCase_ == (ValueOneofCase)(79))
					{
						num = 145;
						continue;
					}
					goto IL_1d72;
				case 146:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 21;
						continue;
					}
					goto IL_2899;
				case 18:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSummonSurvivalCnt));
					goto IL_0d6f;
				case 199:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyACC));
					goto IL_2634;
				case 27:
					if (valueCase_ == (ValueOneofCase)23)
					{
						num = 89;
						continue;
					}
					goto IL_1340;
				case 117:
					if (valueCase_ == (ValueOneofCase)111)
					{
						num = 57;
						continue;
					}
					goto IL_26ab;
				case 62:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-603827156), (603827175)))
					{
						num = 144;
						continue;
					}
					goto IL_1d31;
				case 68:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateFirstOverPressure));
					goto IL_048e;
				case 140:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeWinCount))));
					goto IL_1df9;
				case 160:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeFinalBoss));
					goto IL_0636;
				case 180:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleTeamDamageTaken));
					goto IL_1181;
				case 104:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteCumulativeCultivate));
					goto IL_24f7;
				case 149:
					if (valueCase_ == (ValueOneofCase)(14))
					{
						num = 49;
						continue;
					}
					goto IL_2a6a;
				case 30:
					if (valueCase_ == (ValueOneofCase)66)
					{
						num = 156;
						continue;
					}
					goto IL_1741;
				case 171:
					if (valueCase_ == (ValueOneofCase)(39))
					{
						num = 18;
						continue;
					}
					goto IL_0d6f;
				case 170:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionScriptUnlockPresent));
					goto IL_0a39;
				case 130:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionFunctionUnlockPresent));
					goto IL_1366;
				case 102:
					if (valueCase_ == (ValueOneofCase)38)
					{
						num = 188;
						continue;
					}
					goto IL_1a7d;
				case 3:
					if (valueCase_ == (ValueOneofCase)64)
					{
						num = 114;
						continue;
					}
					goto IL_16d3;
				case 49:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberFavorCnt))));
					goto IL_2a6a;
				case 61:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionEquipAssist))));
					goto IL_20b0;
				case 214:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOneHitDamageCnt))));
					goto IL_0f51;
				case 74:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyEnoughValue));
					goto IL_24c1;
				case 77:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleUsePauseCnt));
					goto IL_0e91;
				case 206:
					if (valueCase_ == (ValueOneofCase)(52))
					{
						num = 80;
						continue;
					}
					goto IL_2728;
				case 94:
					if (valueCase_ == (ValueOneofCase)32)
					{
						num = 214;
						continue;
					}
					goto IL_0f51;
				case 157:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockCoachPrivilegeNum))));
					goto IL_2799;
				case 216:
					if (valueCase_ == (ValueOneofCase)(29))
					{
						num = 77;
						continue;
					}
					goto IL_0e91;
				case 129:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateCardCollect))))));
					goto IL_1911;
				case 96:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyGTE))));
					goto IL_2606;
				case 83:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDungeonResultCnt))));
					goto IL_1f5d;
				case 92:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCellBoxUnlockGrid));
					goto IL_1857;
				case 202:
					{
						if (valueCase_ == (ValueOneofCase)82)
						{
							num = 79;
							continue;
						}
						goto IL_2105;
					}
					IL_13a8:
					num = 143;
					continue;
					IL_1cde:
					num = 220;
					continue;
					IL_0e91:
					num = 113;
					continue;
					IL_0f51:
					num = 53;
					continue;
					IL_0b69:
					num = 32;
					continue;
					IL_04b9:
					num = 23;
					continue;
					IL_26a0:
					num = 29;
					continue;
					IL_0a39:
					num = 16;
					continue;
					IL_2a6a:
					num = 27;
					continue;
					IL_14a5:
					num = 28;
					continue;
					IL_0d6f:
					num = 95;
					continue;
					IL_0860:
					num = 182;
					continue;
					IL_20b0:
					num = 35;
					continue;
					IL_2105:
					num = 169;
					continue;
					IL_1d31:
					num = 115;
					continue;
					IL_1bc2:
					num = 73;
					continue;
					IL_1f5d:
					num = 151;
					continue;
					IL_18b9:
					num = 17;
					continue;
					IL_24f7:
					num = 209;
					continue;
					IL_1a7d:
					num = 86;
					continue;
					IL_1f1b:
					num = 19;
					continue;
					IL_0d33:
					num = 81;
					continue;
					IL_0391:
					num = 117;
					continue;
					IL_0e0d:
					num = 111;
					continue;
					IL_2a07:
					num = 99;
					continue;
					IL_1008:
					num = 72;
					continue;
					IL_1fc6:
					num = 204;
					continue;
					IL_08f4:
					num = 178;
					continue;
					IL_26ab:
					num = 201;
					continue;
					IL_0636:
					num = 76;
					continue;
					IL_2a12:
					num = 70;
					continue;
					IL_0f92:
					num = 101;
					continue;
					IL_048e:
					num = 45;
					continue;
					IL_209a:
					num = 183;
					continue;
					IL_2079:
					num = 15;
					continue;
					IL_06c3:
					num = 142;
					continue;
					IL_1741:
					num = 48;
					continue;
					IL_2959:
					num = 106;
					continue;
					IL_1108:
					num = 218;
					continue;
					IL_2606:
					num = 20;
					continue;
					IL_1d7d:
					num = 149;
					continue;
					IL_208f:
					num = 171;
					continue;
					IL_1eed:
					num = 39;
					continue;
					IL_1878:
					num = 212;
					continue;
					IL_1340:
					num = 186;
					continue;
					IL_131f:
					num = 62;
					continue;
					IL_1862:
					num = 1;
					continue;
					IL_0fdd:
					num = 174;
					continue;
					IL_2899:
					num = 44;
					continue;
					IL_1857:
					num = 138;
					continue;
					IL_1d88:
					num = 146;
					continue;
					IL_26b6:
					num = 91;
					continue;
					IL_26e2:
					num = 103;
					continue;
					IL_26c1:
					num = 107;
					continue;
					IL_135b:
					num = 12;
					continue;
					IL_26cc:
					num = 123;
					continue;
					IL_1d72:
					num = 90;
					continue;
					IL_1fd1:
					num = 24;
					continue;
					IL_2ad3:
					num = 176;
					continue;
					IL_24cc:
					num = 177;
					continue;
					IL_2799:
					num = 166;
					continue;
					IL_1366:
					num = 30;
					continue;
					IL_1176:
					num = 147;
					continue;
					IL_0dd3:
					num = 213;
					continue;
					IL_1df9:
					num = 202;
					continue;
					IL_2568:
					num = 69;
					continue;
					IL_1911:
					num = 98;
					continue;
					IL_1bcd:
					num = 0;
					continue;
					IL_1a88:
					num = 82;
					continue;
					IL_081f:
					num = 210;
					continue;
					IL_1a52:
					num = 67;
					continue;
					IL_2573:
					num = 100;
					continue;
					IL_0b0c:
					num = 52;
					continue;
					IL_0b01:
					num = 97;
					continue;
					IL_0692:
					num = 164;
					continue;
					IL_0414:
					num = 78;
					continue;
					IL_288e:
					num = 10;
					continue;
					IL_0595:
					num = 13;
					continue;
					IL_0c70:
					num = 198;
					continue;
					IL_1eae:
					num = 203;
					continue;
					IL_29e6:
					num = 2;
					continue;
					IL_16c8:
					num = 194;
					continue;
					IL_03b7:
					num = 207;
					continue;
					IL_2728:
					num = 189;
					continue;
					IL_1335:
					num = 38;
					continue;
					IL_1b81:
					num = 192;
					continue;
					IL_151e:
					num = 94;
					continue;
					IL_0409:
					num = 51;
					continue;
					IL_214e:
					num = 206;
					continue;
					IL_172b:
					num = 102;
					continue;
					IL_0f23:
					num = 118;
					continue;
					IL_0925:
					num = 222;
					continue;
					IL_05d7:
					num = 216;
					continue;
					IL_06f1:
					num = 3;
					continue;
					IL_24c1:
					num = 65;
					continue;
					IL_1883:
					num = 148;
					continue;
					IL_04df:
					num = 125;
					continue;
					IL_2841:
					num = 153;
					continue;
					IL_1181:
					num = 152;
					continue;
					IL_1c62:
					num = 185;
					continue;
					IL_1ee2:
					num = 59;
					continue;
					IL_07b6:
					num = 4;
					continue;
					IL_174c:
					num = 197;
					continue;
					IL_1c06:
					num = 217;
					continue;
					IL_1619:
					num = 131;
					continue;
					IL_1e04:
					num = 163;
					continue;
					IL_0f18:
					num = 191;
					continue;
					IL_2779:
					num = 7;
					continue;
					IL_0809:
					num = 134;
					continue;
					IL_2634:
					num = 179;
					continue;
					IL_16d3:
					num = 161;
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
			int num = 150;
			while (true)
			{
				switch (num)
				{
				case 283:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryTower == null)
					{
						num = 315;
						break;
					}
					goto IL_2379;
				case 56:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishInquiryPreTaskNum = (TaskCondition_FinishInquiryPreTaskNum)(new TaskCondition_FinishInquiryPreTaskNum());
					goto IL_2f73;
				case 228:
					((TaskCondition_ClientActionScriptUnlockPresent)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionScriptUnlockPresent)).MergeFrom((TaskCondition_ClientActionScriptUnlockPresent)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionClientActionScriptUnlockPresent));
					goto IL_1fa8;
				case 240:
					((TaskCondition_SettleScript)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionSettleScript)).MergeFrom((TaskCondition_SettleScript)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionSettleScript));
					goto IL_1fa8;
				case 155:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishInquiryTask == null)
					{
						num = 327;
						break;
					}
					goto IL_0be2;
				case 31:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionInheritCultivateCard = (Cfg.Taskconf.TaskCondition_InheritCultivateCard)(new TaskCondition_InheritCultivateCard());
					goto IL_2a25;
				case 216:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeAllSumDamage = (TaskCondition_VtuberChallengeAllSumDamage)(new TaskCondition_VtuberChallengeAllSumDamage());
					goto IL_0908;
				case 300:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivatePointCnt == null)
					{
						num = 178;
						break;
					}
					goto IL_2dea;
				case 312:
					((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberFavorLevel)).MergeFrom((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGetVtuberFavorLevel));
					goto IL_1fa8;
				case 225:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDungeonWinCnt = (Cfg.Taskconf.TaskCondition_DungeonWinCnt)(new TaskCondition_DungeonWinCnt());
					goto IL_1b8e;
				case 32:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOnlyOneOnFieldCharacter == null)
					{
						num = 91;
						break;
					}
					goto IL_2f27;
				case 328:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleUseUltimateSkillCnt == null)
					{
						num = 127;
						break;
					}
					goto IL_2bae;
				case 158:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartCultivateScript = (Cfg.Taskconf.TaskCondition_StartCultivateScript)(new TaskCondition_StartCultivateScript());
					goto IL_2ddf;
				case 57:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockVtuberCnt = (Cfg.Taskconf.TaskCondition_UnlockVtuberCnt)(new TaskCondition_UnlockVtuberCnt());
					goto IL_1e0d;
				case 200:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteScriptCnt == null)
					{
						num = 9;
						break;
					}
					goto IL_35f6;
				case 79:
					((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionPlayStory)).MergeFrom((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionClientActionPlayStory));
					goto IL_1fa8;
				case 323:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeSpecifiedCount == null)
					{
						num = 181;
						break;
					}
					goto IL_0e42;
				case 184:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeAllSumDamage == null)
					{
						num = 216;
						break;
					}
					goto IL_0908;
				case 207:
					((Cfg.Taskconf.TaskCondition_UnlockScriptID)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockScriptID)).MergeFrom((Cfg.Taskconf.TaskCondition_UnlockScriptID)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUnlockScriptID));
					goto IL_1fa8;
				case 105:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeUltimateSkillCnt == null)
					{
						num = 121;
						break;
					}
					goto IL_0651;
				case 18:
					((Cfg.Taskconf.TaskCondition_ScriptRefreshShopCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionScriptRefreshShopCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_ScriptRefreshShopCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionScriptRefreshShopCnt));
					goto IL_1fa8;
				case 278:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberCaptainMemoryCardCnt = (Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(new TaskCondition_GetVtuberCaptainMemoryCardCnt());
					goto IL_0cb2;
				case 252:
					((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetStoryInquiryTarget)).MergeFrom((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGetStoryInquiryTarget));
					goto IL_1fa8;
				case 139:
					((TaskCondition_VtuberChallengeBossCount)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeBossCount)).MergeFrom((TaskCondition_VtuberChallengeBossCount)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeBossCount));
					goto IL_1fa8;
				case 130:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTeamNum = (TaskCondition_TeamNum)(new TaskCondition_TeamNum());
					goto IL_1551;
				case 169:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetStoryInquiryTarget == null)
					{
						num = 10;
						break;
					}
					goto IL_27a5;
				case 333:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockAssistCardCnt = (Cfg.Taskconf.TaskCondition_UnlockAssistCardCnt)(new TaskCondition_UnlockAssistCardCnt());
					goto IL_09aa;
				case 281:
					((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleContinueWinCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGloryMemoryBattleContinueWinCnt));
					goto IL_1fa8;
				case 119:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionEquipAssist == null)
					{
						num = 73;
						break;
					}
					goto IL_27b0;
				case 127:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleUseUltimateSkillCnt = (Cfg.Taskconf.TaskCondition_BattleUseUltimateSkillCnt)(new TaskCondition_BattleUseUltimateSkillCnt());
					goto IL_2bae;
				case 3:
					((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionInheritCultivateCard)).MergeFrom((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionInheritCultivateCard));
					goto IL_1fa8;
				case 38:
					((TaskCondition_UseItem)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUseItem)).MergeFrom((TaskCondition_UseItem)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUseItem));
					goto IL_1fa8;
				case 118:
					((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberCaptainMemoryCardCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGetVtuberCaptainMemoryCardCnt));
					goto IL_1fa8;
				case 223:
					((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteScriptCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCompleteScriptCnt));
					goto IL_1fa8;
				case 64:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTeamScore == null)
					{
						num = 257;
						break;
					}
					goto IL_1b99;
				case 33:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeSpecifiedWinCount = (TaskCondition_VtuberChallengeSpecifiedWinCount)(new TaskCondition_VtuberChallengeSpecifiedWinCount());
					goto IL_0d7c;
				case 102:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateFirstOverPressure = (Cfg.Taskconf.TaskCondition_CultivateFirstOverPressure)(new TaskCondition_CultivateFirstOverPressure());
					goto IL_10c4;
				case 87:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionWatchReturnGiftStory = (TaskCondition_WatchReturnGiftStory)(new TaskCondition_WatchReturnGiftStory());
					goto IL_37d4;
				case 148:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDungeonResultCnt == null)
					{
						num = 41;
						break;
					}
					goto IL_2c69;
				case 98:
					((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockVtuberAndStar)).MergeFrom((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUnlockVtuberAndStar));
					goto IL_1fa8;
				case 201:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDefeatStreamer = (Cfg.Taskconf.TaskCondition_DefeatStreamer)(new TaskCondition_DefeatStreamer());
					goto IL_1ec5;
				case 131:
					((TaskCondition_CompleteCumulativeCultivate)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteCumulativeCultivate)).MergeFrom((TaskCondition_CompleteCumulativeCultivate)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCompleteCumulativeCultivate));
					goto IL_1fa8;
				case 213:
					((TaskCondition_VtuberChallengeSpecifiedCount)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeSpecifiedCount)).MergeFrom((TaskCondition_VtuberChallengeSpecifiedCount)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeSpecifiedCount));
					goto IL_1fa8;
				case 212:
					((TaskCondition_CompleteCultivate)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteCultivate)).MergeFrom((TaskCondition_CompleteCultivate)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCompleteCultivate));
					goto IL_1fa8;
				case 140:
					((TaskCondition_BattleSubKeyGTE)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyGTE)).MergeFrom((TaskCondition_BattleSubKeyGTE)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleSubKeyGTE));
					goto IL_1fa8;
				case 161:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockScriptID == null)
					{
						num = 282;
						break;
					}
					goto IL_1cdd;
				case 44:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPVP = (TaskCondition_StartPVP)(new TaskCondition_StartPVP());
					goto IL_1de2;
				case 80:
					((TaskCondition_FinishInquiryPreTaskNum)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishInquiryPreTaskNum)).MergeFrom((TaskCondition_FinishInquiryPreTaskNum)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionFinishInquiryPreTaskNum));
					goto IL_1fa8;
				case 145:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUsedIPIDFinshScript = (TaskCondition_UsedIPIDFinshScript)(new TaskCondition_UsedIPIDFinshScript());
					goto IL_3523;
				case 208:
					((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivatePointCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivatePointCnt));
					goto IL_1fa8;
				case 294:
					((TaskCondition_WillPowerNum)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionWillPowerNum)).MergeFrom((TaskCondition_WillPowerNum)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionWillPowerNum));
					goto IL_1fa8;
				case 92:
					((TaskCondition_FollowNum)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFollowNum)).MergeFrom((TaskCondition_FollowNum)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionFollowNum));
					goto IL_1fa8;
				case 109:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOneRoundDodgeCnt = (Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(new TaskCondition_BattleOneRoundDodgeCnt());
					goto IL_2089;
				case 165:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeBossCount == null)
					{
						num = 28;
						break;
					}
					goto IL_055d;
				case 171:
					((TaskCondition_GloryMemoryGrade)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryGrade)).MergeFrom((TaskCondition_GloryMemoryGrade)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGloryMemoryGrade));
					goto IL_1fa8;
				case 301:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleHealthAmount == null)
					{
						num = 111;
						break;
					}
					goto IL_2bee;
				case 163:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleVtypeDungeonCnt = (Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(new TaskCondition_BattleVtypeDungeonCnt());
					goto IL_15fb;
				case 290:
					((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOneHitDamageCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleOneHitDamageCnt));
					goto IL_1fa8;
				case 37:
					((TaskCondition_GloryMemoryMvpCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryMvpCnt)).MergeFrom((TaskCondition_GloryMemoryMvpCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGloryMemoryMvpCnt));
					goto IL_1fa8;
				case 237:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCollectPlot = (Cfg.Taskconf.TaskCondition_CollectPlot)(new TaskCondition_CollectPlot());
					goto IL_0fa3;
				case 21:
					((TaskCondition_CompleteBattle)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteBattle)).MergeFrom((TaskCondition_CompleteBattle)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCompleteBattle));
					goto IL_1fa8;
				case 254:
					((TaskCondition_VtuberChallengeSpecifiedWinCount)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeSpecifiedWinCount)).MergeFrom((TaskCondition_VtuberChallengeSpecifiedWinCount)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeSpecifiedWinCount));
					goto IL_1fa8;
				case 95:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateRating == null)
					{
						num = 100;
						break;
					}
					goto IL_17b5;
				case 97:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleStalementAmount == null)
					{
						num = 203;
						break;
					}
					goto IL_2df5;
				case 210:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUsedCardCommonBattle = (TaskCondition_UsedCardCommonBattle)(new TaskCondition_UsedCardCommonBattle());
					goto IL_37a4;
				case 193:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionNone == null)
					{
						num = 117;
						break;
					}
					goto IL_2582;
				case 218:
					((TaskCondition_ClientActionGuide)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionGuide)).MergeFrom((TaskCondition_ClientActionGuide)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionClientActionGuide));
					goto IL_1fa8;
				case 112:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteCumulativeCultivate = (TaskCondition_CompleteCumulativeCultivate)(new TaskCondition_CompleteCumulativeCultivate());
					goto IL_0f4d;
				case 122:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionScriptSettleCellBoxStar == null)
					{
						num = 194;
						break;
					}
					goto IL_1c13;
				case 267:
					((Cfg.Taskconf.TaskCondition_CultivateLoseRecoverCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateLoseRecoverCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_CultivateLoseRecoverCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivateLoseRecoverCnt));
					goto IL_1fa8;
				case 6:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionIpUltimateSkillCnt = (TaskCondition_IpUltimateSkillCnt)(new TaskCondition_IpUltimateSkillCnt());
					goto IL_2109;
				case 29:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishScriptResultIDs = (Cfg.Taskconf.TaskCondition_FinishScriptResultIDs)(new TaskCondition_FinishScriptResultIDs());
					goto IL_2d5f;
				case 26:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionScriptUnlockPresent == null)
					{
						num = 275;
						break;
					}
					goto IL_2905;
				case 110:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberFavorCnt = (Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(new TaskCondition_GetVtuberFavorCnt());
					goto IL_164e;
				case 121:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeUltimateSkillCnt = (TaskCondition_VtuberChallengeUltimateSkillCnt)(new TaskCondition_VtuberChallengeUltimateSkillCnt());
					goto IL_0651;
				case 160:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleVtypeUltimateSkillCnt = (Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(new TaskCondition_BattleVtypeUltimateSkillCnt());
					goto IL_342f;
				case 305:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleTeamDamageTaken = (Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(new TaskCondition_BattleTeamDamageTaken());
					goto IL_1526;
				case 133:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCardLevel == null)
					{
						num = 7;
						break;
					}
					goto IL_3351;
				case 34:
					((TaskCondition_ClientActionFunctionUnlockPresent)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionFunctionUnlockPresent)).MergeFrom((TaskCondition_ClientActionFunctionUnlockPresent)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionClientActionFunctionUnlockPresent));
					goto IL_1fa8;
				case 62:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStatusCharacterPressure == null)
					{
						num = 53;
						break;
					}
					goto IL_19c3;
				case 63:
					((TaskCondition_UnlockBattleVtypeStyle)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockBattleVtypeStyle)).MergeFrom((TaskCondition_UnlockBattleVtypeStyle)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUnlockBattleVtypeStyle));
					goto IL_1fa8;
				case 314:
					((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleVtypeDungeonCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleVtypeDungeonCnt));
					goto IL_1fa8;
				case 268:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionScriptRefreshShopCnt == null)
					{
						num = 123;
						break;
					}
					goto IL_0f17;
				case 106:
					((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleHealthAmount)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleHealthAmount));
					goto IL_1fa8;
				case 149:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleUsePauseCnt == null)
					{
						num = 324;
						break;
					}
					goto IL_0f63;
				case 9:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteScriptCnt = (Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(new TaskCondition_CompleteScriptCnt());
					goto IL_35f6;
				case 136:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeCount == null)
					{
						num = 143;
						break;
					}
					goto IL_21b6;
				case 143:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeCount = (TaskCondition_VtuberChallengeCount)(new TaskCondition_VtuberChallengeCount());
					goto IL_21b6;
				case 331:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockVtuberCnt == null)
					{
						num = 57;
						break;
					}
					goto IL_1e0d;
				case 120:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetStoryInquiryClue = (Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(new TaskCondition_GetStoryInquiryClue());
					goto IL_288b;
				case 261:
					((TaskCondition_FinishInquiryTask)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishInquiryTask)).MergeFrom((TaskCondition_FinishInquiryTask)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionFinishInquiryTask));
					goto IL_1fa8;
				case 28:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeBossCount = (TaskCondition_VtuberChallengeBossCount)(new TaskCondition_VtuberChallengeBossCount());
					goto IL_055d;
				case 4:
					((TaskCondition_BattleWinWithExactVTypeStyle)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleWinWithExactVTypeStyle)).MergeFrom((TaskCondition_BattleWinWithExactVTypeStyle)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleWinWithExactVTypeStyle));
					goto IL_1fa8;
				case 101:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionPlayerLevel = (TaskCondition_PlayerLevel)(new TaskCondition_PlayerLevel());
					goto IL_1279;
				case 53:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStatusCharacterPressure = (TaskCondition_StatusCharacterPressure)(new TaskCondition_StatusCharacterPressure());
					goto IL_19c3;
				case 166:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengePassAllVtuber = (TaskCondition_VtuberChallengePassAllVtuber)(new TaskCondition_VtuberChallengePassAllVtuber());
					goto IL_136e;
				case 299:
					((Cfg.Taskconf.TaskCondition_BattleUseUltimateSkillCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleUseUltimateSkillCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleUseUltimateSkillCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleUseUltimateSkillCnt));
					goto IL_1fa8;
				case 292:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUsedIPIDFinshScript == null)
					{
						num = 145;
						break;
					}
					goto IL_3523;
				case 50:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionPlayerLevel == null)
					{
						num = 101;
						break;
					}
					goto IL_1279;
				case 273:
					((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleTotalWinCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGloryMemoryBattleTotalWinCnt));
					goto IL_1fa8;
				case 71:
					((Cfg.Taskconf.TaskCondition_StartPvpArenaCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPvpArenaCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_StartPvpArenaCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionStartPvpArenaCnt));
					goto IL_1fa8;
				case 272:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetItemCnt == null)
					{
						num = 266;
						break;
					}
					goto IL_2c95;
				case 247:
					((Cfg.Taskconf.TaskCondition_DungeonResultCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDungeonResultCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_DungeonResultCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionDungeonResultCnt));
					goto IL_1fa8;
				case 146:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardLevel == null)
					{
						num = 159;
						break;
					}
					goto IL_2d8f;
				case 141:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDefeatStreamer == null)
					{
						num = 201;
						break;
					}
					goto IL_1ec5;
				case 221:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartCultivateScript == null)
					{
						num = 158;
						break;
					}
					goto IL_2ddf;
				case 86:
					((TaskCondition_UsedCardCommonBattle)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUsedCardCommonBattle)).MergeFrom((TaskCondition_UsedCardCommonBattle)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUsedCardCommonBattle));
					goto IL_1fa8;
				case 236:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyACC == null)
					{
						num = 260;
						break;
					}
					goto IL_2140;
				case 178:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivatePointCnt = (Cfg.Taskconf.TaskCondition_CultivatePointCnt)(new TaskCondition_CultivatePointCnt());
					goto IL_2dea;
				case 42:
					((TaskCondition_IpUltimateSkillCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionIpUltimateSkillCnt)).MergeFrom((TaskCondition_IpUltimateSkillCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionIpUltimateSkillCnt));
					goto IL_1fa8;
				case 186:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCellBoxUnlockGrid == null)
					{
						num = 43;
						break;
					}
					goto IL_26ab;
				case 330:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleVtypeDungeonCnt == null)
					{
						num = 163;
						break;
					}
					goto IL_15fb;
				case 180:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSummonSurvivalCnt = (Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(new TaskCondition_BattleSummonSurvivalCnt());
					goto IL_1cad;
				case 25:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionActLoginDay == null)
					{
						num = 96;
						break;
					}
					goto IL_3474;
				case 137:
					((TaskCondition_VtuberChallengeWinCount)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeWinCount)).MergeFrom((TaskCondition_VtuberChallengeWinCount)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeWinCount));
					goto IL_1fa8;
				case 327:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishInquiryTask = (TaskCondition_FinishInquiryTask)(new TaskCondition_FinishInquiryTask());
					goto IL_0be2;
				case 321:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUseItem = (TaskCondition_UseItem)(new TaskCondition_UseItem());
					goto IL_13d3;
				case 124:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockCoachPrivilegeNum == null)
					{
						num = 115;
						break;
					}
					goto IL_0720;
				case 277:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryEnd == null)
					{
						num = 211;
						break;
					}
					goto IL_3735;
				case 293:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryMvpCnt == null)
					{
						num = 320;
						break;
					}
					goto IL_1e02;
				case 217:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyUniqueIPID == null)
					{
						num = 302;
						break;
					}
					goto IL_2028;
				case 11:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionActBlessLike = (TaskCondition_ActBlessLike)(new TaskCondition_ActBlessLike());
					goto IL_057d;
				case 93:
					((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOneRoundDodgeCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleOneRoundDodgeCnt));
					goto IL_1fa8;
				case 134:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStoryUnlockAchievement = (Cfg.Taskconf.TaskCondition_StoryUnlockAchievement)(new TaskCondition_StoryUnlockAchievement());
					goto IL_211f;
				case 205:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionWatchReturnGiftStory == null)
					{
						num = 87;
						break;
					}
					goto IL_37d4;
				case 251:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateBuyCardCnt == null)
					{
						num = 263;
						break;
					}
					goto IL_2880;
				case 255:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateCardCollect == null)
					{
						num = 310;
						break;
					}
					goto IL_1012;
				case 318:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionShopBuyCard == null)
					{
						num = 249;
						break;
					}
					goto IL_1794;
				case 188:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleVtypeUltimateSkillCnt == null)
					{
						num = 160;
						break;
					}
					goto IL_342f;
				case 138:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockCoachPrivilege == null)
					{
						num = 289;
						break;
					}
					goto IL_2073;
				case 176:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOneHitDamageCnt == null)
					{
						num = 156;
						break;
					}
					goto IL_0bed;
				case 284:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberFavorCnt == null)
					{
						num = 110;
						break;
					}
					goto IL_164e;
				case 77:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPvpLadderCnt = (TaskCondition_StartPvpLadderCnt)(new TaskCondition_StartPvpLadderCnt());
					goto IL_2499;
				case 275:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionScriptUnlockPresent = (TaskCondition_ClientActionScriptUnlockPresent)(new TaskCondition_ClientActionScriptUnlockPresent());
					goto IL_2905;
				case 69:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryGrade = (TaskCondition_GloryMemoryGrade)(new TaskCondition_GloryMemoryGrade());
					goto IL_05fc;
				case 253:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateLoseRecoverCnt == null)
					{
						num = 2;
						break;
					}
					goto IL_2b18;
				case 199:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFollowNum == null)
					{
						num = 296;
						break;
					}
					goto IL_2945;
				case 147:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishScriptResultIDs == null)
					{
						num = 29;
						break;
					}
					goto IL_2d5f;
				case 15:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUseItem == null)
					{
						num = 321;
						break;
					}
					goto IL_13d3;
				case 185:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCoachPassNum == null)
					{
						num = 83;
						break;
					}
					goto IL_3621;
				case 243:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleWinWithExactVTypeStyle == null)
					{
						num = 187;
						break;
					}
					goto IL_15f0;
				case 76:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionParticipateCoach = (TaskCondition_ParticipateCoach)(new TaskCondition_ParticipateCoach());
					goto IL_2008;
				case 157:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOnFieldCharacterCnt == null)
					{
						num = 264;
						break;
					}
					goto IL_1165;
				case 190:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockBattleVtypeStyle == null)
					{
						num = 219;
						break;
					}
					goto IL_29a0;
				case 197:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStoryUnlockAchievement == null)
					{
						num = 134;
						break;
					}
					goto IL_211f;
				case 259:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockVtuberAndStar = (Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(new TaskCondition_UnlockVtuberAndStar());
					goto IL_2fd3;
				case 260:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyACC = (TaskCondition_BattleSubKeyACC)(new TaskCondition_BattleSubKeyACC());
					goto IL_2140;
				case 230:
					((TaskCondition_ActLoginDay)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionActLoginDay)).MergeFrom((TaskCondition_ActLoginDay)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionActLoginDay));
					goto IL_1fa8;
				case 111:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleHealthAmount = (Cfg.Taskconf.TaskCondition_BattleHealthAmount)(new TaskCondition_BattleHealthAmount());
					goto IL_2bee;
				case 126:
					((TaskCondition_ParticipateCoach)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionParticipateCoach)).MergeFrom((TaskCondition_ParticipateCoach)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionParticipateCoach));
					goto IL_1fa8;
				case 103:
					((Cfg.Taskconf.TaskCondition_StartCultivateScript)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartCultivateScript)).MergeFrom((Cfg.Taskconf.TaskCondition_StartCultivateScript)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionStartCultivateScript));
					goto IL_1fa8;
				case 90:
					((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateCardCollect)).MergeFrom((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivateCardCollect));
					goto IL_1fa8;
				case 241:
					((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleVtypeUltimateSkillCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleVtypeUltimateSkillCnt));
					goto IL_1fa8;
				case 202:
					((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyEnoughValue)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleSubKeyEnoughValue));
					goto IL_1fa8;
				case 288:
					((TaskCondition_BattleSubKeyACC)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyACC)).MergeFrom((TaskCondition_BattleSubKeyACC)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleSubKeyACC));
					goto IL_1fa8;
				case 215:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeWinCount == null)
					{
						num = 311;
						break;
					}
					goto IL_27db;
				case 59:
					((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryTower)).MergeFrom((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGloryMemoryTower));
					goto IL_1fa8;
				case 75:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeGlobalPassCnt = (TaskCondition_VtuberChallengeGlobalPassCnt)(new TaskCondition_VtuberChallengeGlobalPassCnt());
					goto IL_2850;
				case 100:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateRating = (TaskCondition_CultivateRating)(new TaskCondition_CultivateRating());
					goto IL_17b5;
				case 257:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTeamScore = (TaskCondition_TeamScore)(new TaskCondition_TeamScore());
					goto IL_1b99;
				case 297:
					((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryPass)).MergeFrom((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGloryMemoryCircleStoryPass));
					goto IL_1fa8;
				case 270:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateTwoCharacterRelationLevel == null)
					{
						num = 0;
						break;
					}
					goto IL_2a05;
				case 88:
					((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateBuyCardCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivateBuyCardCnt));
					goto IL_1fa8;
				case 168:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateFirstOverPressure == null)
					{
						num = 102;
						break;
					}
					goto IL_10c4;
				case 211:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryEnd = (Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(new TaskCondition_GloryMemoryCircleStoryEnd());
					goto IL_3735;
				case 231:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleTotalWinCnt == null)
					{
						num = 304;
						break;
					}
					goto IL_0bb2;
				case 154:
					((TaskCondition_PlayerLevel)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionPlayerLevel)).MergeFrom((TaskCondition_PlayerLevel)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionPlayerLevel));
					goto IL_1fa8;
				case 173:
					((TaskCondition_ScriptSettleCellBoxStar)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionScriptSettleCellBoxStar)).MergeFrom((TaskCondition_ScriptSettleCellBoxStar)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionScriptSettleCellBoxStar));
					goto IL_1fa8;
				case 8:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionIpUltimateSkillCnt == null)
					{
						num = 6;
						break;
					}
					goto IL_2109;
				case 174:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionGuide = (TaskCondition_ClientActionGuide)(new TaskCondition_ClientActionGuide());
					goto IL_1f52;
				case 144:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleContinueWinCnt == null)
					{
						num = 307;
						break;
					}
					goto IL_2fc8;
				case 108:
					((Cfg.Taskconf.TaskCondition_FinishScriptResultIDs)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishScriptResultIDs)).MergeFrom((Cfg.Taskconf.TaskCondition_FinishScriptResultIDs)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionFinishScriptResultIDs));
					goto IL_1fa8;
				case 107:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeGlobalPassCnt == null)
					{
						num = 75;
						break;
					}
					goto IL_2850;
				case 320:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryMvpCnt = (TaskCondition_GloryMemoryMvpCnt)(new TaskCondition_GloryMemoryMvpCnt());
					goto IL_1e02;
				case 20:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBoardStarNum = (TaskCondition_BoardStarNum)(new TaskCondition_BoardStarNum());
					goto IL_1a18;
				case 244:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberStar = (TaskCondition_VtuberStar)(new TaskCondition_VtuberStar());
					goto IL_2c3e;
				case 295:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengePassAllVtuber == null)
					{
						num = 166;
						break;
					}
					goto IL_136e;
				case 89:
					((TaskCondition_TeamScore)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTeamScore)).MergeFrom((TaskCondition_TeamScore)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionTeamScore));
					goto IL_1fa8;
				case 310:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateCardCollect = (Cfg.Taskconf.TaskCondition_CultivateCardCollect)(new TaskCondition_CultivateCardCollect());
					goto IL_1012;
				case 276:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateResultLevelRecord == null)
					{
						num = 72;
						break;
					}
					goto IL_2068;
				case 2:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateLoseRecoverCnt = (Cfg.Taskconf.TaskCondition_CultivateLoseRecoverCnt)(new TaskCondition_CultivateLoseRecoverCnt());
					goto IL_2b18;
				case 306:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteDifficultyScript = (TaskCondition_CompleteDifficultyScript)(new TaskCondition_CompleteDifficultyScript());
					goto IL_0f58;
				case 269:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleRebornCharacterCnt == null)
					{
						num = 61;
						break;
					}
					goto IL_32fa;
				case 35:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBombPressure == null)
					{
						num = 24;
						break;
					}
					goto IL_2925;
				case 170:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeSpecifiedWinCount == null)
					{
						num = 33;
						break;
					}
					goto IL_0d7c;
				case 181:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeSpecifiedCount = (TaskCondition_VtuberChallengeSpecifiedCount)(new TaskCondition_VtuberChallengeSpecifiedCount());
					goto IL_0e42;
				case 263:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateBuyCardCnt = (Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(new TaskCondition_CultivateBuyCardCnt());
					goto IL_2880;
				case 114:
					((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardLevel)).MergeFrom((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUpgradeAssistCardLevel));
					goto IL_1fa8;
				case 60:
					((TaskCondition_BombPressure)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBombPressure)).MergeFrom((TaskCondition_BombPressure)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBombPressure));
					goto IL_1fa8;
				case 245:
					((Cfg.Taskconf.TaskCondition_None)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionNone)).MergeFrom((Cfg.Taskconf.TaskCondition_None)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionNone));
					goto IL_1fa8;
				case 182:
					((TaskCondition_WatchReturnGiftStory)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionWatchReturnGiftStory)).MergeFrom((TaskCondition_WatchReturnGiftStory)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionWatchReturnGiftStory));
					goto IL_1fa8;
				case 262:
					((TaskCondition_CoachPassNum)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCoachPassNum)).MergeFrom((TaskCondition_CoachPassNum)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCoachPassNum));
					goto IL_1fa8;
				case 99:
					((TaskCondition_ActBlessLike)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionActBlessLike)).MergeFrom((TaskCondition_ActBlessLike)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionActBlessLike));
					goto IL_1fa8;
				case 192:
					((TaskCondition_VtuberStar)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberStar)).MergeFrom((TaskCondition_VtuberStar)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberStar));
					goto IL_1fa8;
				case 72:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateResultLevelRecord = (TaskCondition_CultivateResultLevelRecord)(new TaskCondition_CultivateResultLevelRecord());
					goto IL_2068;
				case 27:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteBattle == null)
					{
						num = 125;
						break;
					}
					goto IL_2114;
				case 153:
					((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardStar)).MergeFrom((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUpgradeAssistCardStar));
					goto IL_1fa8;
				case 279:
					((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSummonSurvivalCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleSummonSurvivalCnt));
					goto IL_1fa8;
				case 36:
					((TaskCondition_VtuberChallengeCount)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeCount)).MergeFrom((TaskCondition_VtuberChallengeCount)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeCount));
					goto IL_1fa8;
				case 233:
					((TaskCondition_BattleSubKeyUniqueIPID)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyUniqueIPID)).MergeFrom((TaskCondition_BattleSubKeyUniqueIPID)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleSubKeyUniqueIPID));
					goto IL_1fa8;
				case 125:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteBattle = (TaskCondition_CompleteBattle)(new TaskCondition_CompleteBattle());
					goto IL_2114;
				case 289:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockCoachPrivilege = (TaskCondition_UnlockCoachPrivilege)(new TaskCondition_UnlockCoachPrivilege());
					goto IL_2073;
				case 219:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockBattleVtypeStyle = (TaskCondition_UnlockBattleVtypeStyle)(new TaskCondition_UnlockBattleVtypeStyle());
					goto IL_29a0;
				case 43:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCellBoxUnlockGrid = (TaskCondition_CellBoxUnlockGrid)(new TaskCondition_CellBoxUnlockGrid());
					goto IL_26ab;
				case 291:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberStar == null)
					{
						num = 244;
						break;
					}
					goto IL_2c3e;
				case 303:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryPass = (Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(new TaskCondition_GloryMemoryCircleStoryPass());
					goto IL_09b5;
				case 232:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteCumulativeCultivate == null)
					{
						num = 112;
						break;
					}
					goto IL_0f4d;
				case 142:
					((TaskCondition_VtuberChallengePassAllVtuber)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengePassAllVtuber)).MergeFrom((TaskCondition_VtuberChallengePassAllVtuber)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengePassAllVtuber));
					goto IL_1fa8;
				case 224:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyGTE = (TaskCondition_BattleSubKeyGTE)(new TaskCondition_BattleSubKeyGTE());
					goto IL_07c8;
				case 198:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockVtuberAndStar == null)
					{
						num = 259;
						break;
					}
					goto IL_2fd3;
				case 227:
					((Cfg.Taskconf.TaskCondition_StoryUnlockAchievement)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStoryUnlockAchievement)).MergeFrom((Cfg.Taskconf.TaskCondition_StoryUnlockAchievement)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionStoryUnlockAchievement));
					goto IL_1fa8;
				case 67:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionPlayStory == null)
					{
						num = 30;
						break;
					}
					goto IL_171d;
				case 325:
					((TaskCondition_CompleteDifficultyScript)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteDifficultyScript)).MergeFrom((TaskCondition_CompleteDifficultyScript)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCompleteDifficultyScript));
					goto IL_1fa8;
				case 322:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionGuide == null)
					{
						num = 174;
						break;
					}
					goto IL_1f52;
				case 196:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeFinalBoss = (TaskCondition_VtuberChallengeFinalBoss)(new TaskCondition_VtuberChallengeFinalBoss());
					goto IL_18e4;
				case 304:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleTotalWinCnt = (Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(new TaskCondition_GloryMemoryBattleTotalWinCnt());
					goto IL_0bb2;
				case 164:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDungeonWinCnt == null)
					{
						num = 225;
						break;
					}
					goto IL_1b8e;
				case 84:
					((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberFavorCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGetVtuberFavorCnt));
					goto IL_1fa8;
				case 315:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryTower = (Cfg.Taskconf.TaskCondition_GloryMemoryTower)(new TaskCondition_GloryMemoryTower());
					goto IL_2379;
				case 172:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionFunctionUnlockPresent == null)
					{
						num = 191;
						break;
					}
					goto IL_0736;
				case 222:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberCaptainMemoryCardCnt == null)
					{
						num = 278;
						break;
					}
					goto IL_0cb2;
				case 22:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteCultivate == null)
					{
						num = 23;
						break;
					}
					goto IL_0b17;
				case 307:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleContinueWinCnt = (Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(new TaskCondition_GloryMemoryBattleContinueWinCnt());
					goto IL_2fc8;
				case 274:
					((TaskCondition_EquipAssist)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionEquipAssist)).MergeFrom((TaskCondition_EquipAssist)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionEquipAssist));
					goto IL_1fa8;
				case 206:
					((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryEnd)).MergeFrom((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGloryMemoryCircleStoryEnd));
					goto IL_1fa8;
				case 329:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPVP == null)
					{
						num = 44;
						break;
					}
					goto IL_1de2;
				case 135:
					((TaskCondition_CompletePvpArenaTimes)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompletePvpArenaTimes)).MergeFrom((TaskCondition_CompletePvpArenaTimes)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCompletePvpArenaTimes));
					goto IL_1fa8;
				case 51:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPvpLadderCnt == null)
					{
						num = 77;
						break;
					}
					goto IL_2499;
				case 280:
					((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleRebornCharacterCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleRebornCharacterCnt));
					goto IL_1fa8;
				case 159:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardLevel = (Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(new TaskCondition_UpgradeAssistCardLevel());
					goto IL_2d8f;
				case 316:
					((TaskCondition_SendStreamerLetter)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionSendStreamerLetter)).MergeFrom((TaskCondition_SendStreamerLetter)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionSendStreamerLetter));
					goto IL_1fa8;
				case 167:
					((TaskCondition_ShopBuyCard)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionShopBuyCard)).MergeFrom((TaskCondition_ShopBuyCard)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionShopBuyCard));
					goto IL_1fa8;
				case 282:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockScriptID = (Cfg.Taskconf.TaskCondition_UnlockScriptID)(new TaskCondition_UnlockScriptID());
					goto IL_1cdd;
				case 49:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleTeamDamageTaken == null)
					{
						num = 305;
						break;
					}
					goto IL_1526;
				case 45:
					((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateTwoCharacterRelationLevel)).MergeFrom((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivateTwoCharacterRelationLevel));
					goto IL_1fa8;
				case 194:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionScriptSettleCellBoxStar = (TaskCondition_ScriptSettleCellBoxStar)(new TaskCondition_ScriptSettleCellBoxStar());
					goto IL_1c13;
				case 24:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBombPressure = (TaskCondition_BombPressure)(new TaskCondition_BombPressure());
					goto IL_2925;
				case 17:
					((TaskCondition_BoardStarNum)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBoardStarNum)).MergeFrom((TaskCondition_BoardStarNum)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBoardStarNum));
					goto IL_1fa8;
				case 175:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompletePvpArenaTimes == null)
					{
						num = 12;
						break;
					}
					goto IL_3616;
				case 70:
					((TaskCondition_VtuberChallengeGlobalPassCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeGlobalPassCnt)).MergeFrom((TaskCondition_VtuberChallengeGlobalPassCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeGlobalPassCnt));
					goto IL_1fa8;
				case 183:
					((TaskCondition_StartPvpLadderCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPvpLadderCnt)).MergeFrom((TaskCondition_StartPvpLadderCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionStartPvpLadderCnt));
					goto IL_1fa8;
				case 129:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyEnoughValue == null)
					{
						num = 265;
						break;
					}
					goto IL_2eb1;
				case 309:
					((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetStoryInquiryClue)).MergeFrom((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGetStoryInquiryClue));
					goto IL_1fa8;
				case 220:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionWillPowerNum = (TaskCondition_WillPowerNum)(new TaskCondition_WillPowerNum());
					goto IL_347f;
				case 258:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionParticipateCoach == null)
					{
						num = 76;
						break;
					}
					goto IL_2008;
				case 177:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionActBlessLike == null)
					{
						num = 11;
						break;
					}
					goto IL_057d;
				case 85:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSummonSurvivalCnt == null)
					{
						num = 180;
						break;
					}
					goto IL_1cad;
				case 46:
					((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOnFieldCharacterCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleOnFieldCharacterCnt));
					goto IL_1fa8;
				case 61:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleRebornCharacterCnt = (Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(new TaskCondition_BattleRebornCharacterCnt());
					goto IL_32fa;
				case 82:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateResultLevel = (Cfg.Taskconf.TaskCondition_CultivateResultLevel)(new TaskCondition_CultivateResultLevel());
					goto IL_32ba;
				case 266:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetItemCnt = (Cfg.Taskconf.TaskCondition_GetItemCnt)(new TaskCondition_GetItemCnt());
					goto IL_2c95;
				case 39:
					((TaskCondition_StatusCharacterPressure)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStatusCharacterPressure)).MergeFrom((TaskCondition_StatusCharacterPressure)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionStatusCharacterPressure));
					goto IL_1fa8;
				case 264:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOnFieldCharacterCnt = (Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(new TaskCondition_BattleOnFieldCharacterCnt());
					goto IL_1165;
				case 83:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCoachPassNum = (TaskCondition_CoachPassNum)(new TaskCondition_CoachPassNum());
					goto IL_3621;
				case 235:
					((TaskCondition_CardLevel)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCardLevel)).MergeFrom((TaskCondition_CardLevel)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCardLevel));
					goto IL_1fa8;
				case 308:
					((TaskCondition_StartPVP)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPVP)).MergeFrom((TaskCondition_StartPVP)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionStartPVP));
					goto IL_1fa8;
				case 132:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPvpArenaCnt = (Cfg.Taskconf.TaskCondition_StartPvpArenaCnt)(new TaskCondition_StartPvpArenaCnt());
					goto IL_0792;
				case 239:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionSettleScript == null)
					{
						num = 317;
						break;
					}
					goto IL_20d9;
				case 209:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockAssistCardCnt == null)
					{
						num = 333;
						break;
					}
					goto IL_09aa;
				case 162:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetStoryInquiryClue == null)
					{
						num = 120;
						break;
					}
					goto IL_288b;
				case 187:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleWinWithExactVTypeStyle = (TaskCondition_BattleWinWithExactVTypeStyle)(new TaskCondition_BattleWinWithExactVTypeStyle());
					goto IL_15f0;
				case 73:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionEquipAssist = (TaskCondition_EquipAssist)(new TaskCondition_EquipAssist());
					goto IL_27b0;
				case 151:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryPass == null)
					{
						num = 303;
						break;
					}
					goto IL_09b5;
				case 234:
					((Cfg.Taskconf.TaskCondition_BattleUsePauseCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleUsePauseCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleUsePauseCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleUsePauseCnt));
					goto IL_1fa8;
				case 16:
					((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDungeonWinCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionDungeonWinCnt));
					goto IL_1fa8;
				case 23:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteCultivate = (TaskCondition_CompleteCultivate)(new TaskCondition_CompleteCultivate());
					goto IL_0b17;
				case 249:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionShopBuyCard = (TaskCondition_ShopBuyCard)(new TaskCondition_ShopBuyCard());
					goto IL_1794;
				case 195:
					((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleStalementAmount)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleStalementAmount));
					goto IL_1fa8;
				case 123:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionScriptRefreshShopCnt = (Cfg.Taskconf.TaskCondition_ScriptRefreshShopCnt)(new TaskCondition_ScriptRefreshShopCnt());
					goto IL_0f17;
				case 19:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishNewBieGuideidList == null)
					{
						num = 40;
						break;
					}
					goto IL_079d;
				case 313:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeFinalBoss == null)
					{
						num = 196;
						break;
					}
					goto IL_18e4;
				case 115:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockCoachPrivilegeNum = (TaskCondition_UnlockCoachPrivilegeNum)(new TaskCondition_UnlockCoachPrivilegeNum());
					goto IL_0720;
				case 30:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionPlayStory = (Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(new TaskCondition_ClientActionPlayStory());
					goto IL_171d;
				case 271:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCollectPlot == null)
					{
						num = 237;
						break;
					}
					goto IL_0fa3;
				case 55:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberFavorLevel == null)
					{
						num = 326;
						break;
					}
					goto IL_2135;
				case 13:
					((Cfg.Taskconf.TaskCondition_UnlockVtuberCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockVtuberCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_UnlockVtuberCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUnlockVtuberCnt));
					goto IL_1fa8;
				case 91:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOnlyOneOnFieldCharacter = (Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(new TaskCondition_BattleOnlyOneOnFieldCharacter());
					goto IL_2f27;
				case 48:
					((Cfg.Taskconf.TaskCondition_TotalPvpArenaWinCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTotalPvpArenaWinCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_TotalPvpArenaWinCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionTotalPvpArenaWinCnt));
					goto IL_1fa8;
				case 242:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOneRoundDodgeCnt == null)
					{
						num = 109;
						break;
					}
					goto IL_2089;
				case 40:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishNewBieGuideidList = (TaskCondition_FinishNewBieGuideidList)(new TaskCondition_FinishNewBieGuideidList());
					goto IL_079d;
				case 113:
					((TaskCondition_VtuberChallengeUltimateSkillCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeUltimateSkillCnt)).MergeFrom((TaskCondition_VtuberChallengeUltimateSkillCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeUltimateSkillCnt));
					goto IL_1fa8;
				case 68:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateResultLevel == null)
					{
						num = 82;
						break;
					}
					goto IL_32ba;
				case 246:
					((TaskCondition_UnlockCoachPrivilegeNum)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockCoachPrivilegeNum)).MergeFrom((TaskCondition_UnlockCoachPrivilegeNum)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUnlockCoachPrivilegeNum));
					goto IL_1fa8;
				case 287:
					((TaskCondition_UsedIPIDFinshScript)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUsedIPIDFinshScript)).MergeFrom((TaskCondition_UsedIPIDFinshScript)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUsedIPIDFinshScript));
					goto IL_1fa8;
				case 156:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOneHitDamageCnt = (Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(new TaskCondition_BattleOneHitDamageCnt());
					goto IL_0bed;
				case 66:
					((TaskCondition_FinishNewBieGuideidList)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishNewBieGuideidList)).MergeFrom((TaskCondition_FinishNewBieGuideidList)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionFinishNewBieGuideidList));
					goto IL_1fa8;
				case 204:
					((Cfg.Taskconf.TaskCondition_UnlockAssistCardCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockAssistCardCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_UnlockAssistCardCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUnlockAssistCardCnt));
					goto IL_1fa8;
				case 1:
					((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOnlyOneOnFieldCharacter)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleOnlyOneOnFieldCharacter));
					goto IL_1fa8;
				case 54:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionSendStreamerLetter = (TaskCondition_SendStreamerLetter)(new TaskCondition_SendStreamerLetter());
					goto IL_1f72;
				case 285:
					((TaskCondition_TeamNum)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTeamNum)).MergeFrom((TaskCondition_TeamNum)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionTeamNum));
					goto IL_1fa8;
				case 334:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishInquiryPreTaskNum == null)
					{
						num = 56;
						break;
					}
					goto IL_2f73;
				case 203:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleStalementAmount = (Cfg.Taskconf.TaskCondition_BattleStalementAmount)(new TaskCondition_BattleStalementAmount());
					goto IL_2df5;
				case 58:
					((TaskCondition_UnlockCoachPrivilege)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockCoachPrivilege)).MergeFrom((TaskCondition_UnlockCoachPrivilege)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionUnlockCoachPrivilege));
					goto IL_1fa8;
				default:
				{
					ValueOneofCase valueOneofCase = ((Cfg.Taskconf.TaskConditionBase)(other)).ValueCase;
					switch (valueOneofCase - ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					case ValueOneofCase.TaskConditionTotalPvpArenaWinCnt:
						num = 253;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionGetVtuberFavorCnt:
						num = 222;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionUsedIPIDFinshScript:
						num = 27;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionStartPVP:
						num = 136;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionVtuberChallengeSpecifiedWinCount:
						num = 205;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionBattleVtypeUltimateSkillCnt:
						num = 330;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionPlayerLevel:
						num = 258;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionBattleTeamDamageTaken:
						num = 157;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionGetVtuberCaptainMemoryCardCnt:
						num = 251;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionWatchReturnGiftStory:
						num = 165;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionCardLevel:
						num = 190;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionCultivateLoseRecoverCnt:
						num = 197;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionUnlockAssistCardCnt:
						num = 146;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionDefeatStreamer:
						num = 271;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionWillPowerNum:
						num = 186;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionGloryMemoryBattleContinueWinCnt:
						num = 151;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionBombPressure:
						num = 292;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionBattleSubKeyGTE:
						num = 236;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionFinishInquiryPreTaskNum:
						num = 47;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionGloryMemoryTower:
						num = 231;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionUnlockCoachPrivilege:
						num = 155;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionStartPvpArenaCnt:
						num = 319;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionBattleStalementAmount:
						num = 301;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionCultivateFirstOverPressure:
						num = 328;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionDungeonResultCnt:
						num = 68;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionEquipAssist:
						num = 133;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionClientActionScriptUnlockPresent:
						num = 19;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionUnlockVtuberCnt:
						num = 200;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionNone:
						num = 198;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionUnlockVtuberAndStar:
						num = 331;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionBattleOneRoundDodgeCnt:
						num = 176;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionScriptSettleCellBoxStar:
						num = 65;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionCultivatePointCnt:
						num = 168;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionCellBoxUnlockGrid:
						num = 119;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionFinishNewBieGuideidList:
						num = 283;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionIpUltimateSkillCnt:
						num = 239;
						goto end_IL_000c;
					case ValueOneofCase.None:
						num = 193;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionBattleOneHitDamageCnt:
						num = 49;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionUpgradeAssistCardStar:
						num = 300;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionBattleUsePauseCnt:
						num = 270;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionTeamScore:
						num = 232;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionDungeonWinCnt:
						num = 148;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionVtuberStar:
						num = 185;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionUnlockBattleVtypeStyle:
						num = 122;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionGloryMemoryCircleStoryPass:
						num = 277;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionBattleVtypeDungeonCnt:
						num = 141;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionVtuberChallengeBossCount:
						num = 175;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionScriptRefreshShopCnt:
						num = 256;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionVtuberChallengeWinCount:
						num = 184;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionCompleteCumulativeCultivate:
						num = 318;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionStartCultivateScript:
						num = 255;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionBattleUseUltimateSkillCnt:
						num = 149;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionUsedCardCommonBattle:
						num = 286;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionBattleSummonSurvivalCnt:
						num = 32;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionParticipateCoach:
						num = 177;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionFinishScriptResultIDs:
						num = 67;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionVtuberChallengeUltimateSkillCnt:
						num = 323;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionActLoginDay:
						num = 107;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionGetStoryInquiryClue:
						num = 169;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionBattleSubKeyACC:
						num = 217;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionBattleOnlyOneOnFieldCharacter:
						num = 188;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionGloryMemoryGrade:
						num = 199;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionVtuberChallengePassAllVtuber:
						num = 313;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionCompleteDifficultyScript:
						num = 22;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionGetItemCnt:
						num = 268;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionGloryMemoryBattleTotalWinCnt:
						num = 144;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionCompleteCultivate:
						num = 35;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionUnlockScriptID:
						num = 147;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionClientActionGuide:
						num = 172;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionBoardStarNum:
						num = 15;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionShopBuyCard:
						num = 238;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionCultivateBuyCardCnt:
						num = 5;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionGloryMemoryMvpCnt:
						num = 334;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionUpgradeAssistCardLevel:
						num = 152;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionVtuberChallengeFinalBoss:
						num = 116;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionStartPvpLadderCnt:
						num = 250;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionSendStreamerLetter:
						num = 124;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionBattleRebornCharacterCnt:
						num = 85;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionGloryMemoryCircleStoryEnd:
						num = 293;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionGetStoryInquiryTarget:
						num = 209;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionBattleOnFieldCharacterCnt:
						num = 97;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionCultivateTwoCharacterRelationLevel:
						num = 242;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionUseItem:
						num = 189;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionFollowNum:
						num = 291;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionClientActionFunctionUnlockPresent:
						num = 26;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionBattleHealthAmount:
						num = 129;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionCoachPassNum:
						num = 74;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionVtuberChallengeCount:
						num = 215;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionBattleWinWithExactVTypeStyle:
						num = 50;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionBattleSubKeyUniqueIPID:
						num = 243;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionCultivateRating:
						num = 64;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionCompleteScriptCnt:
						num = 55;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionBattleSubKeyEnoughValue:
						num = 269;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionUnlockCoachPrivilegeNum:
						num = 138;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionCollectPlot:
						num = 161;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionTeamNum:
						num = 95;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionCultivateCardCollect:
						num = 284;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionFinishInquiryTask:
						num = 8;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionVtuberChallengeGlobalPassCnt:
						num = 295;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionSettleScript:
						num = 51;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionCompleteBattle:
						num = 62;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionStatusCharacterPressure:
						num = 25;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionGetVtuberFavorLevel:
						num = 164;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionCompletePvpArenaTimes:
						num = 276;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionVtuberChallengeAllSumDamage:
						num = 105;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionVtuberChallengeSpecifiedCount:
						num = 170;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionStoryUnlockAchievement:
						num = 162;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionInheritCultivateCard:
						num = 221;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionClientActionPlayStory:
						num = 322;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionCultivateResultLevel:
						num = 272;
						goto end_IL_000c;
					case ValueOneofCase.TaskConditionActBlessLike:
						num = 329;
						goto end_IL_000c;
					}
					goto IL_1fa8;
				}
				case 94:
					((Cfg.Taskconf.TaskCondition_GetItemCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetItemCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_GetItemCnt)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionGetItemCnt));
					goto IL_1fa8;
				case 250:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryGrade == null)
					{
						num = 69;
						break;
					}
					goto IL_05fc;
				case 96:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionActLoginDay = (TaskCondition_ActLoginDay)(new TaskCondition_ActLoginDay());
					goto IL_3474;
				case 47:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTeamNum == null)
					{
						num = 130;
						break;
					}
					goto IL_1551;
				case 326:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberFavorLevel = (Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(new TaskCondition_GetVtuberFavorLevel());
					goto IL_2135;
				case 152:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardStar == null)
					{
						num = 128;
						break;
					}
					goto IL_2265;
				case 0:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateTwoCharacterRelationLevel = (Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(new TaskCondition_CultivateTwoCharacterRelationLevel());
					goto IL_2a05;
				case 302:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyUniqueIPID = (TaskCondition_BattleSubKeyUniqueIPID)(new TaskCondition_BattleSubKeyUniqueIPID());
					goto IL_2028;
				case 74:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionWillPowerNum == null)
					{
						num = 220;
						break;
					}
					goto IL_347f;
				case 298:
					((TaskCondition_CultivateRating)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateRating)).MergeFrom((TaskCondition_CultivateRating)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivateRating));
					goto IL_1fa8;
				case 296:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFollowNum = (TaskCondition_FollowNum)(new TaskCondition_FollowNum());
					goto IL_2945;
				case 332:
					((Cfg.Taskconf.TaskCondition_CollectPlot)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCollectPlot)).MergeFrom((Cfg.Taskconf.TaskCondition_CollectPlot)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCollectPlot));
					goto IL_1fa8;
				case 238:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUsedCardCommonBattle == null)
					{
						num = 210;
						break;
					}
					goto IL_37a4;
				case 81:
					((Cfg.Taskconf.TaskCondition_DefeatStreamer)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDefeatStreamer)).MergeFrom((Cfg.Taskconf.TaskCondition_DefeatStreamer)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionDefeatStreamer));
					goto IL_1fa8;
				case 128:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardStar = (Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(new TaskCondition_UpgradeAssistCardStar());
					goto IL_2265;
				case 319:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTotalPvpArenaWinCnt == null)
					{
						num = 78;
						break;
					}
					goto IL_205d;
				case 248:
					((TaskCondition_VtuberChallengeFinalBoss)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeFinalBoss)).MergeFrom((TaskCondition_VtuberChallengeFinalBoss)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeFinalBoss));
					goto IL_1fa8;
				case 256:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionInheritCultivateCard == null)
					{
						num = 31;
						break;
					}
					goto IL_2a25;
				case 311:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeWinCount = (TaskCondition_VtuberChallengeWinCount)(new TaskCondition_VtuberChallengeWinCount());
					goto IL_27db;
				case 116:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBoardStarNum == null)
					{
						num = 20;
						break;
					}
					goto IL_1a18;
				case 229:
					((TaskCondition_CultivateResultLevelRecord)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateResultLevelRecord)).MergeFrom((TaskCondition_CultivateResultLevelRecord)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivateResultLevelRecord));
					goto IL_1fa8;
				case 317:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionSettleScript = (TaskCondition_SettleScript)(new TaskCondition_SettleScript());
					goto IL_20d9;
				case 214:
					((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleTeamDamageTaken)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionBattleTeamDamageTaken));
					goto IL_1fa8;
				case 117:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionNone = (Cfg.Taskconf.TaskCondition_None)(new TaskCondition_None());
					goto IL_2582;
				case 12:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompletePvpArenaTimes = (TaskCondition_CompletePvpArenaTimes)(new TaskCondition_CompletePvpArenaTimes());
					goto IL_3616;
				case 286:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteDifficultyScript == null)
					{
						num = 306;
						break;
					}
					goto IL_0f58;
				case 41:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDungeonResultCnt = (Cfg.Taskconf.TaskCondition_DungeonResultCnt)(new TaskCondition_DungeonResultCnt());
					goto IL_2c69;
				case 65:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyGTE == null)
					{
						num = 224;
						break;
					}
					goto IL_07c8;
				case 104:
					((TaskCondition_VtuberChallengeAllSumDamage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeAllSumDamage)).MergeFrom((TaskCondition_VtuberChallengeAllSumDamage)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionVtuberChallengeAllSumDamage));
					goto IL_1fa8;
				case 52:
					((Cfg.Taskconf.TaskCondition_CultivateFirstOverPressure)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateFirstOverPressure)).MergeFrom((Cfg.Taskconf.TaskCondition_CultivateFirstOverPressure)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivateFirstOverPressure));
					goto IL_1fa8;
				case 5:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPvpArenaCnt == null)
					{
						num = 132;
						break;
					}
					goto IL_0792;
				case 324:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleUsePauseCnt = (Cfg.Taskconf.TaskCondition_BattleUsePauseCnt)(new TaskCondition_BattleUsePauseCnt());
					goto IL_0f63;
				case 265:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyEnoughValue = (Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(new TaskCondition_BattleSubKeyEnoughValue());
					goto IL_2eb1;
				case 191:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionFunctionUnlockPresent = (TaskCondition_ClientActionFunctionUnlockPresent)(new TaskCondition_ClientActionFunctionUnlockPresent());
					goto IL_0736;
				case 189:
					if (((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionSendStreamerLetter == null)
					{
						num = 54;
						break;
					}
					goto IL_1f72;
				case 7:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCardLevel = (TaskCondition_CardLevel)(new TaskCondition_CardLevel());
					goto IL_3351;
				case 14:
					((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateResultLevel)).MergeFrom((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCultivateResultLevel));
					goto IL_1fa8;
				case 78:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTotalPvpArenaWinCnt = (Cfg.Taskconf.TaskCondition_TotalPvpArenaWinCnt)(new TaskCondition_TotalPvpArenaWinCnt());
					goto IL_205d;
				case 10:
					((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetStoryInquiryTarget = (Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(new TaskCondition_GetStoryInquiryTarget());
					goto IL_27a5;
				case 179:
					((TaskCondition_CellBoxUnlockGrid)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCellBoxUnlockGrid)).MergeFrom((TaskCondition_CellBoxUnlockGrid)(((Cfg.Taskconf.TaskConditionBase)(other)).TaskConditionCellBoxUnlockGrid));
					goto IL_1fa8;
				case 226:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0fa3:
					num = 332;
					break;
					IL_15fb:
					num = 314;
					break;
					IL_205d:
					num = 48;
					break;
					IL_2dea:
					num = 208;
					break;
					IL_2bee:
					num = 106;
					break;
					IL_2265:
					num = 153;
					break;
					IL_1f72:
					num = 316;
					break;
					IL_055d:
					num = 139;
					break;
					IL_2089:
					num = 93;
					break;
					IL_2135:
					num = 312;
					break;
					IL_079d:
					num = 66;
					break;
					IL_3523:
					num = 287;
					break;
					IL_20d9:
					num = 240;
					break;
					IL_0792:
					num = 71;
					break;
					IL_32ba:
					num = 14;
					break;
					IL_1de2:
					num = 308;
					break;
					IL_0908:
					num = 104;
					break;
					IL_347f:
					num = 294;
					break;
					IL_1cdd:
					num = 207;
					break;
					IL_2eb1:
					num = 202;
					break;
					IL_3616:
					num = 135;
					break;
					IL_0b17:
					num = 212;
					break;
					IL_1ec5:
					num = 81;
					break;
					IL_0736:
					num = 34;
					break;
					IL_18e4:
					num = 248;
					break;
					IL_2c69:
					num = 247;
					break;
					IL_171d:
					num = 79;
					break;
					IL_07c8:
					num = 140;
					break;
					IL_37d4:
					num = 182;
					break;
					IL_09b5:
					num = 297;
					break;
					IL_10c4:
					num = 52;
					break;
					IL_2114:
					num = 21;
					break;
					IL_0d7c:
					num = 254;
					break;
					IL_2925:
					num = 60;
					break;
					IL_32fa:
					num = 280;
					break;
					IL_0f58:
					num = 325;
					break;
					IL_2a25:
					num = 3;
					break;
					IL_2068:
					num = 229;
					break;
					IL_1b99:
					num = 89;
					break;
					IL_2c3e:
					num = 192;
					break;
					IL_1a18:
					num = 17;
					break;
					IL_2fc8:
					num = 281;
					break;
					IL_1f52:
					num = 218;
					break;
					IL_0bb2:
					num = 273;
					break;
					IL_2a05:
					num = 45;
					break;
					IL_2850:
					num = 70;
					break;
					IL_27db:
					num = 137;
					break;
					IL_2fd3:
					num = 98;
					break;
					IL_27b0:
					num = 274;
					break;
					IL_29a0:
					num = 63;
					break;
					IL_1165:
					num = 46;
					break;
					IL_2008:
					num = 126;
					break;
					IL_09aa:
					num = 204;
					break;
					IL_15f0:
					num = 4;
					break;
					IL_3621:
					num = 262;
					break;
					IL_2379:
					num = 59;
					break;
					IL_27a5:
					num = 252;
					break;
					IL_2945:
					num = 92;
					break;
					IL_1551:
					num = 285;
					break;
					IL_2b18:
					num = 267;
					break;
					IL_05fc:
					num = 171;
					break;
					IL_2499:
					num = 183;
					break;
					IL_0bed:
					num = 290;
					break;
					IL_2073:
					num = 58;
					break;
					IL_0cb2:
					num = 118;
					break;
					IL_1794:
					num = 167;
					break;
					IL_1012:
					num = 90;
					break;
					IL_0be2:
					num = 261;
					break;
					IL_2880:
					num = 88;
					break;
					IL_0651:
					num = 113;
					break;
					IL_211f:
					num = 227;
					break;
					IL_057d:
					num = 99;
					break;
					IL_2028:
					num = 233;
					break;
					IL_1e02:
					num = 37;
					break;
					IL_3735:
					num = 206;
					break;
					IL_0720:
					num = 246;
					break;
					IL_13d3:
					num = 38;
					break;
					IL_3474:
					num = 230;
					break;
					IL_1cad:
					num = 279;
					break;
					IL_0e42:
					num = 213;
					break;
					IL_26ab:
					num = 179;
					break;
					IL_2140:
					num = 288;
					break;
					IL_1fa8:
					num = 226;
					break;
					IL_35f6:
					num = 223;
					break;
					IL_2d8f:
					num = 114;
					break;
					IL_1e0d:
					num = 13;
					break;
					IL_2c95:
					num = 94;
					break;
					IL_2ddf:
					num = 103;
					break;
					IL_136e:
					num = 142;
					break;
					IL_1279:
					num = 154;
					break;
					IL_288b:
					num = 309;
					break;
					IL_21b6:
					num = 36;
					break;
					IL_2bae:
					num = 299;
					break;
					IL_0f63:
					num = 234;
					break;
					IL_0f17:
					num = 18;
					break;
					IL_2f73:
					num = 80;
					break;
					IL_19c3:
					num = 39;
					break;
					IL_2f27:
					num = 1;
					break;
					IL_3351:
					num = 235;
					break;
					IL_1526:
					num = 214;
					break;
					IL_342f:
					num = 241;
					break;
					IL_164e:
					num = 84;
					break;
					IL_2905:
					num = 228;
					break;
					IL_2d5f:
					num = 108;
					break;
					IL_2109:
					num = 42;
					break;
					IL_1b8e:
					num = 16;
					break;
					IL_1c13:
					num = 173;
					break;
					IL_0f4d:
					num = 131;
					break;
					IL_2582:
					num = 245;
					break;
					IL_37a4:
					num = 86;
					break;
					IL_2df5:
					num = 195;
					break;
					IL_17b5:
					num = 298;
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
			TaskCondition_UnlockCoachPrivilegeNum taskCondition_UnlockCoachPrivilegeNum = default;
			uint num2 = default;
			TaskCondition_GloryMemoryMvpCnt taskCondition_GloryMemoryMvpCnt = default;
			TaskCondition_TeamScore taskCondition_TeamScore = default;
			TaskCondition_UnlockVtuberCnt taskCondition_UnlockVtuberCnt = default;
			TaskCondition_GetVtuberFavorLevel taskCondition_GetVtuberFavorLevel = default;
			TaskCondition_BattleSummonSurvivalCnt taskCondition_BattleSummonSurvivalCnt = default;
			TaskCondition_TeamNum taskCondition_TeamNum = default;
			TaskCondition_DefeatStreamer taskCondition_DefeatStreamer = default;
			TaskCondition_CultivateResultLevelRecord taskCondition_CultivateResultLevelRecord = default;
			TaskCondition_ScriptSettleCellBoxStar taskCondition_ScriptSettleCellBoxStar = default;
			TaskCondition_StartPVP taskCondition_StartPVP = default;
			TaskCondition_GetVtuberFavorCnt taskCondition_GetVtuberFavorCnt = default;
			TaskCondition_None taskCondition_None = default;
			TaskCondition_BattleOneHitDamageCnt taskCondition_BattleOneHitDamageCnt = default;
			TaskCondition_CollectPlot taskCondition_CollectPlot = default;
			TaskCondition_UnlockScriptID taskCondition_UnlockScriptID = default;
			TaskCondition_GloryMemoryBattleTotalWinCnt taskCondition_GloryMemoryBattleTotalWinCnt = default;
			TaskCondition_BattleUseUltimateSkillCnt taskCondition_BattleUseUltimateSkillCnt = default;
			TaskCondition_UpgradeAssistCardStar taskCondition_UpgradeAssistCardStar = default;
			TaskCondition_BattleUsePauseCnt taskCondition_BattleUsePauseCnt = default;
			TaskCondition_PlayerLevel taskCondition_PlayerLevel = default;
			TaskCondition_VtuberChallengePassAllVtuber taskCondition_VtuberChallengePassAllVtuber = default;
			TaskCondition_TotalPvpArenaWinCnt taskCondition_TotalPvpArenaWinCnt = default;
			TaskCondition_ScriptRefreshShopCnt taskCondition_ScriptRefreshShopCnt = default;
			TaskCondition_VtuberChallengeCount taskCondition_VtuberChallengeCount = default;
			TaskCondition_WatchReturnGiftStory taskCondition_WatchReturnGiftStory = default;
			TaskCondition_WillPowerNum taskCondition_WillPowerNum = default;
			TaskCondition_FinishInquiryPreTaskNum taskCondition_FinishInquiryPreTaskNum = default;
			TaskCondition_UsedCardCommonBattle taskCondition_UsedCardCommonBattle = default;
			TaskCondition_CultivateRating taskCondition_CultivateRating = default;
			TaskCondition_UnlockCoachPrivilege taskCondition_UnlockCoachPrivilege = default;
			TaskCondition_UnlockVtuberAndStar taskCondition_UnlockVtuberAndStar = default;
			TaskCondition_GetStoryInquiryClue taskCondition_GetStoryInquiryClue = default;
			TaskCondition_StartCultivateScript taskCondition_StartCultivateScript = default;
			TaskCondition_ClientActionGuide taskCondition_ClientActionGuide = default;
			TaskCondition_BattleRebornCharacterCnt taskCondition_BattleRebornCharacterCnt = default;
			TaskCondition_DungeonWinCnt taskCondition_DungeonWinCnt = default;
			TaskCondition_StartPvpArenaCnt taskCondition_StartPvpArenaCnt = default;
			TaskCondition_BattleSubKeyGTE taskCondition_BattleSubKeyGTE = default;
			TaskCondition_VtuberChallengeAllSumDamage taskCondition_VtuberChallengeAllSumDamage = default;
			TaskCondition_VtuberChallengeUltimateSkillCnt taskCondition_VtuberChallengeUltimateSkillCnt = default;
			TaskCondition_BattleSubKeyUniqueIPID taskCondition_BattleSubKeyUniqueIPID = default;
			TaskCondition_BattleSubKeyACC taskCondition_BattleSubKeyACC = default;
			TaskCondition_BoardStarNum taskCondition_BoardStarNum = default;
			TaskCondition_BattleVtypeDungeonCnt taskCondition_BattleVtypeDungeonCnt = default;
			TaskCondition_CompleteCultivate taskCondition_CompleteCultivate = default;
			TaskCondition_ShopBuyCard taskCondition_ShopBuyCard = default;
			TaskCondition_VtuberChallengeFinalBoss taskCondition_VtuberChallengeFinalBoss = default;
			TaskCondition_StoryUnlockAchievement taskCondition_StoryUnlockAchievement = default;
			TaskCondition_FinishNewBieGuideidList taskCondition_FinishNewBieGuideidList = default;
			TaskCondition_GloryMemoryCircleStoryPass taskCondition_GloryMemoryCircleStoryPass = default;
			TaskCondition_CompleteBattle taskCondition_CompleteBattle = default;
			TaskCondition_BattleSubKeyEnoughValue taskCondition_BattleSubKeyEnoughValue = default;
			TaskCondition_UnlockAssistCardCnt taskCondition_UnlockAssistCardCnt = default;
			TaskCondition_ParticipateCoach taskCondition_ParticipateCoach = default;
			TaskCondition_InheritCultivateCard taskCondition_InheritCultivateCard = default;
			TaskCondition_SettleScript taskCondition_SettleScript = default;
			TaskCondition_StartPvpLadderCnt taskCondition_StartPvpLadderCnt = default;
			TaskCondition_BattleTeamDamageTaken taskCondition_BattleTeamDamageTaken = default;
			TaskCondition_UnlockBattleVtypeStyle taskCondition_UnlockBattleVtypeStyle = default;
			TaskCondition_IpUltimateSkillCnt taskCondition_IpUltimateSkillCnt = default;
			TaskCondition_CompleteCumulativeCultivate taskCondition_CompleteCumulativeCultivate = default;
			TaskCondition_CultivateBuyCardCnt taskCondition_CultivateBuyCardCnt = default;
			TaskCondition_GetVtuberCaptainMemoryCardCnt taskCondition_GetVtuberCaptainMemoryCardCnt = default;
			TaskCondition_FollowNum taskCondition_FollowNum = default;
			TaskCondition_BattleWinWithExactVTypeStyle taskCondition_BattleWinWithExactVTypeStyle = default;
			TaskCondition_CultivatePointCnt taskCondition_CultivatePointCnt = default;
			TaskCondition_CompleteDifficultyScript taskCondition_CompleteDifficultyScript = default;
			TaskCondition_ClientActionFunctionUnlockPresent taskCondition_ClientActionFunctionUnlockPresent = default;
			TaskCondition_DungeonResultCnt taskCondition_DungeonResultCnt = default;
			TaskCondition_FinishScriptResultIDs taskCondition_FinishScriptResultIDs = default;
			TaskCondition_BattleOnFieldCharacterCnt taskCondition_BattleOnFieldCharacterCnt = default;
			TaskCondition_FinishInquiryTask taskCondition_FinishInquiryTask = default;
			TaskCondition_BattleStalementAmount taskCondition_BattleStalementAmount = default;
			TaskCondition_VtuberStar taskCondition_VtuberStar = default;
			TaskCondition_GetStoryInquiryTarget taskCondition_GetStoryInquiryTarget = default;
			TaskCondition_GloryMemoryTower taskCondition_GloryMemoryTower = default;
			TaskCondition_GloryMemoryCircleStoryEnd taskCondition_GloryMemoryCircleStoryEnd = default;
			TaskCondition_VtuberChallengeSpecifiedWinCount taskCondition_VtuberChallengeSpecifiedWinCount = default;
			TaskCondition_ClientActionPlayStory taskCondition_ClientActionPlayStory = default;
			TaskCondition_ActBlessLike taskCondition_ActBlessLike = default;
			TaskCondition_VtuberChallengeBossCount taskCondition_VtuberChallengeBossCount = default;
			TaskCondition_ClientActionScriptUnlockPresent taskCondition_ClientActionScriptUnlockPresent = default;
			TaskCondition_VtuberChallengeSpecifiedCount taskCondition_VtuberChallengeSpecifiedCount = default;
			TaskCondition_BattleVtypeUltimateSkillCnt taskCondition_BattleVtypeUltimateSkillCnt = default;
			TaskCondition_GloryMemoryGrade taskCondition_GloryMemoryGrade = default;
			TaskCondition_SendStreamerLetter taskCondition_SendStreamerLetter = default;
			TaskCondition_CompletePvpArenaTimes taskCondition_CompletePvpArenaTimes = default;
			TaskCondition_CultivateFirstOverPressure taskCondition_CultivateFirstOverPressure = default;
			TaskCondition_UsedIPIDFinshScript taskCondition_UsedIPIDFinshScript = default;
			TaskCondition_ActLoginDay taskCondition_ActLoginDay = default;
			TaskCondition_EquipAssist taskCondition_EquipAssist = default;
			TaskCondition_CultivateLoseRecoverCnt taskCondition_CultivateLoseRecoverCnt = default;
			TaskCondition_BattleOnlyOneOnFieldCharacter taskCondition_BattleOnlyOneOnFieldCharacter = default;
			TaskCondition_GloryMemoryBattleContinueWinCnt taskCondition_GloryMemoryBattleContinueWinCnt = default;
			TaskCondition_BombPressure taskCondition_BombPressure = default;
			TaskCondition_UseItem taskCondition_UseItem = default;
			TaskCondition_CompleteScriptCnt taskCondition_CompleteScriptCnt = default;
			TaskCondition_CultivateTwoCharacterRelationLevel taskCondition_CultivateTwoCharacterRelationLevel = default;
			TaskCondition_VtuberChallengeGlobalPassCnt taskCondition_VtuberChallengeGlobalPassCnt = default;
			TaskCondition_CoachPassNum taskCondition_CoachPassNum = default;
			TaskCondition_CultivateCardCollect taskCondition_CultivateCardCollect = default;
			TaskCondition_VtuberChallengeWinCount taskCondition_VtuberChallengeWinCount = default;
			TaskCondition_CellBoxUnlockGrid taskCondition_CellBoxUnlockGrid = default;
			TaskCondition_CultivateResultLevel taskCondition_CultivateResultLevel = default;
			TaskCondition_CardLevel taskCondition_CardLevel = default;
			TaskCondition_BattleOneRoundDodgeCnt taskCondition_BattleOneRoundDodgeCnt = default;
			TaskCondition_GetItemCnt taskCondition_GetItemCnt = default;
			TaskCondition_UpgradeAssistCardLevel taskCondition_UpgradeAssistCardLevel = default;
			TaskCondition_StatusCharacterPressure taskCondition_StatusCharacterPressure = default;
			TaskCondition_BattleHealthAmount taskCondition_BattleHealthAmount = default;
			while (true)
			{
				int num = 21;
				while (true)
				{
					switch (num)
					{
					case 82:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_UnlockCoachPrivilegeNum));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockCoachPrivilegeNum = (TaskCondition_UnlockCoachPrivilegeNum)(taskCondition_UnlockCoachPrivilegeNum);
						break;
					case 171:
						if (num2 != (uint)(498))
						{
							goto IL_517f;
						}
						num = 278;
						continue;
					case 268:
						((TaskCondition_GloryMemoryMvpCnt)(taskCondition_GloryMemoryMvpCnt)).MergeFrom((TaskCondition_GloryMemoryMvpCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryMvpCnt));
						goto IL_47b1;
					case 101:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_TeamScore));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTeamScore = (TaskCondition_TeamScore)(taskCondition_TeamScore);
						break;
					case 257:
						num = ((num2 == (uint)(58)) ? 345 : 115);
						continue;
					case 251:
						if (num2 != (uint)ExprUtility.Multiply((929499133), (259207026)))
						{
							goto IL_517f;
						}
						num = 273;
						continue;
					case 371:
						((Cfg.Taskconf.TaskCondition_UnlockVtuberCnt)(taskCondition_UnlockVtuberCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_UnlockVtuberCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockVtuberCnt));
						goto IL_282d;
					case 9:
						num = ((num2 == (uint)(194)) ? 165 : 286);
						continue;
					case 152:
						if (num2 != (uint)(410))
						{
							goto IL_517f;
						}
						num = 441;
						continue;
					case 230:
						num = ((num2 == (uint)234) ? 421 : 358);
						continue;
					case 246:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_GetVtuberFavorLevel));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberFavorLevel = (Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(taskCondition_GetVtuberFavorLevel);
						break;
					case 341:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleSummonSurvivalCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSummonSurvivalCnt = (Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(taskCondition_BattleSummonSurvivalCnt);
						break;
					case 490:
						num = ((num2 == (uint)(418)) ? 210 : 251);
						continue;
					case 74:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_TeamNum));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTeamNum = (TaskCondition_TeamNum)(taskCondition_TeamNum);
						break;
					case 19:
						((Cfg.Taskconf.TaskCondition_DefeatStreamer)(taskCondition_DefeatStreamer)).MergeFrom((Cfg.Taskconf.TaskCondition_DefeatStreamer)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDefeatStreamer));
						goto IL_3b29;
					case 188:
						if (num2 != (uint)(386))
						{
							goto IL_517f;
						}
						num = 234;
						continue;
					case 467:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CultivateResultLevelRecord));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateResultLevelRecord = (TaskCondition_CultivateResultLevelRecord)(taskCondition_CultivateResultLevelRecord);
						break;
					case 264:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_ScriptSettleCellBoxStar));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionScriptSettleCellBoxStar = (TaskCondition_ScriptSettleCellBoxStar)(taskCondition_ScriptSettleCellBoxStar);
						break;
					case 254:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_StartPVP));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPVP = (TaskCondition_StartPVP)(taskCondition_StartPVP);
						break;
					case 144:
						if (num2 != (uint)778)
						{
							goto IL_517f;
						}
						num = 192;
						continue;
					case 29:
						taskCondition_GetVtuberFavorCnt = new TaskCondition_GetVtuberFavorCnt();
						if (valueCase_ == (ValueOneofCase)(14))
						{
							num = 14;
							continue;
						}
						goto IL_2073;
					case 51:
						((Cfg.Taskconf.TaskCondition_None)(taskCondition_None)).MergeFrom((Cfg.Taskconf.TaskCondition_None)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionNone));
						goto IL_297f;
					case 289:
						((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(taskCondition_BattleOneHitDamageCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOneHitDamageCnt));
						goto IL_4527;
					case 440:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CollectPlot));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCollectPlot = (Cfg.Taskconf.TaskCondition_CollectPlot)(taskCondition_CollectPlot);
						break;
					case 402:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_UnlockScriptID));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockScriptID = (Cfg.Taskconf.TaskCondition_UnlockScriptID)(taskCondition_UnlockScriptID);
						break;
					case 0:
						num = ((num2 == (uint)170) ? 401 : 325);
						continue;
					case 301:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_GloryMemoryBattleTotalWinCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleTotalWinCnt = (Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(taskCondition_GloryMemoryBattleTotalWinCnt);
						break;
					case 435:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleUseUltimateSkillCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleUseUltimateSkillCnt = (Cfg.Taskconf.TaskCondition_BattleUseUltimateSkillCnt)(taskCondition_BattleUseUltimateSkillCnt);
						break;
					case 63:
						taskCondition_UpgradeAssistCardStar = new TaskCondition_UpgradeAssistCardStar();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((1470916642), (1470916667)))
						{
							num = 13;
							continue;
						}
						goto IL_23cb;
					case 428:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleUsePauseCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleUsePauseCnt = (Cfg.Taskconf.TaskCondition_BattleUsePauseCnt)(taskCondition_BattleUsePauseCnt);
						break;
					case 376:
						taskCondition_PlayerLevel = new TaskCondition_PlayerLevel();
						if (valueCase_ == (ValueOneofCase)98)
						{
							num = 33;
							continue;
						}
						goto IL_16cc;
					case 147:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_VtuberChallengePassAllVtuber));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengePassAllVtuber = (TaskCondition_VtuberChallengePassAllVtuber)(taskCondition_VtuberChallengePassAllVtuber);
						break;
					case 415:
						taskCondition_TotalPvpArenaWinCnt = new TaskCondition_TotalPvpArenaWinCnt();
						if (valueCase_ == (ValueOneofCase)18)
						{
							num = 103;
							continue;
						}
						goto IL_410a;
					case 437:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_GetVtuberFavorCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberFavorCnt = (Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(taskCondition_GetVtuberFavorCnt);
						break;
					case 32:
						if (num2 != (uint)(146))
						{
							goto IL_517f;
						}
						num = 415;
						continue;
					case 455:
						((Cfg.Taskconf.TaskCondition_ScriptRefreshShopCnt)(taskCondition_ScriptRefreshShopCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_ScriptRefreshShopCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionScriptRefreshShopCnt));
						goto IL_2f34;
					case 83:
						((TaskCondition_VtuberChallengeCount)(taskCondition_VtuberChallengeCount)).MergeFrom((TaskCondition_VtuberChallengeCount)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeCount));
						goto IL_405b;
					case 169:
						num = ((num2 != (uint)570) ? 181 : 219);
						continue;
					case 320:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_WatchReturnGiftStory));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionWatchReturnGiftStory = (TaskCondition_WatchReturnGiftStory)(taskCondition_WatchReturnGiftStory);
						break;
					case 47:
						if (num2 != (uint)(218))
						{
							goto IL_517f;
						}
						num = 364;
						continue;
					case 31:
						num = ((num2 == (uint)786) ? 376 : 233);
						continue;
					case 480:
						taskCondition_WillPowerNum = new TaskCondition_WillPowerNum();
						if (valueCase_ == (ValueOneofCase)(88))
						{
							num = 10;
							continue;
						}
						goto IL_3370;
					case 115:
						num = ((num2 != (uint)66) ? 221 : 174);
						continue;
					case 470:
						taskCondition_TeamScore = new TaskCondition_TeamScore();
						if (valueCase_ == (ValueOneofCase)(61))
						{
							num = 227;
							continue;
						}
						goto IL_1b5c;
					case 18:
						((TaskCondition_FinishInquiryPreTaskNum)(taskCondition_FinishInquiryPreTaskNum)).MergeFrom((TaskCondition_FinishInquiryPreTaskNum)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishInquiryPreTaskNum));
						goto IL_5167;
					case 99:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_UsedCardCommonBattle));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUsedCardCommonBattle = (TaskCondition_UsedCardCommonBattle)(taskCondition_UsedCardCommonBattle);
						break;
					case 476:
						((TaskCondition_CultivateRating)(taskCondition_CultivateRating)).MergeFrom((TaskCondition_CultivateRating)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateRating));
						goto IL_2616;
					case 40:
						((TaskCondition_UnlockCoachPrivilege)(taskCondition_UnlockCoachPrivilege)).MergeFrom((TaskCondition_UnlockCoachPrivilege)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockCoachPrivilege));
						goto IL_298b;
					case 258:
						num = ((num2 != (uint)ExprUtility.Add((1638725381), (-1638724979))) ? 152 : 265);
						continue;
					case 11:
						if (num2 != (uint)(50))
						{
							goto IL_517f;
						}
						num = 334;
						continue;
					case 439:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_UnlockVtuberAndStar));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockVtuberAndStar = (Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(taskCondition_UnlockVtuberAndStar);
						break;
					case 275:
						num = ((num2 != (uint)(0x654CD93D ^ 1699535063)) ? 171 : 470);
						continue;
					case 397:
						num = ((num2 > (uint)(690)) ? 55 : 427);
						continue;
					case 401:
						taskCondition_GetStoryInquiryClue = new TaskCondition_GetStoryInquiryClue();
						if (valueCase_ == (ValueOneofCase)(21))
						{
							num = 432;
							continue;
						}
						goto IL_36c9;
					case 153:
						((Cfg.Taskconf.TaskCondition_StartCultivateScript)(taskCondition_StartCultivateScript)).MergeFrom((Cfg.Taskconf.TaskCondition_StartCultivateScript)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartCultivateScript));
						goto IL_5471;
					case 308:
						((TaskCondition_ClientActionGuide)(taskCondition_ClientActionGuide)).MergeFrom((TaskCondition_ClientActionGuide)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionGuide));
						goto IL_3e51;
					case 398:
						taskCondition_BattleRebornCharacterCnt = new TaskCondition_BattleRebornCharacterCnt();
						if (valueCase_ == (ValueOneofCase)38)
						{
							num = 271;
							continue;
						}
						goto IL_40d3;
					case 158:
						((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(taskCondition_DungeonWinCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDungeonWinCnt));
						goto IL_1e7d;
					case 130:
						taskCondition_StartPvpArenaCnt = new TaskCondition_StartPvpArenaCnt();
						if (valueCase_ == (ValueOneofCase)17)
						{
							num = 177;
							continue;
						}
						goto IL_32b0;
					case 321:
						if (num2 != (uint)(610))
						{
							goto IL_517f;
						}
						num = 127;
						continue;
					case 203:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_WillPowerNum));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionWillPowerNum = (TaskCondition_WillPowerNum)(taskCondition_WillPowerNum);
						break;
					case 125:
						taskCondition_BattleSubKeyGTE = new TaskCondition_BattleSubKeyGTE();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((310342353), (1257113086)))
						{
							num = 377;
							continue;
						}
						goto IL_4988;
					case 420:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_PlayerLevel));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionPlayerLevel = (TaskCondition_PlayerLevel)(taskCondition_PlayerLevel);
						break;
					case 240:
						((TaskCondition_VtuberChallengeAllSumDamage)(taskCondition_VtuberChallengeAllSumDamage)).MergeFrom((TaskCondition_VtuberChallengeAllSumDamage)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeAllSumDamage));
						goto IL_3da8;
					case 431:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_VtuberChallengeUltimateSkillCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeUltimateSkillCnt = (TaskCondition_VtuberChallengeUltimateSkillCnt)(taskCondition_VtuberChallengeUltimateSkillCnt);
						break;
					case 53:
						((Cfg.Taskconf.TaskCondition_BattleUsePauseCnt)(taskCondition_BattleUsePauseCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleUsePauseCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleUsePauseCnt));
						goto IL_25a2;
					case 307:
						taskCondition_TeamNum = new TaskCondition_TeamNum();
						if (valueCase_ == (ValueOneofCase)(0x7D30D9B4 ^ 2100353423))
						{
							num = 126;
							continue;
						}
						goto IL_11dc;
					case 150:
						((TaskCondition_BattleSubKeyUniqueIPID)(taskCondition_BattleSubKeyUniqueIPID)).MergeFrom((TaskCondition_BattleSubKeyUniqueIPID)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyUniqueIPID));
						goto IL_2d61;
					case 367:
						taskCondition_BattleSubKeyUniqueIPID = new TaskCondition_BattleSubKeyUniqueIPID();
						if (valueCase_ == (ValueOneofCase)(537900291 ^ 0x200FB563))
						{
							num = 150;
							continue;
						}
						goto IL_2d61;
					case 459:
						if (num2 != (uint)ExprUtility.Add((588497653), (-588497171)))
						{
							goto IL_517f;
						}
						num = 442;
						continue;
					case 178:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleSubKeyACC));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyACC = (TaskCondition_BattleSubKeyACC)(taskCondition_BattleSubKeyACC);
						break;
					case 106:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_UpgradeAssistCardStar));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardStar = (Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(taskCondition_UpgradeAssistCardStar);
						break;
					case 408:
						taskCondition_BoardStarNum = new TaskCondition_BoardStarNum();
						if (valueCase_ == (ValueOneofCase)75)
						{
							num = 479;
							continue;
						}
						goto IL_13ca;
					case 6:
						if (num2 != (uint)(538))
						{
							goto IL_517f;
						}
						num = 69;
						continue;
					case 384:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleVtypeDungeonCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleVtypeDungeonCnt = (Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(taskCondition_BattleVtypeDungeonCnt);
						break;
					case 363:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CompleteCultivate));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteCultivate = (TaskCondition_CompleteCultivate)(taskCondition_CompleteCultivate);
						break;
					case 472:
						((TaskCondition_BattleSubKeyACC)(taskCondition_BattleSubKeyACC)).MergeFrom((TaskCondition_BattleSubKeyACC)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyACC));
						goto IL_4d50;
					case 90:
						((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(taskCondition_BattleSummonSurvivalCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSummonSurvivalCnt));
						goto IL_4ab3;
					case 429:
						taskCondition_ShopBuyCard = new TaskCondition_ShopBuyCard();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((575908696), (-575908633)))
						{
							num = 105;
							continue;
						}
						goto IL_1196;
					case 306:
						if (num2 != (uint)186)
						{
							goto IL_517f;
						}
						num = 448;
						continue;
					case 252:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_VtuberChallengeFinalBoss));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeFinalBoss = (TaskCondition_VtuberChallengeFinalBoss)(taskCondition_VtuberChallengeFinalBoss);
						break;
					case 349:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_StoryUnlockAchievement));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStoryUnlockAchievement = (Cfg.Taskconf.TaskCondition_StoryUnlockAchievement)(taskCondition_StoryUnlockAchievement);
						break;
					case 410:
						((TaskCondition_FinishNewBieGuideidList)(taskCondition_FinishNewBieGuideidList)).MergeFrom((TaskCondition_FinishNewBieGuideidList)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishNewBieGuideidList));
						goto IL_386d;
					case 368:
						num = ((num2 <= (uint)(386)) ? 460 : 342);
						continue;
					case 304:
						((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(taskCondition_GloryMemoryCircleStoryPass)).MergeFrom((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryPass));
						goto IL_17d7;
					case 193:
						((TaskCondition_CompleteBattle)(taskCondition_CompleteBattle)).MergeFrom((TaskCondition_CompleteBattle)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteBattle));
						goto IL_4533;
					case 134:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleSubKeyEnoughValue));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyEnoughValue = (Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(taskCondition_BattleSubKeyEnoughValue);
						break;
					case 85:
						((Cfg.Taskconf.TaskCondition_UnlockAssistCardCnt)(taskCondition_UnlockAssistCardCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_UnlockAssistCardCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockAssistCardCnt));
						goto IL_1897;
					case 142:
						taskCondition_UnlockCoachPrivilegeNum = new TaskCondition_UnlockCoachPrivilegeNum();
						if (valueCase_ == (ValueOneofCase)(78))
						{
							num = 146;
							continue;
						}
						goto IL_2794;
					case 241:
						num = ((num2 <= (uint)(610)) ? 71 : 269);
						continue;
					case 409:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_FinishInquiryPreTaskNum));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishInquiryPreTaskNum = (TaskCondition_FinishInquiryPreTaskNum)(taskCondition_FinishInquiryPreTaskNum);
						break;
					case 71:
						num = ((num2 <= (uint)(578)) ? 180 : 48);
						continue;
					case 129:
						taskCondition_BattleUseUltimateSkillCnt = new TaskCondition_BattleUseUltimateSkillCnt();
						if (valueCase_ == (ValueOneofCase)28)
						{
							num = 213;
							continue;
						}
						goto IL_2ee8;
					case 41:
						taskCondition_ParticipateCoach = new TaskCondition_ParticipateCoach();
						if (valueCase_ == (ValueOneofCase)(99))
						{
							num = 318;
							continue;
						}
						goto IL_4089;
					case 354:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_DungeonWinCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDungeonWinCnt = (Cfg.Taskconf.TaskCondition_DungeonWinCnt)(taskCondition_DungeonWinCnt);
						break;
					case 322:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_InheritCultivateCard));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionInheritCultivateCard = (Cfg.Taskconf.TaskCondition_InheritCultivateCard)(taskCondition_InheritCultivateCard);
						break;
					case 359:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_ScriptRefreshShopCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionScriptRefreshShopCnt = (Cfg.Taskconf.TaskCondition_ScriptRefreshShopCnt)(taskCondition_ScriptRefreshShopCnt);
						break;
					case 444:
						((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(taskCondition_GloryMemoryBattleTotalWinCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_GloryMemoryBattleTotalWinCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleTotalWinCnt));
						goto IL_3d1b;
					case 270:
						num = ((num2 == (uint)(290)) ? 434 : 87);
						continue;
					case 128:
						if (num2 != (uint)(442))
						{
							goto IL_517f;
						}
						num = 298;
						continue;
					case 475:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_SettleScript));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionSettleScript = (TaskCondition_SettleScript)(taskCondition_SettleScript);
						break;
					case 243:
						num = ((num2 <= (uint)(746)) ? 141 : 426);
						continue;
					case 358:
						if (num2 != (uint)(242))
						{
							goto IL_517f;
						}
						num = 239;
						continue;
					case 217:
						num = ((num2 == (uint)546) ? 197 : 362);
						continue;
					case 399:
						num = ((num2 <= (uint)(218)) ? 464 : 73);
						continue;
					case 450:
						taskCondition_StartCultivateScript = new TaskCondition_StartCultivateScript();
						if (valueCase_ == (ValueOneofCase)(12))
						{
							num = 153;
							continue;
						}
						goto IL_5471;
					case 483:
						num = ((num2 != (uint)(514)) ? 296 : 159);
						continue;
					case 280:
						num = ((num2 != (uint)698) ? 294 : 110);
						continue;
					case 464:
						num = ((num2 <= (uint)106) ? 202 : 445);
						continue;
					case 212:
						((TaskCondition_StartPvpLadderCnt)(taskCondition_StartPvpLadderCnt)).MergeFrom((TaskCondition_StartPvpLadderCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPvpLadderCnt));
						goto IL_5121;
					case 105:
						((TaskCondition_ShopBuyCard)(taskCondition_ShopBuyCard)).MergeFrom((TaskCondition_ShopBuyCard)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionShopBuyCard));
						goto IL_1196;
					case 93:
						num = ((num2 <= (uint)(242)) ? 66 : 403);
						continue;
					case 381:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleTeamDamageTaken));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleTeamDamageTaken = (Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(taskCondition_BattleTeamDamageTaken);
						break;
					case 155:
						((TaskCondition_UnlockBattleVtypeStyle)(taskCondition_UnlockBattleVtypeStyle)).MergeFrom((TaskCondition_UnlockBattleVtypeStyle)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockBattleVtypeStyle));
						goto IL_3c5b;
					case 388:
						taskCondition_IpUltimateSkillCnt = new TaskCondition_IpUltimateSkillCnt();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((2086151994), (2086152043)))
						{
							num = 424;
							continue;
						}
						goto IL_39db;
					case 484:
						num = ((num2 <= (uint)(26)) ? 119 : 340);
						continue;
					case 316:
						taskCondition_CollectPlot = new TaskCondition_CollectPlot();
						if (valueCase_ == (ValueOneofCase)(44))
						{
							num = 34;
							continue;
						}
						goto IL_3072;
					case 278:
						taskCondition_CompleteCumulativeCultivate = new TaskCondition_CompleteCumulativeCultivate();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((982239153), (-982239091)))
						{
							num = 250;
							continue;
						}
						goto IL_1116;
					case 133:
						if (num2 != (uint)666)
						{
							goto IL_517f;
						}
						num = 458;
						continue;
					case 365:
						num = ((num2 == (uint)ExprUtility.Multiply((2060300445), (-212474542))) ? 107 : 26);
						continue;
					case 276:
						((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(taskCondition_CultivateBuyCardCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateBuyCardCnt));
						goto IL_18ff;
					case 432:
						((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(taskCondition_GetStoryInquiryClue)).MergeFrom((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetStoryInquiryClue));
						goto IL_36c9;
					case 138:
						num = ((num2 != (uint)810) ? 414 : 343);
						continue;
					case 457:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CompleteBattle));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteBattle = (TaskCondition_CompleteBattle)(taskCondition_CompleteBattle);
						break;
					case 218:
						taskCondition_GetVtuberCaptainMemoryCardCnt = new TaskCondition_GetVtuberCaptainMemoryCardCnt();
						if (valueCase_ == (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
						{
							num = 123;
							continue;
						}
						goto IL_2c1c;
					case 250:
						((TaskCondition_CompleteCumulativeCultivate)(taskCondition_CompleteCumulativeCultivate)).MergeFrom((TaskCondition_CompleteCumulativeCultivate)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteCumulativeCultivate));
						goto IL_1116;
					case 118:
						((TaskCondition_FollowNum)(taskCondition_FollowNum)).MergeFrom((TaskCondition_FollowNum)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFollowNum));
						goto IL_1d63;
					case 382:
						((Cfg.Taskconf.TaskCondition_UnlockScriptID)(taskCondition_UnlockScriptID)).MergeFrom((Cfg.Taskconf.TaskCondition_UnlockScriptID)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockScriptID));
						goto IL_131e;
					case 58:
						num = ((num2 > (uint)522) ? 160 : 17);
						continue;
					case 191:
						((TaskCondition_BattleWinWithExactVTypeStyle)(taskCondition_BattleWinWithExactVTypeStyle)).MergeFrom((TaskCondition_BattleWinWithExactVTypeStyle)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleWinWithExactVTypeStyle));
						goto IL_35bd;
					case 37:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CultivatePointCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivatePointCnt = (Cfg.Taskconf.TaskCondition_CultivatePointCnt)(taskCondition_CultivatePointCnt);
						break;
					case 414:
						if (num2 != (uint)(818))
						{
							goto IL_517f;
						}
						num = 259;
						continue;
					case 225:
						((TaskCondition_CompleteDifficultyScript)(taskCondition_CompleteDifficultyScript)).MergeFrom((TaskCondition_CompleteDifficultyScript)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteDifficultyScript));
						goto IL_117e;
					case 70:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CultivateRating));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateRating = (TaskCondition_CultivateRating)(taskCondition_CultivateRating);
						break;
					case 466:
						taskCondition_GetVtuberFavorLevel = new TaskCondition_GetVtuberFavorLevel();
						if (valueCase_ == (ValueOneofCase)5)
						{
							num = 309;
							continue;
						}
						goto IL_2930;
					case 45:
						taskCondition_ClientActionFunctionUnlockPresent = new TaskCondition_ClientActionFunctionUnlockPresent();
						if (valueCase_ == (ValueOneofCase)(49))
						{
							num = 4;
							continue;
						}
						goto IL_3f56;
					case 345:
						taskCondition_DungeonResultCnt = new TaskCondition_DungeonResultCnt();
						if (valueCase_ == (ValueOneofCase)7)
						{
							num = 56;
							continue;
						}
						goto IL_4a29;
					case 256:
						((Cfg.Taskconf.TaskCondition_FinishScriptResultIDs)(taskCondition_FinishScriptResultIDs)).MergeFrom((Cfg.Taskconf.TaskCondition_FinishScriptResultIDs)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishScriptResultIDs));
						goto IL_2d44;
					case 112:
						if (num2 != (uint)ExprUtility.Add((406331461), (-406330739)))
						{
							goto IL_517f;
						}
						num = 80;
						continue;
					case 108:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleOnFieldCharacterCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOnFieldCharacterCnt = (Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(taskCondition_BattleOnFieldCharacterCnt);
						break;
					case 323:
						taskCondition_FinishInquiryTask = new TaskCondition_FinishInquiryTask();
						if (valueCase_ == (ValueOneofCase)80)
						{
							num = 274;
							continue;
						}
						goto IL_16a8;
					case 52:
						((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(taskCondition_BattleStalementAmount)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleStalementAmount));
						goto IL_4fee;
					case 300:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_VtuberStar));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberStar = (TaskCondition_VtuberStar)(taskCondition_VtuberStar);
						break;
					case 198:
						num = ((num2 != (uint)(306)) ? 62 : 398);
						continue;
					case 319:
						num = ((num2 != (uint)(0x3DA7530D ^ 1034375511)) ? 321 : 408);
						continue;
					case 192:
						taskCondition_BattleWinWithExactVTypeStyle = new TaskCondition_BattleWinWithExactVTypeStyle();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-808052565), (1334960931)))
						{
							num = 191;
							continue;
						}
						goto IL_35bd;
					case 447:
						num = ((num2 != (uint)ExprUtility.Add((1108619749), (-1108619635))) ? 137 : 29);
						continue;
					case 248:
						((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(taskCondition_GetStoryInquiryTarget)).MergeFrom((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetStoryInquiryTarget));
						goto IL_4b92;
					case 332:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_GetStoryInquiryClue));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetStoryInquiryClue = (Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(taskCondition_GetStoryInquiryClue);
						break;
					case 486:
						((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(taskCondition_GloryMemoryTower)).MergeFrom((Cfg.Taskconf.TaskCondition_GloryMemoryTower)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryTower));
						goto IL_3ea7;
					case 355:
						num = ((num2 > (uint)(650)) ? 263 : 43);
						continue;
					case 27:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_ParticipateCoach));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionParticipateCoach = (TaskCondition_ParticipateCoach)(taskCondition_ParticipateCoach);
						break;
					case 20:
						((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(taskCondition_GloryMemoryCircleStoryEnd)).MergeFrom((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryEnd));
						goto IL_2546;
					case 288:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_VtuberChallengeSpecifiedWinCount));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeSpecifiedWinCount = (TaskCondition_VtuberChallengeSpecifiedWinCount)(taskCondition_VtuberChallengeSpecifiedWinCount);
						break;
					case 34:
						((Cfg.Taskconf.TaskCondition_CollectPlot)(taskCondition_CollectPlot)).MergeFrom((Cfg.Taskconf.TaskCondition_CollectPlot)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCollectPlot));
						goto IL_3072;
					case 149:
						if (num2 == (uint)ExprUtility.Add((1918948885), (-1918948627)))
						{
							num = 242;
							continue;
						}
						goto IL_517f;
					case 209:
						taskCondition_ClientActionPlayStory = new TaskCondition_ClientActionPlayStory();
						if (valueCase_ == (ValueOneofCase)47)
						{
							num = 317;
							continue;
						}
						goto IL_3042;
					case 462:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_UnlockBattleVtypeStyle));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockBattleVtypeStyle = (TaskCondition_UnlockBattleVtypeStyle)(taskCondition_UnlockBattleVtypeStyle);
						break;
					case 453:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_GloryMemoryCircleStoryEnd));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryEnd = (Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(taskCondition_GloryMemoryCircleStoryEnd);
						break;
					case 395:
						num = ((num2 > (uint)(722)) ? 243 : 397);
						continue;
					case 379:
						taskCondition_ActBlessLike = new TaskCondition_ActBlessLike();
						if (valueCase_ == (ValueOneofCase)(100))
						{
							num = 35;
							continue;
						}
						goto IL_1fb9;
					case 366:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CompleteCumulativeCultivate));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteCumulativeCultivate = (TaskCondition_CompleteCumulativeCultivate)(taskCondition_CompleteCumulativeCultivate);
						break;
					case 352:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_VtuberChallengeBossCount));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeBossCount = (TaskCondition_VtuberChallengeBossCount)(taskCondition_VtuberChallengeBossCount);
						break;
					case 223:
						((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(taskCondition_InheritCultivateCard)).MergeFrom((Cfg.Taskconf.TaskCondition_InheritCultivateCard)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionInheritCultivateCard));
						goto IL_4a69;
					case 143:
						((TaskCondition_ClientActionScriptUnlockPresent)(taskCondition_ClientActionScriptUnlockPresent)).MergeFrom((TaskCondition_ClientActionScriptUnlockPresent)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionScriptUnlockPresent));
						goto IL_5276;
					case 485:
						((TaskCondition_VtuberChallengeSpecifiedCount)(taskCondition_VtuberChallengeSpecifiedCount)).MergeFrom((TaskCondition_VtuberChallengeSpecifiedCount)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeSpecifiedCount));
						goto IL_3206;
					case 126:
						((TaskCondition_TeamNum)(taskCondition_TeamNum)).MergeFrom((TaskCondition_TeamNum)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTeamNum));
						goto IL_11dc;
					case 75:
						taskCondition_UnlockBattleVtypeStyle = new TaskCondition_UnlockBattleVtypeStyle();
						if (valueCase_ == (ValueOneofCase)(92))
						{
							num = 155;
							continue;
						}
						goto IL_3c5b;
					case 285:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_GloryMemoryMvpCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryMvpCnt = (TaskCondition_GloryMemoryMvpCnt)(taskCondition_GloryMemoryMvpCnt);
						break;
					case 94:
						taskCondition_GloryMemoryCircleStoryEnd = new TaskCondition_GloryMemoryCircleStoryEnd();
						if (valueCase_ == (ValueOneofCase)56)
						{
							num = 20;
							continue;
						}
						goto IL_2546;
					case 156:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_ShopBuyCard));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionShopBuyCard = (TaskCondition_ShopBuyCard)(taskCondition_ShopBuyCard);
						break;
					case 60:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_StartPvpArenaCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPvpArenaCnt = (Cfg.Taskconf.TaskCondition_StartPvpArenaCnt)(taskCondition_StartPvpArenaCnt);
						break;
					case 477:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleVtypeUltimateSkillCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleVtypeUltimateSkillCnt = (Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(taskCondition_BattleVtypeUltimateSkillCnt);
						break;
					case 329:
						taskCondition_GloryMemoryGrade = new TaskCondition_GloryMemoryGrade();
						if (valueCase_ == (ValueOneofCase)(84))
						{
							num = 315;
							continue;
						}
						goto IL_5173;
					case 28:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_SendStreamerLetter));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionSendStreamerLetter = (TaskCondition_SendStreamerLetter)(taskCondition_SendStreamerLetter);
						break;
					case 421:
						taskCondition_BattleUsePauseCnt = new TaskCondition_BattleUsePauseCnt();
						if (valueCase_ == (ValueOneofCase)(29))
						{
							num = 53;
							continue;
						}
						goto IL_25a2;
					case 404:
						taskCondition_GetStoryInquiryTarget = new TaskCondition_GetStoryInquiryTarget();
						if (valueCase_ == (ValueOneofCase)(22))
						{
							num = 248;
							continue;
						}
						goto IL_4b92;
					case 482:
						taskCondition_FinishInquiryPreTaskNum = new TaskCondition_FinishInquiryPreTaskNum();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((1449687789), (-2044524574)))
						{
							num = 18;
							continue;
						}
						goto IL_5167;
					case 186:
						num = ((num2 == (uint)458) ? 374 : 291);
						continue;
					case 452:
						taskCondition_VtuberChallengePassAllVtuber = new TaskCondition_VtuberChallengePassAllVtuber();
						if (valueCase_ == (ValueOneofCase)73)
						{
							num = 92;
							continue;
						}
						goto IL_5454;
					case 55:
						num = ((num2 <= (uint)(706)) ? 280 : 122);
						continue;
					case 441:
						taskCondition_FinishNewBieGuideidList = new TaskCondition_FinishNewBieGuideidList();
						if (valueCase_ == (ValueOneofCase)51)
						{
							num = 410;
							continue;
						}
						goto IL_386d;
					case 25:
						taskCondition_CompletePvpArenaTimes = new TaskCondition_CompletePvpArenaTimes();
						if (valueCase_ == (ValueOneofCase)110)
						{
							num = 161;
							continue;
						}
						goto IL_305a;
					case 260:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CultivateFirstOverPressure));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateFirstOverPressure = (Cfg.Taskconf.TaskCondition_CultivateFirstOverPressure)(taskCondition_CultivateFirstOverPressure);
						break;
					case 107:
						taskCondition_VtuberChallengeUltimateSkillCnt = new TaskCondition_VtuberChallengeUltimateSkillCnt();
						if (valueCase_ == (ValueOneofCase)105)
						{
							num = 446;
							continue;
						}
						goto IL_0d3a;
					case 61:
						if (num2 == (uint)858)
						{
							num = 201;
							continue;
						}
						goto IL_517f;
					case 123:
						((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(taskCondition_GetVtuberCaptainMemoryCardCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberCaptainMemoryCardCnt));
						goto IL_2c1c;
					case 208:
						((TaskCondition_StartPVP)(taskCondition_StartPVP)).MergeFrom((TaskCondition_StartPVP)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPVP));
						goto IL_1ef8;
					case 72:
						taskCondition_StoryUnlockAchievement = new TaskCondition_StoryUnlockAchievement();
						if (valueCase_ == (ValueOneofCase)(20))
						{
							num = 205;
							continue;
						}
						goto IL_1e31;
					case 121:
						taskCondition_BattleVtypeDungeonCnt = new TaskCondition_BattleVtypeDungeonCnt();
						if (valueCase_ == (ValueOneofCase)(42))
						{
							num = 311;
							continue;
						}
						goto IL_2201;
					case 228:
						taskCondition_CultivatePointCnt = new TaskCondition_CultivatePointCnt();
						if (valueCase_ == (ValueOneofCase)(26))
						{
							num = 229;
							continue;
						}
						goto IL_3849;
					case 234:
						taskCondition_ClientActionGuide = new TaskCondition_ClientActionGuide();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((2107430259), (2107430211)))
						{
							num = 308;
							continue;
						}
						goto IL_3e51;
					case 378:
						if (num2 == (uint)(130))
						{
							num = 170;
							continue;
						}
						goto IL_517f;
					case 262:
						taskCondition_UnlockVtuberCnt = new TaskCondition_UnlockVtuberCnt();
						if (valueCase_ == (ValueOneofCase)3)
						{
							num = 371;
							continue;
						}
						goto IL_282d;
					case 245:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_UsedIPIDFinshScript));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUsedIPIDFinshScript = (TaskCondition_UsedIPIDFinshScript)(taskCondition_UsedIPIDFinshScript);
						break;
					case 333:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_ActLoginDay));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionActLoginDay = (TaskCondition_ActLoginDay)(taskCondition_ActLoginDay);
						break;
					case 377:
						((TaskCondition_BattleSubKeyGTE)(taskCondition_BattleSubKeyGTE)).MergeFrom((TaskCondition_BattleSubKeyGTE)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyGTE));
						goto IL_4988;
					case 199:
						((Cfg.Taskconf.TaskCondition_CultivateFirstOverPressure)(taskCondition_CultivateFirstOverPressure)).MergeFrom((Cfg.Taskconf.TaskCondition_CultivateFirstOverPressure)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateFirstOverPressure));
						goto IL_3143;
					case 124:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleStalementAmount));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleStalementAmount = (Cfg.Taskconf.TaskCondition_BattleStalementAmount)(taskCondition_BattleStalementAmount);
						break;
					case 151:
						taskCondition_BattleSubKeyEnoughValue = new TaskCondition_BattleSubKeyEnoughValue();
						if (valueCase_ == (ValueOneofCase)37)
						{
							num = 204;
							continue;
						}
						goto IL_2446;
					case 255:
						num = ((num2 == (uint)82) ? 344 : 179);
						continue;
					case 113:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_EquipAssist));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionEquipAssist = (TaskCondition_EquipAssist)(taskCondition_EquipAssist);
						break;
					case 48:
						num = ((num2 <= (uint)594) ? 79 : 319);
						continue;
					case 298:
						taskCondition_GloryMemoryCircleStoryPass = new TaskCondition_GloryMemoryCircleStoryPass();
						if (valueCase_ == (ValueOneofCase)55)
						{
							num = 304;
							continue;
						}
						goto IL_17d7;
					case 2:
						((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(taskCondition_BattleTeamDamageTaken)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleTeamDamageTaken));
						goto IL_4bf7;
					case 315:
						((TaskCondition_GloryMemoryGrade)(taskCondition_GloryMemoryGrade)).MergeFrom((TaskCondition_GloryMemoryGrade)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryGrade));
						goto IL_5173;
					case 43:
						num = ((num2 == (uint)(642)) ? 323 : 380);
						continue;
					case 13:
						((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(taskCondition_UpgradeAssistCardStar)).MergeFrom((Cfg.Taskconf.TaskCondition_UpgradeAssistCardStar)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardStar));
						goto IL_23cb;
					case 68:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_DefeatStreamer));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDefeatStreamer = (Cfg.Taskconf.TaskCondition_DefeatStreamer)(taskCondition_DefeatStreamer);
						break;
					case 160:
						num = ((num2 <= (uint)(538)) ? 473 : 217);
						continue;
					case 3:
						((Cfg.Taskconf.TaskCondition_CultivateLoseRecoverCnt)(taskCondition_CultivateLoseRecoverCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_CultivateLoseRecoverCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateLoseRecoverCnt));
						goto IL_2caa;
					case 331:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleOnlyOneOnFieldCharacter));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOnlyOneOnFieldCharacter = (Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(taskCondition_BattleOnlyOneOnFieldCharacter);
						break;
					case 335:
						((TaskCondition_VtuberChallengeSpecifiedWinCount)(taskCondition_VtuberChallengeSpecifiedWinCount)).MergeFrom((TaskCondition_VtuberChallengeSpecifiedWinCount)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeSpecifiedWinCount));
						goto IL_3785;
					case 454:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_TotalPvpArenaWinCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTotalPvpArenaWinCnt = (Cfg.Taskconf.TaskCondition_TotalPvpArenaWinCnt)(taskCondition_TotalPvpArenaWinCnt);
						break;
					case 391:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleSubKeyGTE));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyGTE = (TaskCondition_BattleSubKeyGTE)(taskCondition_BattleSubKeyGTE);
						break;
					case 170:
						taskCondition_CultivateBuyCardCnt = new TaskCondition_CultivateBuyCardCnt();
						if (valueCase_ == (ValueOneofCase)16)
						{
							num = 276;
							continue;
						}
						goto IL_18ff;
					case 14:
						((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(taskCondition_GetVtuberFavorCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_GetVtuberFavorCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberFavorCnt));
						goto IL_2073;
					case 318:
						((TaskCondition_ParticipateCoach)(taskCondition_ParticipateCoach)).MergeFrom((TaskCondition_ParticipateCoach)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionParticipateCoach));
						goto IL_4089;
					case 179:
						if (num2 != (uint)90)
						{
							goto IL_517f;
						}
						num = 314;
						continue;
					case 167:
						if (num2 != (uint)370)
						{
							goto IL_517f;
						}
						num = 211;
						continue;
					case 324:
						taskCondition_GloryMemoryBattleContinueWinCnt = new TaskCondition_GloryMemoryBattleContinueWinCnt();
						if (valueCase_ == (ValueOneofCase)(54))
						{
							num = 196;
							continue;
						}
						goto IL_0b29;
					case 205:
						((Cfg.Taskconf.TaskCondition_StoryUnlockAchievement)(taskCondition_StoryUnlockAchievement)).MergeFrom((Cfg.Taskconf.TaskCondition_StoryUnlockAchievement)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStoryUnlockAchievement));
						goto IL_1e31;
					case 385:
						num = ((num2 == (uint)(362)) ? 281 : 167);
						continue;
					case 451:
						num = ((num2 != (uint)ExprUtility.Xor((2023776805), (2023777175))) ? 128 : 324);
						continue;
					case 204:
						((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(taskCondition_BattleSubKeyEnoughValue)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleSubKeyEnoughValue)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyEnoughValue));
						goto IL_2446;
					case 166:
						num = ((num2 <= (uint)(130)) ? 447 : 471);
						continue;
					case 69:
						taskCondition_BombPressure = new TaskCondition_BombPressure();
						if (valueCase_ == (ValueOneofCase)(67))
						{
							num = 356;
							continue;
						}
						goto IL_4edb;
					case 210:
						taskCondition_GloryMemoryTower = new TaskCondition_GloryMemoryTower();
						if (valueCase_ == (ValueOneofCase)(52))
						{
							num = 486;
							continue;
						}
						goto IL_3ea7;
					case 296:
						if (num2 == (uint)522)
						{
							num = 235;
							continue;
						}
						goto IL_517f;
					case 182:
						((TaskCondition_UseItem)(taskCondition_UseItem)).MergeFrom((TaskCondition_UseItem)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUseItem));
						goto IL_4999;
					case 201:
						taskCondition_VtuberChallengeSpecifiedWinCount = new TaskCondition_VtuberChallengeSpecifiedWinCount();
						if (valueCase_ == (ValueOneofCase)107)
						{
							num = 335;
							continue;
						}
						goto IL_3785;
					case 8:
						taskCondition_CompleteCultivate = new TaskCondition_CompleteCultivate();
						if (valueCase_ == (ValueOneofCase)66)
						{
							num = 417;
							continue;
						}
						goto IL_0a46;
					case 299:
						num = ((num2 == (uint)(394)) ? 45 : 258);
						continue;
					case 389:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CompleteScriptCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteScriptCnt = (Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(taskCondition_CompleteScriptCnt);
						break;
					case 277:
						num = ((num2 <= (uint)(554)) ? 413 : 241);
						continue;
					case 96:
						taskCondition_UnlockVtuberAndStar = new TaskCondition_UnlockVtuberAndStar();
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 77;
							continue;
						}
						goto IL_1dde;
					case 226:
						((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(taskCondition_CultivateTwoCharacterRelationLevel)).MergeFrom((Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateTwoCharacterRelationLevel));
						goto IL_15c1;
					case 145:
						taskCondition_VtuberChallengeGlobalPassCnt = new TaskCondition_VtuberChallengeGlobalPassCnt();
						if (valueCase_ == (ValueOneofCase)72)
						{
							num = 338;
							continue;
						}
						goto IL_0cca;
					case 281:
						taskCondition_UnlockScriptID = new TaskCondition_UnlockScriptID();
						if (valueCase_ == (ValueOneofCase)(45))
						{
							num = 382;
							continue;
						}
						goto IL_131e;
					case 211:
						taskCondition_FinishScriptResultIDs = new TaskCondition_FinishScriptResultIDs();
						if (valueCase_ == (ValueOneofCase)(46))
						{
							num = 256;
							continue;
						}
						goto IL_2d44;
					case 330:
						((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(taskCondition_BattleOnlyOneOnFieldCharacter)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleOnlyOneOnFieldCharacter)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOnlyOneOnFieldCharacter));
						goto IL_1291;
					case 35:
						((TaskCondition_ActBlessLike)(taskCondition_ActBlessLike)).MergeFrom((TaskCondition_ActBlessLike)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionActBlessLike));
						goto IL_1fb9;
					case 283:
						num = ((num2 == (uint)754) ? 125 : 390);
						continue;
					case 238:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CoachPassNum));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCoachPassNum = (TaskCondition_CoachPassNum)(taskCondition_CoachPassNum);
						break;
					case 446:
						((TaskCondition_VtuberChallengeUltimateSkillCnt)(taskCondition_VtuberChallengeUltimateSkillCnt)).MergeFrom((TaskCondition_VtuberChallengeUltimateSkillCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeUltimateSkillCnt));
						goto IL_0d3a;
					case 30:
						((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(taskCondition_CultivateCardCollect)).MergeFrom((Cfg.Taskconf.TaskCondition_CultivateCardCollect)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateCardCollect));
						goto IL_164f;
					case 42:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BoardStarNum));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBoardStarNum = (TaskCondition_BoardStarNum)(taskCondition_BoardStarNum);
						break;
					case 24:
						taskCondition_VtuberChallengeFinalBoss = new TaskCondition_VtuberChallengeFinalBoss();
						if (valueCase_ == (ValueOneofCase)(0x21E7AF9D ^ 568831959))
						{
							num = 474;
							continue;
						}
						goto IL_1ac2;
					case 148:
						num = ((num2 != (uint)882) ? 187 : 25);
						continue;
					case 326:
						num = ((num2 <= (uint)(802)) ? 31 : 76);
						continue;
					case 334:
						taskCondition_DungeonWinCnt = new TaskCondition_DungeonWinCnt();
						if (valueCase_ == (ValueOneofCase)6)
						{
							num = 158;
							continue;
						}
						goto IL_1e7d;
					case 458:
						taskCondition_StartPvpLadderCnt = new TaskCondition_StartPvpLadderCnt();
						if (valueCase_ == (ValueOneofCase)(83))
						{
							num = 212;
							continue;
						}
						goto IL_5121;
					case 135:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_VtuberChallengeWinCount));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeWinCount = (TaskCondition_VtuberChallengeWinCount)(taskCondition_VtuberChallengeWinCount);
						break;
					case 339:
						taskCondition_BattleOnFieldCharacterCnt = new TaskCondition_BattleOnFieldCharacterCnt();
						if (valueCase_ == (ValueOneofCase)34)
						{
							num = 423;
							continue;
						}
						goto IL_41e9;
					case 206:
						taskCondition_CompleteScriptCnt = new TaskCondition_CompleteScriptCnt();
						if (valueCase_ == (ValueOneofCase)(4))
						{
							num = 360;
							continue;
						}
						goto IL_0c87;
					case 164:
						num = ((num2 > (uint)(874)) ? 148 : 232);
						continue;
					case 362:
						if (num2 != (uint)(554))
						{
							goto IL_517f;
						}
						num = 237;
						continue;
					case 491:
						taskCondition_BattleVtypeUltimateSkillCnt = new TaskCondition_BattleVtypeUltimateSkillCnt();
						if (valueCase_ == (ValueOneofCase)(41))
						{
							num = 393;
							continue;
						}
						goto IL_50a8;
					case 302:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_ClientActionScriptUnlockPresent));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionScriptUnlockPresent = (TaskCondition_ClientActionScriptUnlockPresent)(taskCondition_ClientActionScriptUnlockPresent);
						break;
					case 26:
						num = ((num2 == (uint)ExprUtility.Multiply((-1139896379), (247236906))) ? 438 : 61);
						continue;
					case 253:
						taskCondition_CellBoxUnlockGrid = new TaskCondition_CellBoxUnlockGrid();
						if (valueCase_ == (ValueOneofCase)(89))
						{
							num = 139;
							continue;
						}
						goto IL_360d;
					case 412:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CompletePvpArenaTimes));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompletePvpArenaTimes = (TaskCondition_CompletePvpArenaTimes)(taskCondition_CompletePvpArenaTimes);
						break;
					case 190:
						if (num2 == (uint)ExprUtility.Add((-643879115), (643879917)))
						{
							num = 379;
							continue;
						}
						goto IL_517f;
					case 406:
						if (num2 != (uint)ExprUtility.Add((345570861), (-345570227)))
						{
							goto IL_517f;
						}
						num = 81;
						continue;
					case 200:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_GloryMemoryCircleStoryPass));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryCircleStoryPass = (Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(taskCondition_GloryMemoryCircleStoryPass);
						break;
					case 314:
						taskCondition_InheritCultivateCard = new TaskCondition_InheritCultivateCard();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1698596379), (-1555418321)))
						{
							num = 223;
							continue;
						}
						goto IL_4a69;
					case 176:
						((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(taskCondition_CultivateResultLevel)).MergeFrom((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateResultLevel));
						goto IL_3b35;
					case 286:
						if (num2 == (uint)202)
						{
							num = 63;
							continue;
						}
						goto IL_517f;
					case 89:
						((TaskCondition_CardLevel)(taskCondition_CardLevel)).MergeFrom((TaskCondition_CardLevel)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCardLevel));
						goto IL_2f80;
					case 351:
						num = ((num2 != (uint)(770)) ? 144 : 367);
						continue;
					case 370:
						num = ((num2 == (uint)474) ? 307 : 459);
						continue;
					case 394:
						if (num2 != (uint)594)
						{
							goto IL_517f;
						}
						num = 24;
						continue;
					case 489:
						((TaskCondition_ActLoginDay)(taskCondition_ActLoginDay)).MergeFrom((TaskCondition_ActLoginDay)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionActLoginDay));
						goto IL_5323;
					case 81:
						taskCondition_UnlockCoachPrivilege = new TaskCondition_UnlockCoachPrivilege();
						if (valueCase_ == (ValueOneofCase)(79))
						{
							num = 40;
							continue;
						}
						goto IL_298b;
					case 114:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BombPressure));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBombPressure = (TaskCondition_BombPressure)(taskCondition_BombPressure);
						break;
					case 141:
						num = ((num2 == (uint)730) ? 481 : 346);
						continue;
					case 287:
						taskCondition_SettleScript = new TaskCondition_SettleScript();
						if (valueCase_ == (ValueOneofCase)82)
						{
							num = 109;
							continue;
						}
						goto IL_1d57;
					case 311:
						((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(taskCondition_BattleVtypeDungeonCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleVtypeDungeonCnt));
						goto IL_2201;
					case 221:
						if (num2 == (uint)(0x21E7AF9D ^ 568831959))
						{
							num = 267;
							continue;
						}
						goto IL_517f;
					case 290:
						taskCondition_BattleOneRoundDodgeCnt = new TaskCondition_BattleOneRoundDodgeCnt();
						if (valueCase_ == (ValueOneofCase)(31))
						{
							num = 120;
							continue;
						}
						goto IL_3672;
					case 396:
						((Cfg.Taskconf.TaskCondition_GetItemCnt)(taskCondition_GetItemCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_GetItemCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetItemCnt));
						goto IL_3d27;
					case 380:
						if (num2 == (uint)(650))
						{
							num = 388;
							continue;
						}
						goto IL_517f;
					case 80:
						taskCondition_EquipAssist = new TaskCondition_EquipAssist();
						if (valueCase_ == (ValueOneofCase)90)
						{
							num = 117;
							continue;
						}
						goto IL_3d9c;
					case 38:
						((TaskCondition_ScriptSettleCellBoxStar)(taskCondition_ScriptSettleCellBoxStar)).MergeFrom((TaskCondition_ScriptSettleCellBoxStar)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionScriptSettleCellBoxStar));
						goto IL_3eb3;
					case 173:
						num = ((num2 > (uint)186) ? 184 : 0);
						continue;
					case 487:
						num = ((num2 == (uint)ExprUtility.Multiply((-279543827), (-603659038))) ? 65 : 292);
						continue;
					case 267:
						taskCondition_GetItemCnt = new TaskCondition_GetItemCnt();
						if (valueCase_ == (ValueOneofCase)9)
						{
							num = 396;
							continue;
						}
						goto IL_3d27;
					case 433:
						num = ((num2 <= (uint)466) ? 422 : 104);
						continue;
					case 183:
						taskCondition_FollowNum = new TaskCondition_FollowNum();
						if (valueCase_ == (ValueOneofCase)85)
						{
							num = 118;
							continue;
						}
						goto IL_1d63;
					case 393:
						((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(taskCondition_BattleVtypeUltimateSkillCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleVtypeUltimateSkillCnt));
						goto IL_50a8;
					case 33:
						((TaskCondition_PlayerLevel)(taskCondition_PlayerLevel)).MergeFrom((TaskCondition_PlayerLevel)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionPlayerLevel));
						goto IL_16cc;
					case 64:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_UpgradeAssistCardLevel));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardLevel = (Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(taskCondition_UpgradeAssistCardLevel);
						break;
					case 104:
						num = ((num2 > (uint)(482)) ? 275 : 370);
						continue;
					case 461:
						taskCondition_WatchReturnGiftStory = new TaskCondition_WatchReturnGiftStory();
						if (valueCase_ == (ValueOneofCase)108)
						{
							num = 54;
							continue;
						}
						goto IL_23bf;
					case 180:
						num = ((num2 != (uint)ExprUtility.Add((-1653159515), (1653160077))) ? 169 : 488);
						continue;
					case 181:
						if (num2 != (uint)(578))
						{
							goto IL_517f;
						}
						num = 145;
						continue;
					case 49:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CultivateCardCollect));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateCardCollect = (Cfg.Taskconf.TaskCondition_CultivateCardCollect)(taskCondition_CultivateCardCollect);
						break;
					case 236:
						((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(taskCondition_UpgradeAssistCardLevel)).MergeFrom((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUpgradeAssistCardLevel));
						goto IL_39f7;
					case 195:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleSubKeyUniqueIPID));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleSubKeyUniqueIPID = (TaskCondition_BattleSubKeyUniqueIPID)(taskCondition_BattleSubKeyUniqueIPID);
						break;
					case 67:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_VtuberChallengeGlobalPassCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeGlobalPassCnt = (TaskCondition_VtuberChallengeGlobalPassCnt)(taskCondition_VtuberChallengeGlobalPassCnt);
						break;
					case 390:
						if (num2 == (uint)ExprUtility.Xor((-1183930963), (-1183930537)))
						{
							num = 478;
							continue;
						}
						goto IL_517f;
					case 469:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_ClientActionPlayStory));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionPlayStory = (Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(taskCondition_ClientActionPlayStory);
						break;
					case 328:
						taskCondition_BattleOnlyOneOnFieldCharacter = new TaskCondition_BattleOnlyOneOnFieldCharacter();
						if (valueCase_ == (ValueOneofCase)(40))
						{
							num = 330;
							continue;
						}
						goto IL_1291;
					case 214:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_FinishNewBieGuideidList));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishNewBieGuideidList = (TaskCondition_FinishNewBieGuideidList)(taskCondition_FinishNewBieGuideidList);
						break;
					case 427:
						num = ((num2 == (uint)(674)) ? 329 : 154);
						continue;
					case 282:
						taskCondition_BattleStalementAmount = new TaskCondition_BattleStalementAmount();
						if (valueCase_ == (ValueOneofCase)(35))
						{
							num = 52;
							continue;
						}
						goto IL_4fee;
					case 16:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleWinWithExactVTypeStyle));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleWinWithExactVTypeStyle = (TaskCondition_BattleWinWithExactVTypeStyle)(taskCondition_BattleWinWithExactVTypeStyle);
						break;
					case 177:
						((Cfg.Taskconf.TaskCondition_StartPvpArenaCnt)(taskCondition_StartPvpArenaCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_StartPvpArenaCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPvpArenaCnt));
						goto IL_32b0;
					case 242:
						taskCondition_BattleOneHitDamageCnt = new TaskCondition_BattleOneHitDamageCnt();
						if (valueCase_ == (ValueOneofCase)32)
						{
							num = 289;
							continue;
						}
						goto IL_4527;
					case 479:
						((TaskCondition_BoardStarNum)(taskCondition_BoardStarNum)).MergeFrom((TaskCondition_BoardStarNum)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBoardStarNum));
						goto IL_13ca;
					case 263:
						num = ((num2 == (uint)658) ? 287 : 133);
						continue;
					case 66:
						num = ((num2 == (uint)ExprUtility.Add((460106741), (-460106515))) ? 129 : 230);
						continue;
					case 100:
						num = ((num2 > (uint)858) ? 164 : 365);
						continue;
					case 383:
						num = ((num2 <= (uint)ExprUtility.Multiply((-35779707), (369167466))) ? 93 : 244);
						continue;
					case 136:
						num = ((num2 != (uint)(346)) ? 116 : 97);
						continue;
					case 309:
						((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(taskCondition_GetVtuberFavorLevel)).MergeFrom((Cfg.Taskconf.TaskCondition_GetVtuberFavorLevel)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberFavorLevel));
						goto IL_2930;
					case 310:
						if (num2 != (uint)(874))
						{
							goto IL_517f;
						}
						num = 430;
						continue;
					case 233:
						num = ((num2 == (uint)(794)) ? 41 : 190);
						continue;
					case 442:
						taskCondition_CultivateRating = new TaskCondition_CultivateRating();
						if (valueCase_ == (ValueOneofCase)60)
						{
							num = 476;
							continue;
						}
						goto IL_2616;
					case 227:
						((TaskCondition_TeamScore)(taskCondition_TeamScore)).MergeFrom((TaskCondition_TeamScore)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTeamScore));
						goto IL_1b5c;
					case 117:
						((TaskCondition_EquipAssist)(taskCondition_EquipAssist)).MergeFrom((TaskCondition_EquipAssist)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionEquipAssist));
						goto IL_3d9c;
					case 413:
						num = ((num2 <= (uint)(498)) ? 433 : 58);
						continue;
					case 17:
						num = ((num2 == (uint)(506)) ? 429 : 483);
						continue;
					case 340:
						num = ((num2 != (uint)34) ? 78 : 206);
						continue;
					case 21:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 98;
							continue;
						}
						return;
					case 120:
						((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(taskCondition_BattleOneRoundDodgeCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOneRoundDodgeCnt));
						goto IL_3672;
					case 44:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleOneRoundDodgeCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOneRoundDodgeCnt = (Cfg.Taskconf.TaskCondition_BattleOneRoundDodgeCnt)(taskCondition_BattleOneRoundDodgeCnt);
						break;
					case 471:
						num = ((num2 <= (uint)ExprUtility.Add((1493720069), (-1493719923))) ? 357 : 456);
						continue;
					case 392:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_UnlockAssistCardCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockAssistCardCnt = (Cfg.Taskconf.TaskCondition_UnlockAssistCardCnt)(taskCondition_UnlockAssistCardCnt);
						break;
					case 102:
						((TaskCondition_SendStreamerLetter)(taskCondition_SendStreamerLetter)).MergeFrom((TaskCondition_SendStreamerLetter)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionSendStreamerLetter));
						goto IL_3a81;
					case 88:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_StartPvpLadderCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartPvpLadderCnt = (TaskCondition_StartPvpLadderCnt)(taskCondition_StartPvpLadderCnt);
						break;
					case 449:
						((TaskCondition_VtuberChallengeWinCount)(taskCondition_VtuberChallengeWinCount)).MergeFrom((TaskCondition_VtuberChallengeWinCount)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeWinCount));
						goto IL_0815;
					case 274:
						((TaskCondition_FinishInquiryTask)(taskCondition_FinishInquiryTask)).MergeFrom((TaskCondition_FinishInquiryTask)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishInquiryTask));
						goto IL_16a8;
					case 303:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_UnlockVtuberCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockVtuberCnt = (Cfg.Taskconf.TaskCondition_UnlockVtuberCnt)(taskCondition_UnlockVtuberCnt);
						break;
					case 372:
						((TaskCondition_UsedCardCommonBattle)(taskCondition_UsedCardCommonBattle)).MergeFrom((TaskCondition_UsedCardCommonBattle)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUsedCardCommonBattle));
						goto IL_3861;
					case 174:
						taskCondition_CultivateResultLevel = new TaskCondition_CultivateResultLevel();
						if (valueCase_ == (ValueOneofCase)8)
						{
							num = 176;
							continue;
						}
						goto IL_3b35;
					case 231:
						taskCondition_VtuberChallengeAllSumDamage = new TaskCondition_VtuberChallengeAllSumDamage();
						if (valueCase_ == (ValueOneofCase)104)
						{
							num = 240;
							continue;
						}
						goto IL_3da8;
					case 271:
						((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(taskCondition_BattleRebornCharacterCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleRebornCharacterCnt));
						goto IL_40d3;
					case 347:
						((TaskCondition_VtuberStar)(taskCondition_VtuberStar)).MergeFrom((TaskCondition_VtuberStar)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberStar));
						goto IL_16d8;
					case 403:
						num = ((num2 > (uint)(258)) ? 157 : 185);
						continue;
					case 219:
						taskCondition_ActLoginDay = new TaskCondition_ActLoginDay();
						if (valueCase_ == (ValueOneofCase)(71))
						{
							num = 489;
							continue;
						}
						goto IL_5323;
					case 54:
						((TaskCondition_WatchReturnGiftStory)(taskCondition_WatchReturnGiftStory)).MergeFrom((TaskCondition_WatchReturnGiftStory)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionWatchReturnGiftStory));
						goto IL_23bf;
					case 343:
						taskCondition_StartPVP = new TaskCondition_StartPVP();
						if (valueCase_ == (ValueOneofCase)(101))
						{
							num = 208;
							continue;
						}
						goto IL_1ef8;
					case 266:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CultivateTwoCharacterRelationLevel));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateTwoCharacterRelationLevel = (Cfg.Taskconf.TaskCondition_CultivateTwoCharacterRelationLevel)(taskCondition_CultivateTwoCharacterRelationLevel);
						break;
					case 375:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_ClientActionGuide));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionGuide = (TaskCondition_ClientActionGuide)(taskCondition_ClientActionGuide);
						break;
					case 215:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_UseItem));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUseItem = (TaskCondition_UseItem)(taskCondition_UseItem);
						break;
					case 159:
						taskCondition_UsedCardCommonBattle = new TaskCondition_UsedCardCommonBattle();
						if (valueCase_ == (ValueOneofCase)64)
						{
							num = 372;
							continue;
						}
						goto IL_3861;
					case 87:
						if (num2 != (uint)ExprUtility.Add((-1835968387), (1835968685)))
						{
							goto IL_517f;
						}
						num = 151;
						continue;
					case 417:
						((TaskCondition_CompleteCultivate)(taskCondition_CompleteCultivate)).MergeFrom((TaskCondition_CompleteCultivate)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteCultivate));
						goto IL_0a46;
					case 196:
						((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(taskCondition_GloryMemoryBattleContinueWinCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleContinueWinCnt));
						goto IL_0b29;
					case 162:
						if (num2 != (uint)(690))
						{
							goto IL_517f;
						}
						num = 189;
						continue;
					case 448:
						taskCondition_UnlockAssistCardCnt = new TaskCondition_UnlockAssistCardCnt();
						if (valueCase_ == (ValueOneofCase)23)
						{
							num = 85;
							continue;
						}
						goto IL_1897;
					case 235:
						taskCondition_CompleteDifficultyScript = new TaskCondition_CompleteDifficultyScript();
						if (valueCase_ == (ValueOneofCase)(65))
						{
							num = 225;
							continue;
						}
						goto IL_117e;
					case 473:
						num = ((num2 == (uint)530) ? 8 : 6);
						continue;
					case 77:
						((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(taskCondition_UnlockVtuberAndStar)).MergeFrom((Cfg.Taskconf.TaskCondition_UnlockVtuberAndStar)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockVtuberAndStar));
						goto IL_1dde;
					case 292:
						if (num2 != (uint)834)
						{
							goto IL_517f;
						}
						num = 231;
						continue;
					case 213:
						((Cfg.Taskconf.TaskCondition_BattleUseUltimateSkillCnt)(taskCondition_BattleUseUltimateSkillCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleUseUltimateSkillCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleUseUltimateSkillCnt));
						goto IL_2ee8;
					case 197:
						taskCondition_UsedIPIDFinshScript = new TaskCondition_UsedIPIDFinshScript();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-1372218489), (-1372218429)))
						{
							num = 336;
							continue;
						}
						goto IL_2855;
					case 265:
						taskCondition_ClientActionScriptUnlockPresent = new TaskCondition_ClientActionScriptUnlockPresent();
						if (valueCase_ == (ValueOneofCase)(50))
						{
							num = 143;
							continue;
						}
						goto IL_5276;
					case 4:
						((TaskCondition_ClientActionFunctionUnlockPresent)(taskCondition_ClientActionFunctionUnlockPresent)).MergeFrom((TaskCondition_ClientActionFunctionUnlockPresent)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionFunctionUnlockPresent));
						goto IL_3f56;
					case 342:
						num = ((num2 > (uint)(410)) ? 216 : 299);
						continue;
					case 139:
						((TaskCondition_CellBoxUnlockGrid)(taskCondition_CellBoxUnlockGrid)).MergeFrom((TaskCondition_CellBoxUnlockGrid)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCellBoxUnlockGrid));
						goto IL_360d;
					case 12:
						taskCondition_BattleTeamDamageTaken = new TaskCondition_BattleTeamDamageTaken();
						if (valueCase_ == (ValueOneofCase)(33))
						{
							num = 2;
							continue;
						}
						goto IL_4bf7;
					case 140:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_VtuberChallengeSpecifiedCount));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeSpecifiedCount = (TaskCondition_VtuberChallengeSpecifiedCount)(taskCondition_VtuberChallengeSpecifiedCount);
						break;
					case 163:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_UnlockCoachPrivilege));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockCoachPrivilege = (TaskCondition_UnlockCoachPrivilege)(taskCondition_UnlockCoachPrivilege);
						break;
					case 116:
						if (num2 != (uint)354)
						{
							goto IL_517f;
						}
						num = 316;
						continue;
					case 284:
						taskCondition_ScriptSettleCellBoxStar = new TaskCondition_ScriptSettleCellBoxStar();
						if (valueCase_ == (ValueOneofCase)(93))
						{
							num = 38;
							continue;
						}
						goto IL_3eb3;
					case 438:
						taskCondition_VtuberChallengeSpecifiedCount = new TaskCondition_VtuberChallengeSpecifiedCount();
						if (valueCase_ == (ValueOneofCase)106)
						{
							num = 485;
							continue;
						}
						goto IL_3206;
					case 194:
						num = ((num2 != (uint)98) ? 36 : 450);
						continue;
					case 297:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_GetItemCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetItemCnt = (Cfg.Taskconf.TaskCondition_GetItemCnt)(taskCondition_GetItemCnt);
						break;
					case 220:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_FollowNum));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFollowNum = (TaskCondition_FollowNum)(taskCondition_FollowNum);
						break;
					case 127:
						taskCondition_UseItem = new TaskCondition_UseItem();
						if (valueCase_ == (ValueOneofCase)76)
						{
							num = 182;
							continue;
						}
						goto IL_4999;
					case 10:
						((TaskCondition_WillPowerNum)(taskCondition_WillPowerNum)).MergeFrom((TaskCondition_WillPowerNum)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionWillPowerNum));
						goto IL_3370;
					case 291:
						if (num2 != (uint)466)
						{
							goto IL_517f;
						}
						num = 482;
						continue;
					case 360:
						((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(taskCondition_CompleteScriptCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteScriptCnt));
						goto IL_0c87;
					case 443:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CompleteDifficultyScript));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompleteDifficultyScript = (TaskCondition_CompleteDifficultyScript)(taskCondition_CompleteDifficultyScript);
						break;
					case 344:
						taskCondition_ScriptRefreshShopCnt = new TaskCondition_ScriptRefreshShopCnt();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-201418147), (201418157)))
						{
							num = 455;
							continue;
						}
						goto IL_2f34;
					case 146:
						((TaskCondition_UnlockCoachPrivilegeNum)(taskCondition_UnlockCoachPrivilegeNum)).MergeFrom((TaskCondition_UnlockCoachPrivilegeNum)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUnlockCoachPrivilegeNum));
						goto IL_2794;
					case 56:
						((Cfg.Taskconf.TaskCondition_DungeonResultCnt)(taskCondition_DungeonResultCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_DungeonResultCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDungeonResultCnt));
						goto IL_4a29;
					case 86:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_FinishInquiryTask));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishInquiryTask = (TaskCondition_FinishInquiryTask)(taskCondition_FinishInquiryTask);
						break;
					case 272:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_StatusCharacterPressure));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStatusCharacterPressure = (TaskCondition_StatusCharacterPressure)(taskCondition_StatusCharacterPressure);
						break;
					case 418:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_IpUltimateSkillCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionIpUltimateSkillCnt = (TaskCondition_IpUltimateSkillCnt)(taskCondition_IpUltimateSkillCnt);
						break;
					case 387:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CultivateResultLevel));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateResultLevel = (Cfg.Taskconf.TaskCondition_CultivateResultLevel)(taskCondition_CultivateResultLevel);
						break;
					case 79:
						num = ((num2 != (uint)(586)) ? 394 : 452);
						continue;
					case 187:
						if (num2 != (uint)890)
						{
							goto IL_517f;
						}
						num = 59;
						continue;
					case 386:
						((TaskCondition_VtuberChallengeBossCount)(taskCondition_VtuberChallengeBossCount)).MergeFrom((TaskCondition_VtuberChallengeBossCount)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeBossCount));
						goto IL_0e3d;
					case 422:
						num = ((num2 != (uint)450) ? 186 : 94);
						continue;
					case 249:
						num = ((num2 <= (uint)834) ? 326 : 100);
						continue;
					case 295:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_GloryMemoryGrade));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryGrade = (TaskCondition_GloryMemoryGrade)(taskCondition_GloryMemoryGrade);
						break;
					case 374:
						taskCondition_GloryMemoryMvpCnt = new TaskCondition_GloryMemoryMvpCnt();
						if (valueCase_ == (ValueOneofCase)57)
						{
							num = 268;
							continue;
						}
						goto IL_47b1;
					case 294:
						if (num2 == (uint)(706))
						{
							num = 480;
							continue;
						}
						goto IL_517f;
					case 207:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_ActBlessLike));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionActBlessLike = (TaskCondition_ActBlessLike)(taskCondition_ActBlessLike);
						break;
					case 445:
						num = ((num2 <= (uint)162) ? 166 : 173);
						continue;
					case 111:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_GetStoryInquiryTarget));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetStoryInquiryTarget = (Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(taskCondition_GetStoryInquiryTarget);
						break;
					case 313:
						((TaskCondition_StatusCharacterPressure)(taskCondition_StatusCharacterPressure)).MergeFrom((TaskCondition_StatusCharacterPressure)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStatusCharacterPressure));
						goto IL_4fa4;
					case 463:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleOneHitDamageCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOneHitDamageCnt = (Cfg.Taskconf.TaskCondition_BattleOneHitDamageCnt)(taskCondition_BattleOneHitDamageCnt);
						break;
					case 165:
						taskCondition_UpgradeAssistCardLevel = new TaskCondition_UpgradeAssistCardLevel();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							num = 236;
							continue;
						}
						goto IL_39f7;
					case 244:
						num = ((num2 > (uint)(298)) ? 22 : 327);
						continue;
					case 468:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleHealthAmount));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleHealthAmount = (Cfg.Taskconf.TaskCondition_BattleHealthAmount)(taskCondition_BattleHealthAmount);
						break;
					case 279:
						taskCondition_SendStreamerLetter = new TaskCondition_SendStreamerLetter();
						if (valueCase_ == (ValueOneofCase)(77))
						{
							num = 102;
							continue;
						}
						goto IL_3a81;
					case 216:
						num = ((num2 <= (uint)(426)) ? 490 : 451);
						continue;
					case 131:
						if (num2 != (uint)(274))
						{
							goto IL_517f;
						}
						num = 339;
						continue;
					case 350:
						num = ((num2 == (uint)18) ? 96 : 405);
						continue;
					case 465:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_StartCultivateScript));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionStartCultivateScript = (Cfg.Taskconf.TaskCondition_StartCultivateScript)(taskCondition_StartCultivateScript);
						break;
					case 92:
						((TaskCondition_VtuberChallengePassAllVtuber)(taskCondition_VtuberChallengePassAllVtuber)).MergeFrom((TaskCondition_VtuberChallengePassAllVtuber)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengePassAllVtuber));
						goto IL_5454;
					case 97:
						taskCondition_DefeatStreamer = new TaskCondition_DefeatStreamer();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-239410172), (-239410129)))
						{
							num = 19;
							continue;
						}
						goto IL_3b29;
					case 273:
						taskCondition_GloryMemoryBattleTotalWinCnt = new TaskCondition_GloryMemoryBattleTotalWinCnt();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-913963586), (-913963637)))
						{
							num = 444;
							continue;
						}
						goto IL_3d1b;
					case 122:
						num = ((num2 != (uint)ExprUtility.Multiply((-687880931), (-1699363374))) ? 112 : 253);
						continue;
					case 50:
						taskCondition_CultivateLoseRecoverCnt = new TaskCondition_CultivateLoseRecoverCnt();
						if (valueCase_ == (ValueOneofCase)(19))
						{
							num = 3;
							continue;
						}
						goto IL_2caa;
					case 110:
						taskCondition_CoachPassNum = new TaskCondition_CoachPassNum();
						if (valueCase_ == (ValueOneofCase)87)
						{
							num = 5;
							continue;
						}
						goto IL_0bba;
					case 23:
						taskCondition_BattleSummonSurvivalCnt = new TaskCondition_BattleSummonSurvivalCnt();
						if (valueCase_ == (ValueOneofCase)(39))
						{
							num = 90;
							continue;
						}
						goto IL_4ab3;
					case 269:
						num = ((num2 <= (uint)(634)) ? 224 : 355);
						continue;
					case 57:
						if (num2 == (uint)(746))
						{
							num = 284;
							continue;
						}
						goto IL_517f;
					case 224:
						num = ((num2 == (uint)618) ? 279 : 411);
						continue;
					case 356:
						((TaskCondition_BombPressure)(taskCondition_BombPressure)).MergeFrom((TaskCondition_BombPressure)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBombPressure));
						goto IL_4edb;
					case 317:
						((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(taskCondition_ClientActionPlayStory)).MergeFrom((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionPlayStory));
						goto IL_3042;
					case 22:
						num = ((num2 > (uint)314) ? 261 : 198);
						continue;
					case 39:
						num = ((num2 == (uint)ExprUtility.Multiply((-1880000955), (1940949930))) ? 228 : 47);
						continue;
					case 157:
						num = ((num2 == (uint)266) ? 12 : 131);
						continue;
					case 65:
						taskCondition_VtuberChallengeWinCount = new TaskCondition_VtuberChallengeWinCount();
						if (valueCase_ == (ValueOneofCase)103)
						{
							num = 449;
							continue;
						}
						goto IL_0815;
					case 73:
						num = ((num2 <= (uint)330) ? 383 : 368);
						continue;
					case 103:
						((Cfg.Taskconf.TaskCondition_TotalPvpArenaWinCnt)(taskCondition_TotalPvpArenaWinCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_TotalPvpArenaWinCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionTotalPvpArenaWinCnt));
						goto IL_410a;
					case 91:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CardLevel));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCardLevel = (TaskCondition_CardLevel)(taskCondition_CardLevel);
						break;
					case 353:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 261:
						num = ((num2 != (uint)(322)) ? 337 : 328);
						continue;
					case 222:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_GloryMemoryBattleContinueWinCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryBattleContinueWinCnt = (Cfg.Taskconf.TaskCondition_GloryMemoryBattleContinueWinCnt)(taskCondition_GloryMemoryBattleContinueWinCnt);
						break;
					case 416:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CellBoxUnlockGrid));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCellBoxUnlockGrid = (TaskCondition_CellBoxUnlockGrid)(taskCondition_CellBoxUnlockGrid);
						break;
					case 419:
						num = ((num2 <= (uint)666) ? 277 : 425);
						continue;
					case 327:
						num = ((num2 == (uint)282) ? 282 : 270);
						continue;
					case 434:
						taskCondition_BattleHealthAmount = new TaskCondition_BattleHealthAmount();
						if (valueCase_ == (ValueOneofCase)36)
						{
							num = 348;
							continue;
						}
						goto IL_24b0;
					case 346:
						num = ((num2 != (uint)ExprUtility.Multiply((-340388363), (873834522))) ? 57 : 75);
						continue;
					case 84:
						num = ((num2 != (uint)(338)) ? 136 : 121);
						continue;
					case 456:
						num = ((num2 == (uint)(154)) ? 50 : 247);
						continue;
					case 423:
						((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(taskCondition_BattleOnFieldCharacterCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleOnFieldCharacterCnt));
						goto IL_41e9;
					case 488:
						taskCondition_StatusCharacterPressure = new TaskCondition_StatusCharacterPressure();
						if (valueCase_ == (ValueOneofCase)(70))
						{
							num = 313;
							continue;
						}
						goto IL_4fa4;
					case 5:
						((TaskCondition_CoachPassNum)(taskCondition_CoachPassNum)).MergeFrom((TaskCondition_CoachPassNum)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCoachPassNum));
						goto IL_0bba;
					case 411:
						num = ((num2 == (uint)626) ? 142 : 406);
						continue;
					case 78:
						num = ((num2 != (uint)ExprUtility.Add((-890109571), (890109613))) ? 11 : 466);
						continue;
					case 369:
						num = ((num2 <= (uint)90) ? 255 : 194);
						continue;
					case 460:
						num = ((num2 > (uint)354) ? 305 : 84);
						continue;
					case 336:
						((TaskCondition_UsedIPIDFinshScript)(taskCondition_UsedIPIDFinshScript)).MergeFrom((TaskCondition_UsedIPIDFinshScript)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionUsedIPIDFinshScript));
						goto IL_2855;
					case 189:
						taskCondition_VtuberStar = new TaskCondition_VtuberStar();
						if (valueCase_ == (ValueOneofCase)(86))
						{
							num = 347;
							continue;
						}
						goto IL_16d8;
					case 175:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_BattleRebornCharacterCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleRebornCharacterCnt = (Cfg.Taskconf.TaskCondition_BattleRebornCharacterCnt)(taskCondition_BattleRebornCharacterCnt);
						break;
					case 293:
						taskCondition_CultivateCardCollect = new TaskCondition_CultivateCardCollect();
						if (valueCase_ == (ValueOneofCase)13)
						{
							num = 30;
							continue;
						}
						goto IL_164f;
					case 430:
						taskCondition_VtuberChallengeBossCount = new TaskCondition_VtuberChallengeBossCount();
						if (valueCase_ == (ValueOneofCase)109)
						{
							num = 386;
							continue;
						}
						goto IL_0e3d;
					case 348:
						((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(taskCondition_BattleHealthAmount)).MergeFrom((Cfg.Taskconf.TaskCondition_BattleHealthAmount)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionBattleHealthAmount));
						goto IL_24b0;
					case 426:
						num = ((num2 > (uint)(762)) ? 351 : 283);
						continue;
					case 436:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_FinishScriptResultIDs));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionFinishScriptResultIDs = (Cfg.Taskconf.TaskCondition_FinishScriptResultIDs)(taskCondition_FinishScriptResultIDs);
						break;
					case 247:
						if (num2 == (uint)162)
						{
							num = 72;
							continue;
						}
						goto IL_517f;
					case 232:
						num = ((num2 == (uint)866) ? 461 : 310);
						continue;
					case 237:
						taskCondition_CompleteBattle = new TaskCondition_CompleteBattle();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((1442610990), (-1442610921)))
						{
							num = 193;
							continue;
						}
						goto IL_4533;
					case 259:
						taskCondition_VtuberChallengeCount = new TaskCondition_VtuberChallengeCount();
						if (valueCase_ == (ValueOneofCase)102)
						{
							num = 83;
							continue;
						}
						goto IL_405b;
					case 46:
						num = ((num2 != (uint)(378)) ? 188 : 209);
						continue;
					case 407:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CultivateBuyCardCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateBuyCardCnt = (Cfg.Taskconf.TaskCondition_CultivateBuyCardCnt)(taskCondition_CultivateBuyCardCnt);
						break;
					case 184:
						num = ((num2 > (uint)202) ? 39 : 9);
						continue;
					case 168:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_DungeonResultCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionDungeonResultCnt = (Cfg.Taskconf.TaskCondition_DungeonResultCnt)(taskCondition_DungeonResultCnt);
						break;
					case 239:
						taskCondition_CultivateTwoCharacterRelationLevel = new TaskCondition_CultivateTwoCharacterRelationLevel();
						if (valueCase_ == (ValueOneofCase)(0x23965891 ^ 597055631))
						{
							num = 226;
							continue;
						}
						goto IL_15c1;
					case 474:
						((TaskCondition_VtuberChallengeFinalBoss)(taskCondition_VtuberChallengeFinalBoss)).MergeFrom((TaskCondition_VtuberChallengeFinalBoss)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeFinalBoss));
						goto IL_1ac2;
					case 312:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_None));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionNone = (Cfg.Taskconf.TaskCondition_None)(taskCondition_None);
						break;
					case 405:
						if (num2 == (uint)(26))
						{
							num = 262;
							continue;
						}
						goto IL_517f;
					case 109:
						((TaskCondition_SettleScript)(taskCondition_SettleScript)).MergeFrom((TaskCondition_SettleScript)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionSettleScript));
						goto IL_1d57;
					case 325:
						num = ((num2 != (uint)(178)) ? 306 : 404);
						continue;
					case 305:
						num = ((num2 > (uint)370) ? 46 : 385);
						continue;
					case 36:
						if (num2 == (uint)106)
						{
							num = 293;
							continue;
						}
						goto IL_517f;
					case 154:
						num = ((num2 != (uint)(682)) ? 162 : 183);
						continue;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_VtuberChallengeCount));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeCount = (TaskCondition_VtuberChallengeCount)(taskCondition_VtuberChallengeCount);
						break;
					case 95:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_CultivateLoseRecoverCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateLoseRecoverCnt = (Cfg.Taskconf.TaskCondition_CultivateLoseRecoverCnt)(taskCondition_CultivateLoseRecoverCnt);
						break;
					case 62:
						if (num2 == (uint)314)
						{
							num = 23;
							continue;
						}
						goto IL_517f;
					default:
						num = ((num2 > (uint)(442)) ? 419 : 399);
						continue;
					case 119:
						num = ((num2 != (uint)(10)) ? 350 : 132);
						continue;
					case 364:
						taskCondition_CultivateFirstOverPressure = new TaskCondition_CultivateFirstOverPressure();
						if (valueCase_ == (ValueOneofCase)(0x663CB294 ^ 1715253903))
						{
							num = 199;
							continue;
						}
						goto IL_3143;
					case 481:
						taskCondition_CardLevel = new TaskCondition_CardLevel();
						if (valueCase_ == (ValueOneofCase)(91))
						{
							num = 89;
							continue;
						}
						goto IL_2f80;
					case 185:
						num = ((num2 != (uint)250) ? 149 : 290);
						continue;
					case 76:
						num = ((num2 > (uint)(818)) ? 487 : 138);
						continue;
					case 425:
						num = ((num2 <= (uint)778) ? 395 : 249);
						continue;
					case 338:
						((TaskCondition_VtuberChallengeGlobalPassCnt)(taskCondition_VtuberChallengeGlobalPassCnt)).MergeFrom((TaskCondition_VtuberChallengeGlobalPassCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeGlobalPassCnt));
						goto IL_0cca;
					case 424:
						((TaskCondition_IpUltimateSkillCnt)(taskCondition_IpUltimateSkillCnt)).MergeFrom((TaskCondition_IpUltimateSkillCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionIpUltimateSkillCnt));
						goto IL_39db;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_ClientActionFunctionUnlockPresent));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionClientActionFunctionUnlockPresent = (TaskCondition_ClientActionFunctionUnlockPresent)(taskCondition_ClientActionFunctionUnlockPresent);
						break;
					case 161:
						((TaskCondition_CompletePvpArenaTimes)(taskCondition_CompletePvpArenaTimes)).MergeFrom((TaskCondition_CompletePvpArenaTimes)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCompletePvpArenaTimes));
						goto IL_305a;
					case 373:
						((TaskCondition_CultivateResultLevelRecord)(taskCondition_CultivateResultLevelRecord)).MergeFrom((TaskCondition_CultivateResultLevelRecord)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivateResultLevelRecord));
						goto IL_1bd5;
					case 400:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_GetVtuberCaptainMemoryCardCnt));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGetVtuberCaptainMemoryCardCnt = (Cfg.Taskconf.TaskCondition_GetVtuberCaptainMemoryCardCnt)(taskCondition_GetVtuberCaptainMemoryCardCnt);
						break;
					case 357:
						num = ((num2 != (uint)ExprUtility.Xor((399458781), (399458647))) ? 32 : 130);
						continue;
					case 15:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_GloryMemoryTower));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionGloryMemoryTower = (Cfg.Taskconf.TaskCondition_GloryMemoryTower)(taskCondition_GloryMemoryTower);
						break;
					case 137:
						num = ((num2 == (uint)(122)) ? 218 : 378);
						continue;
					case 172:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(taskCondition_VtuberChallengeAllSumDamage));
						((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionVtuberChallengeAllSumDamage = (TaskCondition_VtuberChallengeAllSumDamage)(taskCondition_VtuberChallengeAllSumDamage);
						break;
					case 229:
						((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(taskCondition_CultivatePointCnt)).MergeFrom((Cfg.Taskconf.TaskCondition_CultivatePointCnt)(((Cfg.Taskconf.TaskConditionBase)(this)).TaskConditionCultivatePointCnt));
						goto IL_3849;
					case 59:
						taskCondition_CultivateResultLevelRecord = new TaskCondition_CultivateResultLevelRecord();
						if (valueCase_ == (ValueOneofCase)111)
						{
							num = 373;
							continue;
						}
						goto IL_1bd5;
					case 478:
						taskCondition_BattleSubKeyACC = new TaskCondition_BattleSubKeyACC();
						if (valueCase_ == (ValueOneofCase)(95))
						{
							num = 472;
							continue;
						}
						goto IL_4d50;
					case 202:
						num = ((num2 > (uint)ExprUtility.Multiply((204414885), (71198922))) ? 361 : 484);
						continue;
					case 132:
						taskCondition_None = new TaskCondition_None();
						if (valueCase_ == (ValueOneofCase)(1))
						{
							num = 51;
							continue;
						}
						goto IL_297f;
					case 361:
						num = ((num2 <= (uint)(0x21E7AF9D ^ 568831959)) ? 257 : 369);
						continue;
					case 337:
						{
							if (num2 == (uint)330)
							{
								num = 491;
								continue;
							}
							goto IL_517f;
						}
						IL_0d3a:
						num = 431;
						continue;
						IL_305a:
						num = 412;
						continue;
						IL_1bd5:
						num = 467;
						continue;
						IL_32b0:
						num = 60;
						continue;
						IL_5454:
						num = 147;
						continue;
						IL_1e7d:
						num = 354;
						continue;
						IL_2073:
						num = 437;
						continue;
						IL_40d3:
						num = 175;
						continue;
						IL_3e51:
						num = 375;
						continue;
						IL_5173:
						num = 295;
						continue;
						IL_5471:
						num = 465;
						continue;
						IL_3206:
						num = 140;
						continue;
						IL_5276:
						num = 302;
						continue;
						IL_4a69:
						num = 322;
						continue;
						IL_1fb9:
						num = 207;
						continue;
						IL_36c9:
						num = 332;
						continue;
						IL_3042:
						num = 469;
						continue;
						IL_282d:
						num = 303;
						continue;
						IL_2546:
						num = 453;
						continue;
						IL_24b0:
						num = 468;
						continue;
						IL_3ea7:
						num = 15;
						continue;
						IL_4b92:
						num = 111;
						continue;
						IL_0bba:
						num = 238;
						continue;
						IL_4fee:
						num = 124;
						continue;
						IL_16a8:
						num = 86;
						continue;
						IL_2d44:
						num = 436;
						continue;
						IL_298b:
						num = 163;
						continue;
						IL_4a29:
						num = 168;
						continue;
						IL_4fa4:
						num = 272;
						continue;
						IL_3f56:
						num = 7;
						continue;
						IL_2616:
						num = 70;
						continue;
						IL_2930:
						num = 246;
						continue;
						IL_117e:
						num = 443;
						continue;
						IL_0e3d:
						num = 352;
						continue;
						IL_35bd:
						num = 16;
						continue;
						IL_5167:
						num = 409;
						continue;
						IL_131e:
						num = 402;
						continue;
						IL_1d63:
						num = 220;
						continue;
						IL_2c1c:
						num = 400;
						continue;
						IL_2855:
						num = 245;
						continue;
						IL_3b29:
						num = 68;
						continue;
						IL_1b5c:
						num = 101;
						continue;
						IL_18ff:
						num = 407;
						continue;
						IL_16d8:
						num = 300;
						continue;
						IL_1116:
						num = 366;
						continue;
						IL_3861:
						num = 99;
						continue;
						IL_0815:
						num = 135;
						continue;
						IL_3a81:
						num = 28;
						continue;
						IL_3072:
						num = 440;
						continue;
						IL_3370:
						num = 203;
						continue;
						IL_39db:
						num = 418;
						continue;
						IL_3c5b:
						num = 462;
						continue;
						IL_5121:
						num = 88;
						continue;
						IL_517f:
						num = 353;
						continue;
						IL_405b:
						num = 1;
						continue;
						IL_39f7:
						num = 64;
						continue;
						IL_2f34:
						num = 359;
						continue;
						IL_23bf:
						num = 320;
						continue;
						IL_410a:
						num = 454;
						continue;
						IL_3eb3:
						num = 264;
						continue;
						IL_3d9c:
						num = 113;
						continue;
						IL_3d27:
						num = 297;
						continue;
						IL_3672:
						num = 44;
						continue;
						IL_3d1b:
						num = 301;
						continue;
						IL_1d57:
						num = 475;
						continue;
						IL_5323:
						num = 333;
						continue;
						IL_4089:
						num = 27;
						continue;
						IL_16cc:
						num = 420;
						continue;
						IL_2f80:
						num = 91;
						continue;
						IL_2ee8:
						num = 435;
						continue;
						IL_3b35:
						num = 387;
						continue;
						IL_360d:
						num = 416;
						continue;
						IL_23cb:
						num = 106;
						continue;
						IL_50a8:
						num = 477;
						continue;
						IL_2794:
						num = 82;
						continue;
						IL_0c87:
						num = 389;
						continue;
						IL_1897:
						num = 392;
						continue;
						IL_41e9:
						num = 108;
						continue;
						IL_4533:
						num = 457;
						continue;
						IL_17d7:
						num = 200;
						continue;
						IL_1ac2:
						num = 252;
						continue;
						IL_164f:
						num = 49;
						continue;
						IL_1291:
						num = 331;
						continue;
						IL_386d:
						num = 214;
						continue;
						IL_0cca:
						num = 67;
						continue;
						IL_15c1:
						num = 266;
						continue;
						IL_1dde:
						num = 439;
						continue;
						IL_47b1:
						num = 285;
						continue;
						IL_1196:
						num = 156;
						continue;
						IL_0a46:
						num = 363;
						continue;
						IL_4ab3:
						num = 341;
						continue;
						IL_4999:
						num = 215;
						continue;
						IL_4d50:
						num = 178;
						continue;
						IL_4edb:
						num = 114;
						continue;
						IL_13ca:
						num = 42;
						continue;
						IL_0b29:
						num = 222;
						continue;
						IL_3785:
						num = 288;
						continue;
						IL_2caa:
						num = 95;
						continue;
						IL_4527:
						num = 463;
						continue;
						IL_2d61:
						num = 195;
						continue;
						IL_4bf7:
						num = 381;
						continue;
						IL_11dc:
						num = 74;
						continue;
						IL_25a2:
						num = 428;
						continue;
						IL_2446:
						num = 134;
						continue;
						IL_3143:
						num = 260;
						continue;
						IL_3da8:
						num = 172;
						continue;
						IL_3849:
						num = 37;
						continue;
						IL_297f:
						num = 312;
						continue;
						IL_2201:
						num = 384;
						continue;
						IL_4988:
						num = 391;
						continue;
						IL_1e31:
						num = 349;
						continue;
						IL_1ef8:
						num = 254;
						continue;
					}
					break;
				}
			}
		}
	}
}
