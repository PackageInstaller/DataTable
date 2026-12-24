namespace VGame.YIUI.ActivityCenter
{
	public static class DailyActivityDataHelper
	{
		public static void Build(int actId, ZoneActClientDetailInfo detail, List<DailyActivityTaskData> dst)
		{
			RepeatedField<ZoneActTaskDataItemMsg> repeatedField = default;
			object obj = default;
			ZoneActTaskDataItemMsg current = default;
			DailyActivityTaskData dailyActivityTaskData = default;
			int num4 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					repeatedField = (RepeatedField<ZoneActTaskDataItemMsg>)obj;
					if (repeatedField == null)
					{
						return;
					}
					num = 1;
					break;
				default:
					dst.Clear();
					if (detail != null)
					{
						num = 3;
						break;
					}
					obj2 = null;
					goto IL_005f;
				case 3:
					obj2 = ((ZoneActClientDetailInfo)(detail)).TaskList;
					goto IL_005f;
				case 1:
					{
						int num2 = ExprUtility.Multiply((-1691519837), (0));
						using (IEnumerator<ZoneActTaskDataItemMsg> enumerator = repeatedField.GetEnumerator())
						{
							while (true)
							{
								IL_0185:
								num = 6;
								while (true)
								{
									int num3;
									switch (num)
									{
									case 0:
										num3 = 0;
										break;
									case 3:
										num = ((((ZoneActTaskDataItemMsg)(current)).TaskCfg == null) ? 0 : 5);
										continue;
									default:
										current = enumerator.Current;
										dailyActivityTaskData = new DailyActivityTaskData
										{
											TaskId = ((ZoneActTaskDataItemMsg)(current)).TaskId,
											Progress = ((ZoneActTaskDataItemMsg)(current)).Progress,
											State = (EnumComRewardStatus)((ZoneActTaskDataItemMsg)(current)).Status
										};
										if (!DailyActivityDataHelper.FillFromServerCfg((ZoneActTaskDataItemMsg)(current), (DailyActivityTaskData)(dailyActivityTaskData)))
										{
											num = 1;
											continue;
										}
										goto IL_015d;
									case 5:
										num3 = ((RepeatedField<int>)(((CActTaskConfig)(((ZoneActTaskDataItemMsg)(current)).TaskCfg)).SubTaskList)).Count;
										break;
									case 6:
										if (enumerator.MoveNext())
										{
											num = 4;
											continue;
										}
										goto end_IL_008f;
									case 1:
										num2 = ExprUtility.Add((num2), (1));
										goto IL_015d;
									case 2:
										goto IL_01aa;
										IL_015d:
										num = 3;
										continue;
									}
									num4 = num3;
									num = 2;
									continue;
									IL_01aa:
									int num5 = num4;
									dailyActivityTaskData.Target = DailyActivityDataHelper.ResolveTarget((((ZoneActTaskDataItemMsg)(current)).MaxProgress), (dailyActivityTaskData.Progress), (num5));
									dst.Add(dailyActivityTaskData);
									goto IL_0185;
									continue;
									end_IL_008f:
									break;
								}
								break;
							}
						}
						num = 2;
												goto __obf_state_1108_0;
						__obf_state_1108_default:
							if (num2 > ExprUtility.Multiply((-1691519837), (0)))
							{
								goto __obf_state_1108_0;
							}
							goto IL_022f;
						__obf_state_1108_0:
							Log.LogWarning((string)("[Act][Daily] 任务配置缺失 actId={0} missing={1}/{2}"), (actId), (num2), (((RepeatedField<ZoneActTaskDataItemMsg>)(repeatedField)).Count));
							goto IL_022f;
						__obf_state_1108_1:
							{
								dst.Sort(CompareTask);
								return;
							}
						IL_022f:
							goto __obf_state_1108_1;


					}
					IL_005f:
					obj = obj2;
					num = 2;
					break;
				}
			}
		}

		private static int CompareTask(DailyActivityTaskData a, DailyActivityTaskData b)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return num2.CompareTo(num3);
				case 0:
					return a.TaskId.CompareTo(b.TaskId);
				}
				num2 = DailyActivityDataHelper.SortRank((EnumComRewardStatus)((int)a.State));
				num3 = DailyActivityDataHelper.SortRank((EnumComRewardStatus)((int)b.State));
				num = ((num2 == num3) ? 0 : 1);
			}
		}

		private static int SortRank(EnumComRewardStatus state)
		{
			int num = ((state == EnumComRewardStatus.ERewardStatusLocked) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					return ExprUtility.Xor((-2097817526), (-2097817525));
				case 1:
					return 0;
				}
				if (state == (EnumComRewardStatus)(1))
				{
					num = 1;
					continue;
				}
				return 2;
			}
		}

		private static bool FillFromServerCfg(ZoneActTaskDataItemMsg task, DailyActivityTaskData data)
		{
			int num = 0;
			DailyActivityTaskData dailyActivityTaskData = default;
			CActTaskConfig cActTaskConfig = default;
			object title = default;
			DailyActivityTaskData dailyActivityTaskData3 = default;
			object icon = default;
			while (true)
			{
				DailyActivityTaskData dailyActivityTaskData4;
				string text2;
				DailyActivityTaskData dailyActivityTaskData2;
				string text;
				switch (num)
				{
				case 1:
					dailyActivityTaskData4 = dailyActivityTaskData;
					text2 = string.Empty;
					goto IL_00ec;
				case 6:
					data.Title = string.Empty;
					data.Icon = string.Empty;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					dailyActivityTaskData2 = data;
					text = ((CActTaskConfig)(cActTaskConfig)).Title;
					if (text == null)
					{
						title = text;
						dailyActivityTaskData3 = dailyActivityTaskData2;
						num = 5;
						break;
					}
					goto IL_00d0;
				case 3:
					dailyActivityTaskData3.Title = (string)title;
					dailyActivityTaskData4 = data;
					text2 = ((CActTaskConfig)(cActTaskConfig)).Icon;
					if (text2 == null)
					{
						icon = text2;
						dailyActivityTaskData = dailyActivityTaskData4;
						num = 1;
						break;
					}
					goto IL_00ec;
				default:
					cActTaskConfig = ((ZoneActTaskDataItemMsg)(task)).TaskCfg;
					num = ((cActTaskConfig == null) ? 6 : 4);
					break;
				case 5:
					dailyActivityTaskData2 = dailyActivityTaskData3;
					text = string.Empty;
					goto IL_00d0;
				case 2:
					{
						dailyActivityTaskData.Icon = (string)icon;
						data.JumpId = DailyActivityDataHelper.ParseJump((string)(((CActTaskConfig)(cActTaskConfig)).ClientJump));
						DailyActivityDataHelper.FillRewards((DailyActivityTaskData)(data), (IList<Cfg.Act.Reward>)(((CActTaskConfig)(cActTaskConfig)).RewardList));
						return (byte)(1) != 0;
					}
					IL_00d0:
					title = text;
					dailyActivityTaskData3 = dailyActivityTaskData2;
					num = 3;
					break;
					IL_00ec:
					icon = text2;
					dailyActivityTaskData = dailyActivityTaskData4;
					num = 2;
					break;
				}
			}
		}

		private static void FillRewards(DailyActivityTaskData data, IList<Cfg.Act.Reward> rewards)
		{
			if (rewards == null)
			{
				return;
			}
			int num2 = default;
			Cfg.Act.Reward reward = default;
						goto __obf_state_1109_default;
			__obf_state_1109_4:
				num2 += 1;
				goto IL_00d6;
			__obf_state_1109_0:
				data.RewardItemIds[num2] = ((Cfg.Act.Reward)(reward)).ItemId;
				data.RewardCounts[num2] = ((Cfg.Act.Reward)(reward)).Count;
				goto IL_0074;
			__obf_state_1109_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00d6;
			__obf_state_1109_2:
				if (num2 < rewards.Count)
				{
					goto __obf_state_1109_3;
				}
				return;
			__obf_state_1109_3:
				if (num2 < data.RewardItemIds.Length)
				{
					goto __obf_state_1109_5;
				}
				return;
			__obf_state_1109_5:
				{
					reward = rewards[num2];
					if (reward != null)
					{
						goto __obf_state_1109_0;
					}
					goto IL_0074;
				}
			IL_0074:
				goto __obf_state_1109_4;
			IL_00d6:
				goto __obf_state_1109_2;


		}

		private static int ParseJump(string jump)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				}
				if (!int.TryParse(jump, out var result))
				{
					num = 1;
					continue;
				}
				return result;
			}
		}

		private static int ResolveTarget(int maxProgress, int progress, int subTaskCount)
		{
						goto __obf_state_1110_default;
			__obf_state_1110_2:
				if (subTaskCount <= 0)
				{
					goto __obf_state_1110_1;
				}
				return subTaskCount;
			__obf_state_1110_default:
				if (maxProgress <= 0)
				{
					goto __obf_state_1110_2;
				}
				return maxProgress;
			__obf_state_1110_1:
				return Math.Max(progress, 1);


		}
	}
}
