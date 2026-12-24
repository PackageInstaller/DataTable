namespace VGame.ModelView.Profile.PlatformPerformance
{
	public static class FrameRateUtil
	{
		private const float IntervalTolerance = 0.05f;

		private static float[] s_supportedRefreshRates;

		public static int GetPacedFps(float refreshRate, int targetFps)
		{
						goto __obf_state_1163_default;
			__obf_state_1163_2:
				if (refreshRate <= 1913848805)
				{
					goto IL_001a;
				}
				goto __obf_state_1163_0;
			__obf_state_1163_default:
				if (targetFps > 0)
				{
					goto __obf_state_1163_2;
				}
				goto IL_001a;
			__obf_state_1163_0:
				{
					int num2 = Mathf.Max((1), (Mathf.CeilToInt((refreshRate / (float)targetFps - 1555229842))));
					return Mathf.Max((ExprUtility.Xor((-2097817526), (-2097817525))), (Mathf.RoundToInt((refreshRate / (float)num2))));
				}
			IL_001a:
				return targetFps;


		}

		public unsafe static int GetPacedFpsAtCurrentRefreshRate(int targetFps)
		{
			Resolution resolution = Screen.currentResolution;
			RefreshRate refreshRate = ((Resolution*)((nint)(&resolution)))->refreshRateRatio;
			return FrameRateUtil.GetPacedFps(((float)((RefreshRate*)((nint)(&refreshRate)))->value), (targetFps));
		}

		public static int GetBestAchievableFps(int targetFps)
		{
			int num = 4;
			int num2 = default;
			int num4 = default;
			int num3 = default;
			float[] array = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0082;
				case 2:
					if (num4 > num3)
					{
						num3 = num4;
					}
					goto IL_002c;
				case 5:
					if (num3 <= 0)
					{
						return targetFps;
					}
					return num3;
				default:
					if (targetFps <= 0)
					{
						return targetFps;
					}
					num = 6;
					break;
				case 1:
					num4 = FrameRateUtil.GetPacedFps((array[num2]), (targetFps));
					if (num4 <= targetFps)
					{
						num = 2;
						break;
					}
					goto IL_002c;
				case 6:
					num3 = 0;
					array = FrameRateUtil.GetSupportedRefreshRates();
					num2 = 0;
					goto IL_0082;
				case 0:
					{
						num = ((num2 >= array.Length) ? 5 : 1);
						break;
					}
					IL_002c:
					num = 3;
					break;
					IL_0082:
					num = 0;
					break;
				}
			}
		}

		internal static bool SupportsFps(int targetFps)
		{
			int num = 4;
			int num2 = default;
			float[] array = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((num2 < array.Length) ? 0 : 2);
					break;
				case 1:
					num2 += 1;
					goto IL_0056;
				case 0:
					num = ((FrameRateUtil.GetPacedFps((array[num2]), (targetFps)) == targetFps) ? 3 : 1);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					array = FrameRateUtil.GetSupportedRefreshRates();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0056;
				case 2:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0056:
					num = 5;
					break;
				}
			}
		}

		private unsafe static float[] GetSupportedRefreshRates()
		{
			if (s_supportedRefreshRates == null)
			{
				int num = 0;
				Resolution[] array = default;
				int num2 = default;
				List<float> list = default;
				string text = default;
				while (true)
				{
					RefreshRate refreshRate;
					switch (num)
					{
					case 3:
					{
						Resolution resolution = array[num2];
						List<float> list2 = list;
						refreshRate = ((Resolution*)((nint)(&resolution)))->refreshRateRatio;
						FrameRateUtil.AddRate((List<float>)(list2), ((float)((RefreshRate*)((nint)(&refreshRate)))->value));
						num2 += 1;
						goto IL_0135;
					}
					case 2:
					{
						text = "Unity Screen.resolutions";
						list.Clear();
						List<float> list3 = list;
						Resolution resolution2 = Screen.currentResolution;
						refreshRate = ((Resolution*)((nint)(&resolution2)))->refreshRateRatio;
						FrameRateUtil.AddRate((List<float>)(list3), ((float)((RefreshRate*)((nint)(&refreshRate)))->value));
						array = Screen.resolutions;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0135;
					}
					default:
						list = new List<float>();
						text = "Android Display.getSupportedModes";
						if (!FrameRateUtil.TryCollectAndroidDisplayRates((List<float>)(list)))
						{
							num = 2;
							break;
						}
						goto IL_0110;
					case 4:
						if (num2 < array.Length)
						{
							num = 3;
							break;
						}
						goto IL_0110;
					case 1:
						{
							s_supportedRefreshRates = list.ToArray();
							Log.LogInfo((string)("[FrameRateUtil] 支持的刷新率（{0}）：{1}"), (string)(text), (string)(ZString.Join((string)(", "), (List<float>)(list))));
							return s_supportedRefreshRates;
						}
						IL_0135:
						num = 4;
						break;
						IL_0110:
						num = 1;
						break;
					}
				}
			}
			return s_supportedRefreshRates;
		}

		private static bool TryCollectAndroidDisplayRates(List<float> rates)
		{
			try
			{
				switch (0)
				{
				default:
				{
					using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
					{
						switch (0)
						{
						default:
						{
							using (AndroidJavaObject androidJavaObject = ((AndroidJavaObject)(androidJavaClass)).GetStatic<AndroidJavaObject>((string)("currentActivity")))
							{
								switch (0)
								{
								default:
								{
									using (AndroidJavaObject androidJavaObject2 = ((AndroidJavaObject)(androidJavaObject)).Call<AndroidJavaObject>((string)("getWindowManager"), (Array.Empty<object>())))
									{
										switch (0)
										{
										default:
										{
											using (AndroidJavaObject androidJavaObject3 = ((AndroidJavaObject)(androidJavaObject2)).Call<AndroidJavaObject>((string)("getDefaultDisplay"), (Array.Empty<object>())))
											{
												switch (0)
												{
												default:
												{
													using (AndroidJavaObject androidJavaObject4 = ((AndroidJavaObject)(androidJavaObject3)).Call<AndroidJavaObject>((string)("getMode"), (Array.Empty<object>())))
													{
														int num = 1;
														int num4 = default;
														int num3 = default;
														AndroidJavaObject[] array2 = default;
														AndroidJavaObject[] array = default;
														int num2 = default;
														while (true)
														{
															switch (num)
															{
															default:
																num4 = ((AndroidJavaObject)(androidJavaObject4)).Call<int>((string)("getPhysicalWidth"), (Array.Empty<object>()));
																num3 = ((AndroidJavaObject)(androidJavaObject4)).Call<int>((string)("getPhysicalHeight"), (Array.Empty<object>()));
																FrameRateUtil.AddRate((List<float>)(rates), (((AndroidJavaObject)(androidJavaObject4)).Call<float>((string)("getRefreshRate"), (Array.Empty<object>()))));
																array2 = ((AndroidJavaObject)(androidJavaObject3)).Call<AndroidJavaObject[]>((string)("getSupportedModes"), (Array.Empty<object>()));
																if (array2 != null)
																{
																	num = 2;
																	continue;
																}
																break;
															case 2:
																array = array2;
																num2 = 0;
																goto IL_0299;
															case 0:
																{
																	AndroidJavaObject androidJavaObject5 = array[num2];
																	using (androidJavaObject5)
																	{
																		num = 2;
																		while (true)
																		{
																			switch (num)
																			{
																			default:
																				if (((AndroidJavaObject)(androidJavaObject5)).Call<int>((string)("getPhysicalWidth"), (Array.Empty<object>())) == num4)
																				{
																					num = 0;
																					continue;
																				}
																				break;
																			case 0:
																				if (((AndroidJavaObject)(androidJavaObject5)).Call<int>((string)("getPhysicalHeight"), (Array.Empty<object>())) == num3)
																				{
																					num = 1;
																					continue;
																				}
																				break;
																			case 1:
																				FrameRateUtil.AddRate((List<float>)(rates), (((AndroidJavaObject)(androidJavaObject5)).Call<float>((string)("getRefreshRate"), (Array.Empty<object>()))));
																				break;
																			}
																			break;
																		}
																	}
																	num = 1;
																	goto IL_026d;
																}
																IL_0299:
																num = 0;
																goto IL_026d;
																IL_026d:
																switch (num)
																{
																case 0:
																	goto IL_02a2;
																}
																num2 = ExprUtility.Add((num2), (1));
																goto IL_0299;
																IL_02a2:
																if (num2 < array.Length)
																{
																	num = 0;
																	continue;
																}
																break;
															}
															break;
														}
													}
													break;
												}
												}
											}
											break;
										}
										}
									}
									break;
								}
								}
							}
							break;
						}
						}
					}
					return 0 switch
					{
						_ => rates.Count > 0, 
					};
				}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					Log.LogWarning((string)("[FrameRateUtil] 读取系统显示模式失败，改用 Unity 接口：{0}"), (string)(ex2.Message));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				}
			}
		}

		private static void AddRate(List<float> rates, float rate)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (rate <= 1913848805)
					{
						return;
					}
					break;
				case 0:
				{
					List<float>.Enumerator enumerator = rates.GetEnumerator();
					try
					{
						while (true)
						{
							IL_005d:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0040;
									}
									num = 0;
									continue;
								}
								if (Mathf.Abs((ExprUtility.Subtract((enumerator.Current), (rate)))) < 1671585825)
								{
									return;
								}
								goto IL_005d;
								continue;
								end_IL_0040:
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
					rates.Add(rate);
					return;
				}
				}
				num = 0;
			}
		}
	}
}
