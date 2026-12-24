public class ExponentialHeightFogFeature : ScriptableRendererFeature
{
	[Serializable]
	public class FeatureSettings : ExponentialHeightFogSettings
	{
	}

	public FeatureSettings settings = new FeatureSettings();

	private ExponentialHeightFogPass _exponentialHeightFogPass;

	private ExponentialHeightFogVolume _exponentialHeightFogVolume;

	private const string ShaderPath = "VGame/ExponentialHeightFog";

	public override void Create()
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			case 0:
				_exponentialHeightFogPass = new ExponentialHeightFogPass();
				return;
			}
			if (_exponentialHeightFogPass == null)
			{
				num = 0;
				continue;
			}
			return;
		}
	}

	private void FetchVolumeComponent()
	{
		_exponentialHeightFogVolume = ((VolumeStack)(((VolumeManager)(VolumeManager.instance)).stack)).GetComponent<ExponentialHeightFogVolume>();
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		Camera camera = default;
				goto __obf_state_23_default;
		__obf_state_23_7:
			if (!((ExponentialHeightFogVolume)(_exponentialHeightFogVolume)).IsActive())
			{
				return;
			}
			goto __obf_state_23_3;
		__obf_state_23_default:
			camera = renderingData.cameraData.camera;
			if (settings.enable)
			{
				goto __obf_state_23_2;
			}
			return;
		__obf_state_23_0:
			if (((Camera)(camera)).cameraType == (CameraType)16)
			{
				return;
			}
			goto __obf_state_23_5;
		__obf_state_23_5:
			((ExponentialHeightFogFeature)(this)).FetchVolumeComponent();
			if ((UnityEngine.Object)(_exponentialHeightFogVolume) == (UnityEngine.Object)(null))
			{
				return;
			}
			goto __obf_state_23_7;
		__obf_state_23_2:
			if (((Camera)(camera)).cameraType != (CameraType)ExprUtility.Add((2018297415), (-2018297411)))
			{
				goto __obf_state_23_0;
			}
			return;
		__obf_state_23_3:
			if ((UnityEngine.Object)(settings.exponentialHeightFogShader) == (UnityEngine.Object)(null))
			{
				goto __obf_state_23_4;
			}
			goto IL_003e;
		__obf_state_23_4:
			if ((UnityEngine.Object)(settings.exponentialHeightFogShader) == (UnityEngine.Object)(null))
			{
				return;
			}
			goto IL_003e;
		__obf_state_23_6:
			{
				((ExponentialHeightFogPass)(_exponentialHeightFogPass)).Setup((ScriptableRenderer)(renderer), (ExponentialHeightFogSettings)(settings), (ExponentialHeightFogVolume)(_exponentialHeightFogVolume));
				((ScriptableRenderPass)(_exponentialHeightFogPass)).ConfigureInput((ScriptableRenderPassInput)(1));
				((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(_exponentialHeightFogPass));
				return;
			}
		IL_003e:
			goto __obf_state_23_6;


	}

	protected override void Dispose(bool disposing)
	{
		int num = 0;
		ExponentialHeightFogPass exponentialHeightFogPass = default;
		while (true)
		{
			switch (num)
			{
			case 2:
				return;
			case 1:
				((ExponentialHeightFogPass)(exponentialHeightFogPass)).Dispose();
				return;
			}
			ExponentialHeightFogPass exponentialHeightFogPass2 = _exponentialHeightFogPass;
			if (exponentialHeightFogPass2 == null)
			{
				exponentialHeightFogPass = exponentialHeightFogPass2;
				num = 2;
			}
			else
			{
				exponentialHeightFogPass = exponentialHeightFogPass2;
				num = 1;
			}
		}
	}
}
