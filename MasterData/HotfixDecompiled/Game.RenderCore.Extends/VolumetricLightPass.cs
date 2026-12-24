public class VolumetricLightPass : ScriptableRenderPass
{
	private const string profilerTag = "VolumetricLightPass";

	private ProfilingSampler _profilingSampler = new ProfilingSampler("VolumetricLightPass");

	private RenderTargetHandle _lightRT;

	private Material m_VolumetricLightMat;

	private ShaderTagId shaderTagId = new ShaderTagId("FrustumVolumetricLight(Shadow)S16");

	private ShaderTagId shaderTag16 = new ShaderTagId("FrustumVolumetricLight(Shadow)S16");

	private ShaderTagId shaderTag8 = new ShaderTagId("FrustumVolumetricLight(Shadow)S8");

	private ShaderTagId shaderTag4 = new ShaderTagId("FrustumVolumetricLight(Shadow)S4");

	private int m_HistorySamples;

	private (int cameraId, int lightVersion, VolumetricLightFeature.VolumetricLightStepCount steps, VolumetricLightFeature.VolumetricLightQuality quality, bool blur, bool noise) m_HistoryKey;

	public RenderTargetIdentifier[] _Mrt = new RenderTargetIdentifier[2];

	private RenderTexture m_VolumetricObjectMotionRT;

	private RenderTexture m_VolumetricLightBlurRT;

	private Matrix4x4 m_preVP;

	private Vector4 m_historyBlendParams = new Vector4(1913848805, 1913848805, 1908845755, 1913848805);

	private VolumetricLightFeature.VolumetricLightSetting _settings;

	private ScriptableRenderer _renderer;

	private RenderTextureDescriptor cachedDescriptor;

	private int m_LastDirtyVersion = -2147483648;

	private Matrix4x4 m_LastCameraVP;

	private int m_LastLightCount = -1;

	private int m_LastRtWidth = -1;

	private int m_LastRtHeight = -1;

	private int m_LastCameraInstanceID;

	private VolumetricLightFeature.VolumetricLightQuality m_LastQuality;

	private int m_StaticFrameCount;

	private readonly int ForwardLit_Step_16_Pass;

	private readonly int ForwardLit_Step_8_Pass = 1;

	private readonly int ForwardLit_Step_4_Pass = 2;

	private readonly int ScreenBlur_Pass = 3;

	private readonly int TimeSample_Pass = ExprUtility.Add((2018297415), (-2018297411));

	private readonly int ScreenBlend_Pass = 5;

	private const float k_VPEpsilon = 0.1f;

	private static readonly int s_CameraColorTextureId = Shader.PropertyToID((string)("_CameraColorTexture"));

	private static readonly int s_CameraDepthTextureId = Shader.PropertyToID((string)("_CameraDepthAttachment"));

	public static readonly int _VOLUMETRIC_STEP_COUNT = Shader.PropertyToID((string)("_Steps"));

	public static readonly int _VOLUMETRIC_LIGHT_NOISE_TEXTURE = Shader.PropertyToID((string)("_VolumetricLightNoiseTexture"));

	private static readonly string[] LightTexNames;

	public static readonly int _VOLUMETRIC_LIGHT_HISTORY_BLEND_PARAMS;

	public static readonly int _VOLUMETRIC_LIGHT_MOTION_TEXTURE;

	public static readonly int _VOLUMETRIC_LIGHT_HISTORY_TEXTURE;

	public static readonly int _VOLUMETRIC_LIGHT_TEXTURE;

	public static readonly string k_VOLUMETRIC_LIGHT_NOISE_ENABLE;

	public static readonly string k_VOLUMETRIC_LIGHT_SHADOW_ENABLE;

	public static readonly string k_VOLUMETRIC_LIGHT_DEPTHTEX_ENABLE;

	public static readonly string m_VolumetricLightRenderTargetName;

	public static readonly string m_VolumetricLightMotionName;

	public static readonly string m_VolumetricLightBlurName;

	public RenderTexture[] _HistoryRT { get; } = new RenderTexture[2];

	public int curRtIndex { get; private set; } = -1;

	private RenderTexture PreviousHistory => ((VolumetricLightPass)(this))._HistoryRT[ExprUtility.Subtract((1), (((VolumetricLightPass)(this)).curRtIndex))];

	private bool NoiseEnabled
	{
		get
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return _settings.previewDebug;
				case 0:
					return (byte)(1) != 0;
				}
				num = ((!_settings.enableNoise) ? 2 : 0);
			}
		}
	}

	public void CreateMaterials(VolumetricLightFeature.VolumetricLightSetting setting)
	{
		int num = 2;
		int num3 = default;
		while (true)
		{
			int num2;
			switch (num)
			{
			default:
				num = ((!(UnityEngine.Object)(m_VolumetricLightMat) == (UnityEngine.Object)(null)) ? 3 : 1);
				continue;
			case 4:
				if (num3 != 0)
				{
					num = 0;
					continue;
				}
				return;
			case 3:
				num2 = (setting.changeShader ? 1 : 0);
				break;
			case 1:
				num2 = 1;
				break;
			case 0:
				((VolumetricLightPass)(this)).DestroyMaterials();
				((VolumetricLightPass)(this)).ReleaseTemporalHistory();
				m_VolumetricLightMat = new Material(setting.lightShader);
				setting.changeShader = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				return;
			}
			num3 = num2;
			num = 4;
		}
	}

	private void DestroyMaterials()
	{
				goto __obf_state_49_default;
		__obf_state_49_default:
			if ((UnityEngine.Object)(m_VolumetricLightMat) != (UnityEngine.Object)(null))
			{
				goto __obf_state_49_0;
			}
			goto IL_0022;
		__obf_state_49_0:
			VolumetricLightFeature.SafeDestroy((UnityEngine.Object)(m_VolumetricLightMat));
			goto IL_0022;
		__obf_state_49_1:
			{
				m_VolumetricLightMat = null;
				return;
			}
		IL_0022:
			goto __obf_state_49_1;


	}

	public void Dispose()
	{
		((VolumetricLightPass)(this)).DestroyMaterials();
		((VolumetricLightPass)(this)).ReleaseHistoryRT();
		m_LastDirtyVersion = -2147483648;
		m_LastCameraInstanceID = ExprUtility.Multiply((-1691519837), (0));
		m_LastLightCount = -1;
		m_LastRtWidth = -1;
		m_LastRtHeight = -1;
		m_StaticFrameCount = 0;
	}

	public void Setup(VolumetricLightFeature.VolumetricLightSetting setting, ScriptableRenderer renderer)
	{
		_settings = setting;
		_renderer = renderer;
		((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)(ExprUtility.Subtract(((int)setting._event), (ExprUtility.Xor((-2097817526), (-2097817525)))));
	}

	public unsafe VolumetricLightPass()
	{
		((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _lightRT)))->Init((string)(m_VolumetricLightRenderTargetName));
	}

	public unsafe override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
		int num = 0;
		VolumetricLightPass volumetricLightPass3 = default;
		ref RenderTextureDescriptor reference3 = default;
		int num8 = default;
		RenderTextureDescriptor renderTextureDescriptor3 = default;
		int num4 = default;
		CommandBuffer commandBuffer2 = default;
		RenderTextureDescriptor renderTextureDescriptor = default;
		VolumetricLightPass volumetricLightPass2 = default;
		ref RenderTextureDescriptor reference2 = default;
		CommandBuffer commandBuffer3 = default;
		int num6 = default;
		RenderTextureDescriptor renderTextureDescriptor4 = default;
		int num7 = default;
		while (true)
		{
			CommandBuffer commandBuffer;
			int num3;
			RenderTextureDescriptor renderTextureDescriptor2;
			int num5;
			VolumetricLightPass volumetricLightPass;
			ref RenderTextureDescriptor reference;
			int num2;
			switch (num)
			{
			case 4:
			{
				((VolumetricLightPass)(volumetricLightPass3)).ConfigureColorTextureDesc(ref reference3, (RenderTextureFormat)(num8));
				int num9 = ((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _lightRT)))->id;
				RenderTextureDescriptor renderTextureDescriptor5 = cameraTextureDescriptor;
				if (!_settings.enableBlur)
				{
					renderTextureDescriptor3 = renderTextureDescriptor5;
					num4 = num9;
					commandBuffer2 = cmd;
					num = 8;
				}
				else
				{
					renderTextureDescriptor3 = renderTextureDescriptor5;
					num4 = num9;
					commandBuffer2 = cmd;
					num = 7;
				}
				break;
			}
			case 7:
				commandBuffer = commandBuffer2;
				num3 = num4;
				renderTextureDescriptor2 = renderTextureDescriptor3;
				num5 = 1;
				goto IL_018a;
			case 6:
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->sRGB = (((byte)(0))) != 0;
				((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->colorFormat = (RenderTextureFormat)(13);
				goto IL_010d;
			case 2:
				volumetricLightPass = volumetricLightPass2;
				reference = ref reference2;
				num2 = 0;
				goto IL_0157;
			default:
				if (_settings.forceRGBA32)
				{
					reference2 = ref cameraTextureDescriptor;
					volumetricLightPass2 = this;
					num = 2;
				}
				else
				{
					reference2 = ref cameraTextureDescriptor;
					volumetricLightPass2 = this;
					num = 5;
				}
				break;
			case 3:
				((CommandBuffer)(commandBuffer3)).GetTemporaryRT((num6), (renderTextureDescriptor4), (FilterMode)(num7));
				renderTextureDescriptor = cameraTextureDescriptor;
				if (SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)(13)))
				{
					num = 6;
					break;
				}
				goto IL_010d;
			case 8:
				commandBuffer = commandBuffer2;
				num3 = num4;
				renderTextureDescriptor2 = renderTextureDescriptor3;
				num5 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_018a;
			case 5:
				volumetricLightPass = volumetricLightPass2;
				reference = ref reference2;
				num2 = 2;
				goto IL_0157;
			case 1:
				{
					m_VolumetricObjectMotionRT = VolumetricLightPass.GetRenderTexture((string)(m_VolumetricLightMotionName), in *(RenderTextureDescriptor*)((UIntPtr)(&renderTextureDescriptor)), (RenderTexture)(m_VolumetricObjectMotionRT));
					_Mrt[ExprUtility.Multiply((-1691519837), (0))] = (((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _lightRT)))->id);
					_Mrt[1] = (Texture)(m_VolumetricObjectMotionRT);
					((ScriptableRenderPass)(this)).ConfigureTarget((_Mrt), (_Mrt[ExprUtility.Multiply((-1691519837), (0))]));
					((ScriptableRenderPass)(this)).ConfigureClear((ClearFlag)(1), (Color.black));
					return;
				}
				IL_018a:
				num7 = num5;
				renderTextureDescriptor4 = renderTextureDescriptor2;
				num6 = num3;
				commandBuffer3 = commandBuffer;
				num = 3;
				break;
				IL_0157:
				num8 = num2;
				reference3 = ref reference;
				volumetricLightPass3 = volumetricLightPass;
				num = 4;
				break;
				IL_010d:
				num = 1;
				break;
			}
		}
	}

	public unsafe void PrepareVolumetricLightPassData(ScriptableRenderContext context, ref RenderingData renderingData, CommandBuffer cmd)
	{
		int num = 8;
		RenderTextureDescriptor cameraTargetDescriptor = default;
		VolumetricLightPass volumetricLightPass3 = default;
		ref RenderTextureDescriptor reference3 = default;
		int num3 = default;
		CommandBuffer commandBuffer3 = default;
		object obj3 = default;
		Matrix4x4 matrix4x3 = default;
		Matrix4x4 matrix4x2 = default;
		VolumetricLightPass volumetricLightPass2 = default;
		ref RenderTextureDescriptor reference2 = default;
		CommandBuffer commandBuffer2 = default;
		object obj2 = default;
		CameraData cameraData = default;
		while (true)
		{
			VolumetricLightPass volumetricLightPass;
			ref RenderTextureDescriptor reference;
			int num2;
			CommandBuffer commandBuffer;
			object obj;
			Matrix4x4 matrix4x;
			switch (num)
			{
			case 3:
				num = (_settings.enableTime ? 13 : 14);
				continue;
			case 10:
				m_VolumetricLightBlurRT = VolumetricLightPass.GetRenderTexture((string)(m_VolumetricLightBlurName), in *(RenderTextureDescriptor*)((UIntPtr)(&cameraTargetDescriptor)), (RenderTexture)(m_VolumetricLightBlurRT));
				goto IL_0107;
			case 0:
				num = _settings.StepCount switch
				{
					VolumetricLightFeature.VolumetricLightStepCount.Low => 9, 
					VolumetricLightFeature.VolumetricLightStepCount.High => 5, 
					VolumetricLightFeature.VolumetricLightStepCount.Mid => 2, 
					_ => 17, 
				};
				continue;
			case 2:
				shaderTagId = shaderTag8;
				return;
			case 9:
				shaderTagId = shaderTag4;
				return;
			case 6:
				((VolumetricLightPass)(volumetricLightPass3)).ConfigureColorTextureDesc(ref reference3, (RenderTextureFormat)(num3));
				cachedDescriptor = cameraTargetDescriptor;
				num = (_settings.enableBlur ? 10 : 11);
				continue;
			case 7:
				((VolumetricLightPass)(this)).ReleaseTemporalHistory();
				goto IL_02d9;
			case 12:
				((CommandBuffer)(commandBuffer3)).SetGlobalMatrix((string)(obj3), (matrix4x3));
				m_preVP = matrix4x2;
				goto IL_02d9;
			case 4:
				volumetricLightPass = volumetricLightPass2;
				reference = ref reference2;
				num2 = 0;
				goto IL_0305;
			case 14:
				if (((VolumetricLightPass)(this)).curRtIndex >= ExprUtility.Multiply((-1691519837), (0)))
				{
					num = 7;
					continue;
				}
				goto IL_02d9;
			case 15:
				commandBuffer = commandBuffer2;
				obj = obj2;
				matrix4x = m_preVP;
				goto IL_0337;
			case 16:
				volumetricLightPass = volumetricLightPass2;
				reference = ref reference2;
				num2 = 2;
				goto IL_0305;
			case 13:
				((VolumetricLightPass)(this)).PrepareHistory((((UnityEngine.Object)(cameraData.camera)).GetInstanceID()), in *(RenderTextureDescriptor*)((UIntPtr)(&cameraTargetDescriptor)));
				matrix4x2 = (GL.GetGPUProjectionMatrix((((CameraData*)((nint)(&cameraData)))->GetProjectionMatrix((0))), (((byte)(1))) != 0)) * (((CameraData*)((nint)(&cameraData)))->GetViewMatrix((0)));
				if (m_HistorySamples != 0)
				{
					obj2 = "_LightPreVP";
					commandBuffer2 = cmd;
					num = 15;
				}
				else
				{
					obj2 = "_LightPreVP";
					commandBuffer2 = cmd;
					num = 1;
				}
				continue;
			case 1:
				commandBuffer = commandBuffer2;
				obj = obj2;
				matrix4x = matrix4x2;
				goto IL_0337;
			case 11:
				VolumetricLightPass.ReleaseTexture(ref m_VolumetricLightBlurRT);
				goto IL_0107;
			case 5:
				shaderTagId = shaderTag16;
				return;
			case 17:
				{
					shaderTagId = shaderTag8;
					return;
				}
				IL_0337:
				matrix4x3 = matrix4x;
				obj3 = obj;
				commandBuffer3 = commandBuffer;
				num = 12;
				continue;
				IL_0305:
				num3 = num2;
				reference3 = ref reference;
				volumetricLightPass3 = volumetricLightPass;
				num = 6;
				continue;
				IL_02d9:
				num = 0;
				continue;
				IL_0107:
				num = 3;
				continue;
			}
			((VolumetricLightPass)(this)).CreateMaterials((VolumetricLightFeature.VolumetricLightSetting)(_settings));
			cameraData = renderingData.cameraData;
			cameraTargetDescriptor = cameraData.cameraTargetDescriptor;
			if (_settings.forceRGBA32)
			{
				reference2 = ref cameraTargetDescriptor;
				volumetricLightPass2 = this;
				num = 4;
			}
			else
			{
				reference2 = ref cameraTargetDescriptor;
				volumetricLightPass2 = this;
				num = 16;
			}
		}
	}

	private unsafe void PrepareHistory(int cameraId, in RenderTextureDescriptor descriptor)
	{
		int num = 3;
		(int, int, VolumetricLightFeature.VolumetricLightStepCount, VolumetricLightFeature.VolumetricLightQuality, bool, bool) tuple2 = default;
		float num9 = default;
		float num10 = default;
		float num11 = default;
		VolumetricLightPass volumetricLightPass3 = default;
		(int, int, VolumetricLightFeature.VolumetricLightStepCount, VolumetricLightFeature.VolumetricLightQuality, bool, bool) tuple = default;
		(int, int, VolumetricLightFeature.VolumetricLightStepCount, VolumetricLightFeature.VolumetricLightQuality, bool, bool) historyKey = default;
		VolumetricLightPass volumetricLightPass = default;
		float x = default;
		float y = default;
		float z = default;
		float w = default;
		while (true)
		{
			VolumetricLightPass volumetricLightPass2;
			float num5;
			float num4;
			float num3;
			float num2;
			switch (num)
			{
			case 2:
			{
				m_HistoryKey = tuple2;
				((VolumetricLightPass)(this))._HistoryRT[((VolumetricLightPass)(this)).curRtIndex] = VolumetricLightPass.GetRenderTexture((string)(LightTexNames[((VolumetricLightPass)(this)).curRtIndex]), in *(RenderTextureDescriptor*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)), (RenderTexture)(((VolumetricLightPass)(this))._HistoryRT[((VolumetricLightPass)(this)).curRtIndex]));
				float num6 = (float)m_HistorySamples / ExprUtility.Add((m_HistorySamples), (1908845755));
				float num7 = Mathf.Min((_settings.feedbackMin), (num6));
				float num8 = Mathf.Min((_settings.feedbackMax), (num6));
				float varianceCoe = _settings.varianceCoe;
				if (!_settings.enableBlur)
				{
					num9 = varianceCoe;
					num10 = num8;
					num11 = num7;
					volumetricLightPass3 = this;
					num = 13;
				}
				else
				{
					num9 = varianceCoe;
					num10 = num8;
					num11 = num7;
					volumetricLightPass3 = this;
					num = 1;
				}
				break;
			}
			case 1:
				volumetricLightPass2 = volumetricLightPass3;
				num5 = num11;
				num4 = num10;
				num3 = num9;
				num2 = 1908845755;
				goto IL_02fe;
			case 9:
				tuple2 = (cameraId, ((VolumetricLightManager)(VolumetricLightManager.Instance)).DirtyVersion, _settings.StepCount, _settings.quality, _settings.enableBlur, ((VolumetricLightPass)(this)).NoiseEnabled);
				tuple = tuple2;
				historyKey = m_HistoryKey;
				if (tuple.Item1 == historyKey.Item1)
				{
					num = 5;
					break;
				}
				goto IL_0273;
			case 6:
				if (tuple.Item6 == historyKey.Item6)
				{
					num = 10;
					break;
				}
				goto IL_0273;
			case 7:
				if (tuple.Item3 == historyKey.Item3)
				{
					num = 8;
					break;
				}
				goto IL_0273;
			case 10:
				if (VolumetricLightPass.MatchesDescriptor((RenderTexture)(((VolumetricLightPass)(this)).PreviousHistory), in *(RenderTextureDescriptor*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor))))
				{
					goto IL_0114;
				}
				goto IL_0273;
			case 4:
				if (tuple.Item5 == historyKey.Item5)
				{
					num = 6;
					break;
				}
				goto IL_0273;
			case 13:
				volumetricLightPass2 = volumetricLightPass3;
				num5 = num11;
				num4 = num10;
				num3 = num9;
				num2 = 1913848805;
				goto IL_02fe;
			default:
				if (((VolumetricLightPass)(this)).curRtIndex < 0)
				{
					num = 0;
					break;
				}
				goto IL_021c;
			case 11:
				m_HistorySamples = 0;
				goto IL_0114;
			case 5:
				if (tuple.Item2 == historyKey.Item2)
				{
					num = 7;
					break;
				}
				goto IL_0273;
			case 0:
				((VolumetricLightPass)(this)).curRtIndex = (0);
				goto IL_021c;
			case 8:
				if (tuple.Item4 == historyKey.Item4)
				{
					num = 4;
					break;
				}
				goto IL_0273;
			case 12:
				{
					volumetricLightPass.m_historyBlendParams = new Vector4(x, y, z, w);
					return;
				}
				IL_02fe:
				w = num2;
				z = num3;
				y = num4;
				x = num5;
				volumetricLightPass = volumetricLightPass2;
				num = 12;
				break;
				IL_021c:
				num = 9;
				break;
				IL_0273:
				num = 11;
				break;
				IL_0114:
				num = 2;
				break;
			}
		}
	}

	public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		switch (0)
		{
		}
		CommandBuffer commandBuffer = CommandBufferPool.Get();
		((VolumetricLightPass)(this)).PrepareVolumetricLightPassData((context), ref renderingData, (CommandBuffer)(commandBuffer));
		ProfilingScope profilingScope = new ProfilingScope(commandBuffer, _profilingSampler);
		try
		{
			switch (0)
			{
			default:
				((VolumetricLightPass)(this)).DoRayMarching((context), ref renderingData, (CommandBuffer)(commandBuffer));
				((VolumetricLightPass)(this)).DoBlurPass((context), ref renderingData, (CommandBuffer)(commandBuffer));
				((VolumetricLightPass)(this)).DoTimePass((context), ref renderingData, (CommandBuffer)(commandBuffer));
				((VolumetricLightPass)(this)).DoComposePass((context), (renderingData), (CommandBuffer)(commandBuffer), (((byte)(0))) != 0);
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
	}

	private unsafe bool CheckCanSkipRecalc(ref RenderingData renderingData)
	{
		int num = 19;
		int num6 = default;
		int num3 = default;
		bool flag = default;
		int num2 = default;
		Camera camera = default;
		Matrix4x4 lastCameraVP = default;
		CameraData cameraData = default;
		int num5 = default;
		RenderTexture renderTexture = default;
		int num4 = default;
		while (true)
		{
			switch (num)
			{
			case 20:
				m_StaticFrameCount = 0;
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			case 9:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			case 17:
				return (byte)(0) != 0;
			case 3:
				num6 = ((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cachedDescriptor)))->width;
				num3 = ((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cachedDescriptor)))->height;
				if (num6 == m_LastRtWidth)
				{
					num = 0;
					break;
				}
				goto IL_0251;
			case 11:
				flag = (byte)(1) != 0;
				m_LastRtWidth = num6;
				m_LastRtHeight = num3;
				goto IL_02e2;
			case 18:
				if (m_HistorySamples == 0)
				{
					goto IL_03f6;
				}
				num = 4;
				break;
			case 15:
				num2 = ((UnityEngine.Object)(camera)).GetInstanceID();
				if (num2 != m_LastCameraInstanceID)
				{
					num = 14;
					break;
				}
				goto IL_0426;
			case 10:
				lastCameraVP = (GL.GetGPUProjectionMatrix((((CameraData*)((nint)(&cameraData)))->GetProjectionMatrix((ExprUtility.Multiply((-1691519837), (0))))), (((byte)(1))) != 0)) * (((Camera)(camera)).worldToCameraMatrix);
				if (!((VolumetricLightPass)(this)).IsMatrixApproxEqual(in *(Matrix4x4*)((UIntPtr)(&lastCameraVP)), in *(Matrix4x4*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_LastCameraVP)), (1657413863)))
				{
					num = 22;
					break;
				}
				goto IL_0269;
			case 7:
				num5 = ((VolumetricLightManager)(VolumetricLightManager.Instance)).GetVolumetricLightCount();
				if (num5 != m_LastLightCount)
				{
					num = 5;
					break;
				}
				goto IL_033f;
			case 8:
				m_StaticFrameCount += ExprUtility.Xor((-2097817526), (-2097817525));
				if (_settings.enableTime)
				{
					num = 18;
					break;
				}
				goto IL_03f6;
			case 12:
				flag = (byte)(1) != 0;
				m_LastQuality = _settings.quality;
				goto IL_034b;
			case 4:
				renderTexture = ((VolumetricLightPass)(this)).PreviousHistory;
				if (!(UnityEngine.Object)(renderTexture) == (UnityEngine.Object)(null))
				{
					num = 1;
					break;
				}
				goto IL_037c;
			case 13:
				flag = (byte)(1) != 0;
				m_LastDirtyVersion = num4;
				goto IL_039d;
			case 16:
				m_StaticFrameCount = ExprUtility.Multiply((-1691519837), (0));
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			case 22:
				flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				m_LastCameraVP = lastCameraVP;
				goto IL_0269;
			case 1:
				if (!((RenderTexture)(renderTexture)).IsCreated())
				{
					goto IL_037c;
				}
				num = 2;
				break;
			case 5:
				flag = (byte)(1) != 0;
				m_LastLightCount = num5;
				goto IL_033f;
			case 21:
				if (_settings.quality != m_LastQuality)
				{
					num = 12;
					break;
				}
				goto IL_034b;
			case 6:
				cameraData = renderingData.cameraData;
				camera = cameraData.camera;
				flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				num4 = ((VolumetricLightManager)(VolumetricLightManager.Instance)).DirtyVersion;
				if (num4 != m_LastDirtyVersion)
				{
					num = 13;
					break;
				}
				goto IL_039d;
			case 0:
				if (num3 != m_LastRtHeight)
				{
					goto IL_0251;
				}
				goto IL_02e2;
			case 14:
				flag = (byte)(1) != 0;
				m_LastCameraInstanceID = num2;
				goto IL_0426;
			default:
				num = ((_settings.enableStaticFrameSkip && !VolumetricLightManager.DebugForceDisableStaticFrameOptimize) ? 6 : 20);
				break;
			case 2:
				{
					return m_StaticFrameCount > _settings.staticSkipThreshold;
				}
				IL_0269:
				num = 7;
				break;
				IL_0426:
				num = 10;
				break;
				IL_03f6:
				num = 9;
				break;
				IL_039d:
				num = 15;
				break;
				IL_037c:
				num = 17;
				break;
				IL_034b:
				num = ((!flag) ? 8 : 16);
				break;
				IL_02e2:
				num = 21;
				break;
				IL_033f:
				num = 3;
				break;
				IL_0251:
				num = 11;
				break;
			}
		}
	}

	private unsafe bool IsMatrixApproxEqual(in Matrix4x4 a, in Matrix4x4 b, float epsilon)
	{
		int num = 6;
		int num2 = default;
		float num3 = default;
		while (true)
		{
			switch (num)
			{
			case 0:
				return (byte)(0) != 0;
			default:
				num2 = 0;
				goto IL_0058;
			case 5:
				num2 += 1;
				goto IL_0058;
			case 7:
			{
				Matrix4x4 matrix4x = a;
				float num4 = (*(Matrix4x4*)((nint)(&matrix4x)))[(num2)];
				matrix4x = b;
				num3 = num4 - (*(Matrix4x4*)((nint)(&matrix4x)))[(num2)];
				if (num3 < 1913848805)
				{
					num = 4;
					break;
				}
				goto IL_0050;
			}
			case 4:
				num3 = 0f - num3;
				goto IL_0050;
			case 2:
				num = ((!(num3 > epsilon)) ? 5 : 0);
				break;
			case 3:
				num = ((num2 < 16) ? 7 : 1);
				break;
			case 1:
				{
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				IL_0050:
				num = 2;
				break;
				IL_0058:
				num = 3;
				break;
			}
		}
	}

	private unsafe void DoRayMarching(ScriptableRenderContext context, ref RenderingData renderingData, CommandBuffer cmd)
	{
		int num = 5;
		Texture2D[] blueNoise = default;
		Texture2D texture2D = default;
		object obj = default;
		while (true)
		{
			object obj2;
			switch (num)
			{
			default:
				blueNoise = _settings.blueNoise64;
				if (((VolumetricLightPass)(this)).NoiseEnabled && blueNoise != null)
				{
					num = 4;
					break;
				}
				goto IL_0028;
			case 4:
				if (blueNoise.Length == 0)
				{
					goto IL_0028;
				}
				num = 2;
				break;
			case 2:
				obj2 = blueNoise[Time.frameCount % blueNoise.Length];
				goto IL_0127;
			case 1:
				texture2D = (Texture2D)obj;
				((VolumetricLightPass)(this)).SetKeyword((CommandBuffer)(cmd), (string)(k_VOLUMETRIC_LIGHT_NOISE_ENABLE), (((UnityEngine.Object)(texture2D) != (UnityEngine.Object)(null) ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0);
				((VolumetricLightPass)(this)).SetKeyword((CommandBuffer)(cmd), (string)(k_VOLUMETRIC_LIGHT_DEPTHTEX_ENABLE), ((_settings.enableDepthTex ? ((byte)1) : ((byte)0))) != 0, ((_settings.previewDebug ? ((byte)1) : ((byte)0))) != 0);
				if ((UnityEngine.Object)(texture2D) != (UnityEngine.Object)(null))
				{
					num = 3;
					break;
				}
				goto IL_004c;
			case 3:
				((CommandBuffer)(cmd)).SetGlobalTexture((_VOLUMETRIC_LIGHT_NOISE_TEXTURE), ((Texture)(texture2D)));
				goto IL_004c;
			case 0:
				{
					DrawingSettings drawingSettings = ((ScriptableRenderPass)(this)).CreateDrawingSettings((shaderTagId), ref renderingData, (SortingCriteria)(23));
					FilteringSettings filteringSettings = new FilteringSettings(RenderQueueRange.transparent, -1, (uint)-1, 0);
					((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(cmd));
					((CommandBuffer)(cmd)).Clear();
					((ScriptableRenderContext*)((nint)(&context)))->DrawRenderers((renderingData.cullResults), ref *(DrawingSettings*)((UIntPtr)(&drawingSettings)), ref *(FilteringSettings*)((UIntPtr)(&filteringSettings)));
					return;
				}
				IL_0028:
				obj2 = null;
				goto IL_0127;
				IL_004c:
				num = 0;
				break;
				IL_0127:
				obj = obj2;
				num = 1;
				break;
			}
		}
	}

	public unsafe void DoBlurPass(ScriptableRenderContext context, ref RenderingData renderingData, CommandBuffer cmd)
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			case 1:
				((CommandBuffer)(cmd)).Blit(((((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _lightRT)))->id)), ((Texture)(m_VolumetricLightBlurRT)), (Material)(m_VolumetricLightMat), (ScreenBlur_Pass));
				return;
			}
			if (_settings.enableBlur)
			{
				num = 1;
				continue;
			}
			return;
		}
	}

	public unsafe void DoTimePass(ScriptableRenderContext context, ref RenderingData renderingData, CommandBuffer cmd)
	{
		int num = 5;
		RenderTargetIdentifier renderTargetIdentifier3 = default;
		RenderTargetIdentifier renderTargetIdentifier6 = default;
		RenderTargetIdentifier renderTargetIdentifier2 = default;
		while (true)
		{
			RenderTargetIdentifier renderTargetIdentifier5;
			RenderTargetIdentifier renderTargetIdentifier4;
			switch (num)
			{
			case 2:
				renderTargetIdentifier3 = renderTargetIdentifier6;
				if (m_HistorySamples <= 0)
				{
					renderTargetIdentifier5 = renderTargetIdentifier3;
					goto IL_00d1;
				}
				num = 3;
				break;
			default:
				if (!_settings.enableTime)
				{
					return;
				}
				num = 1;
				break;
			case 1:
				num = ((!_settings.enableBlur) ? 0 : 6);
				break;
			case 0:
				renderTargetIdentifier4 = ((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _lightRT)))->Identifier();
				goto IL_00c5;
			case 3:
				renderTargetIdentifier5 = new RenderTargetIdentifier(((VolumetricLightPass)(this)).PreviousHistory);
				goto IL_00d1;
			case 6:
				renderTargetIdentifier4 = new RenderTargetIdentifier(m_VolumetricLightBlurRT);
				goto IL_00c5;
			case 4:
				{
					RenderTargetIdentifier renderTargetIdentifier = renderTargetIdentifier2;
					((CommandBuffer)(cmd)).SetGlobalVector((_VOLUMETRIC_LIGHT_HISTORY_BLEND_PARAMS), (m_historyBlendParams));
					((CommandBuffer)(cmd)).SetGlobalTexture((_VOLUMETRIC_LIGHT_MOTION_TEXTURE), ((Texture)(m_VolumetricObjectMotionRT)));
					((CommandBuffer)(cmd)).SetGlobalTexture((_VOLUMETRIC_LIGHT_TEXTURE), (renderTargetIdentifier3));
					((CommandBuffer)(cmd)).SetGlobalTexture((_VOLUMETRIC_LIGHT_HISTORY_TEXTURE), (renderTargetIdentifier));
					((CommandBuffer)(cmd)).Blit((Texture)(null), ((Texture)(((VolumetricLightPass)(this))._HistoryRT[((VolumetricLightPass)(this)).curRtIndex])), (Material)(m_VolumetricLightMat), (TimeSample_Pass));
					((VolumetricLightPass)(this)).curRtIndex = ((1) - ((VolumetricLightPass)(this)).curRtIndex);
					m_HistorySamples = ExprUtility.Add((m_HistorySamples), (1));
					return;
				}
				IL_00c5:
				renderTargetIdentifier6 = renderTargetIdentifier4;
				num = 2;
				break;
				IL_00d1:
				renderTargetIdentifier2 = renderTargetIdentifier5;
				num = 4;
				break;
			}
		}
	}

	public unsafe void DoComposePass(ScriptableRenderContext context, RenderingData renderingData, CommandBuffer cmd, bool skipRecalc = false)
	{
		int num = 2;
		while (true)
		{
			switch (num)
			{
			case 3:
				((CommandBuffer)(cmd)).SetGlobalTexture((string)("_VolLight"), ((((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _lightRT)))->id)));
				goto IL_00c3;
			case 5:
				((CommandBuffer)(cmd)).SetGlobalTexture((string)("_VolLight"), ((Texture)(((VolumetricLightPass)(this)).PreviousHistory)));
				goto IL_00c3;
			case 4:
				((CommandBuffer)(cmd)).SetGlobalTexture((string)("_VolLight"), ((Texture)(m_VolumetricLightBlurRT)));
				goto IL_00c3;
			case 0:
				num = (_settings.enableBlur ? 4 : 3);
				break;
			default:
				((CommandBuffer)(cmd)).SetGlobalInt((string)("_Merge_EnableVolumetricLight"), (ExprUtility.Multiply((-1691519837), (0))));
				num = ((!_settings.enableTime) ? 0 : 5);
				break;
			case 1:
				{
					((CommandBuffer)(cmd)).SetRenderTarget(((RTHandle)(((ScriptableRenderer)(_renderer)).cameraColorTargetHandle)));
					((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(cmd));
					((CommandBuffer)(cmd)).Clear();
					((CommandBuffer)(cmd)).SetViewProjectionMatrices((Matrix4x4.identity), (Matrix4x4.identity));
					((CommandBuffer)(cmd)).DrawMesh((Mesh)(RenderingUtils.fullscreenMesh), (Matrix4x4.identity), (Material)(m_VolumetricLightMat), (0), (ScreenBlend_Pass));
					((CommandBuffer)(cmd)).SetViewProjectionMatrices((((CameraData*)((nint)(&renderingData.cameraData)))->GetViewMatrix((ExprUtility.Multiply((-1691519837), (0))))), (((CameraData*)((nint)(&renderingData.cameraData)))->GetProjectionMatrix((0))));
					((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(cmd));
					((CommandBuffer)(cmd)).Clear();
					return;
				}
				IL_00c3:
				num = 1;
				break;
			}
		}
	}

	private void Render(CommandBuffer cmd, RenderTargetIdentifier target, RenderTargetIdentifier depth, Material mat, int passIndex, RenderingData renderingData)
	{
		((CommandBuffer)(cmd)).SetRenderTarget((target), (depth));
		((CommandBuffer)(cmd)).DrawMesh((Mesh)(RenderingUtils.fullscreenMesh), (Matrix4x4.identity), (Material)(mat), (ExprUtility.Multiply((-1691519837), (0))), (passIndex));
	}

	public unsafe void SetMergeLightPass(ScriptableRenderContext context, RenderingData renderingData, CommandBuffer cmd)
	{
		int num = 4;
		while (true)
		{
			switch (num)
			{
			default:
				((CommandBuffer)(cmd)).SetGlobalInt((string)("_Merge_EnableVolumetricLight"), (ExprUtility.Xor((-2097817526), (-2097817525))));
				num = ((!_settings.enableTime) ? 2 : 3);
				break;
			case 3:
				((CommandBuffer)(cmd)).SetGlobalTexture((string)("_Merge_VolumetricLightTexture"), ((Texture)(((VolumetricLightPass)(this)).PreviousHistory)));
				return;
			case 0:
				((CommandBuffer)(cmd)).SetGlobalTexture((string)("_Merge_VolumetricLightTexture"), ((Texture)(m_VolumetricLightBlurRT)));
				return;
			case 2:
				num = (_settings.enableBlur ? 0 : 1);
				break;
			case 1:
				((CommandBuffer)(cmd)).SetGlobalTexture((string)("_Merge_VolumetricLightTexture"), ((((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _lightRT)))->id)));
				return;
			}
		}
	}

	public unsafe override void OnCameraCleanup(CommandBuffer cmd)
	{
		((ScriptableRenderPass)(this)).OnCameraCleanup((CommandBuffer)(cmd));
		((CommandBuffer)(cmd)).ReleaseTemporaryRT((((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _lightRT)))->id));
		((CommandBuffer)(cmd)).SetGlobalInt((string)("_Merge_EnableVolumetricLight"), (ExprUtility.Multiply((-1691519837), (0))));
	}

	public unsafe void ReleaseHistoryRT()
	{
		((VolumetricLightPass)(this)).ReleaseTemporalHistory();
		VolumetricLightPass.ReleaseTexture(ref m_VolumetricObjectMotionRT);
		VolumetricLightPass.ReleaseTexture(ref m_VolumetricLightBlurRT);
	}

	private unsafe void ReleaseTemporalHistory()
	{
		VolumetricLightPass.ReleaseTexture(ref ((VolumetricLightPass)(this))._HistoryRT[0]);
		VolumetricLightPass.ReleaseTexture(ref ((VolumetricLightPass)(this))._HistoryRT[ExprUtility.Xor((-2097817526), (-2097817525))]);
		((VolumetricLightPass)(this)).curRtIndex = (-1);
		m_HistorySamples = 0;
	}

	private static void ReleaseTexture(ref RenderTexture rt)
	{
				goto __obf_state_50_default;
		__obf_state_50_default:
			if ((UnityEngine.Object)(rt) != (UnityEngine.Object)(null))
			{
				goto __obf_state_50_0;
			}
			goto IL_003b;
		__obf_state_50_0:
			RenderTexture.ReleaseTemporary((RenderTexture)(rt));
			goto IL_003b;
		__obf_state_50_1:
			{
				rt = null;
				return;
			}
		IL_003b:
			goto __obf_state_50_1;


	}

	private unsafe void ConfigureColorTextureDesc(ref RenderTextureDescriptor descriptor, RenderTextureFormat textureFormat)
	{
		((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->msaaSamples = (1);
		((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->depthBufferBits = (0);
		((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->width = (Mathf.Max((1), ((int)ExprUtility.Multiply((((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->width), (_settings._Scale)))));
		((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->height = (Mathf.Max((ExprUtility.Xor((-2097817526), (-2097817525))), ((int)ExprUtility.Multiply((((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->height), (_settings._Scale)))));
		((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->colorFormat = (RenderTextureFormat)((int)textureFormat);
	}

	private unsafe static bool MatchesDescriptor(RenderTexture rt, in RenderTextureDescriptor descriptor)
	{
				goto __obf_state_51_default;
		__obf_state_51_6:
			if (((Texture)(rt)).dimension == ((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->dimension)
			{
				goto __obf_state_51_4;
			}
			goto IL_0081;
		__obf_state_51_4:
			return ((RenderTexture)(rt)).volumeDepth == ((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->volumeDepth;
		__obf_state_51_default:
			if ((UnityEngine.Object)(rt) != (UnityEngine.Object)(null))
			{
				goto __obf_state_51_2;
			}
			goto IL_0081;
		__obf_state_51_5:
			if (((Texture)(rt)).height == ((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->height)
			{
				goto __obf_state_51_1;
			}
			goto IL_0081;
		__obf_state_51_2:
			if (((RenderTexture)(rt)).IsCreated())
			{
				goto __obf_state_51_3;
			}
			goto IL_0081;
		__obf_state_51_3:
			if (((Texture)(rt)).width == ((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->width)
			{
				goto __obf_state_51_5;
			}
			goto IL_0081;
		__obf_state_51_1:
			{
				GraphicsFormat graphicsFormat = ((RenderTexture)(rt)).graphicsFormat;
				RenderTextureDescriptor renderTextureDescriptor = descriptor;
				if (graphicsFormat == ((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->graphicsFormat)
				{
					goto __obf_state_51_6;
				}
				goto IL_0081;
			}
		__obf_state_51_7:
			{
				return (byte)(0) != 0;
			}
		IL_0081:
			goto __obf_state_51_7;


	}

	private unsafe static RenderTexture GetRenderTexture(string name, in RenderTextureDescriptor descriptor, RenderTexture rt)
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				if (VolumetricLightPass.MatchesDescriptor((RenderTexture)(rt), in *(RenderTextureDescriptor*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor))))
				{
					return rt;
				}
				break;
			case 1:
				VolumetricLightPass.ReleaseTexture(ref *(RenderTexture*)((UIntPtr)(&rt)));
				rt = RenderTexture.GetTemporary((descriptor));
				((Texture)(rt)).filterMode = (FilterMode)(1);
				((Texture)(rt)).wrapMode = (TextureWrapMode)(1);
				((UnityEngine.Object)(rt)).name = (string)(name);
				return rt;
			}
			num = 1;
		}
	}

	public void SetKeyword(CommandBuffer cmd, string key, bool jud, bool debug)
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			case 1:
				((CommandBuffer)(cmd)).EnableShaderKeyword((string)(key));
				return;
			default:
				num = ((jud | debug) ? 1 : 2);
				break;
			case 2:
				((CommandBuffer)(cmd)).DisableShaderKeyword((string)(key));
				return;
			}
		}
	}

	static VolumetricLightPass()
	{
		string[] array = new string[2];
		array[0] = "_History_Light1_RT";
		array[1] = "_History_Light2_RT";
		LightTexNames = array;
		_VOLUMETRIC_LIGHT_HISTORY_BLEND_PARAMS = Shader.PropertyToID((string)("_VolumetricLightHistoryBlendParams"));
		_VOLUMETRIC_LIGHT_MOTION_TEXTURE = Shader.PropertyToID((string)("_VolumetricLightMotionTexture"));
		_VOLUMETRIC_LIGHT_HISTORY_TEXTURE = Shader.PropertyToID((string)("_VolumetricLightHistoryTexture"));
		_VOLUMETRIC_LIGHT_TEXTURE = Shader.PropertyToID((string)("_VolumetricLightTexture"));
		k_VOLUMETRIC_LIGHT_NOISE_ENABLE = "_VOLUMETRIC_LIGHT_NOISE_ENABLE";
		k_VOLUMETRIC_LIGHT_SHADOW_ENABLE = "_VOLUMETRIC_LIGHT_SHADOW_ENABLE";
		k_VOLUMETRIC_LIGHT_DEPTHTEX_ENABLE = "_VOLUMETRIC_LIGHT_DEPTHTEX_ENABLE";
		m_VolumetricLightRenderTargetName = "VolumetricLightTarget_RT";
		m_VolumetricLightMotionName = "VolumetricLightMotion_RT";
		m_VolumetricLightBlurName = "VolumetricLightBlur_RT";
	}
}
