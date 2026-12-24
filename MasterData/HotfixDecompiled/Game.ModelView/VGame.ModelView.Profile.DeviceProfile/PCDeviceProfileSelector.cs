namespace VGame.ModelView.Profile.DeviceProfile
{
	public class PCDeviceProfileSelector : IDeviceProfileSelector
	{
		private const int FallbackGrade = 2;

		private string GPUFamily;

		private string GLVersion;

		private string DeviceModel;

		private string DeviceMake;

		private string OSVersion;

		private int MemorySizeInGB;

		private int CPUNumCores;

		private int CPUMaxFreq;

		private int GPUMemoryMB;

		private string CPU;

		private readonly IDeviceProfileConfigProvider configProvider;

		private ETCQualityGrade QualityGrade;

		private bool InBlackList;

		private static readonly Regex CpuIntelFamily = new Regex("i[3-9]-\\d{4,5}", (RegexOptions)9);

		private static readonly Regex CpuUltraFamily = new Regex("ultra\\s+[3579]\\s+\\d{3}", (RegexOptions)9);

		private static readonly Regex CpuRyzenFamily = new Regex("ryzen(?:\\s+ai)?\\s+\\d+\\s+(?:[a-z]{1,3}\\s+)?\\d{3,5}", (RegexOptions)9);

		private static readonly Regex GpuNumberFamily = new Regex("(rtx|gtx|rx)\\s*(\\d{3,4})", (RegexOptions)9);

		private static readonly Regex CpuIntelGenTier = new Regex("i([3-9])-(\\d{4,5})", (RegexOptions)9);

		private static readonly Regex CpuUltraGenTier = new Regex("ultra\\s+([3579])\\s+\\d{3}", (RegexOptions)9);

		private static readonly Regex CpuRyzenTier = new Regex("ryzen(?:\\s+ai)?\\s+([3579])\\s+", (RegexOptions)9);

		private static readonly Regex CpuModelNumber = new Regex("\\d{3,5}", (RegexOptions)8);

		public PCDeviceProfileSelector()
			: this(DeviceProfileManager.ConfigProvider)
		{
		}

		public PCDeviceProfileSelector(IDeviceProfileConfigProvider configProvider)
		{
			int num = 1;
			IDeviceProfileConfigProvider deviceProfileConfigProvider = default;
			PCDeviceProfileSelector pCDeviceProfileSelector = default;
			while (true)
			{
				PCDeviceProfileSelector pCDeviceProfileSelector2;
				object obj;
				switch (num)
				{
				default:
					QualityGrade = (ETCQualityGrade)2;
					base..ctor();
					pCDeviceProfileSelector2 = this;
					obj = configProvider;
					if (obj == null)
					{
						deviceProfileConfigProvider = (IDeviceProfileConfigProvider)obj;
						pCDeviceProfileSelector = pCDeviceProfileSelector2;
						num = 0;
						break;
					}
					goto IL_004e;
				case 0:
					pCDeviceProfileSelector2 = pCDeviceProfileSelector;
					obj = new EmptyDeviceProfileConfigProvider();
					goto IL_004e;
				case 2:
					{
						pCDeviceProfileSelector.configProvider = deviceProfileConfigProvider;
						return;
					}
					IL_004e:
					deviceProfileConfigProvider = (IDeviceProfileConfigProvider)obj;
					pCDeviceProfileSelector = pCDeviceProfileSelector2;
					num = 2;
					break;
				}
			}
		}

		public string GetGPUFamily()
		{
			return GPUFamily;
		}

		public string GetGLVersion()
		{
			return GLVersion;
		}

		public string GetDeviceModel()
		{
			return DeviceModel;
		}

		public string GetDeviceMake()
		{
			return DeviceMake;
		}

		public string GetOSVersion()
		{
			return OSVersion;
		}

		public int GetMemorySizeInGB()
		{
			return MemorySizeInGB;
		}

		public int GetCPUNumCores()
		{
			return CPUNumCores;
		}

		public int GetCPUMaxFreq()
		{
			return CPUMaxFreq;
		}

		private void InitDeviceInfo()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					GPUFamily = SystemInfo.graphicsDeviceName;
					Log.Info((string)(ZString.Format((string)("GPUFamily: {0}"), (string)(GPUFamily))));
					GLVersion = SystemInfo.graphicsDeviceVersion;
					Log.Info((string)(ZString.Format((string)("GLVersion: {0}"), (string)(GLVersion))));
					DeviceModel = SystemInfo.deviceModel;
					Log.Info((string)(ZString.Format((string)("DeviceModel: {0}"), (string)(DeviceModel))));
					DeviceMake = "Apple";
					Log.Info((string)(ZString.Format((string)("DeviceMake: {0}"), (string)(DeviceMake))));
					OSVersion = SystemInfo.operatingSystem;
					Log.Info((string)(ZString.Format((string)("IOSVersion: {0}"), (string)(OSVersion))));
					num = ((SystemInfo.systemMemorySize % ExprUtility.Xor((-188772189), (-188771165)) == 0) ? 0 : 2);
					break;
				case 0:
					num3 = SystemInfo.systemMemorySize / (1024);
					goto IL_0196;
				case 2:
					num3 = ExprUtility.Divide((SystemInfo.systemMemorySize), (ExprUtility.Xor((-188772189), (-188771165)))) + (1);
					goto IL_0196;
				case 1:
					{
						int memorySizeInGB = num2;
						MemorySizeInGB = memorySizeInGB;
						Log.Info((string)(ZString.Format((string)("MemorySizeInGB: {0}"), (MemorySizeInGB))));
						CPUNumCores = SystemInfo.processorCount;
						Log.Info((string)(ZString.Format((string)("CPUNumCores: {0}"), (CPUNumCores))));
						CPUMaxFreq = SystemInfo.processorFrequency;
						Log.Info((string)(ZString.Format((string)("CPUMaxFreq: {0}"), (CPUMaxFreq))));
						GPUMemoryMB = SystemInfo.graphicsMemorySize;
						Log.Info((string)(ZString.Format((string)("GPUMemoryMB: {0}"), (GPUMemoryMB))));
						CPU = SystemInfo.processorType;
						Log.Info((string)(ZString.Format((string)("CPU: {0}"), (string)(CPU))));
						return;
					}
					IL_0196:
					num2 = num3;
					num = 1;
					break;
				}
			}
		}

		private unsafe void InitByConfig()
		{
			int num = 7;
			int num9 = default;
			bool flag2 = default;
			int num6 = default;
			bool flag = default;
			DeviceProfileConfig deviceProfileConfig = default;
			int num4 = default;
			string text = default;
			DeviceProfileConfig deviceProfileConfig2 = default;
			int num8 = default;
			string text2 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				DeviceProfileConfig deviceProfileConfig3;
				int num5;
				int num7;
				switch (num)
				{
				case 6:
				{
					int num10 = num9;
					if (!flag2)
					{
						num6 = num10;
						num = 14;
					}
					else
					{
						num6 = num10;
						num = 3;
					}
					break;
				}
				case 11:
					flag = PCDeviceProfileSelector.TryMatchByFallback((string)(CPU), (CPUNumCores), (DeviceProfileConfig)(deviceProfileConfig), out *(int*)((UIntPtr)(&num4)), out *(string*)((UIntPtr)(&text)));
					goto IL_0152;
				case 15:
					flag = PCDeviceProfileSelector.TryMatchBySimilarFrequency((string)(CPU), (IReadOnlyList<PCDeviceGradeRule>)(((DeviceProfileConfig)(deviceProfileConfig)).PCCpuGrades), (CPUMaxFreq), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, out *(int*)((UIntPtr)(&num4)), out *(string*)((UIntPtr)(&text)));
					goto IL_00bf;
				default:
					deviceProfileConfig3 = ((IDeviceProfileConfigProvider)(configProvider)).GetConfig();
					if (deviceProfileConfig3 == null)
					{
						deviceProfileConfig2 = deviceProfileConfig3;
						num = 12;
						break;
					}
					goto IL_02f0;
				case 13:
					flag = PCDeviceProfileSelector.TryMatchGrade((string)(CPU), (IReadOnlyList<PCDeviceGradeRule>)(((DeviceProfileConfig)(deviceProfileConfig)).PCCpuGrades), out *(int*)((UIntPtr)(&num4)), out *(string*)((UIntPtr)(&text)));
					if (!flag)
					{
						num = 15;
						break;
					}
					goto IL_00bf;
				case 4:
					Log.LogInfo((string)(ZString.Format((string)("设备档位：{0}，gpuModel：{1}，匹配：{2}"), (num8), (string)(GPUFamily), (string)(text2))));
					goto IL_014a;
				case 9:
					flag2 = PCDeviceProfileSelector.TryMatchGrade((string)(GPUFamily), (IReadOnlyList<PCDeviceGradeRule>)(((DeviceProfileConfig)(deviceProfileConfig)).PCGpuGrades), out *(int*)((UIntPtr)(&num8)), out *(string*)((UIntPtr)(&text2)));
					if (!flag2)
					{
						num = 10;
						break;
					}
					goto IL_029a;
				case 0:
					Log.LogInfo((string)(ZString.Format((string)("设备档位：{0}，cpuModel：{1}，匹配：{2}"), (num4), (string)(CPU), (string)(text))));
					goto IL_00ca;
				case 10:
					flag2 = PCDeviceProfileSelector.TryMatchBySimilarVram((string)(GPUFamily), (IReadOnlyList<PCDeviceGradeRule>)(((DeviceProfileConfig)(deviceProfileConfig)).PCGpuGrades), (GPUMemoryMB), out *(int*)((UIntPtr)(&num8)), out *(string*)((UIntPtr)(&text2)));
					goto IL_029a;
				case 12:
					deviceProfileConfig3 = DeviceProfileConfig.Empty;
					goto IL_02f0;
				case 5:
					Log.LogWarning((string)(ZString.Format((string)("设备未识别，gpuModel：{0}"), (string)(GPUFamily))));
					goto IL_014a;
				case 3:
					num5 = num6;
					num7 = num8;
					goto IL_0328;
				case 14:
					num5 = num6;
					num7 = -1;
					goto IL_0328;
				case 2:
					Log.LogWarning((string)(ZString.Format((string)("设备未识别，cpuModel：{0}"), (string)(CPU))));
					goto IL_00ca;
				case 1:
					deviceProfileConfig = deviceProfileConfig2;
					InBlackList = (byte)(0) != 0;
					if (((PCDeviceProfileSelector)(this)).TryApplySpecial((DeviceProfileConfig)(deviceProfileConfig)))
					{
						return;
					}
					num = 13;
					break;
				case 8:
					{
						Log.LogInfo((string)(ZString.Format((string)("PC设备档位：{0}"), ((int)(QualityGrade = (ETCQualityGrade)PCDeviceProfileSelector.CombineGrade((num2), (num3)))))));
						return;
					}
					IL_0328:
					num3 = num7;
					num2 = num5;
					num = 8;
					break;
					IL_00ca:
					num = 9;
					break;
					IL_029a:
					num = ((!flag2) ? 5 : 4);
					break;
					IL_0152:
					num = ((!flag) ? 2 : 0);
					break;
					IL_02f0:
					deviceProfileConfig2 = deviceProfileConfig3;
					num = 1;
					break;
					IL_014a:
					num9 = (flag ? num4 : -1);
					num = 6;
					break;
					IL_00bf:
					if (!flag)
					{
						num = 11;
						break;
					}
					goto IL_0152;
				}
			}
		}

		public void InitData()
		{
			((PCDeviceProfileSelector)(this)).InitDeviceInfo();
			((PCDeviceProfileSelector)(this)).InitByConfig();
		}

		public ETCQualityGrade Evaluate(string cpuModel, string gpuModel, int cpuFreqMHz = 0, int gpuMemoryMB = 0, int cpuThreads = 0)
		{
			CPU = cpuModel;
			GPUFamily = gpuModel;
			CPUMaxFreq = cpuFreqMHz;
			GPUMemoryMB = gpuMemoryMB;
			CPUNumCores = cpuThreads;
			((PCDeviceProfileSelector)(this)).InitByConfig();
			return QualityGrade;
		}

		public ETCQualityGrade GetDeviceGrade()
		{
			return QualityGrade;
		}

		public bool IsInBlackList()
		{
			return InBlackList;
		}

		private bool TryApplySpecial(DeviceProfileConfig config)
		{
			int num = 6;
			string text2 = default;
			object obj3 = default;
			object obj = default;
			object obj2 = default;
			string text3 = default;
			DeviceProfileSpecialRule current = default;
			bool flag = default;
			while (true)
			{
				string text6;
				string text4;
				string text5;
				switch (num)
				{
				case 3:
					text2 = (string)obj3;
					text6 = DeviceModel;
					if (text6 == null)
					{
						obj = text6;
						num = 4;
						break;
					}
					goto IL_00bd;
				default:
					text4 = CPU;
					if (text4 == null)
					{
						obj2 = text4;
						num = 0;
						break;
					}
					goto IL_0085;
				case 0:
					text4 = string.Empty;
					goto IL_0085;
				case 4:
					text6 = string.Empty;
					goto IL_00bd;
				case 5:
					text5 = string.Empty;
					goto IL_00a1;
				case 1:
					text3 = (string)obj2;
					text5 = GPUFamily;
					if (text5 == null)
					{
						obj3 = text5;
						num = 5;
						break;
					}
					goto IL_00a1;
				case 2:
					{
						string text = (string)obj;
						using (IEnumerator<DeviceProfileSpecialRule> enumerator = ((DeviceProfileConfig)(config)).SpecialDevices.GetEnumerator())
						{
							while (true)
							{
								IL_0336:
								num = 8;
								while (true)
								{
									switch (num)
									{
									case 4:
										Log.Error((string)(ZString.Format((string)("检测到0档机，match：{0}"), (string)(((DeviceProfileSpecialRule)(current)).MatchValue))));
										goto IL_02ea;
									case 2:
										flag = ((text3.IndexOf(((DeviceProfileSpecialRule)(current)).MatchValue, (StringComparison)5) < ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0) == 0;
										goto IL_0121;
									default:
										current = enumerator.Current;
										if (((DeviceProfileSpecialRule)(current)).Platform == (DeviceProfilePlatform)(1))
										{
											num = 1;
											continue;
										}
										break;
									case 1:
										if (!string.IsNullOrEmpty(((DeviceProfileSpecialRule)(current)).MatchValue))
										{
											num = 9;
											continue;
										}
										break;
									case 10:
										if (((DeviceProfileSpecialRule)(current)).MatchType == (DeviceProfileMatchType)ExprUtility.Xor((-2097817526), (-2097817525)))
										{
											num = 6;
											continue;
										}
										goto IL_0121;
									case 8:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00e8;
										}
										num = 3;
										continue;
									case 6:
										flag = string.Equals(text.Trim(), ((DeviceProfileSpecialRule)(current)).MatchValue.Trim(), (StringComparison)5);
										goto IL_0121;
									case 7:
										flag = ((text2.IndexOf(((DeviceProfileSpecialRule)(current)).MatchValue, (StringComparison)5) < 0) ? 1 : 0) == 0;
										goto IL_0121;
									case 0:
										num = ((((DeviceProfileSpecialRule)(current)).MatchType != (DeviceProfileMatchType)2) ? 10 : 7);
										continue;
									case 9:
										flag = (byte)(0) != 0;
										num = ((((DeviceProfileSpecialRule)(current)).MatchType == (DeviceProfileMatchType)3) ? 2 : 0);
										continue;
									case 5:
										QualityGrade = (ETCQualityGrade)((DeviceProfileSpecialRule)(current)).Grade;
										InBlackList = QualityGrade == (ETCQualityGrade)(0);
										Log.LogInfo((string)(ZString.Format((string)("设备档位：{0}，特殊设备：{1}"), (((DeviceProfileSpecialRule)(current)).Grade), (string)(((DeviceProfileSpecialRule)(current)).MatchValue))));
										if (((DeviceProfileSpecialRule)(current)).Grade == 0)
										{
											num = 4;
											continue;
										}
										goto IL_02ea;
									case 11:
										{
											return (byte)(1) != 0;
										}
										IL_0121:
										if (flag)
										{
											num = 5;
											continue;
										}
										break;
										IL_02ea:
										num = 11;
										continue;
									}
									goto IL_0336;
									continue;
									end_IL_00e8:
									break;
								}
								break;
							}
						}
						return 0 switch
						{
							_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
						};
					}
					IL_0085:
					obj2 = text4;
					num = 1;
					break;
					IL_00a1:
					obj3 = text5;
					num = 3;
					break;
					IL_00bd:
					obj = text6;
					num = 2;
					break;
				}
			}
		}

		private static bool TryMatchGrade(string deviceText, IReadOnlyList<PCDeviceGradeRule> rules, out int grade, out string matchedName)
		{
			int num = 4;
			int num2 = default;
			int num3 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (rules.Count != 0)
					{
						num = 10;
						break;
					}
					goto IL_0148;
				case 10:
					num2 = -1;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0113;
				case 11:
					if (PCDeviceProfileSelector.IsConfigNameWithOptionalVendor((string)(text), (string)(deviceText)))
					{
						goto IL_00a9;
					}
					goto IL_01c6;
				default:
					grade = -1;
					matchedName = string.Empty;
					if (!string.IsNullOrEmpty(deviceText) && rules != null)
					{
						num = 9;
						break;
					}
					goto IL_0148;
				case 0:
					num = ((num3 < rules.Count) ? 2 : 6);
					break;
				case 8:
					if (((deviceText.IndexOf(text, (StringComparison)5) < 0) ? 1 : 0) != 0)
					{
						num = 11;
						break;
					}
					goto IL_00a9;
				case 2:
					text = ((PCDeviceGradeRule)(rules[num3])).MatchName;
					if (!string.IsNullOrEmpty(text))
					{
						num = 1;
						break;
					}
					goto IL_01c6;
				case 1:
					if (text.Length > num2)
					{
						num = 8;
						break;
					}
					goto IL_01c6;
				case 3:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0113;
				case 5:
					num2 = text.Length;
					grade = ((PCDeviceGradeRule)(rules[num3])).Grade;
					matchedName = text;
					goto IL_01c6;
				case 7:
					return (byte)(0) != 0;
				case 6:
					{
						return num2 > 0;
					}
					IL_00a9:
					num = 5;
					break;
					IL_01c6:
					num = 3;
					break;
					IL_0113:
					num = 0;
					break;
					IL_0148:
					num = 7;
					break;
				}
			}
		}

		private static bool IsConfigNameWithOptionalVendor(string configName, string deviceText)
		{
			int num = 6;
			int num2 = default;
			string text = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = text.Length - text2.Length;
					num = ((!char.IsLetterOrDigit(text[num2 - (1)])) ? 5 : 0);
					break;
				case 7:
					num = ((!text.EndsWith(text2, (StringComparison)(4))) ? 1 : 4);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 2:
					if (text2.Length < text.Length)
					{
						num = 7;
						break;
					}
					goto IL_0063;
				default:
					text = PCDeviceProfileSelector.NormalizeDeviceName((string)(configName));
					text2 = PCDeviceProfileSelector.NormalizeDeviceName((string)(deviceText));
					if (text2.Length != 0)
					{
						num = 2;
						break;
					}
					goto IL_0063;
				case 5:
					{
						return PCDeviceProfileSelector.IsVendorPrefix((string)(text.Substring(0, num2).Trim()));
					}
					IL_0063:
					num = 3;
					break;
				}
			}
		}

		private static string NormalizeDeviceName(string value)
		{
			string text = value.Trim().ToLowerInvariant();
			char[] array = new char[2];
			array[ExprUtility.Multiply((-1691519837), (0))] = (char)32;
			array[1] = (char)9;
			string[] array2 = text.Split(array, (StringSplitOptions)ExprUtility.Xor((-2097817526), (-2097817525)));
			return ZString.Join((char)(((ushort)32)), (array2));
		}

		private static bool IsVendorPrefix(string prefix)
		{
			int num = 6;
			string[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (array[num2].Length != 0)
					{
						num = 4;
						break;
					}
					goto IL_0079;
				case 4:
					if (!PCDeviceProfileSelector.IsVendorToken((string)(array[num2])))
					{
						num = 8;
						break;
					}
					goto IL_0079;
				default:
					num = ((prefix.Length != 0) ? 3 : 7);
					break;
				case 3:
					array = prefix.Split((char)32, (StringSplitOptions)(0));
					num2 = 0;
					goto IL_00c8;
				case 8:
					return (byte)(0) != 0;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00c8;
				case 7:
					return (byte)(1) != 0;
				case 2:
					num = ((num2 < array.Length) ? 1 : 0);
					break;
				case 0:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00c8:
					num = 2;
					break;
					IL_0079:
					num = 5;
					break;
				}
			}
		}

		private static bool IsVendorToken(string token)
		{
						goto __obf_state_1204_default;
			__obf_state_1204_5:
				if (!(token == "intel(r)"))
				{
					goto __obf_state_1204_0;
				}
				goto IL_00b2;
			__obf_state_1204_4:
				return token == "ati";
			__obf_state_1204_6:
				if (!(token == "intel"))
				{
					goto __obf_state_1204_5;
				}
				goto IL_00b2;
			__obf_state_1204_0:
				if (!(token == "intel(tm)"))
				{
					goto __obf_state_1204_4;
				}
				goto IL_00b2;
			__obf_state_1204_default:
				if (!(token == "nvidia"))
				{
					goto __obf_state_1204_3;
				}
				goto IL_00b2;
			__obf_state_1204_3:
				if (!(token == "amd"))
				{
					goto __obf_state_1204_6;
				}
				goto IL_00b2;
			__obf_state_1204_1:
				{
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_00b2:
				goto __obf_state_1204_1;


		}

		private static bool TryMatchBySimilarFrequency(string deviceText, IReadOnlyList<PCDeviceGradeRule> rules, int deviceFreqMHz, bool isCpu, out int grade, out string matchedName)
		{
			int num = 8;
			int num2 = default;
			PCDeviceGradeRule pCDeviceGradeRule2 = default;
			string text = default;
			string text2 = default;
			PCDeviceGradeRule pCDeviceGradeRule = default;
			float num5 = default;
			List<string> list = default;
			float num4 = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_004f;
				case 5:
					if (!string.IsNullOrEmpty(((PCDeviceGradeRule)(pCDeviceGradeRule2)).MatchName))
					{
						num = 4;
						break;
					}
					goto IL_01cc;
				case 12:
					Log.LogWarning((string)(ZString.Format((string)("近似匹配失败，{0}无同系列主频配置，型号：{1}，系列：{2}"), (string)(text), (string)(deviceText), (string)(text2))));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					if (string.Equals(PCDeviceProfileSelector.GetModelFamily((string)(((PCDeviceGradeRule)(pCDeviceGradeRule2)).MatchName), ((isCpu ? ((byte)1) : ((byte)0))) != 0), text2, (StringComparison)5))
					{
						num = 1;
						break;
					}
					goto IL_01cc;
				case 0:
					pCDeviceGradeRule = null;
					num5 = 198212703;
					list = new List<string>();
					num2 = 0;
					goto IL_004f;
				case 1:
				{
					int num3 = (int)Math.Round(((PCDeviceGradeRule)(pCDeviceGradeRule2)).BaseFreqGhz * 474423589);
					num4 = Math.Abs(deviceFreqMHz - num3);
					list.Add(ZString.Format((string)("{0}/{1}MHz/{2}档"), (string)(((PCDeviceGradeRule)(pCDeviceGradeRule2)).MatchName), (num3), (((PCDeviceGradeRule)(pCDeviceGradeRule2)).Grade)));
					if (num4 < num5)
					{
						num = 3;
						break;
					}
					goto IL_01cc;
				}
				case 2:
					return (byte)(0) != 0;
				default:
					grade = -1;
					matchedName = string.Empty;
					text2 = PCDeviceProfileSelector.GetModelFamily((string)(deviceText), ((isCpu ? ((byte)1) : ((byte)0))) != 0);
					obj = (isCpu ? "CPU" : "GPU");
					num = 9;
					break;
				case 14:
					pCDeviceGradeRule2 = rules[num2];
					if (!(((PCDeviceGradeRule)(pCDeviceGradeRule2)).BaseFreqGhz <= 1913848805))
					{
						num = 5;
						break;
					}
					goto IL_01cc;
				case 7:
					Log.LogWarning((string)(ZString.Format((string)("近似匹配失败，{0}主频无效：{1}，型号：{2}，系列：{3}"), (string)(text), (deviceFreqMHz), (string)(deviceText), (string)(text2))));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num5 = num4;
					pCDeviceGradeRule = pCDeviceGradeRule2;
					goto IL_01cc;
				case 9:
					text = (string)obj;
					num = (string.IsNullOrEmpty(text2) ? 2 : 11);
					break;
				case 11:
					num = ((deviceFreqMHz <= 0) ? 7 : 0);
					break;
				case 10:
					if (num2 < rules.Count)
					{
						num = 14;
					}
					else
					{
						num = ((pCDeviceGradeRule != null) ? 13 : 12);
					}
					break;
				case 13:
					{
						grade = ((PCDeviceGradeRule)(pCDeviceGradeRule)).Grade;
						matchedName = ((PCDeviceGradeRule)(pCDeviceGradeRule)).MatchName;
						Log.LogInfo((string)(ZString.Format((string)("近似匹配 {0}：{1}，设备主频：{2}MHz，候选：{3}，采用：{4}，档位：{5}"), (string)(text), (string)(deviceText), (deviceFreqMHz), (string)(ZString.Join((string)("，"), (List<string>)(list))), (string)(((PCDeviceGradeRule)(pCDeviceGradeRule)).MatchName), (((PCDeviceGradeRule)(pCDeviceGradeRule)).Grade))));
						return (byte)(1) != 0;
					}
					IL_004f:
					num = 10;
					break;
					IL_01cc:
					num = 6;
					break;
				}
			}
		}

		private unsafe static bool TryMatchByFallback(string deviceText, int cpuThreads, DeviceProfileConfig config, out int grade, out string matchedName)
		{
			int num = 16;
			PCCpuHedtRule pCCpuHedtRule = default;
			string text2 = default;
			PCCpuGenerationRule pCCpuGenerationRule = default;
			string text = default;
			int num2 = default;
			int num3 = default;
			IReadOnlyList<PCCpuHedtRule> readOnlyList = default;
			string text4 = default;
			object obj = default;
			while (true)
			{
				string text3;
				switch (num)
				{
				case 15:
					grade = ((PCCpuHedtRule)(pCCpuHedtRule)).Grade;
					matchedName = ZString.Format((string)("HEDT:{0}≥{1}核"), (string)(((PCCpuHedtRule)(pCCpuHedtRule)).MatchKeyword), (((PCCpuHedtRule)(pCCpuHedtRule)).MinThreads));
					Log.LogInfo((string)(ZString.Format((string)("HEDT兜底匹配 {0}：{1}，逻辑核数：{2}，档位：{3}"), (string)(text2), (string)(matchedName), (cpuThreads), (grade))));
					return (byte)(1) != 0;
				case 8:
					pCCpuGenerationRule = PCDeviceProfileSelector.FindGenerationRule((IReadOnlyList<PCCpuGenerationRule>)(((DeviceProfileConfig)(config)).PCCpuGenerationRules), (string)(text), (num2));
					num = ((pCCpuGenerationRule == null) ? 6 : 13);
					break;
				case 18:
					num = ((!PCDeviceProfileSelector.TryParseCpuGenerationAndTier((string)(text2), out *(int*)((UIntPtr)(&num2)), out *(string*)((UIntPtr)(&text)))) ? 0 : 8);
					break;
				case 12:
					if (num3 < readOnlyList.Count)
					{
						num = 14;
					}
					else
					{
						num = ((text4 != null) ? 11 : 18);
					}
					break;
				case 1:
					if (text2.IndexOf(((PCCpuHedtRule)(pCCpuHedtRule)).MatchKeyword, (StringComparison)5) >= 0)
					{
						if (text4 == null)
						{
							num = 7;
							break;
						}
						goto IL_0208;
					}
					goto IL_0214;
				case 11:
					Log.LogWarning((string)(ZString.Format((string)("HEDT兜底缺核数，无法定档，型号：{0}，核数：{1}，关键字：{2}"), (string)(text2), (cpuThreads), (string)(text4))));
					return (byte)(0) != 0;
				case 6:
					Log.LogWarning((string)(ZString.Format((string)("代际兜底未配置，型号：{0}，层级：{1}，代际：{2}"), (string)(text2), (string)(text), (num2))));
					return (byte)(0) != 0;
				case 10:
					readOnlyList = ((DeviceProfileConfig)(config)).PCCpuHedtRules;
					text4 = null;
					num3 = 0;
					goto IL_0174;
				case 19:
					if (cpuThreads >= ((PCCpuHedtRule)(pCCpuHedtRule)).MinThreads)
					{
						goto IL_013c;
					}
					goto IL_0214;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 4:
					text3 = string.Empty;
					goto IL_0386;
				case 7:
					text4 = ((PCCpuHedtRule)(pCCpuHedtRule)).MatchKeyword;
					goto IL_0208;
				case 17:
					if (cpuThreads > 0)
					{
						num = 19;
						break;
					}
					goto IL_0214;
				default:
					grade = -1;
					matchedName = string.Empty;
					text3 = deviceText;
					if (text3 == null)
					{
						obj = text3;
						num = 4;
						break;
					}
					goto IL_0386;
				case 2:
					text2 = (string)obj;
					num = ((text2.Length != 0) ? 10 : 5);
					break;
				case 14:
					pCCpuHedtRule = readOnlyList[num3];
					if (((PCCpuHedtRule)(pCCpuHedtRule)).MatchKeyword.Length != 0)
					{
						num = 1;
						break;
					}
					goto IL_0214;
				case 3:
					num3 += 1;
					goto IL_0174;
				case 9:
					if (((PCCpuHedtRule)(pCCpuHedtRule)).MinThreads > 0)
					{
						num = 17;
						break;
					}
					goto IL_013c;
				case 13:
					{
						grade = ((PCCpuGenerationRule)(pCCpuGenerationRule)).Grade;
						matchedName = ZString.Format((string)("代际:{0} {1}"), (string)(text), (num2));
						Log.LogInfo((string)(ZString.Format((string)("代际兜底匹配 {0}：{1}，档位：{2}"), (string)(text2), (string)(matchedName), (grade))));
						return (byte)(1) != 0;
					}
					IL_0208:
					num = 9;
					break;
					IL_0214:
					num = 3;
					break;
					IL_0386:
					obj = text3;
					num = 2;
					break;
					IL_013c:
					num = 15;
					break;
					IL_0174:
					num = 12;
					break;
				}
			}
		}

		private static bool TryParseCpuGenerationAndTier(string cpu, out int generation, out string tier)
		{
			int num = 7;
			Match match4 = default;
			Match match2 = default;
			ref int reference = default;
			ref int reference2 = default;
			int num2 = default;
			Match match = default;
			int num7 = default;
			Match match3 = default;
			int num4 = default;
			while (true)
			{
				int num6;
				ref int reference3;
				int num3;
				int num5;
				switch (num)
				{
				case 3:
					tier = ZString.Concat((string)("Ultra "), (string)(((Capture)(((GroupCollection)(((Match)(match4)).Groups))[(ExprUtility.Xor((-2097817526), (-2097817525)))])).Value));
					generation = ExprUtility.Multiply((-1691519837), (0));
					return (byte)(1) != 0;
				default:
					generation = 0;
					tier = null;
					if (cpu.IndexOf("intel", (StringComparison)5) < ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 11;
						break;
					}
					goto IL_014c;
				case 11:
					if (!((Regex)(CpuIntelGenTier)).IsMatch((string)(cpu)))
					{
						num = 10;
						break;
					}
					goto IL_014c;
				case 5:
					num6 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_03ea;
				case 15:
					match2 = ((Regex)(CpuRyzenTier)).Match((string)(cpu));
					if (((Group)(match2)).Success)
					{
						num = 18;
						break;
					}
					goto IL_01e5;
				case 16:
					reference3 = ref reference;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0422;
				case 2:
					reference2 = num2;
					return (byte)(1) != 0;
				case 0:
					match4 = ((Regex)(CpuUltraGenTier)).Match((string)(cpu));
					num = (((Group)(match4)).Success ? 3 : 6);
					break;
				case 19:
					match = ((Regex)(CpuIntelGenTier)).Match((string)(cpu));
					num = ((!((Group)(match)).Success) ? 0 : 1);
					break;
				case 12:
					if (num7 != 0)
					{
						num = 15;
						break;
					}
					goto IL_01e5;
				case 8:
					num5 = 1;
					goto IL_03f8;
				case 17:
					reference3 = ref reference;
					num3 = PCDeviceProfileSelector.ParseGeneration((string)(((Capture)(match3)).Value));
					goto IL_0422;
				case 10:
					num6 = (((Regex)(CpuUltraGenTier)).IsMatch((string)(cpu)) ? 1 : 0);
					goto IL_03ea;
				case 6:
					return (byte)(0) != 0;
				case 9:
					num5 = (((Regex)(CpuRyzenTier)).IsMatch((string)(cpu)) ? 1 : 0);
					goto IL_03f8;
				case 13:
					num = ((num4 != 0) ? 19 : 4);
					break;
				case 4:
					num = ((cpu.IndexOf("amd", (StringComparison)5) < 0) ? 9 : 8);
					break;
				case 18:
					tier = ZString.Concat((string)("Ryzen "), (string)(((Capture)(((GroupCollection)(((Match)(match2)).Groups))[(1)])).Value));
					match3 = ((Regex)(CpuModelNumber)).Match((string)(cpu));
					if (!((Group)(match3)).Success)
					{
						reference = ref generation;
						num = 16;
					}
					else
					{
						reference = ref generation;
						num = 17;
					}
					break;
				case 1:
					tier = ZString.Concat((string)("i"), (string)(((Capture)(((GroupCollection)(((Match)(match)).Groups))[(ExprUtility.Xor((-2097817526), (-2097817525)))])).Value));
					generation = PCDeviceProfileSelector.ParseGeneration((string)(((Capture)(((GroupCollection)(((Match)(match)).Groups))[(2)])).Value));
					return generation > 0;
				case 14:
					{
						return (byte)(0) != 0;
					}
					IL_0422:
					num2 = num3;
					reference2 = ref reference3;
					num = 2;
					break;
					IL_01e5:
					num = 14;
					break;
					IL_03f8:
					num7 = num5;
					num = 12;
					break;
					IL_03ea:
					num4 = num6;
					num = 13;
					break;
					IL_014c:
					num = 5;
					break;
				}
			}
		}

		private static int ParseGeneration(string modelDigits)
		{
			int num = 0;
			int result = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return 0;
				case 2:
					return ExprUtility.Divide((result), (1000));
				}
				num = (int.TryParse(modelDigits, out result) ? 2 : 1);
			}
		}

		private static PCCpuGenerationRule FindGenerationRule(IReadOnlyList<PCCpuGenerationRule> rules, string tier, int generation)
		{
			int num2 = default;
			PCCpuGenerationRule result = default;
			PCCpuGenerationRule pCCpuGenerationRule = default;
						goto __obf_state_1205_default;
			__obf_state_1205_2:
				if (num2 < rules.Count)
				{
					goto __obf_state_1205_1;
				}
				return result;
			__obf_state_1205_0:
				num2 += 1;
				goto IL_004a;
			__obf_state_1205_4:
				if (((PCCpuGenerationRule)(pCCpuGenerationRule)).Generation == 0)
				{
					result = pCCpuGenerationRule;
				}
				goto IL_0026;
			__obf_state_1205_3:
				if (((PCCpuGenerationRule)(pCCpuGenerationRule)).Generation == generation)
				{
					return pCCpuGenerationRule;
				}
				goto __obf_state_1205_4;
			__obf_state_1205_default:
				result = null;
				num2 = 0;
				goto IL_004a;
			__obf_state_1205_1:
				{
					pCCpuGenerationRule = rules[num2];
					if (string.Equals(((PCCpuGenerationRule)(pCCpuGenerationRule)).Tier, tier, (StringComparison)5))
					{
						goto __obf_state_1205_3;
					}
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_1205_0;
			IL_004a:
				goto __obf_state_1205_2;


		}

		private static bool TryMatchBySimilarVram(string deviceText, IReadOnlyList<PCDeviceGradeRule> rules, int deviceMemoryMB, out int grade, out string matchedName)
		{
			int num = 5;
			string text = default;
			PCDeviceGradeRule pCDeviceGradeRule2 = default;
			int num5 = default;
			int num6 = default;
			PCDeviceGradeRule pCDeviceGradeRule = default;
			List<string> list = default;
			bool flag2 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					num2 = 0;
					goto IL_0358;
				case 10:
					return (byte)(0) != 0;
				default:
					grade = -1;
					matchedName = string.Empty;
					text = PCDeviceProfileSelector.GetModelFamily((string)(deviceText), (((byte)(0))) != 0);
					num = ((!string.IsNullOrEmpty(text)) ? 14 : 10);
					break;
				case 2:
					if (string.Equals(PCDeviceProfileSelector.GetModelFamily((string)(((PCDeviceGradeRule)(pCDeviceGradeRule2)).MatchName), (((byte)(0))) != 0), text, (StringComparison)5))
					{
						num = 8;
						break;
					}
					goto IL_02eb;
				case 6:
					num5 = num6;
					pCDeviceGradeRule = pCDeviceGradeRule2;
					goto IL_02eb;
				case 11:
					if (!string.IsNullOrEmpty(((PCDeviceGradeRule)(pCDeviceGradeRule2)).MatchName))
					{
						num = 2;
						break;
					}
					goto IL_02eb;
				case 8:
					num6 = Math.Abs(ExprUtility.Subtract((deviceMemoryMB), (((PCDeviceGradeRule)(pCDeviceGradeRule2)).VramMB)));
					list.Add(ZString.Format((string)("{0}/{1}MB/{2}档"), (string)(((PCDeviceGradeRule)(pCDeviceGradeRule2)).MatchName), (((PCDeviceGradeRule)(pCDeviceGradeRule2)).VramMB), (((PCDeviceGradeRule)(pCDeviceGradeRule2)).Grade)));
					flag2 = num6 < num5;
					num = ((num6 == num5 && pCDeviceGradeRule != null) ? 16 : 3);
					break;
				case 15:
					pCDeviceGradeRule = null;
					num5 = ExprUtility.Multiply((1818923289), (1456587991));
					list = new List<string>();
					num3 = 0;
					goto IL_02a5;
				case 13:
					Log.LogWarning((string)(ZString.Format((string)("近似匹配失败，GPU无同系列显存配置，型号：{0}，系列：{1}"), (string)(deviceText), (string)(text))));
					return (byte)(0) != 0;
				case 9:
					Log.LogWarning((string)(ZString.Format((string)("近似匹配失败，GPU显存无效：{0}，型号：{1}，系列：{2}"), (deviceMemoryMB), (string)(deviceText), (string)(text))));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					num3 += 1;
					goto IL_02a5;
				case 1:
				{
					bool flag = (byte)num4 != 0;
					if (flag2 | flag)
					{
						num = 6;
						break;
					}
					goto IL_02eb;
				}
				case 4:
					pCDeviceGradeRule2 = rules[num3];
					if (((PCDeviceGradeRule)(pCDeviceGradeRule2)).VramMB > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 11;
						break;
					}
					goto IL_02eb;
				case 0:
					if (num3 < rules.Count)
					{
						num = 4;
					}
					else
					{
						num = ((pCDeviceGradeRule == null) ? 13 : 7);
					}
					break;
				case 14:
					num = ((deviceMemoryMB <= 0) ? 9 : 15);
					break;
				case 16:
					num2 = ((((PCDeviceGradeRule)(pCDeviceGradeRule2)).MatchName.Length < ((PCDeviceGradeRule)(pCDeviceGradeRule)).MatchName.Length) ? 1 : 0);
					goto IL_0358;
				case 7:
					{
						grade = ((PCDeviceGradeRule)(pCDeviceGradeRule)).Grade;
						matchedName = ((PCDeviceGradeRule)(pCDeviceGradeRule)).MatchName;
						Log.LogInfo((string)(ZString.Format((string)("近似匹配 GPU：{0}，设备显存：{1}MB，候选：{2}，采用：{3}，档位：{4}"), (string)(deviceText), (deviceMemoryMB), (string)(ZString.Join((string)("，"), (List<string>)(list))), (string)(((PCDeviceGradeRule)(pCDeviceGradeRule)).MatchName), (((PCDeviceGradeRule)(pCDeviceGradeRule)).Grade))));
						return (byte)(1) != 0;
					}
					IL_02eb:
					num = 12;
					break;
					IL_0358:
					num4 = num2;
					num = 1;
					break;
					IL_02a5:
					num = 0;
					break;
				}
			}
		}

		private static string GetModelFamily(string name, bool isCpu)
		{
			int num = 2;
			Match match2 = default;
			Match match3 = default;
			Match match = default;
			Match match4 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					match2 = ((Regex)(CpuRyzenFamily)).Match((string)(name));
					if (!((Group)(match2)).Success)
					{
						return null;
					}
					num = 7;
					break;
				case 1:
					return ((Capture)(match3)).Value.ToLowerInvariant();
				case 5:
					match3 = ((Regex)(CpuIntelFamily)).Match((string)(name));
					num = (((Group)(match3)).Success ? 1 : 4);
					break;
				case 6:
					match = ((Regex)(GpuNumberFamily)).Match((string)(name));
					if (((Group)(match)).Success)
					{
						num = 3;
						break;
					}
					return null;
				case 8:
					return PCDeviceProfileSelector.NormalizeDeviceName((string)(((Capture)(match4)).Value));
				case 4:
					match4 = ((Regex)(CpuUltraFamily)).Match((string)(name));
					num = ((!((Group)(match4)).Success) ? 0 : 8);
					break;
				default:
					if (string.IsNullOrEmpty(name))
					{
						return null;
					}
					num = (isCpu ? 5 : 6);
					break;
				case 7:
					return PCDeviceProfileSelector.NormalizeDeviceName((string)(((Capture)(match2)).Value));
				case 3:
					return ZString.Concat((string)(((Capture)(((GroupCollection)(((Match)(match)).Groups))[(ExprUtility.Xor((-2097817526), (-2097817525)))])).Value.ToLowerInvariant()), (string)(" "), (string)(((Capture)(((GroupCollection)(((Match)(match)).Groups))[(2)])).Value));
				}
			}
		}

		private static int CombineGrade(int cpuGrade, int gpuGrade)
		{
			int num = 0;
			bool flag2 = default;
			int num4 = default;
			int num2 = default;
			while (true)
			{
				int num5;
				int num3;
				switch (num)
				{
				case 2:
					num5 = ((((cpuGrade > 5) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_016a;
				case 10:
					flag2 = (byte)num4 != 0;
					num = ((gpuGrade >= ExprUtility.Xor((-2097817526), (-2097817525))) ? 5 : 9);
					break;
				case 3:
					return Math.Min(gpuGrade, 2);
				case 8:
					if (Math.Abs(cpuGrade - gpuGrade) <= (1))
					{
						return gpuGrade;
					}
					num = 1;
					break;
				default:
					num = ((cpuGrade < (1)) ? 6 : 2);
					break;
				case 5:
					num3 = ((((gpuGrade > 5) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0176;
				case 6:
					num5 = 0;
					goto IL_016a;
				case 9:
					num3 = 0;
					goto IL_0176;
				case 4:
				{
					bool flag = (byte)num2 != 0;
					if (flag2 || flag)
					{
						if (flag2)
						{
							num = ((!flag) ? 7 : 8);
						}
						else
						{
							num = 3;
						}
						break;
					}
					return 2;
				}
				case 7:
					return Math.Min(cpuGrade, 2);
				case 1:
					{
						return Math.Min(cpuGrade, gpuGrade) + (1);
					}
					IL_0176:
					num2 = num3;
					num = 4;
					break;
					IL_016a:
					num4 = num5;
					num = 10;
					break;
				}
			}
		}
	}
}
