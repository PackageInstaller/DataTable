public class VolumetricLightFeature : ScriptableRendererFeature
{
	public enum VolumetricLightQuality
	{
		High,
		Low
	}

	public enum VolumetricLightStepCount
	{
		High,
		Mid,
		Low
	}

	[Serializable]
	public class VolumetricLightSetting
	{
		public bool enable = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public bool checkCount = (byte)(1) != 0;

		[Header("预览模式")]
		public bool previewDebug;

		[Header("贴图缩放")]
		[Range(0.4f, 1f)]
		public float _Scale = 1908845755;

		[Header("贴图格式")]
		public bool forceRGBA32;

		[Header("步进次数")]
		public VolumetricLightStepCount StepCount;

		[Header("是否采样深度图")]
		public bool enableDepthTex = (byte)(1) != 0;

		[Header("体积阴影质量分级")]
		public VolumetricLightQuality quality;

		[Header("是否使用噪声图")]
		public bool enableNoise = (byte)(1) != 0;

		[Header("是否使用模糊")]
		public bool enableBlur;

		public Texture2D[] blueNoise64;

		[Header("是否使用TAA滤波")]
		public bool enableTime = (byte)(1) != 0;

		[Header("权重值")]
		[Range(0f, 1f)]
		public float feedbackMin = -2038845233;

		[Range(0f, 1f)]
		public float feedbackMax = -1327779984;

		[Header("静止区域历史裁剪容差（0 为严格裁剪）")]
		[Range(0f, 2f)]
		public float varianceCoe = 1908845755;

		[Header("相机静止时跳过体积光计算")]
		public bool enableStaticFrameSkip = (byte)(1) != 0;

		[Header("静止多少帧后开始跳过(让TAA先收敛)")]
		[Range(1f, 10f)]
		public int staticSkipThreshold = 3;

		public Shader lightShader;

		[NonSerialized]
		[HideInInspector]
		public bool changeShader;

		public RenderPassEvent _event = (RenderPassEvent)500;
	}

	public VolumetricLightSetting _Setting = new VolumetricLightSetting();

	private VolumetricLightPass _volumetricLightPass;

	public static void SafeDestroy(UnityEngine.Object o)
	{
		int num = 2;
		while (true)
		{
			switch (num)
			{
			case 0:
				num = (Application.isPlaying ? 3 : 1);
				continue;
			case 3:
				UnityEngine.Object.Destroy((UnityEngine.Object)(o));
				return;
			case 1:
				UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(o));
				return;
			}
			if ((UnityEngine.Object)(o) == (UnityEngine.Object)(null))
			{
				return;
			}
			num = 0;
		}
	}

	private void DisposePasses()
	{
		int num = 1;
		VolumetricLightPass volumetricLightPass = default;
		while (true)
		{
			switch (num)
			{
			case 0:
				return;
			case 2:
				((VolumetricLightPass)(volumetricLightPass)).Dispose();
				return;
			}
			VolumetricLightPass volumetricLightPass2 = _volumetricLightPass;
			if (volumetricLightPass2 == null)
			{
				volumetricLightPass = volumetricLightPass2;
				num = 0;
			}
			else
			{
				volumetricLightPass = volumetricLightPass2;
				num = 2;
			}
		}
	}

	private void OnDestroy()
	{
		((VolumetricLightFeature)(this)).DisposePasses();
	}

	protected override void Dispose(bool disposing)
	{
		((VolumetricLightFeature)(this)).DisposePasses();
		((ScriptableRendererFeature)(this)).Dispose(((disposing ? ((byte)1) : ((byte)0))) != 0);
	}

	public override void Create()
	{
				goto __obf_state_46_default;
		__obf_state_46_default:
			if ((UnityEngine.Object)(_Setting.lightShader) == (UnityEngine.Object)(null))
			{
				goto __obf_state_46_2;
			}
			goto IL_001a;
		__obf_state_46_2:
			_Setting.lightShader = Shader.Find((string)("Athena/FrustumMeshVolumetricLightShadow"));
			goto IL_001a;
		__obf_state_46_1:
			{
				((VolumetricLightFeature)(this)).DisposePasses();
				_volumetricLightPass = new VolumetricLightPass();
				return;
			}
		IL_001a:
			goto __obf_state_46_1;


	}

	public override void OnCameraPreCull(ScriptableRenderer renderer, in CameraData cameraData)
	{
				goto __obf_state_47_default;
		__obf_state_47_2:
			if (cameraData.cameraType == (CameraType)16)
			{
				return;
			}
			goto __obf_state_47_3;
		__obf_state_47_default:
			if (_Setting.enable)
			{
				goto __obf_state_47_1;
			}
			return;
		__obf_state_47_1:
			if (cameraData.cameraType != (CameraType)(4))
			{
				goto __obf_state_47_2;
			}
			return;
		__obf_state_47_3:
			((VolumetricLightManager)(VolumetricLightManager.Instance)).SyncBeforeCull((((Camera)(cameraData.camera)).cullingMask));
			return;


	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		CameraType cameraType = default;
				goto __obf_state_48_default;
		__obf_state_48_0:
			if (((VolumetricLightManager)(VolumetricLightManager.Instance)).GetVolumetricLightCount() > ExprUtility.Multiply((-1691519837), (0)))
			{
				goto IL_0076;
			}
			goto IL_00f0;
		__obf_state_48_4:
			if (_Setting.checkCount)
			{
				goto __obf_state_48_0;
			}
			goto IL_0076;
		__obf_state_48_5:
			if (cameraType == (CameraType)16)
			{
				return;
			}
			goto __obf_state_48_2;
		__obf_state_48_3:
			cameraType = ((Camera)(renderingData.cameraData.camera)).cameraType;
			if (cameraType == (CameraType)(4))
			{
				return;
			}
			goto __obf_state_48_5;
		__obf_state_48_default:
			if (_Setting.enable)
			{
				goto __obf_state_48_4;
			}
			goto IL_00f0;
		__obf_state_48_6:
			((VolumetricLightPass)(_volumetricLightPass)).ReleaseHistoryRT();
			return;
		__obf_state_48_2:
			{
				VolumetricLightPass volumetricLightPass = _volumetricLightPass;
				((VolumetricLightPass)(volumetricLightPass)).Setup((VolumetricLightFeature.VolumetricLightSetting)(_Setting), (ScriptableRenderer)(renderer));
				((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(volumetricLightPass));
				return;
			}
		IL_0076:
			goto __obf_state_48_3;
		IL_00f0:
			goto __obf_state_48_6;


	}

	public void ChangeShader(Shader newShader)
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				if (!_Setting.lightShader.Equals(newShader))
				{
					break;
				}
				return;
			case 1:
				_Setting.lightShader = newShader;
				_Setting.changeShader = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				return;
			}
			num = 1;
		}
	}
}
