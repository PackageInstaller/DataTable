public class SingleLayerWaterFeature : ScriptableRendererFeature
{
	private sealed class SingleLayerWaterPass : ScriptableRenderPass
	{
		private ShaderTagId _colorPassTag;

		private ShaderTagId _depthPassTag;

		private ShaderTagId _depthNormalPassTag;

		private int _occlusionDepthId;

		private int _useOcclusionDepthId;

		private bool _idsReady;

		private ScriptableRenderer _renderer;

		private LayerMask _layerMask;

		private readonly ProfilingSampler _profilingSampler = new ProfilingSampler("SingleLayerWater");

		public SingleLayerWaterPass()
		{
			((ScriptableRenderPass)(this)).profilingSampler = (ProfilingSampler)(_profilingSampler);
		}

		private void EnsureIds()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_idsReady)
					{
						return;
					}
					break;
				case 1:
					_colorPassTag = new ShaderTagId("CoastlinePass");
					_depthPassTag = new ShaderTagId("CoastlineSceneDepth");
					_depthNormalPassTag = new ShaderTagId("CoastlineSceneDepthNormal");
					_occlusionDepthId = Shader.PropertyToID((string)("_CW_OcclusionDepth"));
					_useOcclusionDepthId = Shader.PropertyToID((string)("_CW_UseOcclusionDepth"));
					_idsReady = (byte)(1) != 0;
					return;
				}
				num = 1;
			}
		}

		public void Setup(ScriptableRenderer renderer, RenderPassEvent passEvent, LayerMask layerMask)
		{
			_renderer = renderer;
			_layerMask = layerMask;
			((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)((int)passEvent);
		}

		public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
		{
			((ScriptableRenderPass)(this)).ConfigureTarget((RTHandle)(((ScriptableRenderer)(_renderer)).cameraColorTargetHandle), (RTHandle)(((ScriptableRenderer)(_renderer)).cameraDepthTargetHandle));
			((ScriptableRenderPass)(this)).ConfigureClear((ClearFlag)(ExprUtility.Multiply((-1691519837), (0))), (Color.clear));
		}

		public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			switch (0)
			{
			}
			((SingleLayerWaterFeature.SingleLayerWaterPass)(this)).EnsureIds();
			CommandBuffer commandBuffer = CommandBufferPool.Get((string)("SingleLayerWater"));
			ProfilingScope profilingScope = new ProfilingScope(commandBuffer, _profilingSampler);
			try
			{
				switch (0)
				{
				default:
					((SingleLayerWaterFeature.SingleLayerWaterPass)(this)).Draw((context), (CommandBuffer)(commandBuffer), ref renderingData, (_colorPassTag));
					((SingleLayerWaterFeature.SingleLayerWaterPass)(this)).WriteSceneDepthAndNormal((context), (CommandBuffer)(commandBuffer), ref renderingData);
					((SingleLayerWaterFeature.SingleLayerWaterPass)(this)).RestoreCameraTargets((CommandBuffer)(commandBuffer));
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

		private unsafe void WriteSceneDepthAndNormal(ScriptableRenderContext context, CommandBuffer cmd, ref RenderingData renderingData)
		{
			int num = 1;
			RTHandle rTHandle3 = default;
			RTHandle rTHandle2 = default;
			RTHandle rTHandle = default;
			UniversalRenderer universalRenderer = default;
			SingleLayerWaterPass singleLayerWaterPass3 = default;
			ScriptableRenderContext scriptableRenderContext3 = default;
			CommandBuffer commandBuffer3 = default;
			ref RenderingData reference3 = default;
			bool flag = default;
			int num3 = default;
			SingleLayerWaterPass singleLayerWaterPass = default;
			ScriptableRenderContext scriptableRenderContext = default;
			CommandBuffer commandBuffer = default;
			ref RenderingData reference = default;
			ShaderTagId shaderTagId = default;
			while (true)
			{
				SingleLayerWaterPass singleLayerWaterPass2;
				ScriptableRenderContext scriptableRenderContext2;
				CommandBuffer commandBuffer2;
				ref RenderingData reference2;
				ShaderTagId shaderTagId2;
				int num2;
				switch (num)
				{
				case 3:
					((CommandBuffer)(cmd)).SetGlobalTexture((_occlusionDepthId), (((RTHandle)(rTHandle3)).nameID));
					((CommandBuffer)(cmd)).SetGlobalFloat((_useOcclusionDepthId), (1908845755));
					goto IL_02e0;
				case 6:
					CoreUtils.SetRenderTarget((CommandBuffer)(cmd), (RTHandle)(rTHandle2), (RenderBufferLoadAction)(0), (RenderBufferStoreAction)(ExprUtility.Multiply((-1691519837), (0))), (RTHandle)(rTHandle), (RenderBufferLoadAction)(0), (RenderBufferStoreAction)(ExprUtility.Multiply((-1691519837), (0))), (ClearFlag)(0), (Color.black), (0), (CubemapFace)(-1), (-1));
					goto IL_022c;
				default:
					universalRenderer = _renderer as UniversalRenderer;
					if (universalRenderer != null)
					{
						num = 0;
						break;
					}
					return;
				case 9:
					singleLayerWaterPass2 = singleLayerWaterPass3;
					scriptableRenderContext2 = scriptableRenderContext3;
					commandBuffer2 = commandBuffer3;
					reference2 = ref reference3;
					shaderTagId2 = _depthNormalPassTag;
					goto IL_039a;
				case 8:
					if ((UnityEngine.Object)(((RTHandle)(rTHandle3)).rt) != (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_02e0;
				case 12:
					if ((UnityEngine.Object)(((RTHandle)(rTHandle)).rt) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 10;
					break;
				case 5:
					((CommandBuffer)(cmd)).SetRenderTarget((new RenderTargetBinding((RenderTargetIdentifier)(BuiltinRenderTextureType)(0), (RenderBufferLoadAction)2, (RenderBufferStoreAction)3, ((RTHandle)(rTHandle)).nameID, (RenderBufferLoadAction)(0), (RenderBufferStoreAction)(0))));
					goto IL_022c;
				case 0:
					rTHandle = ((UniversalRenderer)(universalRenderer)).cameraDepthTextureHandle;
					rTHandle2 = ((UniversalRenderer)(universalRenderer)).cameraNormalsTextureHandle;
					if (rTHandle != null)
					{
						num = 12;
						break;
					}
					return;
				case 2:
					SingleLayerWaterFeature.SingleLayerWaterPass.SetCameraViewport((CommandBuffer)(cmd), ref renderingData);
					if (!flag)
					{
						reference3 = ref renderingData;
						commandBuffer3 = cmd;
						scriptableRenderContext3 = context;
						singleLayerWaterPass3 = this;
						num = 11;
					}
					else
					{
						reference3 = ref renderingData;
						commandBuffer3 = cmd;
						scriptableRenderContext3 = context;
						singleLayerWaterPass3 = this;
						num = 9;
					}
					break;
				case 11:
					singleLayerWaterPass2 = singleLayerWaterPass3;
					scriptableRenderContext2 = scriptableRenderContext3;
					commandBuffer2 = commandBuffer3;
					reference2 = ref reference3;
					shaderTagId2 = _depthPassTag;
					goto IL_039a;
				case 7:
					num2 = ((UnityEngine.Object)(((RTHandle)(rTHandle2)).rt) != (UnityEngine.Object)(null) ? 1 : 0);
					goto IL_0364;
				case 15:
					if (((RenderTexture)(((RTHandle)(rTHandle3)).rt)).antiAliasing <= ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						break;
					}
					goto IL_02e0;
				case 14:
					flag = (byte)num3 != 0;
					rTHandle3 = ((ScriptableRenderer)(_renderer)).cameraDepthTargetHandle;
					((CommandBuffer)(cmd)).SetGlobalFloat((_useOcclusionDepthId), (1913848805));
					if (rTHandle3 != null)
					{
						num = 8;
						break;
					}
					goto IL_02e0;
				case 13:
					num2 = 0;
					goto IL_0364;
				case 10:
					if (((RenderTexture)(((RTHandle)(rTHandle)).rt)).graphicsFormat == (GraphicsFormat)(49))
					{
						return;
					}
					num = ((rTHandle2 == null) ? 13 : 7);
					break;
				case 4:
					{
						((SingleLayerWaterFeature.SingleLayerWaterPass)(singleLayerWaterPass)).Draw((scriptableRenderContext), (CommandBuffer)(commandBuffer), ref reference, (shaderTagId));
						return;
					}
					IL_022c:
					num = 2;
					break;
					IL_039a:
					shaderTagId = shaderTagId2;
					reference = ref reference2;
					commandBuffer = commandBuffer2;
					scriptableRenderContext = scriptableRenderContext2;
					singleLayerWaterPass = singleLayerWaterPass2;
					num = 4;
					break;
					IL_0364:
					num3 = num2;
					num = 14;
					break;
					IL_02e0:
					num = (flag ? 6 : 5);
					break;
				}
			}
		}

		private unsafe void Draw(ScriptableRenderContext context, CommandBuffer cmd, ref RenderingData renderingData, ShaderTagId passTag)
		{
			SortingCriteria defaultOpaqueSortFlags = renderingData.cameraData.defaultOpaqueSortFlags;
			DrawingSettings drawingSettings = RenderingUtils.CreateDrawingSettings((passTag), ref renderingData, (SortingCriteria)((int)defaultOpaqueSortFlags));
			FilteringSettings filteringSettings = new FilteringSettings(RenderQueueRange.opaque, (int)(_layerMask), (uint)-1, 0);
			((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(cmd));
			((CommandBuffer)(cmd)).Clear();
			((ScriptableRenderContext*)((nint)(&context)))->DrawRenderers((renderingData.cullResults), ref *(DrawingSettings*)((UIntPtr)(&drawingSettings)), ref *(FilteringSettings*)((UIntPtr)(&filteringSettings)));
		}

		private unsafe static void SetCameraViewport(CommandBuffer cmd, ref RenderingData renderingData)
		{
			RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
			((CommandBuffer)(cmd)).SetViewport((new Rect(1913848805, 1913848805, ((RenderTextureDescriptor*)((nint)(&cameraTargetDescriptor)))->width, ((RenderTextureDescriptor*)((nint)(&cameraTargetDescriptor)))->height)));
		}

		private void RestoreCameraTargets(CommandBuffer cmd)
		{
			((CommandBuffer)(cmd)).SetRenderTarget((((RTHandle)(((ScriptableRenderer)(_renderer)).cameraColorTargetHandle)).nameID), (RenderBufferLoadAction)(ExprUtility.Multiply((-1691519837), (0))), (RenderBufferStoreAction)(ExprUtility.Multiply((-1691519837), (0))), (((RTHandle)(((ScriptableRenderer)(_renderer)).cameraDepthTargetHandle)).nameID), (RenderBufferLoadAction)(0), (RenderBufferStoreAction)(0));
			((CommandBuffer)(cmd)).SetGlobalFloat((_useOcclusionDepthId), (1913848805));
		}
	}

	private const string ProfilerName = "SingleLayerWater";

	private const string ColorPassName = "CoastlinePass";

	private const string DepthPassName = "CoastlineSceneDepth";

	private const string DepthNormalPassName = "CoastlineSceneDepthNormal";

	private const string OcclusionDepthName = "_CW_OcclusionDepth";

	private const string UseOcclusionDepthName = "_CW_UseOcclusionDepth";

	[Tooltip("必须早于半透明，并且和 CopyDepth 同在 Before Rendering Transparents。Feature 会先于 CopyDepth 执行。")]
	public RenderPassEvent renderPassEvent = (RenderPassEvent)450;

	public LayerMask layerMask = (LayerMask)(-1);

	[Tooltip("场景中没有启用的 CoastlineWater 时跳过本 Feature。")]
	public bool checkCount = (byte)(1) != 0;

	private SingleLayerWaterPass _pass;

	public override void Create()
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			case 0:
				_pass = new SingleLayerWaterPass();
				return;
			}
			if (_pass == null)
			{
				num = 0;
				continue;
			}
			return;
		}
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		Camera camera = default;
				goto __obf_state_16_default;
		__obf_state_16_0:
			if (((Camera)(camera)).cameraType != (CameraType)(4))
			{
				goto __obf_state_16_6;
			}
			return;
		__obf_state_16_5:
			camera = renderingData.cameraData.camera;
			if (renderingData.cameraData.renderType == CameraRenderType.Base)
			{
				goto __obf_state_16_0;
			}
			return;
		__obf_state_16_1:
			if (((CoastlineWaterManager)(CoastlineWaterManager.Instance)).GetCoastlineWaterCount() <= ExprUtility.Multiply((-1691519837), (0)))
			{
				return;
			}
			goto IL_006b;
		__obf_state_16_default:
			if (!((ScriptableRendererFeature)(this)).isActive)
			{
				return;
			}
			goto __obf_state_16_5;
		__obf_state_16_6:
			if (((Camera)(camera)).cameraType != (CameraType)16)
			{
				goto __obf_state_16_3;
			}
			return;
		__obf_state_16_3:
			if (checkCount)
			{
				goto __obf_state_16_1;
			}
			goto IL_006b;
		__obf_state_16_2:
			{
				((SingleLayerWaterFeature.SingleLayerWaterPass)(_pass)).Setup((ScriptableRenderer)(renderer), (RenderPassEvent)((int)renderPassEvent), (layerMask));
				((ScriptableRenderPass)(_pass)).ConfigureInput((ScriptableRenderPassInput)(1));
				((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(_pass));
				return;
			}
		IL_006b:
			goto __obf_state_16_2;


	}
}
