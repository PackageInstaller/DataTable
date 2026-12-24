namespace Plugins.vivoGameSDK.Runtime
{
	public class VivoGameFrameProcessorQV2 : VivoGameFrameProcessorBase
	{
		public byte BReverseZ { get; set; } = (byte)(VivoGameBridge.IsVulkan ? 1u : 0u);

		public byte BErrorFwdMV { get; set; } = 1;

		public byte BOppositeMvX { get; set; } = 1;

		public byte BOppositeMvY { get; set; } = 1;

		public override void CheckFrameProcessorResolution(int newRenderWidth, int newRenderHeight, int newScreenWidth, int newScreenHeight)
		{
			if (UpdateResolution(newRenderWidth, newRenderHeight, newScreenWidth, newScreenHeight))
			{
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
			ulong colorTextureHandle = (ulong)dataProvider.ColorTextureHandle;
			FrameDataInput frameInput = new FrameDataInput
			{
				depth = VivoGameFrameProcessorBase.SafeGetNativePtr(VGMvdData.Depth, "depth"),
				lastDepth = 0uL,
				backMv = VivoGameFrameProcessorBase.SafeGetNativePtr(VGMvdData.Mv, "backMv"),
				forwardMv = 0uL,
				metaLongJitter = VGMvdData.MetaLongJitter,
				metaShortJitter = VGMvdData.MetaShortJitter,
				bFirstFrame = 0,
				bSceneFlag = 0,
				bYFlip = 0,
				bReverseZ = BReverseZ,
				bErrorFwdMV = BErrorFwdMV,
				bOppositeMvX = BOppositeMvX,
				bOppositeMvY = BOppositeMvY,
				rotation = 0,
				bDilationDisabled = 0,
				colorOriginal = colorTextureHandle,
				colorResizedImage = 0uL,
				colorResizedImageView = 0uL,
				bNeedFlipColorAfterPacking = (VivoGameBridge.IsVulkan ? 1 : 0),
				bNeedFlipUIAfterPacking = (VivoGameBridge.IsVulkan ? 1 : 0),
				bNeedFlipMVDAfterPacking = (VivoGameBridge.IsVulkan ? 1 : 0),
				colorRotation = VivoGameBridge.GetColorRot()
			};
			if (colorTextureHandle == 0L || frameInput.depth == 0L || frameInput.backMv == 0L || dataProvider.UITextureHandle == 0L)
			{
				frameInput.bSceneFlag = 1;
			}
			VivoGameBridge.QV2_SetPackedMVDParams(ref frameInput);
			GL.IssuePluginEvent(VivoGameBridge.QV2_PackedMVDFunc(), 1);
			ImageData uiImageData = default;
			uiImageData.image = (ulong)dataProvider.UITextureHandle;
			uiImageData.imageView = 0uL;
			uiImageData.width = Screen.width;
			uiImageData.height = Screen.height;
			uiImageData.flip = 0;
			uiImageData.format = ((!VivoGameBridge.IsVulkan) ? 32856 : 0);
			uiImageData.rotate = 0;
			VivoGameBridge.SetUIImageData(ref uiImageData);
			GL.IssuePluginEvent(VivoGameBridge.QV2_DrawFrameFunc(), 1);
		}

		public override void InitializeResources()
		{
			UnityEngine.Debug.Log("VivoGameDemoLog: VivoGameFrameProcessorQV2 resources initialized");
		}

		public override void ReleaseResources()
		{
			UnityEngine.Debug.Log("VivoGameDemoLog: VivoGameFrameProcessorQV2 resources released");
		}
	}
}
