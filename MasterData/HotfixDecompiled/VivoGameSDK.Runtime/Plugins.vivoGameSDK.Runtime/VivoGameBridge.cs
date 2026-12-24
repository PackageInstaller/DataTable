namespace Plugins.vivoGameSDK.Runtime
{
	public static class VivoGameBridge
	{
		private static class Native_VK
		{
			private const string LIB = "vivogameproxy_vulkan";

			[DllImport("vivogameproxy_vulkan")]
			public static extern void InitFrameProcessor(int rw, int rh, int sw, int sh);

			[DllImport("vivogameproxy_vulkan")]
			public static extern IntPtr InitFrameProcessorFunc();

			[DllImport("vivogameproxy_vulkan")]
			public static extern void ResetFrameProcessor();

			[DllImport("vivogameproxy_vulkan")]
			public static extern bool ShouldDisable();

			[DllImport("vivogameproxy_vulkan")]
			public static extern void SetDebugMode(bool enableDebug);

			[DllImport("vivogameproxy_vulkan")]
			public static extern void SetGameScreenMode(int mode);

			[DllImport("vivogameproxy_vulkan")]
			public static extern void SetDeviceOrientationUnity(int ori);

			[DllImport("vivogameproxy_vulkan")]
			public static extern int GetColorRot();

			[DllImport("vivogameproxy_vulkan")]
			public static extern void SetUpscaleMode(int mode);

			[DllImport("vivogameproxy_vulkan")]
			public static extern void SetInterpolationMode(int mode);

			[DllImport("vivogameproxy_vulkan")]
			public static extern void SetInterpolatorFPS(int gameFPS, int finalFPS);

			[DllImport("vivogameproxy_vulkan")]
			public static extern void SetRTParams(ulong rtTexture, int format, int width, int height, int finalLayout);

			[DllImport("vivogameproxy_vulkan")]
			public static extern void SetInterpolatorFrameParams(ref VKFrameParams frameParams);

			[DllImport("vivogameproxy_vulkan")]
			public static extern IntPtr DrawInterpolatorFrameFunc();

			[DllImport("vivogameproxy_vulkan")]
			public static extern IntPtr SetFrameProcessorMode(int mode);

			[DllImport("vivogameproxy_vulkan")]
			public static extern void QV2_SetPackedMVDParams(ref FrameDataInput_Vulkan frameInput);

			[DllImport("vivogameproxy_vulkan")]
			public static extern IntPtr QV2_PackedMVDFunc();

			[DllImport("vivogameproxy_vulkan")]
			public static extern IntPtr SetUIImageData(ref ImageData uiImageData);

			[DllImport("vivogameproxy_vulkan")]
			public static extern IntPtr QV2_DrawFrameFunc();

			[DllImport("vivogameproxy_vulkan")]
			public static extern void GameNotifyQV2VivoRender(bool turnOn, int delayFrameNumber);

			[DllImport("vivogameproxy_vulkan")]
			public static extern void ClearVivoImageViewsCache();

			[DllImport("vivogameproxy_vulkan")]
			public static extern IntPtr UDSConn_GetReceivedCommand();

			[DllImport("vivogameproxy_vulkan")]
			public static extern int UDS_IsInsertFrameSupported(int timeoutMS);

			[DllImport("vivogameproxy_vulkan")]
			public static extern int UDS_GetInsertFrameSdkVersion(int timeoutMS);

			[DllImport("vivogameproxy_vulkan")]
			public static extern int UDS_GetInsertFrameSwitchState(int timeoutMS);

			[DllImport("vivogameproxy_vulkan", CallingConvention = CallingConvention.Cdecl)]
			public static extern int UDS_SetInsertFrameSwitchState(bool state, int timeoutMS);

			[DllImport("vivogameproxy_vulkan")]
			public static extern int UDS_SetInsertFrameSwitchLevel(int level, int timeoutMS);

			[DllImport("vivogameproxy_vulkan")]
			public static extern int UDS_IsSuperResolutionSupported(int timeoutMS);

			[DllImport("vivogameproxy_vulkan")]
			public static extern int UDS_GetSuperResolutionSdkVersion(int timeoutMS);

			[DllImport("vivogameproxy_vulkan")]
			public static extern int UDS_GetSuperResolutionSwitchState(int timeoutMS);

			[DllImport("vivogameproxy_vulkan")]
			public static extern int UDS_SetSuperResolutionSwitchState(int state, int timeoutMS);

			[DllImport("vivogameproxy_vulkan", CallingConvention = CallingConvention.Cdecl)]
			public static extern int UDS_SetSuperResolutionSwitchLevel(int level, int timeoutMS);

			[DllImport("vivogameproxy_vulkan")]
			public static extern int UDS_SetSdkEnable(bool enable, int timeoutMS);

			[DllImport("vivogameproxy_vulkan", CallingConvention = CallingConvention.Cdecl)]
			public static extern int UDS_SetPlayerFPS(int fps, int timeoutMS);

			[DllImport("vivogameproxy_vulkan", CallingConvention = CallingConvention.Cdecl)]
			public static extern int UDS_SetModelQuality(int modelQuality, int timeoutMS);

			[DllImport("vivogameproxy_vulkan", CallingConvention = CallingConvention.Cdecl)]
			public static extern int UDS_SetAAModel(int aaModel, int timeoutMS);

			[DllImport("vivogameproxy_vulkan")]
			public static extern int UDS_GetSuperResolutionInputGear(ref int outWidth, ref int outHeight, int timeoutMS);
		}

		private static class Native_GL
		{
			private const string LIB = "vivogameproxy_gles";

			[DllImport("vivogameproxy_gles")]
			public static extern void InitFrameProcessor(int rw, int rh, int sw, int sh);

			[DllImport("vivogameproxy_gles")]
			public static extern IntPtr InitFrameProcessorFunc();

			[DllImport("vivogameproxy_gles")]
			public static extern void ResetFrameProcessor();

			[DllImport("vivogameproxy_gles")]
			public static extern bool ShouldDisable();

			[DllImport("vivogameproxy_gles")]
			public static extern void SetDebugMode(bool enableDebug);

			[DllImport("vivogameproxy_gles")]
			public static extern void SetGameScreenMode(int mode);

			[DllImport("vivogameproxy_gles")]
			public static extern void SetDeviceOrientationUnity(int ori);

			[DllImport("vivogameproxy_gles")]
			public static extern int GetColorRot();

			[DllImport("vivogameproxy_gles")]
			public static extern void SetUpscaleMode(int mode);

			[DllImport("vivogameproxy_gles")]
			public static extern void SetInterpolationMode(int mode);

			[DllImport("vivogameproxy_gles")]
			public static extern void SetInterpolatorFPS(int gameFPS, int finalFPS);

			[DllImport("vivogameproxy_gles")]
			public static extern void SetRTParams(ulong rtTexture, int format, int width, int height, int finalLayout);

			[DllImport("vivogameproxy_gles")]
			public static extern void SetInterpolatorFrameParams(ref VKFrameParams frameParams);

			[DllImport("vivogameproxy_gles")]
			public static extern IntPtr DrawInterpolatorFrameFunc();

			[DllImport("vivogameproxy_gles")]
			public static extern IntPtr SetFrameProcessorMode(int mode);

			[DllImport("vivogameproxy_gles")]
			public static extern void QV2_SetPackedMVDParams(ref FrameDataInput_GLES frameInput);

			[DllImport("vivogameproxy_gles")]
			public static extern IntPtr QV2_PackedMVDFunc();

			[DllImport("vivogameproxy_gles")]
			public static extern IntPtr SetUIImageData(ref ImageData uiImageData);

			[DllImport("vivogameproxy_gles")]
			public static extern IntPtr QV2_DrawFrameFunc();

			[DllImport("vivogameproxy_gles")]
			public static extern void GameNotifyQV2VivoRender(bool turnOn, int delayFrameNumber);

			[DllImport("vivogameproxy_gles")]
			public static extern void ClearVivoImageViewsCache();

			[DllImport("vivogameproxy_gles")]
			public static extern IntPtr UDSConn_GetReceivedCommand();

			[DllImport("vivogameproxy_gles")]
			public static extern int UDS_IsInsertFrameSupported(int timeoutMS);

			[DllImport("vivogameproxy_gles")]
			public static extern int UDS_GetInsertFrameSdkVersion(int timeoutMS);

			[DllImport("vivogameproxy_gles")]
			public static extern int UDS_GetInsertFrameSwitchState(int timeoutMS);

			[DllImport("vivogameproxy_gles", CallingConvention = CallingConvention.Cdecl)]
			public static extern int UDS_SetInsertFrameSwitchState(bool state, int timeoutMS);

			[DllImport("vivogameproxy_gles")]
			public static extern int UDS_SetInsertFrameSwitchLevel(int level, int timeoutMS);

			[DllImport("vivogameproxy_gles")]
			public static extern int UDS_IsSuperResolutionSupported(int timeoutMS);

			[DllImport("vivogameproxy_gles")]
			public static extern int UDS_GetSuperResolutionSdkVersion(int timeoutMS);

			[DllImport("vivogameproxy_gles")]
			public static extern int UDS_GetSuperResolutionSwitchState(int timeoutMS);

			[DllImport("vivogameproxy_gles")]
			public static extern int UDS_SetSuperResolutionSwitchState(int state, int timeoutMS);

			[DllImport("vivogameproxy_gles", CallingConvention = CallingConvention.Cdecl)]
			public static extern int UDS_SetSuperResolutionSwitchLevel(int level, int timeoutMS);

			[DllImport("vivogameproxy_gles")]
			public static extern int UDS_SetSdkEnable(bool enable, int timeoutMS);

			[DllImport("vivogameproxy_gles", CallingConvention = CallingConvention.Cdecl)]
			public static extern int UDS_SetPlayerFPS(int fps, int timeoutMS);

			[DllImport("vivogameproxy_gles", CallingConvention = CallingConvention.Cdecl)]
			public static extern int UDS_SetModelQuality(int modelQuality, int timeoutMS);

			[DllImport("vivogameproxy_gles", CallingConvention = CallingConvention.Cdecl)]
			public static extern int UDS_SetAAModel(int aaModel, int timeoutMS);

			[DllImport("vivogameproxy_gles")]
			public static extern int UDS_GetSuperResolutionInputGear(ref int outWidth, ref int outHeight, int timeoutMS);
		}

		private static bool _initialized;

		public static bool IsVulkan { get; private set; }

		public static void Init()
		{
			if (!_initialized)
			{
				IsVulkan = SystemInfo.graphicsDeviceType == GraphicsDeviceType.Vulkan;
				_initialized = true;
				UnityEngine.Debug.Log($"VivoGameDemoLog: [VivoGameBridge] Init, IsVulkan={IsVulkan}");
			}
		}

		public static void InitFrameProcessor(int renderWidth, int renderHeight, int surfaceWidth, int surfaceHeight)
		{
			if (IsVulkan)
			{
				Native_VK.InitFrameProcessor(renderWidth, renderHeight, surfaceWidth, surfaceHeight);
			}
			else
			{
				Native_GL.InitFrameProcessor(renderWidth, renderHeight, surfaceWidth, surfaceHeight);
			}
		}

		public static IntPtr InitFrameProcessorFunc()
		{
			if (!IsVulkan)
			{
				return Native_GL.InitFrameProcessorFunc();
			}
			return Native_VK.InitFrameProcessorFunc();
		}

		public static void ResetFrameProcessor()
		{
			if (IsVulkan)
			{
				Native_VK.ResetFrameProcessor();
			}
			else
			{
				Native_GL.ResetFrameProcessor();
			}
		}

		public static bool ShouldDisable()
		{
			if (!IsVulkan)
			{
				return Native_GL.ShouldDisable();
			}
			return Native_VK.ShouldDisable();
		}

		public static void SetDebugMode(bool enableDebug)
		{
			if (IsVulkan)
			{
				Native_VK.SetDebugMode(enableDebug);
			}
			else
			{
				Native_GL.SetDebugMode(enableDebug);
			}
		}

		public static void SetGameScreenMode(int mode)
		{
			if (IsVulkan)
			{
				Native_VK.SetGameScreenMode(mode);
			}
			else
			{
				Native_GL.SetGameScreenMode(mode);
			}
		}

		public static void SetDeviceOrientationUnity(int ori)
		{
			if (IsVulkan)
			{
				Native_VK.SetDeviceOrientationUnity(ori);
			}
			else
			{
				Native_GL.SetDeviceOrientationUnity(ori);
			}
		}

		public static int GetColorRot()
		{
			if (!IsVulkan)
			{
				return Native_GL.GetColorRot();
			}
			return Native_VK.GetColorRot();
		}

		public static void SetUpscaleMode(int mode)
		{
			if (IsVulkan)
			{
				Native_VK.SetUpscaleMode(mode);
			}
			else
			{
				Native_GL.SetUpscaleMode(mode);
			}
		}

		public static void SetInterpolationMode(int mode)
		{
			if (IsVulkan)
			{
				Native_VK.SetInterpolationMode(mode);
			}
			else
			{
				Native_GL.SetInterpolationMode(mode);
			}
		}

		public static void SetInterpolatorFPS(int gameFPS, int finalFPS)
		{
			if (IsVulkan)
			{
				Native_VK.SetInterpolatorFPS(gameFPS, finalFPS);
			}
			else
			{
				Native_GL.SetInterpolatorFPS(gameFPS, finalFPS);
			}
		}

		public static void SetRTParams(ulong rtTexture, int format, int width, int height, int finalLayout)
		{
			if (IsVulkan)
			{
				Native_VK.SetRTParams(rtTexture, format, width, height, finalLayout);
			}
			else
			{
				Native_GL.SetRTParams(rtTexture, format, width, height, finalLayout);
			}
		}

		public static void SetInterpolatorFrameParams(ref VKFrameParams frameParams)
		{
			if (IsVulkan)
			{
				Native_VK.SetInterpolatorFrameParams(ref frameParams);
			}
			else
			{
				Native_GL.SetInterpolatorFrameParams(ref frameParams);
			}
		}

		public static IntPtr DrawInterpolatorFrameFunc()
		{
			if (!IsVulkan)
			{
				return Native_GL.DrawInterpolatorFrameFunc();
			}
			return Native_VK.DrawInterpolatorFrameFunc();
		}

		public static IntPtr SetFrameProcessorMode(int mode)
		{
			if (!IsVulkan)
			{
				return Native_GL.SetFrameProcessorMode(mode);
			}
			return Native_VK.SetFrameProcessorMode(mode);
		}

		public static void QV2_SetPackedMVDParams(ref FrameDataInput frameInput)
		{
			if (IsVulkan)
			{
				FrameDataInput_Vulkan frameInput2 = new FrameDataInput_Vulkan
				{
					depth = frameInput.depth,
					lastDepth = frameInput.lastDepth,
					backMv = frameInput.backMv,
					forwardMv = frameInput.forwardMv,
					width = frameInput.width,
					height = frameInput.height,
					targetWidth = frameInput.targetWidth,
					targetHeight = frameInput.targetHeight,
					resizedWidth = frameInput.resizedWidth,
					resizedHeight = frameInput.resizedHeight,
					metaLongJitter = frameInput.metaLongJitter,
					metaShortJitter = frameInput.metaShortJitter,
					bFirstFrame = frameInput.bFirstFrame,
					bSceneFlag = frameInput.bSceneFlag,
					bYFlip = frameInput.bYFlip,
					bReverseZ = frameInput.bReverseZ,
					bErrorFwdMV = frameInput.bErrorFwdMV,
					bOppositeMvX = frameInput.bOppositeMvX,
					bOppositeMvY = frameInput.bOppositeMvY,
					pad0 = frameInput.pad0,
					rotation = frameInput.rotation,
					bDilationDisabled = frameInput.bDilationDisabled,
					pad1 = frameInput.pad1,
					pad2 = frameInput.pad2,
					pad3 = frameInput.pad3,
					motionBlurIntensity = frameInput.motionBlurIntensity,
					motionBlurRange = frameInput.motionBlurRange,
					motionBlurEnabled = frameInput.motionBlurEnabled,
					command_buffer = 0uL,
					render_pass = 0uL,
					frame_buffer = 0uL,
					colorOriginal = frameInput.colorOriginal,
					colorResizedImage = frameInput.colorResizedImage,
					colorResizedImageView = frameInput.colorResizedImageView,
					bNeedFlipColorAfterPacking = frameInput.bNeedFlipColorAfterPacking,
					bNeedFlipUIAfterPacking = frameInput.bNeedFlipUIAfterPacking,
					bNeedFlipMVDAfterPacking = frameInput.bNeedFlipMVDAfterPacking,
					colorRotation = frameInput.colorRotation
				};
				Native_VK.QV2_SetPackedMVDParams(ref frameInput2);
			}
			else
			{
				FrameDataInput_GLES frameInput3 = new FrameDataInput_GLES
				{
					depth = frameInput.depth,
					lastDepth = frameInput.lastDepth,
					backMv = frameInput.backMv,
					forwardMv = frameInput.forwardMv,
					width = frameInput.width,
					height = frameInput.height,
					targetWidth = frameInput.targetWidth,
					targetHeight = frameInput.targetHeight,
					resizedWidth = frameInput.resizedWidth,
					resizedHeight = frameInput.resizedHeight,
					metaLongJitter = frameInput.metaLongJitter,
					metaShortJitter = frameInput.metaShortJitter,
					bFirstFrame = frameInput.bFirstFrame,
					bSceneFlag = frameInput.bSceneFlag,
					bYFlip = frameInput.bYFlip,
					bReverseZ = frameInput.bReverseZ,
					bErrorFwdMV = frameInput.bErrorFwdMV,
					bOppositeMvX = frameInput.bOppositeMvX,
					bOppositeMvY = frameInput.bOppositeMvY,
					pad0 = frameInput.pad0,
					rotation = frameInput.rotation,
					bDilationDisabled = frameInput.bDilationDisabled,
					pad1 = frameInput.pad1,
					pad2 = frameInput.pad2,
					pad3 = frameInput.pad3,
					motionBlurIntensity = frameInput.motionBlurIntensity,
					motionBlurRange = frameInput.motionBlurRange,
					motionBlurEnabled = frameInput.motionBlurEnabled,
					colorOriginal = frameInput.colorOriginal,
					colorResizedImage = frameInput.colorResizedImage,
					colorResizedImageView = frameInput.colorResizedImageView,
					bNeedFlipColorAfterPacking = frameInput.bNeedFlipColorAfterPacking,
					bNeedFlipUIAfterPacking = frameInput.bNeedFlipUIAfterPacking,
					bNeedFlipMVDAfterPacking = frameInput.bNeedFlipMVDAfterPacking,
					colorRotation = frameInput.colorRotation
				};
				Native_GL.QV2_SetPackedMVDParams(ref frameInput3);
			}
		}

		public static IntPtr QV2_PackedMVDFunc()
		{
			if (!IsVulkan)
			{
				return Native_GL.QV2_PackedMVDFunc();
			}
			return Native_VK.QV2_PackedMVDFunc();
		}

		public static IntPtr SetUIImageData(ref ImageData uiImageData)
		{
			if (!IsVulkan)
			{
				return Native_GL.SetUIImageData(ref uiImageData);
			}
			return Native_VK.SetUIImageData(ref uiImageData);
		}

		public static IntPtr QV2_DrawFrameFunc()
		{
			if (!IsVulkan)
			{
				return Native_GL.QV2_DrawFrameFunc();
			}
			return Native_VK.QV2_DrawFrameFunc();
		}

		public static void GameNotifyQV2VivoRender(bool turnOn, int delayFrameNumber)
		{
			if (IsVulkan)
			{
				Native_VK.GameNotifyQV2VivoRender(turnOn, delayFrameNumber);
			}
			else
			{
				Native_GL.GameNotifyQV2VivoRender(turnOn, delayFrameNumber);
			}
		}

		public static void ClearVivoImageViewsCache()
		{
			if (IsVulkan)
			{
				Native_VK.ClearVivoImageViewsCache();
			}
			else
			{
				Native_GL.ClearVivoImageViewsCache();
			}
		}

		public static IntPtr UDSConn_GetReceivedCommand()
		{
			if (!IsVulkan)
			{
				return Native_GL.UDSConn_GetReceivedCommand();
			}
			return Native_VK.UDSConn_GetReceivedCommand();
		}

		public static int UDS_IsInsertFrameSupported(int timeoutMS)
		{
			if (!IsVulkan)
			{
				return Native_GL.UDS_IsInsertFrameSupported(timeoutMS);
			}
			return Native_VK.UDS_IsInsertFrameSupported(timeoutMS);
		}

		public static int UDS_GetInsertFrameSdkVersion(int timeoutMS)
		{
			if (!IsVulkan)
			{
				return Native_GL.UDS_GetInsertFrameSdkVersion(timeoutMS);
			}
			return Native_VK.UDS_GetInsertFrameSdkVersion(timeoutMS);
		}

		public static int UDS_GetInsertFrameSwitchState(int timeoutMS)
		{
			if (!IsVulkan)
			{
				return Native_GL.UDS_GetInsertFrameSwitchState(timeoutMS);
			}
			return Native_VK.UDS_GetInsertFrameSwitchState(timeoutMS);
		}

		[Obsolete("请使用 UDS_SetInsertFrameSwitchLevel 替代", false)]
		public static int UDS_SetInsertFrameSwitchState(bool state, int timeoutMS)
		{
			if (!IsVulkan)
			{
				return Native_GL.UDS_SetInsertFrameSwitchState(state, timeoutMS);
			}
			return Native_VK.UDS_SetInsertFrameSwitchState(state, timeoutMS);
		}

		public static int UDS_SetInsertFrameSwitchLevel(int level, int timeoutMS)
		{
			if (!IsVulkan)
			{
				return Native_GL.UDS_SetInsertFrameSwitchLevel(level, timeoutMS);
			}
			return Native_VK.UDS_SetInsertFrameSwitchLevel(level, timeoutMS);
		}

		public static int UDS_IsSuperResolutionSupported(int timeoutMS)
		{
			if (!IsVulkan)
			{
				return Native_GL.UDS_IsSuperResolutionSupported(timeoutMS);
			}
			return Native_VK.UDS_IsSuperResolutionSupported(timeoutMS);
		}

		public static int UDS_GetSuperResolutionSdkVersion(int timeoutMS)
		{
			if (!IsVulkan)
			{
				return Native_GL.UDS_GetSuperResolutionSdkVersion(timeoutMS);
			}
			return Native_VK.UDS_GetSuperResolutionSdkVersion(timeoutMS);
		}

		public static int UDS_GetSuperResolutionSwitchState(int timeoutMS)
		{
			if (!IsVulkan)
			{
				return Native_GL.UDS_GetSuperResolutionSwitchState(timeoutMS);
			}
			return Native_VK.UDS_GetSuperResolutionSwitchState(timeoutMS);
		}

		[Obsolete("请使用 UDS_SetSuperResolutionSwitchLevel 替代", false)]
		public static int UDS_SetSuperResolutionSwitchState(int state, int timeoutMS)
		{
			if (!IsVulkan)
			{
				return Native_GL.UDS_SetSuperResolutionSwitchState(state, timeoutMS);
			}
			return Native_VK.UDS_SetSuperResolutionSwitchState(state, timeoutMS);
		}

		public static int UDS_SetSuperResolutionSwitchLevel(int level, int timeoutMS)
		{
			if (!IsVulkan)
			{
				return Native_GL.UDS_SetSuperResolutionSwitchLevel(level, timeoutMS);
			}
			return Native_VK.UDS_SetSuperResolutionSwitchLevel(level, timeoutMS);
		}

		public static int UDS_SetSdkEnable(bool enable, int timeoutMS)
		{
			if (!IsVulkan)
			{
				return Native_GL.UDS_SetSdkEnable(enable, timeoutMS);
			}
			return Native_VK.UDS_SetSdkEnable(enable, timeoutMS);
		}

		public static int UDS_SetPlayerFPS(int fps, int timeoutMS)
		{
			if (!IsVulkan)
			{
				return Native_GL.UDS_SetPlayerFPS(fps, timeoutMS);
			}
			return Native_VK.UDS_SetPlayerFPS(fps, timeoutMS);
		}

		public static int UDS_SetModelQuality(int modelQuality, int timeoutMS)
		{
			if (!IsVulkan)
			{
				return Native_GL.UDS_SetModelQuality(modelQuality, timeoutMS);
			}
			return Native_VK.UDS_SetModelQuality(modelQuality, timeoutMS);
		}

		public static int UDS_SetAAModel(int aaModel, int timeoutMS)
		{
			if (!IsVulkan)
			{
				return Native_GL.UDS_SetAAModel(aaModel, timeoutMS);
			}
			return Native_VK.UDS_SetAAModel(aaModel, timeoutMS);
		}

		public static int UDS_GetSuperResolutionInputGear(ref int outWidth, ref int outHeight, int timeoutMS)
		{
			if (!IsVulkan)
			{
				return Native_GL.UDS_GetSuperResolutionInputGear(ref outWidth, ref outHeight, timeoutMS);
			}
			return Native_VK.UDS_GetSuperResolutionInputGear(ref outWidth, ref outHeight, timeoutMS);
		}
	}
}
