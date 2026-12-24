public class VolumetricFogFeature : ScriptableRendererFeature
{
	[Serializable]
	public class VolumetricFogSetting
	{
		public bool enable = (byte)(1) != 0;

		public bool checkCount;

		[Header("支持额外光渲染")]
		public bool supportAdditionalLights;

		public int maxAdditionalLights = 4;

		[Header("分辨率缩放，效果可接受范围内越低越好")]
		[Range(0.01f, 1f)]
		public float scale = -1889653745;

		[Header("贴图格式")]
		public bool forceRGBA32;

		[Range(2f, 256f)]
		public int stepCount = ExprUtility.Multiply((1057169443), (1866974592));

		public RenderPassEvent Event = (RenderPassEvent)500;

		[Header("是否启用噪声滤波")]
		public bool spatialFilter = (byte)(1) != 0;

		public EFilterMode spatialFilterMode = (EFilterMode)2;

		public Texture2D noiseTexture;

		[HideInInspector]
		[Range(0f, 2f)]
		public float noiseScale = 1908845755;

		[Header("是否启用TAA滤波")]
		public bool temporalFilter = (byte)(1) != 0;

		[HideInInspector]
		[Range(0f, 1f)]
		public float jitterScale = 1908845755;

		[Range(0f, 1f)]
		public float historyWeight = -313122811;

		public bool depthClampEnable = (byte)(1) != 0;

		[Range(0f, 10f)]
		public float depthClampThresholdMin = -300083321;

		[Range(0f, 10f)]
		public float depthClampThresholdMax = -1492999995;

		[Min(0f)]
		public float depthClampMaxDistance = 479382049;

		public bool depthClampSpread;

		[HideInInspector]
		[Header("提高步进次数")]
		public bool highQuality;

		[Header("Shaders")]
		public Shader filterShader;

		public Shader composeShader;

		public Shader copyDepthShader;

		[NonSerialized]
		public Texture2D depthThresholdTex;

		[NonSerialized]
		public int texSize = 128;
	}

	public enum EFilterMode
	{
		Point,
		Gaussian,
		Bilateral,
		Box4X4
	}

	public VolumetricFogSetting settings = new VolumetricFogSetting();

	private VolumetricFogPass _volumetricFogPass;

	public override void Create()
	{
		int num = 1;
		VolumetricFogPass volumetricFogPass2 = default;
		while (true)
		{
			switch (num)
			{
			case 4:
				((VolumetricFogPass)(volumetricFogPass2)).Dispose();
				goto case 6;
			case 3:
			{
				VolumetricFogPass volumetricFogPass = _volumetricFogPass;
				if (volumetricFogPass == null)
				{
					volumetricFogPass2 = volumetricFogPass;
					num = 6;
				}
				else
				{
					volumetricFogPass2 = volumetricFogPass;
					num = 4;
				}
				break;
			}
			default:
				if ((UnityEngine.Object)(settings.filterShader) == (UnityEngine.Object)(null))
				{
					num = 9;
					break;
				}
				goto IL_0098;
			case 5:
				settings.copyDepthShader = Shader.Find((string)("Athena/VolumetricFog/CopyDepth"));
				goto IL_00fe;
			case 8:
				if ((UnityEngine.Object)(settings.composeShader) == (UnityEngine.Object)(null))
				{
					num = 0;
					break;
				}
				goto IL_0109;
			case 9:
				settings.filterShader = Shader.Find((string)("Athena/VolumetricFog/Filter"));
				goto IL_0098;
			case 6:
				num = 2;
				break;
			case 7:
				if ((UnityEngine.Object)(settings.copyDepthShader) == (UnityEngine.Object)(null))
				{
					num = 5;
					break;
				}
				goto IL_00fe;
			case 0:
				settings.composeShader = Shader.Find((string)("Athena/VolumetricFog/Compose"));
				goto IL_0109;
			case 2:
				{
					_volumetricFogPass = new VolumetricFogPass();
					return;
				}
				IL_0109:
				num = 7;
				break;
				IL_00fe:
				num = 3;
				break;
				IL_0098:
				num = 8;
				break;
			}
		}
	}

	private void OnDestroy()
	{
		int num = 0;
		VolumetricFogPass volumetricFogPass = default;
		while (true)
		{
			switch (num)
			{
			case 1:
				return;
			case 2:
				((VolumetricFogPass)(volumetricFogPass)).Dispose();
				return;
			}
			VolumetricFogPass volumetricFogPass2 = _volumetricFogPass;
			if (volumetricFogPass2 == null)
			{
				volumetricFogPass = volumetricFogPass2;
				num = 1;
			}
			else
			{
				volumetricFogPass = volumetricFogPass2;
				num = 2;
			}
		}
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
				goto __obf_state_41_default;
		__obf_state_41_default:
			if (!settings.enable)
			{
				return;
			}
			goto __obf_state_41_1;
		__obf_state_41_1:
			if (settings.checkCount)
			{
				goto __obf_state_41_0;
			}
			goto IL_0036;
		__obf_state_41_0:
			if (((VolumetricFogManager)(VolumetricFogManager.Instance)).GetVolumetricFogCount() <= 0)
			{
				return;
			}
			goto IL_0036;
		__obf_state_41_2:
			{
				((VolumetricFogPass)(_volumetricFogPass)).Setup((VolumetricFogFeature.VolumetricFogSetting)(settings), (ScriptableRenderer)(renderer));
				((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(_volumetricFogPass));
				return;
			}
		IL_0036:
			goto __obf_state_41_2;


	}
}
