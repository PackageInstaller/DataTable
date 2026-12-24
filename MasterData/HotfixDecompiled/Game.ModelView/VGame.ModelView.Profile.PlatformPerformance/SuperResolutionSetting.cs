namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	[CreateAssetMenu(fileName = "SuperResolutionSetting", menuName = "性能分级配置文件/SuperResolutionSetting", order = 1)]
	public class SuperResolutionSetting : BattleCustomSetting<SuperResolutionSettingPair, SuperResolutionSettingData>
	{
		[Tooltip("iOS MetalFX Temporal 禁用规则，命中时战斗内改用 TAA，战斗外改用 SMAA_TAA（随配置热更）。\n格式：系统版本号（如 23A8330），或 机型@系统版本（如 iPad17,3@26.0）；各段都支持 * 后缀通配")]
		[SerializeField]
		private string[] _iosMetalFXTemporalDenyList;

		public override string showName
		{
			get
			{
				PerformanceType performanceType = (PerformanceType)6;
				return performanceType.ToString();
			}
		}

		public static bool IsUpscalerActive { get; private set; }

		public static int AdaptiveDownStep { get; private set; }

		public SuperResolutionSetting()
		{
			string[] array = new string[1];
			array[0] = "23A8330";
			_iosMetalFXTemporalDenyList = array;
			base..ctor();
			SuperResolutionSettingPair[] array2 = new SuperResolutionSettingPair[10];
			array2[ExprUtility.Multiply((-1691519837), (0))] = new SuperResolutionSettingPair
			{
				level = (PerformanceLevel)9,
				data = new SuperResolutionSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			array2[1] = new SuperResolutionSettingPair
			{
				level = (PerformanceLevel)8,
				data = new SuperResolutionSettingData((byte)(1) != 0)
			};
			array2[2] = new SuperResolutionSettingPair
			{
				level = (PerformanceLevel)7,
				data = new SuperResolutionSettingData((byte)(1) != 0)
			};
			array2[3] = new SuperResolutionSettingPair
			{
				level = (PerformanceLevel)6,
				data = new SuperResolutionSettingData((byte)(1) != 0)
			};
			array2[ExprUtility.Add((2018297415), (-2018297411))] = new SuperResolutionSettingPair
			{
				level = (PerformanceLevel)5,
				data = new SuperResolutionSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			array2[5] = new SuperResolutionSettingPair
			{
				level = (PerformanceLevel)ExprUtility.Add((2018297415), (-2018297411)),
				data = new SuperResolutionSettingData((byte)(1) != 0)
			};
			array2[6] = new SuperResolutionSettingPair
			{
				level = (PerformanceLevel)3,
				data = new SuperResolutionSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			array2[7] = new SuperResolutionSettingPair
			{
				level = (PerformanceLevel)2,
				data = new SuperResolutionSettingData((byte)(1) != 0)
			};
			array2[8] = new SuperResolutionSettingPair
			{
				level = (PerformanceLevel)(1),
				data = new SuperResolutionSettingData((byte)(1) != 0)
			};
			array2[9] = new SuperResolutionSettingPair
			{
				level = (PerformanceLevel)(0),
				data = new SuperResolutionSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			_settingPairs = array2;
		}

		public static void SetAdaptiveDownStep(int step)
		{
						goto __obf_state_1160_default;
			__obf_state_1160_2:
				PerformanceManager.ReApplyCustomSetting((PerformanceType)(6));
				return;
			__obf_state_1160_default:
				if (SuperResolutionSetting.AdaptiveDownStep == step)
				{
					return;
				}
				goto __obf_state_1160_1;
			__obf_state_1160_1:
				SuperResolutionSetting.AdaptiveDownStep = (step);
				if (SuperResolutionSetting.IsUpscalerActive)
				{
					goto __obf_state_1160_2;
				}
				return;


		}

		private static bool IsXeSSEnabled(UniversalAdditionalCameraData camData)
		{
			return (byte)(0) != 0;
		}

		private static bool IsDLSSEnabled(UniversalAdditionalCameraData camData)
		{
			return (byte)(0) != 0;
		}

		public unsafe override bool ApplyCustomSettingLevel(PerformanceLevel level)
		{
			int num = 21;
			Camera camera = default;
			object obj8 = default;
			object obj7 = default;
			int num7 = default;
			int num6 = default;
			object obj6 = default;
			UniversalAdditionalCameraData universalAdditionalCameraData = default;
			SuperResolutionSettingData superResolutionSettingData2 = default;
			PlatformKind platformKind = default;
			SuperResolutionType superResolutionType = default;
			SuperResolutionSettingData superResolutionSettingData = default;
			SuperResolutionType superResolutionType2 = default;
			string text2 = default;
			bool flag = default;
			TaaSettingData taaSettingData = default;
			TaaSettingData taaSettingData3 = default;
			int num5 = default;
			int num3 = default;
			object obj4 = default;
			object obj2 = default;
			object obj5 = default;
			object obj9 = default;
			object obj10 = default;
			while (true)
			{
				TaaSettingData taaSettingData2;
				object obj11;
				string text3;
				object obj;
				object obj3;
				int num2;
				int num4;
				string text;
				switch (num)
				{
				case 1:
					camera = UnityEngine.Rendering.Universal.RenderManager.GetCurrentCamera();
					num = ((!(UnityEngine.Object)(camera) == (UnityEngine.Object)(null)) ? 19 : 9);
					break;
				case 22:
					Log.LogInfo((string)(ZString.Format((string)(obj8), (string)(obj7), (SuperResolutionType)(num7), (SuperResolutionType)(num6), (string)(obj6), (GpuVendor)((int)SuperResolutionCapability.GetGpuVendor()), (GraphicsDeviceType)((int)SystemInfo.graphicsDeviceType), ((SuperResolutionSetting.IsXeSSEnabled((UniversalAdditionalCameraData)(universalAdditionalCameraData)) ? ((byte)1) : ((byte)0))) != 0, ((SuperResolutionSetting.IsUpscalerActive ? ((byte)1) : ((byte)0))) != 0, ((SuperResolutionSetting.IsDLSSEnabled((UniversalAdditionalCameraData)(universalAdditionalCameraData)) ? ((byte)1) : ((byte)0))) != 0)));
					if (SuperResolutionSetting.IsUpscalerActive)
					{
						num = 20;
						break;
					}
					goto IL_0278;
				case 28:
					if (((SuperResolutionSettingData*)((nint)(&superResolutionSettingData2)))->GetSuperResolutionType((PlatformKind)((int)platformKind)) == (SuperResolutionType)2)
					{
						num = 2;
						break;
					}
					goto IL_025c;
				case 25:
					PerformanceManager.ReApplyCustomSetting((PerformanceType)(ExprUtility.Xor((2145438344), (2145438343))));
					goto IL_042e;
				case 16:
					if (((CustomSetting<SuperResolutionSettingPair, SuperResolutionSettingData>)(this)).TryGetData((PerformanceLevel)(ExprUtility.Add((2018297415), (-2018297411))), out *(SuperResolutionSettingData*)((UIntPtr)(&superResolutionSettingData2))))
					{
						num = 28;
						break;
					}
					goto IL_025c;
				case 19:
					universalAdditionalCameraData = ((Camera)(camera)).GetUniversalAdditionalCameraData();
					platformKind = PlatformKindUtil.Current;
					superResolutionType = ((SuperResolutionSettingData*)((nint)(&superResolutionSettingData)))->GetSuperResolutionType((PlatformKind)((int)platformKind));
					((SuperResolutionSettingData*)((nint)(&superResolutionSettingData)))->InitializePlatformSettings();
					superResolutionType2 = SuperResolutionResolver.ApplyWithFallback((SuperResolutionType)((int)superResolutionType), (Camera)(camera), (UniversalAdditionalCameraData)(universalAdditionalCameraData), (SuperResolutionResolver.ApplyPrimitiveDelegate)(new SuperResolutionResolver.ApplyPrimitiveDelegate(ApplyPrimitive)), in *(SuperResolutionDetailData*)((UIntPtr)(&superResolutionSettingData.detailSettings)), out *(string*)((UIntPtr)(&text2)));
					flag = SuperResolutionSetting.IsUpscalerActive;
					SuperResolutionSetting.IsUpscalerActive = (((superResolutionType2 == (SuperResolutionType)(0)) ? ((byte)1) : ((byte)0))) != 0;
					if (((SuperResolutionSetting.IsUpscalerActive ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) & flag)
					{
						num = 26;
						break;
					}
					goto IL_047a;
				case 6:
					taaSettingData2 = TaaSettingData.Create();
					goto IL_0516;
				case 15:
					if (SuperResolutionSetting.IsUpscalerActive)
					{
						num = 4;
						break;
					}
					goto IL_0414;
				case 10:
					taaSettingData = taaSettingData3;
					if (superResolutionType == SuperResolutionType.SuperResolution)
					{
						num = 0;
						break;
					}
					goto IL_0310;
				case 0:
					if (superResolutionType2 == (SuperResolutionType)2)
					{
						num = 16;
						break;
					}
					goto IL_0310;
				case 4:
					RenderScaleSetting.SetAdaptiveLodFactor((1908845755));
					goto IL_0414;
				case 11:
				{
					string text4 = ((UnityEngine.Object)(camera)).name;
					SuperResolutionType superResolutionType3 = superResolutionType;
					SuperResolutionType superResolutionType4 = superResolutionType2;
					if (!string.IsNullOrEmpty(text2))
					{
						num5 = (int)superResolutionType4;
						num3 = (int)superResolutionType3;
						obj4 = text4;
						obj2 = "<Color=red>超分设置1：</Color>cam={0} requested={1} actual=<Color=red>{2}</Color> upscaler={3} gpuVendor={4} gfx={5} DLSS={8} XeSS={6} detail={7}";
						num = 7;
					}
					else
					{
						num5 = (int)superResolutionType4;
						num3 = (int)superResolutionType3;
						obj4 = text4;
						obj2 = "<Color=red>超分设置1：</Color>cam={0} requested={1} actual=<Color=red>{2}</Color> upscaler={3} gpuVendor={4} gfx={5} DLSS={8} XeSS={6} detail={7}";
						num = 12;
					}
					break;
				}
				case 3:
					obj11 = obj5;
					text3 = "None";
					goto IL_057e;
				default:
					Log.LogInfo((string)(SuperResolutionCapability.DumpInfo()));
					SuperResolutionDetailUtil.SyncMetalFXTemporalDenyList((_iosMetalFXTemporalDenyList));
					num = (((CustomSetting<SuperResolutionSettingPair, SuperResolutionSettingData>)(this)).TryGetData((PerformanceLevel)((int)level), out *(SuperResolutionSettingData*)((UIntPtr)(&superResolutionSettingData))) ? 1 : 13);
					break;
				case 23:
					if (SuperResolutionSetting.IsUpscalerActive != flag)
					{
						num = 25;
						break;
					}
					goto IL_042e;
				case 9:
					Log.LogError((string)("[SuperResolutionSetting] Main Camera is null"));
					return (byte)(0) != 0;
				case 8:
					obj11 = obj5;
					text3 = text2;
					goto IL_057e;
				case 26:
					PerformanceManager.ReApplyCustomSetting((PerformanceType)(7));
					goto IL_047a;
				case 5:
					Log.LogInfo((string)(ZString.Format((string)(obj9), (string)(obj10))));
					goto IL_0278;
				case 24:
					if (SuperResolutionSettingData.IsTaaBased((SuperResolutionType)((int)superResolutionType2)))
					{
						num = 17;
						break;
					}
					goto IL_0328;
				case 2:
					taaSettingData = superResolutionSettingData2.taaSettings;
					goto IL_0310;
				case 18:
					SuperResolutionSetting.ApplyTaaSettings((UniversalAdditionalCameraData)(universalAdditionalCameraData), in *(TaaSettingData*)((UIntPtr)(&taaSettingData)));
					goto IL_0328;
				case 17:
					if (SuperResolutionSettingData.IsTaaBased((SuperResolutionType)((int)superResolutionType)))
					{
						taaSettingData2 = superResolutionSettingData.taaSettings;
						goto IL_0516;
					}
					num = 6;
					break;
				case 7:
					obj = obj2;
					obj3 = obj4;
					num2 = num3;
					num4 = num5;
					text = text2;
					goto IL_054c;
				case 20:
					if (!string.IsNullOrEmpty(text2))
					{
						obj5 = "超分类型：<Color=red>{0}</Color>";
						num = 8;
					}
					else
					{
						obj5 = "超分类型：<Color=red>{0}</Color>";
						num = 3;
					}
					break;
				case 13:
					Log.LogWarning((string)("[SuperResolutionSetting] 未找到 level={0} 对应的配置"), (PerformanceLevel)((int)level));
					return (byte)(0) != 0;
				case 12:
					obj = obj2;
					obj3 = obj4;
					num2 = num3;
					num4 = num5;
					text = "None";
					goto IL_054c;
				case 27:
					taaSettingData.quality = new OverridableTaaQuality((TaaQualityLevel)(1));
					goto IL_0310;
				case 14:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0414:
					num = 24;
					break;
					IL_054c:
					obj6 = text;
					num6 = num4;
					num7 = num2;
					obj7 = obj3;
					obj8 = obj;
					num = 22;
					break;
					IL_0516:
					taaSettingData3 = taaSettingData2;
					num = 10;
					break;
					IL_0328:
					num = 11;
					break;
					IL_047a:
					num = 23;
					break;
					IL_057e:
					obj10 = text3;
					obj9 = obj11;
					num = 5;
					break;
					IL_042e:
					num = 15;
					break;
					IL_0278:
					num = 14;
					break;
					IL_0310:
					num = 18;
					break;
					IL_025c:
					num = 27;
					break;
				}
			}
		}

		internal static bool ApplyPrimitive(SuperResolutionType type, Camera cam, UniversalAdditionalCameraData camData)
		{
			int num = 8;
			while (true)
			{
				switch (num)
				{
				case 6:
					return SuperResolutionSetting.TryApplyMsaa((SuperResolutionType)(3), (Camera)(cam), (UniversalAdditionalCameraData)(camData), (8), (MsaaQuality)(8));
				case 2:
					return SuperResolutionSetting.TryApplyMsaa((SuperResolutionType)(4), (Camera)(cam), (UniversalAdditionalCameraData)(camData), (ExprUtility.Add((2018297415), (-2018297411))), (MsaaQuality)(4));
				default:
					num = (type - ExprUtility.Xor((-2097817526), (-2097817525))) switch
					{
						SuperResolutionType.MSAA8x => 2, 
						SuperResolutionType.MSAA4x => 5, 
						SuperResolutionType.SuperResolution => 0, 
						SuperResolutionType.SMAA_TAA => 7, 
						SuperResolutionType.TAA => 6, 
						_ => 4, 
					};
					break;
				case 3:
					((Camera)(cam)).RefreshMSAA((MsaaQuality)(1));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					((UniversalAdditionalCameraData)(camData)).antialiasing = (AntialiasingMode)(3);
					goto IL_01dc;
				case 0:
					SuperResolutionDetailUtil.DisableAllUpscalers((UniversalAdditionalCameraData)(camData));
					((Camera)(cam)).RefreshFXAA((AntialiasingMode)(2));
					((Camera)(cam)).RefreshMSAA((MsaaQuality)(1));
					return (byte)(1) != 0;
				case 5:
					SuperResolutionDetailUtil.DisableAllUpscalers((UniversalAdditionalCameraData)(camData));
					((Camera)(cam)).RefreshFXAA((AntialiasingMode)(1));
					((Camera)(cam)).RefreshMSAA((MsaaQuality)(1));
					return (byte)(1) != 0;
				case 7:
					SuperResolutionDetailUtil.DisableAllUpscalers((UniversalAdditionalCameraData)(camData));
					if ((UnityEngine.Object)(camData) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_01dc;
				case 4:
					{
						SuperResolutionDetailUtil.DisableAllUpscalers((UniversalAdditionalCameraData)(camData));
						((Camera)(cam)).RefreshFXAA((AntialiasingMode)(0));
						((Camera)(cam)).allowMSAA = (((byte)(0))) != 0;
						((Camera)(cam)).RefreshMSAA((MsaaQuality)(1));
						return (byte)(1) != 0;
					}
					IL_01dc:
					num = 3;
					break;
				}
			}
		}

		private static bool TryApplyMsaa(SuperResolutionType type, Camera cam, UniversalAdditionalCameraData camData, int sampleCount, MsaaQuality quality)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.LogWarning((string)("[SuperResolutionSetting] {0} unsupported, fallback to SMAA_TAA. gpu={1} multisampledTextures={2}"), (SuperResolutionType)((int)type), (string)(SystemInfo.graphicsDeviceName), (SystemInfo.supportsMultisampledTextures));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = (SuperResolutionSetting.IsMsaaUsable((UniversalAdditionalCameraData)(camData), (sampleCount)) ? 2 : 1);
					break;
				case 2:
					SuperResolutionDetailUtil.DisableAllUpscalers((UniversalAdditionalCameraData)(camData));
					((Camera)(cam)).RefreshFXAA((AntialiasingMode)(ExprUtility.Multiply((-1691519837), (0))));
					((Camera)(cam)).RefreshMSAA((MsaaQuality)((int)quality));
					return (byte)(1) != 0;
				}
			}
		}

		private static bool IsMsaaUsable(UniversalAdditionalCameraData camData, int sampleCount)
		{
			int num = 1;
			ScriptableRenderer scriptableRenderer = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((!SuperResolutionCapability.IsMSAASupported((sampleCount))) ? 8 : 7);
					break;
				case 2:
					return ((ScriptableRenderer.RenderingFeatures)(((ScriptableRenderer)(scriptableRenderer)).supportedRenderingFeatures)).msaa;
				case 7:
					num = ((UnityEngine.Object)(camData) == (UnityEngine.Object)(null) ? 5 : 4);
					break;
				default:
					num = ((!DeviceProfileManager.IsMSAAKnownProblematicGPU()) ? 6 : 0);
					break;
				case 8:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					scriptableRenderer = ((UniversalAdditionalCameraData)(camData)).scriptableRenderer;
					num = ((scriptableRenderer != null) ? 2 : 3);
					break;
				case 3:
					return (byte)(1) != 0;
				}
			}
		}

		private unsafe static void ApplyTaaSettings(UniversalAdditionalCameraData camData, in TaaSettingData src)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(camData) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
				{
					PlatformKind platformKind = PlatformKindUtil.Current;
					TaaSettingsBridge taaSettingsBridge = default;
					OverridableTaaQuality quality = src.quality;
					taaSettingsBridge.quality = (int)((OverridableTaaQuality*)((nint)(&quality)))->Resolve((PlatformKind)((int)platformKind));
					OverridableFloat overridableFloat = src.frameInfluence;
					taaSettingsBridge.frameInfluence = ((OverridableFloat*)((nint)(&overridableFloat)))->Resolve((PlatformKind)((int)platformKind));
					overridableFloat = src.jitterScale;
					taaSettingsBridge.jitterScale = ((OverridableFloat*)((nint)(&overridableFloat)))->Resolve((PlatformKind)((int)platformKind));
					overridableFloat = src.mipBias;
					taaSettingsBridge.mipBias = ((OverridableFloat*)((nint)(&overridableFloat)))->Resolve((PlatformKind)((int)platformKind));
					overridableFloat = src.varianceClampScale;
					taaSettingsBridge.varianceClampScale = ((OverridableFloat*)((nint)(&overridableFloat)))->Resolve((PlatformKind)((int)platformKind));
					overridableFloat = src.contrastAdaptiveSharpening;
					taaSettingsBridge.contrastAdaptiveSharpening = ((OverridableFloat*)((nint)(&overridableFloat)))->Resolve((PlatformKind)((int)platformKind));
					TaaSettingsBridge taaSettingsBridge2 = taaSettingsBridge;
					URPPostProcessRuntimeSwitches.ApplyTaaSettings((UniversalAdditionalCameraData)(camData), in *(TaaSettingsBridge*)((UIntPtr)(&taaSettingsBridge2)));
					return;
				}
				}
				num = 0;
			}
		}

		public unsafe bool TryGetCurrentTaaQuality(out TaaQualityLevel quality)
		{
			int num = 2;
			PerformanceLevel performanceLevel = default;
			SuperResolutionSettingData superResolutionSettingData = default;
			while (true)
			{
				switch (num)
				{
				default:
					quality = (TaaQualityLevel)3;
					num = ((!PerformanceManager.GetCurrentLevel((PerformanceType)(6), out *(PerformanceLevel*)((UIntPtr)(&performanceLevel)))) ? 0 : 4);
					break;
				case 4:
					num = ((!((CustomSetting<SuperResolutionSettingPair, SuperResolutionSettingData>)(this)).TryGetData((PerformanceLevel)((int)performanceLevel), out *(SuperResolutionSettingData*)((UIntPtr)(&superResolutionSettingData)))) ? 3 : 1);
					break;
				case 0:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
					quality = ((OverridableTaaQuality*)((nint)(&superResolutionSettingData.taaSettings.quality)))->Resolve();
					return (byte)(1) != 0;
				}
			}
		}

		public unsafe bool SetCurrentTaaQualityAndApply(TaaQualityLevel quality)
		{
			int num = 1;
			Camera camera = default;
			int num2 = default;
			SuperResolutionSettingPair[] array = default;
			bool result = default;
			bool flag = default;
			PerformanceLevel performanceLevel = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (URPPostProcessRuntimeSwitches.TrySetTaaQuality((UniversalAdditionalCameraData)(((Camera)(camera)).GetUniversalAdditionalCameraData()), ((int)quality)))
					{
						num = 4;
						continue;
					}
					goto IL_01b2;
				case 5:
					if (num2 >= array.Length)
					{
						goto IL_017e;
					}
					num = 2;
					continue;
				case 7:
				{
					SuperResolutionSettingPair superResolutionSettingPair = array[num2];
					superResolutionSettingPair.data.taaSettings.quality.value = quality;
					array[num2] = superResolutionSettingPair;
					((CustomSetting)(this)).ClearDetailCache();
					result = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_017e;
				}
				case 9:
					camera = UnityEngine.Rendering.Universal.RenderManager.GetCurrentCamera();
					if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					goto IL_01b2;
				case 3:
					num2 += 1;
					goto IL_0068;
				case 2:
					num = ((array[num2].level == performanceLevel) ? 7 : 3);
					continue;
				case 8:
					array = ((BattleCustomSetting<SuperResolutionSettingPair, SuperResolutionSettingData>)(this)).GetActivePairs();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0068;
				case 6:
					QualityDetailOverride.SaveOverride((CustomSetting)(this));
					break;
				case 4:
					result = (byte)(1) != 0;
					goto IL_01b2;
				default:
					{
						QualityDetailOverride.RememberOriginal((CustomSetting)(this));
						result = (byte)(0) != 0;
						flag = (byte)(0) != 0;
						if (PerformanceManager.GetCurrentLevel((PerformanceType)(6), out *(PerformanceLevel*)((UIntPtr)(&performanceLevel))))
						{
							num = 8;
							continue;
						}
						goto IL_017e;
					}
					IL_017e:
					num = 9;
					continue;
					IL_01b2:
					if (flag)
					{
						num = 6;
						continue;
					}
					break;
					IL_0068:
					num = 5;
					continue;
				}
				break;
			}
			return result;
		}
	}
}
