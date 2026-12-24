namespace VGame.ModelView.Profile.DeviceProfile
{
	public sealed class CfgDeviceProfileConfigProvider : IDeviceProfileConfigProvider
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<IDeviceProfileConfigProvider> <>9__3_0;

			public static Func<AndroidCpuIds, AndroidCpuAliasRule> <>9__6_0;

			public static Func<AndroidCpuDevices, AndroidCpuGradeRule> <>9__6_1;

			public static Func<SpecialDevices, DeviceProfileSpecialRule> <>9__6_2;

			public static Func<cfg.Profile.DeviceProfile, DeviceProfileGradeRule> <>9__6_3;

			public static Func<IOSDevicesId, IOSDeviceIdRule> <>9__6_4;

			public static Func<PCCpuDevices, PCDeviceGradeRule> <>9__6_5;

			public static Func<PCGpuDevices, PCDeviceGradeRule> <>9__6_6;

			public static Func<PCCpuHedtRules, PCCpuHedtRule> <>9__6_7;

			public static Func<PCCpuGenerationRules, PCCpuGenerationRule> <>9__6_8;

			internal IDeviceProfileConfigProvider <RegisterInterceptReload>b__3_0()
			{
				return new CfgDeviceProfileConfigProvider
				{
					ForceReadBytes = ((byte)(1) != 0)
				};
			}

			internal AndroidCpuAliasRule <BuildConfig>b__6_0(AndroidCpuIds item)
			{
				return new AndroidCpuAliasRule(((AndroidCpuIds)(item)).ChipName, ((AndroidCpuIds)(item)).MaxCpuFreq, ((AndroidCpuIds)(item)).CPUName);
			}

			internal AndroidCpuGradeRule <BuildConfig>b__6_1(AndroidCpuDevices item)
			{
				return new AndroidCpuGradeRule(((AndroidCpuDevices)(item)).Grade, ((AndroidCpuDevices)(item)).CPUNameRegax, ((AndroidCpuDevices)(item)).CPURegaxValue);
			}

			internal DeviceProfileSpecialRule <BuildConfig>b__6_2(SpecialDevices item)
			{
				return new DeviceProfileSpecialRule(CfgDeviceProfileConfigProvider.ToPlatform((EDeviceType)((int)((SpecialDevices)(item)).DeviceType)), CfgDeviceProfileConfigProvider.ToMatchType((EDeviceMatchType)((int)((SpecialDevices)(item)).MatchType)), ((SpecialDevices)(item)).MatchValue, ((SpecialDevices)(item)).Grade);
			}

			internal DeviceProfileGradeRule <BuildConfig>b__6_3(cfg.Profile.DeviceProfile item)
			{
				return new DeviceProfileGradeRule(CfgDeviceProfileConfigProvider.ToPlatform((EDeviceType)((int)((DeviceProfile)(item)).DeviceType)), ((DeviceProfile)(item)).Grade, ((DeviceProfile)(item)).CPU, ((DeviceProfile)(item)).CPUFrequency, ((DeviceProfile)(item)).Mermroy, ((DeviceProfile)(item)).GPUNameRegax, ((DeviceProfile)(item)).CPUNameRegax);
			}

			internal IOSDeviceIdRule <BuildConfig>b__6_4(IOSDevicesId item)
			{
				return new IOSDeviceIdRule(((IOSDevicesId)(item)).CpuId, ((IOSDevicesId)(item)).DeviceIds);
			}

			internal PCDeviceGradeRule <BuildConfig>b__6_5(PCCpuDevices item)
			{
				return new PCDeviceGradeRule(((PCCpuDevices)(item)).Grade, ((PCCpuDevices)(item)).MatchName, ((PCCpuDevices)(item)).BaseFreq, ExprUtility.Multiply((-1691519837), (0)));
			}

			internal PCDeviceGradeRule <BuildConfig>b__6_6(PCGpuDevices item)
			{
				return new PCDeviceGradeRule(((PCGpuDevices)(item)).Grade, ((PCGpuDevices)(item)).MatchName, 1913848805, ((PCGpuDevices)(item)).VramMb);
			}

			internal PCCpuHedtRule <BuildConfig>b__6_7(PCCpuHedtRules item)
			{
				return new PCCpuHedtRule(((PCCpuHedtRules)(item)).MatchKeyword, ((PCCpuHedtRules)(item)).MinThreads, ((PCCpuHedtRules)(item)).Grade);
			}

			internal PCCpuGenerationRule <BuildConfig>b__6_8(PCCpuGenerationRules item)
			{
				return new PCCpuGenerationRule(((PCCpuGenerationRules)(item)).Brand, ((PCCpuGenerationRules)(item)).Tier, ((PCCpuGenerationRules)(item)).Generation, ((PCCpuGenerationRules)(item)).Grade);
			}
		}

		private Tables cachedTables;

		private DeviceProfileConfig cachedConfig;

		public bool ForceReadBytes;

		public static void RegisterInterceptReload()
		{
			int num = 1;
			Func<IDeviceProfileConfigProvider> func = default;
			while (true)
			{
				Func<IDeviceProfileConfigProvider> func2;
				switch (num)
				{
				default:
					func2 = <>c.<>9__3_0;
					if (func2 == null)
					{
						func = func2;
						num = 2;
						break;
					}
					goto IL_004f;
				case 2:
					func2 = (<>c.<>9__3_0 = () => new CfgDeviceProfileConfigProvider
					{
						ForceReadBytes = ((byte)(1) != 0)
					});
					goto IL_004f;
				case 0:
					{
						DeviceProfileManager.SetInterceptConfigFactory((Func<IDeviceProfileConfigProvider>)(func));
						return;
					}
					IL_004f:
					func = func2;
					num = 0;
					break;
				}
			}
		}

		public DeviceProfileConfig GetConfig()
		{
			int num = 7;
			Tables tables = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (cachedConfig != null)
					{
						num = 1;
						break;
					}
					goto IL_0070;
				case 4:
					return DeviceProfileConfig.Empty;
				case 0:
					if (!CfgManager.IsLoaded)
					{
						goto IL_010e;
					}
					num = 5;
					break;
				default:
					if (!ForceReadBytes)
					{
						num = 0;
						break;
					}
					goto IL_010e;
				case 2:
					ForceReadBytes = (byte)(0) != 0;
					cachedTables = null;
					cachedConfig = CfgDeviceProfileConfigProvider.BuildFromDeviceTables();
					return cachedConfig;
				case 5:
					tables = CfgManager.tables;
					num = ((tables != null) ? 8 : 4);
					break;
				case 1:
					return cachedConfig;
				case 8:
					if (tables == cachedTables)
					{
						num = 6;
						break;
					}
					goto IL_0070;
				case 3:
					{
						cachedConfig = CfgDeviceProfileConfigProvider.BuildConfig((TbAndroidCpuIds)(((Tables)(tables)).TbAndroidCpuIds), (TbAndroidCpuDevices)(((Tables)(tables)).TbAndroidCpuDevices), (TbSpecialDevices)(((Tables)(tables)).TbSpecialDevices), (TbDeviceProfile)(((Tables)(tables)).TbDeviceProfile), (TbIOSDevicesId)(((Tables)(tables)).TbIOSDevicesId), (TbPCCpuDevices)(((Tables)(tables)).TbPCCpuDevices), (TbPCGpuDevices)(((Tables)(tables)).TbPCGpuDevices), (TbPCCpuHedtRules)(((Tables)(tables)).TbPCCpuHedtRules), (TbPCCpuGenerationRules)(((Tables)(tables)).TbPCCpuGenerationRules));
						cachedTables = tables;
						return cachedConfig;
					}
					IL_010e:
					num = 2;
					break;
					IL_0070:
					num = 3;
					break;
				}
			}
		}

		private static DeviceProfileConfig BuildFromDeviceTables()
		{
			Dictionary<string, object> dictionary = CfgManager.GetDeviceTables();
			return CfgDeviceProfileConfigProvider.BuildConfig((TbAndroidCpuIds)(dictionary["Profile.TbAndroidCpuIds"] as TbAndroidCpuIds), (TbAndroidCpuDevices)(dictionary["Profile.TbAndroidCpuDevices"] as TbAndroidCpuDevices), (TbSpecialDevices)(dictionary["Profile.TbSpecialDevices"] as TbSpecialDevices), (TbDeviceProfile)(dictionary["Profile.TbDeviceProfile"] as TbDeviceProfile), (TbIOSDevicesId)(dictionary["Profile.TbIOSDevicesId"] as TbIOSDevicesId), (TbPCCpuDevices)(dictionary["Profile.TbPCCpuDevices"] as TbPCCpuDevices), (TbPCGpuDevices)(dictionary["Profile.TbPCGpuDevices"] as TbPCGpuDevices), (TbPCCpuHedtRules)(dictionary["Profile.TbPCCpuHedtRules"] as TbPCCpuHedtRules), (TbPCCpuGenerationRules)(dictionary["Profile.TbPCCpuGenerationRules"] as TbPCCpuGenerationRules));
		}

		private static DeviceProfileConfig BuildConfig(TbAndroidCpuIds tbAndroidCpuIds, TbAndroidCpuDevices TbAndroidCpuDevices, TbSpecialDevices TbSpecialDevices, TbDeviceProfile TbDeviceProfile, TbIOSDevicesId TbIOSDevicesId, TbPCCpuDevices tbPCCpuDevices, TbPCGpuDevices tbPCGpuDevices, TbPCCpuHedtRules tbPCCpuHedtRules, TbPCCpuGenerationRules tbPCCpuGenerationRules)
		{
			int num;
			if (tbAndroidCpuIds != null)
			{
				num = 19;
				goto IL_000b;
			}
			object obj = null;
			goto IL_05a9;
			IL_05a9:
			object obj2 = obj;
			num = 30;
			goto IL_000b;
			IL_000b:
			IEnumerable<AndroidCpuAliasRule> enumerable162 = default;
			IEnumerable<AndroidCpuGradeRule> enumerable161 = default;
			IEnumerable<DeviceProfileSpecialRule> enumerable160 = default;
			IEnumerable<DeviceProfileGradeRule> enumerable159 = default;
			Func<IOSDevicesId, IOSDeviceIdRule> func15 = default;
			List<IOSDevicesId> list15 = default;
			IEnumerable<DeviceProfileGradeRule> enumerable178 = default;
			IEnumerable<DeviceProfileSpecialRule> enumerable179 = default;
			IEnumerable<AndroidCpuGradeRule> enumerable180 = default;
			IEnumerable<AndroidCpuAliasRule> enumerable181 = default;
			IEnumerable<AndroidCpuAliasRule> enumerable108 = default;
			IEnumerable<AndroidCpuGradeRule> enumerable110 = default;
			IEnumerable<DeviceProfileSpecialRule> enumerable112 = default;
			IEnumerable<DeviceProfileGradeRule> enumerable114 = default;
			IEnumerable<IOSDeviceIdRule> enumerable116 = default;
			IEnumerable<PCDeviceGradeRule> enumerable118 = default;
			List<PCGpuDevices> list9 = default;
			IEnumerable<AndroidCpuAliasRule> enumerable16 = default;
			IEnumerable<AndroidCpuGradeRule> enumerable14 = default;
			List<SpecialDevices> list = default;
			IEnumerable<AndroidCpuAliasRule> enumerable148 = default;
			IEnumerable<AndroidCpuGradeRule> enumerable149 = default;
			IEnumerable<DeviceProfileSpecialRule> enumerable150 = default;
			IEnumerable<DeviceProfileGradeRule> enumerable151 = default;
			IEnumerable<IOSDeviceIdRule> enumerable152 = default;
			IEnumerable<PCDeviceGradeRule> enumerable153 = default;
			IEnumerable<PCDeviceGradeRule> enumerable154 = default;
			IEnumerable<PCCpuHedtRule> enumerable155 = default;
			Func<PCCpuGenerationRules, PCCpuGenerationRule> func6 = default;
			List<PCCpuGenerationRules> list6 = default;
			IEnumerable<PCCpuHedtRule> enumerable105 = default;
			IEnumerable<PCDeviceGradeRule> enumerable103 = default;
			IEnumerable<PCDeviceGradeRule> enumerable101 = default;
			IEnumerable<IOSDeviceIdRule> enumerable99 = default;
			IEnumerable<DeviceProfileGradeRule> enumerable97 = default;
			IEnumerable<DeviceProfileSpecialRule> enumerable95 = default;
			IEnumerable<AndroidCpuGradeRule> enumerable93 = default;
			IEnumerable<AndroidCpuAliasRule> enumerable91 = default;
			IEnumerable<AndroidCpuAliasRule> enumerable79 = default;
			IEnumerable<AndroidCpuGradeRule> enumerable81 = default;
			IEnumerable<DeviceProfileSpecialRule> enumerable83 = default;
			Func<cfg.Profile.DeviceProfile, DeviceProfileGradeRule> func12 = default;
			List<cfg.Profile.DeviceProfile> list12 = default;
			IEnumerable<DeviceProfileSpecialRule> enumerable166 = default;
			IEnumerable<AndroidCpuGradeRule> enumerable167 = default;
			IEnumerable<AndroidCpuAliasRule> enumerable168 = default;
			IEnumerable<AndroidCpuAliasRule> enumerable54 = default;
			IEnumerable<AndroidCpuAliasRule> enumerable52 = default;
			List<AndroidCpuDevices> list5 = default;
			Func<AndroidCpuDevices, AndroidCpuGradeRule> func5 = default;
			IEnumerable<AndroidCpuAliasRule> enumerable50 = default;
			IEnumerable<AndroidCpuGradeRule> enumerable49 = default;
			IEnumerable<DeviceProfileSpecialRule> enumerable48 = default;
			IEnumerable<DeviceProfileGradeRule> enumerable47 = default;
			IEnumerable<IOSDeviceIdRule> enumerable46 = default;
			IEnumerable<PCDeviceGradeRule> enumerable45 = default;
			IEnumerable<PCDeviceGradeRule> enumerable44 = default;
			Func<PCCpuHedtRules, PCCpuHedtRule> func3 = default;
			List<PCCpuHedtRules> list3 = default;
			IEnumerable<PCDeviceGradeRule> enumerable18 = default;
			IEnumerable<PCDeviceGradeRule> enumerable20 = default;
			IEnumerable<IOSDeviceIdRule> enumerable22 = default;
			IEnumerable<DeviceProfileGradeRule> enumerable24 = default;
			IEnumerable<DeviceProfileSpecialRule> enumerable26 = default;
			IEnumerable<AndroidCpuGradeRule> enumerable28 = default;
			IEnumerable<AndroidCpuAliasRule> enumerable30 = default;
			IEnumerable<AndroidCpuAliasRule> enumerable13 = default;
			IEnumerable<AndroidCpuGradeRule> enumerable12 = default;
			IEnumerable<DeviceProfileSpecialRule> enumerable11 = default;
			IEnumerable<DeviceProfileGradeRule> enumerable10 = default;
			IEnumerable<IOSDeviceIdRule> enumerable9 = default;
			IEnumerable<AndroidCpuAliasRule> enumerable129 = default;
			IEnumerable<AndroidCpuGradeRule> enumerable131 = default;
			IEnumerable<DeviceProfileSpecialRule> enumerable133 = default;
			IEnumerable<DeviceProfileGradeRule> enumerable135 = default;
			IEnumerable<IOSDeviceIdRule> enumerable137 = default;
			List<PCCpuDevices> list10 = default;
			IEnumerable<AndroidCpuAliasRule> enumerable127 = default;
			IEnumerable<AndroidCpuGradeRule> enumerable126 = default;
			IEnumerable<DeviceProfileSpecialRule> enumerable125 = default;
			IEnumerable<DeviceProfileGradeRule> enumerable124 = default;
			IEnumerable<IOSDeviceIdRule> enumerable123 = default;
			IEnumerable<PCDeviceGradeRule> enumerable122 = default;
			IEnumerable<PCDeviceGradeRule> enumerable121 = default;
			object obj18 = default;
			IEnumerable<AndroidCpuAliasRule> enumerable89 = default;
			IEnumerable<AndroidCpuGradeRule> enumerable88 = default;
			Func<SpecialDevices, DeviceProfileSpecialRule> func = default;
			Func<AndroidCpuIds, AndroidCpuAliasRule> func17 = default;
			List<AndroidCpuIds> list17 = default;
			IEnumerable<AndroidCpuAliasRule> enumerable77 = default;
			IEnumerable<AndroidCpuGradeRule> enumerable76 = default;
			IEnumerable<DeviceProfileSpecialRule> enumerable75 = default;
			IEnumerable<DeviceProfileGradeRule> enumerable74 = default;
			IEnumerable<IOSDeviceIdRule> enumerable73 = default;
			IEnumerable<PCDeviceGradeRule> enumerable72 = default;
			Func<PCGpuDevices, PCDeviceGradeRule> func10 = default;
			Func<PCCpuDevices, PCDeviceGradeRule> func9 = default;
			IEnumerable<AndroidCpuAliasRule> enumerable86 = default;
			IEnumerable<AndroidCpuGradeRule> enumerable85 = default;
			IEnumerable<DeviceProfileSpecialRule> enumerable84 = default;
			object obj13 = default;
			IEnumerable<AndroidCpuAliasRule> enumerable145 = default;
			IEnumerable<AndroidCpuGradeRule> enumerable147 = default;
			object obj22 = default;
			IEnumerable<AndroidCpuAliasRule> enumerable53 = default;
			object obj8 = default;
			IEnumerable<AndroidCpuAliasRule> enumerable63 = default;
			IEnumerable<AndroidCpuGradeRule> enumerable65 = default;
			IEnumerable<DeviceProfileSpecialRule> enumerable67 = default;
			IEnumerable<DeviceProfileGradeRule> enumerable69 = default;
			IEnumerable<IOSDeviceIdRule> enumerable71 = default;
			object obj11 = default;
			IEnumerable<AndroidCpuAliasRule> enumerable33 = default;
			IEnumerable<AndroidCpuGradeRule> enumerable35 = default;
			IEnumerable<DeviceProfileSpecialRule> enumerable37 = default;
			IEnumerable<DeviceProfileGradeRule> enumerable39 = default;
			IEnumerable<IOSDeviceIdRule> enumerable41 = default;
			IEnumerable<PCDeviceGradeRule> enumerable43 = default;
			object obj6 = default;
			IEnumerable<AndroidCpuAliasRule> enumerable2 = default;
			IEnumerable<AndroidCpuGradeRule> enumerable4 = default;
			IEnumerable<DeviceProfileSpecialRule> enumerable6 = default;
			IEnumerable<DeviceProfileGradeRule> enumerable8 = default;
			object obj4 = default;
			IEnumerable<AndroidCpuAliasRule> androidCpuAliases = default;
			IEnumerable<AndroidCpuGradeRule> androidCpuGrades = default;
			IEnumerable<DeviceProfileSpecialRule> specialDevices = default;
			IEnumerable<DeviceProfileGradeRule> deviceProfiles = default;
			IEnumerable<IOSDeviceIdRule> iosDeviceIds = default;
			IEnumerable<PCDeviceGradeRule> pcCpuGrades = default;
			IEnumerable<PCDeviceGradeRule> pcGpuGrades = default;
			IEnumerable<PCCpuHedtRule> pcCpuHedtRules = default;
			object pcCpuGenerationRules = default;
			while (true)
			{
				IEnumerable<AndroidCpuAliasRule> enumerable174;
				IEnumerable<AndroidCpuGradeRule> enumerable175;
				IEnumerable<DeviceProfileSpecialRule> enumerable176;
				IEnumerable<DeviceProfileGradeRule> enumerable177;
				List<IOSDevicesId> list14;
				Func<IOSDevicesId, IOSDeviceIdRule> func14;
				IEnumerable<AndroidCpuAliasRule> enumerable107;
				IEnumerable<AndroidCpuGradeRule> enumerable109;
				IEnumerable<DeviceProfileSpecialRule> enumerable111;
				IEnumerable<DeviceProfileGradeRule> enumerable113;
				IEnumerable<IOSDeviceIdRule> enumerable115;
				IEnumerable<PCDeviceGradeRule> enumerable117;
				List<PCGpuDevices> list8;
				Func<PCGpuDevices, PCDeviceGradeRule> func8;
				IEnumerable<AndroidCpuAliasRule> enumerable17;
				IEnumerable<AndroidCpuGradeRule> enumerable15;
				List<SpecialDevices> list2;
				Func<SpecialDevices, DeviceProfileSpecialRule> func2;
				IEnumerable<AndroidCpuAliasRule> enumerable182;
				IEnumerable<AndroidCpuGradeRule> enumerable183;
				IEnumerable<DeviceProfileSpecialRule> enumerable184;
				IEnumerable<DeviceProfileGradeRule> enumerable185;
				IEnumerable<IOSDeviceIdRule> enumerable186;
				IEnumerable<PCDeviceGradeRule> enumerable187;
				IEnumerable<PCDeviceGradeRule> enumerable188;
				IEnumerable<PCCpuHedtRule> enumerable189;
				List<PCCpuGenerationRules> list18;
				Func<PCCpuGenerationRules, PCCpuGenerationRule> func18;
				IEnumerable<AndroidCpuAliasRule> enumerable163;
				IEnumerable<AndroidCpuGradeRule> enumerable164;
				IEnumerable<DeviceProfileSpecialRule> enumerable165;
				List<cfg.Profile.DeviceProfile> list11;
				Func<cfg.Profile.DeviceProfile, DeviceProfileGradeRule> func11;
				IEnumerable<AndroidCpuAliasRule> enumerable90;
				IEnumerable<AndroidCpuGradeRule> enumerable92;
				IEnumerable<DeviceProfileSpecialRule> enumerable94;
				IEnumerable<DeviceProfileGradeRule> enumerable96;
				IEnumerable<IOSDeviceIdRule> enumerable98;
				IEnumerable<PCDeviceGradeRule> enumerable100;
				IEnumerable<PCDeviceGradeRule> enumerable102;
				IEnumerable<PCCpuHedtRule> enumerable104;
				object obj15;
				IEnumerable<AndroidCpuAliasRule> enumerable78;
				IEnumerable<AndroidCpuGradeRule> enumerable80;
				IEnumerable<DeviceProfileSpecialRule> enumerable82;
				object obj12;
				IEnumerable<AndroidCpuAliasRule> enumerable51;
				object obj7;
				IEnumerable<AndroidCpuAliasRule> enumerable31;
				IEnumerable<AndroidCpuGradeRule> enumerable29;
				IEnumerable<DeviceProfileSpecialRule> enumerable27;
				IEnumerable<DeviceProfileGradeRule> enumerable25;
				IEnumerable<IOSDeviceIdRule> enumerable23;
				IEnumerable<PCDeviceGradeRule> enumerable21;
				IEnumerable<PCDeviceGradeRule> enumerable19;
				List<PCCpuHedtRules> list4;
				Func<PCCpuHedtRules, PCCpuHedtRule> func4;
				IEnumerable<AndroidCpuAliasRule> enumerable128;
				IEnumerable<AndroidCpuGradeRule> enumerable130;
				IEnumerable<DeviceProfileSpecialRule> enumerable132;
				IEnumerable<DeviceProfileGradeRule> enumerable134;
				IEnumerable<IOSDeviceIdRule> enumerable136;
				object obj19;
				IEnumerable<AndroidCpuAliasRule> enumerable197;
				IEnumerable<AndroidCpuGradeRule> enumerable198;
				IEnumerable<DeviceProfileSpecialRule> enumerable199;
				IEnumerable<DeviceProfileGradeRule> enumerable200;
				object obj25;
				IEnumerable<AndroidCpuAliasRule> enumerable169;
				IEnumerable<AndroidCpuGradeRule> enumerable170;
				IEnumerable<DeviceProfileSpecialRule> enumerable171;
				IEnumerable<DeviceProfileGradeRule> enumerable172;
				IEnumerable<IOSDeviceIdRule> enumerable173;
				List<PCCpuDevices> list13;
				Func<PCCpuDevices, PCDeviceGradeRule> func13;
				List<AndroidCpuIds> list16;
				Func<AndroidCpuIds, AndroidCpuAliasRule> func16;
				IEnumerable<AndroidCpuAliasRule> enumerable138;
				IEnumerable<AndroidCpuGradeRule> enumerable139;
				IEnumerable<DeviceProfileSpecialRule> enumerable140;
				IEnumerable<DeviceProfileGradeRule> enumerable141;
				IEnumerable<IOSDeviceIdRule> enumerable142;
				IEnumerable<PCDeviceGradeRule> enumerable143;
				object obj20;
				IEnumerable<AndroidCpuAliasRule> enumerable106;
				List<AndroidCpuDevices> list7;
				Func<AndroidCpuDevices, AndroidCpuGradeRule> func7;
				IEnumerable<AndroidCpuAliasRule> enumerable119;
				IEnumerable<AndroidCpuGradeRule> enumerable120;
				object obj17;
				IEnumerable<AndroidCpuAliasRule> enumerable55;
				IEnumerable<AndroidCpuGradeRule> enumerable56;
				IEnumerable<DeviceProfileSpecialRule> enumerable57;
				IEnumerable<DeviceProfileGradeRule> enumerable58;
				IEnumerable<IOSDeviceIdRule> enumerable59;
				IEnumerable<PCDeviceGradeRule> enumerable60;
				IEnumerable<PCDeviceGradeRule> enumerable61;
				object obj9;
				switch (num)
				{
				case 6:
					enumerable174 = enumerable162;
					enumerable175 = enumerable161;
					enumerable176 = enumerable160;
					enumerable177 = enumerable159;
					list14 = ((TbIOSDevicesId)(TbIOSDevicesId)).DataList;
					func14 = <>c.<>9__6_4;
					if (func14 == null)
					{
						func15 = func14;
						list15 = list14;
						enumerable178 = enumerable177;
						enumerable179 = enumerable176;
						enumerable180 = enumerable175;
						enumerable181 = enumerable174;
						num = 27;
						continue;
					}
					goto IL_06de;
				case 34:
					enumerable107 = enumerable108;
					enumerable109 = enumerable110;
					enumerable111 = enumerable112;
					enumerable113 = enumerable114;
					enumerable115 = enumerable116;
					enumerable117 = enumerable118;
					list8 = list9;
					func8 = (<>c.<>9__6_6 = (PCGpuDevices item) => new PCDeviceGradeRule(((PCGpuDevices)(item)).Grade, ((PCGpuDevices)(item)).MatchName, 1913848805, ((PCGpuDevices)(item)).VramMb));
					goto IL_07c2;
				case 13:
					enumerable17 = enumerable16;
					enumerable15 = enumerable14;
					list2 = list;
					func2 = (<>c.<>9__6_2 = (SpecialDevices item) => new DeviceProfileSpecialRule(CfgDeviceProfileConfigProvider.ToPlatform((EDeviceType)((int)((SpecialDevices)(item)).DeviceType)), CfgDeviceProfileConfigProvider.ToMatchType((EDeviceMatchType)((int)((SpecialDevices)(item)).MatchType)), ((SpecialDevices)(item)).MatchValue, ((SpecialDevices)(item)).Grade));
					goto IL_0622;
				case 11:
					break;
				case 41:
					enumerable182 = enumerable148;
					enumerable183 = enumerable149;
					enumerable184 = enumerable150;
					enumerable185 = enumerable151;
					enumerable186 = enumerable152;
					enumerable187 = enumerable153;
					enumerable188 = enumerable154;
					enumerable189 = enumerable155;
					list18 = ((TbPCCpuGenerationRules)(tbPCCpuGenerationRules)).DataList;
					func18 = <>c.<>9__6_8;
					if (func18 == null)
					{
						func6 = func18;
						list6 = list18;
						enumerable105 = enumerable189;
						enumerable103 = enumerable188;
						enumerable101 = enumerable187;
						enumerable99 = enumerable186;
						enumerable97 = enumerable185;
						enumerable95 = enumerable184;
						enumerable93 = enumerable183;
						enumerable91 = enumerable182;
						num = 0;
						continue;
					}
					goto IL_08ce;
				case 3:
					enumerable163 = enumerable79;
					enumerable164 = enumerable81;
					enumerable165 = enumerable83;
					list11 = ((TbDeviceProfile)(TbDeviceProfile)).DataList;
					func11 = <>c.<>9__6_3;
					if (func11 == null)
					{
						func12 = func11;
						list12 = list11;
						enumerable166 = enumerable165;
						enumerable167 = enumerable164;
						enumerable168 = enumerable163;
						num = 29;
						continue;
					}
					goto IL_067b;
				case 23:
					enumerable90 = enumerable148;
					enumerable92 = enumerable149;
					enumerable94 = enumerable150;
					enumerable96 = enumerable151;
					enumerable98 = enumerable152;
					enumerable100 = enumerable153;
					enumerable102 = enumerable154;
					enumerable104 = enumerable155;
					obj15 = null;
					goto IL_0908;
				case 30:
				{
					object obj16 = obj2;
					if (TbAndroidCpuDevices != null)
					{
						enumerable54 = (IEnumerable<AndroidCpuAliasRule>)obj16;
						num = 18;
					}
					else
					{
						enumerable54 = (IEnumerable<AndroidCpuAliasRule>)obj16;
						num = 8;
					}
					continue;
				}
				case 35:
					enumerable90 = enumerable91;
					enumerable92 = enumerable93;
					enumerable94 = enumerable95;
					enumerable96 = enumerable97;
					enumerable98 = enumerable99;
					enumerable100 = enumerable101;
					enumerable102 = enumerable103;
					enumerable104 = enumerable105;
					obj15 = ((IEnumerable<PCCpuGenerationRules>)(list6)).Select((Func<PCCpuGenerationRules, PCCpuGenerationRule>)(func6));
					goto IL_0908;
				case 20:
					enumerable78 = enumerable79;
					enumerable80 = enumerable81;
					enumerable82 = enumerable83;
					obj12 = null;
					goto IL_06a1;
				case 26:
					enumerable51 = enumerable52;
					obj7 = ((IEnumerable<AndroidCpuDevices>)(list5)).Select((Func<AndroidCpuDevices, AndroidCpuGradeRule>)(func5));
					goto IL_05f1;
				case 17:
					enumerable31 = enumerable50;
					enumerable29 = enumerable49;
					enumerable27 = enumerable48;
					enumerable25 = enumerable47;
					enumerable23 = enumerable46;
					enumerable21 = enumerable45;
					enumerable19 = enumerable44;
					list4 = ((TbPCCpuHedtRules)(tbPCCpuHedtRules)).DataList;
					func4 = <>c.<>9__6_7;
					if (func4 == null)
					{
						func3 = func4;
						list3 = list4;
						enumerable18 = enumerable19;
						enumerable20 = enumerable21;
						enumerable22 = enumerable23;
						enumerable24 = enumerable25;
						enumerable26 = enumerable27;
						enumerable28 = enumerable29;
						enumerable30 = enumerable31;
						num = 22;
						continue;
					}
					goto IL_0843;
				case 24:
					enumerable128 = enumerable13;
					enumerable130 = enumerable12;
					enumerable132 = enumerable11;
					enumerable134 = enumerable10;
					enumerable136 = enumerable9;
					obj19 = null;
					goto IL_0779;
				case 0:
					enumerable182 = enumerable91;
					enumerable183 = enumerable93;
					enumerable184 = enumerable95;
					enumerable185 = enumerable97;
					enumerable186 = enumerable99;
					enumerable187 = enumerable101;
					enumerable188 = enumerable103;
					enumerable189 = enumerable105;
					list18 = list6;
					func18 = (<>c.<>9__6_8 = (PCCpuGenerationRules item) => new PCCpuGenerationRule(((PCCpuGenerationRules)(item)).Brand, ((PCCpuGenerationRules)(item)).Tier, ((PCCpuGenerationRules)(item)).Generation, ((PCCpuGenerationRules)(item)).Grade));
					goto IL_08ce;
				case 37:
					enumerable197 = enumerable181;
					enumerable198 = enumerable180;
					enumerable199 = enumerable179;
					enumerable200 = enumerable178;
					obj25 = ((IEnumerable<IOSDevicesId>)(list15)).Select((Func<IOSDevicesId, IOSDeviceIdRule>)(func15));
					goto IL_0708;
				case 42:
					enumerable197 = enumerable162;
					enumerable198 = enumerable161;
					enumerable199 = enumerable160;
					enumerable200 = enumerable159;
					obj25 = null;
					goto IL_0708;
				case 29:
					enumerable163 = enumerable168;
					enumerable164 = enumerable167;
					enumerable165 = enumerable166;
					list11 = list12;
					func11 = (<>c.<>9__6_3 = (cfg.Profile.DeviceProfile item) => new DeviceProfileGradeRule(CfgDeviceProfileConfigProvider.ToPlatform((EDeviceType)((int)((DeviceProfile)(item)).DeviceType)), ((DeviceProfile)(item)).Grade, ((DeviceProfile)(item)).CPU, ((DeviceProfile)(item)).CPUFrequency, ((DeviceProfile)(item)).Mermroy, ((DeviceProfile)(item)).GPUNameRegax, ((DeviceProfile)(item)).CPUNameRegax));
					goto IL_067b;
				case 22:
					enumerable31 = enumerable30;
					enumerable29 = enumerable28;
					enumerable27 = enumerable26;
					enumerable25 = enumerable24;
					enumerable23 = enumerable22;
					enumerable21 = enumerable20;
					enumerable19 = enumerable18;
					list4 = list3;
					func4 = (<>c.<>9__6_7 = (PCCpuHedtRules item) => new PCCpuHedtRule(((PCCpuHedtRules)(item)).MatchKeyword, ((PCCpuHedtRules)(item)).MinThreads, ((PCCpuHedtRules)(item)).Grade));
					goto IL_0843;
				case 33:
					enumerable169 = enumerable129;
					enumerable170 = enumerable131;
					enumerable171 = enumerable133;
					enumerable172 = enumerable135;
					enumerable173 = enumerable137;
					list13 = list10;
					func13 = (<>c.<>9__6_5 = (PCCpuDevices item) => new PCDeviceGradeRule(((PCCpuDevices)(item)).Grade, ((PCCpuDevices)(item)).MatchName, ((PCCpuDevices)(item)).BaseFreq, ExprUtility.Multiply((-1691519837), (0))));
					goto IL_074b;
				case 7:
				{
					IEnumerable<AndroidCpuAliasRule> enumerable190 = enumerable127;
					IEnumerable<AndroidCpuGradeRule> enumerable191 = enumerable126;
					IEnumerable<DeviceProfileSpecialRule> enumerable192 = enumerable125;
					IEnumerable<DeviceProfileGradeRule> enumerable193 = enumerable124;
					IEnumerable<IOSDeviceIdRule> enumerable194 = enumerable123;
					IEnumerable<PCDeviceGradeRule> enumerable195 = enumerable122;
					IEnumerable<PCDeviceGradeRule> enumerable196 = enumerable121;
					object obj24 = obj18;
					if (tbPCCpuGenerationRules != null)
					{
						enumerable155 = (IEnumerable<PCCpuHedtRule>)obj24;
						enumerable154 = enumerable196;
						enumerable153 = enumerable195;
						enumerable152 = enumerable194;
						enumerable151 = enumerable193;
						enumerable150 = enumerable192;
						enumerable149 = enumerable191;
						enumerable148 = enumerable190;
						num = 41;
					}
					else
					{
						enumerable155 = (IEnumerable<PCCpuHedtRule>)obj24;
						enumerable154 = enumerable196;
						enumerable153 = enumerable195;
						enumerable152 = enumerable194;
						enumerable151 = enumerable193;
						enumerable150 = enumerable192;
						enumerable149 = enumerable191;
						enumerable148 = enumerable190;
						num = 23;
					}
					continue;
				}
				case 27:
					enumerable174 = enumerable181;
					enumerable175 = enumerable180;
					enumerable176 = enumerable179;
					enumerable177 = enumerable178;
					list14 = list15;
					func14 = (<>c.<>9__6_4 = (IOSDevicesId item) => new IOSDeviceIdRule(((IOSDevicesId)(item)).CpuId, ((IOSDevicesId)(item)).DeviceIds));
					goto IL_06de;
				case 10:
					enumerable17 = enumerable89;
					enumerable15 = enumerable88;
					list2 = ((TbSpecialDevices)(TbSpecialDevices)).DataList;
					func2 = <>c.<>9__6_2;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						enumerable14 = enumerable15;
						enumerable16 = enumerable17;
						num = 13;
						continue;
					}
					goto IL_0622;
				case 4:
					enumerable78 = enumerable168;
					enumerable80 = enumerable167;
					enumerable82 = enumerable166;
					obj12 = ((IEnumerable<DeviceProfile>)(list12)).Select((Func<DeviceProfile, DeviceProfileGradeRule>)(func12));
					goto IL_06a1;
				default:
					list16 = ((TbAndroidCpuIds)(tbAndroidCpuIds)).DataList;
					func16 = <>c.<>9__6_0;
					if (func16 == null)
					{
						func17 = func16;
						list17 = list16;
						num = 32;
						continue;
					}
					goto IL_059c;
				case 32:
					list16 = list17;
					func16 = (<>c.<>9__6_0 = (AndroidCpuIds item) => new AndroidCpuAliasRule(((AndroidCpuIds)(item)).ChipName, ((AndroidCpuIds)(item)).MaxCpuFreq, ((AndroidCpuIds)(item)).CPUName));
					goto IL_059c;
				case 40:
					enumerable138 = enumerable77;
					enumerable139 = enumerable76;
					enumerable140 = enumerable75;
					enumerable141 = enumerable74;
					enumerable142 = enumerable73;
					enumerable143 = enumerable72;
					obj20 = null;
					goto IL_07f4;
				case 38:
					enumerable107 = enumerable77;
					enumerable109 = enumerable76;
					enumerable111 = enumerable75;
					enumerable113 = enumerable74;
					enumerable115 = enumerable73;
					enumerable117 = enumerable72;
					list8 = ((TbPCGpuDevices)(tbPCGpuDevices)).DataList;
					func8 = <>c.<>9__6_6;
					if (func8 == null)
					{
						func10 = func8;
						list9 = list8;
						enumerable118 = enumerable117;
						enumerable116 = enumerable115;
						enumerable114 = enumerable113;
						enumerable112 = enumerable111;
						enumerable110 = enumerable109;
						enumerable108 = enumerable107;
						num = 34;
						continue;
					}
					goto IL_07c2;
				case 2:
					enumerable106 = enumerable52;
					list7 = list5;
					func7 = (<>c.<>9__6_1 = (AndroidCpuDevices item) => new AndroidCpuGradeRule(((AndroidCpuDevices)(item)).Grade, ((AndroidCpuDevices)(item)).CPUNameRegax, ((AndroidCpuDevices)(item)).CPURegaxValue));
					goto IL_05d3;
				case 16:
					enumerable169 = enumerable13;
					enumerable170 = enumerable12;
					enumerable171 = enumerable11;
					enumerable172 = enumerable10;
					enumerable173 = enumerable9;
					list13 = ((TbPCCpuDevices)(tbPCCpuDevices)).DataList;
					func13 = <>c.<>9__6_5;
					if (func13 == null)
					{
						func9 = func13;
						list10 = list13;
						enumerable137 = enumerable173;
						enumerable135 = enumerable172;
						enumerable133 = enumerable171;
						enumerable131 = enumerable170;
						enumerable129 = enumerable169;
						num = 33;
						continue;
					}
					goto IL_074b;
				case 14:
					enumerable119 = enumerable89;
					enumerable120 = enumerable88;
					obj17 = null;
					goto IL_0644;
				case 43:
				{
					IEnumerable<AndroidCpuAliasRule> enumerable156 = enumerable86;
					IEnumerable<AndroidCpuGradeRule> enumerable157 = enumerable85;
					IEnumerable<DeviceProfileSpecialRule> enumerable158 = enumerable84;
					object obj23 = obj13;
					if (TbIOSDevicesId != null)
					{
						enumerable159 = (IEnumerable<DeviceProfileGradeRule>)obj23;
						enumerable160 = enumerable158;
						enumerable161 = enumerable157;
						enumerable162 = enumerable156;
						num = 6;
					}
					else
					{
						enumerable159 = (IEnumerable<DeviceProfileGradeRule>)obj23;
						enumerable160 = enumerable158;
						enumerable161 = enumerable157;
						enumerable162 = enumerable156;
						num = 42;
					}
					continue;
				}
				case 28:
				{
					IEnumerable<AndroidCpuAliasRule> enumerable144 = enumerable145;
					IEnumerable<AndroidCpuGradeRule> enumerable146 = enumerable147;
					object obj21 = obj22;
					if (TbDeviceProfile != null)
					{
						enumerable83 = (IEnumerable<DeviceProfileSpecialRule>)obj21;
						enumerable81 = enumerable146;
						enumerable79 = enumerable144;
						num = 3;
					}
					else
					{
						enumerable83 = (IEnumerable<DeviceProfileSpecialRule>)obj21;
						enumerable81 = enumerable146;
						enumerable79 = enumerable144;
						num = 20;
					}
					continue;
				}
				case 1:
					enumerable138 = enumerable108;
					enumerable139 = enumerable110;
					enumerable140 = enumerable112;
					enumerable141 = enumerable114;
					enumerable142 = enumerable116;
					enumerable143 = enumerable118;
					obj20 = ((IEnumerable<PCGpuDevices>)(list9)).Select((Func<PCGpuDevices, PCDeviceGradeRule>)(func10));
					goto IL_07f4;
				case 12:
					enumerable128 = enumerable129;
					enumerable130 = enumerable131;
					enumerable132 = enumerable133;
					enumerable134 = enumerable135;
					enumerable136 = enumerable137;
					obj19 = ((IEnumerable<PCCpuDevices>)(list10)).Select((Func<PCCpuDevices, PCDeviceGradeRule>)(func9));
					goto IL_0779;
				case 25:
					enumerable55 = enumerable30;
					enumerable56 = enumerable28;
					enumerable57 = enumerable26;
					enumerable58 = enumerable24;
					enumerable59 = enumerable22;
					enumerable60 = enumerable20;
					enumerable61 = enumerable18;
					obj9 = ((IEnumerable<PCCpuHedtRules>)(list3)).Select((Func<PCCpuHedtRules, PCCpuHedtRule>)(func3));
					goto IL_0879;
				case 9:
					enumerable119 = enumerable16;
					enumerable120 = enumerable14;
					obj17 = ((IEnumerable<SpecialDevices>)(list)).Select((Func<SpecialDevices, DeviceProfileSpecialRule>)(func));
					goto IL_0644;
				case 18:
					enumerable106 = enumerable54;
					list7 = ((TbAndroidCpuDevices)(TbAndroidCpuDevices)).DataList;
					func7 = <>c.<>9__6_1;
					if (func7 == null)
					{
						func5 = func7;
						list5 = list7;
						enumerable52 = enumerable106;
						num = 2;
						continue;
					}
					goto IL_05d3;
				case 39:
				{
					IEnumerable<AndroidCpuAliasRule> enumerable87 = enumerable53;
					object obj14 = obj8;
					if (TbSpecialDevices != null)
					{
						enumerable88 = (IEnumerable<AndroidCpuGradeRule>)obj14;
						enumerable89 = enumerable87;
						num = 10;
					}
					else
					{
						enumerable88 = (IEnumerable<AndroidCpuGradeRule>)obj14;
						enumerable89 = enumerable87;
						num = 14;
					}
					continue;
				}
				case 21:
				{
					IEnumerable<AndroidCpuAliasRule> enumerable62 = enumerable63;
					IEnumerable<AndroidCpuGradeRule> enumerable64 = enumerable65;
					IEnumerable<DeviceProfileSpecialRule> enumerable66 = enumerable67;
					IEnumerable<DeviceProfileGradeRule> enumerable68 = enumerable69;
					IEnumerable<IOSDeviceIdRule> enumerable70 = enumerable71;
					object obj10 = obj11;
					if (tbPCGpuDevices != null)
					{
						enumerable72 = (IEnumerable<PCDeviceGradeRule>)obj10;
						enumerable73 = enumerable70;
						enumerable74 = enumerable68;
						enumerable75 = enumerable66;
						enumerable76 = enumerable64;
						enumerable77 = enumerable62;
						num = 38;
					}
					else
					{
						enumerable72 = (IEnumerable<PCDeviceGradeRule>)obj10;
						enumerable73 = enumerable70;
						enumerable74 = enumerable68;
						enumerable75 = enumerable66;
						enumerable76 = enumerable64;
						enumerable77 = enumerable62;
						num = 40;
					}
					continue;
				}
				case 15:
					enumerable55 = enumerable50;
					enumerable56 = enumerable49;
					enumerable57 = enumerable48;
					enumerable58 = enumerable47;
					enumerable59 = enumerable46;
					enumerable60 = enumerable45;
					enumerable61 = enumerable44;
					obj9 = null;
					goto IL_0879;
				case 8:
					enumerable51 = enumerable54;
					obj7 = null;
					goto IL_05f1;
				case 31:
				{
					IEnumerable<AndroidCpuAliasRule> enumerable32 = enumerable33;
					IEnumerable<AndroidCpuGradeRule> enumerable34 = enumerable35;
					IEnumerable<DeviceProfileSpecialRule> enumerable36 = enumerable37;
					IEnumerable<DeviceProfileGradeRule> enumerable38 = enumerable39;
					IEnumerable<IOSDeviceIdRule> enumerable40 = enumerable41;
					IEnumerable<PCDeviceGradeRule> enumerable42 = enumerable43;
					object obj5 = obj6;
					if (tbPCCpuHedtRules != null)
					{
						enumerable44 = (IEnumerable<PCDeviceGradeRule>)obj5;
						enumerable45 = enumerable42;
						enumerable46 = enumerable40;
						enumerable47 = enumerable38;
						enumerable48 = enumerable36;
						enumerable49 = enumerable34;
						enumerable50 = enumerable32;
						num = 17;
					}
					else
					{
						enumerable44 = (IEnumerable<PCDeviceGradeRule>)obj5;
						enumerable45 = enumerable42;
						enumerable46 = enumerable40;
						enumerable47 = enumerable38;
						enumerable48 = enumerable36;
						enumerable49 = enumerable34;
						enumerable50 = enumerable32;
						num = 15;
					}
					continue;
				}
				case 36:
				{
					IEnumerable<AndroidCpuAliasRule> enumerable = enumerable2;
					IEnumerable<AndroidCpuGradeRule> enumerable3 = enumerable4;
					IEnumerable<DeviceProfileSpecialRule> enumerable5 = enumerable6;
					IEnumerable<DeviceProfileGradeRule> enumerable7 = enumerable8;
					object obj3 = obj4;
					if (tbPCCpuDevices != null)
					{
						enumerable9 = (IEnumerable<IOSDeviceIdRule>)obj3;
						enumerable10 = enumerable7;
						enumerable11 = enumerable5;
						enumerable12 = enumerable3;
						enumerable13 = enumerable;
						num = 16;
					}
					else
					{
						enumerable9 = (IEnumerable<IOSDeviceIdRule>)obj3;
						enumerable10 = enumerable7;
						enumerable11 = enumerable5;
						enumerable12 = enumerable3;
						enumerable13 = enumerable;
						num = 24;
					}
					continue;
				}
				case 5:
					{
						return new DeviceProfileConfig(androidCpuAliases, androidCpuGrades, specialDevices, deviceProfiles, iosDeviceIds, pcCpuGrades, pcGpuGrades, pcCpuHedtRules, (IEnumerable<PCCpuGenerationRule>)pcCpuGenerationRules);
					}
					IL_0622:
					func = func2;
					list = list2;
					enumerable14 = enumerable15;
					enumerable16 = enumerable17;
					num = 9;
					continue;
					IL_0843:
					func3 = func4;
					list3 = list4;
					enumerable18 = enumerable19;
					enumerable20 = enumerable21;
					enumerable22 = enumerable23;
					enumerable24 = enumerable25;
					enumerable26 = enumerable27;
					enumerable28 = enumerable29;
					enumerable30 = enumerable31;
					num = 25;
					continue;
					IL_05f1:
					obj8 = obj7;
					enumerable53 = enumerable51;
					num = 39;
					continue;
					IL_06a1:
					obj13 = obj12;
					enumerable84 = enumerable82;
					enumerable85 = enumerable80;
					enumerable86 = enumerable78;
					num = 43;
					continue;
					IL_0879:
					obj18 = obj9;
					enumerable121 = enumerable61;
					enumerable122 = enumerable60;
					enumerable123 = enumerable59;
					enumerable124 = enumerable58;
					enumerable125 = enumerable57;
					enumerable126 = enumerable56;
					enumerable127 = enumerable55;
					num = 7;
					continue;
					IL_07c2:
					func10 = func8;
					list9 = list8;
					enumerable118 = enumerable117;
					enumerable116 = enumerable115;
					enumerable114 = enumerable113;
					enumerable112 = enumerable111;
					enumerable110 = enumerable109;
					enumerable108 = enumerable107;
					num = 1;
					continue;
					IL_0908:
					pcCpuGenerationRules = obj15;
					pcCpuHedtRules = enumerable104;
					pcGpuGrades = enumerable102;
					pcCpuGrades = enumerable100;
					iosDeviceIds = enumerable98;
					deviceProfiles = enumerable96;
					specialDevices = enumerable94;
					androidCpuGrades = enumerable92;
					androidCpuAliases = enumerable90;
					num = 5;
					continue;
					IL_0644:
					obj22 = obj17;
					enumerable147 = enumerable120;
					enumerable145 = enumerable119;
					num = 28;
					continue;
					IL_05d3:
					func5 = func7;
					list5 = list7;
					enumerable52 = enumerable106;
					num = 26;
					continue;
					IL_067b:
					func12 = func11;
					list12 = list11;
					enumerable166 = enumerable165;
					enumerable167 = enumerable164;
					enumerable168 = enumerable163;
					num = 4;
					continue;
					IL_07f4:
					obj6 = obj20;
					enumerable43 = enumerable143;
					enumerable41 = enumerable142;
					enumerable39 = enumerable141;
					enumerable37 = enumerable140;
					enumerable35 = enumerable139;
					enumerable33 = enumerable138;
					num = 31;
					continue;
					IL_059c:
					func17 = func16;
					list17 = list16;
					num = 11;
					continue;
					IL_06de:
					func15 = func14;
					list15 = list14;
					enumerable178 = enumerable177;
					enumerable179 = enumerable176;
					enumerable180 = enumerable175;
					enumerable181 = enumerable174;
					num = 37;
					continue;
					IL_08ce:
					func6 = func18;
					list6 = list18;
					enumerable105 = enumerable189;
					enumerable103 = enumerable188;
					enumerable101 = enumerable187;
					enumerable99 = enumerable186;
					enumerable97 = enumerable185;
					enumerable95 = enumerable184;
					enumerable93 = enumerable183;
					enumerable91 = enumerable182;
					num = 35;
					continue;
					IL_074b:
					func9 = func13;
					list10 = list13;
					enumerable137 = enumerable173;
					enumerable135 = enumerable172;
					enumerable133 = enumerable171;
					enumerable131 = enumerable170;
					enumerable129 = enumerable169;
					num = 12;
					continue;
					IL_0708:
					obj4 = obj25;
					enumerable8 = enumerable200;
					enumerable6 = enumerable199;
					enumerable4 = enumerable198;
					enumerable2 = enumerable197;
					num = 36;
					continue;
					IL_0779:
					obj11 = obj19;
					enumerable71 = enumerable136;
					enumerable69 = enumerable134;
					enumerable67 = enumerable132;
					enumerable65 = enumerable130;
					enumerable63 = enumerable128;
					num = 21;
					continue;
				}
				break;
			}
			obj = ((IEnumerable<AndroidCpuIds>)(list17)).Select((Func<AndroidCpuIds, AndroidCpuAliasRule>)(func17));
			goto IL_05a9;
		}

		private static DeviceProfilePlatform ToPlatform(EDeviceType deviceType)
		{
						goto __obf_state_1195_default;
			__obf_state_1195_default:
				if (deviceType != (EDeviceType)2)
				{
					goto __obf_state_1195_1;
				}
				return (DeviceProfilePlatform)2;
			__obf_state_1195_1:
				if (deviceType == (EDeviceType)3)
				{
					return (DeviceProfilePlatform)3;
				}
				goto __obf_state_1195_0;
			__obf_state_1195_0:
				return (DeviceProfilePlatform)(1);


		}

		private static DeviceProfileMatchType ToMatchType(EDeviceMatchType matchType)
		{
						goto __obf_state_1196_default;
			__obf_state_1196_default:
				if (matchType == (EDeviceMatchType)2)
				{
					return (DeviceProfileMatchType)2;
				}
				goto __obf_state_1196_0;
			__obf_state_1196_0:
				if (matchType != (EDeviceMatchType)3)
				{
					goto __obf_state_1196_2;
				}
				return (DeviceProfileMatchType)3;
			__obf_state_1196_2:
				return (DeviceProfileMatchType)(1);


		}
	}
}
