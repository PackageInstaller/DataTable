public class EffectOffTheScreenPass : ScriptableRenderPass
{
	private const string profilerTag = "Effect Off The Screen Pass";

	private ProfilingSampler _profilingSampler;

	private EffectOffTheScreenFeature.EffectOffTheScreenSetting _setting;

	private ScriptableRenderer _renderer;

	private RenderTextureDescriptor effectColorRTDescriptor;

	private RenderTextureDescriptor effectDepthRTDescriptor;

	private RenderTargetHandle _EffectColorRT;

	private RenderTargetHandle _EffectDepthRT;

	private RenderTexture tempDepth;

	public List<ShaderTagId> shaderTagIdList;

	public Material mergeMaterial;

	public Material downSamplingDepthMaterial;

	private int layerMask;

	private UniversalRenderPipelineAsset urpAsset;

	private RenderTextureFormat supportRTFormat;

	public float effectColorRTScale;

	public float depthRTScale;

	private static readonly string effectColorRTName = "_EffectColorRT";

	private static readonly int scaledScreenParams = Shader.PropertyToID((string)("_ScaledScreenParams"));

	private static readonly string cameraFOV = "_CameraFOV";

	internal const string enableLowResDepthTexKeyWord = "_LOW_RES_DEPTH_ON";

	internal const string enableFullResDepthTexKeyWord = "_FULL_RES_DEPTH_ON";

	private static readonly string lowResDepthTexScale = "_LowResDepthResolutionScale";

	private static readonly string lowResDepthTex = "_LowResDepth";

	public void Dispose()
	{
				goto __obf_state_21_default;
		__obf_state_21_1:
			if ((UnityEngine.Object)(downSamplingDepthMaterial))
			{
				goto __obf_state_21_2;
			}
			goto IL_008f;
		__obf_state_21_5:
			RenderUtility.SafeDestroy((UnityEngine.Object)(mergeMaterial));
			goto IL_005f;
		__obf_state_21_0:
			if ((UnityEngine.Object)(tempDepth) != (UnityEngine.Object)(null))
			{
				goto __obf_state_21_4;
			}
			return;
		__obf_state_21_2:
			RenderUtility.SafeDestroy((UnityEngine.Object)(downSamplingDepthMaterial));
			goto IL_008f;
		__obf_state_21_4:
			RenderTexture.ReleaseTemporary((RenderTexture)(tempDepth));
			tempDepth = null;
			return;
		__obf_state_21_default:
			{
				if ((UnityEngine.Object)(mergeMaterial))
				{
					goto __obf_state_21_5;
				}
				goto IL_005f;
			}
		IL_008f:
			goto __obf_state_21_0;
		IL_005f:
			goto __obf_state_21_1;


	}

	public void Setup(EffectOffTheScreenFeature.EffectOffTheScreenSetting setting, ScriptableRenderer renderer)
	{
		_setting = setting;
		_renderer = renderer;
		((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)((int)(setting._event - 2));
		((EffectOffTheScreenPass)(this)).CreateMaterial((EffectOffTheScreenFeature.EffectOffTheScreenSetting)(_setting));
		effectColorRTScale = _setting.effectRTResolutionScale;
		depthRTScale = _setting.depthRTResolutionScale;
		urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
	}

	public void CreateMaterial(EffectOffTheScreenFeature.EffectOffTheScreenSetting setting)
	{
				goto __obf_state_22_default;
		__obf_state_22_0:
			downSamplingDepthMaterial = new Material(setting.downSamplingDepthShader);
			return;
		__obf_state_22_2:
			mergeMaterial = new Material(setting.mergeShader);
			goto IL_0070;
		__obf_state_22_3:
			if (!(UnityEngine.Object)(downSamplingDepthMaterial))
			{
				goto __obf_state_22_0;
			}
			return;
		__obf_state_22_default:
			{
				if (!(UnityEngine.Object)(mergeMaterial))
				{
					goto __obf_state_22_2;
				}
				goto IL_0070;
			}
		IL_0070:
			goto __obf_state_22_3;


	}

	public unsafe EffectOffTheScreenPass()
	{
		int num = 0;
		EffectOffTheScreenPass effectOffTheScreenPass3 = default;
		EffectOffTheScreenPass effectOffTheScreenPass = default;
		int num2 = default;
		while (true)
		{
			EffectOffTheScreenPass effectOffTheScreenPass2;
			int num3;
			switch (num)
			{
			case 1:
				effectOffTheScreenPass2 = effectOffTheScreenPass3;
				num3 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_01b1;
			case 3:
				effectOffTheScreenPass2 = effectOffTheScreenPass3;
				num3 = 2;
				goto IL_01b1;
			case 2:
				{
					effectOffTheScreenPass.supportRTFormat = (RenderTextureFormat)num2;
					return;
				}
				IL_01b1:
				num2 = num3;
				effectOffTheScreenPass = effectOffTheScreenPass2;
				num = 2;
				continue;
			}
			_profilingSampler = new ProfilingSampler("Effect Off The Screen Pass");
			shaderTagIdList = new List<ShaderTagId>(6)
			{
				new ShaderTagId("EffectDefault"),
				new ShaderTagId("EffectDefaultFront"),
				new ShaderTagId("AuraOutline"),
				new ShaderTagId("CharacterTransparent"),
				new ShaderTagId("TransparentOutline"),
				new ShaderTagId("Malfunction")
			};
			layerMask = ~(((1) << ExprUtility.And((LayerMask.NameToLayer((string)("NotEffect"))), (ExprUtility.Add((-883016648), (883016679))))) | (ExprUtility.Xor((-2097817526), (-2097817525)) << (LayerMask.NameToLayer((string)("NotEffect2")) & (31))));
			effectColorRTScale = 1908845755;
			depthRTScale = 1671585825;
			base..ctor();
			((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _EffectColorRT)))->Init((string)("_EffectColorRT"));
			((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _EffectDepthRT)))->Init((string)("_EffectDepthRT"));
			if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)(2)))
			{
				effectOffTheScreenPass3 = this;
				num = 1;
			}
			else
			{
				effectOffTheScreenPass3 = this;
				num = 3;
			}
		}
	}

	public unsafe override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
		int num = 9;
		RenderTexture renderTexture2 = default;
		int num5 = default;
		RenderTexture renderTexture4 = default;
		int num6 = default;
		bool flag = default;
		int num4 = default;
		int num3 = default;
		while (true)
		{
			RenderTexture renderTexture;
			int num2;
			int num7;
			switch (num)
			{
			case 2:
				renderTexture = renderTexture2;
				num2 = 1;
				goto IL_0356;
			case 3:
				Shader.DisableKeyword((string)("_FULL_RES_DEPTH_ON"));
				return;
			case 0:
				num7 = ((num5 == ((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->height) ? 1 : 0);
				goto IL_032f;
			default:
				effectColorRTDescriptor = RenderUtility.GetNewRenderTextureDescriptor((cameraTextureDescriptor));
				((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref effectColorRTDescriptor)))->width = (Mathf.CeilToInt(((float)((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->width * effectColorRTScale)));
				((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref effectColorRTDescriptor)))->height = (Mathf.CeilToInt(((float)((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->height * effectColorRTScale)));
				((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref effectColorRTDescriptor)))->colorFormat = (RenderTextureFormat)((int)supportRTFormat);
				((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref effectColorRTDescriptor)))->depthBufferBits = (0);
				effectDepthRTDescriptor = RenderUtility.GetNewRenderTextureDescriptor((cameraTextureDescriptor));
				((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref effectDepthRTDescriptor)))->width = (Mathf.CeilToInt(((float)((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->width * effectColorRTScale)));
				((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref effectDepthRTDescriptor)))->height = (Mathf.CeilToInt(((float)((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->height * effectColorRTScale)));
				((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref effectDepthRTDescriptor)))->colorFormat = (RenderTextureFormat)(1);
				((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref effectDepthRTDescriptor)))->depthBufferBits = (((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->depthBufferBits);
				num = ((!_setting.enableDepthRTScale) ? 8 : 7);
				break;
			case 5:
				((Texture)(renderTexture4)).filterMode = (FilterMode)(num6);
				((UnityEngine.Object)(tempDepth)).name = (string)(lowResDepthTex);
				((Material)(downSamplingDepthMaterial)).SetFloat((string)(lowResDepthTexScale), (depthRTScale));
				Shader.SetGlobalTexture((string)(lowResDepthTex), (Texture)(tempDepth));
				Shader.EnableKeyword((string)("_LOW_RES_DEPTH_ON"));
				num = (flag ? 10 : 3);
				break;
			case 4:
				num7 = 0;
				goto IL_032f;
			case 7:
				num4 = Mathf.CeilToInt(((float)((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->width * depthRTScale));
				num5 = Mathf.CeilToInt(((float)((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->height * depthRTScale));
				num = ((num4 != ((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->width) ? 4 : 0);
				break;
			case 1:
			{
				flag = (byte)num3 != 0;
				tempDepth = RenderTexture.GetTemporary((num4), (num5), (0), (RenderTextureFormat)(ExprUtility.Add((1343776737), (-1343776723))));
				RenderTexture renderTexture3 = tempDepth;
				if (!flag)
				{
					renderTexture2 = renderTexture3;
					num = 2;
				}
				else
				{
					renderTexture2 = renderTexture3;
					num = 6;
				}
				break;
			}
			case 10:
				Shader.EnableKeyword((string)("_FULL_RES_DEPTH_ON"));
				return;
			case 6:
				renderTexture = renderTexture2;
				num2 = 0;
				goto IL_0356;
			case 8:
				{
					Shader.DisableKeyword((string)("_LOW_RES_DEPTH_ON"));
					Shader.DisableKeyword((string)("_FULL_RES_DEPTH_ON"));
					return;
				}
				IL_0356:
				num6 = num2;
				renderTexture4 = renderTexture;
				num = 5;
				break;
				IL_032f:
				num3 = num7;
				num = 1;
				break;
			}
		}
	}

	private unsafe void GetEffectColorAndDepthRT(CommandBuffer cmd)
	{
		_ = _EffectColorRT;
		((CommandBuffer)(cmd)).ReleaseTemporaryRT((((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _EffectColorRT)))->id));
		((CommandBuffer)(cmd)).GetTemporaryRT((((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _EffectColorRT)))->id), (effectColorRTDescriptor), (FilterMode)(0));
		_ = _EffectDepthRT;
		((CommandBuffer)(cmd)).ReleaseTemporaryRT((((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _EffectDepthRT)))->id));
		((CommandBuffer)(cmd)).GetTemporaryRT((((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _EffectDepthRT)))->id), (effectDepthRTDescriptor), (FilterMode)(0));
	}

	public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		int num = 1;
		EffectHighQualityBloom effectHighQualityBloom = default;
		Camera camera = default;
		float num2 = default;
		float num3 = default;
		while (true)
		{
			switch (num)
			{
			default:
				effectHighQualityBloom = ((VolumeStack)(((VolumeManager)(VolumeManager.instance)).stack)).GetComponent<EffectHighQualityBloom>();
				camera = renderingData.cameraData.camera;
				if (((Camera)(camera)).cameraType == (CameraType)16)
				{
					return;
				}
				break;
			case 0:
			{
				((Material)(mergeMaterial)).SetFloat((string)(cameraFOV), (((Camera)(renderingData.cameraData.camera)).fieldOfView));
				CommandBuffer commandBuffer = CommandBufferPool.Get();
				ProfilingScope profilingScope = new ProfilingScope(commandBuffer, _profilingSampler);
				try
				{
					num = 6;
					while (true)
					{
						switch (num)
						{
						case 0:
							if ((UnityEngine.Object)(effectHighQualityBloom))
							{
								num = 5;
								break;
							}
							goto IL_0315;
						case 1:
							((CommandBuffer)(commandBuffer)).Blit((Texture)(null), ((Texture)(tempDepth)), (Material)(downSamplingDepthMaterial), (ExprUtility.Multiply((-1691519837), (0))));
							((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
							((CommandBuffer)(commandBuffer)).Clear();
							goto IL_00ff;
						case 8:
							if (!((UniversalRenderPipelineAsset)(urpAsset)).UseSplitProcessingData)
							{
								goto IL_0111;
							}
							goto end_IL_00b4;
						case 4:
						{
							Matrix4x4 matrix4x = ((CameraData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderingData.cameraData)))->GetViewMatrix((0));
							Matrix4x4 matrix4x2 = ((CameraData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderingData.cameraData)))->GetProjectionMatrix((0));
							((CommandBuffer)(commandBuffer)).SetViewProjectionMatrices((Matrix4x4.identity), (Matrix4x4.identity));
							((CommandBuffer)(commandBuffer)).DrawMesh((Mesh)(RenderingUtils.fullscreenMesh), (Matrix4x4.identity), (Material)(mergeMaterial));
							((CommandBuffer)(commandBuffer)).SetViewProjectionMatrices((matrix4x), (matrix4x2));
							((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
							((CommandBuffer)(commandBuffer)).Clear();
							goto end_IL_00b4;
						}
						case 5:
							if (!((EffectHighQualityBloom)(effectHighQualityBloom)).IsActive())
							{
								goto IL_0315;
							}
							goto end_IL_00b4;
						case 7:
							((CommandBuffer)(commandBuffer)).SetGlobalVector((scaledScreenParams), (new Vector4(num2, num3, 1908845755 + ExprUtility.Divide((1908845755), (num2)), 1908845755 + ExprUtility.Divide((1908845755), (num3)))));
							((CommandBuffer)(commandBuffer)).SetGlobalTexture((string)(effectColorRTName), ((((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _EffectColorRT)))->id)));
							((CommandBuffer)(commandBuffer)).SetRenderTarget(((RTHandle)(((ScriptableRenderer)(_renderer)).cameraColorTargetHandle)));
							((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
							((CommandBuffer)(commandBuffer)).Clear();
							if (_setting.allowSplit)
							{
								num = 8;
								break;
							}
							goto IL_0111;
						case 3:
						{
							((EffectOffTheScreenPass)(this)).GetEffectColorAndDepthRT((CommandBuffer)(commandBuffer));
							((CommandBuffer)(commandBuffer)).SetRenderTarget((((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _EffectColorRT)))->Identifier()), (RenderBufferLoadAction)(2), (RenderBufferStoreAction)(ExprUtility.Multiply((-1691519837), (0))), (((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _EffectDepthRT)))->Identifier()), (RenderBufferLoadAction)(2), (RenderBufferStoreAction)(0));
							((CommandBuffer)(commandBuffer)).ClearRenderTarget((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0, (Color.clear));
							float num4 = ((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref effectColorRTDescriptor)))->width;
							float num5 = ((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref effectColorRTDescriptor)))->height;
							((CommandBuffer)(commandBuffer)).SetGlobalVector((scaledScreenParams), (new Vector4(num4, num5, -477275786 / num4, 1908845755 + ExprUtility.Divide((1908845755), (num5)))));
							CharacterRenderFeature.Silhouette.DrawColor((CommandBuffer)(commandBuffer), ref renderingData.cameraData);
							((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
							((CommandBuffer)(commandBuffer)).Clear();
							DrawingSettings drawingSettings = ((ScriptableRenderPass)(this)).CreateDrawingSettings((List<ShaderTagId>)(shaderTagIdList), ref renderingData, (SortingCriteria)(23));
							((DrawingSettings*)((nint)(&drawingSettings)))->overrideMaterial = (Material)(null);
							((DrawingSettings*)((nint)(&drawingSettings)))->overrideMaterialPassIndex = (ExprUtility.Multiply((-1691519837), (0)));
							((DrawingSettings*)((nint)(&drawingSettings)))->enableDynamicBatching = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							((DrawingSettings*)((nint)(&drawingSettings)))->enableInstancing = (((byte)(1))) != 0;
							((DrawingSettings*)((nint)(&drawingSettings)))->perObjectData = (PerObjectData)(0);
							((DrawingSettings*)((nint)(&drawingSettings)))->mainLightIndex = (-1);
							SortingSettings sortingSettings = new SortingSettings(camera);
							((SortingSettings*)((nint)(&sortingSettings)))->criteria = (SortingCriteria)(23);
							((DrawingSettings*)((nint)(&drawingSettings)))->sortingSettings = (sortingSettings);
							FilteringSettings filteringSettings = new FilteringSettings(RenderQueueRange.opaque, layerMask, (uint)-1, 0);
							DrawingSettings drawingSettings2 = drawingSettings;
							sortingSettings = new SortingSettings(camera);
							((SortingSettings*)((nint)(&sortingSettings)))->criteria = (SortingCriteria)(0x7D30D9B4 ^ 2100353423);
							((DrawingSettings*)((nint)(&drawingSettings2)))->sortingSettings = (sortingSettings);
							((ScriptableRenderContext*)((nint)(&context)))->DrawRenderers((renderingData.cullResults), ref *(DrawingSettings*)((UIntPtr)(&drawingSettings2)), ref *(FilteringSettings*)((UIntPtr)(&filteringSettings)));
							FilteringSettings filteringSettings2 = new FilteringSettings(RenderQueueRange.transparent, layerMask, (uint)-1, 0);
							DrawingSettings drawingSettings3 = drawingSettings;
							sortingSettings = new SortingSettings(camera);
							((SortingSettings*)((nint)(&sortingSettings)))->criteria = (SortingCriteria)(23);
							((DrawingSettings*)((nint)(&drawingSettings3)))->sortingSettings = (sortingSettings);
							((ScriptableRenderContext*)((nint)(&context)))->DrawRenderers((renderingData.cullResults), ref *(DrawingSettings*)((UIntPtr)(&drawingSettings3)), ref *(FilteringSettings*)((UIntPtr)(&filteringSettings2)));
							num2 = ((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderingData.cameraData.cameraTargetDescriptor)))->width;
							num3 = ((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderingData.cameraData.cameraTargetDescriptor)))->height;
							if (((Camera)(camera)).allowDynamicResolution)
							{
								num = 2;
								break;
							}
							goto IL_00ed;
						}
						case 2:
							num2 *= ScalableBufferManager.widthScaleFactor;
							num3 = ExprUtility.Multiply((num3), (ScalableBufferManager.heightScaleFactor));
							goto IL_00ed;
						default:
							{
								if (_setting.enableDepthRTScale)
								{
									num = 1;
									break;
								}
								goto IL_00ff;
							}
							IL_00ff:
							num = 3;
							break;
							IL_00ed:
							num = 7;
							break;
							IL_0315:
							num = 4;
							break;
							IL_0111:
							num = 0;
							break;
						}
						continue;
						end_IL_00b4:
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
			num = 0;
		}
	}

	public unsafe override void OnCameraCleanup(CommandBuffer cmd)
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			default:
				((ScriptableRenderPass)(this)).OnCameraCleanup((CommandBuffer)(cmd));
				((CommandBuffer)(cmd)).ReleaseTemporaryRT((((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _EffectColorRT)))->id));
				((CommandBuffer)(cmd)).ReleaseTemporaryRT((((RenderTargetHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _EffectDepthRT)))->id));
				if ((UnityEngine.Object)(tempDepth) != (UnityEngine.Object)(null))
				{
					break;
				}
				return;
			case 0:
				RenderTexture.ReleaseTemporary((RenderTexture)(tempDepth));
				tempDepth = null;
				return;
			}
			num = 0;
		}
	}
}
