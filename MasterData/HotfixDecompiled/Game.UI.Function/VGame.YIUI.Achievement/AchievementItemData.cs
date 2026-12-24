namespace VGame.YIUI.Achievement
{
	public class AchievementItemData
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<AchievementItemData> <>9__7_0;

			internal int <SortForDisplay>b__7_0(AchievementItemData a, AchievementItemData b)
			{
				int num = 3;
				int num2 = default;
				int num3 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						num = ((a.Order != b.Order) ? 0 : 4);
						continue;
					case 0:
						return a.Order.CompareTo(b.Order);
					case 2:
						return num2.CompareTo(num3);
					case 4:
						return a.AchievementID.CompareTo(b.AchievementID);
					}
					num2 = AchievementItemData.GetSortPriority((AchievementItemData)(a));
					num3 = AchievementItemData.GetSortPriority((AchievementItemData)(b));
					num = ((num2 == num3) ? 1 : 2);
				}
			}
		}

		public int AchievementID;

		public int Order;

		public string CompleteTime;

		public int CurrentProgress;

		public AchievementItemStatus Status;

		public void ApplyServerInfo(ZoneAchievementInfo info)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(((ZoneAchievementInfo)(info)).FinishTime).ToOffset(TimeSpan.FromHours(249066162));
					CompleteTime = ZString.Format((string)("{0}.{1}.{2}"), (dateTimeOffset.Year), (dateTimeOffset.Month), (dateTimeOffset.Day));
					return;
				}
				default:
					AchievementID = ((ZoneAchievementInfo)(info)).AchieveId;
					CurrentProgress = ((ZoneAchievementInfo)(info)).Progress;
					Status = (AchievementItemStatus)((ZoneAchievementInfo)(info)).State;
					num = ((((ZoneAchievementInfo)(info)).FinishTime > ExprUtility.Multiply((-1691519837), (0))) ? 0 : 2);
					break;
				case 2:
					CompleteTime = string.Empty;
					return;
				}
			}
		}

		public static bool HasClaimableReward(int achievementId)
		{
			int num = 7;
			cfg.TaskConf.CTaskData cTaskData = default;
			List<cfg.TaskConf.Reward> list = default;
			CAchievement cAchievement2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					obj2 = null;
					goto IL_00f2;
				case 4:
					obj2 = ((cfg.TaskConf.CTaskData)(cTaskData)).RewardList;
					goto IL_00f2;
				case 3:
					return list.Count > ExprUtility.Multiply((-1691519837), (0));
				case 2:
				{
					cfg.TaskConf.CTaskData cTaskData2 = ((CAchievement)(cAchievement2)).TaskID_Ref;
					if (cTaskData2 == null)
					{
						cTaskData = cTaskData2;
						num = 1;
					}
					else
					{
						cTaskData = cTaskData2;
						num = 4;
					}
					break;
				}
				case 0:
					obj2 = null;
					goto IL_00f2;
				default:
				{
					CAchievement cAchievement = ((TbAchievement)(((Tables)(CfgManager.tables)).TbAchievement)).GetOrDefault((achievementId));
					if (cAchievement == null)
					{
						cAchievement2 = cAchievement;
						num = 0;
					}
					else
					{
						cAchievement2 = cAchievement;
						num = 2;
					}
					break;
				}
				case 5:
					list = (List<cfg.TaskConf.Reward>)obj;
					num = ((list != null) ? 3 : 6);
					break;
				case 6:
					{
						return (byte)(0) != 0;
					}
					IL_00f2:
					obj = obj2;
					num = 5;
					break;
				}
			}
		}

		public static void SortForDisplay(List<AchievementItemData> list)
		{
			int num = 1;
			List<AchievementItemData> list2 = default;
			Comparison<AchievementItemData> comparison = default;
			while (true)
			{
				List<AchievementItemData> list3;
				Comparison<AchievementItemData> comparison2;
				switch (num)
				{
				case 0:
					list3 = list2;
					comparison2 = (<>c.<>9__7_0 = (AchievementItemData a, AchievementItemData b) =>
					{
						int num2 = 3;
						int num3 = default;
						int num4 = default;
						while (true)
						{
							switch (num2)
							{
							default:
								num3 = AchievementItemData.GetSortPriority((AchievementItemData)(a));
								num4 = AchievementItemData.GetSortPriority((AchievementItemData)(b));
								num2 = ((num3 == num4) ? 1 : 2);
								break;
							case 1:
								num2 = ((a.Order != b.Order) ? 0 : 4);
								break;
							case 0:
								return a.Order.CompareTo(b.Order);
							case 2:
								return num3.CompareTo(num4);
							case 4:
								return a.AchievementID.CompareTo(b.AchievementID);
							}
						}
					});
					goto IL_0052;
				default:
					list3 = list;
					comparison2 = <>c.<>9__7_0;
					if (comparison2 == null)
					{
						comparison = comparison2;
						list2 = list3;
						num = 0;
						break;
					}
					goto IL_0052;
				case 2:
					{
						list2.Sort(comparison);
						return;
					}
					IL_0052:
					comparison = comparison2;
					list2 = list3;
					num = 2;
					break;
				}
			}
		}

		private static int GetSortPriority(AchievementItemData data)
		{
						goto __obf_state_1133_default;
			__obf_state_1133_2:
				if (data.Status != (AchievementItemStatus)2)
				{
					goto __obf_state_1133_4;
				}
				goto IL_0026;
			__obf_state_1133_4:
				if (data.Status == (AchievementItemStatus)(1))
				{
					goto IL_0026;
				}
				return 2;
			__obf_state_1133_default:
				if (data.Status == (AchievementItemStatus)(1))
				{
					goto __obf_state_1133_3;
				}
				goto IL_00b9;
			__obf_state_1133_5:
				return 0;
			__obf_state_1133_3:
				if (AchievementItemData.HasClaimableReward((data.AchievementID)))
				{
					goto __obf_state_1133_5;
				}
				goto IL_00b9;
			__obf_state_1133_1:
				{
					return 1;
				}
			IL_0026:
				goto __obf_state_1133_1;
			IL_00b9:
				goto __obf_state_1133_2;


		}
	}
}
