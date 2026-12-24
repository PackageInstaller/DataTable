namespace VGame.YIUI.ActivityCenter
{
	public static class SevenLoginDataHelper
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<SevenLoginDayData> <>9__0_0;

			internal int <Build>b__0_0(SevenLoginDayData a, SevenLoginDayData b)
			{
				return a.TaskId.CompareTo(b.TaskId);
			}
		}

		public static List<SevenLoginDayData> Build(ZoneActClientDetailInfo detail)
		{
			int num = 3;
			List<SevenLoginDayData> list8 = default;
			RepeatedField<ZoneActTaskDataItemMsg> repeatedField = default;
			object obj3 = default;
			CActTaskConfig cActTaskConfig = default;
			List<SevenLoginDayData> list3 = default;
			SevenLoginDayData sevenLoginDayData6 = default;
			SevenLoginDayData sevenLoginDayData5 = default;
			int itemId = default;
			Cfg.Act.Reward reward = default;
			SevenLoginDayData sevenLoginDayData10 = default;
			SevenLoginDayData sevenLoginDayData8 = default;
			List<SevenLoginDayData> list5 = default;
			object obj2 = default;
			ZoneActTaskDataItemMsg current = default;
			SevenLoginDayData sevenLoginDayData4 = default;
			SevenLoginDayData sevenLoginDayData2 = default;
			List<SevenLoginDayData> list2 = default;
			int num4 = default;
			SevenLoginDayData sevenLoginDayData13 = default;
			SevenLoginDayData sevenLoginDayData14 = default;
			List<SevenLoginDayData> list9 = default;
			int num5 = default;
			List<SevenLoginDayData> list12 = default;
			Comparison<SevenLoginDayData> comparison2 = default;
			while (true)
			{
				object obj4;
				switch (num)
				{
				default:
					list8 = new List<SevenLoginDayData>();
					if (detail == null)
					{
						obj4 = null;
						goto IL_0060;
					}
					num = 0;
					break;
				case 0:
					obj4 = ((ZoneActClientDetailInfo)(detail)).TaskList;
					goto IL_0060;
				case 2:
					repeatedField = (RepeatedField<ZoneActTaskDataItemMsg>)obj3;
					if (repeatedField == null)
					{
						return list8;
					}
					num = 1;
					break;
				case 1:
					{
						using (IEnumerator<ZoneActTaskDataItemMsg> enumerator = repeatedField.GetEnumerator())
						{
							while (true)
							{
								IL_01da:
								num = 3;
								while (true)
								{
									object obj;
									List<SevenLoginDayData> list4;
									SevenLoginDayData sevenLoginDayData7;
									SevenLoginDayData sevenLoginDayData9;
									int num3;
									List<SevenLoginDayData> list;
									SevenLoginDayData sevenLoginDayData;
									SevenLoginDayData sevenLoginDayData3;
									int num2;
									switch (num)
									{
									case 9:
										obj = ((RepeatedField<Cfg.Act.Reward>)(((CActTaskConfig)(cActTaskConfig)).RewardList))[(0)];
										goto IL_022e;
									case 6:
									{
										List<SevenLoginDayData> list6 = list3;
										SevenLoginDayData sevenLoginDayData11 = sevenLoginDayData6;
										sevenLoginDayData5.ItemId = itemId;
										if (reward == null)
										{
											sevenLoginDayData10 = sevenLoginDayData11;
											sevenLoginDayData8 = sevenLoginDayData11;
											list5 = list6;
											num = 4;
										}
										else
										{
											sevenLoginDayData10 = sevenLoginDayData11;
											sevenLoginDayData8 = sevenLoginDayData11;
											list5 = list6;
											num = 5;
										}
										continue;
									}
									case 8:
									{
										reward = (Cfg.Act.Reward)obj2;
										List<SevenLoginDayData> list7 = list8;
										SevenLoginDayData sevenLoginDayData12 = new SevenLoginDayData
										{
											TaskId = ((ZoneActTaskDataItemMsg)(current)).TaskId
										};
										if (reward == null)
										{
											sevenLoginDayData4 = sevenLoginDayData12;
											sevenLoginDayData2 = sevenLoginDayData12;
											list2 = list7;
											num = 7;
										}
										else
										{
											sevenLoginDayData4 = sevenLoginDayData12;
											sevenLoginDayData2 = sevenLoginDayData12;
											list2 = list7;
											num = 1;
										}
										continue;
									}
									default:
										current = enumerator.Current;
										cActTaskConfig = ((ZoneActTaskDataItemMsg)(current)).TaskCfg;
										if (cActTaskConfig != null)
										{
											num = 0;
											continue;
										}
										goto IL_022b;
									case 0:
										if (((RepeatedField<Cfg.Act.Reward>)(((CActTaskConfig)(cActTaskConfig)).RewardList)).Count <= 0)
										{
											goto IL_022b;
										}
										num = 9;
										continue;
									case 5:
										list4 = list5;
										sevenLoginDayData7 = sevenLoginDayData8;
										sevenLoginDayData9 = sevenLoginDayData10;
										num3 = ((Cfg.Act.Reward)(reward)).Count;
										break;
									case 2:
										goto IL_0195;
									case 4:
										list4 = list5;
										sevenLoginDayData7 = sevenLoginDayData8;
										sevenLoginDayData9 = sevenLoginDayData10;
										num3 = ExprUtility.Multiply((-1691519837), (0));
										break;
									case 1:
										list = list2;
										sevenLoginDayData = sevenLoginDayData2;
										sevenLoginDayData3 = sevenLoginDayData4;
										num2 = ((Cfg.Act.Reward)(reward)).ItemId;
										goto IL_0260;
									case 3:
										if (enumerator.MoveNext())
										{
											num = 10;
											continue;
										}
										goto end_IL_007e;
									case 7:
										{
											list = list2;
											sevenLoginDayData = sevenLoginDayData2;
											sevenLoginDayData3 = sevenLoginDayData4;
											num2 = 0;
											goto IL_0260;
										}
										IL_0260:
										itemId = num2;
										sevenLoginDayData5 = sevenLoginDayData3;
										sevenLoginDayData6 = sevenLoginDayData;
										list3 = list;
										num = 6;
										continue;
										IL_022e:
										obj2 = obj;
										num = 8;
										continue;
										IL_022b:
										obj = null;
										goto IL_022e;
									}
									num4 = num3;
									sevenLoginDayData13 = sevenLoginDayData9;
									sevenLoginDayData14 = sevenLoginDayData7;
									list9 = list4;
									num = 2;
									continue;
									IL_0195:
									List<SevenLoginDayData> list10 = list9;
									SevenLoginDayData sevenLoginDayData15 = sevenLoginDayData14;
									sevenLoginDayData13.ItemCount = num4;
									sevenLoginDayData15.State = (EnumComRewardStatus)((ZoneActTaskDataItemMsg)(current)).Status;
									list10.Add(sevenLoginDayData15);
									goto IL_01da;
									continue;
									end_IL_007e:
									break;
								}
								break;
							}
						}
						num = 1;
						while (true)
						{
							List<SevenLoginDayData> list11;
							Comparison<SevenLoginDayData> comparison;
							switch (num)
							{
							case 4:
								if (num5 < list8.Count)
								{
									num = 2;
									continue;
								}
								return list8;
							case 3:
								list11 = list12;
								comparison = (<>c.<>9__0_0 = (SevenLoginDayData a, SevenLoginDayData b) => a.TaskId.CompareTo(b.TaskId));
								break;
							case 0:
								list12.Sort(comparison2);
								num5 = 0;
								goto IL_02fb;
							case 2:
								list8[num5].Day = ExprUtility.Add((num5), (1));
								num5 = ExprUtility.Add((num5), (1));
								goto IL_02fb;
							default:
								{
									list11 = list8;
									comparison = <>c.<>9__0_0;
									if (comparison == null)
									{
										comparison2 = comparison;
										list12 = list11;
										num = 3;
										continue;
									}
									break;
								}
								IL_02fb:
								num = 4;
								continue;
							}
							comparison2 = comparison;
							list12 = list11;
							num = 0;
						}
					}
					IL_0060:
					obj3 = obj4;
					num = 2;
					break;
				}
			}
		}
	}
}
