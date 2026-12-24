namespace Patch
{
	public static class PatchDeviceIntercept
	{
		private enum Kind
		{
			None,
			Emulator,
			LowEnd,
			Harmony
		}

		private struct Decision
		{
			public Kind Kind;

			public bool AlreadyContinued;

			public bool QuitOnConfirm;

			public string Title;

			public string Message;

			public string ConfirmLabel;

			public string Website;
		}

		private static class PrePatchGradeReader
		{
			private struct CpuAlias
			{
				public string ChipName;

				public float MaxCpuFreq;

				public string CpuName;
			}

			private struct CpuGrade
			{
				public int Grade;

				public string CpuNameRegex;

				public int CpuRegexValue;
			}

			private struct SpecialRule
			{
				public int DeviceType;

				public int MatchType;

				public string MatchValue;

				public int Grade;
			}

			private struct ProfileRule
			{
				public int Grade;

				public int DeviceType;

				public string[] Cpu;

				public int CpuFrequency;

				public int Memory;

				public string[] GpuRegexes;
			}

			private struct IosDeviceRule
			{
				public string CpuId;

				public string[] DeviceIds;
			}

			private sealed class LubanReader
			{
				private readonly byte[] buf;

				private int pos;

				public LubanReader(byte[] buf)
				{
					this.buf = buf;
				}

				public int ReadSize()
				{
					if (WrappersManagerImpl.IsPatched(273))
					{
						return WrappersManagerImpl.GetPatch(273).__Gen_Wrap_1(this);
					}
					return (int)ReadUint();
				}

				public int ReadInt()
				{
					if (WrappersManagerImpl.IsPatched(275))
					{
						return WrappersManagerImpl.GetPatch(275).__Gen_Wrap_1(this);
					}
					return (int)ReadUint();
				}

				public uint ReadUint()
				{
					if (WrappersManagerImpl.IsPatched(274))
					{
						return WrappersManagerImpl.GetPatch(274).__Gen_Wrap_68(this);
					}
					uint num = buf[pos];
					if (num < 128)
					{
						pos++;
						return num;
					}
					if (num < 192)
					{
						uint result = ((num & 0x3F) << 8) | buf[pos + 1];
						pos += 2;
						return result;
					}
					if (num < 224)
					{
						uint result2 = ((num & 0x1F) << 16) | (uint)(buf[pos + 1] << 8) | buf[pos + 2];
						pos += 3;
						return result2;
					}
					if (num < 240)
					{
						uint result3 = ((num & 0xF) << 24) | (uint)(buf[pos + 1] << 16) | (uint)(buf[pos + 2] << 8) | buf[pos + 3];
						pos += 4;
						return result3;
					}
					int result4 = (buf[pos + 1] << 24) | (buf[pos + 2] << 16) | (buf[pos + 3] << 8) | buf[pos + 4];
					pos += 5;
					return (uint)result4;
				}

				public float ReadFloat()
				{
					if (WrappersManagerImpl.IsPatched(277))
					{
						return WrappersManagerImpl.GetPatch(277).__Gen_Wrap_69(this);
					}
					float result = BitConverter.ToSingle(buf, pos);
					pos += 4;
					return result;
				}

				public string ReadString()
				{
					if (WrappersManagerImpl.IsPatched(276))
					{
						return WrappersManagerImpl.GetPatch(276).__Gen_Wrap_8(this);
					}
					int num = ReadSize();
					if (num <= 0)
					{
						return string.Empty;
					}
					string result = Encoding.UTF8.GetString(buf, pos, num);
					pos += num;
					return result;
				}

				public void SkipString()
				{
					if (WrappersManagerImpl.IsPatched(297))
					{
						WrappersManagerImpl.GetPatch(297).__Gen_Wrap_4(this);
						return;
					}
					int num = ReadSize();
					if (num > 0)
					{
						pos += num;
					}
				}

				public string[] ReadStringArray()
				{
					if (WrappersManagerImpl.IsPatched(288))
					{
						return WrappersManagerImpl.GetPatch(288).__Gen_Wrap_77(this);
					}
					int num = Math.Min(ReadSize(), buf.Length - pos);
					string[] array = new string[num];
					for (int i = 0; i < num; i++)
					{
						array[i] = ReadString();
					}
					return array;
				}
			}

			private const int DeviceTypeAndroid = 2;

			private const int DeviceTypeIos = 3;

			private const int MatchTypeDeviceModel = 1;

			private const int MatchTypeGpu = 2;

			private static bool modelCached;

			private static string cachedModel;

			private static bool gradeCached;

			private static int cachedGrade;

			private static bool cachedGradeRecognized;

			public static bool LastGradeRecognized;

			private static int cachedMaxCpuFreqMHz = -1;

			public static void InvalidateCache()
			{
				if (WrappersManagerImpl.IsPatched(263))
				{
					WrappersManagerImpl.GetPatch(263).__Gen_Wrap_17();
					return;
				}
				modelCached = false;
				gradeCached = false;
			}

			public static string GetGradeDeviceModel()
			{
				if (WrappersManagerImpl.IsPatched(289))
				{
					return WrappersManagerImpl.GetPatch(289).__Gen_Wrap_19();
				}
				if (!modelCached)
				{
					cachedModel = ComputeGradeDeviceModel();
					modelCached = true;
				}
				return cachedModel;
			}

			private static string ComputeGradeDeviceModel()
			{
				if (WrappersManagerImpl.IsPatched(290))
				{
					return WrappersManagerImpl.GetPatch(290).__Gen_Wrap_19();
				}
				string text = ((!PatchAndroidEmulatorDetect.Detect()) ? GetAndroidCpuModel(ReadCpuAliases(), SystemInfo.processorFrequency) : string.Empty);
				PatchLog.Info("[DeviceIntercept] 档位设备型号: " + (string.IsNullOrEmpty(text) ? "<empty>" : text));
				return text;
			}

			public static int GetDeviceGrade()
			{
				if (WrappersManagerImpl.IsPatched(268))
				{
					return WrappersManagerImpl.GetPatch(268).__Gen_Wrap_47();
				}
				if (!gradeCached)
				{
					cachedGrade = ComputeDeviceGrade();
					cachedGradeRecognized = LastGradeRecognized;
					gradeCached = true;
				}
				LastGradeRecognized = cachedGradeRecognized;
				return cachedGrade;
			}

			private static int ComputeDeviceGrade()
			{
				if (WrappersManagerImpl.IsPatched(269))
				{
					return WrappersManagerImpl.GetPatch(269).__Gen_Wrap_47();
				}
				LastGradeRecognized = false;
				if (PatchAndroidEmulatorDetect.Detect())
				{
					return 5;
				}
				return EvaluateAndroid();
			}

			private static int EvaluateIos()
			{
				if (WrappersManagerImpl.IsPatched(336))
				{
					return WrappersManagerImpl.GetPatch(336).__Gen_Wrap_47();
				}
				string iosDeviceId = GetIosDeviceId();
				List<SpecialRule> list = ReadSpecials();
				for (int i = 0; i < list.Count; i++)
				{
					SpecialRule specialRule = list[i];
					if (specialRule.DeviceType == 3 && specialRule.MatchType == 1 && iosDeviceId == (specialRule.MatchValue ?? string.Empty).Trim())
					{
						LastGradeRecognized = true;
						return specialRule.Grade;
					}
				}
				List<ProfileRule> list2 = ReadProfiles();
				List<IosDeviceRule> list3 = ReadIosIds();
				for (int j = 0; j < list2.Count; j++)
				{
					ProfileRule profileRule = list2[j];
					if (profileRule.DeviceType != 3 || profileRule.Cpu == null)
					{
						continue;
					}
					for (int k = 0; k < profileRule.Cpu.Length; k++)
					{
						string text = profileRule.Cpu[k];
						for (int l = 0; l < list3.Count; l++)
						{
							if (list3[l].CpuId != text || list3[l].DeviceIds == null)
							{
								continue;
							}
							string[] deviceIds = list3[l].DeviceIds;
							for (int m = 0; m < deviceIds.Length; m++)
							{
								if (iosDeviceId.Trim() == (deviceIds[m] ?? string.Empty).Trim())
								{
									LastGradeRecognized = true;
									return profileRule.Grade;
								}
							}
						}
					}
				}
				return 5;
			}

			private static string GetIosDeviceId()
			{
				if (WrappersManagerImpl.IsPatched(337))
				{
					return WrappersManagerImpl.GetPatch(337).__Gen_Wrap_19();
				}
				string text = SystemInfo.deviceModel ?? string.Empty;
				if (text == null)
				{
					text = string.Empty;
				}
				return text;
			}

			private static int EvaluateAndroid()
			{
				if (WrappersManagerImpl.IsPatched(270))
				{
					return WrappersManagerImpl.GetPatch(270).__Gen_Wrap_47();
				}
				int num = ((SystemInfo.systemMemorySize % 1024 == 0) ? (SystemInfo.systemMemorySize / 1024) : (SystemInfo.systemMemorySize / 1024 + 1));
				int processorFrequency = SystemInfo.processorFrequency;
				string text = SystemInfo.graphicsDeviceName ?? string.Empty;
				string text2 = SystemInfo.deviceModel ?? string.Empty;
				int num2 = text2.IndexOf(' ');
				string text3 = ((num2 >= 0) ? text2.Substring(num2 + 1) : text2);
				string androidCpuModel = GetAndroidCpuModel(ReadCpuAliases(), processorFrequency);
				if (!string.IsNullOrEmpty(androidCpuModel))
				{
					List<CpuGrade> list = ReadCpuGrades();
					for (int i = 0; i < list.Count; i++)
					{
						CpuGrade cpuGrade = list[i];
						if (string.IsNullOrEmpty(cpuGrade.CpuNameRegex))
						{
							continue;
						}
						Match match = Regex.Match(androidCpuModel, cpuGrade.CpuNameRegex, RegexOptions.IgnoreCase);
						if (!match.Success)
						{
							continue;
						}
						bool flag = true;
						if (match.Groups.Count > 1 && int.TryParse(match.Groups[1].Value, out var result))
						{
							flag = ((cpuGrade.Grade == 0) ? (result <= cpuGrade.CpuRegexValue) : (result >= cpuGrade.CpuRegexValue));
						}
						if (flag)
						{
							LastGradeRecognized = true;
							if (cpuGrade.Grade != 0)
							{
								return cpuGrade.Grade;
							}
							return 1;
						}
					}
					return 5;
				}
				List<SpecialRule> list2 = ReadSpecials();
				string text4 = text.Replace(" ", string.Empty);
				for (int j = 0; j < list2.Count; j++)
				{
					SpecialRule specialRule = list2[j];
					if (specialRule.DeviceType == 2)
					{
						bool num3 = specialRule.MatchType == 1 && text3 == specialRule.MatchValue;
						bool flag2 = specialRule.MatchType == 2 && text4.Contains(specialRule.MatchValue ?? string.Empty);
						if (num3 | flag2)
						{
							LastGradeRecognized = true;
							return specialRule.Grade;
						}
					}
				}
				List<ProfileRule> list3 = ReadProfiles();
				int num4 = -1;
				int num5 = -1;
				int num6 = -1;
				for (int k = 0; k < list3.Count; k++)
				{
					ProfileRule profileRule = list3[k];
					if (profileRule.DeviceType != 2)
					{
						continue;
					}
					if (num4 == -1 && processorFrequency >= profileRule.CpuFrequency)
					{
						num4 = profileRule.Grade;
					}
					if (num5 == -1 && num >= profileRule.Memory)
					{
						num5 = profileRule.Grade;
					}
					if (num6 != -1 || profileRule.GpuRegexes == null)
					{
						continue;
					}
					for (int l = 0; l < profileRule.GpuRegexes.Length; l++)
					{
						if (!string.IsNullOrEmpty(profileRule.GpuRegexes[l]) && Regex.IsMatch(text, profileRule.GpuRegexes[l]))
						{
							num6 = profileRule.Grade;
							break;
						}
					}
				}
				if (num4 == -1 || num5 == -1 || num6 == -1)
				{
					return 5;
				}
				LastGradeRecognized = true;
				return Math.Min(num6, Math.Min(num4, num5));
			}

			private static int GetMaxCpuFreqMHz(int fallbackMHz)
			{
				if (WrappersManagerImpl.IsPatched(279))
				{
					return WrappersManagerImpl.GetPatch(279).__Gen_Wrap_71(fallbackMHz);
				}
				if (cachedMaxCpuFreqMHz >= 0)
				{
					return Math.Max(cachedMaxCpuFreqMHz, fallbackMHz);
				}
				int val = 0;
				int num = Math.Max(SystemInfo.processorCount, 1);
				for (int i = 0; i < num && i < 32; i++)
				{
					try
					{
						string path = "/sys/devices/system/cpu/cpu" + i + "/cpufreq/cpuinfo_max_freq";
						if (File.Exists(path) && long.TryParse(File.ReadAllText(path).Trim(), out var result) && result > 0)
						{
							val = Math.Max(val, (int)(result / 1000));
						}
					}
					catch (Exception)
					{
					}
				}
				cachedMaxCpuFreqMHz = val;
				PatchLog.Info("[DeviceIntercept] CPU 最大频率: 各核最大=" + val + "MHz, SystemInfo=" + fallbackMHz + "MHz");
				return Math.Max(val, fallbackMHz);
			}

			private static string GetAndroidCpuModel(List<CpuAlias> aliases, int cpuMaxFreq)
			{
				if (WrappersManagerImpl.IsPatched(278))
				{
					return WrappersManagerImpl.GetPatch(278).__Gen_Wrap_73(aliases, cpuMaxFreq);
				}
				try
				{
					cpuMaxFreq = GetMaxCpuFreqMHz(cpuMaxFreq);
					using AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.os.SystemProperties");
					string[] array = new string[3] { "ro.soc.model", "ro.board.platform", "ro.hardware" };
					string text = string.Empty;
					string text2 = string.Empty;
					for (int i = 0; i < array.Length; i++)
					{
						string text3 = androidJavaClass.CallStatic<string>("get", new object[2]
						{
							array[i],
							"unknown"
						});
						if (!string.IsNullOrEmpty(text3) && !(text3 == "unknown"))
						{
							string text4 = MatchAlias(aliases, text3.ToLowerInvariant(), cpuMaxFreq);
							if (!string.IsNullOrEmpty(text4))
							{
								text2 = text4;
							}
							if (string.IsNullOrEmpty(text) && text3.Any(char.IsDigit))
							{
								text = text3;
							}
						}
					}
					return (!string.IsNullOrEmpty(text)) ? text : text2;
				}
				catch (Exception)
				{
					return string.Empty;
				}
			}

			private static string MatchAlias(List<CpuAlias> aliases, string chipKey, int cpuMaxFreq)
			{
				if (WrappersManagerImpl.IsPatched(280))
				{
					return WrappersManagerImpl.GetPatch(280).__Gen_Wrap_72(aliases, chipKey, cpuMaxFreq);
				}
				float num = (float)cpuMaxFreq / 1000f;
				string result = null;
				float num2 = float.MaxValue;
				for (int i = 0; i < aliases.Count; i++)
				{
					CpuAlias cpuAlias = aliases[i];
					if (!string.IsNullOrEmpty(cpuAlias.ChipName) && !(cpuAlias.ChipName.ToLowerInvariant() != chipKey))
					{
						float num3 = Math.Abs(cpuAlias.MaxCpuFreq - num);
						if (num3 < 0.001f)
						{
							return cpuAlias.CpuName;
						}
						if (num3 < num2)
						{
							num2 = num3;
							result = cpuAlias.CpuName;
						}
					}
				}
				return result;
			}

			private static List<CpuAlias> ReadCpuAliases()
			{
				if (WrappersManagerImpl.IsPatched(271))
				{
					return WrappersManagerImpl.GetPatch(271).__Gen_Wrap_70();
				}
				List<CpuAlias> list = new List<CpuAlias>();
				LubanReader lubanReader = OpenTable("profile_tbandroidcpuids");
				if (lubanReader == null)
				{
					return list;
				}
				int num = lubanReader.ReadSize();
				for (int i = 0; i < num; i++)
				{
					lubanReader.ReadInt();
					list.Add(new CpuAlias
					{
						ChipName = lubanReader.ReadString(),
						MaxCpuFreq = lubanReader.ReadFloat(),
						CpuName = lubanReader.ReadString()
					});
				}
				return list;
			}

			private static List<CpuGrade> ReadCpuGrades()
			{
				if (WrappersManagerImpl.IsPatched(281))
				{
					return WrappersManagerImpl.GetPatch(281).__Gen_Wrap_75();
				}
				List<CpuGrade> list = new List<CpuGrade>();
				LubanReader lubanReader = OpenTable("profile_tbandroidcpudevices");
				if (lubanReader == null)
				{
					return list;
				}
				int num = lubanReader.ReadSize();
				for (int i = 0; i < num; i++)
				{
					lubanReader.ReadInt();
					list.Add(new CpuGrade
					{
						Grade = lubanReader.ReadInt(),
						CpuNameRegex = lubanReader.ReadString(),
						CpuRegexValue = lubanReader.ReadInt()
					});
				}
				return list.OrderByDescending((CpuGrade x) => x.Grade).ToList();
			}

			private static List<SpecialRule> ReadSpecials()
			{
				if (WrappersManagerImpl.IsPatched(286))
				{
					return WrappersManagerImpl.GetPatch(286).__Gen_Wrap_76();
				}
				List<SpecialRule> list = new List<SpecialRule>();
				LubanReader lubanReader = OpenTable("profile_tbspecialdevices");
				if (lubanReader == null)
				{
					return list;
				}
				int num = lubanReader.ReadSize();
				for (int i = 0; i < num; i++)
				{
					lubanReader.ReadInt();
					list.Add(new SpecialRule
					{
						DeviceType = lubanReader.ReadInt(),
						MatchType = lubanReader.ReadInt(),
						MatchValue = lubanReader.ReadString(),
						Grade = lubanReader.ReadInt()
					});
				}
				return list;
			}

			private static List<ProfileRule> ReadProfiles()
			{
				if (WrappersManagerImpl.IsPatched(287))
				{
					return WrappersManagerImpl.GetPatch(287).__Gen_Wrap_79();
				}
				List<ProfileRule> list = new List<ProfileRule>();
				LubanReader lubanReader = OpenTable("profile_tbdeviceprofile");
				if (lubanReader == null)
				{
					return list;
				}
				int num = lubanReader.ReadSize();
				for (int i = 0; i < num; i++)
				{
					lubanReader.ReadInt();
					int grade = lubanReader.ReadInt();
					int deviceType = lubanReader.ReadInt();
					string[] cpu = lubanReader.ReadStringArray();
					lubanReader.ReadInt();
					int cpuFrequency = lubanReader.ReadInt();
					int memory = lubanReader.ReadInt();
					string[] gpuRegexes = lubanReader.ReadStringArray();
					lubanReader.ReadStringArray();
					list.Add(new ProfileRule
					{
						Grade = grade,
						DeviceType = deviceType,
						Cpu = cpu,
						CpuFrequency = cpuFrequency,
						Memory = memory,
						GpuRegexes = gpuRegexes
					});
				}
				return list.OrderByDescending((ProfileRule x) => x.Grade).ToList();
			}

			private static List<IosDeviceRule> ReadIosIds()
			{
				if (WrappersManagerImpl.IsPatched(338))
				{
					return WrappersManagerImpl.GetPatch(338).__Gen_Wrap_93();
				}
				List<IosDeviceRule> list = new List<IosDeviceRule>();
				LubanReader lubanReader = OpenTable("profile_tbiosdevicesid");
				if (lubanReader == null)
				{
					return list;
				}
				int num = lubanReader.ReadSize();
				for (int i = 0; i < num; i++)
				{
					list.Add(new IosDeviceRule
					{
						CpuId = lubanReader.ReadString(),
						DeviceIds = lubanReader.ReadStringArray()
					});
				}
				return list;
			}

			public static string ReadClientText(int id)
			{
				if (WrappersManagerImpl.IsPatched(296))
				{
					return WrappersManagerImpl.GetPatch(296).__Gen_Wrap_80(id);
				}
				LubanReader lubanReader = OpenTable("common_tbtext_result");
				if (lubanReader == null)
				{
					return null;
				}
				int num = lubanReader.ReadSize();
				for (int i = 0; i < num; i++)
				{
					if (lubanReader.ReadInt() != id)
					{
						lubanReader.SkipString();
						lubanReader.SkipString();
						lubanReader.SkipString();
						lubanReader.SkipString();
						continue;
					}
					string text = lubanReader.ReadString();
					string result = lubanReader.ReadString();
					if (!string.IsNullOrEmpty(text))
					{
						return text;
					}
					return result;
				}
				return null;
			}

			private static LubanReader OpenTable(string file)
			{
				if (WrappersManagerImpl.IsPatched(272))
				{
					return WrappersManagerImpl.GetPatch(272).__Gen_Wrap_67(file);
				}
				try
				{
					string text = "GameCfg" + "/Data/" + file + ".bytes";
					byte[] array = PatchPathLayout.ReadBytes(text);
					if (array != null && array.Length != 0)
					{
						return new LubanReader(array);
					}
					if (GameOptions.EnableAALoadDll)
					{
						AsyncOperationHandle<TextAsset> handle = Addressables.LoadAssetAsync<TextAsset>(text);
						TextAsset textAsset = handle.WaitForCompletion();
						if (textAsset != null)
						{
							byte[] bytes = textAsset.bytes;
							Addressables.Release(handle);
							return new LubanReader(bytes);
						}
						if (handle.IsValid())
						{
							Addressables.Release(handle);
						}
					}
				}
				catch (Exception ex)
				{
					PatchLog.Warning("[DeviceIntercept] 读取档位表失败 " + file + ": " + ex.Message);
				}
				return null;
			}
		}

		public static Func<int> HotfixGradeProvider;

		public static Action<PatchManager, bool, System.Action> Gate;

		private static bool beforeUpdateStarted = false;

		private static bool beforeUpdatePassed = false;

		private static bool hasWhiteListSnapshot = false;

		private static string lastWhiteListRaw = null;

		private static bool dialogShowing = false;

		private static Kind showingKind = Kind.None;

		private static PatchManager showingMgr = null;

		private static System.Action pendingContinue = null;

		private static readonly Regex WebsiteRegex = new Regex("(?<![A-Za-z0-9.-])(?:https?://)?(?:[A-Za-z0-9-]+\\.)+(?:com|cn)(?![A-Za-z0-9])", RegexOptions.IgnoreCase | RegexOptions.Compiled);

		public const string DeviceInfoEventName = "game_device_info";

		public const string DeviceInfoKey = "DeviceInfo";

		private static bool deviceInfoReported;

		private static readonly string[] AndroidMarketNameKeys = new string[7] { "ro.product.marketname", "ro.vendor.oplus.market.name", "ro.vivo.market.name", "ro.oppo.market.name", "ro.config.marketing_name", "ro.product.vendor.marketname", "ro.product.odm.marketname" };

		private static bool afterUpdateCacheReset;

		public const string DeviceInterceptKey = "DeviceIntercept";

		private const string SoftDialogConfirmedKey = "DeviceIntercept.SoftDialogConfirmed";

		private static bool lowEndInterceptEnabled = true;

		private static readonly HashSet<string> lowEndWhiteList = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		private static readonly Regex HarmonyVersionRegex = new Regex("(\\d+)(?:\\.\\d+)*", RegexOptions.Compiled);

		public static void Run(PatchManager mgr, bool afterUpdate, System.Action onPass)
		{
			if (WrappersManagerImpl.IsPatched(255))
			{
				WrappersManagerImpl.GetPatch(255).__Gen_Wrap_89(mgr, afterUpdate, onPass);
			}
			else if (Gate != null)
			{
				Gate(mgr, afterUpdate, onPass);
			}
			else
			{
				Check(mgr, afterUpdate, onPass);
			}
		}

		public static bool TryRunBeforeUpdate(PatchManager mgr, GCloud.Dolphin.UpdateType updateType, string userDefineStr, Action<bool> setOpen, System.Action continueUpdate)
		{
			if (WrappersManagerImpl.IsPatched(325))
			{
				return WrappersManagerImpl.GetPatch(325).__Gen_Wrap_92(mgr, updateType, userDefineStr, setOpen, continueUpdate);
			}
			System.Action continueUpdate2 = continueUpdate;
			string whiteList = null;
			if (updateType != GCloud.Dolphin.UpdateType.UpdateType_Program || !TryReadWhiteList(userDefineStr, setOpen, out whiteList))
			{
				whiteList = lastWhiteListRaw;
			}
			if (hasWhiteListSnapshot && whiteList == lastWhiteListRaw)
			{
				return !beforeUpdatePassed;
			}
			hasWhiteListSnapshot = true;
			lastWhiteListRaw = whiteList;
			SetLowEndWhiteList(whiteList);
			if (dialogShowing && showingKind == Kind.LowEnd && !ShouldBlockLowEnd())
			{
				PatchLog.Info("[DeviceIntercept] 白名单变为放行，关闭已弹出的低档机提示");
				CloseShowingDialogAndContinue();
				return false;
			}
			System.Action onPass = () =>
			{
				beforeUpdatePassed = true;
				dialogShowing = false;
				pendingContinue = null;
				continueUpdate2?.Invoke();
			};
			if (!beforeUpdateStarted)
			{
				beforeUpdateStarted = true;
				pendingContinue = onPass;
				Run(mgr, afterUpdate: false, onPass);
				return true;
			}
			pendingContinue = onPass;
			Run(mgr, afterUpdate: false, onPass);
			return true;
		}

		private static bool TryReadWhiteList(string userDefineStr, Action<bool> setOpen, out string whiteList)
		{
			if (WrappersManagerImpl.IsPatched(328))
			{
				return WrappersManagerImpl.GetPatch(328).__Gen_Wrap_10(userDefineStr, setOpen, out whiteList);
			}
			whiteList = null;
			string text = ReadUserDefine(userDefineStr, setOpen);
			if (string.IsNullOrEmpty(userDefineStr))
			{
				return false;
			}
			try
			{
				if (PatchCustomConfig.GetString(PatchCustomConfig.ParseCustomDic(userDefineStr), "interceptWhiteList") == null)
				{
					return false;
				}
				whiteList = text;
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}

		private static void CloseShowingDialogAndContinue()
		{
			if (WrappersManagerImpl.IsPatched(335))
			{
				WrappersManagerImpl.GetPatch(335).__Gen_Wrap_17();
				return;
			}
			dialogShowing = false;
			showingKind = Kind.None;
			PatchUI patchUI = ((showingMgr != null) ? showingMgr.InterceptUi : null);
			if (patchUI != null)
			{
				patchUI.OnClose();
			}
			beforeUpdatePassed = true;
			System.Action action = pendingContinue;
			pendingContinue = null;
			showingMgr = null;
			action?.Invoke();
		}

		private static string ReadUserDefine(string userDefineStr, Action<bool> setOpen)
		{
			if (WrappersManagerImpl.IsPatched(329))
			{
				return WrappersManagerImpl.GetPatch(329).__Gen_Wrap_2(userDefineStr, setOpen);
			}
			if (string.IsNullOrEmpty(userDefineStr))
			{
				return null;
			}
			try
			{
				Dictionary<string, object> dictionary = PatchCustomConfig.ParseCustomDic(userDefineStr);
				if (dictionary == null)
				{
					return null;
				}
				if (PatchCustomConfig.TryGetBool(dictionary, "isGray", out var value))
				{
					PatchOptions.EnablePatchGray = value;
				}
				if (PatchCustomConfig.TryGetBool(dictionary, "isOpen", out var value2))
				{
					setOpen?.Invoke(value2);
				}
				string text = PatchCustomConfig.GetString(dictionary, "interceptWhiteList");
				if (text != null)
				{
					return text;
				}
			}
			catch (Exception ex)
			{
				PatchLog.Error("[DeviceIntercept] 解析更新自定义配置失败: " + ex.Message);
			}
			return null;
		}

		private static bool ShowDialog(PatchManager mgr, string title, string message, string confirmLabel, System.Action onConfirm, Action<string> onLinkClick, string copyLabel, System.Action onCopy)
		{
			if (WrappersManagerImpl.IsPatched(308))
			{
				return WrappersManagerImpl.GetPatch(308).__Gen_Wrap_88(mgr, title, message, confirmLabel, onConfirm, onLinkClick, copyLabel, onCopy);
			}
			System.Action onConfirm2 = onConfirm;
			System.Action onCopy2 = onCopy;
			PatchUI patchUI = ((mgr != null) ? mgr.InterceptUi : null);
			if (patchUI == null)
			{
				PatchLog.Error("[DeviceIntercept] uiInstance 为空，无法弹窗。title=" + title + ", msg=" + message);
				return false;
			}
			if (string.IsNullOrEmpty(copyLabel))
			{
				patchUI.ShowTipMessage(title, message, () =>
				{
					onConfirm2?.Invoke();
				}, string.IsNullOrEmpty(confirmLabel) ? "确定" : confirmLabel);
			}
			else
			{
				patchUI.ShowTipMessage(title, message, new ButtonInfo[2]
				{
					new ButtonInfo(copyLabel, () =>
					{
						onCopy2?.Invoke();
					}, default, closeOnClick: false),
					new ButtonInfo(string.IsNullOrEmpty(confirmLabel) ? "确定" : confirmLabel, () =>
					{
						onConfirm2?.Invoke();
					})
				});
			}
			patchUI.SetMessageHorizontalAlignment(HorizontalAlignmentOptions.Left);
			patchUI.BindMessageLink(onLinkClick);
			return true;
		}

		private static void ReportDeviceInfoOnce()
		{
			if (WrappersManagerImpl.IsPatched(264))
			{
				WrappersManagerImpl.GetPatch(264).__Gen_Wrap_17();
			}
			else if (!deviceInfoReported)
			{
				deviceInfoReported = true;
				try
				{
					string reportDeviceName = GetReportDeviceName();
					int deviceGrade = PrePatchGradeReader.GetDeviceGrade();
					string text = (PrePatchGradeReader.LastGradeRecognized ? deviceGrade.ToString() : ("unknown-" + deviceGrade));
					string text2 = SanitizeReportValue(PrePatchGradeReader.GetGradeDeviceModel());
					string text3 = SanitizeReportValue(SystemInfo.graphicsDeviceName);
					string text4 = "DeviceName:" + reportDeviceName + ";Grade:" + text + ";CpuModel:" + text2 + ";GpuModel:" + text3;
					PatchLog.Info("[DeviceIntercept] 上报设备信息 DeviceInfo=" + text4);
					MSDKBeaconUtil.ReportEvent("game_device_info", "DeviceInfo", text4);
				}
				catch (Exception ex)
				{
					PatchLog.Info("[DeviceIntercept] 上报设备信息失败: " + ex.Message);
				}
			}
		}

		private static string SanitizeReportValue(string value)
		{
			if (WrappersManagerImpl.IsPatched(267))
			{
				return WrappersManagerImpl.GetPatch(267).__Gen_Wrap_8(value);
			}
			if (string.IsNullOrWhiteSpace(value))
			{
				return "unknown";
			}
			return value.Replace(';', ',').Replace('\r', ' ').Replace('\n', ' ')
				.Trim();
		}

		private static string GetReportDeviceName()
		{
			if (WrappersManagerImpl.IsPatched(265))
			{
				return WrappersManagerImpl.GetPatch(265).__Gen_Wrap_19();
			}
			return SanitizeReportValue(ReadAndroidDeviceName());
		}

		private static string ReadAndroidDeviceName()
		{
			if (WrappersManagerImpl.IsPatched(266))
			{
				return WrappersManagerImpl.GetPatch(266).__Gen_Wrap_19();
			}
			try
			{
				using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.os.SystemProperties"))
				{
					for (int i = 0; i < AndroidMarketNameKeys.Length; i++)
					{
						string text = androidJavaClass.CallStatic<string>("get", new object[2]
						{
							AndroidMarketNameKeys[i],
							""
						});
						if (!string.IsNullOrWhiteSpace(text))
						{
							return text.Trim();
						}
					}
				}
				using AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("android.os.Build");
				string text2 = androidJavaClass2.GetStatic<string>("MANUFACTURER") ?? string.Empty;
				string text3 = androidJavaClass2.GetStatic<string>("MODEL") ?? string.Empty;
				string text4 = (text2 + " " + text3).Trim();
				return (text4.Length > 0) ? text4 : null;
			}
			catch (Exception ex)
			{
				PatchLog.Info("[DeviceIntercept] 读取设备名失败: " + ex.Message);
				return null;
			}
		}

		private static void ReportIntercept(Kind kind)
		{
			if (WrappersManagerImpl.IsPatched(307))
			{
				WrappersManagerImpl.GetPatch(307).__Gen_Wrap_66(kind);
				return;
			}
			try
			{
				string text = kind.ToString();
				PatchLog.Info("[DeviceIntercept] 上报拦截 DeviceIntercept=" + text);
				MSDKBeaconUtil.ReportEvent("game_device_info", "DeviceIntercept", text);
			}
			catch (Exception ex)
			{
				PatchLog.Info("[DeviceIntercept] 上报拦截失败: " + ex.Message);
			}
		}

		public static void Check(PatchManager mgr, bool afterUpdate, System.Action onPass)
		{
			if (WrappersManagerImpl.IsPatched(256))
			{
				WrappersManagerImpl.GetPatch(256).__Gen_Wrap_89(mgr, afterUpdate, onPass);
				return;
			}
			System.Action onPass2 = onPass;
			if (afterUpdate && !afterUpdateCacheReset)
			{
				afterUpdateCacheReset = true;
				PrePatchGradeReader.InvalidateCache();
			}
			ReportDeviceInfoOnce();
			Decision decision;
			try
			{
				decision = Evaluate(afterUpdate);
			}
			catch (Exception ex)
			{
				PatchLog.Error("[DeviceIntercept] 判定异常，跳过拦截: " + ex);
				onPass2?.Invoke();
				return;
			}
			if (decision.Kind == Kind.None || (decision.AlreadyContinued && !decision.QuitOnConfirm))
			{
				onPass2?.Invoke();
				return;
			}
			PatchLog.Info("[DeviceIntercept] afterUpdate=" + afterUpdate + " kind=" + decision.Kind.ToString() + " quit=" + decision.QuitOnConfirm);
			ReportIntercept(decision.Kind);
			System.Action action = () =>
			{
				if (!decision.QuitOnConfirm)
				{
					MarkContinued(decision.Kind);
					RememberSoftDialogConfirmed();
					onPass2?.Invoke();
				}
				else
				{
					Application.Quit();
				}
			};
			string text = ((decision.Kind == Kind.Emulator) ? DeviceInterceptConfig.CopyUrlLabel : null);
			System.Action onCopy = ((text == null) ? null : ((System.Action)(() =>
			{
				OnEmulatorLinkClicked(decision.Website);
			})));
			if (!ShowDialog(mgr, decision.Title, decision.Message, decision.ConfirmLabel, action, OnEmulatorLinkClicked, text, onCopy))
			{
				PatchLog.Error("[DeviceIntercept] 无法弹出提示，按开关兜底。quit=" + decision.QuitOnConfirm);
				dialogShowing = false;
				action();
			}
			else
			{
				dialogShowing = true;
				showingKind = decision.Kind;
				showingMgr = mgr;
			}
		}

		private static void OnEmulatorLinkClicked(string linkId)
		{
			if (WrappersManagerImpl.IsPatched(262))
			{
				WrappersManagerImpl.GetPatch(262).__Gen_Wrap_4(linkId);
				return;
			}
			string text = (string.IsNullOrEmpty(linkId) ? DeviceInterceptConfig.EmulatorOfficialUrl : linkId);
			if (!string.IsNullOrEmpty(text))
			{
				if (DeviceInterceptConfig.EmulatorOpenHostBrowser)
				{
					Application.OpenURL(text);
					return;
				}
				GUIUtility.systemCopyBuffer = text;
				PatchLog.Info("[DeviceIntercept] 已拷贝网址: " + text);
			}
		}

		private static bool HasConfirmedSoftDialog()
		{
			if (WrappersManagerImpl.IsPatched(294))
			{
				return WrappersManagerImpl.GetPatch(294).__Gen_Wrap_34();
			}
			return PlayerPrefs.GetInt("DeviceIntercept.SoftDialogConfirmed", 0) == 1;
		}

		private static void RememberSoftDialogConfirmed()
		{
			if (WrappersManagerImpl.IsPatched(260))
			{
				WrappersManagerImpl.GetPatch(260).__Gen_Wrap_17();
				return;
			}
			PlayerPrefs.SetInt("DeviceIntercept.SoftDialogConfirmed", 1);
			PlayerPrefs.Save();
		}

		private static void MarkContinued(Kind kind)
		{
			if (WrappersManagerImpl.IsPatched(259))
			{
				WrappersManagerImpl.GetPatch(259).__Gen_Wrap_66(kind);
				return;
			}
			switch (kind)
			{
			case Kind.Harmony:
				DeviceInterceptConfig.HarmonyContinued = true;
				break;
			case Kind.Emulator:
				DeviceInterceptConfig.EmulatorContinued = true;
				break;
			case Kind.LowEnd:
				DeviceInterceptConfig.LowEndContinued = true;
				break;
			}
		}

		public static void SetLowEndWhiteList(string raw)
		{
			if (WrappersManagerImpl.IsPatched(334))
			{
				WrappersManagerImpl.GetPatch(334).__Gen_Wrap_4(raw);
				return;
			}
			lowEndInterceptEnabled = true;
			lowEndWhiteList.Clear();
			if (string.IsNullOrWhiteSpace(raw))
			{
				PatchLog.Info("[DeviceIntercept] interceptWhiteList 为空，低档机拦截开启");
				return;
			}
			string[] array = raw.Split('#');
			int i = 0;
			string text = (array[0] ?? string.Empty).Trim();
			if (text == "0" || text == "1")
			{
				lowEndInterceptEnabled = text == "1";
				i = 1;
			}
			for (; i < array.Length; i++)
			{
				string text2 = (array[i] ?? string.Empty).Trim();
				if (text2.Length > 0)
				{
					lowEndWhiteList.Add(text2);
				}
			}
			PatchLog.Info("[DeviceIntercept] lowEndEnabled=" + lowEndInterceptEnabled + " whiteList=" + raw);
		}

		private static bool ShouldBlockLowEnd()
		{
			if (WrappersManagerImpl.IsPatched(301))
			{
				return WrappersManagerImpl.GetPatch(301).__Gen_Wrap_34();
			}
			if (!lowEndInterceptEnabled)
			{
				return false;
			}
			string gradeDeviceModel = PrePatchGradeReader.GetGradeDeviceModel();
			if (!string.IsNullOrEmpty(gradeDeviceModel) && lowEndWhiteList.Contains(gradeDeviceModel.Trim()))
			{
				PatchLog.Info("[DeviceIntercept] 低档机命中白名单: " + gradeDeviceModel);
				return false;
			}
			return true;
		}

		private static Decision Evaluate(bool afterUpdate)
		{
			if (WrappersManagerImpl.IsPatched(291))
			{
				return WrappersManagerImpl.GetPatch(291).__Gen_Wrap_84(afterUpdate);
			}
			if (IsAndroidEmulator())
			{
				return SoftDialog();
			}
			if (IsMobileDevice() && IsLowEndGrade(afterUpdate) && ShouldBlockLowEnd())
			{
				string message = MessageFromText(DeviceInterceptConfig.CommonTextId, DeviceInterceptConfig.LowEndMessage);
				return new Decision
				{
					Kind = Kind.LowEnd,
					AlreadyContinued = DeviceInterceptConfig.LowEndContinued,
					QuitOnConfirm = DeviceInterceptConfig.LowEndQuitOnConfirm,
					Title = DeviceInterceptConfig.LowEndTitle,
					Message = message,
					ConfirmLabel = DeviceInterceptConfig.LowEndConfirmLabel,
					Website = ExtractWebsite(message)
				};
			}
			if (IsHarmonyOs5OrAbove())
			{
				return SoftDialog();
			}
			return default;
		}

		private static Decision SoftDialog()
		{
			if (WrappersManagerImpl.IsPatched(293))
			{
				return WrappersManagerImpl.GetPatch(293).__Gen_Wrap_82();
			}
			bool emulatorQuitOnConfirm = DeviceInterceptConfig.EmulatorQuitOnConfirm;
			if (!emulatorQuitOnConfirm && (DeviceInterceptConfig.EmulatorContinued || HasConfirmedSoftDialog()))
			{
				return default;
			}
			string message = MessageFromText(DeviceInterceptConfig.EmulatorTextId, DeviceInterceptConfig.EmulatorMessage);
			return new Decision
			{
				Kind = Kind.Emulator,
				AlreadyContinued = false,
				QuitOnConfirm = emulatorQuitOnConfirm,
				Title = DeviceInterceptConfig.EmulatorTitle,
				Message = message,
				ConfirmLabel = DeviceInterceptConfig.EmulatorConfirmLabel,
				Website = ExtractWebsite(message)
			};
		}

		private static string ExtractWebsite(string message)
		{
			if (WrappersManagerImpl.IsPatched(298))
			{
				return WrappersManagerImpl.GetPatch(298).__Gen_Wrap_8(message);
			}
			if (string.IsNullOrEmpty(message))
			{
				return string.Empty;
			}
			Match match = WebsiteRegex.Match(message);
			if (!match.Success)
			{
				return string.Empty;
			}
			return match.Value;
		}

		private static bool IsLowEndGrade(bool afterUpdate)
		{
			if (WrappersManagerImpl.IsPatched(300))
			{
				return WrappersManagerImpl.GetPatch(300).__Gen_Wrap_83(afterUpdate);
			}
			int num = ((HotfixGradeProvider != null) ? HotfixGradeProvider() : PrePatchGradeReader.GetDeviceGrade());
			PatchLog.Info("[DeviceIntercept] afterUpdate=" + afterUpdate + " grade=" + num + " threshold=" + DeviceInterceptConfig.LowGradeMaxInclusive);
			return num <= DeviceInterceptConfig.LowGradeMaxInclusive;
		}

		private static string MessageFromText(int textId, string fallback)
		{
			if (WrappersManagerImpl.IsPatched(295))
			{
				return WrappersManagerImpl.GetPatch(295).__Gen_Wrap_81(textId, fallback);
			}
			string text = PrePatchGradeReader.ReadClientText(textId);
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return fallback ?? string.Empty;
		}

		public static bool IsHarmonyDevice()
		{
			if (WrappersManagerImpl.IsPatched(303))
			{
				return WrappersManagerImpl.GetPatch(303).__Gen_Wrap_34();
			}
			string text = SystemInfo.operatingSystem ?? string.Empty;
			if (text.IndexOf("Harmony", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("OpenHarmony", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
			try
			{
				using AndroidJavaClass properties = new AndroidJavaClass("android.os.SystemProperties");
				if (HasAndroidProperty(properties, "hw_sc.build.platform.version") || HasAndroidProperty(properties, "ro.build.harmony_version") || HasAndroidProperty(properties, "hw_sc.build.os.version"))
				{
					return true;
				}
			}
			catch (Exception ex)
			{
				PatchLog.Info("[DeviceIntercept] 读取鸿蒙系统属性失败: " + ex.Message);
			}
			return false;
		}

		private static bool HasAndroidProperty(AndroidJavaClass properties, string key)
		{
			if (WrappersManagerImpl.IsPatched(304))
			{
				return WrappersManagerImpl.GetPatch(304).__Gen_Wrap_5(properties, key);
			}
			return !string.IsNullOrEmpty(properties.CallStatic<string>("get", new object[2] { key, "" }));
		}

		public static bool IsHarmonyOs5OrAbove()
		{
			if (WrappersManagerImpl.IsPatched(302))
			{
				return WrappersManagerImpl.GetPatch(302).__Gen_Wrap_34();
			}
			if (!IsHarmonyDevice())
			{
				return false;
			}
			int harmonyMajorVersion = GetHarmonyMajorVersion();
			bool result = harmonyMajorVersion >= 5;
			PatchLog.Info("[DeviceIntercept] HarmonyOS 主版本=" + harmonyMajorVersion + " 5.0及以上=" + result);
			return result;
		}

		private static int GetHarmonyMajorVersion()
		{
			if (WrappersManagerImpl.IsPatched(305))
			{
				return WrappersManagerImpl.GetPatch(305).__Gen_Wrap_47();
			}
			string text = SystemInfo.operatingSystem ?? string.Empty;
			if (text.IndexOf("Harmony", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				int num = ParseMajor(text);
				if (num >= 0)
				{
					return num;
				}
			}
			try
			{
				using AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.os.SystemProperties");
				string[] array = new string[3] { "hw_sc.build.os.version", "hw_sc.build.platform.version", "ro.build.harmony_version" };
				for (int i = 0; i < array.Length; i++)
				{
					int num2 = ParseMajor(androidJavaClass.CallStatic<string>("get", new object[2]
					{
						array[i],
						""
					}));
					if (num2 >= 0)
					{
						return num2;
					}
				}
				string text2 = androidJavaClass.CallStatic<string>("get", new object[2] { "ro.build.version.emui", "" }) ?? string.Empty;
				if (text2.IndexOf("Harmony", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return ParseMajor(text2);
				}
			}
			catch (Exception ex)
			{
				PatchLog.Info("[DeviceIntercept] 读取鸿蒙版本失败: " + ex.Message);
			}
			return -1;
		}

		private static int ParseMajor(string text)
		{
			if (WrappersManagerImpl.IsPatched(306))
			{
				return WrappersManagerImpl.GetPatch(306).__Gen_Wrap_1(text);
			}
			if (string.IsNullOrEmpty(text))
			{
				return -1;
			}
			Match match = HarmonyVersionRegex.Match(text);
			if (!match.Success || !int.TryParse(match.Groups[1].Value, out var result))
			{
				return -1;
			}
			return result;
		}

		private static bool IsAndroidEmulator()
		{
			if (WrappersManagerImpl.IsPatched(292))
			{
				return WrappersManagerImpl.GetPatch(292).__Gen_Wrap_34();
			}
			return PatchAndroidEmulatorDetect.Detect();
		}

		private static bool IsMobileDevice()
		{
			if (WrappersManagerImpl.IsPatched(299))
			{
				return WrappersManagerImpl.GetPatch(299).__Gen_Wrap_34();
			}
			return true;
		}
	}
}
