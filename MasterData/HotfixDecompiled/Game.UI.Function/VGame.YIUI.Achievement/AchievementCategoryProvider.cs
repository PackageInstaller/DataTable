namespace VGame.YIUI.Achievement
{
	public static class AchievementCategoryProvider
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<AchievementCategory> <>9__0_0;

			internal int <GetOrdered>b__0_0(AchievementCategory a, AchievementCategory b)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return a.Order.CompareTo(b.Order);
					default:
						num = ((a.Order == b.Order) ? 2 : 0);
						break;
					case 2:
					{
						int showType = (int)a.ShowType;
						return showType.CompareTo((int)b.ShowType);
					}
					}
				}
			}
		}

		public static List<AchievementCategory> GetOrdered()
		{
			switch (0)
			{
			default:
			{
				List<AchievementCategory> list = new List<AchievementCategory>();
				List<CAchievementCategory>.Enumerator enumerator = ((TbAchievementCategory)(((Tables)(CfgManager.tables)).TbAchievementCategory)).DataList.GetEnumerator();
				int num;
				try
				{
					while (true)
					{
						IL_00c7:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0050;
							}
							CAchievementCategory current = enumerator.Current;
							AchievementCategory item = new AchievementCategory
							{
								ShowType = ((CAchievementCategory)(current)).ShowType,
								DisplayName = ((CAchievementCategory)(current)).Name,
								RedDotKey = (int)((CAchievementCategory)(current)).RedDotKey,
								Order = ((CAchievementCategory)(current)).Order
							};
							list.Add(item);
							goto IL_00c7;
							continue;
							end_IL_0050:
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
				num = 2;
				Comparison<AchievementCategory> comparison = default;
				List<AchievementCategory> list2 = default;
				while (true)
				{
					List<AchievementCategory> list3;
					Comparison<AchievementCategory> comparison2;
					switch (num)
					{
					default:
						list3 = list;
						comparison2 = <>c.<>9__0_0;
						if (comparison2 == null)
						{
							comparison = comparison2;
							list2 = list3;
							num = 1;
							break;
						}
						goto IL_0162;
					case 1:
						list3 = list2;
						comparison2 = (<>c.<>9__0_0 = (AchievementCategory a, AchievementCategory b) =>
						{
							int num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 0:
									return a.Order.CompareTo(b.Order);
								default:
									num2 = ((a.Order == b.Order) ? 2 : 0);
									break;
								case 2:
								{
									int showType = (int)a.ShowType;
									return showType.CompareTo((int)b.ShowType);
								}
								}
							}
						});
						goto IL_0162;
					case 0:
						{
							list2.Sort(comparison);
							return list;
						}
						IL_0162:
						comparison = comparison2;
						list2 = list3;
						num = 0;
						break;
					}
				}
			}
			}
		}

		public static int GetRedDotKey(EShowType showType)
		{
			int num = 1;
			CAchievementCategory value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((TbAchievementCategory)(((Tables)(CfgManager.tables)).TbAchievementCategory)).DataMap.TryGetValue(showType, out value))
					{
						return -1;
					}
					break;
				case 0:
					return (int)((CAchievementCategory)(value)).RedDotKey;
				}
				num = 0;
			}
		}

		public static bool TryGet(List<AchievementCategory> categories, EShowType showType, out AchievementCategory category)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00aa;
				case 1:
					category = categories[num2];
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((num2 < categories.Count) ? 2 : 4);
					break;
				case 2:
					num = ((categories[num2].ShowType == showType) ? 1 : 5);
					break;
				default:
					num2 = 0;
					goto IL_00aa;
				case 4:
					{
						category = null;
						return (byte)(0) != 0;
					}
					IL_00aa:
					num = 3;
					break;
				}
			}
		}
	}
}
