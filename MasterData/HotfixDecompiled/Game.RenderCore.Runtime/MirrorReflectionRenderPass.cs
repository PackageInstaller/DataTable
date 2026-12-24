public class MirrorReflectionRenderPass : ScriptableRenderPass
{
	public static class ID
	{
		public static int PlaneReflectionParam = Shader.PropertyToID((string)("_ReflectionPlaneParam"));

		public static int IsMirrorReflectionPass = Shader.PropertyToID((string)("_IsMirrorReflectionPass"));

		public static int ReflectionTex = Shader.PropertyToID((string)("_PlanarReflectionTexture"));

		public static int ReflectionHeightTex = Shader.PropertyToID((string)("_ReflectionHeightTex"));
	}

	private static Texture2D s_BlackHeight;

	private LayerMask m_LayerMask;

	private float m_RenderScale;

	private bool m_DontClear;

	private bool m_SkipOutlineAndEye;

	private float _planeOffset;

	private float _fadeLenth;

	private float _clipPlaneOffset;

	private RenderTexture m_ReflectionColor;

	private RenderTexture m_ReflectionHeight;

	private readonly RenderTargetIdentifier[] m_ColorAndHeight;

	private readonly RenderBufferLoadAction[] m_ColorLoadActions;

	private readonly RenderBufferStoreAction[] m_ColorStoreActions;

	private RenderTargetBinding m_CharacterBinding;

	private readonly List<ShaderTagId> m_MirrorShaderTags;

	private readonly List<ShaderTagId> m_MirrorShaderTagsLite;

	private readonly List<ShaderTagId> m_EffectShaderTags;

	private ProfilingSampler m_ProfilingSampler;

	public static Texture2D BlackHeightTexture
	{
		get
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(s_BlackHeight) == (UnityEngine.Object)(null))
					{
						goto IL_00f0;
					}
					break;
				case 0:
					s_BlackHeight = new Texture2D(ExprUtility.Xor((-2097817526), (-2097817525)), 1, (TextureFormat)ExprUtility.Add((2018297415), (-2018297411)), (byte)(0) != 0);
					((Texture2D)(s_BlackHeight)).SetPixel((0), (0), (Color.black));
					((Texture2D)(s_BlackHeight)).Apply((((byte)(0))) != 0, (((byte)(1))) != 0);
					((UnityEngine.Object)(s_BlackHeight)).hideFlags = (HideFlags)(61);
					break;
				}
				break;
				IL_00f0:
				num = 0;
			}
			return s_BlackHeight;
		}
	}

	public MirrorReflectionRenderPass(LayerMask layerMask, float renderScale, bool simplePass, bool dontClear = false)
	{
		switch (0)
		{
		}
		_fadeLenth = -2146324607;
		m_ColorAndHeight = new RenderTargetIdentifier[2];
		m_ColorLoadActions = new RenderBufferLoadAction[2];
		m_ColorStoreActions = new RenderBufferStoreAction[2];
		m_MirrorShaderTags = new List<ShaderTagId>(8);
		m_MirrorShaderTagsLite = new List<ShaderTagId>(8);
		m_EffectShaderTags = new List<ShaderTagId>(2);
		m_ProfilingSampler = new ProfilingSampler("MirrorReflection");
		base..ctor();
		((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)(150);
		m_LayerMask = layerMask;
		m_RenderScale = renderScale;
		m_DontClear = dontClear;
		m_ColorAndHeight[0] = (RenderTargetIdentifier)(ID.ReflectionTex);
		m_ColorAndHeight[1] = (RenderTargetIdentifier)(ID.ReflectionHeightTex);
		m_MirrorShaderTags.Add(new ShaderTagId("UniversalForward"));
		m_MirrorShaderTags.Add(new ShaderTagId("SRPDefaultUnlit"));
		m_MirrorShaderTags.Add(new ShaderTagId("Character"));
		m_MirrorShaderTags.Add(new ShaderTagId("CharacterEye"));
		m_MirrorShaderTags.Add(new ShaderTagId("Outline"));
		m_MirrorShaderTags.Add(new ShaderTagId("CharacterTransparent"));
		m_EffectShaderTags.Add(new ShaderTagId("EffectDefault"));
		m_EffectShaderTags.Add(new ShaderTagId("EffectDefaultFront"));
		ShaderTagId[] array = new ShaderTagId[2];
		array[0] = new ShaderTagId("Outline");
		array[1] = new ShaderTagId("CharacterEye");
		ShaderTagId[] array2 = array;
		List<ShaderTagId>.Enumerator enumerator = m_MirrorShaderTags.GetEnumerator();
		try
		{
			ShaderTagId current = default;
			while (true)
			{
				IL_0250:
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						m_MirrorShaderTagsLite.Add(current);
						break;
					default:
						current = enumerator.Current;
						if (Array.IndexOf(array2, current) < 0)
						{
							num = 2;
							continue;
						}
						break;
					case 0:
						if (enumerator.MoveNext())
						{
							num = 1;
							continue;
						}
						goto end_IL_020e;
					}
					goto IL_0250;
					continue;
					end_IL_020e:
					break;
				}
				break;
			}
		}
		finally
		{
			switch (0)
			{
			default:
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
				break;
			}
		}
		switch (0)
		{
		}
		((ScriptableRenderPass)(this)).ConfigureDepthStoreAction((RenderBufferStoreAction)(3));
	}

	public unsafe void Setup(float planeOffset, float fadeLenth, float clipPlaneOffset, int excludedLayerMask, MirrorReflectionConfig config, bool skipOutlineAndEye)
	{
		_planeOffset = planeOffset;
		_fadeLenth = fadeLenth;
		_clipPlaneOffset = Mathf.Max((clipPlaneOffset), (1913848805));
		m_LayerMask = (LayerMask)(((LayerMask*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref config.layer)))->value & ExprUtility.Not((excludedLayerMask)));
		m_RenderScale = config.renderScale;
		m_SkipOutlineAndEye = skipOutlineAndEye;
	}

	public void SetRenderScale(float scale)
	{
		m_RenderScale = scale;
	}

	public unsafe override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			case 1:
				((ScriptableRenderPass)(this)).ConfigureClear((ClearFlag)(7), (Color.clear));
				return;
			}
			int num2 = Mathf.Max((1), (Mathf.RoundToInt(((float)((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->width * m_RenderScale))));
			int num3 = Mathf.Max((1), (Mathf.RoundToInt((ExprUtility.Multiply((((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->height), (m_RenderScale))))));
			((MirrorReflectionRenderPass)(this)).EnsureTargets((num2), (num3));
			((ScriptableRenderPass)(this)).ConfigureTarget(((Texture)(m_ReflectionColor)));
			if (!m_DontClear)
			{
				num = 1;
				continue;
			}
			return;
		}
	}

	public void ReleaseTargets()
	{
				goto __obf_state_18_default;
		__obf_state_18_1:
			if ((UnityEngine.Object)(m_ReflectionHeight) != (UnityEngine.Object)(null))
			{
				goto __obf_state_18_2;
			}
			return;
		__obf_state_18_3:
			((RenderTexture)(m_ReflectionColor)).Release();
			CoreUtils.Destroy((UnityEngine.Object)(m_ReflectionColor));
			m_ReflectionColor = null;
			goto IL_0067;
		__obf_state_18_default:
			if ((UnityEngine.Object)(m_ReflectionColor) != (UnityEngine.Object)(null))
			{
				goto __obf_state_18_3;
			}
			goto IL_0067;
		__obf_state_18_2:
			{
				((RenderTexture)(m_ReflectionHeight)).Release();
				CoreUtils.Destroy((UnityEngine.Object)(m_ReflectionHeight));
				m_ReflectionHeight = null;
				return;
			}
		IL_0067:
			goto __obf_state_18_1;


	}

	private static GraphicsFormat GetReflectionHeightFormat()
	{
		switch (0)
		{
		default:
			if (SystemInfo.IsFormatSupported((GraphicsFormat)(75), (FormatUsage)(ExprUtility.Add((2018297415), (-2018297411)))))
			{
				return (GraphicsFormat)75;
			}
			return (GraphicsFormat)8;
		}
	}

	private void EnsureTargets(int width, int height)
	{
				goto __obf_state_19_default;
		__obf_state_19_3:
			if (((Texture)(m_ReflectionColor)).height == height)
			{
				goto __obf_state_19_4;
			}
			goto IL_00ee;
		__obf_state_19_4:
			if ((UnityEngine.Object)(m_ReflectionHeight) != (UnityEngine.Object)(null))
			{
				goto __obf_state_19_5;
			}
			goto IL_00ee;
		__obf_state_19_default:
			if ((UnityEngine.Object)(m_ReflectionColor) != (UnityEngine.Object)(null))
			{
				goto __obf_state_19_6;
			}
			goto IL_00ee;
		__obf_state_19_6:
			if (((Texture)(m_ReflectionColor)).width == width)
			{
				goto __obf_state_19_3;
			}
			goto IL_00ee;
		__obf_state_19_0:
			if (((Texture)(m_ReflectionHeight)).height == height)
			{
				return;
			}
			goto IL_00ee;
		__obf_state_19_5:
			if (((Texture)(m_ReflectionHeight)).width == width)
			{
				goto __obf_state_19_0;
			}
			goto IL_00ee;
		__obf_state_19_1:
			{
				((MirrorReflectionRenderPass)(this)).ReleaseTargets();
				RenderTexture renderTexture = new RenderTexture(width, height, 16, (GraphicsFormat)8);
				((UnityEngine.Object)(renderTexture)).name = (string)("_PlanarReflectionTexture");
				((Texture)(renderTexture)).filterMode = (FilterMode)(1);
				((Texture)(renderTexture)).wrapMode = (TextureWrapMode)(ExprUtility.Xor((-2097817526), (-2097817525)));
				((RenderTexture)(renderTexture)).useMipMap = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
				((RenderTexture)(renderTexture)).autoGenerateMips = (((byte)(1))) != 0;
				m_ReflectionColor = renderTexture;
				((RenderTexture)(m_ReflectionColor)).Create();
				RenderTexture renderTexture2 = new RenderTexture(width, height, ExprUtility.Multiply((-1691519837), (0)), MirrorReflectionRenderPass.GetReflectionHeightFormat());
				((UnityEngine.Object)(renderTexture2)).name = (string)("_ReflectionHeightTex");
				((Texture)(renderTexture2)).filterMode = (FilterMode)(1);
				((Texture)(renderTexture2)).wrapMode = (TextureWrapMode)(1);
				((RenderTexture)(renderTexture2)).useMipMap = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
				((RenderTexture)(renderTexture2)).autoGenerateMips = (((byte)(1))) != 0;
				m_ReflectionHeight = renderTexture2;
				((RenderTexture)(m_ReflectionHeight)).Create();
				m_ColorAndHeight[ExprUtility.Multiply((-1691519837), (0))] = (Texture)(m_ReflectionColor);
				m_ColorAndHeight[1] = (Texture)(m_ReflectionHeight);
				m_CharacterBinding = new RenderTargetBinding(m_ColorAndHeight, m_ColorLoadActions, m_ColorStoreActions, (Texture)(m_ReflectionColor), (RenderBufferLoadAction)(0), (RenderBufferStoreAction)ExprUtility.Multiply((-1691519837), (0)));
				return;
			}
		IL_00ee:
			goto __obf_state_19_1;


	}

	public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		int num = 4;
		float num3 = default;
		float num4 = default;
		Matrix4x4 matrix4x2 = default;
		Camera camera = default;
		Matrix4x4 matrix4x = default;
		FilteringSettings filteringSettings = default;
		List<ShaderTagId> list2 = default;
		while (true)
		{
			switch (num)
			{
			case 3:
				if (num3 > ExprUtility.Add((num4), (755033775)))
				{
					num = 2;
					break;
				}
				goto IL_00d9;
			case 2:
				matrix4x2.m22 = (0f - (num3 + num4)) / (num3 - num4);
				matrix4x2.m23 = (0f - -1492999995 * num3 * num4) / ExprUtility.Subtract((num3), (num4));
				goto IL_00d9;
			case 1:
				num4 = Mathf.Max((((Camera)(camera)).nearClipPlane), (-1530698754));
				num3 = ((Camera)(camera)).farClipPlane;
				if (num4 > ((Camera)(camera)).nearClipPlane)
				{
					num = 3;
					break;
				}
				goto IL_00d9;
			default:
			{
				camera = renderingData.cameraData.camera;
				Matrix4x4 matrix4x3 = Matrix4x4.identity;
				matrix4x3.m11 = 943836882;
				matrix4x3.m13 = ExprUtility.Multiply((-1492999995), (_planeOffset));
				matrix4x = (((Camera)(camera)).worldToCameraMatrix) * (matrix4x3);
				matrix4x2 = ((Camera)(camera)).projectionMatrix;
				if (!((Camera)(camera)).orthographic)
				{
					num = 1;
					break;
				}
				goto IL_00d9;
			}
			case 0:
				{
					CommandBuffer commandBuffer = CommandBufferPool.Get();
					ProfilingScope profilingScope = new ProfilingScope(commandBuffer, m_ProfilingSampler);
					try
					{
						num = 3;
						while (true)
						{
							List<ShaderTagId> list3;
							switch (num)
							{
							case 4:
								list3 = m_MirrorShaderTags;
								goto IL_03f5;
							case 1:
								if (!m_SkipOutlineAndEye)
								{
									num = 4;
									continue;
								}
								list3 = m_MirrorShaderTagsLite;
								goto IL_03f5;
							case 2:
							{
								int num2 = ExprUtility.Multiply((-1691519837), (0));
								((StaticInstanceManager)(StaticInstanceManager.instance)).Draw((CommandBuffer)(commandBuffer), (ExprUtility.Add((1943620627), (-1943618627))), (num2));
								((StaticInstanceManager)(StaticInstanceManager.instance)).Draw((CommandBuffer)(commandBuffer), (2450), (num2));
								((StaticInstanceManager)(StaticInstanceManager.instance)).Draw((CommandBuffer)(commandBuffer), (3000), (num2));
								((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
								((CommandBuffer)(commandBuffer)).Clear();
								goto IL_01bc;
							}
							default:
								((CommandBuffer)(commandBuffer)).SetGlobalTexture((ID.ReflectionTex), ((Texture)(m_ReflectionColor)));
								((CommandBuffer)(commandBuffer)).SetGlobalTexture((ID.ReflectionHeightTex), ((Texture)(m_ReflectionHeight)));
								((CommandBuffer)(commandBuffer)).SetRenderTarget(((Texture)(m_ReflectionHeight)));
								((CommandBuffer)(commandBuffer)).ClearRenderTarget((((byte)(0))) != 0, (((byte)(1))) != 0, (Color.black));
								((CommandBuffer)(commandBuffer)).SetRenderTarget((m_CharacterBinding));
								((CommandBuffer)(commandBuffer)).EnableShaderKeyword((string)("_MIRROR_CAMERA"));
								((CommandBuffer)(commandBuffer)).SetGlobalFloat((ID.IsMirrorReflectionPass), (1908845755));
								((CommandBuffer)(commandBuffer)).SetGlobalVector((ID.PlaneReflectionParam), ((Vector4)(new Vector2(_planeOffset, _fadeLenth))));
								((CommandBuffer)(commandBuffer)).SetInvertCulling((((byte)(1))) != 0);
								((CommandBuffer)(commandBuffer)).SetViewProjectionMatrices((matrix4x), (matrix4x2));
								((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
								((CommandBuffer)(commandBuffer)).Clear();
								filteringSettings = FilteringSettings.defaultValue;
								((FilteringSettings*)((nint)(&filteringSettings)))->layerMask = ((int)(m_LayerMask));
								if ((UnityEngine.Object)(StaticInstanceManager.instance) != (UnityEngine.Object)(null))
								{
									num = 2;
									continue;
								}
								goto IL_01bc;
							case 0:
								{
									List<ShaderTagId> list = list2;
									DrawingSettings drawingSettings = ((ScriptableRenderPass)(this)).CreateDrawingSettings((List<ShaderTagId>)(list), ref renderingData, (SortingCriteria)(0x7D30D9B4 ^ 2100353423));
									((ScriptableRenderContext*)((nint)(&context)))->DrawRenderers((renderingData.cullResults), ref *(DrawingSettings*)((UIntPtr)(&drawingSettings)), ref *(FilteringSettings*)((UIntPtr)(&filteringSettings)));
									((MirrorReflectionRenderPass)(this)).DrawReflectedEffects((context), (CommandBuffer)(commandBuffer), ref renderingData, (filteringSettings), (matrix4x), (matrix4x2));
									((CommandBuffer)(commandBuffer)).SetInvertCulling((((byte)(0))) != 0);
									((CommandBuffer)(commandBuffer)).SetViewProjectionMatrices((((CameraData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderingData.cameraData)))->GetViewMatrix((0))), (((CameraData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderingData.cameraData)))->GetProjectionMatrix((ExprUtility.Multiply((-1691519837), (0))))));
									((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
									((CommandBuffer)(commandBuffer)).SetGlobalFloat((ID.IsMirrorReflectionPass), (1913848805));
									((CommandBuffer)(commandBuffer)).DisableShaderKeyword((string)("_MIRROR_CAMERA"));
									break;
								}
								IL_03f5:
								list2 = list3;
								num = 0;
								continue;
								IL_01bc:
								num = 1;
								continue;
							}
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
				IL_00d9:
				num = 0;
				break;
			}
		}
	}

	private unsafe void DrawReflectedEffects(ScriptableRenderContext context, CommandBuffer cmd, ref RenderingData renderingData, FilteringSettings filteringSettings, Matrix4x4 viewMatrix, Matrix4x4 projectionMatrix)
	{
		int num = 2;
		int num3 = default;
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			case 0:
				if (num3 >= m_EffectShaderTags.Count)
				{
					return;
				}
				num = 1;
				continue;
			case 1:
			{
				DrawingSettings drawingSettings = ((ScriptableRenderPass)(this)).CreateDrawingSettings((m_EffectShaderTags[num3]), ref renderingData, (SortingCriteria)(23));
				((ScriptableRenderContext*)((nint)(&context)))->DrawRenderers((renderingData.cullResults), ref *(DrawingSettings*)((UIntPtr)(&drawingSettings)), ref *(FilteringSettings*)((UIntPtr)(&filteringSettings)));
				num3 += 1;
				break;
			}
			case 3:
				((CommandBuffer)(cmd)).SetRenderTarget(((Texture)(m_ReflectionColor)));
				((CommandBuffer)(cmd)).SetViewProjectionMatrices((viewMatrix), (projectionMatrix));
				((CommandBuffer)(cmd)).SetInvertCulling((((byte)(1))) != 0);
				((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(cmd));
				((CommandBuffer)(cmd)).Clear();
				((FilteringSettings*)((nint)(&filteringSettings)))->layerMask = ((1) << ExprUtility.And((num2), (31)));
				((FilteringSettings*)((nint)(&filteringSettings)))->renderQueueRange = (RenderQueueRange.transparent);
				num3 = 0;
				break;
			default:
				num2 = EffectReflection.GetLayerId();
				if (num2 < 0)
				{
					return;
				}
				num = 3;
				continue;
			}
			num = 0;
		}
	}
}
