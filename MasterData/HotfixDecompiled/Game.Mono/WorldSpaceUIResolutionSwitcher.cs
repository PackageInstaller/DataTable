[DisallowMultipleComponent]
public sealed class WorldSpaceUIResolutionSwitcher : MonoBehaviour
{
	private readonly struct SettingsSnapshot(Camera camera, UniversalAdditionalCameraData data, UniversalRenderPipelineAsset asset)
	{
		public readonly Camera Camera = camera;

		public readonly UniversalAdditionalCameraData Data = data;

		public readonly UniversalRenderPipelineAsset Asset = asset;

		public readonly AntialiasingMode Antialiasing = ((UniversalAdditionalCameraData)(data)).antialiasing;

		public readonly AntialiasingQuality Quality = ((UniversalAdditionalCameraData)(data)).antialiasingQuality;

		public readonly bool AllowMSAA = ((Camera)(camera)).allowMSAA;

		public readonly bool PostProcessing = ((UniversalAdditionalCameraData)(data)).renderPostProcessing;

		public readonly float RenderScale = ((UniversalRenderPipelineAsset)(asset)).renderScale;

		public readonly UpscalingFilterSelection Filter = ((UniversalRenderPipelineAsset)(asset)).upscalingFilter;

		public readonly bool AllowSGSR2 = data.allowSGSR2;
	}

	private static WorldSpaceUIResolutionSwitcher s_Active;

	private static SettingsSnapshot s_Original;

