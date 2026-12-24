namespace VGame.FunctionView
{
	public static class CultivationPromotionResultHelper
	{
		public static bool ShouldShowPromotionResult(BattleSettlementData viewData)
		{
			int num = 5;
			DungeonComponent dungeonComponent = default;
			BattleSettleData settleData = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return ((DungeonComponent)(dungeonComponent)).GetDungeonType() == (EDungeonType)ExprUtility.Xor((-2097817526), (-2097817525));
				default:
					num = ((!viewData.IsPreview) ? 2 : 3);
					break;
				case 7:
					return (byte)(0) != 0;
				case 6:
					dungeonComponent = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
					num = ((dungeonComponent != null) ? 4 : 1);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					settleData = viewData.SettleData;
					if (settleData != null)
					{
						num = 0;
						break;
					}
					goto IL_007a;
				case 0:
					if (settleData.IsFinalScoreMatch)
					{
						num = 6;
						break;
					}
					goto IL_007a;
				case 1:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_007a:
					num = 7;
					break;
				}
			}
		}

		public static CultivationPromotionResultData GetPromotionResultData(BattleSettleData settleData)
		{
			int num = 4;
			CultivationPromotionResultData result = default;
			DungeonComponent dungeonComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.LogError((string)("[Settle] GetPromotionResultData 副本组件为空"));
					return result;
				case 1:
					result.FinalScore = settleData.Score;
					result.PromotionThreshold = settleData.PromotionThreshold;
					result.IsPromotionPass = settleData.IsPromotionPass;
					goto IL_00cd;
				default:
					result = new CultivationPromotionResultData
					{
						TeamName = string.Empty,
						TeamIcon = string.Empty,
						RecordList = new List<ScoreMatchRecordData>()
					};
					if (settleData != null)
					{
						num = 1;
						break;
					}
					goto IL_00cd;
				case 3:
					dungeonComponent = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
					num = ((dungeonComponent == null) ? 0 : 2);
					break;
				case 2:
					{
						result.TeamName = ((DungeonComponent)(dungeonComponent)).GetTeamName((((byte)(1))) != 0);
						result.TeamIcon = ((DungeonComponent)(dungeonComponent)).GetTeamIcon((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						CultivationPromotionResultHelper.FillScoreMatchRecords((DungeonComponent)(dungeonComponent), (BattleSettleData)(settleData), (List<ScoreMatchRecordData>)(result.RecordList));
						return result;
					}
					IL_00cd:
					num = 3;
					break;
				}
			}
		}

		private static void FillScoreMatchRecords(DungeonComponent dungeonComp, BattleSettleData settleData, List<ScoreMatchRecordData> recordList)
		{
			int num = 1;
			IReadOnlyList<CultivationScoreMatchDungeonData> readOnlyList = default;
			int num2 = default;
			CultivationScoreMatchDungeonData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					readOnlyList = ((DungeonComponent)(dungeonComp)).GetCultivationScoreMatches();
					num2 = ((DungeonComponent)(dungeonComp)).GetMatchScheduleID();
					if (readOnlyList != null)
					{
						goto IL_0038;
					}
					break;
				case 0:
				{
					using (IEnumerator<CultivationScoreMatchDungeonData> enumerator = readOnlyList.GetEnumerator())
					{
						while (true)
						{
							IL_00e2:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_005a;
									}
									num = 0;
									continue;
								case 2:
									recordList.Add(new ScoreMatchRecordData
									{
										No = recordList.Count + (1),
										MatchResult = CultivationPromotionResultHelper.ConvertMatchResult((EBattleResultType)((int)current.MatchResult)),
										ScoreDelta = current.ScoreDelta
									});
									break;
								default:
									current = enumerator.Current;
									if (current.ScheduleID != num2)
									{
										num = 2;
										continue;
									}
									break;
								}
								goto IL_00e2;
								continue;
								end_IL_005a:
								break;
							}
							break;
						}
					}
					break;
				}
				}
				break;
				IL_0038:
				num = 0;
			}
			if (settleData != null)
			{
				switch (0)
				{
				}
				recordList.Add(new ScoreMatchRecordData
				{
					No = ExprUtility.Add((recordList.Count), (1)),
					MatchResult = CultivationPromotionResultHelper.ConvertMatchResult((EBattleResultType)((int)settleData.MatchResult)),
					ScoreDelta = settleData.ScoreDelta
				});
			}
		}

		private static EnumFightResult ConvertMatchResult(EBattleResultType matchResult)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (EnumFightResult)ExprUtility.Add((2018297415), (-2018297411));
				case 3:
					return (EnumFightResult)(1);
				case 2:
					return (EnumFightResult)(0);
				}
				switch (matchResult - (1))
				{
				default:
					num = 2;
					break;
				case EBattleResultType.Victory:
					return (EnumFightResult)2;
				case EBattleResultType.NotCare:
					num = 3;
					break;
				case EBattleResultType.Defeat:
					return (EnumFightResult)3;
				case EBattleResultType.PerfectVictory:
					num = 0;
					break;
				}
			}
		}
	}
}
