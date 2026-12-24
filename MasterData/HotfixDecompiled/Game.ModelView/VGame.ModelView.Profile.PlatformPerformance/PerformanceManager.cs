namespace VGame.ModelView.Profile.PlatformPerformance
{
	public static class PerformanceManager
	{
		public static bool initialized = (byte)(0) != 0;

		public static Dictionary<string, CustomSetting> customSettings = new Dictionary<string, CustomSetting>();

		[CompilerGenerated]
		private static Action m_OnQualityChanged;

		private static readonly HashSet<PerformanceType> DeferredCustomSettingTypes = new HashSet<PerformanceType>();

		private static CustomSettingMetaConfig _metaConfig;

		private static bool _metaErrorLogged = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		private static bool? s_appliedBattleProfile;

		public static event Action OnQualityChanged
		{
			[CompilerGenerated]
			add
			{
				Action action = PerformanceManager.m_OnQualityChanged;
				while (true)
				{
					switch (0)
					{
					}
					Action action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref PerformanceManager.m_OnQualityChanged, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				Action action = PerformanceManager.m_OnQualityChanged;
				while (true)
				{
					switch (0)
					{
					}
					Action action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref PerformanceManager.m_OnQualityChanged, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
		}

		public static void NotifyQualityChanged()
		{
			Action action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					action();
					return;
				}
				Action onQualityChanged = PerformanceManager.m_OnQualityChanged;
				if (onQualityChanged == null)
				{
					action = onQualityChanged;
					num = 1;
				}
				else
				{
					action = onQualityChanged;
					num = 0;
				}
			}
		}

		public static bool IsCustomSettingApplicationAllowed(PerformanceType type)
		{
			return (((HashSet<PerformanceType>)(DeferredCustomSettingTypes)).Contains((PerformanceType)((int)type)) ? 1 : 0) == 0;
		}

		public unsafe static void SetCustomSettingApplicationDeferred(PerformanceType type, bool deferred)
		{
			int num = ((!deferred) ? 2 : 3);
			PerformanceLevel performanceLevel = default;
						goto __obf_state_1166_2;
			__obf_state_1166_2:
				if (((HashSet<PerformanceType>)(DeferredCustomSettingTypes)).Remove((PerformanceType)((int)type)))
				{
					goto __obf_state_1166_1;
				}
				return;
			__obf_state_1166_default:
				((HashSet<PerformanceType>)(DeferredCustomSettingTypes)).Add((PerformanceType)((int)type));
				return;
			__obf_state_1166_0:
				PerformanceManager.ApplyCustomSetting((PerformanceType)((int)type), (PerformanceLevel)((int)performanceLevel));
				return;
			__obf_state_1166_1:
				if (PerformanceManager.GetCurrentLevel((PerformanceType)((int)type), out *(PerformanceLevel*)((UIntPtr)(&performanceLevel))))
				{
					goto __obf_state_1166_0;
				}
				return;


		}

		public static void ApplyCustomSetting(PerformanceType type, PerformanceLevel level)
		{
			int num = 4;
			Dictionary<string, CustomSetting> dictionary = default;
			string text = default;
			CustomSetting value = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 2:
					if (dictionary.TryGetValue(text, out value))
					{
						num = 5;
						break;
					}
					return;
				case 5:
					if ((UnityEngine.Object)(value) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 6;
					break;
				case 6:
					AdaptiveLodMgr.NotifyQualityChanging();
					num3 = (((CustomSetting)(value)).SetLevel((PerformanceLevel)((int)level)) ? 1 : 0);
					if (num3 != 0)
					{
						num2 = num3;
						num = 3;
						break;
					}
					goto IL_0152;
				case 3:
					num3 = num2;
					if (((DeviceProfileManager)(DeviceProfileManager.Instance)).IsCustomGrade)
					{
						num2 = num3;
						num = 1;
						break;
					}
					goto IL_0152;
				default:
					text = type.ToString();
					dictionary = PerformanceManager.GetCachedCustomSettings();
					if (!initialized)
					{
						return;
					}
					num = 2;
					break;
				case 1:
					num3 = num2;
					((IQualityProfileStore)(DeviceProfileManager.QualityProfileStore)).SetDetailLevel((string)(text), ((int)level));
					((IQualityProfileStore)(DeviceProfileManager.QualityProfileStore)).Save();
					Log.LogInfo((string)(ZString.Format((string)("[QualityGrade] 保存细项 {0} level={1}"), (string)(text), ((int)level))));
					goto IL_0152;
				case 0:
					{
						if (num2 != 0)
						{
							PerformanceManager.NotifyQualityChanged();
						}
						return;
					}
					IL_0152:
					num2 = num3;
					num = 0;
					break;
				}
			}
		}

		public static Dictionary<string, CustomSetting> GetCustomSettings()
		{
			int num = 1;
			CustomSetting customSetting = default;
			List<CustomSetting> list = default;
			int num2 = default;
			object obj3 = default;
			int num3 = default;
			bool flag = default;
			string text = default;
			int num4 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				int num5;
				switch (num)
				{
				case 7:
					customSetting = list[num2];
					if (!(UnityEngine.Object)(customSetting) != (UnityEngine.Object)(null))
					{
						obj2 = null;
						goto IL_0223;
					}
					num = 5;
					continue;
				default:
				{
					PerformancePlatformConfig performancePlatformConfig = AssetCache.GetCachedAsset<PerformancePlatformConfig>((string)(PerformancePlatformConfig.ResoucePath));
					obj3 = ((!(UnityEngine.Object)(performancePlatformConfig) != (UnityEngine.Object)(null)) ? null : performancePlatformConfig.CustomSettings);
					num = 10;
					continue;
				}
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_015e;
				case 10:
					list = (List<CustomSetting>)obj3;
					if (list != null)
					{
						num5 = list.Count;
						goto IL_0215;
					}
					num = 2;
					continue;
				case 9:
					if (num2 < num3)
					{
						num = 7;
						continue;
					}
					if (flag)
					{
						num = 11;
						continue;
					}
					PerformanceManager.InvalidateCustomSettings();
					break;
				case 2:
					num5 = 0;
					goto IL_0215;
				case 5:
					obj2 = ((CustomSetting)(customSetting)).showName;
					goto IL_0223;
				case 0:
					customSettings[text] = customSetting;
					QualityDetailOverride.RememberOriginal((CustomSetting)(customSetting));
					goto IL_0103;
				case 6:
					customSettings.Clear();
					flag = (byte)(1) != 0;
					goto IL_0087;
				case 8:
					num3 = num4;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_015e;
				case 11:
					initialized = (byte)(1) != 0;
					break;
				case 3:
					{
						text = (string)obj;
						if (!string.IsNullOrEmpty(text))
						{
							if (!flag)
							{
								num = 6;
								continue;
							}
							goto IL_0087;
						}
						goto IL_0103;
					}
					IL_0223:
					obj = obj2;
					num = 3;
					continue;
					IL_0087:
					num = 0;
					continue;
					IL_0103:
					num = 4;
					continue;
					IL_0215:
					num4 = num5;
					num = 8;
					continue;
					IL_015e:
					num = 9;
					continue;
				}
				break;
			}
			return customSettings;
		}

		public static Dictionary<string, CustomSetting> GetCachedCustomSettings()
		{
			if (!initialized)
			{
				return 0 switch
				{
					_ => PerformanceManager.GetCustomSettings(), 
				};
			}
			return customSettings;
		}

		internal static bool TryPrepareGradeSettings(out Dictionary<string, CustomSetting> settings, bool forceReload = false)
		{
			int num;
			if (forceReload)
			{
				num = (initialized ? 1 : 0);
				goto IL_009a;
			}
			int num2 = 2;
			goto IL_0008;
			IL_0008:
			bool flag = default;
			int num3 = default;
			while (true)
			{
				switch (num2)
				{
				case 3:
					settings = PerformanceManager.GetCachedCustomSettings();
					if (initialized && !flag)
					{
						AdaptiveLodMgr.NotifyQualityChanging();
					}
					return initialized;
				case 1:
					flag = (byte)num3 != 0;
					if (flag)
					{
						num2 = 0;
						continue;
					}
					goto IL_0020;
				case 0:
					{
						AdaptiveLodMgr.NotifyQualityChanging();
						initialized = (byte)(0) != 0;
						goto IL_0020;
					}
					IL_0020:
					num2 = 3;
					continue;
				}
				break;
			}
			num = 0;
			goto IL_009a;
			IL_009a:
			num3 = num;
			num2 = 1;
			goto IL_0008;
		}

		public static CustomSetting GetCustomSetting(string name)
		{
			if (initialized)
			{
				switch (0)
				{
				}
				if (customSettings.TryGetValue(name, out var value))
				{
					return value;
				}
			}
			return null;
		}

		public static void Initialize()
		{
			((AdaptiveLodMgr)(SingletonMono<AdaptiveLodMgr>.Instance)).Initialize();
			LetterboxAutoRegister.EnsureBootstrap();
		}

		public static void Update()
		{
			if (!initialized)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				Dictionary<string, CustomSetting>.Enumerator enumerator = customSettings.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							}
							break;
						}
						((CustomSetting)(enumerator.Current.Value)).Update();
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

		private static void InvalidateCustomSettings()
		{
			if (initialized)
			{
				AdaptiveLodMgr.NotifyQualityChanging();
			}
			switch (0)
			{
			}
			initialized = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			s_appliedBattleProfile = null;
		}

		public static void Dirty()
		{
			PerformanceManager.InvalidateCustomSettings();
			_metaConfig = null;
			_metaErrorLogged = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public static void EnableCustomSetting(PerformanceType type, bool b)
		{
			int num = 0;
			CustomSetting customSetting = default;
			while (true)
			{
				switch (num)
				{
				default:
					customSetting = PerformanceManager.GetCustomSetting((string)(type.ToString()));
					if ((UnityEngine.Object)(customSetting) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((CustomSetting)(customSetting)).RefreshSetting(((b ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		public static void ReApplyCustomSetting(PerformanceType type)
		{
			int num = 0;
			CustomSetting customSetting = default;
			while (true)
			{
				switch (num)
				{
				default:
					customSetting = PerformanceManager.GetCustomSetting((string)(type.ToString()));
					if ((UnityEngine.Object)(customSetting) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((CustomSetting)(customSetting)).ReApplySetting();
					return;
				}
				num = 1;
			}
		}

		public static CustomSettingMetaConfig GetMetaConfig()
		{
			switch (0)
			{
			default:
			{
				if ((UnityEngine.Object)(_metaConfig) != (UnityEngine.Object)(null))
				{
					return _metaConfig;
				}
				try
				{
					switch (0)
					{
					default:
						_metaConfig = AssetCache.GetCachedAsset<CustomSettingMetaConfig>((string)(CustomSettingMetaConfig.ResoucePath));
						break;
					}
				}
				catch
				{
					switch (0)
					{
					default:
						_metaConfig = null;
						break;
					}
				}
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						_metaErrorLogged = (byte)(1) != 0;
						UnityEngine.Debug.LogError(("[PerformanceManager] CustomSettingMetaConfig 加载失败：资产不存在或路径错误。画质细项元数据查询将全部返回空。"));
						break;
					default:
						if ((UnityEngine.Object)(_metaConfig) == (UnityEngine.Object)(null) && !_metaErrorLogged)
						{
							goto IL_00b3;
						}
						break;
					}
					break;
					IL_00b3:
					num = 0;
				}
				return _metaConfig;
			}
			}
		}

		public unsafe static PerformanceLevelChoices GetAvailableLevels(PerformanceType type)
		{
			int num = 7;
			PerformanceLevelChoices result = default;
			CustomSettingPlatformMeta customSettingPlatformMeta = default;
			CustomSettingMetaConfig customSettingMetaConfig = default;
			DeviceProfileManager deviceProfileManager = default;
			PerformanceLevel currentLevel = default;
			ref PerformanceLevelChoices reference2 = default;
			List<PerformanceLevelOption> options = default;
			while (true)
			{
				ref PerformanceLevelChoices reference;
				List<PerformanceLevelOption> list;
				switch (num)
				{
				case 8:
					result.cnName = customSettingPlatformMeta.cnName;
					goto IL_00fc;
				case 4:
					if (((CustomSettingMetaConfig)(customSettingMetaConfig)).TryGetMeta((PerformanceType)((int)type), (ETCPlatform)((int)((DeviceProfileManager)(deviceProfileManager)).GetCurrentPlatform()), ((((DeviceProfileManager)(deviceProfileManager)).IsTablet ? ((byte)1) : ((byte)0))) != 0, out *(CustomSettingPlatformMeta*)((UIntPtr)(&customSettingPlatformMeta))) && customSettingPlatformMeta != null)
					{
						num = 6;
						continue;
					}
					goto IL_0108;
				case 5:
					result.hasCurrent = (byte)(1) != 0;
					result.currentLevel = currentLevel;
					break;
				case 0:
					reference2.options = options;
					goto IL_0108;
				case 6:
					result.metaResolved = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					if (!string.IsNullOrEmpty(customSettingPlatformMeta.cnName))
					{
						num = 8;
						continue;
					}
					goto IL_00fc;
				case 3:
					reference = ref reference2;
					list = new List<PerformanceLevelOption>(ExprUtility.Multiply((-1691519837), (0)));
					goto IL_01c8;
				default:
					result = PerformanceLevelChoices.Empty((PerformanceType)((int)type));
					customSettingMetaConfig = PerformanceManager.GetMetaConfig();
					deviceProfileManager = DeviceProfileManager.Instance;
					if ((UnityEngine.Object)(customSettingMetaConfig) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					goto IL_0108;
				case 1:
					if (PerformanceManager.GetCurrentLevel((PerformanceType)((int)type), out *(PerformanceLevel*)((UIntPtr)(&currentLevel))))
					{
						num = 5;
						continue;
					}
					break;
				case 2:
					{
						result.minLevel = customSettingPlatformMeta.minLevel;
						result.maxLevel = customSettingPlatformMeta.maxLevel;
						reference = ref result;
						list = customSettingPlatformMeta.options;
						if (list == null)
						{
							options = list;
							reference2 = ref reference;
							num = 3;
							continue;
						}
						goto IL_01c8;
					}
					IL_00fc:
					num = 2;
					continue;
					IL_01c8:
					options = list;
					reference2 = ref reference;
					num = 0;
					continue;
					IL_0108:
					num = 1;
					continue;
				}
				break;
			}
			return result;
		}

		public static PerformanceLevel ResolveSelectableLevel(string name, PerformanceLevel level)
		{
			int num = 0;
			PerformanceType result = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!Enum.TryParse<PerformanceType>(name, (byte)(0) != 0, out result))
					{
						return level;
					}
					break;
				case 1:
					return PerformanceManager.ResolveSelectableLevel((PerformanceType)((int)result), (PerformanceLevel)((int)level));
				}
				num = 1;
			}
		}

		public unsafe static PerformanceLevel ResolveSelectableLevel(PerformanceType type, PerformanceLevel level)
		{
			int num = 3;
			SuperResolutionSetting superResolutionSetting = default;
			CustomSettingMetaConfig customSettingMetaConfig = default;
			ETCPlatform eTCPlatform = default;
			DeviceProfileManager deviceProfileManager = default;
			CustomSettingPlatformMeta customSettingPlatformMeta = default;
			PerformanceLevel performanceLevel = default;
			PerformanceLevelOption current = default;
			SuperResolutionSettingData superResolutionSettingData = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					superResolutionSetting = PerformanceManager.GetCustomSetting((string)(type.ToString())) as SuperResolutionSetting;
					if ((object)superResolutionSetting != null)
					{
						num = 2;
						break;
					}
					goto IL_006d;
				case 2:
					if (!((CustomSettingMetaConfig)(customSettingMetaConfig)).TryGetMeta((PerformanceType)((int)type), (ETCPlatform)((int)eTCPlatform), ((((DeviceProfileManager)(deviceProfileManager)).IsTablet ? ((byte)1) : ((byte)0))) != 0, out *(CustomSettingPlatformMeta*)((UIntPtr)(&customSettingPlatformMeta))))
					{
						goto IL_006d;
					}
					num = 1;
					break;
				case 5:
					if (performanceLevel != level)
					{
						num = 4;
						break;
					}
					goto IL_006d;
				case 0:
					deviceProfileManager = DeviceProfileManager.Instance;
					eTCPlatform = ((DeviceProfileManager)(deviceProfileManager)).GetCurrentPlatform();
					performanceLevel = ((CustomSettingMetaConfig)(customSettingMetaConfig)).ResolveSelectableLevel((PerformanceType)((int)type), (ETCPlatform)((int)eTCPlatform), ((((DeviceProfileManager)(deviceProfileManager)).IsTablet ? ((byte)1) : ((byte)0))) != 0, (PerformanceLevel)((int)level));
					if (type == (PerformanceType)6)
					{
						num = 5;
						break;
					}
					goto IL_006d;
				default:
					customSettingMetaConfig = PerformanceManager.GetMetaConfig();
					if (!(UnityEngine.Object)(customSettingMetaConfig) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return level;
				case 1:
					{
						PlatformKind platformKind = PlatformKindUtil.FromETCPlatform((ETCPlatform)((int)eTCPlatform));
						List<PerformanceLevelOption>.Enumerator enumerator = customSettingPlatformMeta.options.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (((CustomSetting<SuperResolutionSettingPair, SuperResolutionSettingData>)(superResolutionSetting)).TryGetData((PerformanceLevel)((int)current.level), out *(SuperResolutionSettingData*)((UIntPtr)(&superResolutionSettingData))))
										{
											num = 3;
											continue;
										}
										break;
									case 2:
										return current.level;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										return performanceLevel;
									case 3:
										if (((SuperResolutionSettingData*)((nint)(&superResolutionSettingData)))->GetSuperResolutionType((PlatformKind)((int)platformKind)) == (SuperResolutionType)(1))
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
					IL_006d:
					return performanceLevel;
				}
			}
		}

		public unsafe static bool GetCurrentLevel(PerformanceType type, out PerformanceLevel level)
		{
			int num2 = default;
			Dictionary<string, CustomSetting> dictionary = default;
			string text = default;
			CustomSetting value = default;
			string text2 = default;
						goto __obf_state_1167_default;
			__obf_state_1167_0:
				if (num2 <= 9)
				{
					goto __obf_state_1167_5;
				}
				goto IL_00aa;
			__obf_state_1167_4:
				if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1167_0;
				}
				goto IL_00aa;
			__obf_state_1167_default:
				dictionary = PerformanceManager.GetCachedCustomSettings();
				text = type.ToString();
				if (((DeviceProfileManager)(DeviceProfileManager.Instance)).IsCustomGrade)
				{
					goto __obf_state_1167_7;
				}
				goto IL_00aa;
			__obf_state_1167_3:
				if (dictionary.TryGetValue(text, out value))
				{
					goto __obf_state_1167_6;
				}
				goto IL_010f;
			__obf_state_1167_6:
				if ((UnityEngine.Object)(value) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1167_1;
				}
				goto IL_010f;
			__obf_state_1167_1:
				level = ((CustomSetting)(value)).level;
				return (byte)(1) != 0;
			__obf_state_1167_5:
				level = (PerformanceLevel)num2;
				return (byte)(1) != 0;
			__obf_state_1167_7:
				if (((IQualityProfileStore)(DeviceProfileManager.QualityProfileStore)).TryGetDetail((string)(text), out *(int*)((UIntPtr)(&num2)), out *(string*)((UIntPtr)(&text2))))
				{
					goto __obf_state_1167_4;
				}
				goto IL_00aa;
			__obf_state_1167_2:
				{
					level = (PerformanceLevel)(0);
					return (byte)(0) != 0;
				}
			IL_00aa:
				goto __obf_state_1167_3;
			IL_010f:
				goto __obf_state_1167_2;


		}

		public static void EnableShippingMode(bool b = true)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 4:
					Log.EnableStateLog = (byte)(0) != 0;
					if (!GameOptions.HasLauncherMinLogLevel)
					{
						num = 5;
						continue;
					}
					goto IL_0147;
				case 3:
					LogManager.ChangeLogLevel((Microsoft.Extensions.Logging.LogLevel)(GameOptions.LauncherMinLogLevel));
					return;
				default:
					Log.LogWarning((string)("EnableShippingMode : {0}"), ((b ? ((byte)1) : ((byte)0))) != 0);
					if (!b)
					{
						if (!GameOptions.HasLauncherMinLogLevel)
						{
							num = 1;
							continue;
						}
						break;
					}
					num = 4;
					continue;
				case 5:
					LogManager.ChangeLogLevel((Microsoft.Extensions.Logging.LogLevel)(4));
					goto IL_0147;
				case 1:
					LogManager.ChangeLogLevel((Microsoft.Extensions.Logging.LogLevel)(1));
					break;
				case 0:
					{
						RuntimeSettings.DisablePreload = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						int useBinary = ExprUtility.Xor((-2097817526), (-2097817525));
						TraceRt.ViewDirect((250409376));
						SerializeHelper.UseBinary = (byte)useBinary != 0;
						int useRelease = ExprUtility.Xor((-2097817526), (-2097817525));
						TraceRt.ViewDirect((100715609));
						SerializeHelper.UseRelease = (byte)useRelease != 0;
						break;
					}
					IL_0147:
					num = 0;
					continue;
				}
				if (GameOptions.HasLauncherMinLogLevel)
				{
					num = 3;
					continue;
				}
				break;
			}
		}

		public static void InBattleOptimize()
		{
			AdaptiveLodMgr adaptiveLodMgr = default;
						goto __obf_state_1168_default;
			__obf_state_1168_0:
				((AdaptiveLodMgr)(adaptiveLodMgr)).Reset();
				goto IL_005c;
			__obf_state_1168_default:
				AdaptiveLodMgr.RetryPendingInitialization();
				adaptiveLodMgr = AdaptiveLodMgr.InitializedInstance;
				if ((UnityEngine.Object)(adaptiveLodMgr) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1168_0;
				}
				goto IL_005c;
			__obf_state_1168_2:
				{
					Physics.autoSimulation = (((byte)(0))) != 0;
					Physics2D.simulationMode = (SimulationMode2D)(2);
					PerformanceManager.ApplyBattleSceneProfile(((UnityEngine.Rendering.Universal.RenderManager.isInBattleScene ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_005c:
				goto __obf_state_1168_2;


		}

		public static void SetForceOutOfBattleProfile(bool force)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (BattleProfileUtil.ForceOutOfBattle == force)
					{
						return;
					}
					break;
				case 0:
					BattleProfileUtil.ForceOutOfBattle = ((force ? ((byte)1) : ((byte)0))) != 0;
					Log.LogInfo((string)("[PerformanceManager] 强制统一使用非战斗画质分级：{0}"), ((force ? ((byte)1) : ((byte)0))) != 0);
					AdaptiveLodMgr.NotifyQualityChanging();
					PerformanceManager.ApplyBattleSceneProfile(((UnityEngine.Rendering.Universal.RenderManager.isInBattleScene ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private static void ApplyBattleSceneProfile(bool inBattle)
		{
			int num = ((!inBattle) ? 6 : 3);
			object obj4 = default;
			bool flag = default;
			int num3 = default;
			Dictionary<string, CustomSetting> dictionary = default;
			object obj = default;
			object obj2 = default;
			CustomSetting current = default;
			IBattleProfileSetting battleProfileSetting = default;
			while (true)
			{
				object obj3;
				string text;
				int num2;
				switch (num)
				{
				case 7:
					obj3 = obj4;
					text = "非战斗";
					goto IL_0122;
				case 6:
					num2 = 0;
					goto IL_00f8;
				case 1:
					if (!flag)
					{
						obj4 = "[PerformanceManager] 切换{0}画质配置";
						num = 7;
					}
					else
					{
						obj4 = "[PerformanceManager] 切换{0}画质配置";
						num = 4;
					}
					break;
				case 2:
					flag = (byte)num3 != 0;
					if (s_appliedBattleProfile == flag)
					{
						return;
					}
					num = 0;
					break;
				default:
					num2 = (((BattleProfileUtil.ForceOutOfBattle ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_00f8;
				case 0:
					dictionary = PerformanceManager.GetCachedCustomSettings();
					if (!initialized)
					{
						return;
					}
					num = 1;
					break;
				case 4:
					obj3 = obj4;
					text = "战斗";
					goto IL_0122;
				case 5:
					{
						Log.LogInfo((string)(obj), (string)(obj2));
						Dictionary<string, CustomSetting>.ValueCollection.Enumerator enumerator = dictionary.Values.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01c4:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 1:
										((CustomSetting)(current)).ReApplySetting();
										break;
									default:
										current = enumerator.Current;
										battleProfileSetting = current as IBattleProfileSetting;
										if (battleProfileSetting != null)
										{
											num = 2;
											continue;
										}
										break;
									case 3:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0156;
										}
										num = 0;
										continue;
									case 2:
										if (((IBattleProfileSetting)(battleProfileSetting)).UsesBattleProfile)
										{
											num = 1;
											continue;
										}
										break;
									}
									goto IL_01c4;
									continue;
									end_IL_0156:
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
						s_appliedBattleProfile = flag;
						return;
					}
					IL_0122:
					obj2 = text;
					obj = obj3;
					num = 5;
					break;
					IL_00f8:
					num3 = num2;
					num = 2;
					break;
				}
			}
		}
	}
}
