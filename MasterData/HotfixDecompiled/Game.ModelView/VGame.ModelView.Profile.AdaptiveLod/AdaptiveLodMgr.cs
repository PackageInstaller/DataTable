namespace VGame.ModelView.Profile.AdaptiveLod
{
	public class AdaptiveLodMgr : SingletonMono<AdaptiveLodMgr>
	{
		public bool IsOnlyBattle;

		public bool EnableSplitFrame = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		private int splitFrameCount = 60;

		private int frameCount;

		public const string ConfigPath = "Profile/AdaptiveLod_Android.asset";

		private AdaptiveLodFullData lodFullData;

		private Dictionary<int, AdaptiveLodConfig> allLodDict;

		private static AdaptiveLodMgr s_pendingInstance;

		private AdaptiveLodFullData failedConfig;

		public static bool isEnable = (byte)(1) != 0;

		private bool wasEnabled = (byte)(1) != 0;

		private const int MultipleEntryKeyBase = 10000;

		private const int PlatformKeyStride = 100;

		private const int FormFactorKeyStride = 25600;

		private static AdaptiveLodMgr s_initializedInstance;

		private const float DefaultQualityChangeCooldown = 10f;

		private static float s_downSuppressedUntil;

		public HashSet<AdaptiveLodConfig> currentDowingLodTypes;

		private bool apmReportFlag;

		public float currentFPS => ((PerformanceTools)(PerformanceTools.Instance)).fps;

		public static AdaptiveLodMgr InitializedInstance => s_initializedInstance;

		public static float DownSuppressRemaining => Mathf.Max((1913848805), (s_downSuppressedUntil - Time.realtimeSinceStartup));

		public void Initialize()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (allLodDict != null)
					{
						return;
					}
					break;
				case 1:
					((AdaptiveLodMgr)(this)).InitializeFromConfig((AdaptiveLodFullData)(AssetCache.GetCachedAsset<AdaptiveLodFullData>((string)("Profile/AdaptiveLod_Android.asset"))));
					return;
				}
				num = 1;
			}
		}

		private void InitializeFromConfig(AdaptiveLodFullData data)
		{
			Exception ex2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					s_pendingInstance = this;
					return;
				case 3:
					if ((UnityEngine.Object)(s_pendingInstance) != (UnityEngine.Object)(this))
					{
						num = 0;
						continue;
					}
					goto IL_0051;
				case 0:
					{
						Log.LogError((string)("[AdaptiveLodMgr] 动态 LOD 配置未就绪，暂停自动调节：{0}"), (string)("Profile/AdaptiveLod_Android.asset"));
						goto IL_0051;
					}
					IL_0051:
					num = 1;
					continue;
				}
				if ((UnityEngine.Object)(data) == (UnityEngine.Object)(null))
				{
					num = 3;
					continue;
				}
				try
				{
					switch (0)
					{
					}
					Dictionary<int, AdaptiveLodConfig> dictionary = AdaptiveLodMgr.BuildLodDict((data.AdaptiveLodList));
					((AdaptiveLodScoreMgr)(SingletonMono<AdaptiveLodScoreMgr>.Instance)).Init((data.VisImpactLvScoreList), (data.PerformanceScoreList));
					lodFullData = data;
					allLodDict = dictionary;
					failedConfig = null;
					s_pendingInstance = null;
					s_initializedInstance = this;
					return;
				}
				catch (Exception ex)
				{
					num = 0;
										goto __obf_state_1181_2;
					__obf_state_1181_default:
						ex2 = ex;
						s_pendingInstance = this;
						if ((UnityEngine.Object)(failedConfig) != (UnityEngine.Object)(data))
						{
							goto __obf_state_1181_2;
						}
						goto IL_0127;
					__obf_state_1181_2:
						Log.LogError((string)("[AdaptiveLodMgr] 动态 LOD 配置初始化失败：{0}，{1}"), (string)("Profile/AdaptiveLod_Android.asset"), (Exception)(ex2));
						goto IL_0127;
					__obf_state_1181_1:
						{
							failedConfig = data;
							return;
						}
					IL_0127:
						goto __obf_state_1181_1;


				}
			}
		}

		internal static void RetryPendingInitialization()
		{
			AdaptiveLodMgr adaptiveLodMgr = default;
			AdaptiveLodFullData adaptiveLodFullData = default;
						goto __obf_state_1182_default;
			__obf_state_1182_default:
				adaptiveLodMgr = s_pendingInstance;
				if ((UnityEngine.Object)(adaptiveLodMgr) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1182_2;
			__obf_state_1182_1:
				if ((UnityEngine.Object)(adaptiveLodFullData) != (UnityEngine.Object)(adaptiveLodMgr.failedConfig))
				{
					goto __obf_state_1182_0;
				}
				return;
			__obf_state_1182_2:
				adaptiveLodFullData = AssetCache.GetCachedAsset<AdaptiveLodFullData>((string)("Profile/AdaptiveLod_Android.asset"));
				if ((UnityEngine.Object)(adaptiveLodFullData) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1182_1;
				}
				return;
			__obf_state_1182_0:
				((AdaptiveLodMgr)(adaptiveLodMgr)).InitializeFromConfig((AdaptiveLodFullData)(adaptiveLodFullData));
				return;


		}

		public bool IsEnableAdaptiveLod()
		{
			return isEnable;
		}

		public void UpdateBatteryEvent(EDeviceThermalStatus thermalStatus, bool isCharging, bool shouldNotic = false)
		{
		}

		public void Destroy()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (allLodDict != null)
					{
						num = 3;
						break;
					}
					return;
				case 3:
					((AdaptiveLodMgr)(this)).ResetAllAdaptiveLodState();
					if ((UnityEngine.Object)(s_initializedInstance) == (UnityEngine.Object)(this))
					{
						s_initializedInstance = null;
					}
					num = 0;
					break;
				default:
					failedConfig = null;
					if ((UnityEngine.Object)(s_pendingInstance) == (UnityEngine.Object)(this))
					{
						s_pendingInstance = null;
					}
					num = 1;
					break;
				case 0:
				{
					Dictionary<int, AdaptiveLodConfig>.Enumerator enumerator = allLodDict.GetEnumerator();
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
									if (!enumerator.MoveNext())
									{
										goto end_IL_00aa;
									}
									num = 1;
									continue;
								}
								((AdaptiveLodConfig)(enumerator.Current.Value)).Destroy();
								goto IL_00c7;
								continue;
								end_IL_00aa:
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
					allLodDict = null;
					lodFullData = null;
					((AdaptiveLodScoreMgr)(SingletonMono<AdaptiveLodScoreMgr>.Instance)).Destroy();
					return;
				}
				}
			}
		}

		public void Update()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					wasEnabled = (byte)(1) != 0;
					if (!IsOnlyBattle || UnityEngine.Rendering.Universal.RenderManager.isInBattleScene)
					{
						num = 4;
						break;
					}
					return;
				default:
					if (allLodDict == null)
					{
						return;
					}
					num = 0;
					break;
				case 2:
					if (!wasEnabled)
					{
						return;
					}
					num = 5;
					break;
				case 5:
					wasEnabled = (byte)(0) != 0;
					((AdaptiveLodMgr)(this)).RevertDownedConfigs();
					AdaptiveSettingStepRegistry.ResetAll();
					return;
				case 0:
					num = (((AdaptiveLodMgr)(this)).IsEnableAdaptiveLod() ? 3 : 2);
					break;
				case 4:
				{
					Dictionary<int, AdaptiveLodConfig>.Enumerator enumerator = allLodDict.GetEnumerator();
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
									if (!enumerator.MoveNext())
									{
										goto end_IL_00e8;
									}
									num = 1;
									continue;
								}
								((AdaptiveLodConfig)(enumerator.Current.Value)).UpdateUpTimer();
								goto IL_00f8;
								continue;
								end_IL_00e8:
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
					((AdaptiveLodMgr)(this)).AdaptiveLogic();
					return;
				}
				}
			}
		}

		public void Reset()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((AdaptiveLodMgr)(this)).IsEnableAdaptiveLod())
					{
						return;
					}
					break;
				case 0:
					((AdaptiveLodMgr)(this)).DebugLog((string)("[AdaptiveLodMgr]: Reset"));
					((AdaptiveLodMgr)(this)).ResetAllAdaptiveLodState();
					return;
				}
				num = 0;
			}
		}

		private static int GetConfigKey(AdaptiveLodData data, int index)
		{
			while (true)
			{
				switch (num)
				{
				case 1:
					return ExprUtility.Add((10000), (index));
				case 0:
					return (int)(data.lodType + (100) * (int)data.platforms + 25600 * (int)data.formFactors);
				}
				num = (AdaptiveLodDefine.AllowMultipleEntries((AdaptiveLodType)((int)data.lodType)) ? 1 : 0);
			}
		}

		private static Dictionary<int, AdaptiveLodConfig> BuildLodDict(AdaptiveLodData[] list)
		{
			int num = ((list == null) ? 1 : 4);
			AdaptiveLodData adaptiveLodData = default;
			int num2 = default;
			Dictionary<int, AdaptiveLodConfig> dictionary = default;
			int key = default;
						goto __obf_state_1183_2;
			__obf_state_1183_5:
				adaptiveLodData = list[num2];
				if (adaptiveLodData != null)
				{
					goto __obf_state_1183_7;
				}
				goto IL_0063;
			__obf_state_1183_6:
				{
					AdaptiveLodConfig adaptiveLodConfig = new AdaptiveLodConfig();
					((AdaptiveLodConfig)(adaptiveLodConfig)).Init((AdaptiveLodData)(adaptiveLodData), (adaptiveLodData.triggerDatas));
					dictionary.Add(key, adaptiveLodConfig);
					goto IL_0063;
				}
			__obf_state_1183_7:
				if (!adaptiveLodData.mute)
				{
					goto __obf_state_1183_3;
				}
				goto IL_0063;
			__obf_state_1183_2:
				if (num2 < list.Length)
				{
					goto __obf_state_1183_5;
				}
				return dictionary;
			__obf_state_1183_default:
				throw new InvalidOperationException("AdaptiveLodList 为空");
			__obf_state_1183_3:
				key = AdaptiveLodMgr.GetConfigKey((AdaptiveLodData)(adaptiveLodData), (num2));
				if (!dictionary.ContainsKey(key))
				{
					goto __obf_state_1183_6;
				}
				goto IL_0063;
			__obf_state_1183_0:
				num2 += 1;
				goto IL_00f9;
			__obf_state_1183_4:
				{
					dictionary = new Dictionary<int, AdaptiveLodConfig>(list.Length);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f9;
				}
			IL_00f9:
				goto __obf_state_1183_2;
			IL_0063:
				goto __obf_state_1183_0;


		}

		private void AdaptiveLogic()
		{
			switch (0)
			{
			default:
			{
				bool flag = Time.realtimeSinceStartup < s_downSuppressedUntil;
				Dictionary<int, AdaptiveLodConfig>.Enumerator enumerator = allLodDict.GetEnumerator();
				try
				{
					AdaptiveLodConfig value = default;
					while (true)
					{
						int num = 4;
						while (true)
						{
							switch (num)
							{
							case 5:
								if (((AdaptiveLodConfig)(value)).CheckCanDown())
								{
									num = 0;
									continue;
								}
								break;
							case 1:
								if (!((AdaptiveLodConfig)(value)).IsDownFlag)
								{
									if (!flag)
									{
										num = 5;
										continue;
									}
									break;
								}
								num = 8;
								continue;
							case 0:
								((AdaptiveLodConfig)(value)).AutoReduceLod();
								break;
							case 9:
								if (((AdaptiveLodConfig)(value)).IsDownFlag)
								{
									num = 2;
									continue;
								}
								break;
							default:
								value = enumerator.Current.Value;
								if (value.currentLodFeature != null)
								{
									num = 7;
									continue;
								}
								goto IL_0151;
							case 7:
								if (!((LodFeatureBase)(value.currentLodFeature)).IsSupported)
								{
									num = 9;
									continue;
								}
								goto IL_0151;
							case 2:
								((AdaptiveLodConfig)(value)).AutoRevertLod();
								break;
							case 4:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								return;
							case 6:
								((AdaptiveLodConfig)(value)).AutoRevertLod();
								break;
							case 8:
								{
									if (((AdaptiveLodConfig)(value)).CheckCanUp())
									{
										num = 6;
										continue;
									}
									break;
								}
								IL_0151:
								num = 1;
								continue;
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

		public bool TryGetConfig(AdaptiveLodData data, int index, out AdaptiveLodConfig config)
		{
			int num = 1;
			KeyValuePair<int, AdaptiveLodConfig> current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				default:
					config = null;
					num = ((allLodDict == null || data == null) ? 0 : 2);
					break;
				case 2:
				{
					Dictionary<int, AdaptiveLodConfig>.Enumerator enumerator = allLodDict.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0092:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									config = current.Value;
									return (byte)(1) != 0;
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0064;
									}
									num = 1;
									continue;
								}
								current = enumerator.Current;
								if (((AdaptiveLodConfig)(current.Value)).Data == data)
								{
									num = 2;
									continue;
								}
								goto IL_0092;
								continue;
								end_IL_0064:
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
					num = 1;
					while (true)
					{
						switch (num)
						{
						case 0:
							return ((AdaptiveLodConfig)(config)).LodType == data.lodType;
						case 2:
							return (byte)(0) != 0;
						}
						num = (allLodDict.TryGetValue(AdaptiveLodMgr.GetConfigKey((AdaptiveLodData)(data), (index)), out config) ? 0 : 2);
					}
				}
				}
			}
		}

		public static ETCPlatform GetCurrentPlatform()
		{
			return ((DeviceProfileManager)(DeviceProfileManager.Instance)).GetCurrentPlatform();
		}

		public static void NotifyQualityChanging()
		{
			int num = 5;
			AdaptiveLodMgr adaptiveLodMgr = default;
			float num2 = default;
			while (true)
			{
				float num3;
				switch (num)
				{
				case 1:
					if (!(UnityEngine.Object)(adaptiveLodMgr.lodFullData) != (UnityEngine.Object)(null))
					{
						goto IL_00be;
					}
					num = 2;
					break;
				default:
					adaptiveLodMgr = s_initializedInstance;
					if ((UnityEngine.Object)(adaptiveLodMgr) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_00be;
				case 0:
					if (adaptiveLodMgr.allLodDict != null)
					{
						num = 4;
						break;
					}
					return;
				case 2:
					num3 = adaptiveLodMgr.lodFullData.qualityChangeCooldown;
					goto IL_00de;
				case 3:
				{
					float num4 = num2;
					s_downSuppressedUntil = Time.realtimeSinceStartup + Mathf.Max((1913848805), (num4));
					if ((UnityEngine.Object)(adaptiveLodMgr) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				}
				case 4:
					{
						((AdaptiveLodMgr)(adaptiveLodMgr)).RevertDownedConfigs();
						Dictionary<int, AdaptiveLodConfig>.Enumerator enumerator = adaptiveLodMgr.allLodDict.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0128:
								num = 1;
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
										goto end_IL_010c;
									}
									((AdaptiveLodConfig)(enumerator.Current.Value)).ResetHoldTimers();
									goto IL_0128;
									continue;
									end_IL_010c:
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
						AdaptiveSettingStepRegistry.ResetAll();
						return;
					}
					IL_00de:
					num2 = num3;
					num = 3;
					break;
					IL_00be:
					num3 = -649406715;
					goto IL_00de;
				}
			}
		}

		private void RevertDownedConfigs()
		{
			int num = 0;
			KeyValuePair<int, AdaptiveLodConfig> current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (allLodDict == null)
					{
						return;
					}
					break;
				case 1:
				{
					Dictionary<int, AdaptiveLodConfig>.Enumerator enumerator = allLodDict.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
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
									return;
								case 2:
									((AdaptiveLodConfig)(current.Value)).AutoRevertLod();
									break;
								default:
									current = enumerator.Current;
									if (((AdaptiveLodConfig)(current.Value)).IsDownFlag)
									{
										num = 2;
										continue;
									}
									break;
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
				num = 1;
			}
		}

		public void ResetAllAdaptiveLodState()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (allLodDict == null)
					{
						return;
					}
					break;
				case 1:
				{
					Dictionary<int, AdaptiveLodConfig>.Enumerator enumerator = allLodDict.GetEnumerator();
					try
					{
						while (true)
						{
							IL_005f:
							num = 1;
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
									goto end_IL_0045;
								}
								((AdaptiveLodConfig)(enumerator.Current.Value)).AutoRevertLod();
								goto IL_005f;
								continue;
								end_IL_0045:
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
					AdaptiveSettingStepRegistry.ResetAll();
					return;
				}
				}
				num = 1;
			}
		}

		public void AddCollectData(AdaptiveLodConfig config)
		{
						goto __obf_state_1184_default;
			__obf_state_1184_default:
				if (currentDowingLodTypes == null)
				{
					goto __obf_state_1184_1;
				}
				goto IL_0022;
			__obf_state_1184_1:
				currentDowingLodTypes = new HashSet<AdaptiveLodConfig>();
				goto IL_0022;
			__obf_state_1184_0:
				{
					((HashSet<AdaptiveLodConfig>)(currentDowingLodTypes)).Add((AdaptiveLodConfig)(config));
					return;
				}
			IL_0022:
				goto __obf_state_1184_0;


		}

		public void RemoveCollectData(AdaptiveLodConfig config)
		{
						goto __obf_state_1185_default;
			__obf_state_1185_default:
				if (currentDowingLodTypes == null)
				{
					goto __obf_state_1185_2;
				}
				goto IL_0034;
			__obf_state_1185_2:
				currentDowingLodTypes = new HashSet<AdaptiveLodConfig>();
				goto IL_0034;
			__obf_state_1185_0:
				{
					((HashSet<AdaptiveLodConfig>)(currentDowingLodTypes)).Remove((AdaptiveLodConfig)(config));
					return;
				}
			IL_0034:
				goto __obf_state_1185_0;


		}

		public bool CheckAPMReportFlag()
		{
			return apmReportFlag;
		}

		public unsafe string GetCollectDataToAPM()
		{
			int num = 2;
			AdaptiveLodConfig adaptiveLodConfig = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (apmReportFlag)
					{
						num = 1;
						break;
					}
					return string.Empty;
				default:
					if (currentDowingLodTypes != null)
					{
						num = 0;
						break;
					}
					return string.Empty;
				case 1:
				{
					apmReportFlag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					StringBuilder stringBuilder = new StringBuilder();
					HashSet<AdaptiveLodConfig>.Enumerator enumerator = currentDowingLodTypes.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00e5:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!((HashSet<AdaptiveLodConfig>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										goto end_IL_008c;
									}
									num = 3;
									continue;
								case 1:
									stringBuilder.AppendFormat("|{0}", ((AdaptiveLodConfig)(adaptiveLodConfig)).LodType.ToString());
									break;
								default:
									adaptiveLodConfig = ((HashSet<AdaptiveLodConfig>.Enumerator*)((nint)(&enumerator)))->Current;
									num = ((stringBuilder.Length != 0) ? 1 : 2);
									continue;
								case 2:
									stringBuilder.Append(((AdaptiveLodConfig)(adaptiveLodConfig)).LodType.ToString());
									break;
								}
								goto IL_00e5;
								continue;
								end_IL_008c:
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
					return 0 switch
					{
						_ => stringBuilder.ToString(), 
					};
				}
				}
			}
		}

		public static void EnableDebugTools(bool value)
		{
			AdaptiveLodMgrDebug adaptiveLodMgrDebug = default;
						goto __obf_state_1186_default;
			__obf_state_1186_2:
				adaptiveLodMgrDebug = ((UnityEngine.Component)(UnityEngine.Rendering.Universal.RenderManager.Instance)).GetComponent<AdaptiveLodMgrDebug>();
				if ((UnityEngine.Object)(adaptiveLodMgrDebug) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1186_1;
				}
				goto IL_001e;
			__obf_state_1186_default:
				if (!(UnityEngine.Object)(UnityEngine.Rendering.Universal.RenderManager.Instance) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1186_2;
				}
				return;
			__obf_state_1186_1:
				adaptiveLodMgrDebug = ((UnityEngine.Component)(UnityEngine.Rendering.Universal.RenderManager.Instance)).GetOrAddComponent<AdaptiveLodMgrDebug>();
				goto IL_001e;
			__obf_state_1186_3:
				{
					((Behaviour)(adaptiveLodMgrDebug)).enabled = ((value ? ((byte)1) : ((byte)0))) != 0;
					return;
				}
			IL_001e:
				goto __obf_state_1186_3;


		}

		public void DebugLog(string format)
		{
			Log.LogInfo((string)(format));
		}

		public void AddDownPrintInfo<T>(AdaptiveLodType lodType, T oldValue, T newValue)
		{
			if (!EqualityComparer<T>.Default.Equals(oldValue, newValue))
			{
				Log.LogInfo("[AdaptiveLodMgr] <Color=green>降配：</Color>{0}: {1}-><Color=green>{2}</Color>", lodType, oldValue, newValue);
				apmReportFlag = (byte)(1) != 0;
			}
		}

		public void AddUpPrintInfo<T>(AdaptiveLodType lodType, T oldValue, T newValue)
		{
			if (!EqualityComparer<T>.Default.Equals(oldValue, newValue))
			{
				Log.LogInfo("[AdaptiveLodMgr] <Color=red>升配：</Color>{0}: {1}-><Color=red>{2}</Color>", lodType, oldValue, newValue);
				apmReportFlag = (byte)(1) != 0;
			}
		}
	}
}
