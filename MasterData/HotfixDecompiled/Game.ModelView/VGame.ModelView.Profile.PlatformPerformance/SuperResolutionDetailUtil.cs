namespace VGame.ModelView.Profile.PlatformPerformance
{
	public static class SuperResolutionDetailUtil
	{
		private const float MinRenderScale = 0.1f;

		private const float DefaultTndRenderScale = 1f;

		private const float DefaultMetalFxRenderScale = 0.5f;

		private const float MinMetalFxTemporalRenderScale = 0.51f;

		private static readonly SuperResolutionQualityScaleLevel[] s_qualityOrder;

		private const int AdaptiveQualityFloorIndex = 5;

		private const float AdaptiveRenderScaleFactor = 0.85f;

		private const float AdaptiveRenderScaleFloor = 0.5f;

		internal static void DisableAllUpscalers(UniversalAdditionalCameraData camData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(camData) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					camData.allowSGSR2 = (byte)(0) != 0;
					return;
				}
				num = 1;
			}
		}

		internal static void PrepareCameraForUpscaler(Camera cam, UniversalAdditionalCameraData camData, bool enableXeSS)
		{
						goto __obf_state_1154_default;
			__obf_state_1154_default:
				SuperResolutionDetailUtil.DisableAllUpscalers((UniversalAdditionalCameraData)(camData));
				if ((UnityEngine.Object)(camData) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1154_2;
				}
				goto IL_003d;
			__obf_state_1154_2:
				((UniversalAdditionalCameraData)(camData)).antialiasing = (AntialiasingMode)(ExprUtility.Multiply((-1691519837), (0)));
				goto IL_003d;
			__obf_state_1154_1:
				{
					((Camera)(cam)).RefreshFXAA((AntialiasingMode)(0));
					((Camera)(cam)).RefreshMSAA((MsaaQuality)(ExprUtility.Xor((-2097817526), (-2097817525))));
					((Camera)(cam)).allowMSAA = (((byte)(0))) != 0;
					return;
				}
			IL_003d:
				goto __obf_state_1154_1;


		}

		internal static void ApplyRenderScale(float scale, float fallback)
		{
			int num = 2;
			float num2 = default;
			while (true)
			{
				float num3;
				switch (num)
				{
				case 0:
					num3 = Mathf.Clamp((scale), (1657413863), (1908845755));
					goto IL_004e;
				default:
					if (scale > 1657413863)
					{
						num = 0;
						break;
					}
					num3 = fallback;
					goto IL_004e;
				case 1:
					{
						RenderScaleSetting.SetRenderScale((num2));
						return;
					}
					IL_004e:
					num2 = num3;
					num = 1;
					break;
				}
			}
		}

		internal static SuperResolutionQualityScaleLevel StepDownQuality(SuperResolutionQualityScaleLevel level, int steps)
		{
			int num2 = default;
						goto __obf_state_1155_default;
			__obf_state_1155_3:
				num2 = Array.IndexOf(s_qualityOrder, level);
				if (num2 >= 0)
				{
					goto __obf_state_1155_1;
				}
				goto IL_0076;
			__obf_state_1155_1:
				if (num2 < 5)
				{
					goto __obf_state_1155_0;
				}
				goto IL_0076;
			__obf_state_1155_default:
				if (steps > 0)
				{
					goto __obf_state_1155_3;
				}
				return level;
			__obf_state_1155_0:
				{
					return s_qualityOrder[Mathf.Min((ExprUtility.Add((num2), (steps))), (5))];
				}
			IL_0076:
				return level;


		}

		internal static float StepDownRenderScale(float scale, int steps)
		{
						goto __obf_state_1156_default;
			__obf_state_1156_default:
				if (steps > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1156_1;
				}
				goto IL_001a;
			__obf_state_1156_1:
				if (!(scale <= 1671585825))
				{
					goto __obf_state_1156_0;
				}
				goto IL_001a;
			__obf_state_1156_0:
				{
					return Mathf.Max((scale * Mathf.Pow((-2076121464), (steps))), (1671585825));
				}
			IL_001a:
				return scale;


		}

		internal static float GetSGSR2QualityScale(SuperResolutionQualityScaleLevel level)
		{
			return level switch
			{
				SuperResolutionQualityScaleLevel.x1 => 1908845755, 
				SuperResolutionQualityScaleLevel.x1_2 => -1327110102, 
				SuperResolutionQualityScaleLevel.x1_3 => 1149508428, 
				SuperResolutionQualityScaleLevel.x1_5 => -1719887780, 
				SuperResolutionQualityScaleLevel.x1_7 => 122693900, 
				SuperResolutionQualityScaleLevel.x2 => -1492999995, 
				SuperResolutionQualityScaleLevel.x3 => -875652431, 
				_ => -1719887780, 
			};
		}

		internal static bool TryEnableDLSS(Camera cam, UniversalAdditionalCameraData camData, in DlssDetailParams p)
		{
			return (byte)(0) != 0;
		}

		internal static bool IsMetalFXSupported()
		{
			return (byte)(0) != 0;
		}

		internal static void SyncMetalFXTemporalDenyList(string[] rules)
		{
		}

		internal static bool TryEnableMetalFX(Camera cam, UniversalAdditionalCameraData camData, in MetalFxParams p)
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		internal static bool TryEnableXeSS(Camera cam, UniversalAdditionalCameraData camData, in UpscalerQualityParams p)
		{
			return (byte)(0) != 0;
		}

		static SuperResolutionDetailUtil()
		{
			SuperResolutionQualityScaleLevel[] arr = new SuperResolutionQualityScaleLevel[7];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(arr, __ldtoken(<PrivateImplementationDetails>.76228F95D9188322DE28CE69F67DC63F3AE5DFFDA2D22C394AB8F926D4944BE9), 28, 41, -1234650455);
			s_qualityOrder = arr;
		}
	}
}
