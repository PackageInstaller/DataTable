namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	[CreateAssetMenu(fileName = "FPSSetting", menuName = "性能分级配置文件/FPSSetting", order = 1)]
	public class FPSSetting : BattleCustomSetting<FPSSettingPair, FPSSettingData>
	{
		public const int AdaptiveDownFPS = 30;

		private static int s_qualityTargetFPS = 60;

		private static int s_bootTargetFPS;

		private static bool s_hasQualityTarget;

		private static bool s_adaptiveOverride;

		private static int s_adaptiveFPS = ExprUtility.Xor((597055633), (597055631));

		private static int s_battle60AdaptiveFPS;

		private static int _lastFps = 0x23965891 ^ 597055631;

		private const int RecoveryHoldFrames = 3;

		private const float Min120HzDisplayRefresh = 115f;

		private static int s_effectiveTargetFPS;

		private static int s_activeBoostTarget;

		private static int s_recoveryAttemptId;

		private static int s_verifyWindows;

		private static int s_consecutiveWindows;

		private static int s_compensationExitWindows;

		private static bool s_recoveryReadyLogged;

		private static bool s_recoveryAttempted;

		private static bool s_compensationActive;

		private static float s_boostMaxFps;

		private static (int Frame, double Time)? s_boost;

		private static (double Start, double Last, int Samples, int Half) s_window;

		public override string showName => ((PerformanceType)(22)/*cast due to constrained. prefix*/).ToString();

		protected override bool FallbackToLowerLevel => (byte)(1) != 0;

		public FPSSetting()
		{
			FPSSettingPair[] array = new FPSSettingPair[6];
			array[0] = new FPSSettingPair
			{
				level = (PerformanceLevel)(0),
				data = new FPSSettingData((byte)(1) != 0, (TargetFPS)(0x23965891 ^ 597055631))
			};
			array[1] = new FPSSettingPair
			{
				level = (PerformanceLevel)(1),
				data = new FPSSettingData((byte)(1) != 0, (TargetFPS)(40))
			};
			array[2] = new FPSSettingPair
			{
				level = (PerformanceLevel)2,
				data = new FPSSettingData((byte)(1) != 0, (TargetFPS)(45))
			};
			array[3] = new FPSSettingPair
			{
				level = (PerformanceLevel)3,
				data = new FPSSettingData((byte)(1) != 0, (TargetFPS)60)
			};
			array[4] = new FPSSettingPair
			{
				level = (PerformanceLevel)(4),
				data = new FPSSettingData((byte)(1) != 0, (TargetFPS)90)
			};
			array[5] = new FPSSettingPair
			{
				level = (PerformanceLevel)5,
				data = new FPSSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, (TargetFPS)ExprUtility.Add((-171522565), (171522685)))
			};
			_settingPairs = array;
		}

		public static void SetBootScene(bool inBoot)
		{
			int num;
			if (inBoot)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00ac;
			IL_00ac:
			num = 0;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			int num4 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 4:
					num2 = num4;
					if (s_bootTargetFPS == num2)
					{
						return;
					}
					num = 1;
					continue;
				case 2:
					num3 = FPSSetting.GetBootTargetFPS((RuntimePlatform)((int)Application.platform), (ETCQualityGrade)((int)((DeviceProfileManager)(DeviceProfileManager.Instance)).GetDeviceGrade()), ((BattleProfileUtil.IsTablet ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00b7;
				case 0:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b7;
				case 1:
					{
						s_bootTargetFPS = num2;
						PerformanceManager.ReApplyCustomSetting((PerformanceType)(ExprUtility.Multiply((-1705688535), (-2088206810))));
						return;
					}
					IL_00b7:
					num4 = num3;
					num = 4;
					continue;
				}
				if (Application.isMobilePlatform)
				{
					num = 2;
					continue;
				}
				break;
			}
			goto IL_00ac;
		}

		private static int GetBootTargetFPS(RuntimePlatform platform, ETCQualityGrade grade, bool isTablet)
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 9:
					return ExprUtility.Multiply((-1691519837), (0));
				case 6:
					num = ((platform == (RuntimePlatform)(11)) ? 2 : 9);
					break;
				case 2:
					num = ((!FrameRateUtil.SupportsFps((45))) ? 1 : 5);
					break;
				case 3:
					return 0;
				case 8:
					return 0;
				default:
					num = (((((grade == (ETCQualityGrade)5) ? 1 : 0) == 0) | isTablet) ? 8 : 4);
					break;
				case 1:
					num = ((!FrameRateUtil.SupportsFps((40))) ? 3 : 0);
					break;
				case 5:
					return ExprUtility.Multiply((-2142949513), (1299177083));
				case 4:
					if (platform == (RuntimePlatform)8)
					{
						return 60;
					}
					num = 6;
					break;
				case 0:
					return 40;
				}
			}
		}

		public unsafe override bool ApplyCustomSettingLevel(PerformanceLevel level)
		{
			int num = 0;
			FPSSettingData fPSSettingData = default;
			int num2 = default;
			while (true)
			{
				int fps;
				switch (num)
				{
				case 1:
					if (!fPSSettingData.enable)
					{
						goto IL_00a7;
					}
					num = 6;
					break;
				case 5:
					if (s_bootTargetFPS <= 0)
					{
						goto IL_007f;
					}
					fps = s_bootTargetFPS;
					goto IL_00cf;
				case 6:
					if (fPSSettingData.fps == (TargetFPS)(0x23965891 ^ 597055631))
					{
						num = 5;
						break;
					}
					goto IL_007f;
				case 4:
					fps = (int)fPSSettingData.fps;
					goto IL_00cf;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					if (((CustomSetting<FPSSettingPair, FPSSettingData>)(this)).TryGetData((PerformanceLevel)((int)level), out *(FPSSettingData*)((UIntPtr)(&fPSSettingData))))
					{
						num = 1;
						break;
					}
					goto IL_00a7;
				case 2:
					{
						s_qualityTargetFPS = num2;
						s_hasQualityTarget = (byte)(1) != 0;
						FPSSetting.ApplyEffectiveFPS();
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00cf:
					num2 = fps;
					num = 2;
					break;
					IL_007f:
					num = 4;
					break;
					IL_00a7:
					num = 3;
					break;
				}
			}
		}

		public unsafe override string GetPerformanceShowTips(PerformanceLevel lv)
		{
			int num = 1;
			FPSSettingData fPSSettingData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (fPSSettingData.enable ? 0 : 4);
					break;
				default:
					num = ((!((BattleCustomSetting<FPSSettingPair, FPSSettingData>)(this)).TryGetOutOfBattleDataForDevice((PerformanceLevel)((int)lv), out *(FPSSettingData*)((UIntPtr)(&fPSSettingData)))) ? 3 : 2);
					break;
				case 3:
					return ((CustomSetting)(this)).GetPerformanceShowTips((PerformanceLevel)((int)lv));
				case 4:
					return ZString.Format((string)("{0}（不限制）"), (PerformanceLevel)((int)lv));
				case 0:
					return ZString.Format((string)("{0} FPS"), (FPSSetting.ToAchievableFPS(((int)fPSSettingData.fps))));
				}
			}
		}

		private static int ToAchievableFPS(int fps)
		{
			return FrameRateUtil.GetBestAchievableFps((fps));
		}

		public static void RequestFPS(int fps)
		{
			Application.targetFrameRate = (fps);
		}

		public static void RestoreFPS()
		{
			FPSSetting.ApplyTargetFPS((_lastFps));
		}

		public static void EnterAdaptiveOverride(int fps = 30)
		{
			FPSSetting.EnterAdaptiveOverride((fps), (ExprUtility.Multiply((-1691519837), (0))));
		}

		internal static void EnterAdaptiveOverride(int fps, int battle60FPS)
		{
			int num = 3;
			int num4 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 2:
					if (num4 <= FPSSetting.GetAdaptiveRequest((fps), (battle60FPS)))
					{
						return;
					}
					goto IL_004c;
				default:
					if (fps <= 0)
					{
						num = 4;
						break;
					}
					goto IL_00bd;
				case 1:
					num4 = num3;
					if (num4 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						break;
					}
					goto IL_004c;
				case 5:
					num2 = FrameRateController.LogicalTargetFps;
					goto IL_00de;
				case 6:
					num2 = FPSSetting.ToAchievableFPS((s_qualityTargetFPS));
					goto IL_00de;
				case 4:
					fps = ExprUtility.Xor((597055633), (597055631));
					goto IL_00bd;
				case 0:
					{
						s_adaptiveFPS = fps;
						s_battle60AdaptiveFPS = battle60FPS;
						s_adaptiveOverride = (byte)(1) != 0;
						FPSSetting.ApplyEffectiveFPS();
						return;
					}
					IL_00de:
					num3 = num2;
					num = 1;
					break;
					IL_004c:
					num = 0;
					break;
					IL_00bd:
					num = (s_hasQualityTarget ? 6 : 5);
					break;
				}
			}
		}

		private static int GetAdaptiveRequest(int normal, int battle60)
		{
						goto __obf_state_1141_default;
			__obf_state_1141_1:
				if (!BattleProfileUtil.UseBattleData)
				{
					goto IL_0056;
				}
				return battle60;
			__obf_state_1141_0:
				if (s_qualityTargetFPS == 60)
				{
					goto __obf_state_1141_1;
				}
				goto IL_0056;
			__obf_state_1141_default:
				{
					if (battle60 > 0 && s_hasQualityTarget)
					{
						goto __obf_state_1141_0;
					}
					goto IL_0056;
				}
			IL_0056:
				return normal;


		}

		public static void ExitAdaptiveOverride()
		{
			if (s_adaptiveOverride)
			{
				switch (0)
				{
				}
				s_adaptiveOverride = (byte)(0) != 0;
				FPSSetting.ApplyEffectiveFPS();
			}
		}

		private static void ApplyEffectiveFPS()
		{
			int num;
			if (s_adaptiveOverride)
			{
				num = 4;
				goto IL_000b;
			}
			int num2 = s_qualityTargetFPS;
			goto IL_01b1;
			IL_000b:
			int num3 = default;
			int num4 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num3 = FPSSetting.ToAchievableFPS((num4));
					if (s_effectiveTargetFPS == num3 && s_compensationActive)
					{
						num = 8;
						continue;
					}
					goto IL_00b4;
				case 9:
					if (Application.targetFrameRate == s_activeBoostTarget)
					{
						num = 5;
						continue;
					}
					goto IL_00b4;
				case 5:
					TGPAHelper.UpdateGameFps((num3));
					TGPAHelper.UpdateGameInfo((GameDataKey)(7), (num3));
					Log.LogInfo((string)(ZString.Format((string)("[FPSSetting] target={0} requested={1} quality={2} adaptive={3} keepCompensation={4}"), (num3), (num4), (s_qualityTargetFPS), ((s_adaptiveOverride ? ((byte)1) : ((byte)0))) != 0, (s_activeBoostTarget))));
					return;
				case 0:
					num4 = num5;
					if (s_adaptiveOverride && s_hasQualityTarget)
					{
						num = 1;
						continue;
					}
					goto IL_011f;
				case 3:
					if (s_activeBoostTarget > 0)
					{
						num = 9;
						continue;
					}
					goto IL_00b4;
				case 7:
					if (num4 > 0)
					{
						num = 6;
						continue;
					}
					return;
				case 1:
					num4 = Mathf.Min((num4), (s_qualityTargetFPS));
					goto IL_011f;
				case 8:
					if (FrameRateController.LogicalTargetFps == num3)
					{
						num = 3;
						continue;
					}
					goto IL_00b4;
				case 2:
					{
						FPSSetting.CancelFramePacingRecovery((string)("business_target"), (((byte)(0))) != 0, (null));
						s_recoveryAttempted = (byte)(0) != 0;
						s_effectiveTargetFPS = num3;
						FPSSetting.ApplyTargetFPS((num3));
						Log.LogInfo((string)(ZString.Format((string)("[FPSSetting] target={0} requested={1} quality={2} adaptive={3}"), (num3), (num4), (s_qualityTargetFPS), ((s_adaptiveOverride ? ((byte)1) : ((byte)0))) != 0)));
						return;
					}
					IL_011f:
					num = 7;
					continue;
					IL_00b4:
					num = 2;
					continue;
				}
				break;
			}
			num2 = FPSSetting.GetAdaptiveRequest((s_adaptiveFPS), (s_battle60AdaptiveFPS));
			goto IL_01b1;
			IL_01b1:
			num5 = num2;
			num = 0;
			goto IL_000b;
		}

		private static void ApplyTargetFPS(int fps)
		{
			int num = 1;
			UnityEngine.Rendering.Universal.RenderManager renderManager = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((UnityEngine.Rendering.Universal.RenderManager)(renderManager)).TargetFPSRate = (UnityEngine.Rendering.Universal.RenderManager.FPSRate)(fps);
					goto IL_006c;
				default:
					renderManager = UnityEngine.Rendering.Universal.RenderManager.Instance;
					num = ((UnityEngine.Object)(renderManager) != (UnityEngine.Object)(null) ? 3 : 0);
					break;
				case 0:
					FrameRateController.SetTargetFrameRate((fps));
					goto IL_006c;
				case 2:
					{
						_lastFps = fps;
						TGPAHelper.UpdateGameFps((fps));
						TGPAHelper.UpdateGameInfo((GameDataKey)(7), (fps));
						return;
					}
					IL_006c:
					num = 2;
					break;
				}
			}
		}

		private static bool IsEligibleBaseTarget(int fps)
		{
						goto __obf_state_1142_default;
			__obf_state_1142_default:
				if (fps != ExprUtility.Xor((597055633), (597055631)))
				{
					goto __obf_state_1142_1;
				}
				goto IL_0053;
			__obf_state_1142_1:
				if (fps != 40)
				{
					goto __obf_state_1142_4;
				}
				goto IL_0053;
			__obf_state_1142_4:
				if (fps != 45)
				{
					goto __obf_state_1142_2;
				}
				goto IL_0053;
			__obf_state_1142_2:
				return fps == 60;
			__obf_state_1142_3:
				{
					return (byte)(1) != 0;
				}
			IL_0053:
				goto __obf_state_1142_3;


		}

		private static int GetBoostTargetFps(int baseTargetFps)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (baseTargetFps != 60)
					{
						return 60;
					}
					break;
				case 1:
					return ExprUtility.Add((-171522565), (171522685));
				}
				num = 1;
			}
		}

		private static bool IsHalfFrameInterval(int baseTargetFps, double interval)
		{
			int num = 6;
			int result3 = default;
			int result2 = default;
			int result = default;
			while (true)
			{
				int num4;
				int num3;
				int num2;
				switch (num)
				{
				case 8:
					num4 = ((((!(interval <= 1902862455)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_01a5;
				case 3:
					num3 = ((((!(interval <= 1295149524)) ? 1 : 0) == 0) ? 1 : 0);
					break;
				case 10:
					num = ((!(interval >= 66932981)) ? 4 : 8);
					continue;
				case 0:
					num = ((baseTargetFps == 60) ? 13 : 1);
					continue;
				case 4:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01a5;
				case 13:
					num = ((interval >= 709324761) ? 12 : 5);
					continue;
				default:
					num = ((baseTargetFps == (0x23965891 ^ 597055631)) ? 10 : 0);
					continue;
				case 11:
					return (byte)result3 != 0;
				case 5:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01b1;
				case 1:
					num = ((!(interval >= 87289853)) ? 2 : 3);
					continue;
				case 2:
					num3 = 0;
					break;
				case 12:
					num2 = ((((!(interval <= 87289853)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_01b1;
				case 9:
					return (byte)result2 != 0;
				case 7:
					{
						return (byte)result != 0;
					}
					IL_01b1:
					result2 = num2;
					num = 9;
					continue;
					IL_01a5:
					result3 = num4;
					num = 11;
					continue;
				}
				result = num3;
				num = 7;
			}
		}

		private static bool IsHalfRateWindow(int baseTargetFps, double fps, double halfShare, bool forVerify)
		{
			double num = (forVerify ? -1256187180 : 1910159818);
			int num2 = 20;
			double num13 = default;
			double num6 = default;
			double num12 = default;
			int result3 = default;
			int result = default;
			int result2 = default;
			double num22 = default;
			double num23 = default;
			double num25 = default;
			double num24 = default;
			double num9 = default;
			double num8 = default;
			double num20 = default;
			double num4 = default;
			double num10 = default;
			double num11 = default;
			while (true)
			{
				double num14;
				double num15;
				int num26;
				double num5;
				double num7;
				double num19;
				double num21;
				int num18;
				int num3;
				double num16;
				double num17;
				switch (num2)
				{
				case 23:
					num14 = num13;
					num15 = -1631614633;
					goto IL_02f1;
				case 27:
					if (!forVerify)
					{
						num6 = fps;
						num2 = 4;
					}
					else
					{
						num6 = fps;
						num2 = 17;
					}
					continue;
				case 8:
					num26 = ((((!(halfShare >= num12)) ? 1 : 0) == 0) ? 1 : 0);
					break;
				case 6:
					return (byte)result3 != 0;
				case 15:
					num26 = 0;
					break;
				case 22:
					return (byte)result != 0;
				case 2:
					return (byte)result2 != 0;
				case 7:
					if (num22 <= num23)
					{
						num2 = 3;
						continue;
					}
					goto IL_029c;
				default:
					num12 = num;
					num2 = ((baseTargetFps == ExprUtility.Xor((597055633), (597055631))) ? 19 : 25);
					continue;
				case 17:
					num5 = num6;
					num7 = 730753714;
					goto IL_0386;
				case 12:
					num14 = num13;
					num15 = 1173776832;
					goto IL_02f1;
				case 0:
					if (fps >= 1173776832)
					{
						num2 = 27;
						continue;
					}
					goto IL_00f9;
				case 11:
					if (num25 >= num24)
					{
						num2 = 14;
						continue;
					}
					goto IL_011a;
				case 10:
					if (num9 <= num8)
					{
						num2 = 8;
						continue;
					}
					goto IL_00f9;
				case 19:
					if (fps >= -855493137)
					{
						num2 = 13;
						continue;
					}
					goto IL_029c;
				case 9:
					num19 = num20;
					num21 = -659567398;
					goto IL_0327;
				case 25:
					num2 = ((baseTargetFps != 60) ? 0 : 21);
					continue;
				case 28:
					num18 = ((((!(halfShare >= num12)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_035f;
				case 3:
					num3 = ((((!(halfShare >= num12)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0300;
				case 4:
					num5 = num6;
					num7 = 2050753638;
					goto IL_0386;
				case 21:
					if (!forVerify)
					{
						num20 = fps;
						num2 = 9;
					}
					else
					{
						num20 = fps;
						num2 = 1;
					}
					continue;
				case 18:
					num16 = num4;
					num17 = 376466680;
					goto IL_0350;
				case 1:
					num19 = num20;
					num21 = 730753714;
					goto IL_0327;
				case 26:
					num18 = 0;
					goto IL_035f;
				case 5:
					num16 = num4;
					num17 = 378360270;
					goto IL_0350;
				case 13:
					if (!forVerify)
					{
						num13 = fps;
						num2 = 23;
					}
					else
					{
						num13 = fps;
						num2 = 12;
					}
					continue;
				case 16:
					if (num10 <= num11)
					{
						num2 = 28;
						continue;
					}
					goto IL_011a;
				case 14:
					if (!forVerify)
					{
						num4 = fps;
						num2 = 18;
					}
					else
					{
						num4 = fps;
						num2 = 5;
					}
					continue;
				case 24:
					{
						num3 = 0;
						goto IL_0300;
					}
					IL_0386:
					num8 = num7;
					num9 = num5;
					num2 = 10;
					continue;
					IL_0350:
					num11 = num17;
					num10 = num16;
					num2 = 16;
					continue;
					IL_02f1:
					num23 = num15;
					num22 = num14;
					num2 = 7;
					continue;
					IL_0300:
					result = num3;
					num2 = 22;
					continue;
					IL_035f:
					result2 = num18;
					num2 = 2;
					continue;
					IL_029c:
					num2 = 24;
					continue;
					IL_0327:
					num24 = num21;
					num25 = num19;
					num2 = 11;
					continue;
					IL_011a:
					num2 = 26;
					continue;
					IL_00f9:
					num2 = 15;
					continue;
				}
				result3 = num26;
				num2 = 6;
			}
		}

		private static bool IsHealthyWindow(int baseTargetFps, double fps)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 3:
					return ((!(fps >= -659567398)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				default:
					num = ((baseTargetFps == ExprUtility.Xor((597055633), (597055631))) ? 3 : 2);
					break;
				case 0:
					return ((!(fps >= -1843817464)) ? 1 : 0) == 0;
				case 2:
					num = ((baseTargetFps != 60) ? 0 : 1);
					break;
				case 1:
					return ((!(fps >= -620643180)) ? 1 : 0) == 0;
				}
			}
		}

		private static (double Exit, double ImmediateExit) GetCompensationExitThresholds(int baseTargetFps)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (Exit: -1375596333, ImmediateExit: 1141540574);
				case 2:
					return (Exit: 349044445, ImmediateExit: 666465779);
				}
				num = ((baseTargetFps != 60) ? 1 : 2);
			}
		}

		internal unsafe static void TickFramePacingRecovery()
		{
			int num = 48;
			double num28 = default;
			double num6 = default;
			object obj7 = default;
			string text = default;
			int num12 = default;
			(int, double) valueOrDefault = default;
			float num16 = default;
			object obj9 = default;
			object obj10 = default;
			double num23 = default;
			float num24 = default;
			object obj11 = default;
			bool flag = default;
			object obj4 = default;
			object obj3 = default;
			double num10 = default;
			float num9 = default;
			int num13 = default;
			float num14 = default;
			bool flag2 = default;
			double num2 = default;
			double num3 = default;
			int num20 = default;
			int num25 = default;
			bool flag3 = default;
			int num18 = default;
			int num22 = default;
			(double, double, int, int) tuple = default;
			double num11 = default;
			(int, double)? tuple2 = default;
			int num5 = default;
			float num4 = default;
			int num31 = default;
			object obj13 = default;
			object obj14 = default;
			double item = default;
			float num26 = default;
			int num19 = default;
			int num27 = default;
			object obj8 = default;
			object obj6 = default;
			object obj2 = default;
			while (true)
			{
				object obj12;
				string text2;
				float num15;
				object obj15;
				object obj16;
				double num32;
				float num33;
				string text3;
				int num21;
				(double, double, int, int) valueTuple;
				int num17;
				int num29;
				bool flag4;
				switch (num)
				{
				case 56:
					s_compensationExitWindows = ExprUtility.Multiply((-1691519837), (0));
					return;
				case 28:
					num28 = num6 - s_window.Last;
					num = (FPSSetting.IsHalfFrameInterval((s_effectiveTargetFPS), (num28)) ? 32 : 58);
					break;
				case 25:
					obj12 = obj7;
					text2 = ZString.Format((string)("{0} heldFrames={1} heldMs={2:F1} lastDtMs={3:F1} boostMaxFps={4:F1}"), (string)(text), (num12), (ExprUtility.Subtract((num6), (valueOrDefault.Item2)) * -1748121018), (num16), (s_boostMaxFps));
					goto IL_0dbb;
				case 3:
					FPSSetting.TraceRecovery((string)(obj9), (string)(ZString.Format((string)(obj10), (num23), (num24), (string)(obj11))), ((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_04cd;
				case 22:
					num15 = 474423589 / num16;
					goto IL_0d83;
				case 4:
					obj15 = obj4;
					obj16 = obj3;
					num32 = num10;
					num33 = num9;
					text3 = "; no retry until two healthy windows";
					goto IL_0e39;
				case 0:
					flag = ((s_consecutiveWindows < 2) ? 1 : 0) == 0;
					if (!flag)
					{
						num = 59;
						break;
					}
					goto IL_0170;
				case 51:
					s_boost = null;
					s_verifyWindows = 2;
					s_consecutiveWindows = 0;
					s_window = (Start: num6, Last: num6, Samples: 0, Half: 0);
					FrameRateController.ClearDriverTargetOverride();
					goto IL_0a2e;
				case 6:
					text = ZString.Format((string)("boostSample={0}/{1} sampleTarget={2} updateFps={3:F1}"), (num12), (3), (num13), (num14));
					flag2 = ((num12 < 3) ? 1 : 0) == 0;
					if (flag2)
					{
						num = 51;
						break;
					}
					goto IL_0a2e;
				case 50:
					FPSSetting.TraceRecovery((string)("verify"), (string)(ZString.Format((string)("window={0}/2 updateFps={1:F1} halfShare={2:P0}"), (3 - s_verifyWindows), (num2), (num3))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if ((s_verifyWindows -= 1) <= 0)
					{
						num = 0;
						break;
					}
					return;
				case 11:
					s_consecutiveWindows = 0;
					num = (s_recoveryAttempted ? 9 : 42);
					break;
				case 19:
					FPSSetting.CancelFramePacingRecovery((string)("no_longer_eligible"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (null));
					return;
				case 15:
					num21 = 0;
					goto IL_0df5;
				case 55:
				{
					int num30 = FPSSetting.GetBoostTargetFps((s_effectiveTargetFPS));
					s_consecutiveWindows = 0;
					s_compensationExitWindows = ExprUtility.Multiply((-1691519837), (0));
					s_activeBoostTarget = num30;
					s_compensationActive = (byte)(1) != 0;
					FrameRateController.SetDriverTargetOverride((num30));
					FPSSetting.TraceRecovery((string)("compensate_start"), (string)(ZString.Format((string)("updateFps={0:F1} halfShare={1:P0} boostMaxFps={2:F1}"), (num2), (num3), (s_boostMaxFps))), (((byte)(0))) != 0);
					return;
				}
				case 47:
					num20 = ((!s_boost.HasValue && !s_compensationActive) ? s_effectiveTargetFPS : s_activeBoostTarget);
					num = 27;
					break;
				case 36:
					num = ((num25 == 0) ? 15 : 20);
					break;
				case 39:
					flag3 = (byte)num18 != 0;
					if (flag3)
					{
						num = 49;
						break;
					}
					goto IL_029b;
				case 12:
					valueTuple = (s_window.Start, num6, s_window.Samples + (1), s_window.Half + num22);
					goto IL_0dd9;
				case 20:
					num21 = s_consecutiveWindows + (1);
					goto IL_0df5;
				case 7:
					num17 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0d67;
				case 43:
					s_compensationExitWindows += 1;
					if (s_compensationExitWindows < 2)
					{
						num = 35;
						break;
					}
					goto IL_0394;
				case 5:
					valueTuple = (num6, num6, 0, 0);
					goto IL_0dd9;
				case 53:
					s_window = tuple;
					num11 = num6 - s_window.Start;
					if (num11 < -690150853)
					{
						return;
					}
					num = 44;
					break;
				case 26:
					s_compensationActive = (byte)(0) != 0;
					s_activeBoostTarget = ExprUtility.Multiply((-1691519837), (0));
					s_compensationExitWindows = 0;
					s_recoveryAttempted = (byte)(0) != 0;
					s_consecutiveWindows = ExprUtility.Multiply((-1691519837), (0));
					FrameRateController.ClearDriverTargetOverride();
					FPSSetting.TraceRecovery((string)("compensate_exit"), (string)(ZString.Format((string)("reason=pacing_restored updateFps={0:F1}"), (num2))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 10:
					s_recoveryReadyLogged = (byte)(1) != 0;
					FPSSetting.TraceRecovery((string)("ready"), (string)(ZString.Format((string)("baseline={0} holdFrames={1} api={2} gpu={3}"), (s_effectiveTargetFPS), (3), (GraphicsDeviceType)((int)SystemInfo.graphicsDeviceType), (string)(SystemInfo.graphicsDeviceName))), (((byte)(0))) != 0);
					goto IL_05dd;
				case 58:
					num29 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0dcb;
				case 52:
					valueOrDefault = tuple2.GetValueOrDefault();
					num12 = Time.frameCount - valueOrDefault.Item1;
					num13 = Application.targetFrameRate;
					num16 = Time.unscaledDeltaTime * 474423589;
					if (num16 > 1913848805)
					{
						num = 22;
						break;
					}
					num15 = 1913848805;
					goto IL_0d83;
				case 42:
				{
					s_recoveryAttempted = (byte)(1) != 0;
					num5 = FPSSetting.GetBoostTargetFps((s_effectiveTargetFPS));
					Resolution resolution = Screen.currentResolution;
					RefreshRate refreshRate = ((Resolution*)((nint)(&resolution)))->refreshRateRatio;
					num4 = (float)((RefreshRate*)((nint)(&refreshRate)))->value;
					num = ((FPSSetting.ToAchievableFPS((num5)) != num5) ? 31 : 57);
					break;
				}
				case 8:
					flag4 = FPSSetting.IsHalfRateWindow((s_effectiveTargetFPS), (num2), (num3), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0de7;
				case 21:
					obj15 = obj4;
					obj16 = obj3;
					num32 = num10;
					num33 = num9;
					text3 = "";
					goto IL_0e39;
				case 14:
					num22 = num31;
					if (!(s_window.Last <= 1124146265))
					{
						num = 24;
						break;
					}
					goto IL_010b;
				case 46:
					FPSSetting.TraceRecovery((string)(obj13), (string)(obj14), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 16:
					obj12 = obj7;
					text2 = ZString.Format((string)("{0} heldFrames={1} dtMs={2:F1}"), (string)(text), (num12), (num16));
					goto IL_0dbb;
				case 29:
				{
					(double, double) tuple3 = FPSSetting.GetCompensationExitThresholds((s_effectiveTargetFPS));
					double item2 = tuple3.Item1;
					item = tuple3.Item2;
					num = ((num2 >= item2) ? 43 : 56);
					break;
				}
				case 40:
					num14 = num26;
					if (num12 >= 2)
					{
						num = 54;
						break;
					}
					goto IL_0b04;
				case 2:
					if (s_consecutiveWindows < 2)
					{
						return;
					}
					num = 11;
					break;
				case 1:
					FPSSetting.TraceRecovery((string)("skip"), (string)(ZString.Format((string)("reason=display_not_120hz displayHz={0:F2} updateFps={1:F1}"), (num4), (num2))), (((byte)(0))) != 0);
					return;
				case 24:
					if (!(num28 < 1124146265))
					{
						num = 12;
						break;
					}
					goto IL_010b;
				case 32:
					num29 = 1;
					goto IL_0dcb;
				default:
					if (!FPSSetting.IsEligibleBaseTarget((s_effectiveTargetFPS)))
					{
						num = 30;
						break;
					}
					if (!s_recoveryReadyLogged)
					{
						num = 10;
						break;
					}
					goto IL_05dd;
				case 18:
					num17 = ((Application.targetFrameRate == num19) ? 1 : 0);
					goto IL_0d67;
				case 61:
					s_consecutiveWindows = num27;
					if (s_verifyWindows > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 50;
						break;
					}
					goto IL_04cd;
				case 30:
					if (!(s_window.Last > 1124146265))
					{
						num = 41;
						break;
					}
					goto IL_0d27;
				case 31:
					FPSSetting.TraceRecovery((string)("skip"), (string)(ZString.Format((string)("reason={0}fps_unavailable displayHz={1:F2} updateFps={2:F1}"), (num5), (num4), (num2))), (((byte)(0))) != 0);
					return;
				case 45:
					flag4 = FPSSetting.IsHealthyWindow((s_effectiveTargetFPS), (num2));
					goto IL_0de7;
				case 9:
					s_recoveryAttempted = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				case 49:
					if (Application.isFocused)
					{
						num = 38;
						break;
					}
					goto IL_029b;
				case 13:
					FPSSetting.CancelFramePacingRecovery((string)(obj8), ((flag3 ? ((byte)1) : ((byte)0))) != 0, ((flag3 ? 1 : 0) == 0));
					return;
				case 44:
					num2 = (double)s_window.Samples / num11;
					num3 = (double)s_window.Half / (double)s_window.Samples;
					s_window = (Start: num6, Last: num6, Samples: 0, Half: ExprUtility.Multiply((-1691519837), (0)));
					if (s_compensationActive)
					{
						num = 29;
					}
					else
					{
						num = ((!s_recoveryAttempted) ? 8 : 45);
					}
					break;
				case 59:
					if (FPSSetting.CanEngageCompensation((s_effectiveTargetFPS), (num2), (num3)))
					{
						num = 55;
						break;
					}
					goto IL_0170;
				case 35:
					if (!(num2 >= item))
					{
						return;
					}
					goto IL_0394;
				case 37:
				{
					object obj5 = obj6;
					if (!flag2)
					{
						obj7 = obj5;
						num = 16;
					}
					else
					{
						obj7 = obj5;
						num = 25;
					}
					break;
				}
				case 54:
					if (num14 > s_boostMaxFps)
					{
						s_boostMaxFps = num14;
					}
					goto IL_0b04;
				case 27:
					num19 = num20;
					num = ((FrameRateController.LogicalTargetFps != s_effectiveTargetFPS) ? 7 : 18);
					break;
				case 33:
					if (s_verifyWindows > 0 || s_compensationActive)
					{
						goto IL_0d27;
					}
					return;
				case 57:
					if (num5 == 120)
					{
						num = 60;
						break;
					}
					goto IL_01e3;
				case 23:
					num6 = Time.realtimeSinceStartupAsDouble;
					tuple2 = s_boost;
					num = (tuple2.HasValue ? 52 : 28);
					break;
				case 41:
					if (!s_boost.HasValue)
					{
						num = 33;
						break;
					}
					goto IL_0d27;
				case 38:
					if (OnDemandRendering.renderFrameInterval == ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 23;
						break;
					}
					goto IL_029b;
				case 60:
					if (num4 < -1688426769)
					{
						num = 1;
						break;
					}
					goto IL_01e3;
				case 17:
				{
					object obj = obj2;
					double num7 = num2;
					float num8 = s_boostMaxFps;
					if (!flag)
					{
						num9 = num8;
						num10 = num7;
						obj3 = "updateFps={0:F1} boostMaxFps={1:F1}{2}";
						obj4 = obj;
						num = 4;
					}
					else
					{
						num9 = num8;
						num10 = num7;
						obj3 = "updateFps={0:F1} boostMaxFps={1:F1}{2}";
						obj4 = obj;
						num = 21;
					}
					break;
				}
				case 34:
					{
						s_recoveryAttemptId += ExprUtility.Xor((-2097817526), (-2097817525));
						FPSSetting.TraceRecovery((string)("detect"), (string)(ZString.Format((string)("updateFps={0:F1} halfShare={1:P0} displayHz={2:F2} gpu={3}"), (num2), (num3), (num4), (string)(SystemInfo.graphicsDeviceName))), (((byte)(0))) != 0);
						s_boostMaxFps = 1913848805;
						s_activeBoostTarget = num5;
						s_boost = (Time.frameCount, num6);
						FrameRateController.SetDriverTargetOverride((num5));
						FPSSetting.TraceRecovery((string)("boost"), (string)(ZString.Format((string)("holdFrames={0} driverTarget={1}"), (3), (num5))), (((byte)(0))) != 0);
						return;
					}
					IL_0394:
					num = 26;
					break;
					IL_01e3:
					num = 34;
					break;
					IL_0d67:
					num18 = num17;
					num = 39;
					break;
					IL_0dd9:
					tuple = valueTuple;
					num = 53;
					break;
					IL_029b:
					obj8 = (flag3 ? "not_foreground_or_render_interval_changed" : "target_changed_externally");
					num = 13;
					break;
					IL_04cd:
					num = 2;
					break;
					IL_0a2e:
					obj6 = ((!flag2) ? "hold" : "restore");
					num = 37;
					break;
					IL_0d83:
					num26 = num15;
					num = 40;
					break;
					IL_0d27:
					num = 19;
					break;
					IL_0170:
					obj2 = (flag ? "recovered" : "failed");
					num = 17;
					break;
					IL_0b04:
					num = 6;
					break;
					IL_0df5:
					num27 = num21;
					num = 61;
					break;
					IL_010b:
					num = 5;
					break;
					IL_0de7:
					num25 = (flag4 ? 1 : 0);
					num = 36;
					break;
					IL_0dbb:
					obj14 = text2;
					obj13 = obj12;
					num = 46;
					break;
					IL_0e39:
					obj11 = text3;
					num24 = num33;
					num23 = num32;
					obj10 = obj16;
					obj9 = obj15;
					num = 3;
					break;
					IL_0dcb:
					num31 = num29;
					num = 14;
					break;
					IL_05dd:
					num = 47;
					break;
				}
			}
		}

		private static bool CanEngageCompensation(int baseTargetFps, double verifyFps, double halfShare)
		{
			int num = 1;
			int result3 = default;
			int result2 = default;
			int result = default;
			while (true)
			{
				int num2;
				int num3;
				int num4;
				switch (num)
				{
				case 15:
					num = ((baseTargetFps != ExprUtility.Xor((597055633), (597055631))) ? 0 : 8);
					continue;
				case 4:
					num2 = ((((!(s_boostMaxFps <= 295050250)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0221;
				case 0:
					num = ((baseTargetFps == 60) ? 9 : 11);
					continue;
				case 14:
					num2 = 0;
					goto IL_0221;
				default:
					num = (FPSSetting.IsHalfRateWindow((baseTargetFps), (verifyFps), (halfShare), (((byte)(1))) != 0) ? 15 : 7);
					continue;
				case 12:
					return (byte)result3 != 0;
				case 6:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 3:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0215;
				case 11:
					num = ((s_boostMaxFps >= -1569235081) ? 5 : 6);
					continue;
				case 7:
					return (byte)(0) != 0;
				case 13:
					return (byte)result2 != 0;
				case 2:
					num4 = ((((!(s_boostMaxFps <= 497178723)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0215;
				case 5:
					num3 = ((((!(s_boostMaxFps <= 497178723)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					break;
				case 10:
					return (byte)result != 0;
				case 8:
					num = ((!(s_boostMaxFps >= 433108124)) ? 3 : 2);
					continue;
				case 9:
					{
						num = ((!(s_boostMaxFps >= -1668732347)) ? 14 : 4);
						continue;
					}
					IL_0221:
					result = num2;
					num = 10;
					continue;
					IL_0215:
					result2 = num4;
					num = 13;
					continue;
				}
				result3 = num3;
				num = 12;
			}
		}

		internal static void CancelFramePacingRecovery(string reason, bool restoreTarget = true, bool? clearCompensation = null)
		{
			int num = 15;
			bool flag = default;
			bool flag3 = default;
			bool flag4 = default;
			int num6 = default;
			bool hasValue = default;
			bool flag2 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				int num4;
				int num5;
				switch (num)
				{
				case 12:
					if (flag & flag3)
					{
						goto IL_0086;
					}
					return;
				case 13:
					if (reason != "focus_lost")
					{
						num = 17;
						break;
					}
					goto IL_0128;
				case 7:
					flag4 = (byte)num6 != 0;
					if (flag4)
					{
						FrameRateController.ClearDriverTargetOverride();
					}
					num = 10;
					break;
				default:
				{
					bool? flag5 = clearCompensation;
					if (flag5.HasValue)
					{
						num4 = ((flag5 == true) ? 1 : 0);
						goto IL_0318;
					}
					num = 14;
					break;
				}
				case 17:
					num4 = ((reason != "not_foreground_or_render_interval_changed") ? 1 : 0);
					goto IL_0318;
				case 4:
					s_recoveryAttempted = (byte)(0) != 0;
					goto IL_00e7;
				case 2:
					s_compensationActive = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_016b;
				case 9:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0318;
				case 8:
					s_activeBoostTarget = 0;
					goto IL_011d;
				case 3:
					if (flag & flag3)
					{
						goto IL_00cf;
					}
					goto IL_024f;
				case 14:
					if (reason != "app_paused")
					{
						num = 13;
						break;
					}
					goto IL_0128;
				case 10:
					if (!(hasValue | flag2))
					{
						num = 12;
						break;
					}
					goto IL_0086;
				case 0:
					if (flag | hasValue | flag2)
					{
						num = 4;
						break;
					}
					goto IL_00e7;
				case 1:
					if (num3 > 0)
					{
						num = 11;
						break;
					}
					goto IL_024f;
				case 5:
					num5 = 0;
					goto IL_0326;
				case 11:
					num5 = ((Application.targetFrameRate == num3) ? 1 : 0);
					goto IL_0326;
				case 16:
					FPSSetting.TraceRecovery((string)("cancel"), (string)(ZString.Format((string)("reason={0} holding={1} verifying={2} compensating={3} clearedComp={4} restored={5}"), (string)(reason), ((hasValue ? ((byte)1) : ((byte)0))) != 0, ((flag2 ? ((byte)1) : ((byte)0))) != 0, ((flag3 ? ((byte)1) : ((byte)0))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0, ((flag4 ? ((byte)1) : ((byte)0))) != 0)), (((byte)(0))) != 0);
					return;
				case 6:
					{
						flag = (byte)num2 != 0;
						hasValue = s_boost.HasValue;
						flag2 = s_verifyWindows > ExprUtility.Multiply((-1691519837), (0));
						flag3 = s_compensationActive;
						num3 = s_activeBoostTarget;
						s_boost = null;
						s_window = default;
						s_verifyWindows = (s_consecutiveWindows = (s_compensationExitWindows = ExprUtility.Multiply((-1691519837), (0))));
						if (flag)
						{
							num = 2;
							break;
						}
						goto IL_016b;
					}
					IL_0326:
					num6 = num5;
					num = 7;
					break;
					IL_0086:
					num = 16;
					break;
					IL_0318:
					num2 = num4;
					num = 6;
					break;
					IL_016b:
					num = 0;
					break;
					IL_00e7:
					if (!s_compensationActive)
					{
						num = 8;
						break;
					}
					goto IL_011d;
					IL_011d:
					if (restoreTarget)
					{
						if (!hasValue)
						{
							num = 3;
							break;
						}
						goto IL_00cf;
					}
					goto IL_024f;
					IL_0128:
					num = 9;
					break;
					IL_00cf:
					num = 1;
					break;
					IL_024f:
					num = 5;
					break;
				}
			}
		}

		private static void TraceRecovery(string phase, string details, bool warning = false)
		{
			int num = 2;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					text = ZString.Format((string)("[FramePacingRecovery] {0} id={1} frame={2} logicalTarget={3} driverTarget={4} {5}"), (string)(phase), (s_recoveryAttemptId), (Time.frameCount), (FrameRateController.LogicalTargetFps), (Application.targetFrameRate), (string)(details));
					num = (warning ? 0 : 1);
					break;
				case 0:
					Log.LogWarning((string)(text));
					return;
				case 1:
					Log.LogInfo((string)(text));
					return;
				}
			}
		}
	}
}
