namespace VGame.YIUI.ActivityCenter
{
	internal sealed class ActivityCrossDayRule : IActivityRefreshRule
	{
		private const long OneDaySeconds = 86400L;

		private const long ServerUtcOffsetSeconds = 28800L;

		private readonly Dictionary<long, ActivityCrossDayWatcher> m_Watchers = new Dictionary<long, ActivityCrossDayWatcher>();

		private readonly HashSet<long> m_NeedKeys = new HashSet<long>();

		private readonly List<long> m_RecycleKeys = new List<long>();

		private readonly System.Action m_OnExpired;

		public ActivityCrossDayRule(System.Action onExpired)
		{
			m_OnExpired = onExpired;
		}

		public unsafe void Sync(List<ActivityData> activities)
		{
			switch (0)
			{
			default:
			{
				((HashSet<long>)(m_NeedKeys)).Clear();
				((ActivityCrossDayRule)(this)).CollectKeys((List<ActivityData>)(activities));
				m_RecycleKeys.Clear();
				Dictionary<long, ActivityCrossDayWatcher>.Enumerator enumerator = m_Watchers.GetEnumerator();
				int num;
				try
				{
					KeyValuePair<long, ActivityCrossDayWatcher> current = default;
					while (true)
					{
						IL_006e:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								m_RecycleKeys.Add(current.Key);
								break;
							default:
								current = enumerator.Current;
								if (!((HashSet<long>)(m_NeedKeys)).Contains((current.Key)))
								{
									num = 2;
									continue;
								}
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_0059;
							}
							goto IL_006e;
							continue;
							end_IL_0059:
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
				num = 0;
				int num3 = default;
				long num2 = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						num = ((num3 < m_RecycleKeys.Count) ? 1 : 3);
						break;
					default:
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0144;
					case 1:
					{
						long key = m_RecycleKeys[num3];
						((ActivityCrossDayWatcher)(m_Watchers[key])).Stop();
						m_Watchers.Remove(key);
						num3 += 1;
						goto IL_0144;
					}
					case 3:
						{
							HashSet<long>.Enumerator enumerator2 = m_NeedKeys.GetEnumerator();
							try
							{
								while (true)
								{
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 0:
											if (!((HashSet<long>.Enumerator*)((nint)(&enumerator2)))->MoveNext())
											{
												return;
											}
											num = 1;
											continue;
										default:
											num2 = ((HashSet<long>.Enumerator*)((nint)(&enumerator2)))->Current;
											if (!m_Watchers.ContainsKey(num2))
											{
												num = 2;
												continue;
											}
											break;
										case 2:
										{
											ActivityCrossDayWatcher activityCrossDayWatcher = new ActivityCrossDayWatcher();
											((ActivityCrossDayWatcher)(activityCrossDayWatcher)).Start((num2), (System.Action)(m_OnExpired));
											m_Watchers[num2] = activityCrossDayWatcher;
											break;
										}
										}
										break;
									}
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
						}
						IL_0144:
						num = 2;
						break;
					}
				}
			}
			}
		}

		public void Release()
		{
			switch (0)
			{
			}
			Dictionary<long, ActivityCrossDayWatcher>.Enumerator enumerator = m_Watchers.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0048:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							goto end_IL_002e;
						}
						((ActivityCrossDayWatcher)(enumerator.Current.Value)).Stop();
						goto IL_0048;
						continue;
						end_IL_002e:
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
			switch (0)
			{
			}
			m_Watchers.Clear();
			((HashSet<long>)(m_NeedKeys)).Clear();
		}

		private unsafe void CollectKeys(List<ActivityData> activities)
		{
			if (activities == null)
			{
				return;
			}
			int num = 3;
			int num3 = default;
			CActConfig cActConfig = default;
			long? num4 = default;
			long? num6 = default;
			bool flag = default;
			long num2 = default;
			while (true)
			{
				long? num5;
				switch (num)
				{
				case 0:
				{
					CActConfig cfg = activities[num3].Cfg;
					if (cfg == null)
					{
						cActConfig = cfg;
						num = 8;
					}
					else
					{
						cActConfig = cfg;
						num = 4;
					}
					continue;
				}
				case 1:
					num4 = num6;
					if (num4.HasValue)
					{
						num = 10;
						continue;
					}
					goto IL_00f8;
				case 5:
					if (num3 >= activities.Count)
					{
						return;
					}
					num = 0;
					continue;
				case 4:
					num5 = ((CActConfig)(cActConfig)).CrossDayRefreshTime;
					break;
				case 7:
					((HashSet<long>)(m_NeedKeys)).Add((ExprUtility.Rem((num4.Value), (86400))));
					goto IL_00df;
				default:
					if (activities.Count != 0)
					{
						num = 2;
						continue;
					}
					return;
				case 8:
					num5 = null;
					break;
				case 9:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0114;
				case 10:
					if (num4.Value > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 7;
						continue;
					}
					goto IL_00f8;
				case 2:
					flag = ActivityCrossDayRule.TryGetDailyClearSeconds(out num2);
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0114;
				case 6:
					{
						((HashSet<long>)(m_NeedKeys)).Add((num2));
						goto IL_00df;
					}
					IL_00df:
					num = 9;
					continue;
					IL_0114:
					num = 5;
					continue;
					IL_00f8:
					if (flag)
					{
						num = 6;
						continue;
					}
					goto IL_00df;
				}
				num6 = num5;
				num = 1;
			}
		}

		private static bool TryGetDailyClearSeconds(out long timeOfDaySeconds)
		{
			int num = 0;
			int num3 = default;
			PlayerComponent playerComponent = default;
			int num4 = default;
			Scene clientScene = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num3 = ((PlayerComponent)(playerComponent)).DailyClearHour;
					num4 = ((PlayerComponent)(playerComponent)).DailyClearMin;
					if (num3 >= 0)
					{
						num = 6;
						break;
					}
					goto IL_0172;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					playerComponent = ((Entity)(clientScene)).PlayerComp();
					if (playerComponent != null)
					{
						num = 2;
						break;
					}
					goto IL_0166;
				case 10:
					if (num4 <= ExprUtility.Xor((2100353460), (2100353423)))
					{
						num = 7;
						break;
					}
					goto IL_0172;
				default:
					timeOfDaySeconds = 0;
					clientScene = YIUIComponent.ClientScene;
					num = ((clientScene == null) ? 9 : 1);
					break;
				case 6:
					if (num3 <= 23)
					{
						num = 5;
						break;
					}
					goto IL_0172;
				case 9:
					return (byte)(0) != 0;
				case 5:
					if (num4 >= 0)
					{
						num = 10;
						break;
					}
					goto IL_0172;
				case 2:
					if (((PlayerComponent)(playerComponent)).HasDailyClearCfg)
					{
						num = 3;
						break;
					}
					goto IL_0166;
				case 7:
					{
						long num2 = ExprUtility.Add((ExprUtility.Multiply((num3), (3600))), ((long)num4 * (long)60));
						timeOfDaySeconds = ExprUtility.Add((num2 - (0x50753023 ^ 1349861539)), (86400)) % 86400;
						return (byte)(1) != 0;
					}
					IL_0172:
					num = 4;
					break;
					IL_0166:
					num = 8;
					break;
				}
			}
		}
	}
}
