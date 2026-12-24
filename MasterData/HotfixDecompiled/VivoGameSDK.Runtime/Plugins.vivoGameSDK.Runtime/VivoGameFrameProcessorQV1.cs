namespace Plugins.vivoGameSDK.Runtime
{
	public class VivoGameFrameProcessorQV1 : VivoGameFrameProcessorBase
	{
		private const int VkFormatR8G8B8A8Unorm = 37;

		private const int VkFormatR8G8B8A8Srgb = 43;

		private const int VkFormatR16G16B16A16Sfloat = 97;

		private const int VkFormatR32Sfloat = 100;

		private const int VkFormatR16Sfloat = 76;

		private const int VkFormatR16G16Sfloat = 83;

		private const int VkImageLayoutColorAttachmentOptimal = 2;

		private const int VkImageLayoutShaderReadOnlyOptimal = 5;

		private const int VkImageLayoutTransferSrcOptimal = 6;

		private const int VkImageLayoutPresentSrcKhr = 1000001002;

		private RenderTexture _prevDepthLinearRT;

		private float _prevLongJitter;

		private float _prevShortJitter;

		private RenderTexture _vgReverseVelocityTex;

		private RenderTexture _nativeInterpolatedRT;

		private void EnsureRTEx(ref RenderTexture rt, int w, int h, GraphicsFormat colorFormat, GraphicsFormat depthStencilFormat, string rtName, bool uav = false, bool sRGB = false, int msaa = 1)
		{
			if (rt != null)
			{
				bool flag = rt.graphicsFormat != colorFormat || rt.depthStencilFormat != depthStencilFormat;
				if ((rt.width != w || rt.height != h) | flag)
				{
					rt.Release();
					UnityEngine.Object.Destroy(rt);
					rt = null;
				}
			}
			if (rt == null)
			{
				RenderTextureDescriptor renderTextureDescriptor = new RenderTextureDescriptor(w, h);
				renderTextureDescriptor.graphicsFormat = colorFormat;
				renderTextureDescriptor.depthStencilFormat = depthStencilFormat;
				renderTextureDescriptor.msaaSamples = msaa;
				renderTextureDescriptor.useMipMap = false;
				renderTextureDescriptor.autoGenerateMips = false;
				renderTextureDescriptor.sRGB = sRGB;
				RenderTextureDescriptor desc = renderTextureDescriptor;
				rt = new RenderTexture(desc)
				{
					name = rtName,
					enableRandomWrite = uav
				};
				rt.Create();
			}
		}

		private void ReleaseRT(ref RenderTexture rt)
		{
			if (rt != null)
			{
				rt.Release();
				UnityEngine.Object.Destroy(rt);
				rt = null;
			}
		}

		private void ReleaseSceneTargets()
		{
			ReleaseRT(ref _prevDepthLinearRT);
			ReleaseRT(ref _vgReverseVelocityTex);
			ReleaseRT(ref _nativeInterpolatedRT);
		}

		private GraphicsFormat ChooseLinearDepthColorFormat()
		{
			GraphicsFormat graphicsFormat = GraphicsFormat.R32_SFloat;
			if (SystemInfo.IsFormatSupported(graphicsFormat, FormatUsage.Sample) || SystemInfo.IsFormatSupported(graphicsFormat, FormatUsage.Render))
			{
				return graphicsFormat;
			}
			return GraphicsFormat.R16_SFloat;
		}

		private GraphicsFormat ChooseVelocityFormat()
		{
			GraphicsFormat graphicsFormat = GraphicsFormat.R16G16_SFloat;
			if (SystemInfo.IsFormatSupported(graphicsFormat, FormatUsage.Render) || SystemInfo.IsFormatSupported(graphicsFormat, FormatUsage.Sample))
			{
				return graphicsFormat;
			}
			return GraphicsFormat.R16G16B16A16_SFloat;
		}

		private GraphicsFormat ChooseColorFormat(out bool sRGB)
		{
			sRGB = false;
			return GraphicsFormat.R8G8B8A8_UNorm;
		}

		private int ConvertGraphicsFormatToNative(GraphicsFormat format)
		{
			switch (format)
			{
			case GraphicsFormat.R8G8B8A8_UNorm:
				return 37;
			case GraphicsFormat.R8G8B8A8_SRGB:
				return 43;
			case GraphicsFormat.R16G16B16A16_SFloat:
				return 97;
			case GraphicsFormat.R32_SFloat:
				return 100;
			case GraphicsFormat.R16_SFloat:
				return 76;
			case GraphicsFormat.R16G16_SFloat:
				return 83;
			default:
				UnityEngine.Debug.LogWarning($"VivoGameDemoLog: Unsupported GraphicsFormat: {format}, using default R8G8B8A8_UNORM");
				return 37;
			}
		}

		private void SetupNativeRTParams(RenderTexture rt)
		{
			if (rt == null)
			{
				UnityEngine.Debug.LogError("VivoGameDemoLog: Cannot setup RT params for null RenderTexture");
				return;
			}
			long rtTexture = rt.GetNativeTexturePtr().ToInt64();
			int num = ConvertGraphicsFormatToNative(rt.graphicsFormat);
			int width = rt.width;
			int height = rt.height;
			int finalLayout = 1000001002;
			VivoGameBridge.SetRTParams((ulong)rtTexture, num, width, height, finalLayout);
			UnityEngine.Debug.Log($"VivoGameDemoLog: SetRTParams called: RT={rt.name}, Format={num}, Size={width}x{height}");
		}

		private bool ValidateSceneTargetsReady()
		{
			if (_prevDepthLinearRT == null || _vgReverseVelocityTex == null || _nativeInterpolatedRT == null)
			{
				return false;
			}
			if (_nativeInterpolatedRT.width != LastRenderWidth || _nativeInterpolatedRT.height != LastRenderHeight)
			{
				return false;
			}
			return true;
		}

		private void EnsureSceneTargets()
		{
			GraphicsFormat colorFormat = ChooseLinearDepthColorFormat();
			EnsureRTEx(ref _prevDepthLinearRT, LastRenderWidth, LastRenderHeight, colorFormat, GraphicsFormat.None, "PrevDepthLinear");
			GraphicsFormat colorFormat2 = ChooseVelocityFormat();
			EnsureRTEx(ref _vgReverseVelocityTex, LastRenderWidth, LastRenderHeight, colorFormat2, GraphicsFormat.None, "VGReverseVelocityTex");
			GraphicsFormat colorFormat3 = ChooseColorFormat(out var sRGB);
			EnsureRTEx(ref _nativeInterpolatedRT, LastRenderWidth, LastRenderHeight, colorFormat3, GraphicsFormat.None, "NativeInterpolatedRT", uav: false, sRGB);
			SetupNativeRTParams(_nativeInterpolatedRT);
		}

		public override void CheckFrameProcessorResolution(int newRenderWidth, int newRenderHeight, int newScreenWidth, int newScreenHeight)
		{
			if (UpdateResolution(newRenderWidth, newRenderHeight, newScreenWidth, newScreenHeight))
			{
				ReleaseSceneTargets();
				EnsureSceneTargets();
				VivoGameBridge.SetInterpolatorFPS(30, 60);
				VivoGameBridge.InitFrameProcessor(LastRenderWidth, LastRenderHeight, LastScreenWidth, LastScreenHeight);
				GL.IssuePluginEvent(VivoGameBridge.InitFrameProcessorFunc(), 1);
			}
		}

		public override void ProcessFrame(IFrameProcessorDataProvider dataProvider)
		{
			if (!VivoGameFrameProcessorBase.ValidateFrameData(dataProvider))
			{
				UnityEngine.Debug.LogWarning("VivoGameDemoLog: Frame data validation failed");
			}
			else
			{
				ProcessFrameInternal(dataProvider);
			}
		}

		private void ProcessFrameInternal(IFrameProcessorDataProvider dataProvider)
		{
			if (!ValidateSceneTargetsReady())
			{
				UnityEngine.Debug.LogWarning("VivoGameDemoLog: Targets not ready. Skip this frame.");
				return;
			}
			ulong colorTextureHandle = (ulong)dataProvider.ColorTextureHandle;
			RTHandle depth = VGMvdData.Depth;
			RTHandle mv = VGMvdData.Mv;
			if (colorTextureHandle == 0L || depth?.rt == null || mv?.rt == null)
			{
				UnityEngine.Debug.LogWarning("VivoGameDemoLog: Missing required frame data (Color/Depth/MV)");
				return;
			}
			RenderTexture rt = depth.rt;
			_ = mv.rt;
			VKFrameParams frameParams = new VKFrameParams
			{
				scenecolorPtr = colorTextureHandle,
				scenedepthPtr = VivoGameFrameProcessorBase.SafeGetNativePtr(VGMvdData.Depth, "Depth"),
				bk_motionvectorPtr = VivoGameFrameProcessorBase.SafeGetNativePtr(VGMvdData.Mv, "MotionVector"),
				fw_motionvectorPtr = 0uL,
				bk_motionvector_certaintyPtr = 0uL,
				reverse_depth = true,
				uiPtr = (ulong)dataProvider.UITextureHandle,
				jitterX = VGMvdData.MetaLongJitter,
				jitterY = VGMvdData.MetaShortJitter
			};
			VivoGameBridge.SetInterpolatorFrameParams(ref frameParams);
			GL.IssuePluginEvent(VivoGameBridge.DrawInterpolatorFrameFunc(), 1);
			Graphics.Blit(rt, _prevDepthLinearRT);
			_prevLongJitter = VGMvdData.MetaLongJitter;
			_prevShortJitter = VGMvdData.MetaShortJitter;
		}

		public override void InitializeResources()
		{
			EnsureSceneTargets();
			UnityEngine.Debug.Log("VivoGameDemoLog: VivoGameFrameProcessorQV1 resources initialized");
		}

		public override void ReleaseResources()
		{
			ReleaseSceneTargets();
			UnityEngine.Debug.Log("VivoGameDemoLog: VivoGameFrameProcessorQV1 resources released");
		}
	}
}
