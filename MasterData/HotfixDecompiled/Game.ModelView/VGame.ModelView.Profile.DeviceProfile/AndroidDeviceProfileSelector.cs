namespace VGame.ModelView.Profile.DeviceProfile
{
	public class AndroidDeviceProfileSelector : IDeviceProfileSelector
	{
		private const ETCQualityGrade UnrecognizedDeviceGrade = ETCQualityGrade.Grade03;

		public string GPUFamily;

		private string GLVersion;

		private string DeviceModel;

		private string DeviceMake;

		private string OSVersion;

		public int MemorySizeInGB;

		private int CPUNumCores;

		public int CPUMaxFreq;

		private string CPU;

		private string VulkanAvailable;

		private string VulkanVersion;

		private string UsingHoudini;

		private readonly IDeviceProfileConfigProvider configProvider;

		private readonly Dictionary<string, List<AndroidCpuAliasRule>> CpuChipToModel;

		private ETCQualityGrade QualityGrade;

		private bool InBlackList;

		private int cachedMaxCpuFreqMHz;

		public AndroidDeviceProfileSelector()
			: this(DeviceProfileManager.ConfigProvider)
		{
		}

		public AndroidDeviceProfileSelector(IDeviceProfileConfigProvider configProvider)
		{
			int num = 1;
			IDeviceProfileConfigProvider deviceProfileConfigProvider = default;
			while (true)
			{
				switch (num)
				{
				default:
					CpuChipToModel = new Dictionary<string, List<AndroidCpuAliasRule>>();
					cachedMaxCpuFreqMHz = -1;
					base..ctor();
					deviceProfileConfigProvider = configProvider;
					if (deviceProfileConfigProvider == null)
					{
						deviceProfileConfigProvider = new EmptyDeviceProfileConfigProvider();
					}
					break;
				case 0:
					this.configProvider = deviceProfileConfigProvider;
					return;
				}
				num = 0;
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
			int num = 0;
			string text2 = default;
			int num4 = default;
			string text = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 6:
					OSVersion = SystemInfo.operatingSystem;
					text2 = "Android OS ";
					num4 = OSVersion.IndexOf(text2);
					if (num4 >= 0)
					{
						num = 8;
						break;
					}
					goto IL_0119;
				case 5:
					Log.Info((string)(ZString.Format((string)("AndroidVersion: {0}"), (string)(OSVersion))));
					num = ((ExprUtility.Rem((SystemInfo.systemMemorySize), (1024)) != 0) ? 2 : 3);
					break;
				case 8:
					OSVersion = OSVersion.Substring(num4 + text2.Length);
					goto IL_0119;
				case 4:
					DeviceMake = "";
					Log.Info((string)("DeviceMake: unknown"));
					goto IL_00d9;
				case 2:
					num3 = ExprUtility.Add((SystemInfo.systemMemorySize / (1024)), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_029a;
				case 1:
					DeviceMake = text.Substring(0, num4);
					Log.Info((string)(ZString.Format((string)("DeviceMake: {0}"), (string)(DeviceMake))));
					goto IL_00d9;
				default:
					GPUFamily = SystemInfo.graphicsDeviceName;
					Log.Info((string)(ZString.Format((string)("GPUFamily: {0}"), (string)(GPUFamily))));
					GLVersion = SystemInfo.graphicsDeviceVersion;
					Log.Info((string)(ZString.Format((string)("GLVersion: {0}"), (string)(GLVersion))));
					text = SystemInfo.deviceModel;
					num4 = text.IndexOf((char)32);
					DeviceModel = text.Substring(num4 + (1));
					Log.Info((string)(ZString.Format((string)("DeviceModel: {0}, orignla:{1}"), (string)(DeviceModel), (string)(text))));
					num = ((num4 > 0) ? 1 : 4);
					break;
				case 3:
					num3 = SystemInfo.systemMemorySize / (1024);
					goto IL_029a;
				case 7:
					{
						int memorySizeInGB = num2;
						MemorySizeInGB = memorySizeInGB;
						Log.Info((string)(ZString.Format((string)("MemorySizeInGB: {0}"), (MemorySizeInGB))));
						CPUNumCores = SystemInfo.processorCount;
						Log.Info((string)(ZString.Format((string)("CPUNumCores: {0}"), (CPUNumCores))));
						CPUMaxFreq = SystemInfo.processorFrequency;
						Log.Info((string)(ZString.Format((string)("CPUMaxFreq: {0}"), (CPUMaxFreq))));
						CPU = SystemInfo.processorType;
						Log.Info((string)(ZString.Format((string)("CPU: {0}"), (string)(CPU))));
						VulkanAvailable = "";
						VulkanVersion = "";
						UsingHoudini = "";
						return;
					}
					IL_0119:
					num = 5;
					break;
					IL_029a:
					num2 = num3;
					num = 7;
					break;
					IL_00d9:
					num = 6;
					break;
				}
			}
		}

		public void InitByConfig()
		{
			int num = 2;
			DeviceProfileConfig deviceProfileConfig2 = default;
			string key = default;
			AndroidCpuAliasRule current = default;
			List<AndroidCpuAliasRule> value = default;
			string text = default;
			while (true)
			{
				DeviceProfileConfig deviceProfileConfig3;
				switch (num)
				{
				default:
					deviceProfileConfig3 = ((IDeviceProfileConfigProvider)(configProvider)).GetConfig();
					if (deviceProfileConfig3 == null)
					{
						deviceProfileConfig2 = deviceProfileConfig3;
						num = 0;
						break;
					}
					goto IL_0054;
				case 0:
					deviceProfileConfig3 = DeviceProfileConfig.Empty;
					goto IL_0054;
				case 1:
					{
						DeviceProfileConfig deviceProfileConfig = deviceProfileConfig2;
						CpuChipToModel.Clear();
						using (IEnumerator<AndroidCpuAliasRule> enumerator = ((DeviceProfileConfig)(deviceProfileConfig)).AndroidCpuAliases.GetEnumerator())
						{
							while (true)
							{
								IL_00b4:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 3:
										key = ((AndroidCpuAliasRule)(current)).ChipName.ToLowerInvariant();
										if (!CpuChipToModel.TryGetValue(key, out value))
										{
											num = 5;
											continue;
										}
										goto IL_0115;
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0087;
										}
										num = 0;
										continue;
									case 4:
										if (!string.IsNullOrEmpty(((AndroidCpuAliasRule)(current)).CpuName))
										{
											num = 3;
											continue;
										}
										break;
									case 2:
										value.Add(current);
										break;
									case 5:
										value = new List<AndroidCpuAliasRule>();
										CpuChipToModel[key] = value;
										goto IL_0115;
									default:
										{
											current = enumerator.Current;
											if (!string.IsNullOrEmpty(((AndroidCpuAliasRule)(current)).ChipName))
											{
												num = 4;
												continue;
											}
											break;
										}
										IL_0115:
										num = 2;
										continue;
									}
									goto IL_00b4;
									continue;
									end_IL_0087:
									break;
								}
								break;
							}
						}
						num = 6;
						while (true)
						{
							switch (num)
							{
							default:
								InBlackList = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								text = ((AndroidDeviceProfileSelector)(this)).GetCpuModel();
								num = (string.IsNullOrEmpty(text) ? 5 : 0);
								break;
							case 0:
								QualityGrade = ((AndroidDeviceProfileSelector)(this)).GetGradeByCpuModel((string)(text), (DeviceProfileConfig)(deviceProfileConfig));
								if (QualityGrade == ETCQualityGrade.Null)
								{
									num = 2;
									break;
								}
								return;
							case 3:
								Log.Warning((string)("模拟器，请无视！"));
								goto IL_0224;
							case 5:
								num = ((!DeviceProfileManager.IsEmulator()) ? 1 : 3);
								break;
							case 4:
								((AndroidDeviceProfileSelector)(this)).InitByConfigOld((DeviceProfileConfig)(deviceProfileConfig));
								return;
							case 2:
								QualityGrade = (ETCQualityGrade)(1);
								return;
							case 1:
								{
									Log.Error((string)("cpuModel is null"));
									goto IL_0224;
								}
								IL_0224:
								num = 4;
								break;
							}
						}
					}
					IL_0054:
					deviceProfileConfig2 = deviceProfileConfig3;
					num = 1;
					break;
				}
			}
		}

		public void TestGrade()
		{
			int num = 7;
			string text = default;
			int num2 = default;
			ETCQualityGrade eTCQualityGrade = default;
			DeviceProfileConfig deviceProfileConfig = default;
			DeviceProfileConfig deviceProfileConfig3 = default;
			string[] array2 = default;
			string[] array = default;
			int num3 = default;
			while (true)
			{
				DeviceProfileConfig deviceProfileConfig2;
				switch (num)
				{
				case 8:
					UnityEngine.Debug.LogError((ZString.Format((string)("档位识别失败,{0} 应该是{1}档，识别{2}档"), (string)(text), (num2), ((int)eTCQualityGrade))));
					goto IL_00c0;
				case 3:
					deviceProfileConfig = deviceProfileConfig3;
					array2 = File.ReadAllLines("Assets/Editor/testdevices.csv");
					num2 = 0;
					goto IL_0045;
				default:
					UnityEngine.Debug.LogError(("TestGrade"));
					deviceProfileConfig2 = ((IDeviceProfileConfigProvider)(configProvider)).GetConfig();
					if (deviceProfileConfig2 == null)
					{
						deviceProfileConfig3 = deviceProfileConfig2;
						num = 6;
						continue;
					}
					break;
				case 10:
					text = array[num3];
					if (!string.IsNullOrEmpty(text))
					{
						num = 2;
						continue;
					}
					goto IL_00c0;
				case 4:
					if (num2 >= array2.Length)
					{
						return;
					}
					num = 0;
					continue;
				case 1:
					num = ((num3 >= array.Length) ? 9 : 10);
					continue;
				case 0:
					array = array2[num2].Split((char)(44), (StringSplitOptions)(0));
					num3 = 0;
					goto IL_003c;
				case 6:
					deviceProfileConfig2 = DeviceProfileConfig.Empty;
					break;
				case 5:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_003c;
				case 2:
					eTCQualityGrade = ((AndroidDeviceProfileSelector)(this)).GetGradeByCpuModel((string)(text), (DeviceProfileConfig)(deviceProfileConfig));
					if (eTCQualityGrade != (ETCQualityGrade)num2)
					{
						num = 8;
						continue;
					}
					goto IL_00c0;
				case 9:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0045;
					}
					IL_003c:
					num = 1;
					continue;
					IL_00c0:
					num = 5;
					continue;
					IL_0045:
					num = 4;
					continue;
				}
				deviceProfileConfig3 = deviceProfileConfig2;
				num = 3;
			}
		}

		private ETCQualityGrade GetGradeByCpuModel(string cpuModel, DeviceProfileConfig config)
		{
			int num = 1;
			int result = default;
			AndroidCpuGradeRule current = default;
			bool flag2 = default;
			Match match = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(cpuModel))
					{
						return (ETCQualityGrade)3;
					}
					break;
				case 0:
				{
					using (IEnumerator<AndroidCpuGradeRule> enumerator = ((DeviceProfileConfig)(config)).AndroidCpuGrades.GetEnumerator())
					{
						while (true)
						{
							IL_0152:
							num = 4;
							while (true)
							{
								bool flag;
								switch (num)
								{
								case 11:
									flag = ((result < ((AndroidCpuGradeRule)(current)).CpuRegexValue) ? 1 : 0) == 0;
									goto IL_02c3;
								case 6:
									flag2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									if (((GroupCollection)(((Match)(match)).Groups)).Count > (1))
									{
										num = 8;
										continue;
									}
									goto IL_02bb;
								case 1:
									Log.LogInfo((string)(ZString.Format((string)("设备档位：{0}"), (((AndroidCpuGradeRule)(current)).Grade))));
									if (((AndroidCpuGradeRule)(current)).Grade == 0)
									{
										num = 10;
										continue;
									}
									goto IL_0146;
								case 8:
									if (int.TryParse(((Capture)(((GroupCollection)(((Match)(match)).Groups))[(1)])).Value, out result))
									{
										num = 3;
										continue;
									}
									goto IL_02bb;
								case 4:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0057;
									}
									num = 2;
									continue;
								case 5:
									flag2 = (byte)num2 != 0;
									goto IL_02bb;
								case 0:
									return (ETCQualityGrade)((AndroidCpuGradeRule)(current)).Grade;
								default:
									current = enumerator.Current;
									if (!string.IsNullOrEmpty(((AndroidCpuGradeRule)(current)).CpuNameRegex))
									{
										num = 9;
										continue;
									}
									break;
								case 7:
									flag = ((result > ((AndroidCpuGradeRule)(current)).CpuRegexValue) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
									goto IL_02c3;
								case 3:
									num = ((((AndroidCpuGradeRule)(current)).Grade != 0) ? 11 : 7);
									continue;
								case 10:
									Log.Error((string)(ZString.Format((string)("检测到0档机，cpuModel：{0}"), (string)(cpuModel))));
									goto IL_0146;
								case 9:
									{
										match = Regex.Match((string)(cpuModel), (string)(((AndroidCpuGradeRule)(current)).CpuNameRegex), (RegexOptions)(1));
										if (((Group)(match)).Success)
										{
											num = 6;
											continue;
										}
										break;
									}
									IL_02c3:
									num2 = (flag ? 1 : 0);
									num = 5;
									continue;
									IL_0146:
									num = 0;
									continue;
									IL_02bb:
									if (flag2)
									{
										num = 1;
										continue;
									}
									break;
								}
								goto IL_0152;
								continue;
								end_IL_0057:
								break;
							}
							break;
						}
					}
					switch (0)
					{
					default:
						Log.LogWarning((string)(ZString.Format((string)("设备未识别，cpuModel{0}"), (string)(cpuModel))));
						return (ETCQualityGrade)3;
					}
				}
				}
				num = 0;
			}
		}

		private void InitByConfigOld(DeviceProfileConfig config)
		{
			int num = 2;
			object obj = default;
			int num3 = default;
			DeviceProfileSpecialRule current = default;
			int num4 = default;
			object value = default;
			object obj3 = default;
			int num7 = default;
			int num9 = default;
			int num10 = default;
			DeviceProfileGradeRule current2 = default;
			object obj4 = default;
			string current3 = default;
			while (true)
			{
				string text4;
				switch (num)
				{
				case 0:
					text4 = string.Empty;
					goto IL_0056;
				default:
					QualityGrade = (ETCQualityGrade)(1);
					text4 = GPUFamily;
					if (text4 == null)
					{
						obj = text4;
						num = 0;
						break;
					}
					goto IL_0056;
				case 1:
					{
						string text = ((string)obj).Replace(" ", string.Empty);
						using (IEnumerator<DeviceProfileSpecialRule> enumerator = ((DeviceProfileConfig)(config)).SpecialDevices.GetEnumerator())
						{
							while (true)
							{
								IL_015a:
								num = 4;
								while (true)
								{
									int num6;
									object obj2;
									string text2;
									int num11;
									int num12;
									int num5;
									switch (num)
									{
									case 10:
									{
										int num2 = num3;
										if (((DeviceProfileSpecialRule)(current)).MatchType == (DeviceProfileMatchType)2)
										{
											num4 = num2;
											num = 5;
										}
										else
										{
											num4 = num2;
											num = 2;
										}
										continue;
									}
									case 5:
										num6 = num4;
										obj2 = text;
										text2 = ((DeviceProfileSpecialRule)(current)).MatchValue;
										if (text2 == null)
										{
											value = text2;
											obj3 = obj2;
											num7 = num6;
											num = 6;
											continue;
										}
										goto IL_0259;
									case 0:
										num = ((((DeviceProfileSpecialRule)(current)).MatchType != (DeviceProfileMatchType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 11);
										continue;
									default:
										current = enumerator.Current;
										if (((DeviceProfileSpecialRule)(current)).Platform == (DeviceProfilePlatform)2)
										{
											num = 0;
											continue;
										}
										break;
									case 9:
										QualityGrade = (ETCQualityGrade)((DeviceProfileSpecialRule)(current)).Grade;
										InBlackList = QualityGrade == (ETCQualityGrade)(0);
										return;
									case 8:
										num11 = num7;
										num12 = (((string)obj3).Contains((string)value) ? 1 : 0);
										goto IL_0279;
									case 11:
										num5 = ((DeviceModel == ((DeviceProfileSpecialRule)(current)).MatchValue) ? 1 : 0);
										goto IL_022b;
									case 2:
										num11 = num4;
										num12 = 0;
										goto IL_0279;
									case 7:
									{
										int num8 = num9;
										bool flag = (byte)num10 != 0;
										if (((uint)num8 | (flag ? 1u : 0u)) != 0)
										{
											num = 9;
											continue;
										}
										break;
									}
									case 6:
										num6 = num7;
										obj2 = obj3;
										text2 = string.Empty;
										goto IL_0259;
									case 3:
										num5 = 0;
										goto IL_022b;
									case 4:
										{
											if (!enumerator.MoveNext())
											{
												goto end_IL_0091;
											}
											num = 1;
											continue;
										}
										IL_0259:
										value = text2;
										obj3 = obj2;
										num7 = num6;
										num = 8;
										continue;
										IL_022b:
										num3 = num5;
										num = 10;
										continue;
										IL_0279:
										num10 = num12;
										num9 = num11;
										num = 7;
										continue;
									}
									goto IL_015a;
									continue;
									end_IL_0091:
									break;
								}
								break;
							}
						}
						switch (0)
						{
						default:
						{
							int num13 = -1;
							int num14 = -1;
							int num15 = -1;
							using (IEnumerator<DeviceProfileGradeRule> enumerator2 = ((DeviceProfileConfig)(config)).DeviceProfiles.GetEnumerator())
							{
								while (true)
								{
									switch (0)
									{
									default:
										if (!enumerator2.MoveNext())
										{
											break;
										}
										num = 2;
										while (true)
										{
											switch (num)
											{
											case 6:
												num14 = ((DeviceProfileGradeRule)(current2)).Grade;
												goto IL_0347;
											case 5:
												if (num14 == -1)
												{
													num = 1;
													continue;
												}
												goto IL_0347;
											case 1:
												if (MemorySizeInGB >= ((DeviceProfileGradeRule)(current2)).MemoryInGB)
												{
													num = 6;
													continue;
												}
												goto IL_0347;
											case 0:
												if (CPUMaxFreq >= ((DeviceProfileGradeRule)(current2)).CpuFrequency)
												{
													num = 7;
													continue;
												}
												goto IL_0397;
											case 3:
												if (num15 == -1)
												{
													num = 8;
													continue;
												}
												break;
											default:
												current2 = enumerator2.Current;
												if (((DeviceProfileGradeRule)(current2)).Platform == (DeviceProfilePlatform)2)
												{
													num = 4;
													continue;
												}
												break;
											case 4:
												if (num13 == -1)
												{
													num = 0;
													continue;
												}
												goto IL_0397;
											case 7:
												num13 = ((DeviceProfileGradeRule)(current2)).Grade;
												goto IL_0397;
											case 8:
												{
													using (IEnumerator<string> enumerator3 = ((DeviceProfileGradeRule)(current2)).GpuNameRegexes.GetEnumerator())
													{
														while (true)
														{
															IL_04d0:
															num = 2;
															while (true)
															{
																string text3;
																switch (num)
																{
																case 4:
																	num15 = ((DeviceProfileGradeRule)(current2)).Grade;
																	goto end_IL_0434;
																case 5:
																	text3 = GPUFamily;
																	if (text3 == null)
																	{
																		obj4 = text3;
																		num = 1;
																		continue;
																	}
																	goto IL_04ea;
																case 2:
																	if (!enumerator3.MoveNext())
																	{
																		goto end_IL_0434;
																	}
																	num = 3;
																	continue;
																case 0:
																	if (Regex.IsMatch((string)(obj4), (string)(current3)))
																	{
																		num = 4;
																		continue;
																	}
																	break;
																case 1:
																	text3 = string.Empty;
																	goto IL_04ea;
																default:
																	{
																		current3 = enumerator3.Current;
																		if (!string.IsNullOrEmpty(current3))
																		{
																			num = 5;
																			continue;
																		}
																		break;
																	}
																	IL_04ea:
																	obj4 = text3;
																	num = 0;
																	continue;
																}
																goto IL_04d0;
																continue;
																end_IL_0434:
																break;
															}
															break;
														}
													}
													break;
												}
												IL_0347:
												num = 3;
												continue;
												IL_0397:
												num = 5;
												continue;
											}
											break;
										}
										continue;
									}
									break;
								}
							}
							num = 4;
							while (true)
							{
								switch (num)
								{
								case 1:
									QualityGrade = (ETCQualityGrade)Math.Min(num15, Math.Min(num13, num14));
									return;
								case 3:
									if (num14 != -1)
									{
										num = 2;
										break;
									}
									goto IL_05a8;
								case 0:
									Log.Warning((string)(ZString.Format((string)("设备未识别，DeviceMode{0}, CPUMaxFreq:{1}, MemorySizeInGB:{2}, GPUFamily:{3}"), (string)(DeviceModel), (CPUMaxFreq), (MemorySizeInGB), (string)(GPUFamily))));
									QualityGrade = (ETCQualityGrade)3;
									return;
								case 2:
									if (num15 != -1)
									{
										num = 1;
										break;
									}
									goto IL_05a8;
								default:
									{
										if (num13 != -1)
										{
											num = 3;
											break;
										}
										goto IL_05a8;
									}
									IL_05a8:
									num = 0;
									break;
								}
							}
						}
						}
					}
					IL_0056:
					obj = text4;
					num = 1;
					break;
				}
			}
		}

		public void InitData()
		{
			((AndroidDeviceProfileSelector)(this)).InitDeviceInfo();
			((AndroidDeviceProfileSelector)(this)).InitByConfig();
		}

		public ETCQualityGrade GetDeviceGrade()
		{
			return QualityGrade;
		}

		public bool IsInBlackList()
		{
			return InBlackList;
		}

		private string GetCpuModel()
		{
			int num = 2;
			int num2 = default;
			string text = default;
			string text3 = default;
			StringBuilder stringBuilder = default;
			string text4 = default;
			string text2 = default;
			string[] array2 = default;
			AndroidJavaClass androidJavaClass = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					num2 += 1;
					goto IL_01f2;
				case 4:
					text = text3;
					stringBuilder.AppendLine(ZString.Format((string)("CPU型号 {0}"), (string)(text4)));
					goto IL_01fe;
				case 1:
					if (string.IsNullOrEmpty(text))
					{
						num = 9;
						break;
					}
					goto IL_01d9;
				case 9:
					if (text2 != "")
					{
						num = 0;
						break;
					}
					goto IL_01d9;
				case 3:
					if (text == "")
					{
						num = 7;
						break;
					}
					goto IL_01fe;
				case 11:
				{
					text4 = array2[num2];
					AndroidJavaClass androidJavaClass2 = androidJavaClass;
					object[] array3 = new object[2];
					array3[0] = text4;
					array3[1] = "unknown";
					text3 = ((AndroidJavaObject)(androidJavaClass2)).CallStatic<string>((string)("get"), (array3));
					if (text3 != "unknown")
					{
						num = 5;
						break;
					}
					goto IL_01fe;
				}
				case 0:
					stringBuilder.AppendLine(ZString.Format((string)("CPU芯片转型号 {0}"), (string)(text2)));
					text = text2;
					goto IL_01d9;
				case 5:
				{
					stringBuilder.AppendLine(ZString.Format((string)("系统属性 {0}: {1}"), (string)(text4), (string)(text3)));
					string text5 = ((AndroidDeviceProfileSelector)(this)).MatchCpuNameByChip((string)(text3.ToLower()), (StringBuilder)(stringBuilder));
					if (!string.IsNullOrEmpty(text5))
					{
						text2 = text5;
					}
					num = 3;
					break;
				}
				case 7:
					if (((IEnumerable<char>)(text3)).Any((Func<char, bool>)(new Func<char, bool>(char.IsDigit))))
					{
						num = 4;
						break;
					}
					goto IL_01fe;
				case 8:
					num = ((num2 >= array2.Length) ? 1 : 11);
					break;
				default:
				{
					androidJavaClass = new AndroidJavaClass("android.os.SystemProperties");
					string[] array = new string[3];
					array[0] = "ro.soc.model";
					array[1] = "ro.board.platform";
					array[2] = "ro.hardware";
					text = "";
					text2 = "";
					stringBuilder = new StringBuilder();
					array2 = array;
					num2 = 0;
					goto IL_01f2;
				}
				case 6:
					{
						UnityEngine.Debug.Log((stringBuilder.ToString()));
						return text;
					}
					IL_01d9:
					num = 6;
					break;
					IL_01f2:
					num = 8;
					break;
					IL_01fe:
					num = 10;
					break;
				}
			}
		}

		private int GetMaxCpuFreqMHz()
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			long result = default;
			string path = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (cachedMaxCpuFreqMHz < 0)
					{
						num = 0;
						break;
					}
					goto IL_0184;
				case 0:
					{
						num2 = 0;
						num3 = Math.Max(SystemInfo.processorCount, ExprUtility.Xor((-2097817526), (-2097817525)));
						num4 = 0;
						goto IL_018d;
					}
					IL_018d:
					num = 0;
					goto IL_0167;
					IL_0184:
					num = 3;
					goto IL_0167;
					IL_0167:
					while (true)
					{
						switch (num)
						{
						case 0:
							break;
						default:
							goto end_IL_0167;
						case 2:
							goto IL_01c7;
						case 1:
							goto IL_01f0;
						case 3:
							return Math.Max(cachedMaxCpuFreqMHz, CPUMaxFreq);
						}
						if (num4 < num3)
						{
							num = 1;
							continue;
						}
						goto IL_01fd;
						IL_01f0:
						if (num4 < 32)
						{
							try
							{
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (result > 0)
										{
											num = 1;
											continue;
										}
										break;
									case 3:
										if (long.TryParse(File.ReadAllText(path).Trim(), out result))
										{
											num = 0;
											continue;
										}
										break;
									default:
										path = ZString.Format((string)("/sys/devices/system/cpu/cpu{0}/cpufreq/cpuinfo_max_freq"), (num4));
										if (!File.Exists(path))
										{
											break;
										}
										num = 3;
										continue;
									case 1:
										num2 = Math.Max(num2, (int)ExprUtility.Divide((result), (1000)));
										break;
									}
									break;
								}
							}
							catch (Exception)
							{
								switch (0)
								{
								case 0:
									break;
								}
							}
							num = 4;
							continue;
						}
						goto IL_01fd;
						IL_01fd:
						num = 2;
						continue;
						end_IL_0167:
						break;
					}
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_018d;
					IL_01c7:
					cachedMaxCpuFreqMHz = num2;
					Log.Info((string)(ZString.Format((string)("各核最大频率 {0}MHz, SystemInfo.processorFrequency {1}MHz"), (num2), (CPUMaxFreq))));
					goto IL_0184;
				}
			}
		}

		private string MatchCpuNameByChip(string chipKey, StringBuilder sb)
		{
			List<AndroidCpuAliasRule> value = default;
			float num4 = default;
			AndroidCpuAliasRule current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (CpuChipToModel.TryGetValue(chipKey, out value))
					{
						num = 0;
						break;
					}
					goto IL_001c;
				case 0:
					if (value.Count != 0)
					{
						num = 2;
						break;
					}
					goto IL_001c;
				case 2:
					{
						float num2 = (float)((AndroidDeviceProfileSelector)(this)).GetMaxCpuFreqMHz() / 474423589;
						AndroidCpuAliasRule androidCpuAliasRule = null;
						AndroidCpuAliasRule androidCpuAliasRule2 = null;
						float num3 = 198212703;
						List<AndroidCpuAliasRule>.Enumerator enumerator = value.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00ad:
								num = 4;
								while (true)
								{
									switch (num)
									{
									case 3:
										num3 = num4;
										androidCpuAliasRule2 = current;
										break;
									default:
										current = enumerator.Current;
										num4 = Math.Abs(((AndroidCpuAliasRule)(current)).MaxCpuFreq - num2);
										num = ((num4 < 269102542) ? 2 : 0);
										continue;
									case 4:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0087;
									case 0:
										if (num4 < num3)
										{
											num = 3;
											continue;
										}
										break;
									case 2:
										androidCpuAliasRule = current;
										goto end_IL_0087;
									}
									goto IL_00ad;
									continue;
									end_IL_0087:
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
						if (androidCpuAliasRule != null)
						{
							num = 3;
						}
						else
						{
							if (androidCpuAliasRule2 == null)
							{
								return null;
							}
							num = 1;
						}
												goto __obf_state_1203_1;
						__obf_state_1203_default:
							return ((AndroidCpuAliasRule)(androidCpuAliasRule)).CpuName;
						__obf_state_1203_0:
							return ((AndroidCpuAliasRule)(androidCpuAliasRule2)).CpuName;
						__obf_state_1203_1:
							Log.Warning((string)(ZString.Format((string)("未找到 ChipName={0} 且频率={1:F2}GHz 的精确匹配，改用同芯片下最接近频率={2:F2}GHz 的 CPUName={3}"), (string)(chipKey), (num2), (((AndroidCpuAliasRule)(androidCpuAliasRule2)).MaxCpuFreq), (string)(((AndroidCpuAliasRule)(androidCpuAliasRule2)).CpuName))));
							if (sb != null)
							{
								goto __obf_state_1203_2;
							}
							goto IL_01a6;
						__obf_state_1203_2:
							{
								sb.AppendLine(ZString.Format((string)("CPU频率就近匹配 {0}"), (string)(((AndroidCpuAliasRule)(androidCpuAliasRule2)).CpuName)));
								goto IL_01a6;
							}
						IL_01a6:
							goto __obf_state_1203_0;


					}
					IL_001c:
					return null;
				}
			}
		}
	}
}
