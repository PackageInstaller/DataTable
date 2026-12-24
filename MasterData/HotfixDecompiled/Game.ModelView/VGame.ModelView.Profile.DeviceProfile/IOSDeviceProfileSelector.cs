namespace VGame.ModelView.Profile.DeviceProfile
{
	public class IOSDeviceProfileSelector : IDeviceProfileSelector
	{
		public delegate string GetIOSDeviceIDFunction();

		private const ETCQualityGrade UnrecognizedDeviceGrade = ETCQualityGrade.Grade03;

		private string GPUFamily;

		private string GLVersion;

		public string DeviceModel;

		private string DeviceMake;

		private string OSVersion;

		private int MemorySizeInGB;

		private int CPUNumCores;

		private int CPUMaxFreq;

		private readonly IDeviceProfileConfigProvider configProvider;

		private ETCQualityGrade QualityGrade;

		private bool InBlackList;

		public static GetIOSDeviceIDFunction GetIOSDeviceIDString;

		public IOSDeviceProfileSelector()
			: this(DeviceProfileManager.ConfigProvider)
		{
		}

		public IOSDeviceProfileSelector(IDeviceProfileConfigProvider configProvider)
		{
			int num = 1;
			IDeviceProfileConfigProvider deviceProfileConfigProvider = default;
			while (true)
			{
				switch (num)
				{
				default:
					QualityGrade = (ETCQualityGrade)(1);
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
			int num = 1;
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
					num = ((ExprUtility.Rem((SystemInfo.systemMemorySize), (1024)) != 0) ? 2 : 3);
					break;
				case 3:
					num3 = SystemInfo.systemMemorySize / ExprUtility.Xor((-188772189), (-188771165));
					goto IL_0193;
				case 2:
					num3 = SystemInfo.systemMemorySize / (1024) + ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0193;
				case 0:
					{
						int memorySizeInGB = num2;
						MemorySizeInGB = memorySizeInGB;
						Log.Info((string)(ZString.Format((string)("MemorySizeInGB: {0}"), (MemorySizeInGB))));
						CPUNumCores = SystemInfo.processorCount;
						Log.Info((string)(ZString.Format((string)("CPUNumCores: {0}"), (CPUNumCores))));
						CPUMaxFreq = SystemInfo.processorFrequency;
						Log.Info((string)(ZString.Format((string)("CPUMaxFreq: {0}"), (CPUMaxFreq))));
						return;
					}
					IL_0193:
					num2 = num3;
					num = 0;
					break;
				}
			}
		}

		private string GetDeviceIDString()
		{
			return DeviceModel;
		}

		public void InitByConfig()
		{
			int num = 2;
			DeviceProfileConfig deviceProfileConfig3 = default;
			DeviceProfileConfig deviceProfileConfig = default;
			string text = default;
			object obj3 = default;
			object obj2 = default;
			DeviceProfileSpecialRule current = default;
			DeviceProfileGradeRule current2 = default;
			IOSDeviceIdRule iOSDeviceIdRule = default;
			object obj6 = default;
			object obj5 = default;
			while (true)
			{
				DeviceProfileConfig deviceProfileConfig2;
				switch (num)
				{
				default:
					deviceProfileConfig2 = ((IDeviceProfileConfigProvider)(configProvider)).GetConfig();
					if (deviceProfileConfig2 == null)
					{
						deviceProfileConfig3 = deviceProfileConfig2;
						num = 1;
						break;
					}
					goto IL_0093;
				case 0:
					deviceProfileConfig = deviceProfileConfig3;
					text = ((IOSDeviceProfileSelector)(this)).GetDeviceIDString();
					Log.Info((string)(ZString.Format((string)("deviceIDString: {0}"), (string)(text))));
					if (text == null)
					{
						return;
					}
					num = 3;
					break;
				case 1:
					deviceProfileConfig2 = DeviceProfileConfig.Empty;
					goto IL_0093;
				case 3:
					{
						InBlackList = (byte)(0) != 0;
						QualityGrade = (ETCQualityGrade)(1);
						using (IEnumerator<DeviceProfileSpecialRule> enumerator = ((DeviceProfileConfig)(deviceProfileConfig)).SpecialDevices.GetEnumerator())
						{
							while (true)
							{
								IL_01b0:
								num = 5;
								while (true)
								{
									object obj;
									string text2;
									switch (num)
									{
									case 3:
										if ((string)obj3 == ((string)obj2).Trim())
										{
											num = 1;
											continue;
										}
										break;
									case 1:
										QualityGrade = (ETCQualityGrade)((DeviceProfileSpecialRule)(current)).Grade;
										InBlackList = QualityGrade == (ETCQualityGrade)ExprUtility.Multiply((-1691519837), (0));
										return;
									default:
										current = enumerator.Current;
										if (((DeviceProfileSpecialRule)(current)).Platform == (DeviceProfilePlatform)3)
										{
											num = 0;
											continue;
										}
										break;
									case 6:
										obj = obj3;
										text2 = string.Empty;
										goto IL_020b;
									case 0:
										if (((DeviceProfileSpecialRule)(current)).MatchType == (DeviceProfileMatchType)ExprUtility.Xor((-2097817526), (-2097817525)))
										{
											num = 2;
											continue;
										}
										break;
									case 5:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00e0;
										}
										num = 4;
										continue;
									case 2:
										{
											obj = text;
											text2 = ((DeviceProfileSpecialRule)(current)).MatchValue;
											if (text2 == null)
											{
												obj2 = text2;
												obj3 = obj;
												num = 6;
												continue;
											}
											goto IL_020b;
										}
										IL_020b:
										obj2 = text2;
										obj3 = obj;
										num = 3;
										continue;
									}
									goto IL_01b0;
									continue;
									end_IL_00e0:
									break;
								}
								break;
							}
						}
						switch (0)
						{
						}
						QualityGrade = (ETCQualityGrade)ExprUtility.Multiply((-1691519837), (0));
						using (IEnumerator<DeviceProfileGradeRule> enumerator2 = ((DeviceProfileConfig)(deviceProfileConfig)).DeviceProfiles.GetEnumerator())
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
									num = 0;
									while (true)
									{
										switch (num)
										{
										default:
											current2 = enumerator2.Current;
											if (((DeviceProfileGradeRule)(current2)).Platform == (DeviceProfilePlatform)3)
											{
												goto IL_02b8;
											}
											break;
										case 1:
										{
											using (IEnumerator<string> enumerator3 = ((DeviceProfileGradeRule)(current2)).CpuNames.GetEnumerator())
											{
												while (true)
												{
													switch (0)
													{
													default:
														if (!enumerator3.MoveNext())
														{
															break;
														}
														num = 0;
														while (true)
														{
															switch (num)
															{
															default:
															{
																string cpuName = enumerator3.Current;
																iOSDeviceIdRule = ((IEnumerable<IOSDeviceIdRule>)(((DeviceProfileConfig)(deviceProfileConfig)).IOSDeviceIds)).FirstOrDefault((Func<IOSDeviceIdRule, bool>)((Func<IOSDeviceIdRule, bool>)((IOSDeviceIdRule item) => ((IOSDeviceIdRule)(item)).CpuId == cpuName)));
																if (iOSDeviceIdRule != null)
																{
																	goto IL_0343;
																}
																break;
															}
															case 1:
															{
																using (IEnumerator<string> enumerator4 = ((IOSDeviceIdRule)(iOSDeviceIdRule)).DeviceIds.GetEnumerator())
																{
																	while (true)
																	{
																		IL_03f1:
																		num = 1;
																		while (true)
																		{
																			object obj4;
																			string text3;
																			switch (num)
																			{
																			case 1:
																				if (!enumerator4.MoveNext())
																				{
																					goto end_IL_036b;
																				}
																				num = 4;
																				continue;
																			case 0:
																				QualityGrade = (ETCQualityGrade)((DeviceProfileGradeRule)(current2)).Grade;
																				InBlackList = (byte)(0) != 0;
																				return;
																			case 2:
																				goto IL_03c7;
																			default:
																			{
																				string current3 = enumerator4.Current;
																				obj4 = text.Trim();
																				text3 = current3;
																				if (text3 == null)
																				{
																					obj6 = text3;
																					obj5 = obj4;
																					num = 3;
																					continue;
																				}
																				break;
																			}
																			case 3:
																				obj4 = obj5;
																				text3 = string.Empty;
																				break;
																			}
																			obj6 = text3;
																			obj5 = obj4;
																			num = 2;
																			continue;
																			IL_03c7:
																			if ((string)obj5 == ((string)obj6).Trim())
																			{
																				num = 0;
																				continue;
																			}
																			goto IL_03f1;
																			continue;
																			end_IL_036b:
																			break;
																		}
																		break;
																	}
																}
																break;
															}
															}
															break;
															IL_0343:
															num = 1;
														}
														continue;
													}
													break;
												}
											}
											break;
										}
										}
										break;
										IL_02b8:
										num = 1;
									}
									continue;
								}
								break;
							}
						}
						switch (0)
						{
						}
						InBlackList = (byte)(1) != 0;
						Log.Info((string)(ZString.Format((string)("This IOS device type is not supported by IOSDeviceProfile : {0}"), (string)(text))));
						QualityGrade = (ETCQualityGrade)3;
						return;
					}
					IL_0093:
					deviceProfileConfig3 = deviceProfileConfig2;
					num = 0;
					break;
				}
			}
		}

		public void InitData()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					QualityGrade = (ETCQualityGrade)3;
					goto IL_001e;
				case 2:
					if (!InBlackList)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 1:
					{
						Log.Error((string)(ZString.Format((string)("This IOS device type is not config, InBlackList : {0}"), ((InBlackList ? ((byte)1) : ((byte)0))) != 0)));
						return;
					}
					IL_001e:
					num = 1;
					continue;
				}
				((IOSDeviceProfileSelector)(this)).InitDeviceInfo();
				((IOSDeviceProfileSelector)(this)).InitByConfig();
				if (QualityGrade == ETCQualityGrade.Null)
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		public ETCQualityGrade GetDeviceGrade()
		{
			return QualityGrade;
		}

		public bool IsInBlackList()
		{
			return InBlackList;
		}
	}
}
