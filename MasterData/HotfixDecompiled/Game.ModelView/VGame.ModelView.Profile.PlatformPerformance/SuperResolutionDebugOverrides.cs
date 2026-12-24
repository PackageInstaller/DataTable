namespace VGame.ModelView.Profile.PlatformPerformance
{
	public static class SuperResolutionDebugOverrides
	{
		public static SGSR2Mode? ForcedSgsr2Mode { get; private set; }

		public static void ForceSgsr2Mode(SGSR2Mode mode)
		{
			SuperResolutionDebugOverrides.ForcedSgsr2Mode = (mode);
		}

		public static void ForceSgsr2TwoPass()
		{
			SuperResolutionDebugOverrides.ForcedSgsr2Mode = ((SGSR2Mode)(0));
		}

		public static void ForceSgsr2ThreePass()
		{
			SuperResolutionDebugOverrides.ForcedSgsr2Mode = ((SGSR2Mode)ExprUtility.Xor((-2097817526), (-2097817525)));
		}

		public static bool TryApplyForcedSgsr2Mode()
		{
			int num = 3;
			Camera camera = default;
			UniversalAdditionalCameraData universalAdditionalCameraData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				default:
					camera = UnityEngine.Rendering.Universal.RenderManager.GetCurrentCamera();
					num = ((!(UnityEngine.Object)(camera) == (UnityEngine.Object)(null)) ? 2 : 0);
					break;
				case 4:
					if (SuperResolutionDebugOverrides.ForcedSgsr2Mode.HasValue)
					{
						num = 1;
						break;
					}
					goto IL_0065;
				case 5:
					return (byte)(0) != 0;
				case 2:
					universalAdditionalCameraData = ((UnityEngine.Component)(camera)).GetComponent<UniversalAdditionalCameraData>();
					if (!(UnityEngine.Object)(universalAdditionalCameraData) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0065;
				case 1:
					{
						SuperResolutionDetailUtil.PrepareCameraForUpscaler((Camera)(camera), (UniversalAdditionalCameraData)(universalAdditionalCameraData), (((byte)(0))) != 0);
						universalAdditionalCameraData.allowSGSR2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						universalAdditionalCameraData.sgsr2Mode = SuperResolutionDebugOverrides.ForcedSgsr2Mode.Value;
						return (byte)(1) != 0;
					}
					IL_0065:
					num = 5;
					break;
				}
			}
		}

		public static void ClearSgsr2Mode()
		{
			SuperResolutionDebugOverrides.ForcedSgsr2Mode = (null);
		}
	}
}
