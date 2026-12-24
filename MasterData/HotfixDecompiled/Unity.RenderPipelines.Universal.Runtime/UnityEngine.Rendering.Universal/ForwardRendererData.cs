namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[ExcludeFromPreset]
	[Obsolete("ForwardRendererData has been deprecated (UnityUpgradable) -> UniversalRendererData", true)]
	[ReloadGroup]
	public class ForwardRendererData : ScriptableRendererData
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

			[Reload("Shaders/Utils/MaterialError.shader", ReloadAttribute.Package.Root)]
			[Obsolete("Use fallbackErrorPS instead")]
			public Shader materialErrorPS;

			[Reload("Shaders/Utils/CoreBlit.shader", ReloadAttribute.Package.Root)]
			[SerializeField]
			internal Shader coreBlitPS;

			[SerializeField]
			[Reload("Shaders/Utils/CoreBlitColorAndDepth.shader", ReloadAttribute.Package.Root)]
			internal Shader coreBlitColorAndDepthPS;

			[Reload("Shaders/CameraMotionVectors.shader", ReloadAttribute.Package.Root)]
			public Shader cameraMotionVector;

			[Reload("Shaders/ObjectMotionVectors.shader", ReloadAttribute.Package.Root)]
			public Shader objectMotionVector;
		}

		private const string k_ErrorMessage = "ForwardRendererData has been deprecated. Use UniversalRendererData instead";

		public ShaderResources shaders;

		public PostProcessData postProcessData;

		[SerializeField]
		private LayerMask m_OpaqueLayerMask;

		[SerializeField]
		private LayerMask m_TransparentLayerMask;

		[SerializeField]
		private StencilStateData m_DefaultStencilState;

		[SerializeField]
		private bool m_ShadowTransparentReceive;

		[SerializeField]
		private RenderingMode m_RenderingMode;

		[SerializeField]
		private DepthPrimingMode m_DepthPrimingMode;

		[SerializeField]
		private bool m_AccurateGbufferNormals;

		[SerializeField]
		private bool m_CharacterSplit;

		[SerializeField]
		private LayerMask m_CharacterLayerMask;

		[SerializeField]
		private bool m_ClusteredRendering;

		[SerializeField]
		private TileSize m_TileSize;

		public LayerMask opaqueLayerMask
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1749))
				{
					return WrappersManagerImpl.GetPatch(1749).__Gen_Wrap_6(this);
				}
				throw new NotSupportedException("ForwardRendererData has been deprecated. Use UniversalRendererData instead");
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1750))
				{
					WrappersManagerImpl.GetPatch(1750).__Gen_Wrap_546(this, value);
					return;
				}
				throw new NotSupportedException("ForwardRendererData has been deprecated. Use UniversalRendererData instead");
			}
		}

		public LayerMask transparentLayerMask
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1751))
				{
					return WrappersManagerImpl.GetPatch(1751).__Gen_Wrap_6(this);
				}
				throw new NotSupportedException("ForwardRendererData has been deprecated. Use UniversalRendererData instead");
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1752))
				{
					WrappersManagerImpl.GetPatch(1752).__Gen_Wrap_546(this, value);
					return;
				}
				throw new NotSupportedException("ForwardRendererData has been deprecated. Use UniversalRendererData instead");
			}
		}

		public StencilStateData defaultStencilState
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1753))
				{
					return WrappersManagerImpl.GetPatch(1753).__Gen_Wrap_547(this);
				}
				throw new NotSupportedException("ForwardRendererData has been deprecated. Use UniversalRendererData instead");
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1754))
				{
					WrappersManagerImpl.GetPatch(1754).__Gen_Wrap_38(this, value);
					return;
				}
				throw new NotSupportedException("ForwardRendererData has been deprecated. Use UniversalRendererData instead");
			}
		}

		public bool shadowTransparentReceive
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1755))
				{
					return WrappersManagerImpl.GetPatch(1755).__Gen_Wrap_0(this);
				}
				throw new NotSupportedException("ForwardRendererData has been deprecated. Use UniversalRendererData instead");
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1756))
				{
					WrappersManagerImpl.GetPatch(1756).__Gen_Wrap_30(this, value);
					return;
				}
				throw new NotSupportedException("ForwardRendererData has been deprecated. Use UniversalRendererData instead");
			}
		}

		public RenderingMode renderingMode
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1757))
				{
					return WrappersManagerImpl.GetPatch(1757).__Gen_Wrap_548(this);
				}
				throw new NotSupportedException("ForwardRendererData has been deprecated. Use UniversalRendererData instead");
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1758))
				{
					WrappersManagerImpl.GetPatch(1758).__Gen_Wrap_549(this, value);
					return;
				}
				throw new NotSupportedException("ForwardRendererData has been deprecated. Use UniversalRendererData instead");
			}
		}

		public bool accurateGbufferNormals
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1759))
				{
					return WrappersManagerImpl.GetPatch(1759).__Gen_Wrap_0(this);
				}
				throw new NotSupportedException("ForwardRendererData has been deprecated. Use UniversalRendererData instead");
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1760))
				{
					WrappersManagerImpl.GetPatch(1760).__Gen_Wrap_30(this, value);
					return;
				}
				throw new NotSupportedException("ForwardRendererData has been deprecated. Use UniversalRendererData instead");
			}
		}

		protected override ScriptableRenderer Create()
		{
			if (WrappersManagerImpl.IsPatched(1748))
			{
				return WrappersManagerImpl.GetPatch(1748).__Gen_Wrap_316(this);
			}
			Debug.LogWarning("Forward Renderer Data has been deprecated, " + name + " will be upgraded to a UniversalRendererData.");
			return null;
		}
	}
}
