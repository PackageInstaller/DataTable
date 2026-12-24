namespace VGame.Function
{
	[FriendOf(typeof(CultivationSettlementComponent))]
	public static class CultivationSettlementComponentSystem
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<int, int> <>9__1_0;

			public static Func<int, int> <>9__1_1;

			internal int <GetCultivationCycleSettleDataFromServer>b__1_0(int x)
			{
				return x;
			}

			internal int <GetCultivationCycleSettleDataFromServer>b__1_1(int x)
			{
				return x;
			}
		}

		internal static void SyncFromCultivateScriptComplete(this CultivationSettlementComponent self, ZoneCultivatesScriptCompleteMsg info)
		{
			self.ScriptResultID = ((ZoneCultivatesScriptCompleteMsg)(info)).ScriptResultId;
			self.FinalSuccess = (uint)((ZoneCultivatesScriptCompleteMsg)(info)).IsFinalSuccess > (uint)(0);
			self.TeamID = ((ZoneCultivatesScriptCompleteMsg)(info)).TeamName;
			self.ResultName = ((ZoneCultivatesScriptCompleteMsg)(info)).CardTextId;
			self.RewardList = ServerDataConverter.ToList((IEnumerable<ItemMsg>)(((ZoneCultivatesScriptCompleteMsg)(info)).AwardItem), (Func<ItemMsg, ItemData>)(new Func<ItemMsg, ItemData>(ServerDataConverter.GetItemData)));
			self.CycleSettleData = CultivationSettlementComponentSystem.GetCultivationCycleSettleDataFromServer((CultivationSettlementComponent)(self), (ZoneCultivatesCycleSettleMsg)(((ZoneCultivatesScriptCompleteMsg)(info)).CycleSettleInfo));
		}

		private static CultivationCycleSettleData GetCultivationCycleSettleDataFromServer(this CultivationSettlementComponent self, ZoneCultivatesCycleSettleMsg info)
		{
			int num = 7;
			CultivationCycleSettleData cultivationCycleSettleData11 = default;
			CultivationCycleSettleData cultivationCycleSettleData13 = default;
			CultivationCycleSettleData cultivationCycleSettleData15 = default;
			CultivationCycleSettleData cultivationCycleSettleData16 = default;
			object memoryCard = default;
			Func<int, int> func2 = default;
			RepeatedField<int> repeatedField2 = default;
			CultivationCycleSettleData cultivationCycleSettleData4 = default;
			CultivationCycleSettleData cultivationCycleSettleData6 = default;
			CultivationComponent cultivationComponent = default;
			Func<int, int> func = default;
			RepeatedField<int> repeatedField = default;
			CultivationCycleSettleData cultivationCycleSettleData3 = default;
			CultivationCycleSettleData cultivationCycleSettleData2 = default;
			while (true)
			{
				CultivationCycleSettleData cultivationCycleSettleData10;
				CultivationCycleSettleData cultivationCycleSettleData12;
				object obj;
				CultivationCycleSettleData cultivationCycleSettleData7;
				CultivationCycleSettleData cultivationCycleSettleData5;
				RepeatedField<int> repeatedField3;
				Func<int, int> func3;
				CultivationCycleSettleData cultivationCycleSettleData8;
				CultivationCycleSettleData cultivationCycleSettleData9;
				RepeatedField<int> repeatedField4;
				Func<int, int> func4;
				switch (num)
				{
				case 3:
					cultivationCycleSettleData10 = cultivationCycleSettleData11;
					cultivationCycleSettleData12 = cultivationCycleSettleData13;
					obj = ServerDataConverter.GetMemoryCardDetailData((ZoneMemoryCardDetailMsg)(((ZoneCultivatesCycleSettleMsg)(info)).MemoryCardDetailInfo));
					goto IL_0182;
				case 9:
				{
					CultivationCycleSettleData cultivationCycleSettleData14 = new CultivationCycleSettleData();
					if (((ZoneCultivatesCycleSettleMsg)(info)).MemoryCardDetailInfo == null)
					{
						cultivationCycleSettleData13 = cultivationCycleSettleData14;
						cultivationCycleSettleData11 = cultivationCycleSettleData14;
						num = 6;
					}
					else
					{
						cultivationCycleSettleData13 = cultivationCycleSettleData14;
						cultivationCycleSettleData11 = cultivationCycleSettleData14;
						num = 3;
					}
					break;
				}
				case 1:
					cultivationCycleSettleData7 = cultivationCycleSettleData15;
					cultivationCycleSettleData16.MemoryCard = (MemoryCardDetailData)memoryCard;
					cultivationCycleSettleData5 = cultivationCycleSettleData7;
					repeatedField3 = ((ZoneCultivatesCycleSettleMsg)(info)).CompleteTaskIdList;
					func3 = <>c.<>9__1_0;
					if (func3 == null)
					{
						func2 = func3;
						repeatedField2 = repeatedField3;
						cultivationCycleSettleData4 = cultivationCycleSettleData5;
						cultivationCycleSettleData6 = cultivationCycleSettleData7;
						num = 2;
						break;
					}
					goto IL_01a6;
				case 4:
					if (((CultivationComponent)(cultivationComponent)).GetScriptType() == (cfg.Cultivation.EScriptType)(1))
					{
						goto IL_00bc;
					}
					num = 9;
					break;
				case 2:
					cultivationCycleSettleData7 = cultivationCycleSettleData6;
					cultivationCycleSettleData5 = cultivationCycleSettleData4;
					repeatedField3 = repeatedField2;
					func3 = (<>c.<>9__1_0 = (int x) => x);
					goto IL_01a6;
				case 8:
					cultivationCycleSettleData8 = cultivationCycleSettleData6;
					cultivationCycleSettleData4.AchievedInvestigateTaskList = ServerDataConverter.ToList((IEnumerable<int>)(repeatedField2), (Func<int, int>)(func2));
					cultivationCycleSettleData9 = cultivationCycleSettleData8;
					repeatedField4 = ((ZoneCultivatesCycleSettleMsg)(info)).UnlockCellBoxIdList;
					func4 = <>c.<>9__1_1;
					if (func4 == null)
					{
						func = func4;
						repeatedField = repeatedField4;
						cultivationCycleSettleData3 = cultivationCycleSettleData9;
						cultivationCycleSettleData2 = cultivationCycleSettleData8;
						num = 5;
						break;
					}
					goto IL_01cc;
				case 6:
					cultivationCycleSettleData10 = cultivationCycleSettleData11;
					cultivationCycleSettleData12 = cultivationCycleSettleData13;
					obj = null;
					goto IL_0182;
				case 5:
					cultivationCycleSettleData8 = cultivationCycleSettleData2;
					cultivationCycleSettleData9 = cultivationCycleSettleData3;
					repeatedField4 = repeatedField;
					func4 = (<>c.<>9__1_1 = (int x) => x);
					goto IL_01cc;
				default:
					cultivationComponent = ((CultivationSettlementComponent)(self)).CultivationComp();
					if (info != null)
					{
						num = 4;
						break;
					}
					goto IL_00bc;
				case 0:
					{
						CultivationCycleSettleData cultivationCycleSettleData = cultivationCycleSettleData2;
						cultivationCycleSettleData3.UnlockedCellBoxList = ServerDataConverter.ToList((IEnumerable<int>)(repeatedField), (Func<int, int>)(func));
						cultivationCycleSettleData.UnlockedChessList = ServerDataConverter.ToList((IEnumerable<PlayerCultivateChessCardSimpleInfoMsg>)(((ZoneCultivatesCycleSettleMsg)(info)).ChessList), (Func<PlayerCultivateChessCardSimpleInfoMsg, ReflectionBriefCardData>)(new Func<PlayerCultivateChessCardSimpleInfoMsg, ReflectionBriefCardData>(ServerDataConverter.GetReflectionCardData)));
						cultivationCycleSettleData.CharacterFavorList = ServerDataConverter.ToList((IEnumerable<CellBoxCharacterUpdateInfoMsg>)(((ZoneCultivatesCycleSettleMsg)(info)).CharacterList), (Func<CellBoxCharacterUpdateInfoMsg, CultivationSettleFavorData>)(new Func<CellBoxCharacterUpdateInfoMsg, CultivationSettleFavorData>(GetCultivationSettleFavorDataFromServer)));
						cultivationCycleSettleData.OriginAssistCards = ServerDataConverter.ToList((IEnumerable<ZoneAssistCardCardInfo>)(((ZoneCultivatesCycleSettleMsg)(info)).OriginAssistList), (Func<ZoneAssistCardCardInfo, Item_AssistCardData>)(new Func<ZoneAssistCardCardInfo, Item_AssistCardData>(ServerDataConverter.GetAssistCardData)));
						cultivationCycleSettleData.UpgradeAssistCards = ServerDataConverter.ToList((IEnumerable<ZoneAssistCardCardInfo>)(((ZoneCultivatesCycleSettleMsg)(info)).UpdateAssistList), (Func<ZoneAssistCardCardInfo, Item_AssistCardData>)(new Func<ZoneAssistCardCardInfo, Item_AssistCardData>(ServerDataConverter.GetAssistCardData)));
						return cultivationCycleSettleData;
					}
					IL_01a6:
					func2 = func3;
					repeatedField2 = repeatedField3;
					cultivationCycleSettleData4 = cultivationCycleSettleData5;
					cultivationCycleSettleData6 = cultivationCycleSettleData7;
					num = 8;
					break;
					IL_01cc:
					func = func4;
					repeatedField = repeatedField4;
					cultivationCycleSettleData3 = cultivationCycleSettleData9;
					cultivationCycleSettleData2 = cultivationCycleSettleData8;
					num = 0;
					break;
					IL_00bc:
					return null;
					IL_0182:
					memoryCard = obj;
					cultivationCycleSettleData16 = cultivationCycleSettleData12;
					cultivationCycleSettleData15 = cultivationCycleSettleData10;
					num = 1;
					break;
				}
			}
		}

		private static CultivationSettleFavorData GetCultivationSettleFavorDataFromServer(CellBoxCharacterUpdateInfoMsg info)
		{
			return new CultivationSettleFavorData
			{
				IP = (cfg.ip_character.IPCharacterEnum)((CellBoxCharacterUpdateInfoMsg)(info)).IpId,
				PrevFavorValue = ((CellBoxCharacterUpdateInfoMsg)(info)).OldFavorability,
				NextFavorValue = ((CellBoxCharacterUpdateInfoMsg)(info)).Favorability
			};
		}

		public static bool IsSettleScriptFinalSuccess(this CultivationSettlementComponent self)
		{
			return self.FinalSuccess;
		}

		public static (string Name, string Icon) GetSettleTeamNameAndIcon(this CultivationSettlementComponent self)
		{
			return CultivationUtil.GetTeamNameConfig((self.TeamID));
		}

		public static int GetSettleResultText(this CultivationSettlementComponent self)
		{
			return self.ResultName;
		}

		public static List<ItemData> GetSettleRewards(this CultivationSettlementComponent self)
		{
			return self.RewardList;
		}

		public static CultivationCycleSettleData GetCycleData(this CultivationSettlementComponent self)
		{
			return self.CycleSettleData;
		}

		public static bool ShouldShowSettleReward(this CultivationSettlementComponent self)
		{
			int num = 3;
			CultivationCycleSettleData cycleSettleData = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 5:
					if (cycleSettleData.UnlockedCellBoxList.Count == 0)
					{
						num = 0;
						break;
					}
					goto IL_0078;
				case 2:
					if (cycleSettleData.AchievedInvestigateTaskList.Count == 0)
					{
						num = 5;
						break;
					}
					goto IL_0078;
				case 4:
					cycleSettleData = self.CycleSettleData;
					num = ((cycleSettleData != null) ? 2 : 6);
					break;
				default:
					num = ((self.RewardList.Count == 0) ? 4 : 7);
					break;
				case 0:
					return (uint)cycleSettleData.UnlockedChessList.Count > (uint)ExprUtility.Multiply((-1691519837), (0));
				case 7:
					return (byte)(1) != 0;
				case 1:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0078:
					num = 1;
					break;
				}
			}
		}

		public static bool IsPassScript(this CultivationSettlementComponent self)
		{
			int num = 2;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			cfg.Cultivation.ScriptResultCfg current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((cfg.Cultivation.CCultivationScript)(cCultivationScript)).ScriptResultList.Count > 0)
					{
						num = 3;
						continue;
					}
					break;
				default:
					cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((((CultivationComponent)(((CultivationSettlementComponent)(self)).CultivationComp())).GetScriptID((((byte)(0))) != 0)));
					if (cCultivationScript != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					if (((cfg.Cultivation.CCultivationScript)(cCultivationScript)).ScriptResultList != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
				{
					List<cfg.Cultivation.ScriptResultCfg>.Enumerator enumerator = ((cfg.Cultivation.CCultivationScript)(cCultivationScript)).ScriptResultList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0196:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 1:
									Log.Info((string)(ZString.Format((string)("[Cultivation][Settlement] IsPassScript 命中结果 ScriptResultID={0}, PassType={1}, pass={2}"), (self.ScriptResultID), (cfg.Cultivation.ScriptPassType)((int)((cfg.Cultivation.ScriptResultCfg)(current)).PassType), (((((cfg.Cultivation.ScriptResultCfg)(current)).PassType == (cfg.Cultivation.ScriptPassType)(1)) ? ((byte)1) : ((byte)0))) != 0)));
									return ((cfg.Cultivation.ScriptResultCfg)(current)).PassType == (cfg.Cultivation.ScriptPassType)(1);
								case 2:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_00df;
								}
								current = enumerator.Current;
								if (((cfg.Cultivation.ScriptResultCfg)(current)).ScriptResultID == self.ScriptResultID)
								{
									num = 1;
									continue;
								}
								goto IL_0196;
								continue;
								end_IL_00df:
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
					break;
				}
				}
				break;
			}
			switch (0)
			{
			default:
				Log.Info((string)(ZString.Format((string)("[Cultivation][Settlement] IsPassScript 未命中任何结果配置 scriptID={0}, ScriptResultID={1}"), (((CultivationComponent)(((CultivationSettlementComponent)(self)).CultivationComp())).GetScriptID((((byte)(0))) != 0)), (self.ScriptResultID))));
				return (byte)(0) != 0;
			}
		}

		public static (bool, int) IsLastMatchScheduleOfDay(this CultivationSettlementComponent self)
		{
			int num = 15;
			CultivationArchiveComponent cultivationArchiveComponent = default;
			List<int> list = default;
			int num2 = default;
			CultivationCalendarDateData cultivationCalendarDateData = default;
			CultivationScheduleHistoryData cultivationScheduleHistoryData = default;
			object obj = default;
			object obj4 = default;
			while (true)
			{
				object obj2;
				object obj3;
				switch (num)
				{
				case 7:
				{
					CultivationCalendarDateData cultivationCalendarDateData2 = ((CultivationArchiveComponent)(cultivationArchiveComponent)).GetCalendarDate((list[num2]));
					if (cultivationCalendarDateData2 == null)
					{
						cultivationCalendarDateData = cultivationCalendarDateData2;
						num = 16;
					}
					else
					{
						cultivationCalendarDateData = cultivationCalendarDateData2;
						num = 12;
					}
					break;
				}
				case 16:
					obj2 = null;
					goto IL_02e6;
				case 8:
				{
					bool flag = list[num2] == list[ExprUtility.Subtract((list.Count), (1))];
					Log.Info((string)(ZString.Format((string)("[Cultivation][Settlement] IsLastMatchScheduleOfDay 命中战斗记录 场次={0}/{1}, scheduleID={2}, DungeonID={3}, isLast={4}"), (num2 + (1)), (list.Count), (list[num2]), (cultivationScheduleHistoryData.DungeonID), ((flag ? ((byte)1) : ((byte)0))) != 0)));
					return ((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Add((num2), (1)));
				}
				case 9:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0151;
				case 11:
					cultivationScheduleHistoryData = (CultivationScheduleHistoryData)obj;
					if (cultivationScheduleHistoryData != null)
					{
						num = 3;
						break;
					}
					goto IL_01eb;
				case 10:
					num2 = ExprUtility.Subtract((list.Count), (1));
					goto IL_0151;
				case 1:
					return ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0, -1);
				case 5:
					list = (List<int>)obj4;
					if (list != null)
					{
						num = 13;
						break;
					}
					goto IL_0286;
				case 4:
					num = ((num2 < 0) ? 14 : 7);
					break;
				case 6:
					return ((byte)(0) != 0, -1);
				case 2:
					obj3 = ((CultivationArchiveComponent)(cultivationArchiveComponent)).GetMatchSchedules();
					goto IL_02bc;
				case 13:
					if (list.Count != 0)
					{
						num = 10;
						break;
					}
					goto IL_0286;
				case 0:
					cultivationArchiveComponent = ((CultivationSettlementComponent)(self)).ArchiveComp();
					if (cultivationArchiveComponent != null)
					{
						num = 2;
						break;
					}
					obj3 = null;
					goto IL_02bc;
				case 3:
					if (cultivationScheduleHistoryData.DungeonID > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 8;
						break;
					}
					goto IL_01eb;
				case 12:
					obj2 = cultivationCalendarDateData.ScheduleHistory;
					goto IL_02e6;
				default:
					num = ((((CultivationSettlementComponent)(self)).CultivationComp() != null) ? 0 : 1);
					break;
				case 14:
					{
						Log.Info((string)(ZString.Format((string)("[Cultivation][Settlement] IsLastMatchScheduleOfDay 所有比赛日均无战斗记录 matchCount={0}"), (list.Count))));
						return ((byte)(0) != 0, -1);
					}
					IL_01eb:
					num = 9;
					break;
					IL_0151:
					num = 4;
					break;
					IL_02bc:
					obj4 = obj3;
					num = 5;
					break;
					IL_02e6:
					obj = obj2;
					num = 11;
					break;
					IL_0286:
					num = 6;
					break;
				}
			}
		}
	}
}
