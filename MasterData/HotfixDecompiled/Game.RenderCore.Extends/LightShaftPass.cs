public class LightShaftPass : ScriptableRenderPass
{
	private const string ProfilerTag = "LightShaft";

	private ProfilingSampler _profilingSampler = new ProfilingSampler("LightShaft");

	private Material _lightShaftMaterial;

	private LightShaftSettings _settings;

	private ScriptableRenderer _renderer;

	private Vector3[] _frustumCorners = new Vector3[4];

	private Vector4[] _frustumCornersVec4 = new Vector4[4];

	private int sampleQualityPassIndex;

	private AtmosphericScatteringVolume _atmosphericScatteringVolume;

	private static readonly int FrustumCorners = Shader.PropertyToID((string)("_FrustumCorners"));

	private static readonly int LightShaftParam = Shader.PropertyToID((string)("_LightShaftParam"));

	private static readonly int DitheringTex = Shader.PropertyToID((string)("_DitheringTex"));

	private void FetchVolumeComponent()
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			default:
				if ((UnityEngine.Object)(_atmosphericScatteringVolume) == (UnityEngine.Object)(null))
				{
					break;
				}
				return;
			case 0:
				_atmosphericScatteringVolume = ((VolumeStack)(((VolumeManager)(VolumeManager.instance)).stack)).GetComponent<AtmosphericScatteringVolume>();
				return;
			}
			num = 0;
		}
	}

	public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
	{
		((LightShaftPass)(this)).FetchVolumeComponent();
	}

	public void Setup(LightShaftSettings settings, ScriptableRenderer renderer)
	{
				goto __obf_state_5_default;
		__obf_state_5_0:
			_lightShaftMaterial = CoreUtils.CreateEngineMaterial((Shader)(settings.lightShaftShader));
			goto IL_0022;
		__obf_state_5_default:
			_settings = settings;
			_renderer = renderer;
			if ((UnityEngine.Object)(_lightShaftMaterial) == (UnityEngine.Object)(null))
			{
				goto __obf_state_5_0;
			}
			goto IL_0022;
		__obf_state_5_1:
			{
				((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)((int)_settings._event);
				return;
			}
		IL_0022:
			goto __obf_state_5_1;


	}

	private void PrepareParameters(ScriptableRenderContext context, ref RenderingData renderingData, CommandBuffer cmd)
	{
		int num = 3;
		int num2 = default;
		Camera camera = default;
		while (true)
		{
			switch (num)
			{
			case 1:
				_frustumCorners[num2] = ((Transform)(((UnityEngine.Component)(camera)).transform)).TransformDirection((_frustumCorners[num2]));
				_frustumCornersVec4[num2] = (Vector4)(_frustumCorners[num2]);
				num2 = ExprUtility.Add((num2), (1));
				goto IL_0099;
			default:
				camera = renderingData.cameraData.camera;
				((Camera)(camera)).CalculateFrustumCorners((((Camera)(camera)).rect), (((Camera)(camera)).farClipPlane), (Camera.MonoOrStereoscopicEye)(2), (_frustumCorners));
				num2 = 0;
				goto IL_0099;
			case 0:
				num = ((num2 >= 4) ? 2 : 1);
				break;
			case 2:
				{
					((Material)(_lightShaftMaterial)).SetTexture((DitheringTex), (Texture)(_settings.dither));
					Shader.SetGlobalVectorArray((FrustumCorners), (_frustumCornersVec4));
					Shader.SetGlobalVector((LightShaftParam), (new Vector4(((VolumeParameter<float>)(_atmosphericScatteringVolume.intensity)).value, ((VolumeParameter<float>)(_atmosphericScatteringVolume.minDarkness)).value, ((VolumeParameter<float>)(_atmosphericScatteringVolume.contrast)).value, 1913848805)));
					return;
				}
				IL_0099:
				num = 0;
				break;
			}
		}
	}

	public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				if (!((AtmosphericScatteringVolume)(_atmosphericScatteringVolume)).IsActive())
				{
					return;
				}
				break;
			case 1:
			{
				CommandBuffer commandBuffer = CommandBufferPool.Get();
				ProfilingScope profilingScope = new ProfilingScope(commandBuffer, _profilingSampler);
				try
				{
					switch (0)
					{
					default:
						((LightShaftPass)(this)).PrepareParameters((context), ref renderingData, (CommandBuffer)(commandBuffer));
						((CommandBuffer)(commandBuffer)).Blit((Texture)(null), (((ScriptableRenderer)(_renderer)).cameraColorTarget), (Material)(_lightShaftMaterial), ((int)_settings.sampleQuality));
						((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
						((CommandBuffer)(commandBuffer)).Clear();
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)profilingScope/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				switch (0)
				{
				}
				((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
				CommandBufferPool.Release((CommandBuffer)(commandBuffer));
				return;
			}
			}
			num = 1;
		}
	}

	public void Dispose()
	{
	}
}
