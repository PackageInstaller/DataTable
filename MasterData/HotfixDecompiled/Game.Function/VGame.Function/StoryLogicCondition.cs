namespace VGame.Function
{
	public static class StoryLogicCondition
	{
		public static bool Evaluate(StoryComponent comp, ConditionBase condition)
		{
			int num = ((condition == null) ? 43 : 2);
			ConditionGlobalValue conditionGlobalValue = default;
			ConditionRegion conditionRegion = default;
			ConditionCharacterRelationByIpId conditionCharacterRelationByIpId = default;
			ConditionBattleAppear conditionBattleAppear = default;
			ConditionScheduleId conditionScheduleId = default;
			ConditionLogicFirstIpId conditionLogicFirstIpId = default;
			ConditionBattleResult conditionBattleResult = default;
			ConditionAccountGender conditionAccountGender = default;
			ConditionWeather conditionWeather = default;
			ConditionCharacterForm conditionCharacterForm = default;
			ConditionCharacterShowPos conditionCharacterShowPos = default;
			ConditionCharacterArrange conditionCharacterArrange = default;
			ConditionScriptResult conditionScriptResult = default;
			ConditionDateCharacter conditionDateCharacter = default;
			ConditionCharacterScheduleNum conditionCharacterScheduleNum = default;
			ConditionCharacterHealth conditionCharacterHealth = default;
			ConditionCharacterPressureByShowOrder conditionCharacterPressureByShowOrder = default;
			ConditionMustInScheduleList conditionMustInScheduleList = default;
			ConditionCultivateDifficulty conditionCultivateDifficulty = default;
			ConditionTeamIpidNum conditionTeamIpidNum = default;
			ConditionCharacterPressureByIpId conditionCharacterPressureByIpId = default;
			ConditionCharacterRelationByShowOrder conditionCharacterRelationByShowOrder = default;
			ConditionRelationBestCharacter conditionRelationBestCharacter = default;
			ConditionCharacterStatus conditionCharacterStatus = default;
			while (true)
			{
				switch (num)
				{
				case 42:
					return StoryLogicCondition.EvaluateGlobalValue((StoryComponent)(comp), (ConditionGlobalValue)(conditionGlobalValue));
				case 50:
					num = ((condition is ConditionFailed) ? 36 : 13);
					break;
				case 41:
					return (byte)(1) != 0;
				case 30:
					conditionRegion = condition as ConditionRegion;
					num = ((conditionRegion == null) ? 22 : 40);
					break;
				case 5:
					conditionCharacterRelationByIpId = condition as ConditionCharacterRelationByIpId;
					num = ((conditionCharacterRelationByIpId == null) ? 23 : 47);
					break;
				case 46:
					return StoryLogicCondition.EvaluateBattleAppear((StoryComponent)(comp), (ConditionBattleAppear)(conditionBattleAppear));
				case 0:
					return StoryLogicCondition.EvaluateScheduleId((StoryComponent)(comp), (ConditionScheduleId)(conditionScheduleId));
				case 16:
					conditionLogicFirstIpId = condition as ConditionLogicFirstIpId;
					num = ((conditionLogicFirstIpId == null) ? 49 : 25);
					break;
				case 27:
					return StoryLogicCondition.EvaluateBattleResult((StoryComponent)(comp), (ConditionBattleResult)(conditionBattleResult));
				case 39:
					conditionAccountGender = condition as ConditionAccountGender;
					num = ((conditionAccountGender == null) ? 48 : 18);
					break;
				case 12:
					return StoryLogicCondition.EvaluateWeather((StoryComponent)(comp), (ConditionWeather)(conditionWeather));
				case 11:
					conditionCharacterForm = condition as ConditionCharacterForm;
					num = ((conditionCharacterForm == null) ? 16 : 15);
					break;
				case 21:
					conditionCharacterShowPos = condition as ConditionCharacterShowPos;
					num = ((conditionCharacterShowPos == null) ? 11 : 26);
					break;
				case 37:
					conditionCharacterArrange = condition as ConditionCharacterArrange;
					num = ((conditionCharacterArrange != null) ? 51 : 20);
					break;
				case 14:
					return StoryLogicCondition.EvaluateScriptResult((StoryComponent)(comp), (ConditionScriptResult)(conditionScriptResult));
				case 6:
					conditionScriptResult = condition as ConditionScriptResult;
					num = ((conditionScriptResult == null) ? 35 : 14);
					break;
				case 49:
					conditionDateCharacter = condition as ConditionDateCharacter;
					num = ((conditionDateCharacter == null) ? 9 : 52);
					break;
				case 18:
					return StoryLogicCondition.EvaluateAccountGender((StoryComponent)(comp), (ConditionAccountGender)(conditionAccountGender));
				case 33:
					return StoryLogicCondition.EvaluateCharacterScheduleNum((StoryComponent)(comp), (ConditionCharacterScheduleNum)(conditionCharacterScheduleNum));
				case 1:
					conditionCharacterHealth = condition as ConditionCharacterHealth;
					num = ((conditionCharacterHealth != null) ? 24 : 28);
					break;
				case 47:
					return StoryLogicCondition.EvaluateCharacterRelationByIpId((StoryComponent)(comp), (ConditionCharacterRelationByIpId)(conditionCharacterRelationByIpId));
				case 53:
					conditionCharacterPressureByShowOrder = condition as ConditionCharacterPressureByShowOrder;
					num = ((conditionCharacterPressureByShowOrder != null) ? 7 : 5);
					break;
				case 34:
					conditionMustInScheduleList = condition as ConditionMustInScheduleList;
					num = ((conditionMustInScheduleList != null) ? 44 : 10);
					break;
				default:
					return (byte)(1) != 0;
				case 44:
					return StoryLogicCondition.EvaluateMustInScheduleList((StoryComponent)(comp), (ConditionMustInScheduleList)(conditionMustInScheduleList));
				case 48:
					conditionCultivateDifficulty = condition as ConditionCultivateDifficulty;
					num = ((conditionCultivateDifficulty != null) ? 31 : 30);
					break;
				case 17:
					return StoryLogicCondition.EvaluateTeamIpidNum((StoryComponent)(comp), (ConditionTeamIpidNum)(conditionTeamIpidNum));
				case 35:
					conditionScheduleId = condition as ConditionScheduleId;
					num = ((conditionScheduleId != null) ? 0 : 34);
					break;
				case 19:
					return StoryLogicCondition.EvaluateCharacterPressureByIpId((StoryComponent)(comp), (ConditionCharacterPressureByIpId)(conditionCharacterPressureByIpId));
				case 24:
					return StoryLogicCondition.EvaluateCharacterHealth((StoryComponent)(comp), (ConditionCharacterHealth)(conditionCharacterHealth));
				case 23:
					conditionCharacterRelationByShowOrder = condition as ConditionCharacterRelationByShowOrder;
					num = ((conditionCharacterRelationByShowOrder == null) ? 3 : 32);
					break;
				case 22:
					conditionRelationBestCharacter = condition as ConditionRelationBestCharacter;
					num = ((conditionRelationBestCharacter == null) ? 29 : 38);
					break;
				case 7:
					return StoryLogicCondition.EvaluateCharacterPressureByShowOrder((StoryComponent)(comp), (ConditionCharacterPressureByShowOrder)(conditionCharacterPressureByShowOrder));
				case 28:
					conditionCharacterScheduleNum = condition as ConditionCharacterScheduleNum;
					num = ((conditionCharacterScheduleNum != null) ? 33 : 37);
					break;
				case 8:
					return StoryLogicCondition.EvaluateCharacterStatus((StoryComponent)(comp), (ConditionCharacterStatus)(conditionCharacterStatus));
				case 51:
					return StoryLogicCondition.EvaluateCharacterArrange((StoryComponent)(comp), (ConditionCharacterArrange)(conditionCharacterArrange));
				case 38:
					return StoryLogicCondition.EvaluateRelationBestCharacter((StoryComponent)(comp), (ConditionRelationBestCharacter)(conditionRelationBestCharacter));
				case 9:
					conditionCharacterPressureByIpId = condition as ConditionCharacterPressureByIpId;
					num = ((conditionCharacterPressureByIpId != null) ? 19 : 53);
					break;
				case 40:
					return StoryLogicCondition.EvaluateRegion((StoryComponent)(comp), (ConditionRegion)(conditionRegion));
				case 31:
					return StoryLogicCondition.EvaluateCultivateDifficulty((StoryComponent)(comp), (ConditionCultivateDifficulty)(conditionCultivateDifficulty));
				case 10:
					conditionTeamIpidNum = condition as ConditionTeamIpidNum;
					num = ((conditionTeamIpidNum == null) ? 21 : 17);
					break;
				case 3:
					conditionCharacterStatus = condition as ConditionCharacterStatus;
					num = ((conditionCharacterStatus != null) ? 8 : 1);
					break;
				case 36:
					return (byte)(0) != 0;
				case 52:
					return StoryLogicCondition.EvaluateDateCharacter((StoryComponent)(comp), (ConditionDateCharacter)(conditionDateCharacter));
				case 20:
					conditionWeather = condition as ConditionWeather;
					num = ((conditionWeather != null) ? 12 : 39);
					break;
				case 2:
					num = ((condition is ConditionNone) ? 41 : 50);
					break;
				case 13:
					conditionGlobalValue = condition as ConditionGlobalValue;
					num = ((conditionGlobalValue == null) ? 45 : 42);
					break;
				case 15:
					return StoryLogicCondition.EvaluateCharacterForm((StoryComponent)(comp), (ConditionCharacterForm)(conditionCharacterForm));
				case 26:
					return StoryLogicCondition.EvaluateCharacterShowPos((StoryComponent)(comp), (ConditionCharacterShowPos)(conditionCharacterShowPos));
				case 4:
					conditionBattleAppear = condition as ConditionBattleAppear;
					num = ((conditionBattleAppear != null) ? 46 : 6);
					break;
				case 45:
					conditionBattleResult = condition as ConditionBattleResult;
					num = ((conditionBattleResult != null) ? 27 : 4);
					break;
				case 32:
					return StoryLogicCondition.EvaluateCharacterRelationByShowOrder((StoryComponent)(comp), (ConditionCharacterRelationByShowOrder)(conditionCharacterRelationByShowOrder));
				case 25:
					return StoryLogicCondition.EvaluateLogicFirstIpId((StoryComponent)(comp), (ConditionLogicFirstIpId)(conditionLogicFirstIpId));
				case 29:
					Log.LogError((string)("[Story][Condition] 未处理的 ConditionBase 子类：{0}"), (string)(condition.GetType().Name));
					return (byte)(0) != 0;
				}
			}
		}

		private static bool EvaluateGlobalValue(StoryComponent comp, ConditionGlobalValue c)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return num2 > ((ConditionGlobalValue)(c)).ValueLimit;
				case 2:
					return (byte)(0) != 0;
				case 1:
					return num2 == ((ConditionGlobalValue)(c)).ValueLimit;
				case 4:
					return num2 < ((ConditionGlobalValue)(c)).ValueLimit;
				}
				num2 = ((StoryVariableComponent)(((Entity)(((Entity)(comp)).ClientScene())).GetComponent<StoryVariableComponent>())).GetVariableValue((GlobalStoryFieldType)((int)((ConditionGlobalValue)(c)).FieldName));
				num = ((ConditionGlobalValue)(c)).Compare switch
				{
					2 => 4, 
					1 => 0, 
					0 => 1, 
					_ => 2, 
				};
			}
		}

		private static bool EvaluateBattleResult(StoryComponent comp, ConditionBattleResult c)
		{
			int num = 4;
			EnumFightResult enumFightResult = default;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					enumFightResult = ((IStoryDataProvider)(storyDataProvider)).GetMatchResultInScheduleHistoryRange((((ConditionBattleResult)(c)).DungeonId), (-1), (-1));
					num = ((((ConditionBattleResult)(c)).Compare != 0) ? 0 : 3);
					break;
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider == null) ? 1 : 2);
					break;
				case 0:
					return enumFightResult == (EnumFightResult)((ConditionBattleResult)(c)).Compare;
				case 3:
					return (uint)enumFightResult > (uint)(0);
				}
			}
		}

		private static bool EvaluateBattleAppear(StoryComponent comp, ConditionBattleAppear c)
		{
			int num = 2;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!((IStoryDataProvider)(storyDataProvider)).GetMatchScheduleHasCharacterByDungeonID((((ConditionBattleAppear)(c)).DungeonId), (cfg.ip_character.IPCharacterEnum)((int)((ConditionBattleAppear)(c)).IpID))) ? 3 : 6);
					break;
				case 3:
					return ((ConditionBattleAppear)(c)).Compare == 2;
				case 4:
					return ((ConditionBattleAppear)(c)).Compare == 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = (((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((cfg.ip_character.IPCharacterEnum)((int)((ConditionBattleAppear)(c)).IpID)) ? 0 : 4);
					break;
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider == null) ? 1 : 5);
					break;
				case 6:
					return ((ConditionBattleAppear)(c)).Compare == (1);
				}
			}
		}

		private static bool EvaluateScriptResult(StoryComponent comp, ConditionScriptResult c)
		{
			int num = 2;
			CultivationComponent cultivationComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (uint)((CultivationComponent)(cultivationComponent)).GetCultivationScriptCompleteCount((((ConditionScriptResult)(c)).ScriptId)) > (uint)(0);
				case 1:
					return (uint)((CultivationComponent)(cultivationComponent)).GetCultivationScriptEndingAchieveCount((((ConditionScriptResult)(c)).ScriptId), (cfg.Cultivation.ScriptEndType)(((ConditionScriptResult)(c)).ScriptEndType - (1))) > (uint)(0);
				}
				cultivationComponent = ((Entity)(comp)).CultivationComp();
				num = ((((ConditionScriptResult)(c)).JudgeResultType != 0) ? 1 : 0);
			}
		}

		private static bool EvaluateScheduleId(StoryComponent comp, ConditionScheduleId c)
		{
			int num = 1;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 2:
					return ((IStoryDataProvider)(storyDataProvider)).IsScheduleInHistoryRange((((IStoryDataProvider)(storyDataProvider)).GetScheduleID()), (((ConditionScheduleId)(c)).MinScheduleId), (((ConditionScheduleId)(c)).MaxScheduleId));
				}
				storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
				num = ((storyDataProvider == null) ? 0 : 2);
			}
		}

		private static bool EvaluateMustInScheduleList(StoryComponent comp, ConditionMustInScheduleList c)
		{
			int num = 5;
			bool flag = default;
			int num3 = default;
			int item = default;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					flag = (byte)num3 != 0;
					if (!((ConditionMustInScheduleList)(c)).MustInList)
					{
						num = 1;
						continue;
					}
					return flag;
				case 6:
					item = ((IStoryDataProvider)(storyDataProvider)).GetScheduleID();
					num = ((((ConditionMustInScheduleList)(c)).ScheduleIdList != null) ? 0 : 4);
					continue;
				case 1:
					return (flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return (byte)(0) != 0;
				case 4:
					num2 = 0;
					break;
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider == null) ? 2 : 6);
					continue;
				case 0:
					num2 = (((ConditionMustInScheduleList)(c)).ScheduleIdList.Contains(item) ? 1 : 0);
					break;
				}
				num3 = num2;
				num = 3;
			}
		}

		private static bool EvaluateTeamIpidNum(StoryComponent comp, ConditionTeamIpidNum c)
		{
			int num = 0;
			IStoryDataProvider storyDataProvider = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider == null) ? 2 : 3);
					break;
				case 4:
					return ((num2 > ((ConditionTeamIpidNum)(c)).MaxValue) ? 1 : 0) == 0;
				case 3:
					num2 = ((IStoryDataProvider)(storyDataProvider)).GetCharacterCount((Func<CultivationCharacterData, bool>)(null));
					num = ((num2 >= ((ConditionTeamIpidNum)(c)).MinValue) ? 4 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		private static bool EvaluateCharacterShowPos(StoryComponent comp, ConditionCharacterShowPos c)
		{
			int num = 2;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((cfg.ip_character.IPCharacterEnum)((int)((ConditionCharacterShowPos)(c)).IpID))) ? 4 : 0);
					break;
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider == null) ? 3 : 1);
					break;
				case 3:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 0:
					return ((IStoryDataProvider)(storyDataProvider)).GetCharacterPositionByIP((cfg.ip_character.IPCharacterEnum)((int)((ConditionCharacterShowPos)(c)).IpID)) == ((ConditionCharacterShowPos)(c)).ShowOrder;
				}
			}
		}

		private static bool EvaluateCharacterForm(StoryComponent comp, ConditionCharacterForm c)
		{
			int num = 8;
			IStoryDataProvider storyDataProvider = default;
			Position position = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				cfg.Cultivation.EFormInTeam eFormInTeam2;
				cfg.ip_character.IPCharacterEnum iPCharacterEnum;
				switch (num)
				{
				case 7:
					eFormInTeam2 = ((IStoryDataProvider)(storyDataProvider)).GetCharacterTeamStateByPosition(((int)position));
					goto IL_0171;
				case 6:
					iPCharacterEnum = ((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition(((int)position));
					goto IL_0163;
				case 4:
					eFormInTeam2 = ((IStoryDataProvider)(storyDataProvider)).GetCharacterTeamStateByIP((cfg.ip_character.IPCharacterEnum)((int)((ConditionCharacterForm)(c)).IpID));
					goto IL_0171;
				case 5:
					return (byte)(0) != 0;
				case 9:
					return ((ConditionCharacterForm)(c)).State == -1;
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider == null) ? 5 : 1);
					break;
				case 10:
					num = ((position != (Position)ExprUtility.Add((2018297415), (-2018297411))) ? 7 : 4);
					break;
				case 0:
				{
					cfg.ip_character.IPCharacterEnum iPCharacterEnum2 = (cfg.ip_character.IPCharacterEnum)num3;
					num = ((!((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum2))) ? 9 : 10);
					break;
				}
				case 1:
					position = ((ConditionCharacterForm)(c)).ShowPos;
					num = ((position == (Position)(4)) ? 3 : 6);
					break;
				case 3:
					iPCharacterEnum = ((ConditionCharacterForm)(c)).IpID;
					goto IL_0163;
				case 2:
					{
						cfg.Cultivation.EFormInTeam eFormInTeam = (cfg.Cultivation.EFormInTeam)num2;
						return ((ConditionCharacterForm)(c)).State == (int)eFormInTeam;
					}
					IL_0171:
					num2 = (int)eFormInTeam2;
					num = 2;
					break;
					IL_0163:
					num3 = (int)iPCharacterEnum;
					num = 0;
					break;
				}
			}
		}

		private static bool EvaluateLogicFirstIpId(StoryComponent comp, ConditionLogicFirstIpId c)
		{
			int num = 1;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider != null) ? 4 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				case 4:
					num = ((!((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((cfg.ip_character.IPCharacterEnum)((int)((ConditionLogicFirstIpId)(c)).IpID))) ? 2 : 0);
					break;
				case 0:
					return ((IStoryDataProvider)(storyDataProvider)).GetStageStoryFirstCharacterIsCurIp((((ConditionLogicFirstIpId)(c)).LogicID), (cfg.ip_character.IPCharacterEnum)((int)((ConditionLogicFirstIpId)(c)).IpID));
				}
			}
		}

		private static bool EvaluateDateCharacter(StoryComponent comp, ConditionDateCharacter c)
		{
			int num = 0;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return ((IStoryDataProvider)(storyDataProvider)).GetDateCharacterIp() == ((ConditionDateCharacter)(c)).IpID;
				}
				storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
				num = ((storyDataProvider != null) ? 1 : 2);
			}
		}

		private static bool EvaluateCharacterPressureByIpId(StoryComponent comp, ConditionCharacterPressureByIpId c)
		{
			int num = 1;
			int num2 = default;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num2 = ((IStoryDataProvider)(storyDataProvider)).GetCharacterPressureByIP((cfg.ip_character.IPCharacterEnum)((int)((ConditionCharacterPressureByIpId)(c)).IpID));
					num = ((((ConditionCharacterPressureByIpId)(c)).MinValue > num2) ? 0 : 3);
					break;
				case 2:
					num = (((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((cfg.ip_character.IPCharacterEnum)((int)((ConditionCharacterPressureByIpId)(c)).IpID)) ? 6 : 5);
					break;
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider != null) ? 2 : 4);
					break;
				case 3:
					return ((num2 > ((ConditionCharacterPressureByIpId)(c)).MaxValue) ? 1 : 0) == 0;
				case 4:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		private static bool EvaluateCharacterPressureByShowOrder(StoryComponent comp, ConditionCharacterPressureByShowOrder c)
		{
			int num = 2;
			cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
			IStoryDataProvider storyDataProvider = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					iPCharacterEnum = ((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((((ConditionCharacterPressureByShowOrder)(c)).ShowOrder));
					num = (((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum)) ? 3 : 5);
					break;
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider == null) ? 6 : 1);
					break;
				case 0:
					return ((num2 > ((ConditionCharacterPressureByShowOrder)(c)).MaxValue) ? 1 : 0) == 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 3:
					num2 = ((IStoryDataProvider)(storyDataProvider)).GetCharacterPressureByIP((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
					num = ((((ConditionCharacterPressureByShowOrder)(c)).MinValue <= num2) ? 0 : 4);
					break;
				case 4:
					return (byte)(0) != 0;
				}
			}
		}

		private static bool EvaluateCharacterRelationByIpId(StoryComponent comp, ConditionCharacterRelationByIpId c)
		{
			int num = 0;
			IStoryDataProvider storyDataProvider = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((!((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((cfg.ip_character.IPCharacterEnum)((int)((ConditionCharacterRelationByIpId)(c)).TargetIpID))) ? 3 : 4);
					break;
				case 2:
					num = (((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((cfg.ip_character.IPCharacterEnum)((int)((ConditionCharacterRelationByIpId)(c)).IpID)) ? 5 : 9);
					break;
				case 9:
					return (byte)(0) != 0;
				case 8:
					num2 = ((IStoryDataProvider)(storyDataProvider)).GetRelationToPlayer((cfg.ip_character.IPCharacterEnum)((int)((ConditionCharacterRelationByIpId)(c)).IpID));
					num = ((((ConditionCharacterRelationByIpId)(c)).MinRelation <= num2) ? 7 : 10);
					break;
				case 1:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 7:
					return ((num2 > ((ConditionCharacterRelationByIpId)(c)).MaxRelation) ? 1 : 0) == 0;
				case 10:
					return (byte)(0) != 0;
				case 5:
					num = ((((ConditionCharacterRelationByIpId)(c)).TargetIpID == cfg.ip_character.IPCharacterEnum.None) ? 8 : 6);
					break;
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider == null) ? 1 : 2);
					break;
				case 4:
					return ((IStoryDataProvider)(storyDataProvider)).IsTargetCharacterRelationBetween((cfg.ip_character.IPCharacterEnum)((int)((ConditionCharacterRelationByIpId)(c)).IpID), (cfg.ip_character.IPCharacterEnum)((int)((ConditionCharacterRelationByIpId)(c)).TargetIpID), (((ConditionCharacterRelationByIpId)(c)).MinRelation), (((ConditionCharacterRelationByIpId)(c)).MaxRelation));
				}
			}
		}

		private static bool EvaluateCharacterRelationByShowOrder(StoryComponent comp, ConditionCharacterRelationByShowOrder c)
		{
			int num = 5;
			int num2 = default;
			cfg.ip_character.IPCharacterEnum iPCharacterEnum2 = default;
			IStoryDataProvider storyDataProvider = default;
			cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					return ((num2 > ((ConditionCharacterRelationByShowOrder)(c)).MaxRelation) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 4:
					iPCharacterEnum2 = ((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((((ConditionCharacterRelationByShowOrder)(c)).TargetShowOrder));
					num = (((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum2)) ? 7 : 9);
					break;
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider == null) ? 1 : 0);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(0) != 0;
				case 6:
					num2 = ((IStoryDataProvider)(storyDataProvider)).GetRelationToPlayer((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
					num = ((((ConditionCharacterRelationByShowOrder)(c)).MinRelation <= num2) ? 10 : 2);
					break;
				case 8:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 3:
					num = ((((ConditionCharacterRelationByShowOrder)(c)).TargetShowOrder == 0) ? 6 : 4);
					break;
				case 0:
					iPCharacterEnum = ((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((((ConditionCharacterRelationByShowOrder)(c)).ShowOrder));
					num = (((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum)) ? 3 : 8);
					break;
				case 7:
					return ((IStoryDataProvider)(storyDataProvider)).IsTargetCharacterRelationBetween((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum), (cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum2), (((ConditionCharacterRelationByShowOrder)(c)).MinRelation), (((ConditionCharacterRelationByShowOrder)(c)).MaxRelation));
				}
			}
		}

		private static bool EvaluateCharacterStatus(StoryComponent comp, ConditionCharacterStatus c)
		{
			int num = 1;
			cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
			int num2 = default;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				cfg.ip_character.IPCharacterEnum iPCharacterEnum2;
				switch (num)
				{
				case 7:
					num = ((((ConditionCharacterStatus)(c)).ShowOrder != 0) ? 3 : 4);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					iPCharacterEnum = (cfg.ip_character.IPCharacterEnum)num2;
					num = ((!((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum))) ? 5 : 6);
					break;
				case 4:
					iPCharacterEnum2 = ((ConditionCharacterStatus)(c)).IpID;
					goto IL_00ec;
				case 3:
					iPCharacterEnum2 = ((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((((ConditionCharacterStatus)(c)).ShowOrder));
					goto IL_00ec;
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider == null) ? 2 : 7);
					break;
				case 2:
					return (byte)(0) != 0;
				case 6:
					{
						return ((IStoryDataProvider)(storyDataProvider)).GetCharacterStatusByIP((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum)).Contains(((ConditionCharacterStatus)(c)).StatusID);
					}
					IL_00ec:
					num2 = (int)iPCharacterEnum2;
					num = 0;
					break;
				}
			}
		}

		private static bool EvaluateCharacterHealth(StoryComponent comp, ConditionCharacterHealth c)
		{
			int num = 0;
			IStoryDataProvider storyDataProvider = default;
			cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
			int num2 = default;
			while (true)
			{
				cfg.ip_character.IPCharacterEnum iPCharacterEnum2;
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 1:
					iPCharacterEnum2 = ((ConditionCharacterHealth)(c)).IpID;
					goto IL_00dd;
				case 4:
					num = ((((ConditionCharacterHealth)(c)).ShowOrder != 0) ? 3 : 1);
					break;
				case 3:
					iPCharacterEnum2 = ((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((((ConditionCharacterHealth)(c)).ShowOrder));
					goto IL_00dd;
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider != null) ? 4 : 6);
					break;
				case 5:
					iPCharacterEnum = (cfg.ip_character.IPCharacterEnum)num2;
					num = ((!((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum))) ? 2 : 7);
					break;
				case 2:
					return (byte)(0) != 0;
				case 7:
					{
						return ((IStoryDataProvider)(storyDataProvider)).IsCharacterHealedInHistoryRange((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum), (-1), (-1));
					}
					IL_00dd:
					num2 = (int)iPCharacterEnum2;
					num = 5;
					break;
				}
			}
		}

		private static bool EvaluateCharacterScheduleNum(StoryComponent comp, ConditionCharacterScheduleNum c)
		{
			int num = 4;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((cfg.ip_character.IPCharacterEnum)((int)((ConditionCharacterScheduleNum)(c)).IpIDSecond)))
					{
						goto IL_009d;
					}
					num = 3;
					break;
				case 0:
					return (byte)(0) != 0;
				case 2:
					if (((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((cfg.ip_character.IPCharacterEnum)((int)((ConditionCharacterScheduleNum)(c)).IpID)))
					{
						num = 1;
						break;
					}
					goto IL_009d;
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider != null) ? 2 : 5);
					break;
				case 5:
					return (byte)(0) != 0;
				case 3:
					{
						int num2 = ((IStoryDataProvider)(storyDataProvider)).GetCharacterScheduleCountInHistoryRange((cfg.ip_character.IPCharacterEnum)((int)((ConditionCharacterScheduleNum)(c)).IpID), (cfg.Cultivation.ECharacterScheduleType)(((ConditionCharacterScheduleNum)(c)).ScheduleType), (((ConditionCharacterScheduleNum)(c)).ScheduleSubType), (((ConditionCharacterScheduleNum)(c)).ScheduleBegin), (((ConditionCharacterScheduleNum)(c)).ScheduleEnd));
						int num3 = ((IStoryDataProvider)(storyDataProvider)).GetCharacterScheduleCountInHistoryRange((cfg.ip_character.IPCharacterEnum)((int)((ConditionCharacterScheduleNum)(c)).IpIDSecond), (cfg.Cultivation.ECharacterScheduleType)(((ConditionCharacterScheduleNum)(c)).ScheduleType), (((ConditionCharacterScheduleNum)(c)).ScheduleSubType), (((ConditionCharacterScheduleNum)(c)).ScheduleBegin), (((ConditionCharacterScheduleNum)(c)).ScheduleEnd));
						return StoryLogicCondition.CompareScheduleNum((num2), (num3), (((ConditionCharacterScheduleNum)(c)).Compare));
					}
					IL_009d:
					num = 0;
					break;
				}
			}
		}

		private static bool EvaluateCharacterArrange(StoryComponent comp, ConditionCharacterArrange c)
		{
			int num = 5;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 4:
					if (((ConditionCharacterArrange)(c)).IpIDList.Count != 0)
					{
						num = 1;
						break;
					}
					goto IL_005a;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					if (((ConditionCharacterArrange)(c)).IpIDList != null)
					{
						num = 4;
						break;
					}
					goto IL_005a;
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider != null) ? 3 : 0);
					break;
				case 1:
					{
						List<cfg.ip_character.IPCharacterEnum>.Enumerator enumerator = ((ConditionCharacterArrange)(c)).IpIDList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00e7:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_00d2;
									}
									cfg.ip_character.IPCharacterEnum current = enumerator.Current;
									if (!((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((cfg.ip_character.IPCharacterEnum)((int)current)))
									{
										num = 2;
										continue;
									}
									goto IL_00e7;
									continue;
									end_IL_00d2:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						return 0 switch
						{
							_ => ((IStoryDataProvider)(storyDataProvider)).IsCharacterScheduleAndWatchedInHistory((((ConditionCharacterArrange)(c)).ScheduleId), (List<cfg.ip_character.IPCharacterEnum>)(((ConditionCharacterArrange)(c)).IpIDList), (cfg.Cultivation.ECharacterScheduleType)((int)((ConditionCharacterArrange)(c)).ScheduleType), (((ConditionCharacterArrange)(c)).ScheduleSubType)), 
						};
					}
					IL_005a:
					num = 2;
					break;
				}
			}
		}

		private static bool EvaluateWeather(StoryComponent comp, ConditionWeather c)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				default:
					num = ((StoryComponentSystem.GetStoryDataProvider() == null) ? 0 : 1);
					break;
				case 1:
					Log.LogError((string)("[Story][Condition] ConditionWeather 暂未实现，请接入 dataProvider.GetCurrentWeather"));
					return (byte)(0) != 0;
				}
			}
		}

		private static bool EvaluateAccountGender(StoryComponent comp, ConditionAccountGender c)
		{
			int num = 2;
			PlayerComponent playerComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((PlayerComponent)(playerComponent)).Gender == (EnumGenderType)((ConditionAccountGender)(c)).Gender;
				case 1:
					return (byte)(0) != 0;
				}
				playerComponent = ((Entity)(((Entity)(comp)).ClientScene())).PlayerComp();
				num = ((playerComponent == null) ? 1 : 0);
			}
		}

		private static bool EvaluateCultivateDifficulty(StoryComponent comp, ConditionCultivateDifficulty c)
		{
			Log.LogError((string)("[Story][Condition] ConditionCultivateDifficulty 暂未实现"));
			return (byte)(0) != 0;
		}

		private static bool EvaluateRegion(StoryComponent comp, ConditionRegion c)
		{
			Log.LogError((string)("[Story][Condition] ConditionRegion 暂未实现"));
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		private static bool EvaluateRelationBestCharacter(StoryComponent comp, ConditionRelationBestCharacter c)
		{
			int num = 6;
			List<cfg.ip_character.IPCharacterEnum> list = default;
			IStoryDataProvider storyDataProvider = default;
			cfg.ip_character.IPCharacterEnum current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (list.Count == 0)
					{
						goto IL_00ac;
					}
					num = 7;
					break;
				case 5:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider == null) ? 2 : 4);
					break;
				case 4:
					num = (((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((cfg.ip_character.IPCharacterEnum)((int)((ConditionRelationBestCharacter)(c)).IpID)) ? 3 : 5);
					break;
				case 2:
					return (byte)(0) != 0;
				case 3:
					list = ((IStoryDataProvider)(storyDataProvider)).GetCharacters();
					if (list != null)
					{
						num = 1;
						break;
					}
					goto IL_00ac;
				case 7:
					{
						int num2 = ((IStoryDataProvider)(storyDataProvider)).GetRelationToPlayer((cfg.ip_character.IPCharacterEnum)((int)((ConditionRelationBestCharacter)(c)).IpID));
						List<cfg.ip_character.IPCharacterEnum>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0182:
								num = 4;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (current != ((ConditionRelationBestCharacter)(c)).IpID)
										{
											num = 2;
											continue;
										}
										break;
									case 2:
										if (((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((cfg.ip_character.IPCharacterEnum)((int)current)))
										{
											num = 3;
											continue;
										}
										break;
									case 0:
										return (byte)(0) != 0;
									case 4:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0114;
									case 3:
										if (((IStoryDataProvider)(storyDataProvider)).GetRelationToPlayer((cfg.ip_character.IPCharacterEnum)((int)current)) > num2)
										{
											num = 0;
											continue;
										}
										break;
									}
									goto IL_0182;
									continue;
									end_IL_0114:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						return 0 switch
						{
							_ => (byte)(1) != 0, 
						};
					}
					IL_00ac:
					num = 0;
					break;
				}
			}
		}

		private static bool CompareScheduleNum(int num1, int num2, int condition)
		{
			switch (condition switch
			{
				2 => 2, 
				1 => 0, 
				0 => 1, 
				_ => 3, 
			})
			{
			default:
				return num1 > num2;
			case 2:
				return num1 == num2;
			case 0:
				return num1 < num2;
			case 3:
				Log.LogError((string)("StoryLogic表中判断条件为ScheduleNum时，第7个参数完成条件配置错误，仅支持0、1、2（角色1高、角色2高、一样高）"));
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
		}
	}
}
