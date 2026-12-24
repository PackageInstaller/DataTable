namespace VGame.ModelView.Profile.PlatformPerformance
{
	internal sealed class SGSR2SuperResolutionAlgorithm : SuperResolutionAlgorithmBase
	{
		private static readonly SuperResolutionAlgorithmMetadata MetadataDefinition;

		public override SuperResolutionAlgorithmId Id => (SuperResolutionAlgorithmId)2;

		public override string Name => "SGSR2";

		public override int Priority => 100;

		public override SuperResolutionAlgorithmMetadata Metadata => MetadataDefinition;

		public override bool IsEnvironmentSupported(out SuperResolutionFailureReason reason)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = (SuperResolutionCapability.IsSGSRSupported() ? 1 : 0);
					break;
				case 1:
					reason = (SuperResolutionFailureReason)ExprUtility.Multiply((-1691519837), (0));
					return (byte)(1) != 0;
				case 0:
					reason = (SuperResolutionFailureReason)(4);
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool TryActivate(Camera camera, UniversalAdditionalCameraData cameraData, in SuperResolutionDetailData detail, out SuperResolutionFailureReason reason)
		{
			int num = 11;
			SGSR2Mode? sGSR2Mode = default;
			UniversalAdditionalCameraData universalAdditionalCameraData2 = default;
			UniversalAdditionalCameraData universalAdditionalCameraData3 = default;
			UniversalAdditionalCameraData universalAdditionalCameraData5 = default;
			int sgsr2Mode = default;
			UpscalerQualityParams upscalerQualityParams = default;
			while (true)
			{
				UpscalerQualityParams sgsr;
				UniversalAdditionalCameraData universalAdditionalCameraData4;
				int num2;
				switch (num)
				{
				case 9:
					if ((UnityEngine.Object)(cameraData) == (UnityEngine.Object)(null))
					{
						goto IL_0054;
					}
					num = 8;
					break;
				case 8:
					SuperResolutionDetailUtil.PrepareCameraForUpscaler((Camera)(camera), (UniversalAdditionalCameraData)(cameraData), (((byte)(0))) != 0);
					cameraData.allowSGSR2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					cameraData.sgsr2EnablePixelLock = (byte)(1) != 0;
					cameraData.sgsr2EnableSharpening = (byte)(1) != 0;
					cameraData.sgsr2Sharpness = 231660839;
					sGSR2Mode = SuperResolutionDebugOverrides.ForcedSgsr2Mode;
					if (!sGSR2Mode.HasValue)
					{
						universalAdditionalCameraData2 = cameraData;
						num = 10;
					}
					else
					{
						universalAdditionalCameraData2 = cameraData;
						num = 1;
					}
					break;
				case 5:
					sgsr = detail.android.sgsr2;
					goto IL_01ed;
				case 7:
					reason = (SuperResolutionFailureReason)5;
					return (byte)(0) != 0;
				case 4:
					universalAdditionalCameraData4 = universalAdditionalCameraData3;
					num2 = 1;
					goto IL_01de;
				case 1:
					universalAdditionalCameraData4 = universalAdditionalCameraData2;
					num2 = (int)sGSR2Mode.GetValueOrDefault();
					goto IL_01de;
				case 0:
					sgsr = detail.pc.sgsr2;
					goto IL_01ed;
				case 2:
					universalAdditionalCameraData5.sgsr2Mode = (SGSR2Mode)sgsr2Mode;
					num = ((PlatformKindUtil.Current == PlatformKind.PC) ? 0 : 5);
					break;
				default:
					if (!(UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_0054;
				case 3:
					universalAdditionalCameraData4 = universalAdditionalCameraData3;
					num2 = 0;
					goto IL_01de;
				case 10:
				{
					UniversalAdditionalCameraData universalAdditionalCameraData = universalAdditionalCameraData2;
					if (!SystemInfo.supportsComputeShaders)
					{
						universalAdditionalCameraData3 = universalAdditionalCameraData;
						num = 3;
					}
					else
					{
						universalAdditionalCameraData3 = universalAdditionalCameraData;
						num = 4;
					}
					break;
				}
				case 6:
					{
						SuperResolutionQualityScaleLevel superResolutionQualityScaleLevel = SuperResolutionDetailUtil.StepDownQuality((SuperResolutionQualityScaleLevel)((int)upscalerQualityParams.quality), (SuperResolutionSetting.AdaptiveDownStep));
						cameraData.sgsr2QualityScale = SuperResolutionDetailUtil.GetSGSR2QualityScale((SuperResolutionQualityScaleLevel)((int)superResolutionQualityScaleLevel));
						SuperResolutionDetailUtil.ApplyRenderScale((1908845755), (1908845755));
						reason = (SuperResolutionFailureReason)(0);
						return (byte)(1) != 0;
					}
					IL_01ed:
					upscalerQualityParams = sgsr;
					num = 6;
					break;
					IL_0054:
					num = 7;
					break;
					IL_01de:
					sgsr2Mode = num2;
					universalAdditionalCameraData5 = universalAdditionalCameraData4;
					num = 2;
					break;
				}
			}
		}

		public override void Deactivate(UniversalAdditionalCameraData cameraDataOwner)
		{
			SuperResolutionDetailUtil.DisableAllUpscalers((UniversalAdditionalCameraData)(cameraDataOwner));
		}

		static SGSR2SuperResolutionAlgorithm()
		{
			int id = 2;
			int inspectorOrder = ExprUtility.Multiply((-875938825), (1760768908));
			SuperResolutionDetailBinding[] array = new SuperResolutionDetailBinding[1];
			array[0] = new SuperResolutionDetailBinding((SuperResolutionPlatformMask)2, "android.sgsr2", (SuperResolutionEditorValueKind)2);
			MetadataDefinition = new SuperResolutionAlgorithmMetadata((SuperResolutionAlgorithmId)id, "SGSR2 (Android)", inspectorOrder, new SuperResolutionDetailBindingList(array, 1));
		}
	}
}
