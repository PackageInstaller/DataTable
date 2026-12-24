namespace VGame.YIUI.ActivityCenter
{
	public static class NewSevenGuideActivityDataHelper
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<NewSevenGuideActivityTaskData> <>9__4_0;

			internal int <GetNormalTaskData>b__4_0(NewSevenGuideActivityTaskData a, NewSevenGuideActivityTaskData b)
			{
				return a.TaskId.CompareTo(b.TaskId);
			}
		}

		public const int TotalDay = 7;

		private const int KindNormal = 0;

		private const int KindDailyBonus = 1;

		private const int KindCardRarity = 2;

		public static void GetNormalTaskData(int actId, ZoneActClientDetailInfo detail, List<NewSevenGuideActivityTaskData> dst, int day)
		{
			int num = 3;
			RepeatedField<ZoneActTaskDataItemMsg> repeatedField = default;
			object obj = default;
			ZoneActTaskDataItemMsg current = default;
			Comparison<NewSevenGuideActivityTaskData> comparison = default;
			List<NewSevenGuideActivityTaskData> list = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
					dst.Clear();
					if (detail == null)
					{
						obj2 = null;
						goto IL_005a;
					}
					num = 0;
					break;
				case 1:
					repeatedField = (RepeatedField<ZoneActTaskDataItemMsg>)obj;
					if (repeatedField != null)
					{
						num = 2;
						break;
					}
					return;
				case 0:
					obj2 = ((ZoneActClientDetailInfo)(detail)).TaskList;
					goto IL_005a;
				case 2:
					{
						using (IEnumerator<ZoneActTaskDataItemMsg> enumerator = repeatedField.GetEnumerator())
						{
							while (true)
							{
								IL_0087:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										dst.Add(NewSevenGuideActivityDataHelper.CreateTaskData((actId), (ZoneActTaskDataItemMsg)(current)));
										break;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0073;
									default:
										current = enumerator.Current;
										if (NewSevenGuideActivityDataHelper.IsSlotTask((ZoneActTaskDataItemMsg)(current), (0), (day)))
										{
											num = 2;
											continue;
										}
										break;
									}
									goto IL_0087;
									continue;
									end_IL_0073:
									break;
								}
								break;
							}
						}
						num = 1;
						while (true)
						{
							List<NewSevenGuideActivityTaskData> list2;
							Comparison<NewSevenGuideActivityTaskData> comparison2;
							switch (num)
							{
							default:
								list2 = dst;
								comparison2 = <>c.<>9__4_0;
								if (comparison2 == null)
								{
									comparison = comparison2;
									list = list2;
									num = 0;
									break;
								}
								goto IL_0147;
							case 0:
								list2 = list;
								comparison2 = (<>c.<>9__4_0 = (NewSevenGuideActivityTaskData a, NewSevenGuideActivityTaskData b) => a.TaskId.CompareTo(b.TaskId));
								goto IL_0147;
							case 2:
								{
									list.Sort(comparison);
									return;
								}
								IL_0147:
								comparison = comparison2;
								list = list2;
								num = 2;
								break;
							}
						}
					}
					IL_005a:
					obj = obj2;
					num = 1;
					break;
				}
			}
		}

		public static NewSevenGuideActivityTaskData GetDailyBonusTaskData(int actId, ZoneActClientDetailInfo detail, int day)
		{
			int num = 0;
			NewSevenGuideActivityTaskData newSevenGuideActivityTaskData = default;
			ZoneActTaskDataItemMsg zoneActTaskDataItemMsg = default;
			IList<int> list = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					newSevenGuideActivityTaskData = NewSevenGuideActivityDataHelper.CreateTaskData((actId), (ZoneActTaskDataItemMsg)(zoneActTaskDataItemMsg));
					list = NewSevenGuideActivityDataHelper.GetSubTasks((ZoneActTaskDataItemMsg)(zoneActTaskDataItemMsg));
					if (list != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					zoneActTaskDataItemMsg = NewSevenGuideActivityDataHelper.FindTask((ZoneActClientDetailInfo)(detail), (1), (day));
					if (zoneActTaskDataItemMsg == null)
					{
						return null;
					}
					num = 2;
					continue;
				case 1:
					newSevenGuideActivityTaskData.Progress = NewSevenGuideActivityDataHelper.CountCompletedSubTasks((ZoneActClientDetailInfo)(detail), (IList<int>)(list), (day));
					break;
				}
				break;
			}
			return newSevenGuideActivityTaskData;
		}

		public static NewSevenGuideActivityTaskData GetCardRarityTaskData(int actId, ZoneActClientDetailInfo detail, int unlockDay)
		{
			int num = 8;
			NewSevenGuideActivityTaskData newSevenGuideActivityTaskData = default;
			IList<int> list = default;
			ZoneActTaskDataItemMsg zoneActTaskDataItemMsg = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					newSevenGuideActivityTaskData.Progress = unlockDay;
					goto IL_011a;
				case 1:
					if (newSevenGuideActivityTaskData.Progress > unlockDay)
					{
						num = 2;
						continue;
					}
					goto IL_011a;
				case 7:
					if (newSevenGuideActivityTaskData.State == (EnumComRewardStatus)(1))
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					newSevenGuideActivityTaskData.Progress = NewSevenGuideActivityDataHelper.CountCompletedSubTasks((ZoneActClientDetailInfo)(detail), (IList<int>)(list), (unlockDay));
					goto IL_011a;
				case 5:
					if (unlockDay < 7)
					{
						num = 6;
						continue;
					}
					break;
				default:
					zoneActTaskDataItemMsg = NewSevenGuideActivityDataHelper.FindTask((ZoneActClientDetailInfo)(detail), (2), (-1));
					if (zoneActTaskDataItemMsg == null)
					{
						return null;
					}
					num = 4;
					continue;
				case 3:
					if (unlockDay > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						continue;
					}
					goto IL_011a;
				case 4:
					newSevenGuideActivityTaskData = NewSevenGuideActivityDataHelper.CreateTaskData((actId), (ZoneActTaskDataItemMsg)(zoneActTaskDataItemMsg));
					list = NewSevenGuideActivityDataHelper.GetSubTasks((ZoneActTaskDataItemMsg)(zoneActTaskDataItemMsg));
					num = ((list != null) ? 0 : 3);
					continue;
				case 6:
					{
						newSevenGuideActivityTaskData.State = (EnumComRewardStatus)(0);
						break;
					}
					IL_011a:
					num = 7;
					continue;
				}
				break;
			}
			return newSevenGuideActivityTaskData;
		}

		public static bool IsDayCompleted(int actId, ZoneActClientDetailInfo detail, int day)
		{
			int num = 2;
			ZoneActTaskDataItemMsg zoneActTaskDataItemMsg = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 4:
					zoneActTaskDataItemMsg = NewSevenGuideActivityDataHelper.FindTask((ZoneActClientDetailInfo)(detail), (1), (day));
					num = ((zoneActTaskDataItemMsg == null) ? 1 : 3);
					break;
				case 3:
					return NewSevenGuideActivityDataHelper.GetStatus((ZoneActTaskDataItemMsg)(zoneActTaskDataItemMsg)) == (EnumComRewardStatus)2;
				default:
					num = ((!NewSevenGuideActivityDataHelper.AreDayTasksDone((actId), (ZoneActClientDetailInfo)(detail), (day), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0)) ? 0 : 4);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		public static bool IsDayClaimable(int actId, ZoneActClientDetailInfo detail, int day)
		{
			ZoneActTaskDataItemMsg zoneActTaskDataItemMsg = default;
						goto __obf_state_1120_default;
			__obf_state_1120_1:
				if (NewSevenGuideActivityDataHelper.GetStatus((ZoneActTaskDataItemMsg)(zoneActTaskDataItemMsg)) != (EnumComRewardStatus)(1))
				{
					goto IL_0040;
				}
				goto __obf_state_1120_2;
			__obf_state_1120_0:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_1120_default:
				zoneActTaskDataItemMsg = NewSevenGuideActivityDataHelper.FindTask((ZoneActClientDetailInfo)(detail), (1), (day));
				if (zoneActTaskDataItemMsg != null)
				{
					goto __obf_state_1120_1;
				}
				goto IL_0040;
			__obf_state_1120_2:
				{
					return NewSevenGuideActivityDataHelper.AreDayTasksDone((actId), (ZoneActClientDetailInfo)(detail), (day), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				}
			IL_0040:
				goto __obf_state_1120_0;


		}

		public static bool IsDayNew(ZoneActClientDetailInfo detail, int day, int unlockDay)
		{
			int num = 3;
			ZoneAct4Detail zoneAct4Detail = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
					if (day >= (1))
					{
						num = 6;
						break;
					}
					goto IL_0094;
				case 6:
					if (day > unlockDay)
					{
						goto IL_0094;
					}
					if (detail != null)
					{
						num = 4;
						break;
					}
					obj2 = null;
					goto IL_00aa;
				case 4:
					obj2 = ((ZoneActClientDetailInfo)(detail)).Act4Detail;
					goto IL_00aa;
				case 5:
					return (byte)(0) != 0;
				case 0:
					zoneAct4Detail = (ZoneAct4Detail)obj;
					num = ((zoneAct4Detail == null) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				case 2:
					{
						return (((ZoneAct4Detail)(zoneAct4Detail)).RedPointFlag & NewSevenGuideActivityDataHelper.DayBit((day))) == ExprUtility.Multiply((-1691519837), (0));
					}
					IL_00aa:
					obj = obj2;
					num = 0;
					break;
					IL_0094:
					num = 5;
					break;
				}
			}
		}

		private static int DayBit(int day)
		{
			return (1) << ((day - (1)) & (31));
		}

		private static bool AreDayTasksDone(int actId, ZoneActClientDetailInfo detail, int day, bool requireAny)
		{
			int num;
			if (detail != null)
			{
				num = 0;
				goto IL_0009;
			}
			object obj = null;
			goto IL_006f;
			IL_0009:
			RepeatedField<ZoneActTaskDataItemMsg> repeatedField = default;
			object obj2 = default;
			ZoneActTaskDataItemMsg current = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 2:
					repeatedField = (RepeatedField<ZoneActTaskDataItemMsg>)obj2;
					num = ((repeatedField != null) ? 3 : 1);
					continue;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						using (IEnumerator<ZoneActTaskDataItemMsg> enumerator = repeatedField.GetEnumerator())
						{
							while (true)
							{
								IL_0105:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 1:
										return (byte)(0) != 0;
									case 2:
										num2 += 1;
										if (NewSevenGuideActivityDataHelper.GetStatus((ZoneActTaskDataItemMsg)(current)) == EnumComRewardStatus.ERewardStatusLocked)
										{
											num = 1;
											continue;
										}
										break;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_009f;
										}
										num = 3;
										continue;
									default:
										current = enumerator.Current;
										if (NewSevenGuideActivityDataHelper.IsSlotTask((ZoneActTaskDataItemMsg)(current), (ExprUtility.Multiply((-1691519837), (0))), (day)))
										{
											num = 2;
											continue;
										}
										break;
									}
									goto IL_0105;
									continue;
									end_IL_009f:
									break;
								}
								break;
							}
						}
						if (requireAny && num2 == 0)
						{
							num = 0;
							goto IL_0164;
						}
						goto IL_0189;
					}
					IL_0164:
					while (true)
					{
						switch (num)
						{
						case 1:
							return (byte)(1) != 0;
						default:
							if (((RepeatedField<ZoneActTaskDataItemMsg>)(repeatedField)).Count > ExprUtility.Multiply((-1691519837), (0)))
							{
								goto IL_01e3;
							}
							break;
						case 3:
							return num2 > ExprUtility.Multiply((-1691519837), (0));
						case 2:
							Log.LogWarning((string)("[Act][NewSevenGuide] 第 {0} 天未匹配到任务 actId={1} taskCount={2}"), (day), (actId), (((RepeatedField<ZoneActTaskDataItemMsg>)(repeatedField)).Count));
							break;
						}
						break;
						IL_01e3:
						num = 2;
					}
					goto IL_0189;
					IL_0189:
					num = (requireAny ? 3 : 1);
					goto IL_0164;
				}
				break;
			}
			obj = ((ZoneActClientDetailInfo)(detail)).TaskList;
			goto IL_006f;
			IL_006f:
			obj2 = obj;
			num = 2;
			goto IL_0009;
		}

		private static ZoneActTaskDataItemMsg FindTask(ZoneActClientDetailInfo detail, int kind, int day = -1)
		{
			int num;
			if (detail != null)
			{
				num = 1;
				goto IL_0009;
			}
			object obj = null;
			goto IL_004f;
			IL_0009:
			RepeatedField<ZoneActTaskDataItemMsg> repeatedField = default;
			object obj2 = default;
			ZoneActTaskDataItemMsg current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					repeatedField = (RepeatedField<ZoneActTaskDataItemMsg>)obj2;
					if (repeatedField != null)
					{
						goto IL_0034;
					}
					return null;
				case 0:
				{
					using (IEnumerator<ZoneActTaskDataItemMsg> enumerator = repeatedField.GetEnumerator())
					{
						while (true)
						{
							IL_00b9:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									return current;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_006a;
								}
								current = enumerator.Current;
								if (NewSevenGuideActivityDataHelper.IsSlotTask((ZoneActTaskDataItemMsg)(current), (kind), (day)))
								{
									num = 2;
									continue;
								}
								goto IL_00b9;
								continue;
								end_IL_006a:
								break;
							}
							break;
						}
					}
					return null;
				}
				}
				break;
				IL_0034:
				num = 0;
			}
			obj = ((ZoneActClientDetailInfo)(detail)).TaskList;
			goto IL_004f;
			IL_004f:
			obj2 = obj;
			num = 2;
			goto IL_0009;
		}

		private static bool IsSlotTask(ZoneActTaskDataItemMsg task, int kind, int day)
		{
			int num = 2;
			IList<int> list = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (list[1] == kind)
					{
						num = 0;
						break;
					}
					goto IL_0026;
				default:
					list = NewSevenGuideActivityDataHelper.GetSlotArgs((ZoneActTaskDataItemMsg)(task));
					if (list != null)
					{
						num = 4;
						break;
					}
					goto IL_0026;
				case 3:
					return list[ExprUtility.Multiply((-1691519837), (0))] == day;
				case 0:
					num = ((day >= ExprUtility.Multiply((-1691519837), (0))) ? 3 : 1);
					break;
				case 1:
					return (byte)(1) != 0;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_0026:
					num = 5;
					break;
				}
			}
		}

		private static EnumComRewardStatus GetStatus(ZoneActTaskDataItemMsg task)
		{
			return (EnumComRewardStatus)((ZoneActTaskDataItemMsg)(task)).Status;
		}

		private static bool IsTaskDone(ZoneActClientDetailInfo detail, int taskId)
		{
			object obj;
			if (detail == null)
			{
				obj = null;
				goto IL_0066;
			}
			int num = 1;
			goto IL_0009;
			IL_0009:
			RepeatedField<ZoneActTaskDataItemMsg> repeatedField = default;
			object obj2 = default;
			ZoneActTaskDataItemMsg current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					repeatedField = (RepeatedField<ZoneActTaskDataItemMsg>)obj2;
					num = ((repeatedField == null) ? 3 : 0);
					continue;
				case 3:
					return (byte)(0) != 0;
				case 0:
				{
					using (IEnumerator<ZoneActTaskDataItemMsg> enumerator = repeatedField.GetEnumerator())
					{
						while (true)
						{
							IL_00dd:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 2:
									return (uint)NewSevenGuideActivityDataHelper.GetStatus((ZoneActTaskDataItemMsg)(current)) > (uint)(0);
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0081;
									}
									num = 0;
									continue;
								}
								current = enumerator.Current;
								if (((ZoneActTaskDataItemMsg)(current)).TaskId == taskId)
								{
									num = 2;
									continue;
								}
								goto IL_00dd;
								continue;
								end_IL_0081:
								break;
							}
							break;
						}
					}
					return 0 switch
					{
						_ => (byte)(0) != 0, 
					};
				}
				}
				break;
			}
			obj = ((ZoneActClientDetailInfo)(detail)).TaskList;
			goto IL_0066;
			IL_0066:
			obj2 = obj;
			num = 2;
			goto IL_0009;
		}

		private static NewSevenGuideActivityTaskData CreateTaskData(int actId, ZoneActTaskDataItemMsg task)
		{
			int num = 3;
			NewSevenGuideActivityTaskData newSevenGuideActivityTaskData2 = default;
			CActTaskConfig cActTaskConfig = default;
			object title = default;
			NewSevenGuideActivityTaskData newSevenGuideActivityTaskData4 = default;
			object icon = default;
			NewSevenGuideActivityTaskData newSevenGuideActivityTaskData = default;
			while (true)
			{
				NewSevenGuideActivityTaskData newSevenGuideActivityTaskData5;
				string text2;
				NewSevenGuideActivityTaskData newSevenGuideActivityTaskData3;
				string text;
				switch (num)
				{
				case 2:
					newSevenGuideActivityTaskData5 = newSevenGuideActivityTaskData2;
					text2 = ((CActTaskConfig)(cActTaskConfig)).Title;
					if (text2 == null)
					{
						title = text2;
						newSevenGuideActivityTaskData4 = newSevenGuideActivityTaskData5;
						num = 5;
						break;
					}
					goto IL_014c;
				case 5:
					newSevenGuideActivityTaskData5 = newSevenGuideActivityTaskData4;
					text2 = string.Empty;
					goto IL_014c;
				case 1:
					Log.LogWarning((string)("[Act][NewSevenGuide] 任务配置缺失 actId={0} taskId={1}"), (actId), (((ZoneActTaskDataItemMsg)(task)).TaskId));
					newSevenGuideActivityTaskData2.Target = NewSevenGuideActivityDataHelper.ResolveTarget((0), (((ZoneActTaskDataItemMsg)(task)).MaxProgress), (newSevenGuideActivityTaskData2.Progress));
					return newSevenGuideActivityTaskData2;
				default:
					newSevenGuideActivityTaskData2 = new NewSevenGuideActivityTaskData
					{
						TaskId = ((ZoneActTaskDataItemMsg)(task)).TaskId,
						Progress = ((ZoneActTaskDataItemMsg)(task)).Progress,
						State = NewSevenGuideActivityDataHelper.GetStatus((ZoneActTaskDataItemMsg)(task)),
						Title = string.Empty,
						Icon = string.Empty
					};
					cActTaskConfig = ((ZoneActTaskDataItemMsg)(task)).TaskCfg;
					num = ((cActTaskConfig != null) ? 2 : 1);
					break;
				case 4:
					newSevenGuideActivityTaskData4.Title = (string)title;
					newSevenGuideActivityTaskData3 = newSevenGuideActivityTaskData2;
					text = ((CActTaskConfig)(cActTaskConfig)).Icon;
					if (text == null)
					{
						icon = text;
						newSevenGuideActivityTaskData = newSevenGuideActivityTaskData3;
						num = 0;
						break;
					}
					goto IL_0169;
				case 0:
					newSevenGuideActivityTaskData3 = newSevenGuideActivityTaskData;
					text = string.Empty;
					goto IL_0169;
				case 6:
					{
						newSevenGuideActivityTaskData.Icon = (string)icon;
						newSevenGuideActivityTaskData2.JumpId = NewSevenGuideActivityDataHelper.ParseJump((string)(((CActTaskConfig)(cActTaskConfig)).ClientJump));
						newSevenGuideActivityTaskData2.Target = NewSevenGuideActivityDataHelper.ResolveTarget((((RepeatedField<int>)(((CActTaskConfig)(cActTaskConfig)).SubTaskList)).Count), (((ZoneActTaskDataItemMsg)(task)).MaxProgress), (newSevenGuideActivityTaskData2.Progress));
						NewSevenGuideActivityDataHelper.FillRewards((NewSevenGuideActivityTaskData)(newSevenGuideActivityTaskData2), (IList<Cfg.Act.Reward>)(((CActTaskConfig)(cActTaskConfig)).RewardList));
						return newSevenGuideActivityTaskData2;
					}
					IL_0169:
					icon = text;
					newSevenGuideActivityTaskData = newSevenGuideActivityTaskData3;
					num = 6;
					break;
					IL_014c:
					title = text2;
					newSevenGuideActivityTaskData4 = newSevenGuideActivityTaskData5;
					num = 4;
					break;
				}
			}
		}

		private static void FillRewards(NewSevenGuideActivityTaskData data, IList<Cfg.Act.Reward> rewards)
		{
			if (rewards == null)
			{
				return;
			}
			int num2 = default;
			Cfg.Act.Reward reward = default;
						goto __obf_state_1121_default;
			__obf_state_1121_1:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_00a2;
			__obf_state_1121_2:
				reward = rewards[num2];
				if (reward != null)
				{
					goto __obf_state_1121_5;
				}
				goto IL_002b;
			__obf_state_1121_4:
				if (num2 < rewards.Count)
				{
					goto __obf_state_1121_3;
				}
				return;
			__obf_state_1121_5:
				data.RewardItemIds[num2] = ((Cfg.Act.Reward)(reward)).ItemId;
				data.RewardCounts[num2] = ((Cfg.Act.Reward)(reward)).Count;
				goto IL_002b;
			__obf_state_1121_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00a2;
			__obf_state_1121_3:
				{
					if (num2 < data.RewardItemIds.Length)
					{
						goto __obf_state_1121_2;
					}
					return;
				}
			IL_002b:
				goto __obf_state_1121_1;
			IL_00a2:
				goto __obf_state_1121_4;


		}

		private static int ParseJump(string jump)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return 0;
				}
				if (!int.TryParse(jump, out var result))
				{
					num = 1;
					continue;
				}
				return result;
			}
		}

		private static int ResolveTarget(int subTaskCount, int maxProgress, int progress)
		{
						goto __obf_state_1122_default;
			__obf_state_1122_default:
				if (subTaskCount <= 0)
				{
					goto __obf_state_1122_2;
				}
				return subTaskCount;
			__obf_state_1122_2:
				if (maxProgress <= 0)
				{
					goto __obf_state_1122_1;
				}
				return maxProgress;
			__obf_state_1122_1:
				return Math.Max(progress, 1);


		}

		private static CActTaskConfig FindTaskCfg(ZoneActClientDetailInfo detail, int taskId)
		{
			object obj;
			if (detail == null)
			{
				obj = null;
				goto IL_004f;
			}
			int num = 1;
			goto IL_0009;
			IL_0009:
			RepeatedField<ZoneActTaskDataItemMsg> repeatedField = default;
			object obj2 = default;
			ZoneActTaskDataItemMsg current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					repeatedField = (RepeatedField<ZoneActTaskDataItemMsg>)obj2;
					if (repeatedField != null)
					{
						goto IL_002b;
					}
					return null;
				case 2:
				{
					using (IEnumerator<ZoneActTaskDataItemMsg> enumerator = repeatedField.GetEnumerator())
					{
						while (true)
						{
							IL_008f:
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 2;
										continue;
									}
									break;
								case 3:
									return ((ZoneActTaskDataItemMsg)(current)).TaskCfg;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_006a;
								case 2:
									if (((ZoneActTaskDataItemMsg)(current)).TaskId == taskId)
									{
										num = 3;
										continue;
									}
									break;
								}
								goto IL_008f;
								continue;
								end_IL_006a:
								break;
							}
							break;
						}
					}
					return null;
				}
				}
				break;
				IL_002b:
				num = 2;
			}
			obj = ((ZoneActClientDetailInfo)(detail)).TaskList;
			goto IL_004f;
			IL_004f:
			obj2 = obj;
			num = 0;
			goto IL_0009;
		}

		private static IList<int> GetSubTasks(ZoneActTaskDataItemMsg task)
		{
			object obj;
			if (task == null)
			{
				obj = null;
				goto IL_0099;
			}
			int num = 0;
			goto IL_0008;
			IL_0008:
			CActTaskConfig cActTaskConfig = default;
			RepeatedField<int> repeatedField = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					obj = ((CActTaskConfig)(cActTaskConfig)).SubTaskList;
					break;
				case 2:
					obj = null;
					break;
				default:
				{
					CActTaskConfig cActTaskConfig2 = ((ZoneActTaskDataItemMsg)(task)).TaskCfg;
					if (cActTaskConfig2 == null)
					{
						cActTaskConfig = cActTaskConfig2;
						num = 2;
					}
					else
					{
						cActTaskConfig = cActTaskConfig2;
						num = 1;
					}
					continue;
				}
				case 4:
					if (((RepeatedField<int>)(repeatedField)).Count <= 0)
					{
						goto IL_003e;
					}
					return repeatedField;
				case 3:
					{
						repeatedField = (RepeatedField<int>)obj2;
						if (repeatedField != null)
						{
							num = 4;
							continue;
						}
						goto IL_003e;
					}
					IL_003e:
					return null;
				}
				break;
			}
			goto IL_0099;
			IL_0099:
			obj2 = obj;
			num = 3;
			goto IL_0008;
		}

		private static IList<int> GetSlotArgs(ZoneActTaskDataItemMsg task)
		{
			int num;
			if (task != null)
			{
				num = 3;
				goto IL_0008;
			}
			object obj = null;
			goto IL_0090;
			IL_0008:
			RepeatedField<int> repeatedField = default;
			object obj2 = default;
			CActTaskConfig cActTaskConfig2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					obj = null;
					break;
				case 0:
					if (((RepeatedField<int>)(repeatedField)).Count < 2)
					{
						goto IL_0024;
					}
					return repeatedField;
				case 1:
					repeatedField = (RepeatedField<int>)obj2;
					if (repeatedField != null)
					{
						num = 0;
						continue;
					}
					goto IL_0024;
				case 2:
					obj = ((CActTaskConfig)(cActTaskConfig2)).ExtraArgs;
					break;
				default:
					{
						CActTaskConfig cActTaskConfig = ((ZoneActTaskDataItemMsg)(task)).TaskCfg;
						if (cActTaskConfig == null)
						{
							cActTaskConfig2 = cActTaskConfig;
							num = 4;
						}
						else
						{
							cActTaskConfig2 = cActTaskConfig;
							num = 2;
						}
						continue;
					}
					IL_0024:
					return null;
				}
				break;
			}
			goto IL_0090;
			IL_0090:
			obj2 = obj;
			num = 1;
			goto IL_0008;
		}

		private static int CountCompletedSubTasks(ZoneActClientDetailInfo detail, IList<int> subTasks, int unlockDay)
		{
			switch (0)
			{
			default:
			{
				int num = 0;
				using IEnumerator<int> enumerator = subTasks.GetEnumerator();
				RepeatedField<int> repeatedField = default;
				int current = default;
				CActTaskConfig cActTaskConfig = default;
				object obj2 = default;
				while (true)
				{
					int num2 = 8;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 2:
							if (((RepeatedField<int>)(repeatedField))[(ExprUtility.Multiply((-1691519837), (0)))] > unlockDay)
							{
								break;
							}
							goto IL_00a0;
						case 8:
							if (enumerator.MoveNext())
							{
								num2 = 0;
								continue;
							}
							return num;
						case 1:
							num += 1;
							break;
						case 3:
							if (((RepeatedField<int>)(repeatedField))[(0)] >= ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 2;
								continue;
							}
							break;
						default:
						{
							current = enumerator.Current;
							CActTaskConfig cActTaskConfig2 = NewSevenGuideActivityDataHelper.FindTaskCfg((ZoneActClientDetailInfo)(detail), (current));
							if (cActTaskConfig2 == null)
							{
								cActTaskConfig = cActTaskConfig2;
								num2 = 5;
							}
							else
							{
								cActTaskConfig = cActTaskConfig2;
								num2 = 7;
							}
							continue;
						}
						case 4:
							repeatedField = (RepeatedField<int>)obj2;
							if (unlockDay > 0 && repeatedField != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_00a0;
						case 7:
							obj = ((CActTaskConfig)(cActTaskConfig)).ExtraArgs;
							goto IL_01d1;
						case 5:
							obj = null;
							goto IL_01d1;
						case 6:
							if (((RepeatedField<int>)(repeatedField)).Count > 0)
							{
								num2 = 3;
								continue;
							}
							goto IL_00a0;
						case 9:
							{
								if (NewSevenGuideActivityDataHelper.IsTaskDone((ZoneActClientDetailInfo)(detail), (current)))
								{
									num2 = 1;
									continue;
								}
								break;
							}
							IL_01d1:
							obj2 = obj;
							num2 = 4;
							continue;
							IL_00a0:
							num2 = 9;
							continue;
						}
						break;
					}
				}
			}
			}
		}
	}
}
