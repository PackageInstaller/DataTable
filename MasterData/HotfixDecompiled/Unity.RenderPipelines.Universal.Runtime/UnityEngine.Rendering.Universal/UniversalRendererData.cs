namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[ExcludeFromPreset]
	[ReloadGroup]
	public class UniversalRendererData : ScriptableRendererData, ISerializationCallbackReceiver
	{
		[Serializable]
		[ReloadGroup]
		public sealed class ShaderResources
		{
			[Reload("Shaders/Utils/Blit.shader", ReloadAttribute.Package.Root)]
			public Shader blitPS;

			[Reload("Shaders/Utils/CopyDepth.shader", ReloadAttribute.Package.Root)]
			public Shader copyDepthPS;

			[Obsolete("Obsolete, this feature will be supported by new 'ScreenSpaceShadows' renderer feature")]
			public Shader screenSpaceShadowPS;

			[Reload("Shaders/Utils/Sampling.shader", ReloadAttribute.Package.Root)]
			public Shader samplingPS;

			[Reload("Shaders/Utils/StencilDeferred.shader", ReloadAttribute.Package.Root)]
			public Shader stencilDeferredPS;

			[Reload("Shaders/Utils/FallbackError.shader", ReloadAttribute.Package.Root)]
			public Shader fallbackErrorPS;

			[Reload("Shaders/Utils/FallbackLoading.shader", ReloadAttribute.Package.Root)]
			public Shader fallbackLoadingPS;

			[Obsolete("Use fallbackErrorPS instead")]
			[Reload("Shaders/Utils/MaterialError.shader", ReloadAttribute.Package.Root)]
			public Shader materialErrorPS;

			[Reload("Shaders/Utils/CoreBlit.shader", ReloadAttribute.Package.Root)]
			[SerializeField]
			internal Shader coreBlitPS;

			[Reload("Shaders/Utils/CoreBlitColorAndDepth.shader", ReloadAttribute.Package.Root)]
			[SerializeField]
			internal Shader coreBlitColorAndDepthPS;

			[Reload("Shaders/Utils/BlitHDROverlay.shader", ReloadAttribute.Package.Root)]
			[SerializeField]
			internal Shader blitHDROverlay;

			[Reload("Shaders/CameraMotionVectors.shader", ReloadAttribute.Package.Root)]
			public Shader cameraMotionVector;

			[Reload("Shaders/ObjectMotionVectors.shader", ReloadAttribute.Package.Root)]
			public Shader objectMotionVector;

			[Reload("Shaders/PostProcessing/LensFlareDataDriven.shader", ReloadAttribute.Package.Root)]
			public Shader dataDrivenLensFlare;

			[Reload("Hidden/SGSR2/Convert", ReloadAttribute.Package.Builtin)]
			public Shader sgsr2ConvertPS;

			[Reload("Hidden/SGSR2/Upscale", ReloadAttribute.Package.Builtin)]
			public Shader sgsr2UpscalePS;

			public ComputeShader sgsr2ConvertCS;

			public ComputeShader sgsr2ActivateCS;

			public ComputeShader sgsr2UpscaleCS;

			public ComputeShader sgsr2SharpenCS;
		}

		public PostProcessData postProcessData;

		public ShaderResources shaders;

		private const int k_LatestAssetVersion = 2;

		[SerializeField]
		private int m_AssetVersion;

		[SerializeField]
		private LayerMask m_OpaqueLayerMask = -1;

		[SerializeField]
		private LayerMask m_TransparentLayerMask = -1;

		[SerializeField]
		private StencilStateData m_DefaultStencilState = new StencilStateData
		{
			passOperation = StencilOp.Replace
		};

		[SerializeField]
		private bool m_ShadowTransparentReceive = true;

		[SerializeField]
		private RenderingMode m_RenderingMode;

		[SerializeField]
		private bool m_UseClusteredReflectionProbes;

		[SerializeField]
		private bool m_UseForwardPlusZBinning;

		[SerializeField]
		private bool m_UseAdditionalLightBudget;

		[SerializeField]
		private LayerMask m_AdditionalLightBudgetExemptMask = 0;

		[SerializeField]
		private DepthPrimingMode m_DepthPrimingMode;

		[SerializeField]
		private CopyDepthMode m_CopyDepthMode = CopyDepthMode.AfterTransparents;

		[SerializeField]
		private bool m_IsUI;

		[SerializeField]
		private bool m_AccurateGbufferNormals;

		[SerializeField]
		private bool m_CharacterSplit;

		[SerializeField]
		private LayerMask m_CharacterLayerMask = -1;

		[SerializeField]
		private IntermediateTextureMode m_IntermediateTextureMode = IntermediateTextureMode.Always;

		public LayerMask opaqueLayerMask
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2715))
				{
					return WrappersManagerImpl.GetPatch(2715).__Gen_Wrap_6(this);
				}
				return m_OpaqueLayerMask;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2716))
				{
					WrappersManagerImpl.GetPatch(2716).__Gen_Wrap_546(this, value);
					return;
				}
				SetDirty();
				m_OpaqueLayerMask = value;
			}
		}

		public LayerMask transparentLayerMask
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2717))
				{
					return WrappersManagerImpl.GetPatch(2717).__Gen_Wrap_6(this);
				}
				return m_TransparentLayerMask;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2718))
				{
					WrappersManagerImpl.GetPatch(2718).__Gen_Wrap_546(this, value);
					return;
				}
				SetDirty();
				m_TransparentLayerMask = value;
			}
		}

		public StencilStateData defaultStencilState
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2719))
				{
					return WrappersManagerImpl.GetPatch(2719).__Gen_Wrap_547(this);
				}
				return m_DefaultStencilState;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2720))
				{
					WrappersManagerImpl.GetPatch(2720).__Gen_Wrap_38(this, value);
					return;
				}
				SetDirty();
				m_DefaultStencilState = value;
			}
		}

		public bool shadowTransparentReceive
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2721))
				{
					return WrappersManagerImpl.GetPatch(2721).__Gen_Wrap_0(this);
				}
				return m_ShadowTransparentReceive;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2722))
				{
					WrappersManagerImpl.GetPatch(2722).__Gen_Wrap_30(this, value);
					return;
				}
				SetDirty();
				m_ShadowTransparentReceive = value;
			}
		}

		public bool IsUI
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2723))
				{
					return WrappersManagerImpl.GetPatch(2723).__Gen_Wrap_0(this);
				}
				return m_IsUI;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2724))
				{
					WrappersManagerImpl.GetPatch(2724).__Gen_Wrap_30(this, value);
					return;
				}
				SetDirty();
				m_IsUI = value;
			}
		}

		public RenderingMode renderingMode
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2131))
				{
					return WrappersManagerImpl.GetPatch(2131).__Gen_Wrap_548(this);
				}
				return m_RenderingMode;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2725))
				{
					WrappersManagerImpl.GetPatch(2725).__Gen_Wrap_549(this, value);
					return;
				}
				SetDirty();
				m_RenderingMode = value;
			}
		}

		public bool useClusteredReflectionProbes
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2726))
				{
					return WrappersManagerImpl.GetPatch(2726).__Gen_Wrap_0(this);
				}
				return m_UseClusteredReflectionProbes;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2727))
				{
					WrappersManagerImpl.GetPatch(2727).__Gen_Wrap_30(this, value);
					return;
				}
				SetDirty();
				m_UseClusteredReflectionProbes = value;
			}
		}

		public bool useForwardPlusZBinning
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2728))
				{
					return WrappersManagerImpl.GetPatch(2728).__Gen_Wrap_0(this);
				}
				return m_UseForwardPlusZBinning;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2729))
				{
					WrappersManagerImpl.GetPatch(2729).__Gen_Wrap_30(this, value);
					return;
				}
				SetDirty();
				m_UseForwardPlusZBinning = value;
			}
		}

		public bool useAdditionalLightBudget
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2730))
				{
					return WrappersManagerImpl.GetPatch(2730).__Gen_Wrap_0(this);
				}
				return m_UseAdditionalLightBudget;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2731))
				{
					WrappersManagerImpl.GetPatch(2731).__Gen_Wrap_30(this, value);
					return;
				}
				SetDirty();
				m_UseAdditionalLightBudget = value;
			}
		}

		public LayerMask additionalLightBudgetExemptMask
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2732))
				{
					return WrappersManagerImpl.GetPatch(2732).__Gen_Wrap_6(this);
				}
				return m_AdditionalLightBudgetExemptMask;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2733))
				{
					WrappersManagerImpl.GetPatch(2733).__Gen_Wrap_546(this, value);
					return;
				}
				SetDirty();
				m_AdditionalLightBudgetExemptMask = value;
			}
		}

		public DepthPrimingMode depthPrimingMode
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2734))
				{
					return WrappersManagerImpl.GetPatch(2734).__Gen_Wrap_808(this);
				}
				return m_DepthPrimingMode;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2735))
				{
					WrappersManagerImpl.GetPatch(2735).__Gen_Wrap_809(this, value);
					return;
				}
				SetDirty();
				m_DepthPrimingMode = value;
			}
		}

		public CopyDepthMode copyDepthMode
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2736))
				{
					return WrappersManagerImpl.GetPatch(2736).__Gen_Wrap_873(this);
				}
				return m_CopyDepthMode;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2737))
				{
					WrappersManagerImpl.GetPatch(2737).__Gen_Wrap_874(this, value);
					return;
				}
				SetDirty();
				m_CopyDepthMode = value;
			}
		}

		public bool accurateGbufferNormals
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2132))
				{
					return WrappersManagerImpl.GetPatch(2132).__Gen_Wrap_0(this);
				}
				return m_AccurateGbufferNormals;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2738))
				{
					WrappersManagerImpl.GetPatch(2738).__Gen_Wrap_30(this, value);
					return;
				}
				SetDirty();
				m_AccurateGbufferNormals = value;
			}
		}

		public bool characterSplit
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2739))
				{
					return WrappersManagerImpl.GetPatch(2739).__Gen_Wrap_0(this);
				}
				return m_CharacterSplit;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2740))
				{
					WrappersManagerImpl.GetPatch(2740).__Gen_Wrap_30(this, value);
					return;
				}
				SetDirty();
				m_CharacterSplit = value;
			}
		}

		public LayerMask characterLayerMask
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2741))
				{
					return WrappersManagerImpl.GetPatch(2741).__Gen_Wrap_6(this);
				}
				return m_CharacterLayerMask;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2742))
				{
					WrappersManagerImpl.GetPatch(2742).__Gen_Wrap_546(this, value);
					return;
				}
				SetDirty();
				m_CharacterLayerMask = value;
			}
		}

		public IntermediateTextureMode intermediateTextureMode
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2743))
				{
					return WrappersManagerImpl.GetPatch(2743).__Gen_Wrap_875(this);
				}
				return m_IntermediateTextureMode;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2744))
				{
					WrappersManagerImpl.GetPatch(2744).__Gen_Wrap_876(this, value);
					return;
				}
				SetDirty();
				m_IntermediateTextureMode = value;
			}
		}

		protected override ScriptableRenderer Create()
		{
			if (WrappersManagerImpl.IsPatched(2713))
			{
				return WrappersManagerImpl.GetPatch(2713).__Gen_Wrap_316(this);
			}
			if (!Application.isPlaying)
			{
				ReloadAllNullProperties();
			}
			return new UniversalRenderer(this);
		}

		protected override void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(2745))
			{
				WrappersManagerImpl.GetPatch(2745).__Gen_Wrap_1(this);
				return;
			}
			base.OnEnable();
			if (shaders != null)
			{
				ReloadAllNullProperties();
			}
		}

		private void ReloadAllNullProperties()
		{
			if (WrappersManagerImpl.IsPatched(2714))
			{
				WrappersManagerImpl.GetPatch(2714).__Gen_Wrap_1(this);
			}
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
			if (WrappersManagerImpl.IsPatched(2746))
			{
				WrappersManagerImpl.GetPatch(2746).__Gen_Wrap_1(this);
			}
			else
			{
				m_AssetVersion = 2;
			}
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
			if (WrappersManagerImpl.IsPatched(2747))
			{
				WrappersManagerImpl.GetPatch(2747).__Gen_Wrap_1(this);
				return;
			}
			if (m_AssetVersion <= 1)
			{
				m_CopyDepthMode = CopyDepthMode.AfterOpaques;
			}
			m_AssetVersion = 2;
		}

		public void <>iFixBaseProxy_OnEnable()
		{
			base.OnEnable();
		}
	}
}
