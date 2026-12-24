namespace UnityEngine.Rendering.Universal
{
	public struct CameraData
	{
		private Matrix4x4 m_ViewMatrix;

		private Matrix4x4 m_ProjectionMatrix;

		private Matrix4x4 m_JitterMatrix;

		public Camera camera;

		public CameraRenderType renderType;

		public RenderTexture targetTexture;

		public RenderTextureDescriptor cameraTargetDescriptor;

		internal Rect pixelRect;

		internal bool useScreenCoordOverride;

		internal Vector4 screenSizeOverride;

		internal Vector4 screenCoordScaleBias;

		internal int pixelWidth;

		internal int pixelHeight;

		internal float aspectRatio;

		internal Vector2 taaJitter;

		internal IExternalUpscaler activeUpscaler;

		internal bool upscalerReadinessEvaluated;

		internal bool upscalerReady;

		internal bool usesPrimaryRendererData;

		internal bool isUiRenderer;

		public float renderScale;

		internal ImageScalingMode imageScalingMode;

		internal ImageUpscalingFilter upscalingFilter;

		internal bool fsrOverrideSharpness;

		internal float fsrSharpness;

		internal HDRColorBufferPrecision hdrColorBufferPrecision;

		public bool clearDepth;

		public CameraType cameraType;

		public bool isDefaultViewport;

		public bool isHdrEnabled;

		public bool allowHDROutput;

		public bool requiresDepthTexture;

		public bool requiresOpaqueTexture;

		public bool postProcessingRequiresDepthTexture;

		public bool xrRendering;

		internal bool stackLastCameraOutputToHDR;

		public SortingCriteria defaultOpaqueSortFlags;

		[Obsolete("Please use xr.enabled instead.", true)]
		public bool isStereoEnabled;

		public float maxShadowDistance;

		public bool postProcessEnabled;

		internal bool stackAnyPostProcessingEnabled;

		public IEnumerator<Action<RenderTargetIdentifier, CommandBuffer>> captureActions;

		public LayerMask volumeLayerMask;

		public Transform volumeTrigger;

		public bool isStopNaNEnabled;

		public bool isDitheringEnabled;

		public AntialiasingMode antialiasing;

		public AntialiasingQuality antialiasingQuality;

		public ScriptableRenderer renderer;

		public bool resolveFinalTarget;

		public Vector3 worldSpaceCameraPos;

		public Color backgroundColor;

		internal TaaPersistentData taaPersistentData;

		internal TemporalAA.Settings taaSettings;

		public Camera baseCamera;

		internal bool requireSrgbConversion
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(775))
				{
					return WrappersManagerImpl.GetPatch(775).__Gen_Wrap_73(ref this);
				}
				if (targetTexture == null)
				{
					return Display.main.requiresSrgbBlitToBackbuffer;
				}
				return false;
			}
		}

		public bool isSceneViewCamera
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(774))
				{
					return WrappersManagerImpl.GetPatch(774).__Gen_Wrap_73(ref this);
				}
				return cameraType == CameraType.SceneView;
			}
		}

		public bool isPreviewCamera
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(240))
				{
					return WrappersManagerImpl.GetPatch(240).__Gen_Wrap_73(ref this);
				}
				return cameraType == CameraType.Preview;
			}
		}

		internal bool isRenderPassSupportedCamera
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1714))
				{
					return WrappersManagerImpl.GetPatch(1714).__Gen_Wrap_73(ref this);
				}
				if (cameraType != CameraType.Game)
				{
					return cameraType == CameraType.Reflection;
				}
				return true;
			}
		}

		internal bool resolveToScreen
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(822))
				{
					return WrappersManagerImpl.GetPatch(822).__Gen_Wrap_73(ref this);
				}
				if (targetTexture == null && resolveFinalTarget)
				{
					if (cameraType != CameraType.Game)
					{
						return camera.cameraType == CameraType.VR;
					}
					return true;
				}
				return false;
			}
		}

		public bool isHDROutputActive
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(823))
				{
					return WrappersManagerImpl.GetPatch(823).__Gen_Wrap_73(ref this);
				}
				if (UniversalRenderPipeline.HDROutputForMainDisplayIsActive() && allowHDROutput)
				{
					return resolveToScreen;
				}
				return false;
			}
		}

		public HDROutputUtils.HDRDisplayInformation hdrDisplayInformation
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1907))
				{
					return WrappersManagerImpl.GetPatch(1907).__Gen_Wrap_604(ref this);
				}
				HDROutputSettings main = HDROutputSettings.main;
				return new HDROutputUtils.HDRDisplayInformation(main.maxFullFrameToneMapLuminance, main.maxToneMapLuminance, main.minToneMapLuminance, main.paperWhiteNits);
			}
		}

		public ColorGamut hdrDisplayColorGamut
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1908))
				{
					return WrappersManagerImpl.GetPatch(1908).__Gen_Wrap_605(ref this);
				}
				return HDROutputSettings.main.displayColorGamut;
			}
		}

		public bool rendersOverlayUI
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(821))
				{
					return WrappersManagerImpl.GetPatch(821).__Gen_Wrap_73(ref this);
				}
				if (SupportedRenderingFeatures.active.rendersUIOverlay)
				{
					return resolveToScreen;
				}
				return false;
			}
		}

		public XRPass xr { get; internal set; }

		internal XRPassUniversal xrUniversal
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1724))
				{
					return WrappersManagerImpl.GetPatch(1724).__Gen_Wrap_531(ref this);
				}
				return xr as XRPassUniversal;
			}
		}

		internal bool resetHistory
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2823))
				{
					return WrappersManagerImpl.GetPatch(2823).__Gen_Wrap_73(ref this);
				}
				return taaSettings.resetHistoryFrames != 0;
			}
		}

		internal void SetViewAndProjectionMatrix(Matrix4x4 viewMatrix, Matrix4x4 projectionMatrix)
		{
			if (WrappersManagerImpl.IsPatched(2820))
			{
				WrappersManagerImpl.GetPatch(2820).__Gen_Wrap_903(ref this, viewMatrix, projectionMatrix);
				return;
			}
			m_ViewMatrix = viewMatrix;
			m_ProjectionMatrix = projectionMatrix;
			m_JitterMatrix = Matrix4x4.identity;
		}

		internal void SetViewProjectionAndJitterMatrix(Matrix4x4 viewMatrix, Matrix4x4 projectionMatrix, Matrix4x4 jitterMatrix)
		{
			if (WrappersManagerImpl.IsPatched(2780))
			{
				WrappersManagerImpl.GetPatch(2780).__Gen_Wrap_885(ref this, viewMatrix, projectionMatrix, jitterMatrix);
				return;
			}
			m_ViewMatrix = viewMatrix;
			m_ProjectionMatrix = projectionMatrix;
			m_JitterMatrix = jitterMatrix;
		}

		internal void PushBuiltinShaderConstantsXR(CommandBuffer cmd, bool renderIntoTexture)
		{
			if (WrappersManagerImpl.IsPatched(2821))
			{
				WrappersManagerImpl.GetPatch(2821).__Gen_Wrap_904(ref this, cmd, renderIntoTexture);
			}
		}

		public Matrix4x4 GetViewMatrix(int viewIndex = 0)
		{
			if (WrappersManagerImpl.IsPatched(232))
			{
				return WrappersManagerImpl.GetPatch(232).__Gen_Wrap_74(ref this, viewIndex);
			}
			return m_ViewMatrix;
		}

		public Matrix4x4 GetProjectionMatrix(int viewIndex = 0)
		{
			if (WrappersManagerImpl.IsPatched(261))
			{
				return WrappersManagerImpl.GetPatch(261).__Gen_Wrap_74(ref this, viewIndex);
			}
			return m_JitterMatrix * m_ProjectionMatrix;
		}

		internal Matrix4x4 GetProjectionMatrixNoJitter(int viewIndex = 0)
		{
			if (WrappersManagerImpl.IsPatched(262))
			{
				return WrappersManagerImpl.GetPatch(262).__Gen_Wrap_74(ref this, viewIndex);
			}
			return m_ProjectionMatrix;
		}

		[IDTag(0)]
		public Matrix4x4 GetGPUProjectionMatrix(int viewIndex = 0)
		{
			if (WrappersManagerImpl.IsPatched(260))
			{
				return WrappersManagerImpl.GetPatch(260).__Gen_Wrap_74(ref this, viewIndex);
			}
			if (RenderingUtils.fixGPUProjectionJitterFlip)
			{
				return GL.GetGPUProjectionMatrix(GetProjectionMatrix(viewIndex), IsCameraProjectionMatrixFlipped());
			}
			return m_JitterMatrix * GL.GetGPUProjectionMatrix(GetProjectionMatrixNoJitter(viewIndex), IsCameraProjectionMatrixFlipped());
		}

		public Matrix4x4 GetGPUProjectionMatrixNoJitter(int viewIndex = 0)
		{
			if (WrappersManagerImpl.IsPatched(2822))
			{
				return WrappersManagerImpl.GetPatch(2822).__Gen_Wrap_74(ref this, viewIndex);
			}
			return GL.GetGPUProjectionMatrix(GetProjectionMatrixNoJitter(viewIndex), IsCameraProjectionMatrixFlipped());
		}

		[IDTag(1)]
		internal Matrix4x4 GetGPUProjectionMatrix(bool renderIntoTexture, int viewIndex = 0)
		{
			if (WrappersManagerImpl.IsPatched(1661))
			{
				return WrappersManagerImpl.GetPatch(1661).__Gen_Wrap_501(ref this, renderIntoTexture, viewIndex);
			}
			Matrix4x4 gPUProjectionMatrix = GL.GetGPUProjectionMatrix(GetProjectionMatrix(viewIndex), renderIntoTexture);
			if (!RenderingUtils.fixGPUProjectionDoubleJitter)
			{
				return m_JitterMatrix * gPUProjectionMatrix;
			}
			return gPUProjectionMatrix;
		}

		public bool IsSGSR2TemporalActive()
		{
			if (WrappersManagerImpl.IsPatched(1927))
			{
				return WrappersManagerImpl.GetPatch(1927).__Gen_Wrap_73(ref this);
			}
			if (activeUpscaler is SGSR2Upscaler)
			{
				return UpscalerManager.NeedsTemporalInputs(ref this);
			}
			return false;
		}

		internal bool IsExternalUpscalerActive()
		{
			if (WrappersManagerImpl.IsPatched(2502))
			{
				return WrappersManagerImpl.GetPatch(2502).__Gen_Wrap_73(ref this);
			}
			return UpscalerManager.IsActive(ref this);
		}

		public bool IsHandleYFlipped(RTHandle handle)
		{
			if (WrappersManagerImpl.IsPatched(231))
			{
				return WrappersManagerImpl.GetPatch(231).__Gen_Wrap_72(ref this, handle);
			}
			if (!SystemInfo.graphicsUVStartsAtTop)
			{
				return false;
			}
			if (cameraType == CameraType.SceneView || cameraType == CameraType.Preview)
			{
				return true;
			}
			return !(new RenderTargetIdentifier(handle.nameID, 0) == BuiltinRenderTextureType.CameraTarget);
		}

		public bool IsCameraProjectionMatrixFlipped()
		{
			if (WrappersManagerImpl.IsPatched(229))
			{
				return WrappersManagerImpl.GetPatch(229).__Gen_Wrap_73(ref this);
			}
			if (!SystemInfo.graphicsUVStartsAtTop)
			{
				return false;
			}
			ScriptableRenderer current = ScriptableRenderer.current;
			if (current != null)
			{
				RTHandle cameraColorTargetHandle = current.cameraColorTargetHandle;
				if (!((cameraColorTargetHandle != null) ? IsHandleYFlipped(cameraColorTargetHandle) : (cameraType == CameraType.SceneView || !(new RenderTargetIdentifier(current.cameraColorTarget, 0) == BuiltinRenderTextureType.CameraTarget))))
				{
					return targetTexture != null;
				}
				return true;
			}
			return true;
		}

		public bool IsRenderTargetProjectionMatrixFlipped(RTHandle color, RTHandle depth = null)
		{
			if (WrappersManagerImpl.IsPatched(2695))
			{
				return WrappersManagerImpl.GetPatch(2695).__Gen_Wrap_863(ref this, color, depth);
			}
			if (!SystemInfo.graphicsUVStartsAtTop)
			{
				return false;
			}
			if (!(targetTexture != null))
			{
				return IsHandleYFlipped(color ?? depth);
			}
			return true;
		}

		internal bool IsTemporalAAEnabled()
		{
			if (WrappersManagerImpl.IsPatched(1956))
			{
				return WrappersManagerImpl.GetPatch(1956).__Gen_Wrap_73(ref this);
			}
			camera.TryGetComponent<UniversalAdditionalCameraData>(out var _);
			if ((antialiasing == AntialiasingMode.TemporalAntiAliasing || antialiasing == AntialiasingMode.SubpixelMorphologicalAntiAliasing) && taaPersistentData != null && cameraTargetDescriptor.msaaSamples == 1 && !camera.allowDynamicResolution)
			{
				return postProcessEnabled;
			}
			return false;
		}
	}
}
