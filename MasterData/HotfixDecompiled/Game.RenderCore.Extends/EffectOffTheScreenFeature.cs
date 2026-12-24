public class EffectOffTheScreenFeature : ScriptableRendererFeature
{
	public enum EffectOffTheScreenLevel
	{
		PC,
		Mobile
	}

	[Serializable]
	public class EffectOffTheScreenSetting
	{
		public bool enable;

		public bool allowSplit = (byte)(1) != 0;

		[Range(0.2f, 1f)]
		public float effectRTResolutionScale = 1908845755;

		public bool enableDepthRTScale;

		[Range(0.2f, 1f)]
		public float depthRTResolutionScale = 1671585825;

		public Shader mergeShader;

		public Shader downSamplingDepthShader;

		public RenderPassEvent _event = (RenderPassEvent)ExprUtility.Xor((-166043175), (-166042625));
	}

	public EffectOffTheScreenSetting _Setting = new EffectOffTheScreenSetting();

	public EffectOffTheScreenPass _effectOffTheScreenPass;

	private static readonly string effectOffTheScreenOnKeyword = "_EFFECT_OFF_THE_SCREEN_ON";

	private void ModifyURPAsset(bool enable)
	{
		int num = 0;
		UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
		while (true)
		{
			switch (num)
			{
			case 2:
				if (universalRenderPipelineAsset.effectOffTheScreenFeatureState != enable)
				{
					num = 1;
					continue;
				}
				return;
			case 1:
				universalRenderPipelineAsset.effectOffTheScreenFeatureState = enable;
				return;
			}
			universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
			if ((UnityEngine.Object)(universalRenderPipelineAsset) != (UnityEngine.Object)(null))
			{
				num = 2;
				continue;
			}
			return;
		}
	}

	public override void OnCameraPreCull(ScriptableRenderer renderer, in CameraData cameraData)
	{
		int num = 3;
		EffectOffTheScreenFeature effectOffTheScreenFeature3 = default;
		EffectOffTheScreenFeature effectOffTheScreenFeature = default;
		int num2 = default;
		while (true)
		{
			EffectOffTheScreenFeature effectOffTheScreenFeature4;
			EffectOffTheScreenFeature effectOffTheScreenFeature2;
			int num3;
			switch (num)
			{
			case 0:
				effectOffTheScreenFeature4 = effectOffTheScreenFeature3;
				if ((UnityEngine.Object)(_Setting.mergeShader) != (UnityEngine.Object)(null))
				{
					effectOffTheScreenFeature3 = effectOffTheScreenFeature4;
					num = 4;
					break;
				}
				goto IL_0091;
			case 4:
				effectOffTheScreenFeature2 = effectOffTheScreenFeature3;
				num3 = ((UnityEngine.Object)(_Setting.downSamplingDepthShader) != (UnityEngine.Object)(null) ? 1 : 0);
				goto IL_009d;
			default:
				effectOffTheScreenFeature4 = this;
				if (_Setting.enable)
				{
					effectOffTheScreenFeature3 = effectOffTheScreenFeature4;
					num = 0;
					break;
				}
				goto IL_0091;
			case 2:
				effectOffTheScreenFeature2 = effectOffTheScreenFeature3;
				num3 = 0;
				goto IL_009d;
			case 1:
				{
					((EffectOffTheScreenFeature)(effectOffTheScreenFeature)).ModifyURPAsset((((byte)num2)) != 0);
					return;
				}
				IL_0091:
				effectOffTheScreenFeature3 = effectOffTheScreenFeature4;
				num = 2;
				break;
				IL_009d:
				num2 = num3;
				effectOffTheScreenFeature = effectOffTheScreenFeature2;
				num = 1;
				break;
			}
		}
	}

	private void OnDestroy()
	{
		int num = 1;
		EffectOffTheScreenPass effectOffTheScreenPass = default;
		while (true)
		{
			switch (num)
			{
			case 0:
				return;
			case 2:
				((EffectOffTheScreenPass)(effectOffTheScreenPass)).Dispose();
				return;
			}
			((EffectOffTheScreenFeature)(this)).ModifyURPAsset((((byte)(0))) != 0);
			((EffectOffTheScreenFeature)(this)).DisableGlobalKeywords();
			EffectOffTheScreenPass effectOffTheScreenPass2 = _effectOffTheScreenPass;
			if (effectOffTheScreenPass2 == null)
			{
				effectOffTheScreenPass = effectOffTheScreenPass2;
				num = 0;
			}
			else
			{
				effectOffTheScreenPass = effectOffTheScreenPass2;
				num = 2;
			}
		}
	}

	public override void Create()
	{
		_effectOffTheScreenPass = new EffectOffTheScreenPass();
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		int num = 5;
		int num2 = default;
		while (true)
		{
			int num3;
			switch (num)
			{
			default:
				if (_Setting.enable)
				{
					num = 4;
					break;
				}
				goto IL_0069;
			case 7:
				((EffectOffTheScreenFeature)(this)).DisableGlobalKeywords();
				return;
			case 3:
				num3 = 0;
				goto IL_00f5;
			case 6:
				num3 = ((UnityEngine.Object)(_Setting.downSamplingDepthShader) != (UnityEngine.Object)(null) ? 1 : 0);
				goto IL_00f5;
			case 0:
				if (num2 != 0)
				{
					num = 1;
					break;
				}
				goto IL_00cd;
			case 1:
				if (((Camera)(renderingData.cameraData.camera)).cameraType == (CameraType)16)
				{
					goto IL_00cd;
				}
				num = 2;
				break;
			case 4:
				if ((UnityEngine.Object)(_Setting.mergeShader) != (UnityEngine.Object)(null))
				{
					num = 6;
					break;
				}
				goto IL_0069;
			case 2:
				{
					Shader.EnableKeyword((string)(effectOffTheScreenOnKeyword));
					((EffectOffTheScreenPass)(_effectOffTheScreenPass)).Setup((EffectOffTheScreenFeature.EffectOffTheScreenSetting)(_Setting), (ScriptableRenderer)(renderer));
					((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(_effectOffTheScreenPass));
					return;
				}
				IL_0069:
				num = 3;
				break;
				IL_00cd:
				num = 7;
				break;
				IL_00f5:
				num2 = num3;
				num = 0;
				break;
			}
		}
	}

	private void DisableGlobalKeywords()
	{
		Shader.DisableKeyword((string)(effectOffTheScreenOnKeyword));
		Shader.DisableKeyword((string)("_LOW_RES_DEPTH_ON"));
		Shader.DisableKeyword((string)("_FULL_RES_DEPTH_ON"));
	}
}
