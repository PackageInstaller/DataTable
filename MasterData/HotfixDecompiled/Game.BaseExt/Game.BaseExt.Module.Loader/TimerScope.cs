namespace Game.BaseExt.Module.Loader
{
	public struct TimerScope : IDisposable
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<(string name, long elapsed)> <>9__20_0;

			internal int <ShowMergedTop100>b__20_0((string name, long elapsed) a, (string name, long elapsed) b)
			{
				return b.elapsed.CompareTo(a.elapsed);
			}
		}

		private static readonly Dictionary<string, List<(string name, long elapsed)>> m_TopElapsedDict = new Dictionary<string, List<(string, long)>>();

		private static SpinLock s_Lock = new SpinLock((byte)(0) != 0);

		private const string s_Prefix = "VGame.Load:Loading time <{0} = {1}ms>";

		private const string s_TopTag = "Top 100 Loading:";

		private const string s_DefaultSceneType = "Default";

		private const int m_Top = 100;

		private Stopwatch m_Watch;

		private string m_Name;

		private bool m_IsRecord;

		private static string s_SceneType = "";

		public static bool Probe;

		public static long ProbeTicks;

		private static int s_ProbeDepth;

		private static long s_ProbeOuterStart;

		private bool m_ProbeCounted;

		public static void ResetProbe()
		{
			ProbeTicks = ExprUtility.Multiply((-1691519837), (0));
			s_ProbeDepth = ExprUtility.Multiply((-1691519837), (0));
		}

		public static void SetSceneType(string sceneType)
		{
			s_SceneType = sceneType;
		}

		public static List<string> GetSceneTypes()
		{
			return ((IEnumerable<string>)(m_TopElapsedDict.Keys)).ToList();
		}

		public static string ShowTop100()
		{
			return TimerScope.ShowTop100((string)(TimerScope.GetSceneKey((string)(s_SceneType))));
		}

		public static string ShowTop100(string sceneType)
		{
			switch (0)
			{
			default:
			{
				bool lockTaken = (byte)(0) != 0;
				try
				{
					int num = 1;
					List<(string, long)> value = default;
					int num2 = default;
					StringBuilder stringBuilder = default;
					int num3 = default;
					while (true)
					{
						switch (num)
						{
						case 2:
							return "Top 100 Loading for [" + sceneType + "] is empty";
						default:
							s_Lock.Enter(ref lockTaken);
							if (m_TopElapsedDict.TryGetValue(sceneType, out value))
							{
								num = 3;
								break;
							}
							goto IL_0075;
						case 0:
						{
							(string, long) tuple = value[num2];
							stringBuilder.AppendLine($"{ExprUtility.Add((num2), (1))}. {tuple.Item1} = {tuple.Item2}ms");
							num2 += 1;
							goto IL_0174;
						}
						case 6:
							stringBuilder = new StringBuilder();
							stringBuilder.AppendLine("Top 100 Loading: [" + sceneType + "]");
							num3 = Math.Min(100, value.Count);
							num2 = 0;
							goto IL_0174;
						case 5:
							num = ((num2 >= num3) ? 4 : 0);
							break;
						case 3:
							if (value.Count != 0)
							{
								num = 6;
								break;
							}
							goto IL_0075;
						case 4:
							{
								string text = stringBuilder.ToString();
								Log.LogInfo((string)(text));
								return text;
							}
							IL_0075:
							num = 2;
							break;
							IL_0174:
							num = 5;
							break;
						}
					}
				}
				finally
				{
					if (lockTaken)
					{
						s_Lock.Exit();
					}
				}
			}
			}
		}

		public static string ShowMergedTop100()
		{
			switch (0)
			{
			default:
			{
				bool lockTaken = (byte)(0) != 0;
				try
				{
					int num = 2;
					int num2 = default;
					StringBuilder stringBuilder = default;
					List<(string, long)> list2 = default;
					Comparison<(string, long)> comparison = default;
					int num3 = default;
					while (true)
					{
						switch (num)
						{
						default:
							s_Lock.Enter(ref lockTaken);
							num = ((m_TopElapsedDict.Count == 0) ? 1 : 0);
							break;
						case 1:
							return "Top 100 Loading (merged) is empty";
						case 0:
						{
							List<(string, long)> list = new List<(string, long)>();
							Dictionary<string, List<(string, long)>>.Enumerator enumerator = m_TopElapsedDict.GetEnumerator();
							try
							{
								while (true)
								{
									switch (0)
									{
									default:
									{
										if (!enumerator.MoveNext())
										{
											break;
										}
										switch (0)
										{
										}
										List<(string, long)>.Enumerator enumerator2 = enumerator.Current.Value.GetEnumerator();
										try
										{
											while (true)
											{
												IL_00f8:
												num = 0;
												while (true)
												{
													switch (num)
													{
													case 0:
														if (enumerator2.MoveNext())
														{
															num = 1;
															continue;
														}
														goto end_IL_00dc;
													}
													(string, long) current = enumerator2.Current;
													list.Add(current);
													goto IL_00f8;
													continue;
													end_IL_00dc:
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
												((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										continue;
									}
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
							num = 1;
							while (true)
							{
								List<(string, long)> list3;
								Comparison<(string name, long elapsed)> comparison2;
								switch (num)
								{
								case 5:
								{
									(string, long) tuple = list[num2];
									stringBuilder.AppendLine($"{ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))))}. {tuple.Item1} = {tuple.Item2}ms");
									num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
									goto IL_025d;
								}
								case 7:
									list2.Sort(comparison);
									stringBuilder = new StringBuilder();
									stringBuilder.AppendLine("Top 100 Loading: [Merged All]");
									num3 = Math.Min(100, list.Count);
									num2 = 0;
									goto IL_025d;
								case 0:
									list3 = list;
									comparison2 = <>c.<>9__20_0;
									if (comparison2 == null)
									{
										comparison = comparison2;
										list2 = list3;
										num = 2;
										break;
									}
									goto IL_0335;
								case 2:
									list3 = list2;
									comparison2 = (<>c.<>9__20_0 = ((string name, long elapsed) a, (string name, long elapsed) b) => b.elapsed.CompareTo(a.elapsed));
									goto IL_0335;
								default:
									num = ((list.Count != 0) ? 0 : 4);
									break;
								case 6:
									num = ((num2 < num3) ? 5 : 3);
									break;
								case 4:
									return "Top 100 Loading (merged) is empty";
								case 3:
									{
										string text = stringBuilder.ToString();
										Log.LogInfo((string)(text));
										return text;
									}
									IL_025d:
									num = 6;
									break;
									IL_0335:
									comparison = comparison2;
									list2 = list3;
									num = 7;
									break;
								}
							}
						}
						}
					}
				}
				finally
				{
					if (lockTaken)
					{
						s_Lock.Exit();
					}
				}
			}
			}
		}

		public static void Clear()
		{
			switch (0)
			{
			}
			bool lockTaken = (byte)(0) != 0;
			try
			{
				switch (0)
				{
				default:
					s_Lock.Enter(ref lockTaken);
					m_TopElapsedDict.Clear();
					break;
				}
			}
			finally
			{
				if (lockTaken)
				{
					s_Lock.Exit();
				}
			}
			switch (0)
			{
			}
			Log.LogInfo((string)("Top 100 Loading cleared"));
		}

		public static void ClearScene(string sceneType)
		{
			switch (0)
			{
			}
			sceneType = TimerScope.GetSceneKey((string)(sceneType));
			bool lockTaken = (byte)(0) != 0;
			try
			{
				switch (0)
				{
				default:
					s_Lock.Enter(ref lockTaken);
					m_TopElapsedDict.Remove(sceneType);
					break;
				}
			}
			finally
			{
				if (lockTaken)
				{
					s_Lock.Exit();
				}
			}
			switch (0)
			{
			}
			Log.LogInfo((string)("Top 100 Loading for [" + sceneType + "] cleared"));
		}

		private static string GetSceneKey(string sceneType)
		{
			switch (0)
			{
			default:
				if (!string.IsNullOrEmpty(sceneType))
				{
					return sceneType;
				}
				return "Default";
			}
		}

		public TimerScope(string name)
		{
			int num = 6;
			ref TimerScope reference3 = default;
			ref TimerScope reference = default;
			int isRecord = default;
			while (true)
			{
				ref TimerScope reference2;
				int num2;
				switch (num)
				{
				case 5:
					if (!string.IsNullOrEmpty(m_Name))
					{
						if (s_ProbeDepth == 0)
						{
							num = 3;
							break;
						}
						goto IL_00c6;
					}
					return;
				case 3:
					s_ProbeOuterStart = Stopwatch.GetTimestamp();
					goto IL_00c6;
				case 4:
					s_ProbeDepth += 1;
					m_ProbeCounted = (byte)(1) != 0;
					return;
				default:
					m_Watch = null;
					m_Name = name;
					if (!string.IsNullOrEmpty(name))
					{
						reference3 = ref this;
						num = 7;
					}
					else
					{
						reference3 = ref this;
						num = 1;
					}
					break;
				case 1:
					reference2 = ref reference3;
					num2 = 0;
					goto IL_0152;
				case 7:
					reference2 = ref reference3;
					num2 = (name.EndsWith(".prefab") ? 1 : 0);
					goto IL_0152;
				case 0:
					reference.m_IsRecord = (byte)isRecord != 0;
					m_ProbeCounted = (byte)(0) != 0;
					if (!string.IsNullOrEmpty(m_Name))
					{
						num = 2;
						break;
					}
					goto IL_012e;
				case 2:
					{
						m_Watch = StopwatchPool.Rent();
						goto IL_012e;
					}
					IL_012e:
					if (Probe)
					{
						num = 5;
						break;
					}
					return;
					IL_0152:
					isRecord = num2;
					reference = ref reference2;
					num = 0;
					break;
					IL_00c6:
					num = 4;
					break;
				}
			}
		}

		public void Dispose()
		{
			long num2 = default;
						goto __obf_state_4_default;
			__obf_state_4_5:
				Log.LogInfo((string)($"VGame.Load:Loading time <{m_Name} = {num2}ms>"));
				if (m_IsRecord)
				{
					goto __obf_state_4_7;
				}
				return;
			__obf_state_4_2:
				if (m_Watch != null)
				{
					goto __obf_state_4_0;
				}
				return;
			__obf_state_4_7:
				TimerScope.InsertSorted((string)(m_Name), (num2));
				return;
			__obf_state_4_default:
				if (m_ProbeCounted)
				{
					goto __obf_state_4_3;
				}
				goto IL_0095;
			__obf_state_4_4:
				if (!string.IsNullOrEmpty(m_Name))
				{
					goto __obf_state_4_2;
				}
				return;
			__obf_state_4_0:
				((Stopwatch)(m_Watch)).Stop();
				num2 = ((Stopwatch)(m_Watch)).ElapsedMilliseconds;
				StopwatchPool.Return((Stopwatch)(m_Watch));
				m_Watch = null;
				if (Probe)
				{
					return;
				}
				goto __obf_state_4_5;
			__obf_state_4_6:
				ProbeTicks = ExprUtility.Add((ProbeTicks), (ExprUtility.Subtract((Stopwatch.GetTimestamp()), (s_ProbeOuterStart))));
				goto IL_00e2;
			__obf_state_4_3:
				s_ProbeDepth = ExprUtility.Subtract((s_ProbeDepth), (1));
				if (s_ProbeDepth == 0)
				{
					goto __obf_state_4_6;
				}
				goto IL_00e2;
			__obf_state_4_1:
				{
					m_ProbeCounted = (byte)(0) != 0;
					goto IL_0095;
				}
			IL_0095:
				goto __obf_state_4_4;
			IL_00e2:
				goto __obf_state_4_1;


		}

		private static void InsertSorted(string name, long elapsed)
		{
			switch (0)
			{
			default:
			{
				bool lockTaken = (byte)(0) != 0;
				try
				{
					int num = 5;
					List<(string, long)> value = default;
					int num3 = default;
					string key = default;
					int num2 = default;
					int num4 = default;
					while (true)
					{
						switch (num)
						{
						case 3:
							value.Insert(num3, (name, elapsed));
							if (value.Count > 100)
							{
								num = 4;
								break;
							}
							return;
						default:
							s_Lock.Enter(ref lockTaken);
							key = TimerScope.GetSceneKey((string)(s_SceneType));
							if (!m_TopElapsedDict.TryGetValue(key, out value))
							{
								num = 0;
								break;
							}
							goto IL_015b;
						case 1:
							num3 = num2 + ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0167;
						case 7:
							num = ((num3 < num4) ? 6 : 3);
							break;
						case 2:
							num3 = 0;
							num4 = value.Count;
							goto IL_0167;
						case 0:
							value = new List<(string, long)>(101);
							m_TopElapsedDict[key] = value;
							goto IL_015b;
						case 6:
							num2 = num3 + ExprUtility.Divide((num4 - num3), (2));
							if (value[num2].Item2 > elapsed)
							{
								num = 1;
								break;
							}
							num4 = num2;
							goto IL_0167;
						case 4:
							{
								value.RemoveAt(ExprUtility.Add((-2060908889), (2060908989)));
								return;
							}
							IL_0167:
							num = 7;
							break;
							IL_015b:
							num = 2;
							break;
						}
					}
				}
				finally
				{
					if (lockTaken)
					{
						s_Lock.Exit();
					}
				}
			}
			}
		}
	}
}
