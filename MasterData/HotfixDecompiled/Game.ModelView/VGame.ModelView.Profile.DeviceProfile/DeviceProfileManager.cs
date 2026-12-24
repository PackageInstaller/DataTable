namespace VGame.ModelView.Profile.DeviceProfile
{
	public class DeviceProfileManager
	{
		private static DeviceProfileManager instance;

		private static IDeviceProfileSelector deviceProfileSelector;

		private static IDeviceProfileConfigProvider configProvider = new EmptyDeviceProfileConfigProvider();

		private static Func<IDeviceProfileConfigProvider> interceptConfigFactory;

		private static IQualityProfileStore qualityProfileStore = new EmptyQualityProfileStore();

		private static string KEY_GM_PLATFORM = "GMDevicePlatform";

		public const string KEY_GM_SIMULATE_TABLET = "GMSimulateTablet";

		private EGMPlatform _gmPlatform = (EGMPlatform)-1;

		private static int s_gmSimulateTablet = -1;

		private EGMGrade _selectedGrade = (EGMGrade)-1;

		private PerformancePlatformConfig PlatformConfig;

		private bool ForceSetQualityLevel;

		private ETCPlatform _lastApplyPlatform;

		private int _lastApplyGrade;

		private PerformanceLevelConfig _lastApplyConfig;

		public static DeviceProfileManager Instance
		{
			get
			{
				if (instance == null)
				{
					switch (0)
					{
					}
					instance = new DeviceProfileManager();
					deviceProfileSelector = DeviceProfileManager.CreateDeviceProfileSelector();
					((DeviceProfileManager)(instance)).InitData();
				}
				return instance;
			}
		}

		public static IDeviceProfileConfigProvider ConfigProvider => configProvider;

		public static IQualityProfileStore QualityProfileStore => qualityProfileStore;

		public EGMPlatform GmPlatform
		{
			get
			{
								goto __obf_state_1197_default;
				__obf_state_1197_3:
					if (_gmPlatform == (EGMPlatform)-1)
					{
						goto __obf_state_1197_4;
					}
					goto IL_002a;
				__obf_state_1197_4:
					_gmPlatform = (EGMPlatform)ExprUtility.Multiply((-1691519837), (0));
					goto IL_002a;
				__obf_state_1197_default:
					if (_gmPlatform == (EGMPlatform)-1)
					{
						goto __obf_state_1197_1;
					}
					goto IL_0049;
				__obf_state_1197_1:
					_gmPlatform = (EGMPlatform)PlayerPrefs.GetInt((string)(KEY_GM_PLATFORM), (0));
					goto IL_0049;
				__obf_state_1197_0:
					{
						return _gmPlatform;
					}
				IL_002a:
					goto __obf_state_1197_0;
				IL_0049:
					goto __obf_state_1197_3;


			}
			set
			{
				int num = 1;
				DeviceProfileManager deviceProfileManager3 = default;
				DeviceProfileManager deviceProfileManager = default;
				int gmPlatform = default;
				while (true)
				{
					DeviceProfileManager deviceProfileManager2;
					int num2;
					switch (num)
					{
					case 0:
						deviceProfileManager2 = deviceProfileManager3;
						num2 = (int)value;
						goto IL_005e;
					case 2:
						deviceProfileManager2 = deviceProfileManager3;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_005e;
					case 3:
						{
							deviceProfileManager._gmPlatform = (EGMPlatform)gmPlatform;
							PlayerPrefs.SetInt((string)(KEY_GM_PLATFORM), ((int)value));
							((DeviceProfileManager)(this)).OnDeviceGradeChange((-1));
							return;
						}
						IL_005e:
						gmPlatform = num2;
						deviceProfileManager = deviceProfileManager2;
						num = 3;
						continue;
					}
					if (value != (EGMPlatform)-1)
					{
						deviceProfileManager3 = this;
						num = 0;
					}
					else
					{
						deviceProfileManager3 = this;
						num = 2;
					}
				}
			}
		}

		public bool GmSimulateTablet
		{
			get
			{
				int num = 4;
				int num3 = default;
				while (true)
				{
					int num2;
					switch (num)
					{
					case 3:
						num2 = 1;
						goto IL_00c5;
					case 5:
						s_gmSimulateTablet = num3;
						goto IL_002e;
					case 0:
						num2 = 0;
						goto IL_00c5;
					case 2:
						num = ((PlayerPrefs.GetInt((string)("GMSimulateTablet"), (0)) != ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 3);
						break;
					default:
						if (s_gmSimulateTablet < ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 2;
							break;
						}
						goto IL_002e;
					case 1:
						{
							return s_gmSimulateTablet == (1);
						}
						IL_002e:
						num = 1;
						break;
						IL_00c5:
						num3 = num2;
						num = 5;
						break;
					}
				}
			}
			set
			{
				int num = (value ? 0 : 3);
				int num3 = default;
				Dictionary<string, CustomSetting> dictionary = default;
				CustomSetting current = default;
				while (true)
				{
					int num2;
					switch (num)
					{
					case 0:
						num2 = 1;
						goto IL_00a3;
					case 2:
						s_gmSimulateTablet = num3;
						PlayerPrefs.SetInt((string)("GMSimulateTablet"), (s_gmSimulateTablet));
						((DeviceProfileManager)(this)).OnDeviceGradeChange((-1));
						dictionary = PerformanceManager.GetCachedCustomSettings();
						if (!PerformanceManager.initialized)
						{
							return;
						}
						num = 1;
						break;
					default:
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_00a3;
					case 1:
						{
							Dictionary<string, CustomSetting>.ValueCollection.Enumerator enumerator = dictionary.Values.GetEnumerator();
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
											if (!enumerator.MoveNext())
											{
												return;
											}
											num = 2;
											continue;
										case 1:
											((CustomSetting)(current)).ReApplySetting();
											break;
										default:
											current = enumerator.Current;
											if (current is ITabletProfileSetting)
											{
												num = 1;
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
						IL_00a3:
						num3 = num2;
						num = 2;
						break;
					}
				}
			}
		}

		public bool IsTablet
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						_ = 2;
						return (byte)(0) != 0;
					default:
					{
						ETCPlatform eTCPlatform = ((DeviceProfileManager)(this)).GetCurrentPlatform();
						num = ((eTCPlatform != (ETCPlatform)3) ? 2 : 0);
						break;
					}
					case 0:
						return (byte)(0) != 0;
					}
				}
			}
		}

		public DeviceFormFactor FormFactor
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (DeviceFormFactor)(0);
					case 2:
						return (DeviceFormFactor)ExprUtility.Xor((-2097817526), (-2097817525));
					}
					num = ((!((DeviceProfileManager)(this)).IsTablet) ? 1 : 2);
				}
			}
		}

		public EGMGrade SelectedGrade
		{
			get
			{
				int num = 3;
				DeviceProfileManager deviceProfileManager = default;
				int num4 = default;
				DeviceProfileManager deviceProfileManager2 = default;
				int selectedGrade = default;
				int num2 = default;
				while (true)
				{
					DeviceProfileManager deviceProfileManager3;
					int num5;
					int num3;
					switch (num)
					{
					case 2:
						deviceProfileManager3 = deviceProfileManager;
						num5 = num4;
						goto IL_012c;
					case 5:
						deviceProfileManager3 = deviceProfileManager;
						num5 = (int)((DeviceProfileManager)(this)).GetDeviceGrade();
						goto IL_012c;
					case 6:
						num3 = 0;
						goto IL_0106;
					default:
						if (_selectedGrade == (EGMGrade)-1)
						{
							num = 8;
							break;
						}
						goto IL_00f0;
					case 0:
						num3 = ((((num4 > 6) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
						goto IL_0106;
					case 8:
						num4 = ((IQualityProfileStore)(DeviceProfileManager.QualityProfileStore)).GetGrade();
						num = ((num4 >= ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 6);
						break;
					case 4:
						deviceProfileManager2._selectedGrade = (EGMGrade)selectedGrade;
						goto IL_00f0;
					case 1:
						if (num2 == 0)
						{
							deviceProfileManager = this;
							num = 5;
						}
						else
						{
							deviceProfileManager = this;
							num = 2;
						}
						break;
					case 7:
						{
							return _selectedGrade;
						}
						IL_0106:
						num2 = num3;
						num = 1;
						break;
						IL_012c:
						selectedGrade = num5;
						deviceProfileManager2 = deviceProfileManager3;
						num = 4;
						break;
						IL_00f0:
						num = 7;
						break;
					}
				}
			}
			set
			{
				int num = 1;
				DeviceProfileManager deviceProfileManager3 = default;
				DeviceProfileManager deviceProfileManager = default;
				int selectedGrade = default;
				while (true)
				{
					DeviceProfileManager deviceProfileManager2;
					int num2;
					switch (num)
					{
					case 0:
						deviceProfileManager2 = deviceProfileManager3;
						num2 = (int)value;
						goto IL_0055;
					case 2:
						deviceProfileManager2 = deviceProfileManager3;
						num2 = 0;
						goto IL_0055;
					case 3:
						{
							deviceProfileManager._selectedGrade = (EGMGrade)selectedGrade;
							((IQualityProfileStore)(DeviceProfileManager.QualityProfileStore)).SetGrade(((int)_selectedGrade));
							((IQualityProfileStore)(DeviceProfileManager.QualityProfileStore)).Save();
							((DeviceProfileManager)(this)).OnDeviceGradeChange(((int)_selectedGrade));
							return;
						}
						IL_0055:
						selectedGrade = num2;
						deviceProfileManager = deviceProfileManager2;
						num = 3;
						continue;
					}
					if (value != (EGMGrade)-1)
					{
						deviceProfileManager3 = this;
						num = 0;
					}
					else
					{
						deviceProfileManager3 = this;
						num = 2;
					}
				}
			}
		}

		public bool IsCustomGrade => ((DeviceProfileManager)(this)).SelectedGrade == (EGMGrade)6;

		private DeviceProfileManager()
		{
		}

		public static void SetConfigProvider(IDeviceProfileConfigProvider provider)
		{
			IDeviceProfileConfigProvider deviceProfileConfigProvider = default;
						goto __obf_state_1198_default;
			__obf_state_1198_1:
				configProvider = deviceProfileConfigProvider;
				if (instance != null)
				{
					goto __obf_state_1198_2;
				}
				return;
			__obf_state_1198_default:
				deviceProfileConfigProvider = provider;
				if (deviceProfileConfigProvider == null)
				{
					deviceProfileConfigProvider = new EmptyDeviceProfileConfigProvider();
				}
				goto __obf_state_1198_1;
			__obf_state_1198_2:
				deviceProfileSelector = DeviceProfileManager.CreateDeviceProfileSelector();
				((DeviceProfileManager)(instance)).InitData();
				return;


		}

		public static void SetInterceptConfigFactory(Func<IDeviceProfileConfigProvider> factory)
		{
			interceptConfigFactory = factory;
		}

		public static void PrepareGradeForIntercept()
		{
			int num;
			if (interceptConfigFactory != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0052;
			IL_0052:
			if (instance != null)
			{
				num = 0;
				goto IL_0008;
			}
			return;
			IL_0008:
			switch (num)
			{
			case 0:
				deviceProfileSelector = DeviceProfileManager.CreateDeviceProfileSelector();
				((DeviceProfileManager)(instance)).InitData();
				return;
			}
			IDeviceProfileConfigProvider deviceProfileConfigProvider = interceptConfigFactory();
			if (deviceProfileConfigProvider == null)
			{
				deviceProfileConfigProvider = new EmptyDeviceProfileConfigProvider();
			}
			configProvider = deviceProfileConfigProvider;
			goto IL_0052;
		}

		public static void SetQualityProfileStore(IQualityProfileStore store)
		{
			IQualityProfileStore qualityProfileStore = default;
						goto __obf_state_1199_default;
			__obf_state_1199_2:
				instance._selectedGrade = (EGMGrade)-1;
				return;
			__obf_state_1199_default:
				qualityProfileStore = store;
				if (qualityProfileStore == null)
				{
					qualityProfileStore = new EmptyQualityProfileStore();
				}
				goto __obf_state_1199_1;
			__obf_state_1199_1:
				DeviceProfileManager.qualityProfileStore = qualityProfileStore;
				ShaderPreLoader.SetQualityProfileReady((((byte)(0))) != 0);
				if (instance != null)
				{
					goto __obf_state_1199_2;
				}
				return;


		}

		private static IDeviceProfileSelector CreateDeviceProfileSelector()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return new PCDeviceProfileSelector(configProvider);
				case 1:
					return new AndroidDeviceProfileSelector(configProvider);
				}
				num = (DeviceProfileManager.IsEmulator() ? 2 : 1);
			}
		}

		public static void InvalidateGmSimulateTabletCache()
		{
			s_gmSimulateTablet = -1;
		}

		public unsafe bool IsQualityAboveDevice(IReadOnlyList<PerformanceType> customCheckTypes)
		{
			int num = 12;
			EGMGrade eGMGrade = default;
			int num2 = default;
			PerformanceLevel performanceLevel = default;
			PerformanceLevel performanceLevel2 = default;
			int num3 = default;
			PerformanceType performanceType = default;
			PerformanceLevelConfig performanceLevelConfig = default;
			while (true)
			{
				switch (num)
				{
				default:
					eGMGrade = ((DeviceProfileManager)(this)).SelectedGrade;
					num2 = (int)((DeviceProfileManager)(this)).GetDeviceGrade();
					if (eGMGrade == (EGMGrade)6)
					{
						if (customCheckTypes != null)
						{
							num = 0;
							break;
						}
						goto IL_004c;
					}
					num = 11;
					break;
				case 10:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					if (performanceLevel > performanceLevel2)
					{
						num = 10;
						break;
					}
					goto IL_01d0;
				case 1:
					num = ((num3 >= customCheckTypes.Count) ? 9 : 2);
					break;
				case 2:
					performanceType = customCheckTypes[num3];
					if (((SerializableDictionaryBase<string, PerformanceLevel, PerformanceLevel>)(performanceLevelConfig.FeatureConfigs)).TryGetValue((string)(performanceType.ToString()), out *(PerformanceLevel*)((UIntPtr)(&performanceLevel2))))
					{
						num = 14;
						break;
					}
					goto IL_01d0;
				case 13:
					return (byte)(0) != 0;
				case 3:
					if ((int)eGMGrade <= 5)
					{
						num = 4;
						break;
					}
					goto IL_0135;
				case 6:
					num3 += 1;
					goto IL_0200;
				case 11:
					if ((int)eGMGrade >= (1))
					{
						num = 3;
						break;
					}
					goto IL_0135;
				case 5:
					num3 = 0;
					goto IL_0200;
				case 0:
					if (((DeviceProfileManager)(this)).TryGetDeviceLevelConfig((num2), out *(PerformanceLevelConfig*)((UIntPtr)(&performanceLevelConfig))))
					{
						num = 5;
						break;
					}
					goto IL_004c;
				case 14:
					if (PerformanceManager.GetCurrentLevel((PerformanceType)((int)performanceType), out *(PerformanceLevel*)((UIntPtr)(&performanceLevel))))
					{
						num = 7;
						break;
					}
					goto IL_01d0;
				case 8:
					return (byte)(0) != 0;
				case 4:
					return (int)eGMGrade > num2;
				case 9:
					{
						return (byte)(0) != 0;
					}
					IL_0200:
					num = 1;
					break;
					IL_004c:
					num = 8;
					break;
					IL_0135:
					num = 13;
					break;
					IL_01d0:
					num = 6;
					break;
				}
			}
		}

		private unsafe bool TryGetDeviceLevelConfig(int deviceGrade, out PerformanceLevelConfig config)
		{
			int num = 7;
			int num2 = default;
			List<PerformanceLevelConfig> list = default;
			object obj2 = default;
			PerformanceLevelConfig performanceLevelConfig = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 10:
					return (byte)(0) != 0;
				default:
					config = null;
					if ((UnityEngine.Object)(PlatformConfig) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0052;
				case 0:
					if (num2 < list.Count)
					{
						num = 5;
						break;
					}
					goto IL_008a;
				case 4:
					obj = null;
					goto IL_0168;
				case 9:
					if (obj2 != null)
					{
						num = 8;
						break;
					}
					goto IL_008a;
				case 1:
					num = (((DeviceProfileManager)(this)).TryGetPlatformLevelConfigs(out *(List<PerformanceLevelConfig>*)((UIntPtr)(&list))) ? 6 : 10);
					break;
				case 5:
				{
					PerformanceLevelConfig performanceLevelConfig2 = list[num2];
					if (performanceLevelConfig2 == null)
					{
						performanceLevelConfig = performanceLevelConfig2;
						num = 4;
					}
					else
					{
						performanceLevelConfig = performanceLevelConfig2;
						num = 3;
					}
					break;
				}
				case 6:
					num2 = ExprUtility.Subtract((deviceGrade), (ExprUtility.Xor((-2097817526), (-2097817525))));
					if (num2 >= 0)
					{
						num = 0;
						break;
					}
					goto IL_008a;
				case 11:
					PlatformConfig = AssetCache.GetCachedAssetAutoLoad<PerformancePlatformConfig>((string)(PerformancePlatformConfig.ResoucePath));
					goto IL_0052;
				case 3:
					obj = performanceLevelConfig.FeatureConfigs;
					goto IL_0168;
				case 2:
					return (byte)(0) != 0;
				case 8:
					{
						config = list[num2];
						return (byte)(1) != 0;
					}
					IL_0168:
					obj2 = obj;
					num = 9;
					break;
					IL_0052:
					num = 1;
					break;
					IL_008a:
					num = 2;
					break;
				}
			}
		}

		public void OnDeviceGradeChange(int forceGrade = -1)
		{
			int num = 2;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 6:
					if (num3 > 5)
					{
						goto IL_014f;
					}
					goto IL_01ba;
				case 9:
					num = ((UnityEngine.Object)(PlatformConfig) == (UnityEngine.Object)(null) ? 10 : 12);
					break;
				case 11:
					((DeviceProfileManager)(this)).ApplyFixedGrade((forceGrade));
					goto IL_00e7;
				case 4:
					num3 = Mathf.Clamp(((int)((DeviceProfileManager)(this)).GetDeviceGrade()), (1), (5));
					goto IL_01ba;
				case 3:
					num3 = num4;
					if (num3 >= ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 6;
						break;
					}
					goto IL_014f;
				case 10:
					Log.LogError((string)("[QualityGrade] PerformancePlatformConfig 加载失败"));
					_lastApplyConfig = null;
					if (forceGrade > 0)
					{
						num2 = forceGrade;
						goto IL_0276;
					}
					num = 7;
					break;
				case 0:
					if (forceGrade <= 0)
					{
						num = 8;
						break;
					}
					goto IL_00f2;
				case 5:
					PlatformConfig = AssetCache.GetCachedAssetAutoLoad<PerformancePlatformConfig>((string)(PerformancePlatformConfig.ResoucePath));
					goto IL_005d;
				case 8:
					if (!((DeviceProfileManager)(this)).IsCustomGrade)
					{
						goto IL_00f2;
					}
					goto IL_0144;
				default:
					if ((UnityEngine.Object)(PlatformConfig) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_005d;
				case 12:
					CoreReportBridge.ReportString((string)("CustomInfo"), (string)("FormFactor"), (string)(((DeviceProfileManager)(this)).FormFactor.ToString()));
					if (forceGrade != 6)
					{
						num = 0;
						break;
					}
					goto IL_0144;
				case 13:
					((DeviceProfileManager)(this)).ApplyCustomGrade();
					goto IL_00e7;
				case 1:
					DeviceProfileManager.ApplyGradeDefaults((ETCPlatform)((int)((DeviceProfileManager)(this)).GetCurrentPlatform()), (num3));
					DeviceProfileManager.LimitStreamingMipRequests();
					((DeviceProfileManager)(this)).InitShaderWarmupLevel();
					PerformanceManager.NotifyQualityChanged();
					return;
				case 7:
					num2 = (int)((DeviceProfileManager)(this)).SelectedGrade;
					goto IL_0276;
				case 14:
					{
						DeviceProfileManager.LimitStreamingMipRequests();
						((DeviceProfileManager)(this)).InitShaderWarmupLevel();
						ShaderPreLoader.SetQualityProfileReady((((((qualityProfileStore is EmptyQualityProfileStore) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
						PerformanceManager.NotifyQualityChanged();
						return;
					}
					IL_00e7:
					num = 14;
					break;
					IL_0144:
					num = 13;
					break;
					IL_005d:
					num = 9;
					break;
					IL_00f2:
					num = 11;
					break;
					IL_014f:
					num = 4;
					break;
					IL_01ba:
					num = 1;
					break;
					IL_0276:
					num4 = num2;
					num = 3;
					break;
				}
			}
		}

		private static void LimitStreamingMipRequests()
		{
						goto __obf_state_1200_default;
			__obf_state_1200_2:
				if (QualitySettings.streamingMipmapsActive)
				{
					goto __obf_state_1200_0;
				}
				return;
			__obf_state_1200_0:
				if (QualitySettings.streamingMipmapsMaxFileIORequests > 16)
				{
					goto __obf_state_1200_1;
				}
				return;
			__obf_state_1200_default:
				if (Application.isPlaying)
				{
					goto __obf_state_1200_2;
				}
				return;
			__obf_state_1200_1:
				QualitySettings.streamingMipmapsMaxFileIORequests = (16);
				Log.LogInfo((string)(ZString.Format((string)("[QualityGrade] quality={0} streamingMipmapsMaxFileIORequests={1}"), (QualitySettings.GetQualityLevel()), (QualitySettings.streamingMipmapsMaxFileIORequests))));
				return;


		}

		public void InitShaderWarmupLevel()
		{
			ShaderPreLoader.SetWarmupQuality(((int)((DeviceProfileManager)(this)).GetDeviceGrade()));
		}

		private unsafe void ApplyFixedGrade(int forceGrade)
		{
			int num = 15;
			int num8 = default;
			List<PerformanceLevelConfig> list = default;
			int num4 = default;
			ETCPlatform eTCPlatform = default;
			int num9 = default;
			PerformanceLevelConfig performanceLevelConfig = default;
			int num5 = default;
			Dictionary<string, CustomSetting> dictionary = default;
			KeyValuePair<string, CustomSetting> current = default;
			int num3 = default;
			PerformanceLevel performanceLevel = default;
			while (true)
			{
				int num6;
				int num7;
				switch (num)
				{
				case 11:
					if (num8 >= list.Count)
					{
						goto IL_00fa;
					}
					num = 9;
					break;
				case 4:
					if (forceGrade <= 0)
					{
						num = 10;
						break;
					}
					num6 = forceGrade;
					goto IL_0257;
				case 0:
					num7 = ((_lastApplyGrade == num4) ? 1 : 0);
					goto IL_0265;
				case 6:
					CoreReportBridge.ReportInt((string)("CustomInfo"), (string)("CurrGrade"), (num4));
					return;
				case 1:
					_lastApplyConfig = null;
					DeviceProfileManager.ApplyGradeDefaults((ETCPlatform)((int)eTCPlatform), (num4));
					return;
				case 14:
					num7 = 0;
					goto IL_0265;
				case 8:
					if (!QualityDetailOverride.HasOverride())
					{
						num = 5;
						break;
					}
					goto IL_013f;
				case 10:
					num6 = (int)((DeviceProfileManager)(this)).SelectedGrade;
					goto IL_0257;
				case 2:
					if (_lastApplyPlatform == eTCPlatform)
					{
						num = 0;
						break;
					}
					goto IL_013f;
				case 13:
					if (num9 == 0)
					{
						num = 7;
						break;
					}
					return;
				case 5:
					if (_lastApplyConfig == performanceLevelConfig)
					{
						num = 2;
						break;
					}
					goto IL_013f;
				case 9:
					performanceLevelConfig = list[num8];
					eTCPlatform = ((DeviceProfileManager)(this)).GetCurrentPlatform();
					if (forceGrade == -1 && PerformanceManager.initialized)
					{
						num = 8;
						break;
					}
					goto IL_013f;
				case 12:
					num4 = num5;
					num8 = num4 - (1);
					if (num8 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 11;
						break;
					}
					goto IL_00fa;
				case 7:
					num = ((!PerformanceManager.TryPrepareGradeSettings(out *(Dictionary<string, CustomSetting>*)((UIntPtr)(&dictionary)), (((((forceGrade == -1) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0)) ? 1 : 3);
					break;
				default:
					if (((DeviceProfileManager)(this)).TryGetPlatformLevelConfigs(out *(List<PerformanceLevelConfig>*)((UIntPtr)(&list))))
					{
						num = 4;
						break;
					}
					return;
				case 3:
					{
						int num2 = 0;
						Dictionary<string, CustomSetting>.Enumerator enumerator = dictionary.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0430:
								num = 5;
								while (true)
								{
									switch (num)
									{
									case 8:
										if ((UnityEngine.Object)(current.Value) != (UnityEngine.Object)(null))
										{
											num = 3;
											continue;
										}
										break;
									case 7:
										num3 = Mathf.Clamp(((int)performanceLevel), (0), (9));
										if (num3 != (int)performanceLevel)
										{
											num = 2;
											continue;
										}
										goto IL_033b;
									case 6:
										if (!((SerializableDictionaryBase<string, PerformanceLevel, PerformanceLevel>)(performanceLevelConfig.FeatureConfigs)).TryGetValue((string)(current.Key), out *(PerformanceLevel*)((UIntPtr)(&performanceLevel))))
										{
											goto IL_043c;
										}
										num = 7;
										continue;
									case 5:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0295;
										}
										num = 4;
										continue;
									default:
										current = enumerator.Current;
										if (!(UnityEngine.Object)(current.Value) == (UnityEngine.Object)(null))
										{
											num = 1;
											continue;
										}
										goto IL_043c;
									case 0:
									{
										bool flag = QualityDetailOverride.RestoreOriginalDetail((CustomSetting)(current.Value));
										((IQualityProfileStore)(DeviceProfileManager.QualityProfileStore)).ClearDetailConfig((string)(current.Key));
										DeviceProfileManager.ApplyDetail((CustomSetting)(current.Value), (string)(current.Key), (PerformanceLevel)(num3), ((flag ? ((byte)1) : ((byte)0))) != 0);
										num2 += 1;
										break;
									}
									case 2:
										Log.LogError((string)(ZString.Format((string)("[QualityGrade] 档位配置越界 key={0} value={1}"), (string)(current.Key), ((int)performanceLevel))));
										goto IL_033b;
									case 1:
										if (performanceLevelConfig.FeatureConfigs != null)
										{
											num = 6;
											continue;
										}
										goto IL_043c;
									case 3:
										{
											QualityDetailOverride.RestoreOriginalDetail((CustomSetting)(current.Value));
											((IQualityProfileStore)(DeviceProfileManager.QualityProfileStore)).ClearDetailConfig((string)(current.Key));
											break;
										}
										IL_033b:
										num = 0;
										continue;
										IL_043c:
										num = 8;
										continue;
									}
									goto IL_0430;
									continue;
									end_IL_0295:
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
						_lastApplyPlatform = eTCPlatform;
						_lastApplyGrade = num4;
						_lastApplyConfig = performanceLevelConfig;
						((IQualityProfileStore)(DeviceProfileManager.QualityProfileStore)).Save();
						Log.LogInfo((string)(ZString.Format((string)("[QualityGrade] 固定档{0} 回写细项 count={1}"), (num4), (num2))));
						CoreReportBridge.ReportInt((string)("CustomInfo"), (string)("CurrGrade"), (num4));
						DeviceProfileManager.ApplyGradeDefaults((ETCPlatform)((int)eTCPlatform), (num4));
						return;
					}
					IL_0257:
					num5 = num6;
					num = 12;
					break;
					IL_013f:
					num = 14;
					break;
					IL_0265:
					num9 = num7;
					num = 13;
					break;
					IL_00fa:
					num = 6;
					break;
				}
			}
		}

		private static void ApplyGradeDefaults(ETCPlatform platform, int grade)
		{
			DeviceProfileManager.ApplyUnityQualityLevel((ETCPlatform)((int)platform), (grade));
			AssetCache.ApplyCachedCapacityByGrade((grade));
			DeviceGradeRTFormat.SetDeviceGrade((grade));
		}

		private unsafe void ApplyCustomGrade()
		{
			int num = 0;
			List<PerformanceLevelConfig> list = default;
			Dictionary<string, CustomSetting> dictionary = default;
			int num4 = default;
			PerformanceLevelConfig performanceLevelConfig = default;
			KeyValuePair<string, CustomSetting> current = default;
			PerformanceLevel performanceLevel = default;
			bool flag = default;
			PerformanceLevel performanceLevel2 = default;
			int num3 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((DeviceProfileManager)(this)).TryGetPlatformLevelConfigs(out *(List<PerformanceLevelConfig>*)((UIntPtr)(&list))))
					{
						num = 1;
						break;
					}
					goto IL_0101;
				default:
					num = (PerformanceManager.TryPrepareGradeSettings(out *(Dictionary<string, CustomSetting>*)((UIntPtr)(&dictionary)), (((byte)(0))) != 0) ? 3 : 2);
					break;
				case 4:
					if (num4 < list.Count)
					{
						num = 6;
						break;
					}
					goto IL_0101;
				case 1:
					num4 = ExprUtility.Subtract(((int)((DeviceProfileManager)(this)).GetDeviceGrade()), (ExprUtility.Xor((-2097817526), (-2097817525))));
					if (num4 >= 0)
					{
						num = 4;
						break;
					}
					goto IL_0101;
				case 2:
					Log.LogWarning((string)("[QualityGrade] 自定义档失败：画质细项未加载"));
					return;
				case 3:
					performanceLevelConfig = null;
					if (!((IQualityProfileStore)(DeviceProfileManager.QualityProfileStore)).HasAnyDetail())
					{
						num = 7;
						break;
					}
					goto IL_0101;
				case 6:
					performanceLevelConfig = list[num4];
					goto IL_0101;
				case 5:
					{
						int num2 = ExprUtility.Multiply((-1691519837), (0));
						Dictionary<string, CustomSetting>.Enumerator enumerator = dictionary.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01e0:
								num = 4;
								while (true)
								{
									switch (num)
									{
									case 5:
										DeviceProfileManager.ApplyDetail((CustomSetting)(current.Value), (string)(current.Key), (PerformanceLevel)((int)performanceLevel), ((flag ? ((byte)1) : ((byte)0))) != 0);
										num2 = ExprUtility.Add((num2), (1));
										break;
									case 6:
										if (!((SerializableDictionaryBase<string, PerformanceLevel, PerformanceLevel>)(performanceLevelConfig.FeatureConfigs)).TryGetValue((string)(current.Key), out *(PerformanceLevel*)((UIntPtr)(&performanceLevel2))))
										{
											break;
										}
										num3 = (int)performanceLevel2;
										goto IL_0251;
									case 1:
										Log.LogInfo((string)(ZString.Format((string)("[QualityGrade] 自定义档细项 {0} level={1} 当前平台不可选，改用 {2}"), (string)(current.Key), (num3), ((int)performanceLevel))));
										goto IL_021d;
									case 9:
										if (num3 > 9)
										{
											goto IL_020c;
										}
										goto IL_0251;
									case 7:
										if (performanceLevelConfig.FeatureConfigs != null)
										{
											num = 6;
											continue;
										}
										break;
									case 3:
										if (num3 >= 0)
										{
											num = 9;
											continue;
										}
										goto IL_020c;
									case 2:
										QualityDetailOverride.RememberOriginal((CustomSetting)(current.Value));
										flag = QualityDetailOverride.TryApplySavedConfig((CustomSetting)(current.Value));
										if (((IQualityProfileStore)(DeviceProfileManager.QualityProfileStore)).TryGetDetail((string)(current.Key), out *(int*)((UIntPtr)(&num3)), out *(string*)((UIntPtr)(&text))))
										{
											num = 3;
											continue;
										}
										goto IL_020c;
									default:
										current = enumerator.Current;
										if (!(UnityEngine.Object)(current.Value) == (UnityEngine.Object)(null))
										{
											num = 2;
											continue;
										}
										break;
									case 4:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0165;
									case 8:
										{
											performanceLevel = PerformanceManager.ResolveSelectableLevel((string)(current.Key), (PerformanceLevel)(num3));
											if (performanceLevel != (PerformanceLevel)num3)
											{
												num = 1;
												continue;
											}
											goto IL_021d;
										}
										IL_020c:
										if (performanceLevelConfig != null)
										{
											num = 7;
											continue;
										}
										break;
										IL_0251:
										num = 8;
										continue;
										IL_021d:
										num = 5;
										continue;
									}
									goto IL_01e0;
									continue;
									end_IL_0165:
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
						_lastApplyConfig = null;
						((IQualityProfileStore)(DeviceProfileManager.QualityProfileStore)).Save();
						Log.LogInfo((string)(ZString.Format((string)("[QualityGrade] 自定义档生效 count={0}"), (num2))));
						CoreReportBridge.ReportInt((string)("CustomInfo"), (string)("CurrGrade"), (6));
						return;
					}
					IL_0101:
					num = 5;
					break;
				}
			}
		}

		private static void ApplyDetail(CustomSetting setting, string key, PerformanceLevel level, bool reapplyIfSame)
		{
						goto __obf_state_1201_default;
			__obf_state_1201_default:
				if (((((CustomSetting)(setting)).SetLevel((PerformanceLevel)((int)level)) ? 1 : 0) == 0) & reapplyIfSame)
				{
					goto __obf_state_1201_0;
				}
				goto IL_0022;
			__obf_state_1201_0:
				((CustomSetting)(setting)).ReApplySetting();
				goto IL_0022;
			__obf_state_1201_1:
				{
					((IQualityProfileStore)(DeviceProfileManager.QualityProfileStore)).SetDetailLevel((string)(key), ((int)level));
					return;
				}
			IL_0022:
				goto __obf_state_1201_1;


		}

		private bool TryGetPlatformLevelConfigs(out List<PerformanceLevelConfig> configs)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				default:
					configs = null;
					num = ((!(UnityEngine.Object)(PlatformConfig) == (UnityEngine.Object)(null)) ? 1 : 2);
					break;
				case 1:
					configs = ((PerformancePlatformConfig)(PlatformConfig)).GetLevelConfigs((ETCPlatform)((int)((DeviceProfileManager)(this)).GetCurrentPlatform()), ((((DeviceProfileManager)(this)).IsTablet ? ((byte)1) : ((byte)0))) != 0);
					return configs != null;
				}
			}
		}

		private static void ApplyUnityQualityLevel(ETCPlatform platform, int deviceGrade)
		{
			int num = 1;
			int num2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = DeviceProfileManager.FindQualityIndex((string)(text));
					num = ((num2 >= ExprUtility.Multiply((-1691519837), (0))) ? 3 : 0);
					continue;
				case 0:
					Log.Error((string)(ZString.Format((string)("ApplyUnityQualityLevel 找不到 QualitySettings 档位: {0}"), (string)(text))));
					return;
				case 3:
					if (QualitySettings.GetQualityLevel() == num2)
					{
						return;
					}
					num = 4;
					continue;
				case 4:
					QualitySettings.SetQualityLevel((num2), (((byte)(1))) != 0);
					Log.LogInfo((string)(ZString.Format((string)("ApplyUnityQualityLevel platform={0} grade={1} quality={2}({3})"), (ETCPlatform)((int)platform), (deviceGrade), (string)(text), (num2))));
					return;
				}
				text = DeviceProfileManager.ResolveUnityQualityName((ETCPlatform)((int)platform), (deviceGrade));
				if (string.IsNullOrEmpty(text))
				{
					return;
				}
				num = 2;
			}
		}

		private static string ResolveUnityQualityName(ETCPlatform platform, int deviceGrade)
		{
			int num = 5;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 4:
					if (deviceGrade >= 2)
					{
						return "Low";
					}
					return "Very Low";
				case 0:
					if (num3 == 0)
					{
						return null;
					}
					num = 3;
					continue;
				case 2:
					num2 = ((platform == (ETCPlatform)3) ? 1 : 0);
					break;
				case 3:
					if (deviceGrade >= 4)
					{
						return "Medium";
					}
					num = 4;
					continue;
				case 1:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				default:
					num = ((platform == (ETCPlatform)2) ? 1 : 2);
					continue;
				}
				num3 = num2;
				num = 0;
			}
		}

		private static int FindQualityIndex(string qualityName)
		{
			int num2 = default;
			string[] array = default;
						goto __obf_state_1202_default;
			__obf_state_1202_2:
				if (num2 < array.Length)
				{
					goto __obf_state_1202_1;
				}
				return -1;
			__obf_state_1202_1:
				if (!(array[num2] == qualityName))
				{
					goto __obf_state_1202_0;
				}
				return num2;
			__obf_state_1202_0:
				num2 += 1;
				goto IL_0038;
			__obf_state_1202_default:
				{
					array = QualitySettings.names;
					num2 = 0;
					goto IL_0038;
				}
			IL_0038:
				goto __obf_state_1202_2;


		}

		public ETCPlatform GetCurrentPlatform()
		{
			return (ETCPlatform)2;
		}

		public ETCQualityGrade GetDeviceGrade()
		{
			ETCQualityGrade eTCQualityGrade = ((IDeviceProfileSelector)(deviceProfileSelector)).GetDeviceGrade();
			Log.LogInfo((string)(ZString.Format((string)("currGrade: {0}"), (ETCQualityGrade)((int)eTCQualityGrade))));
			return eTCQualityGrade;
		}

		public bool IsInBlackList()
		{
			return ((IDeviceProfileSelector)(deviceProfileSelector)).IsInBlackList();
		}

		private void InitData()
		{
			((IDeviceProfileSelector)(deviceProfileSelector)).InitData();
		}

		public string GetGPUFamily()
		{
			return ((IDeviceProfileSelector)(deviceProfileSelector)).GetGPUFamily();
		}

		public string GetGLVersion()
		{
			return ((IDeviceProfileSelector)(deviceProfileSelector)).GetGLVersion();
		}

		public string GetDeviceModel()
		{
			return ((IDeviceProfileSelector)(deviceProfileSelector)).GetDeviceModel();
		}

		public string GetDeviceMake()
		{
			return ((IDeviceProfileSelector)(deviceProfileSelector)).GetDeviceMake();
		}

		public string GetOSVersion()
		{
			return ((IDeviceProfileSelector)(deviceProfileSelector)).GetOSVersion();
		}

		public int GetMemorySizeInGB()
		{
			return ((IDeviceProfileSelector)(deviceProfileSelector)).GetMemorySizeInGB();
		}

		public int GetCPUNumCores()
		{
			return ((IDeviceProfileSelector)(deviceProfileSelector)).GetCPUNumCores();
		}

		public int GetCPUMaxFreq()
		{
			return ((IDeviceProfileSelector)(deviceProfileSelector)).GetCPUMaxFreq();
		}

		public static bool IsEmulator()
		{
			return AndroidEmulatorDetect.Detect();
		}

		public static bool IsMSAAKnownProblematicGPU()
		{
			int num = 6;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (!text.Contains("405"))
					{
						num = 15;
						break;
					}
					goto IL_01ad;
				default:
					text = SystemInfo.graphicsDeviceName.ToLower();
					num = ((!text.Contains("mali")) ? 10 : 3);
					break;
				case 1:
					num = (text.Contains("sgx") ? 8 : 4);
					break;
				case 0:
					return (byte)(1) != 0;
				case 14:
					if (!text.Contains("420"))
					{
						num = 2;
						break;
					}
					goto IL_01ad;
				case 2:
					if (!text.Contains("430"))
					{
						goto IL_00b5;
					}
					goto IL_01ad;
				case 3:
					return (byte)(1) != 0;
				case 16:
					return (byte)(1) != 0;
				case 9:
					if (!text.Contains("320"))
					{
						num = 13;
						break;
					}
					goto IL_01ad;
				case 13:
					if (!text.Contains("330"))
					{
						num = 5;
						break;
					}
					goto IL_01ad;
				case 12:
					num = ((!text.Contains("mali-4")) ? 1 : 16);
					break;
				case 15:
					if (!text.Contains("418"))
					{
						num = 14;
						break;
					}
					goto IL_01ad;
				case 10:
					if (text.Contains("adreno"))
					{
						num = 11;
						break;
					}
					goto IL_00b5;
				case 8:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 11:
					if (!text.Contains("305"))
					{
						num = 7;
						break;
					}
					goto IL_01ad;
				case 7:
					if (!text.Contains("306"))
					{
						num = 9;
						break;
					}
					goto IL_01ad;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_00b5:
					num = 12;
					break;
					IL_01ad:
					num = 0;
					break;
				}
			}
		}
	}
}
