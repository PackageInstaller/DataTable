public class ScanLinePass : ScriptableRenderPass
{
	private const string profilerTag = "ScanLinePass";

	private Material m_ScanLineMat;

	private ScanLineFeature.ScanLineSetting _setting;

	private ScriptableRenderer _renderer;

	private CommandBuffer _cachedCommandBuffer;

	private RenderTargetHandle _slRT;

	private GraphicsDeviceType currentGfxType;

	private bool NonVulkan;

	private void DestroyMaterial()
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			case 1:
				ScanLineFeature.SafeDestroy((UnityEngine.Object)(m_ScanLineMat));
				return;
			}
			if ((UnityEngine.Object)(m_ScanLineMat) != (UnityEngine.Object)(null))
			{
				num = 1;
				continue;
			}
			return;
		}
	}

	public void Dispose()
	{
		((ScanLinePass)(this)).DestroyMaterial();
	}

	public void CreateMaterials(ScanLineFeature.ScanLineSetting setting)
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			default:
				if ((UnityEngine.Object)(m_ScanLineMat) == (UnityEngine.Object)(null))
				{
					break;
				}
				return;
			case 0:
				m_ScanLineMat = new Material(setting.scanLineShader);
				return;
			}
			num = 0;
		}
	}

	public void Setup(ScanLineFeature.ScanLineSetting setting, ScriptableRenderer renderer)
	{
		_setting = setting;
		_renderer = renderer;
		((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)((int)setting._event);
		((ScanLinePass)(this)).CreateMaterials((ScanLineFeature.ScanLineSetting)(_setting));
		currentGfxType = SystemInfo.graphicsDeviceType;
	}

	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
	}

	public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		int num = 0;
		CommandBuffer commandBuffer3 = default;
		object obj2 = default;
		CommandBuffer commandBuffer = default;
		CommandBuffer commandBuffer4 = default;
		object obj3 = default;
		Texture2D texture2D2 = default;
		while (true)
		{
			CommandBuffer commandBuffer2;
			object obj;
			Texture2D texture2D;
			switch (num)
			{
			case 2:
				commandBuffer2 = commandBuffer3;
				obj = obj2;
				texture2D = Texture2D.whiteTexture;
				goto IL_01d9;
			default:
				commandBuffer = CommandBufferPool.Get((string)("ScanLinePass"));
				((CommandBuffer)(commandBuffer)).SetGlobalVector((string)("_ScanLineParam1"), (new Vector4(_setting.scanLineControl, _setting.scanLineLength, _setting.sphereTilling, _setting.sphereMaskLength)));
				((CommandBuffer)(commandBuffer)).SetGlobalVector((string)("_ScanLineParam2"), (new Vector4(_setting.scannedBrightness, _setting.maskTillingX, _setting.maskTillingY, 1913848805)));
				((CommandBuffer)(commandBuffer)).SetGlobalColor((string)("_ScanLineTint"), (_setting.tint));
				((CommandBuffer)(commandBuffer)).SetGlobalVector((string)("_ScanLineShapePanner"), ((Vector4)(_setting.scanLineShapePanner)));
				num = ((_setting.scanLineType != (ScanLineFeature.ScanLineType)(1)) ? 1 : 4);
				break;
			case 1:
				Shader.DisableKeyword((string)("_SCANLINE_TEXTURE_ON"));
				goto IL_013f;
			case 4:
			{
				Shader.EnableKeyword((string)("_SCANLINE_TEXTURE_ON"));
				CommandBuffer commandBuffer5 = commandBuffer;
				if (!(UnityEngine.Object)(_setting.scanLineShapeTex))
				{
					obj2 = "_ScanLineShapeTex";
					commandBuffer3 = commandBuffer5;
					num = 2;
				}
				else
				{
					obj2 = "_ScanLineShapeTex";
					commandBuffer3 = commandBuffer5;
					num = 5;
				}
				break;
			}
			case 6:
				((CommandBuffer)(commandBuffer4)).SetGlobalTexture((string)(obj3), ((Texture)(texture2D2)));
				goto IL_013f;
			case 5:
				commandBuffer2 = commandBuffer3;
				obj = obj2;
				texture2D = _setting.scanLineShapeTex;
				goto IL_01d9;
			case 3:
				{
					((CommandBuffer)(commandBuffer)).SetGlobalTexture((string)("_SphereMask"), ((Texture)(_setting.sphereMask)));
					((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
					((CommandBuffer)(commandBuffer)).Clear();
					Matrix4x4 matrix4x = ((CameraData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderingData.cameraData)))->GetViewMatrix((ExprUtility.Multiply((-1691519837), (0))));
					Matrix4x4 matrix4x2 = ((CameraData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderingData.cameraData)))->GetProjectionMatrix((0));
					((CommandBuffer)(commandBuffer)).SetViewProjectionMatrices((Matrix4x4.identity), (Matrix4x4.identity));
					((CommandBuffer)(commandBuffer)).DrawMesh((Mesh)(RenderingUtils.fullscreenMesh), (Matrix4x4.identity), (Material)(m_ScanLineMat));
					((CommandBuffer)(commandBuffer)).SetViewProjectionMatrices((matrix4x), (matrix4x2));
					((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
					((CommandBuffer)(commandBuffer)).Clear();
					return;
				}
				IL_01d9:
				texture2D2 = texture2D;
				obj3 = obj;
				commandBuffer4 = commandBuffer2;
				num = 6;
				break;
				IL_013f:
				num = 3;
				break;
			}
		}
	}

	public override void OnCameraCleanup(CommandBuffer cmd)
	{
		((ScriptableRenderPass)(this)).OnCameraCleanup((CommandBuffer)(cmd));
	}

	private unsafe void ConfigureColorTextureDesc(ref RenderTextureDescriptor descriptor, RenderTextureFormat textureFormat)
	{
		((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->msaaSamples = (1);
		((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->depthBufferBits = (0);
		((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->width = (((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->width);
		((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->height = (((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->height);
		((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)))->colorFormat = (RenderTextureFormat)((int)textureFormat);
	}
}
