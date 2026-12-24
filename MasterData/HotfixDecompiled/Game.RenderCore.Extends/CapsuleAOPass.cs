public class CapsuleAOPass : ScriptableRenderPass
{
	private CapsuleAOSettings settings;

	private Material material;

	private RenderTargetHandle m_CapsuleAORT;

	private RenderTextureDescriptor m_Descriptor;

	private CapsuleAO capsuelAOVolume;

	private static readonly int s_CapsuleAO_CharacterCountId = Shader.PropertyToID((string)("_CapsuleAO_CharacterCount"));

	private static readonly int s_CapsuleAO_GlobalCapsuleRadiusId = Shader.PropertyToID((string)("_CapsuleAO_GlobalCapsuleRadius"));

	private static readonly int s_CapsuleAO_PositionAndDistanceArrayId = Shader.PropertyToID((string)("_CapsuleAO_PositionAndDistanceArray"));

	private static readonly int s_CapsuleAO_StartIDArrayId = Shader.PropertyToID((string)("_CapsuleAO_StartIDArray"));

	private static readonly int s_CapsuleAO_EndIDArrayId = Shader.PropertyToID((string)("_CapsuleAO_EndIDArray"));

	private static readonly int s_CapsuleAO_ShadowStartIDArrayId = Shader.PropertyToID((string)("_CapsuleAO_ShadowStartIDArray"));

	private static readonly int s_CapsuleAO_ShadowEndIDArrayId = Shader.PropertyToID((string)("_CapsuleAO_ShadowEndIDArray"));

	private static readonly int s_CapsuleAO_CenterRadiusArrayId = Shader.PropertyToID((string)("_CapsuleAO_CenterRadiusArray"));

	private static readonly int s_CapsuleAO_OffsetDistanceArrayId = Shader.PropertyToID((string)("_CapsuleAO_OffsetDistanceArray"));

	private static readonly int s_CapsuleAO_LuminanceBlendId = Shader.PropertyToID((string)("_CapsuleAO_LuminanceBlend"));

	private static readonly int s_CapsuleAO_ParamsID = Shader.PropertyToID((string)("_CapsuleAO_Params"));

	private static readonly int s_BaseMapID = Shader.PropertyToID((string)("_BaseMap"));

	private ScriptableRenderer m_Renderer;

	public static readonly int _SourceSize = Shader.PropertyToID((string)("_SourceSize"));

	public unsafe CapsuleAOPass()
	{
		((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_CapsuleAORT)))->Init((string)("_CapsuleAOTempRT"));
		((ScriptableRenderPass)(this)).profilingSampler = (ProfilingSampler)(new ProfilingSampler("CapsuleAO"));
	}

	private void FetchVolumeComponent()
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				if ((UnityEngine.Object)(capsuelAOVolume) == (UnityEngine.Object)(null))
				{
					break;
				}
				return;
			case 1:
				capsuelAOVolume = ((VolumeStack)(((VolumeManager)(VolumeManager.instance)).stack)).GetComponent<CapsuleAO>();
				return;
			}
			num = 1;
		}
	}

	public void Setup(ScriptableRenderer renderer, CapsuleAOSettings settings, Material material)
	{
		m_Renderer = renderer;
		this.material = material;
		this.settings = settings;
		((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)((int)settings.RenderPassEvent);
	}

	public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
	{
				goto __obf_state_14_default;
		__obf_state_14_0:
			settings.LuminanceBlend = ((VolumeParameter<float>)(capsuelAOVolume.LuminanceBlend)).value;
			settings.AOScale = ((VolumeParameter<float>)(capsuelAOVolume.AOScale)).value;
			settings.ShadowIntensity = ((VolumeParameter<float>)(capsuelAOVolume.ShadowIntensity)).value;
			settings.ShadowSharpness = ((VolumeParameter<float>)(capsuelAOVolume.ShadowSharpness)).value;
			settings.AOIntensity = ((VolumeParameter<float>)(capsuelAOVolume.AOIntensity)).value;
			settings.GlobalCapsuleRadius = ((VolumeParameter<float>)(capsuelAOVolume.GlobalCapsuleRadius)).value;
			return;
		__obf_state_14_default:
			((CapsuleAOPass)(this)).FetchVolumeComponent();
			if ((UnityEngine.Object)(capsuelAOVolume) != (UnityEngine.Object)(null))
			{
				goto __obf_state_14_2;
			}
			return;
		__obf_state_14_2:
			if (((CapsuleAO)(capsuelAOVolume)).IsActive())
			{
				goto __obf_state_14_0;
			}
			return;


	}

	public unsafe override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
		float num2 = default;
				goto __obf_state_15_default;
		__obf_state_15_default:
			m_Descriptor = cameraTextureDescriptor;
			((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Descriptor)))->depthBufferBits = (0);
			((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Descriptor)))->msaaSamples = (1);
			num2 = settings.ScreenScale;
			if (settings.Quality == (CapsuleAOQuality)(1))
			{
				goto __obf_state_15_1;
			}
			goto IL_009a;
		__obf_state_15_1:
			if (num2 > 1671585825)
			{
				num2 = 1671585825;
			}
			goto IL_009a;
		__obf_state_15_0:
			{
				((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Descriptor)))->width = ((int)((float)((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Descriptor)))->width * num2));
				((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Descriptor)))->height = ((int)((float)((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Descriptor)))->height * num2));
				CapsuleAOPass.SetSourceSize((CommandBuffer)(cmd), (m_Descriptor));
				((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Descriptor)))->colorFormat = (RenderTextureFormat)(28);
				((CommandBuffer)(cmd)).GetTemporaryRT((((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_CapsuleAORT)))->id), (m_Descriptor), (FilterMode)(ExprUtility.Multiply((-1691519837), (0))));
				return;
			}
		IL_009a:
			goto __obf_state_15_0;


	}

	public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		int num = 1;
		CapsuleAOManager.AOShaderData aOShaderData = default;
		while (true)
		{
			switch (num)
			{
			case 0:
				aOShaderData = ((CapsuleAOManager)(CapsuleAOManager.instance)).GetAOShaderData();
				if (aOShaderData.characterCount != 0)
				{
					num = 4;
					break;
				}
				return;
			case 2:
				if (!((CapsuleAO)(capsuelAOVolume)).IsActive())
				{
					return;
				}
				num = 5;
				break;
			default:
				if ((UnityEngine.Object)(material) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 3;
				break;
			case 5:
				if (((Camera)(renderingData.cameraData.camera)).cameraType != (CameraType)(4))
				{
					num = 0;
					break;
				}
				return;
			case 3:
				if ((UnityEngine.Object)(capsuelAOVolume) != (UnityEngine.Object)(null))
				{
					num = 2;
					break;
				}
				return;
			case 4:
			{
				CommandBuffer commandBuffer = CommandBufferPool.Get();
				ProfilingScope profilingScope = new ProfilingScope(commandBuffer, ((ScriptableRenderPass)(this)).profilingSampler);
				try
				{
					switch (0)
					{
					default:
						((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
						((CommandBuffer)(commandBuffer)).Clear();
						((CapsuleAOPass)(this)).PrepareMaterial((CapsuleAOManager.AOShaderData)(aOShaderData));
						((CapsuleAOPass)(this)).RenderAndSetBaseMap((CommandBuffer)(commandBuffer), (((ScriptableRenderer)(m_Renderer)).cameraColorTarget), ((((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_CapsuleAORT)))->id)), (Material)(material), (0), (renderingData));
						((CapsuleAOPass)(this)).Render((CommandBuffer)(commandBuffer), (((ScriptableRenderer)(m_Renderer)).cameraColorTarget), (((ScriptableRenderer)(m_Renderer)).cameraDepthTarget), (Material)(material), (1), (renderingData));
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
		}
	}

	private void Render(CommandBuffer cmd, RenderTargetIdentifier target, RenderTargetIdentifier depth, Material mat, int passIndex, RenderingData renderingData)
	{
		((CommandBuffer)(cmd)).SetRenderTarget((target), (depth));
		((CommandBuffer)(cmd)).DrawMesh((Mesh)(RenderingUtils.fullscreenMesh), (Matrix4x4.identity), (Material)(mat), (0), (passIndex));
	}

	private void Render(CommandBuffer cmd, RenderTargetIdentifier target, Material material, int passIndex, RenderingData renderingData)
	{
		((CommandBuffer)(cmd)).SetRenderTarget((target), (RenderBufferLoadAction)(2), (RenderBufferStoreAction)(0), (target), (RenderBufferLoadAction)(2), (RenderBufferStoreAction)(3));
		((CommandBuffer)(cmd)).DrawMesh((Mesh)(RenderingUtils.fullscreenMesh), (Matrix4x4.identity), (Material)(material), (0), (passIndex));
	}

	private void RenderAndSetBaseMap(CommandBuffer cmd, RenderTargetIdentifier baseMap, RenderTargetIdentifier target, Material material, int passIndex, RenderingData renderingData)
	{
		((CommandBuffer)(cmd)).SetGlobalTexture((s_BaseMapID), (baseMap));
		((CapsuleAOPass)(this)).Render((CommandBuffer)(cmd), (target), (Material)(material), (passIndex), (renderingData));
	}

	private void PrepareMaterial(CapsuleAOManager.AOShaderData aoShaderData)
	{
		int num = 1;
		CapsuleAOQuality quality = default;
		while (true)
		{
			switch (num)
			{
			case 3:
				CoreUtils.SetKeyword((Material)(material), (string)("CAPSULEAO_LOW"), (((byte)(0))) != 0);
				return;
			case 2:
				if (quality == (CapsuleAOQuality)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					num = 0;
					continue;
				}
				return;
			case 0:
				CoreUtils.SetKeyword((Material)(material), (string)("CAPSULEAO_LOW"), (((byte)(1))) != 0);
				return;
			}
			((Material)(material)).SetInt((s_CapsuleAO_CharacterCountId), (aoShaderData.characterCount));
			((Material)(material)).SetVectorArray((s_CapsuleAO_PositionAndDistanceArrayId), (aoShaderData.posAndDistanceArray));
			((Material)(material)).SetFloatArray((s_CapsuleAO_StartIDArrayId), (aoShaderData.startIDArray));
			((Material)(material)).SetFloatArray((s_CapsuleAO_EndIDArrayId), (aoShaderData.endIDArray));
			((Material)(material)).SetFloatArray((s_CapsuleAO_ShadowStartIDArrayId), (aoShaderData.shadowStartIDArray));
			((Material)(material)).SetFloatArray((s_CapsuleAO_ShadowEndIDArrayId), (aoShaderData.shadowEndIDArray));
			((Material)(material)).SetVectorArray((s_CapsuleAO_CenterRadiusArrayId), (aoShaderData.centerRadiusArray));
			((Material)(material)).SetVectorArray((s_CapsuleAO_OffsetDistanceArrayId), (aoShaderData.offsetDistanceArray));
			((Material)(material)).SetFloat((s_CapsuleAO_LuminanceBlendId), (settings.LuminanceBlend));
			((Material)(material)).SetFloat((s_CapsuleAO_GlobalCapsuleRadiusId), (settings.GlobalCapsuleRadius));
			((Material)(material)).SetFloat((s_CapsuleAO_GlobalCapsuleRadiusId), (settings.GlobalCapsuleRadius));
			Vector4 vector = new Vector4(1908845755 - settings.ShadowIntensity, settings.ShadowSharpness, 1908845755 - settings.AOIntensity, settings.AOScale);
			((Material)(material)).SetVector((s_CapsuleAO_ParamsID), (vector));
			quality = settings.Quality;
			num = ((quality == CapsuleAOQuality.Default) ? 3 : 2);
		}
	}

	public unsafe override void FrameCleanup(CommandBuffer cmd)
	{
		if (cmd != null)
		{
			switch (0)
			{
			}
			((CommandBuffer)(cmd)).ReleaseTemporaryRT((((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_CapsuleAORT)))->id));
		}
	}

	internal unsafe static void SetSourceSize(CommandBuffer cmd, RenderTextureDescriptor desc)
	{
		float num = ((RenderTextureDescriptor*)((nint)(&desc)))->width;
		float num2 = ((RenderTextureDescriptor*)((nint)(&desc)))->height;
		((CommandBuffer)(cmd)).SetGlobalVector((_SourceSize), (new Vector4(num, num2, 1908845755 / num, 1908845755 / num2)));
	}
}
