namespace VGame.ModelView.Profile.AdaptiveLod
{
	public static class AdaptiveSettingStepRegistry
	{
		private static readonly Dictionary<PerformanceType, Dictionary<object, int>> s_requests;

		private static readonly HashSet<PerformanceType> s_failedTypes;

		private static readonly Dictionary<string, PerformanceType> s_typeByShowName;

		private static readonly List<PerformanceType> s_typeBuffer;

		static AdaptiveSettingStepRegistry()
		{
			s_requests = new Dictionary<PerformanceType, Dictionary<object, int>>();
			s_failedTypes = new HashSet<PerformanceType>();
			s_typeByShowName = new Dictionary<string, PerformanceType>();
			s_typeBuffer = new List<PerformanceType>();
			CustomSetting.OnSettingReapplied += (Action<CustomSetting>)(new Action<CustomSetting>(OnSettingReapplied));
		}

		public static void SetRequest(PerformanceType type, object source, int steps)
		{
			int num = 3;
			int num2 = default;
			int num3 = default;
			Dictionary<object, int> value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					AdaptiveSettingStepRegistry.Apply((PerformanceType)((int)type), (num2));
					return;
				case 0:
					num3 = AdaptiveSettingStepRegistry.GetMaxSteps((Dictionary<object, int>)(value));
					num = ((steps > 0) ? 4 : 6);
					continue;
				case 1:
					num2 = AdaptiveSettingStepRegistry.GetMaxSteps((Dictionary<object, int>)(value));
					if (num2 != num3)
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					value[source] = steps;
					goto IL_003a;
				case 5:
					if (steps <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 7;
					continue;
				case 7:
					value = new Dictionary<object, int>();
					s_requests.Add(type, value);
					break;
				case 6:
					value.Remove(source);
					goto IL_003a;
				default:
					{
						if (!s_requests.TryGetValue(type, out value))
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_003a:
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		public static int GetActiveSteps(PerformanceType type)
		{
			int num = 2;
			Dictionary<object, int> value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				case 0:
					return AdaptiveSettingStepRegistry.GetMaxSteps((Dictionary<object, int>)(value));
				}
				num = ((!s_requests.TryGetValue(type, out value)) ? 1 : 0);
			}
		}

		public static void ResetAll()
		{
			switch (0)
			{
			}
			s_typeBuffer.Clear();
			Dictionary<PerformanceType, Dictionary<object, int>>.Enumerator enumerator = s_requests.GetEnumerator();
			try
			{
				KeyValuePair<PerformanceType, Dictionary<object, int>> current = default;
				while (true)
				{
					IL_0067:
					int num = 3;
					while (true)
					{
						switch (num)
						{
						case 0:
							s_typeBuffer.Add(current.Key);
							goto IL_0089;
						case 2:
							break;
						case 3:
							if (!enumerator.MoveNext())
							{
								goto end_IL_003b;
							}
							num = 1;
							continue;
						default:
							{
								current = enumerator.Current;
								if (AdaptiveSettingStepRegistry.GetMaxSteps((Dictionary<object, int>)(current.Value)) > 0)
								{
									num = 0;
									continue;
								}
								goto IL_0089;
							}
							IL_0089:
							num = 2;
							continue;
						}
						current.Value.Clear();
						goto IL_0067;
						continue;
						end_IL_003b:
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
			List<PerformanceType>.Enumerator enumerator2 = s_typeBuffer.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0146:
					int num = 0;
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
							goto end_IL_012c;
						}
						PerformanceType current2 = enumerator2.Current;
						Log.LogWarning((string)("[AdaptiveLodMgr] SettingStepDown {0}: 撤销后仍有残留降档请求，已按当前档位恢复"), (PerformanceType)((int)current2));
						AdaptiveSettingStepRegistry.Apply((PerformanceType)((int)current2), (0));
						goto IL_0146;
						continue;
						end_IL_012c:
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
			switch (0)
			{
			}
			s_typeBuffer.Clear();
		}

		private static int GetMaxSteps(Dictionary<object, int> sources)
		{
			switch (0)
			{
			default:
			{
				int num = ExprUtility.Multiply((-1691519837), (0));
				Dictionary<object, int>.Enumerator enumerator = sources.GetEnumerator();
				try
				{
					KeyValuePair<object, int> current = default;
					while (true)
					{
						int num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 0:
								num = current.Value;
								break;
							default:
								current = enumerator.Current;
								if (current.Value > num)
								{
									num2 = 0;
									continue;
								}
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num2 = 1;
									continue;
								}
								return num;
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
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private unsafe static void OnSettingReapplied(CustomSetting setting)
		{
			PerformanceType performanceType = default;
			int num2 = default;
						goto __obf_state_1193_default;
			__obf_state_1193_2:
				AdaptiveSettingStepRegistry.Apply((PerformanceType)((int)performanceType), (num2));
				return;
			__obf_state_1193_0:
				num2 = AdaptiveSettingStepRegistry.GetActiveSteps((PerformanceType)((int)performanceType));
				if (num2 > 0)
				{
					goto __obf_state_1193_2;
				}
				return;
			__obf_state_1193_1:
				if (!AdaptiveSettingStepRegistry.TryGetType((CustomSetting)(setting), out *(PerformanceType*)((UIntPtr)(&performanceType))))
				{
					return;
				}
				goto __obf_state_1193_0;
			__obf_state_1193_default:
				if ((UnityEngine.Object)(setting) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1193_1;


		}

		private static bool TryGetType(CustomSetting setting, out PerformanceType type)
		{
			int num = 0;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					text = ((CustomSetting)(setting)).showName;
					num = (s_typeByShowName.TryGetValue(text, out type) ? 4 : 3);
					break;
				case 2:
					return (byte)(0) != 0;
				case 3:
					num = ((!Enum.TryParse<PerformanceType>(text, out type)) ? 2 : 1);
					break;
				case 1:
					s_typeByShowName.Add(text, type);
					return (byte)(1) != 0;
				}
			}
		}

		private static void Apply(PerformanceType type, int steps)
		{
			int num = 1;
			CustomSetting customSetting = default;
			PerformanceLevel performanceLevel = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					((CustomSetting)(customSetting)).ReApplySetting();
					Log.LogInfo((string)("[AdaptiveLodMgr] <Color=red>SettingStepDown</Color> {0}: 恢复到 {1}"), (PerformanceType)((int)type), (PerformanceLevel)((int)performanceLevel));
					return;
				case 2:
				{
					PerformanceLevel performanceLevel2 = AdaptiveSettingStepRegistry.FindLowerLevel((CustomSetting)(customSetting), (PerformanceLevel)((int)performanceLevel), (steps));
					if (performanceLevel2 == performanceLevel)
					{
						num = 7;
						break;
					}
					try
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								Log.LogInfo((string)("[AdaptiveLodMgr] <Color=red>SettingStepDown</Color> {0}: {1} -> {2}"), (PerformanceType)((int)type), (PerformanceLevel)((int)performanceLevel), (PerformanceLevel)((int)performanceLevel2));
								return;
							case 1:
								Log.LogInfo((string)("[AdaptiveLodMgr] <Color=yellow>SettingStepDown</Color> {0}: {1} -> {2} 未应用"), (PerformanceType)((int)type), (PerformanceLevel)((int)performanceLevel), (PerformanceLevel)((int)performanceLevel2));
								return;
							default:
								num = ((!((CustomSetting)(customSetting)).ApplyAdaptiveDownLevel((PerformanceLevel)((int)performanceLevel), (PerformanceLevel)((int)performanceLevel2))) ? 1 : 0);
								break;
							}
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						}
						Exception ex2 = ex;
						((HashSet<PerformanceType>)(s_failedTypes)).Add((PerformanceType)((int)type));
						Log.LogError((string)("[AdaptiveLodMgr] SettingStepDown {0}: {1} -> {2} 降档失败，已恢复当前档位并停用该细项的降档：{3}"), (PerformanceType)((int)type), (PerformanceLevel)((int)performanceLevel), (PerformanceLevel)((int)performanceLevel2), (Exception)(ex2));
						((CustomSetting)(customSetting)).ReApplySetting();
						return;
					}
				}
				default:
					customSetting = PerformanceManager.GetCustomSetting((string)(type.ToString()));
					num = ((!(UnityEngine.Object)(customSetting) == (UnityEngine.Object)(null)) ? 3 : 0);
					break;
				case 7:
					Log.LogInfo((string)("[AdaptiveLodMgr] <Color=yellow>SettingStepDown</Color> {0}: 已是最低档 {1}，跳过"), (PerformanceType)((int)type), (PerformanceLevel)((int)performanceLevel));
					return;
				case 6:
					if (((HashSet<PerformanceType>)(s_failedTypes)).Contains((PerformanceType)((int)type)))
					{
						return;
					}
					num = 5;
					break;
				case 5:
					num = ((!AdaptiveLodDefine.IsSettingStepDownSupported((PerformanceType)((int)type))) ? 4 : 2);
					break;
				case 3:
					performanceLevel = ((CustomSetting)(customSetting)).level;
					num = ((steps <= 0) ? 8 : 6);
					break;
				case 0:
					Log.LogInfo((string)("[AdaptiveLodMgr] <Color=yellow>SettingStepDown</Color> {0}: 未找到画质配置，跳过"), (PerformanceType)((int)type));
					return;
				case 4:
					Log.LogWarning((string)("[AdaptiveLodMgr] SettingStepDown {0}: 该细项不支持通用降档，跳过"), (PerformanceType)((int)type));
					return;
				}
			}
		}

		private static PerformanceLevel FindLowerLevel(CustomSetting setting, PerformanceLevel baseLevel, int steps)
		{
			int num = 11;
			int num7 = default;
			int num5 = default;
			int num2 = default;
			int num6 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 10:
					if (((CustomSetting)(setting)).HasLevelData((PerformanceLevel)(num7)))
					{
						return (PerformanceLevel)num7;
					}
					num = 8;
					break;
				case 4:
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_019a;
				case 8:
					num7 -= 1;
					goto IL_00af;
				case 2:
					if (num5 < (int)baseLevel)
					{
						num = 7;
						break;
					}
					return baseLevel;
				case 0:
					num = ((num7 >= num2) ? 10 : 3);
					break;
				case 3:
					num5 = ExprUtility.Add((num6), (1));
					goto IL_0056;
				case 6:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_019a;
				default:
					num = ((!(setting is MagicClothSetting)) ? 6 : 4);
					break;
				case 5:
					num6 = Math.Max(num2, ExprUtility.Subtract(((int)baseLevel), (steps)));
					num7 = num6;
					goto IL_00af;
				case 9:
					num5 += 1;
					goto IL_0056;
				case 7:
					if (((CustomSetting)(setting)).HasLevelData((PerformanceLevel)(num5)))
					{
						return (PerformanceLevel)num5;
					}
					num = 9;
					break;
				case 1:
					{
						num2 = num3;
						if ((int)baseLevel <= num2)
						{
							return baseLevel;
						}
						num = 5;
						break;
					}
					IL_00af:
					num = 0;
					break;
					IL_019a:
					num3 = num4;
					num = 1;
					break;
					IL_0056:
					num = 2;
					break;
				}
			}
		}
	}
}
