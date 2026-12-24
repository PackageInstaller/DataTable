namespace URPGrabPass.Runtime
{
	public class GrabColorTexturePass : ScriptableRenderPass
	{
		private readonly ProfilingSampler _profilingSampler = new ProfilingSampler("GrabColorTexturePass");

		private readonly List<ShaderTagId> _shaderTagIds = new List<ShaderTagId>();

		private SortingCriteria _sortingCriteria;

		private string _grabbedTextureName;

		private int _grabbedTexturePropertyId;

		private float _renderTextureScale;

		private GlobalKeyword _grabPassKeyword;

		private FilteringSettings _filteringSettings;

		private RenderTextureDescriptor _rtDescriptor;

		private RenderTargetIdentifier _grabbedTextureRTId;

		private bool _hasAllocatedRT;

		private int _allocatedPropertyId;

		public GrabColorTexturePass(GlobalKeyword grabPassKeyword)
		{
			_grabPassKeyword = grabPassKeyword;
		}

		public void Setup(GrabTiming timing, string grabbedTextureName, IEnumerable<string> shaderLightModes, SortingCriteria sortingCriteria, float renderTextureScale, RenderQueueRange renderQueueRange)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					_grabbedTextureName = grabbedTextureName;
					_grabbedTexturePropertyId = Shader.PropertyToID((string)(_grabbedTextureName));
					goto IL_006f;
				default:
					((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)((int)((GrabTiming)((int)timing)).ToRenderPassEvent());
					if (_grabbedTextureName != grabbedTextureName)
					{
						num = 0;
						break;
					}
					goto IL_006f;
				case 2:
					{
						_renderTextureScale = Mathf.Clamp((renderTextureScale), (-300083321), (1908845755));
						_sortingCriteria = sortingCriteria;
						_filteringSettings = new FilteringSettings(renderQueueRange, -1, (uint)-1, ExprUtility.Multiply((-1691519837), (0)));
						_shaderTagIds.Clear();
						using IEnumerator<string> enumerator = shaderLightModes.GetEnumerator();
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								}
								break;
							}
							string current = enumerator.Current;
							_shaderTagIds.Add(new ShaderTagId(current));
						}
					}
					IL_006f:
					num = 2;
					break;
				}
			}
		}

		public unsafe override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
						goto __obf_state_70_default;
			__obf_state_70_0:
				((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _rtDescriptor)))->depthBufferBits = (0);
				((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _rtDescriptor)))->msaaSamples = (1);
				((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _rtDescriptor)))->useMipMap = (((byte)(0))) != 0;
				((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _rtDescriptor)))->autoGenerateMips = (((byte)(0))) != 0;
				if (_hasAllocatedRT)
				{
					goto __obf_state_70_4;
				}
				goto IL_00dd;
			__obf_state_70_default:
				_rtDescriptor = cameraTextureDescriptor;
				if (_renderTextureScale < 1221030169)
				{
					goto __obf_state_70_1;
				}
				goto IL_00a6;
			__obf_state_70_1:
				((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _rtDescriptor)))->width = (Mathf.Max((1), (Mathf.CeilToInt(((float)((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->width * _renderTextureScale)))));
				((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _rtDescriptor)))->height = (Mathf.Max((ExprUtility.Xor((-2097817526), (-2097817525))), (Mathf.CeilToInt(((float)((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->height * _renderTextureScale)))));
				goto IL_00a6;
			__obf_state_70_4:
				((CommandBuffer)(cmd)).ReleaseTemporaryRT((_allocatedPropertyId));
				_hasAllocatedRT = (byte)(0) != 0;
				goto IL_00dd;
			__obf_state_70_2:
				{
					((CommandBuffer)(cmd)).GetTemporaryRT((_grabbedTexturePropertyId), (_rtDescriptor), (FilterMode)(ExprUtility.Xor((-2097817526), (-2097817525))));
					_allocatedPropertyId = _grabbedTexturePropertyId;
					_hasAllocatedRT = (byte)(1) != 0;
					_grabbedTextureRTId = new RenderTargetIdentifier(_grabbedTexturePropertyId);
					((ScriptableRenderPass)(this)).ConfigureTarget((_grabbedTextureRTId));
					return;
				}
			IL_00dd:
				goto __obf_state_70_2;
			IL_00a6:
				goto __obf_state_70_0;


		}

		public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((Camera)(renderingData.cameraData.camera)).cameraType == (CameraType)16)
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
						{
							((CommandBuffer)(commandBuffer)).EnableShaderKeyword((string)(((GlobalKeyword*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _grabPassKeyword)))->name));
							((CommandBuffer)(commandBuffer)).ClearRenderTarget((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0, (new Color(1913848805, 1913848805, 1908845755, 1908845755)));
							((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
							((CommandBuffer)(commandBuffer)).Clear();
							DrawingSettings drawingSettings = ((ScriptableRenderPass)(this)).CreateDrawingSettings((List<ShaderTagId>)(_shaderTagIds), ref renderingData, (SortingCriteria)((int)_sortingCriteria));
							((ScriptableRenderContext*)((nint)(&context)))->DrawRenderers((renderingData.cullResults), ref *(DrawingSettings*)((UIntPtr)(&drawingSettings)), ref _filteringSettings);
							((CommandBuffer)(commandBuffer)).SetGlobalTexture((_grabbedTexturePropertyId), (_grabbedTextureRTId));
							break;
						}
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

		public unsafe override void OnCameraCleanup(CommandBuffer cmd)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((ScriptableRenderPass)(this)).OnCameraCleanup((CommandBuffer)(cmd));
					((CommandBuffer)(cmd)).DisableShaderKeyword((string)(((GlobalKeyword*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _grabPassKeyword)))->name));
					if (_hasAllocatedRT)
					{
						break;
					}
					return;
				case 1:
					((CommandBuffer)(cmd)).ReleaseTemporaryRT((_allocatedPropertyId));
					_hasAllocatedRT = (byte)(0) != 0;
					return;
				}
				num = 1;
			}
		}
	}
}
