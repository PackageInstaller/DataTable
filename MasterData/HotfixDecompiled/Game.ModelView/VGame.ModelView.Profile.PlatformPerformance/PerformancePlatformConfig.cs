namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	[CreateAssetMenu(fileName = "PerformancePlatformConfig", menuName = "VGame/性能平台配置", order = 0)]
	public class PerformancePlatformConfig : ScriptableObject
	{
		public static string defaultProfilePath = "Assets/Bundles/Profile/PerformancePlatformConfig.asset";

		public static string ResoucePath = "Profile/PerformancePlatformConfig.asset";

		public static int MaxGrade = 5;

		public List<PerformanceConfig> PC_Configs;

		public List<PerformanceConfig> Android_Configs;

		public List<PerformanceConfig> IOS_Configs;

		public List<PerformanceLevelConfig> PC_Level_Configs;

		public List<PerformanceLevelConfig> Android_Level_Configs;

		public List<PerformanceLevelConfig> IOS_Level_Configs;

		public List<PerformanceLevelConfig> Android_Tablet_Level_Override_Configs;

		[FormerlySerializedAs("IPad_Level_Override_Configs")]
		public List<PerformanceLevelConfig> IOS_Tablet_Level_Override_Configs;

		public List<CustomSetting> CustomSettings;

		[NonSerialized]
		private readonly Dictionary<ETCPlatform, List<PerformanceLevelConfig>> _tabletMergedCache;

		public PerformancePlatformConfig()
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num3 = 0;
					goto IL_003f;
				case 1:
					PC_Level_Configs.Add(new PerformanceLevelConfig());
					Android_Level_Configs.Add(new PerformanceLevelConfig());
					IOS_Level_Configs.Add(new PerformanceLevelConfig());
					Android_Tablet_Level_Override_Configs.Add(new PerformanceLevelConfig());
					IOS_Tablet_Level_Override_Configs.Add(new PerformanceLevelConfig());
					num3 += 1;
					goto IL_003f;
				case 3:
					num = ((num2 < MaxGrade) ? 0 : 5);
					continue;
				case 4:
					if (num3 < MaxGrade)
					{
						num = 1;
						continue;
					}
					return;
				default:
					PC_Configs = new List<PerformanceConfig>();
					Android_Configs = new List<PerformanceConfig>();
					IOS_Configs = new List<PerformanceConfig>();
					PC_Level_Configs = new List<PerformanceLevelConfig>();
					Android_Level_Configs = new List<PerformanceLevelConfig>();
					IOS_Level_Configs = new List<PerformanceLevelConfig>();
					Android_Tablet_Level_Override_Configs = new List<PerformanceLevelConfig>();
					IOS_Tablet_Level_Override_Configs = new List<PerformanceLevelConfig>();
					CustomSettings = new List<CustomSetting>();
					_tabletMergedCache = new Dictionary<ETCPlatform, List<PerformanceLevelConfig>>();
					base..ctor();
					num2 = 0;
					break;
				case 0:
					{
						PC_Configs.Add(new PerformanceConfig());
						Android_Configs.Add(new PerformanceConfig());
						IOS_Configs.Add(new PerformanceConfig());
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						break;
					}
					IL_003f:
					num = 4;
					continue;
				}
				num = 3;
			}
		}

		public List<PerformanceLevelConfig> GetPhoneLevelConfigs(ETCPlatform platform)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					return PC_Level_Configs;
				case 0:
					return IOS_Level_Configs;
				case 1:
					return Android_Level_Configs;
				}
				switch (platform - (1))
				{
				case (ETCPlatform)0:
					num = 3;
					break;
				case ETCPlatform.Android:
					num = 0;
					break;
				case ETCPlatform.PC:
					num = 1;
					break;
				default:
					return null;
				}
			}
		}

		public List<PerformanceLevelConfig> GetTabletOverrideConfigs(ETCPlatform platform)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((platform == (ETCPlatform)2) ? 1 : 3);
					break;
				case 1:
					return Android_Tablet_Level_Override_Configs;
				case 0:
					return IOS_Tablet_Level_Override_Configs;
				case 3:
					if (platform == (ETCPlatform)3)
					{
						num = 0;
						break;
					}
					return null;
				}
			}
		}

		public List<PerformanceLevelConfig> GetLevelConfigs(ETCPlatform platform, bool tablet)
		{
			int num = 2;
			SerializableDictionary<string, PerformanceLevel> serializableDictionary = default;
			object obj3 = default;
			List<PerformanceLevelConfig> list3 = default;
			List<PerformanceLevelConfig> list = default;
			int num2 = default;
			List<PerformanceLevelConfig> list2 = default;
			object obj6 = default;
			PerformanceLevelConfig performanceLevelConfig = default;
			PerformanceLevelConfig performanceLevelConfig2 = default;
			SerializableDictionary<string, PerformanceLevel> serializableDictionary2 = default;
			object obj5 = default;
			PerformanceLevelConfig performanceLevelConfig4 = default;
			while (true)
			{
				object obj2;
				object obj;
				switch (num)
				{
				case 6:
				{
					if (_tabletMergedCache.TryGetValue(platform, out var value))
					{
						return value;
					}
					num = 5;
					continue;
				}
				case 7:
					serializableDictionary = (SerializableDictionary<string, PerformanceLevel>)obj3;
					if (serializableDictionary != null)
					{
						num = 1;
						continue;
					}
					goto IL_0248;
				case 9:
					obj2 = null;
					break;
				case 5:
					list3 = new List<PerformanceLevelConfig>(list.Count);
					num2 = 0;
					goto IL_0312;
				case 4:
					list2 = (List<PerformanceLevelConfig>)obj6;
					if (list == null || list2 == null)
					{
						return list;
					}
					num = 6;
					continue;
				case 0:
					obj = ((PerformancePlatformConfig)(this)).GetTabletOverrideConfigs((ETCPlatform)((int)platform));
					goto IL_011d;
				case 8:
				{
					performanceLevelConfig = new PerformanceLevelConfig();
					PerformanceLevelConfig performanceLevelConfig3 = list[num2];
					if (performanceLevelConfig3 == null)
					{
						performanceLevelConfig2 = performanceLevelConfig3;
						num = 9;
					}
					else
					{
						performanceLevelConfig2 = performanceLevelConfig3;
						num = 3;
					}
					continue;
				}
				case 3:
					obj2 = performanceLevelConfig2.FeatureConfigs;
					break;
				default:
					list = ((PerformancePlatformConfig)(this)).GetPhoneLevelConfigs((ETCPlatform)((int)platform));
					if (!tablet)
					{
						obj = null;
						goto IL_011d;
					}
					num = 0;
					continue;
				case 1:
					{
						using (IEnumerator<KeyValuePair<string, PerformanceLevel>> enumerator = serializableDictionary.GetEnumerator())
						{
							while (true)
							{
								IL_01a2:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0167;
										}
										num = 1;
										continue;
									}
									KeyValuePair<string, PerformanceLevel> current = enumerator.Current;
									((SerializableDictionaryBase<string, PerformanceLevel, PerformanceLevel>)(performanceLevelConfig.FeatureConfigs))[(string)(current.Key)] = (PerformanceLevel)((int)current.Value);
									goto IL_01a2;
									continue;
									end_IL_0167:
									break;
								}
								break;
							}
						}
						goto IL_0248;
					}
					IL_0067:
					num = 8;
					continue;
					IL_0248:
					num = 1;
					while (true)
					{
						object obj4;
						switch (num)
						{
						case 0:
							serializableDictionary2 = (SerializableDictionary<string, PerformanceLevel>)obj5;
							if (serializableDictionary2 != null)
							{
								num = 5;
								continue;
							}
							break;
						case 2:
							obj4 = performanceLevelConfig4.FeatureConfigs;
							goto IL_026a;
						case 3:
						{
							PerformanceLevelConfig performanceLevelConfig5 = list2[num2];
							if (performanceLevelConfig5 == null)
							{
								performanceLevelConfig4 = performanceLevelConfig5;
								num = 4;
							}
							else
							{
								performanceLevelConfig4 = performanceLevelConfig5;
								num = 2;
							}
							continue;
						}
						case 4:
							obj4 = null;
							goto IL_026a;
						default:
							if (num2 < list2.Count)
							{
								num = 3;
								continue;
							}
							obj4 = null;
							goto IL_026a;
						case 5:
							{
								using (IEnumerator<KeyValuePair<string, PerformanceLevel>> enumerator = serializableDictionary2.GetEnumerator())
								{
									while (true)
									{
										IL_02d2:
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 0:
												if (!enumerator.MoveNext())
												{
													goto end_IL_028a;
												}
												num = 1;
												continue;
											}
											KeyValuePair<string, PerformanceLevel> current2 = enumerator.Current;
											((SerializableDictionaryBase<string, PerformanceLevel, PerformanceLevel>)(performanceLevelConfig.FeatureConfigs))[(string)(current2.Key)] = (PerformanceLevel)((int)current2.Value);
											goto IL_02d2;
											continue;
											end_IL_028a:
											break;
										}
										break;
									}
								}
								break;
							}
							IL_026a:
							obj5 = obj4;
							num = 0;
							continue;
						}
						break;
					}
					num = 0;
					goto IL_02fd;
					IL_011d:
					obj6 = obj;
					num = 4;
					continue;
					IL_0312:
					num = 1;
					goto IL_02fd;
					IL_02fd:
					while (true)
					{
						switch (num)
						{
						case 1:
							goto IL_0350;
						case 2:
							_tabletMergedCache[platform] = list3;
							return list3;
						}
						break;
						IL_0350:
						if (num2 >= list.Count)
						{
							num = 2;
							continue;
						}
						goto IL_0067;
					}
					list3.Add(performanceLevelConfig);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0312;
				}
				obj3 = obj2;
				num = 7;
			}
		}

		public void InvalidateTabletMergeCache()
		{
			_tabletMergedCache.Clear();
		}

		public unsafe bool TryGetTabletOverride(ETCPlatform platform, int gradeIndex, string settingName, out PerformanceLevel level)
		{
			int num = 5;
			List<PerformanceLevelConfig> list = default;
			SerializableDictionary<string, PerformanceLevel> serializableDictionary = default;
			PerformanceLevelConfig performanceLevelConfig = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
					level = (PerformanceLevel)(0);
					list = ((PerformancePlatformConfig)(this)).GetTabletOverrideConfigs((ETCPlatform)((int)platform));
					if (list != null)
					{
						num = 2;
						break;
					}
					goto IL_007b;
				case 4:
					obj = null;
					goto IL_011b;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					if (gradeIndex < list.Count)
					{
						num = 3;
						break;
					}
					goto IL_007b;
				case 2:
					if (gradeIndex >= 0)
					{
						num = 1;
						break;
					}
					goto IL_007b;
				case 9:
					return ((SerializableDictionaryBase<string, PerformanceLevel, PerformanceLevel>)(serializableDictionary)).TryGetValue((string)(settingName), out level);
				case 3:
				{
					PerformanceLevelConfig performanceLevelConfig2 = list[gradeIndex];
					if (performanceLevelConfig2 == null)
					{
						performanceLevelConfig = performanceLevelConfig2;
						num = 4;
					}
					else
					{
						performanceLevelConfig = performanceLevelConfig2;
						num = 0;
					}
					break;
				}
				case 7:
					serializableDictionary = (SerializableDictionary<string, PerformanceLevel>)obj2;
					num = ((serializableDictionary == null) ? 6 : 9);
					break;
				case 0:
					obj = performanceLevelConfig.FeatureConfigs;
					goto IL_011b;
				case 6:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_007b:
					num = 8;
					break;
					IL_011b:
					obj2 = obj;
					num = 7;
					break;
				}
			}
		}

		public void SetTabletOverride(ETCPlatform platform, int gradeIndex, string settingName, PerformanceLevel level)
		{
			int num = 3;
			List<PerformanceLevelConfig> list = default;
			List<PerformanceLevelConfig> list2 = default;
			int index = default;
			while (true)
			{
				switch (num)
				{
				default:
					list = ((PerformancePlatformConfig)(this)).GetTabletOverrideConfigs((ETCPlatform)((int)platform));
					if (list == null)
					{
						return;
					}
					num = 6;
					break;
				case 5:
					list.Add(new PerformanceLevelConfig());
					goto IL_0048;
				case 0:
					num = ((list.Count > gradeIndex) ? 4 : 5);
					break;
				case 4:
					list2 = list;
					index = gradeIndex;
					if (list2[index] == null)
					{
						num = 2;
						break;
					}
					goto IL_0072;
				case 2:
				{
					PerformanceLevelConfig performanceLevelConfig = (list2[index] = new PerformanceLevelConfig());
					goto IL_0072;
				}
				case 6:
					if (gradeIndex < 0)
					{
						return;
					}
					goto IL_0048;
				case 1:
					{
						((SerializableDictionaryBase<string, PerformanceLevel, PerformanceLevel>)(list[gradeIndex].FeatureConfigs))[(string)(settingName)] = (PerformanceLevel)((int)level);
						((PerformancePlatformConfig)(this)).InvalidateTabletMergeCache();
						return;
					}
					IL_0072:
					num = 1;
					break;
					IL_0048:
					num = 0;
					break;
				}
			}
		}

		public bool ClearTabletOverride(ETCPlatform platform, int gradeIndex, string settingName)
		{
			int num = 8;
			object obj2 = default;
			PerformanceLevelConfig performanceLevelConfig2 = default;
			List<PerformanceLevelConfig> list = default;
			int num2 = default;
			while (true)
			{
				object obj;
				int num3;
				switch (num)
				{
				case 0:
					if (obj2 == null)
					{
						goto IL_00a8;
					}
					num = 2;
					break;
				case 6:
					obj = performanceLevelConfig2.FeatureConfigs;
					goto IL_0122;
				case 7:
					obj = null;
					goto IL_0122;
				default:
					list = ((PerformancePlatformConfig)(this)).GetTabletOverrideConfigs((ETCPlatform)((int)platform));
					if (list != null)
					{
						num = 10;
						break;
					}
					goto IL_00a8;
				case 3:
					num3 = num2;
					((PerformancePlatformConfig)(this)).InvalidateTabletMergeCache();
					goto IL_013b;
				case 4:
					if (gradeIndex < list.Count)
					{
						num = 1;
						break;
					}
					goto IL_00a8;
				case 1:
				{
					PerformanceLevelConfig performanceLevelConfig = list[gradeIndex];
					if (performanceLevelConfig == null)
					{
						performanceLevelConfig2 = performanceLevelConfig;
						num = 7;
					}
					else
					{
						performanceLevelConfig2 = performanceLevelConfig;
						num = 6;
					}
					break;
				}
				case 9:
					return (byte)(0) != 0;
				case 10:
					if (gradeIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						break;
					}
					goto IL_00a8;
				case 2:
					num3 = (((SerializableDictionaryBase<string, PerformanceLevel, PerformanceLevel>)(list[gradeIndex].FeatureConfigs)).Remove((string)(settingName)) ? 1 : 0);
					if (num3 != 0)
					{
						num2 = num3;
						num = 3;
						break;
					}
					goto IL_013b;
				case 5:
					{
						return (byte)num2 != 0;
					}
					IL_00a8:
					num = 9;
					break;
					IL_0122:
					obj2 = obj;
					num = 0;
					break;
					IL_013b:
					num2 = num3;
					num = 5;
					break;
				}
			}
		}
	}
}