	private void OnEnable()
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				if (!Application.isPlaying)
				{
					return;
				}
				break;
			case 1:
				s_Active = this;
				WorldSpaceUIResolutionSwitcher.RefreshCamera();
				return;
			}
			num = 1;
		}
	}

	private void OnDisable()
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			default:
				if ((UnityEngine.Object)(s_Active) != (UnityEngine.Object)(this))
				{
					return;
				}
				break;
			case 0:
				s_Active = null;
				WorldSpaceUIResolutionSwitcher.ResetHistory((UniversalAdditionalCameraData)(WorldSpaceUIResolutionSwitcher.Restore()));
				return;
			}
			num = 0;
		}
	}

	private void LateUpdate()
	{
		switch (0)
		{
		}
		if ((object)s_Active == this)
		{
			WorldSpaceUIResolutionSwitcher.RefreshCamera();
		}
	}

	private static void RefreshCamera()
	{
		Camera camera = default;
		UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
				goto __obf_state_0_default;
		__obf_state_0_default:
			camera = UnityEngine.Rendering.Universal.RenderManager.GetCurrentCamera();
			universalRenderPipelineAsset = UniversalRenderPipeline.asset;
			if ((UnityEngine.Object)(s_Original.Data) != (UnityEngine.Object)(null))
			{
				goto __obf_state_0_0;
			}
			goto IL_0084;
		__obf_state_0_0:
			if ((object)s_Original.Camera == camera)
			{
				goto __obf_state_0_1;
			}
			goto IL_0084;
		__obf_state_0_1:
			if ((object)s_Original.Asset == universalRenderPipelineAsset)
			{
				return;
			}
			goto IL_0084;
		__obf_state_0_2:
			{
				UniversalAdditionalCameraData universalAdditionalCameraData = WorldSpaceUIResolutionSwitcher.Restore();
				WorldSpaceUIResolutionSwitcher.Apply((Camera)(camera), (UniversalRenderPipelineAsset)(universalRenderPipelineAsset));
				WorldSpaceUIResolutionSwitcher.ResetHistory((UniversalAdditionalCameraData)(universalAdditionalCameraData));
				return;
			}
		IL_0084:
			goto __obf_state_0_2;


	}

	private unsafe static void Apply(Camera camera, UniversalRenderPipelineAsset asset)
	{
		UniversalAdditionalCameraData universalAdditionalCameraData2 = default;
				goto __obf_state_1_default;
		__obf_state_1_2:
			if (((Camera)(camera)).cameraType != (CameraType)ExprUtility.Xor((-2097817526), (-2097817525)))
			{
				return;
			}
			goto __obf_state_1_1;
		__obf_state_1_default:
			if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
			{
				return;
			}
			goto __obf_state_1_0;
		__obf_state_1_0:
			if ((UnityEngine.Object)(asset) == (UnityEngine.Object)(null))
			{
				return;
			}
			goto __obf_state_1_2;
		__obf_state_1_1:
			if (!((UnityEngine.Component)(camera)).TryGetComponent(out *(UniversalAdditionalCameraData*)((UIntPtr)(&universalAdditionalCameraData2))))
			{
				return;
			}
			goto __obf_state_1_4;
		__obf_state_1_6:
			s_Original = new SettingsSnapshot(camera, universalAdditionalCameraData2, asset);
			((Camera)(camera)).allowMSAA = (((byte)(0))) != 0;
			((UniversalAdditionalCameraData)(universalAdditionalCameraData2)).renderPostProcessing = (((byte)(1))) != 0;
			WorldSpaceUIResolutionSwitcher.SetAntialiasing((UniversalAdditionalCameraData)(universalAdditionalCameraData2), (AntialiasingMode)(2), (((byte)(1))) != 0);
			((UniversalAdditionalCameraData)(universalAdditionalCameraData2)).antialiasingQuality = (AntialiasingQuality)(1);
			((UniversalRenderPipelineAsset)(asset)).renderScale = (1908845755);
			if (((UniversalRenderPipelineAsset)(asset)).upscalingFilter == (UpscalingFilterSelection)3)
			{
				goto __obf_state_1_5;
			}
			goto IL_016e;
		__obf_state_1_5:
			((UniversalRenderPipelineAsset)(asset)).upscalingFilter = (UpscalingFilterSelection)(1);
			goto IL_016e;
		__obf_state_1_4:
			if (((UniversalAdditionalCameraData)(universalAdditionalCameraData2)).renderType != CameraRenderType.Base)
			{
				return;
			}
			goto __obf_state_1_6;
		__obf_state_1_3:
			{
				UniversalAdditionalCameraData universalAdditionalCameraData = universalAdditionalCameraData2;
				SettingsSnapshot settingsSnapshot = default;
				WorldSpaceUIResolutionSwitcher.SetUpscalers((UniversalAdditionalCameraData)(universalAdditionalCameraData), in *(WorldSpaceUIResolutionSwitcher.SettingsSnapshot*)((UIntPtr)(&settingsSnapshot)));
				return;
			}
		IL_016e:
			goto __obf_state_1_3;


	}

	private static void SetAntialiasing(UniversalAdditionalCameraData data, AntialiasingMode mode, bool onlySMAA)
	{
		int num = 1;
		UniversalAdditionalCameraData universalAdditionalCameraData3 = default;
		UniversalAdditionalCameraData universalAdditionalCameraData = default;
		int num2 = default;
		while (true)
		{
			UniversalAdditionalCameraData universalAdditionalCameraData2;
			int num3;
			switch (num)
			{
			case 0:
				universalAdditionalCameraData2 = universalAdditionalCameraData3;
				num3 = -2;
				goto IL_0054;
			case 2:
				universalAdditionalCameraData2 = universalAdditionalCameraData3;
				num3 = -1;
				goto IL_0054;
			case 3:
				{
					((UniversalAdditionalCameraData)(universalAdditionalCameraData)).antialiasing = (AntialiasingMode)(num2);
					((UniversalAdditionalCameraData)(data)).antialiasing = (AntialiasingMode)((int)mode);
					return;
				}
				IL_0054:
				num2 = num3;
				universalAdditionalCameraData = universalAdditionalCameraData2;
				num = 3;
				continue;
			}
			if (!onlySMAA)
			{
				universalAdditionalCameraData3 = data;
				num = 0;
			}
			else
			{
				universalAdditionalCameraData3 = data;
				num = 2;
			}
		}
	}

	private unsafe static UniversalAdditionalCameraData Restore()
	{
		SettingsSnapshot settingsSnapshot = default;
				goto __obf_state_2_default;
		__obf_state_2_2:
			((UniversalAdditionalCameraData)(settingsSnapshot.Data)).renderPostProcessing = ((settingsSnapshot.PostProcessing ? ((byte)1) : ((byte)0))) != 0;
			((UniversalAdditionalCameraData)(settingsSnapshot.Data)).antialiasingQuality = (AntialiasingQuality)((int)settingsSnapshot.Quality);
			goto IL_00fd;
		__obf_state_2_1:
			((UniversalRenderPipelineAsset)(settingsSnapshot.Asset)).renderScale = (settingsSnapshot.RenderScale);
			((UniversalRenderPipelineAsset)(settingsSnapshot.Asset)).upscalingFilter = (UpscalingFilterSelection)((int)settingsSnapshot.Filter);
			goto IL_00f2;
		__obf_state_2_5:
			WorldSpaceUIResolutionSwitcher.SetAntialiasing((UniversalAdditionalCameraData)(settingsSnapshot.Data), (AntialiasingMode)((int)settingsSnapshot.Antialiasing), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			if ((UnityEngine.Object)(settingsSnapshot.Data) != (UnityEngine.Object)(null))
			{
				goto __obf_state_2_2;
			}
			goto IL_00fd;
		__obf_state_2_6:
			if ((UnityEngine.Object)(settingsSnapshot.Camera) != (UnityEngine.Object)(null))
			{
				goto __obf_state_2_4;
			}
			goto IL_00dc;
		__obf_state_2_4:
			((Camera)(settingsSnapshot.Camera)).allowMSAA = ((settingsSnapshot.AllowMSAA ? ((byte)1) : ((byte)0))) != 0;
			goto IL_00dc;
		__obf_state_2_0:
			settingsSnapshot = s_Original;
			s_Original = default;
			if ((UnityEngine.Object)(settingsSnapshot.Asset) != (UnityEngine.Object)(null))
			{
				goto __obf_state_2_1;
			}
			goto IL_00f2;
		__obf_state_2_default:
			if ((object)s_Original.Data == null)
			{
				return null;
			}
			goto __obf_state_2_0;
		__obf_state_2_3:
			{
				WorldSpaceUIResolutionSwitcher.SetUpscalers((UniversalAdditionalCameraData)(settingsSnapshot.Data), in *(WorldSpaceUIResolutionSwitcher.SettingsSnapshot*)((UIntPtr)(&settingsSnapshot)));
				return settingsSnapshot.Data;
			}
		IL_00fd:
			goto __obf_state_2_3;
		IL_00f2:
			goto __obf_state_2_6;
		IL_00dc:
			goto __obf_state_2_5;


	}

	private static void ResetHistory(UniversalAdditionalCameraData previous)
	{
		UniversalAdditionalCameraData data = default;
				goto __obf_state_3_default;
		__obf_state_3_3:
			if ((UnityEngine.Object)(previous) != (UnityEngine.Object)(data))
			{
				goto __obf_state_3_2;
			}
			goto IL_0055;
		__obf_state_3_4:
			if ((UnityEngine.Object)(data) != (UnityEngine.Object)(null))
			{
				goto __obf_state_3_1;
			}
			return;
		__obf_state_3_2:
			((UniversalAdditionalCameraData)(previous)).resetHistory = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
			goto IL_0055;
		__obf_state_3_default:
			data = s_Original.Data;
			if ((UnityEngine.Object)(previous) != (UnityEngine.Object)(null))
			{
				goto __obf_state_3_3;
			}
			goto IL_0055;
		__obf_state_3_1:
			{
				((UniversalAdditionalCameraData)(data)).resetHistory = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
				return;
			}
		IL_0055:
			goto __obf_state_3_4;


	}

	private static void SetUpscalers(UniversalAdditionalCameraData data, in SettingsSnapshot settings)
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			default:
				if ((UnityEngine.Object)(data) == (UnityEngine.Object)(null))
				{
					return;
				}
				break;
			case 0:
				data.allowSGSR2 = settings.AllowSGSR2;
				return;
			}
			num = 0;
		}
	}
}
