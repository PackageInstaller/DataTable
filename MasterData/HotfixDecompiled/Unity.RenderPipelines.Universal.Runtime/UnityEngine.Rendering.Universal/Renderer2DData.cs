namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[ReloadGroup]
	[ExcludeFromPreset]
	[MovedFrom("UnityEngine.Experimental.Rendering.Universal")]
	public class Renderer2DData : ScriptableRendererData
	{
		internal enum Renderer2DDefaultMaterialType
		{
			Lit,
			Unlit,
			Custom
		}

		[SerializeField]
		private TransparencySortMode m_TransparencySortMode;

		[SerializeField]
		private Vector3 m_TransparencySortAxis = Vector3.up;

		[SerializeField]
		private float m_HDREmulationScale = 1f;

		[SerializeField]
		[Range(0.01f, 1f)]
		private float m_LightRenderTextureScale = 0.5f;

		[SerializeField]
		[FormerlySerializedAs("m_LightOperations")]
		private Light2DBlendStyle[] m_LightBlendStyles;

		[SerializeField]
		private bool m_UseDepthStencilBuffer = true;

		[SerializeField]
		private bool m_UseCameraSortingLayersTexture;

		[SerializeField]
		private int m_CameraSortingLayersTextureBound;

		[SerializeField]
		private Downsampling m_CameraSortingLayerDownsamplingMethod;

		[SerializeField]
		private uint m_MaxLightRenderTextureCount = 16u;

		[SerializeField]
		private uint m_MaxShadowRenderTextureCount = 1u;

		[SerializeField]
		[Reload("Shaders/2D/Light2D-Shape.shader", ReloadAttribute.Package.Root)]
		private Shader m_ShapeLightShader;

		[Reload("Shaders/2D/Light2D-Shape-Volumetric.shader", ReloadAttribute.Package.Root)]
		[SerializeField]
		private Shader m_ShapeLightVolumeShader;

		[SerializeField]
		[Reload("Shaders/2D/Light2D-Point.shader", ReloadAttribute.Package.Root)]
		private Shader m_PointLightShader;

		[SerializeField]
		[Reload("Shaders/2D/Light2D-Point-Volumetric.shader", ReloadAttribute.Package.Root)]
		private Shader m_PointLightVolumeShader;

		[SerializeField]
		[Reload("Shaders/Utils/CoreBlit.shader", ReloadAttribute.Package.Root)]
		private Shader m_CoreBlitShader;

		[Reload("Shaders/Utils/BlitHDROverlay.shader", ReloadAttribute.Package.Root)]
		[SerializeField]
		private Shader m_BlitHDROverlay;

		[Reload("Shaders/Utils/CoreBlitColorAndDepth.shader", ReloadAttribute.Package.Root)]
		[SerializeField]
		private Shader m_CoreBlitColorAndDepthPS;

		[Reload("Shaders/Utils/Sampling.shader", ReloadAttribute.Package.Root)]
		[SerializeField]
		private Shader m_SamplingShader;

		[Reload("Shaders/2D/Shadow2D-Projected.shader", ReloadAttribute.Package.Root)]
		[SerializeField]
		private Shader m_ProjectedShadowShader;

		[SerializeField]
		[Reload("Shaders/2D/Shadow2D-Shadow-Sprite.shader", ReloadAttribute.Package.Root)]
		private Shader m_SpriteShadowShader;

		[SerializeField]
		[Reload("Shaders/2D/Shadow2D-Unshadow-Sprite.shader", ReloadAttribute.Package.Root)]
		private Shader m_SpriteUnshadowShader;

		[SerializeField]
		[Reload("Shaders/2D/Shadow2D-Unshadow-Geometry.shader", ReloadAttribute.Package.Root)]
		private Shader m_GeometryUnshadowShader;

		[SerializeField]
		[Reload("Shaders/Utils/FallbackError.shader", ReloadAttribute.Package.Root)]
		private Shader m_FallbackErrorShader;

		[SerializeField]
		private PostProcessData m_PostProcessData;

		[Reload("Runtime/2D/Data/Textures/FalloffLookupTexture.png", ReloadAttribute.Package.Root)]
		[HideInInspector]
		[SerializeField]
		private Texture2D m_FallOffLookup;

		internal RTHandle normalsRenderTarget;

		internal int normalsRenderTargetId;

		internal RTHandle shadowsRenderTarget;

		internal int shadowsRenderTargetId;

		internal RTHandle cameraSortingLayerRenderTarget;

		internal int cameraSortingLayerRenderTargetId;

		public float hdrEmulationScale
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(716))
				{
					return WrappersManagerImpl.GetPatch(716).__Gen_Wrap_7(this);
				}
				return m_HDREmulationScale;
			}
		}

		internal float lightRenderTextureScale
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(635))
				{
					return WrappersManagerImpl.GetPatch(635).__Gen_Wrap_7(this);
				}
				return m_LightRenderTextureScale;
			}
		}

		public Light2DBlendStyle[] lightBlendStyles
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(646))
				{
					return WrappersManagerImpl.GetPatch(646).__Gen_Wrap_263(this);
				}
				return m_LightBlendStyles;
			}
		}

		internal bool useDepthStencilBuffer
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(642))
				{
					return WrappersManagerImpl.GetPatch(642).__Gen_Wrap_0(this);
				}
				return m_UseDepthStencilBuffer;
			}
		}

		internal Texture2D fallOffLookup
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(701))
				{
					return WrappersManagerImpl.GetPatch(701).__Gen_Wrap_10(this);
				}
				return m_FallOffLookup;
			}
		}

		internal Shader shapeLightShader
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(688))
				{
					return WrappersManagerImpl.GetPatch(688).__Gen_Wrap_268(this);
				}
				return m_ShapeLightShader;
			}
		}

		internal Shader shapeLightVolumeShader
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(686))
				{
					return WrappersManagerImpl.GetPatch(686).__Gen_Wrap_268(this);
				}
				return m_ShapeLightVolumeShader;
			}
		}

		internal Shader pointLightShader
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(689))
				{
					return WrappersManagerImpl.GetPatch(689).__Gen_Wrap_268(this);
				}
				return m_PointLightShader;
			}
		}

		internal Shader pointLightVolumeShader
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(687))
				{
					return WrappersManagerImpl.GetPatch(687).__Gen_Wrap_268(this);
				}
				return m_PointLightVolumeShader;
			}
		}

		internal Shader blitShader
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(842))
				{
					return WrappersManagerImpl.GetPatch(842).__Gen_Wrap_268(this);
				}
				return m_CoreBlitShader;
			}
		}

		internal Shader blitHDROverlay
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(843))
				{
					return WrappersManagerImpl.GetPatch(843).__Gen_Wrap_268(this);
				}
				return m_BlitHDROverlay;
			}
		}

		internal Shader coreBlitPS
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(844))
				{
					return WrappersManagerImpl.GetPatch(844).__Gen_Wrap_268(this);
				}
				return m_CoreBlitShader;
			}
		}

		internal Shader coreBlitColorAndDepthPS
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(845))
				{
					return WrappersManagerImpl.GetPatch(845).__Gen_Wrap_268(this);
				}
				return m_CoreBlitColorAndDepthPS;
			}
		}

		internal Shader samplingShader
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(846))
				{
					return WrappersManagerImpl.GetPatch(846).__Gen_Wrap_268(this);
				}
				return m_SamplingShader;
			}
		}

		internal PostProcessData postProcessData
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(847))
				{
					return WrappersManagerImpl.GetPatch(847).__Gen_Wrap_335(this);
				}
				return m_PostProcessData;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(848))
				{
					WrappersManagerImpl.GetPatch(848).__Gen_Wrap_38(this, value);
				}
				else
				{
					m_PostProcessData = value;
				}
			}
		}

		internal Shader spriteShadowShader
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(668))
				{
					return WrappersManagerImpl.GetPatch(668).__Gen_Wrap_268(this);
				}
				return m_SpriteShadowShader;
			}
		}

		internal Shader spriteUnshadowShader
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(672))
				{
					return WrappersManagerImpl.GetPatch(672).__Gen_Wrap_268(this);
				}
				return m_SpriteUnshadowShader;
			}
		}

		internal Shader geometryUnshadowShader
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(659))
				{
					return WrappersManagerImpl.GetPatch(659).__Gen_Wrap_268(this);
				}
				return m_GeometryUnshadowShader;
			}
		}

		internal Shader projectedShadowShader
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(664))
				{
					return WrappersManagerImpl.GetPatch(664).__Gen_Wrap_268(this);
				}
				return m_ProjectedShadowShader;
			}
		}

		internal TransparencySortMode transparencySortMode
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(615))
				{
					return WrappersManagerImpl.GetPatch(615).__Gen_Wrap_250(this);
				}
				return m_TransparencySortMode;
			}
		}

		internal Vector3 transparencySortAxis
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(616))
				{
					return WrappersManagerImpl.GetPatch(616).__Gen_Wrap_251(this);
				}
				return m_TransparencySortAxis;
			}
		}

		internal uint lightRenderTextureMemoryBudget
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(709))
				{
					return WrappersManagerImpl.GetPatch(709).__Gen_Wrap_289(this);
				}
				return m_MaxLightRenderTextureCount;
			}
		}

		internal uint shadowRenderTextureMemoryBudget
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(712))
				{
					return WrappersManagerImpl.GetPatch(712).__Gen_Wrap_289(this);
				}
				return m_MaxShadowRenderTextureCount;
			}
		}

		internal bool useCameraSortingLayerTexture
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(626))
				{
					return WrappersManagerImpl.GetPatch(626).__Gen_Wrap_0(this);
				}
				return m_UseCameraSortingLayersTexture;
			}
		}

		internal int cameraSortingLayerTextureBound
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(623))
				{
					return WrappersManagerImpl.GetPatch(623).__Gen_Wrap_12(this);
				}
				return m_CameraSortingLayersTextureBound;
			}
		}

		internal Downsampling cameraSortingLayerDownsamplingMethod
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(618))
				{
					return WrappersManagerImpl.GetPatch(618).__Gen_Wrap_253(this);
				}
				return m_CameraSortingLayerDownsamplingMethod;
			}
		}

		internal Dictionary<uint, Material> lightMaterials { get; } = new Dictionary<uint, Material>();

		internal Material[] spriteSelfShadowMaterial { get; set; }

		internal Material[] spriteUnshadowMaterial { get; set; }

		internal Material[] geometryUnshadowMaterial { get; set; }

		internal Material[] projectedShadowMaterial { get; set; }

		internal Material[] stencilOnlyShadowMaterial { get; set; }

		internal bool isNormalsRenderTargetValid { get; set; }

		internal float normalsRenderTargetScale { get; set; }

		internal ILight2DCullResult lightCullResult { get; set; }

		protected override ScriptableRenderer Create()
		{
			if (WrappersManagerImpl.IsPatched(849))
			{
				return WrappersManagerImpl.GetPatch(849).__Gen_Wrap_316(this);
			}
			return new Renderer2D(this);
		}

		internal void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(752))
			{
				WrappersManagerImpl.GetPatch(752).__Gen_Wrap_1(this);
				return;
			}
			for (int i = 0; i < m_LightBlendStyles.Length; i++)
			{
				m_LightBlendStyles[i].renderTargetHandle?.Release();
			}
			foreach (KeyValuePair<uint, Material> lightMaterial in lightMaterials)
			{
				CoreUtils.Destroy(lightMaterial.Value);
			}
			lightMaterials.Clear();
		}

		protected override void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(850))
			{
				WrappersManagerImpl.GetPatch(850).__Gen_Wrap_1(this);
				return;
			}
			base.OnEnable();
			for (int i = 0; i < m_LightBlendStyles.Length; i++)
			{
				m_LightBlendStyles[i].renderTargetHandleId = Shader.PropertyToID($"_ShapeLightTexture{i}");
				m_LightBlendStyles[i].renderTargetHandle = RTHandles.Alloc(m_LightBlendStyles[i].renderTargetHandleId, $"_ShapeLightTexture{i}");
			}
			normalsRenderTargetId = Shader.PropertyToID("_NormalMap");
			normalsRenderTarget = RTHandles.Alloc(normalsRenderTargetId, "_NormalMap");
			shadowsRenderTargetId = Shader.PropertyToID("_ShadowTex");
			shadowsRenderTarget = RTHandles.Alloc(shadowsRenderTargetId, "_ShadowTex");
			cameraSortingLayerRenderTargetId = Shader.PropertyToID("_CameraSortingLayerTexture");
			cameraSortingLayerRenderTarget = RTHandles.Alloc(cameraSortingLayerRenderTargetId, "_CameraSortingLayerTexture");
			spriteSelfShadowMaterial = null;
			spriteUnshadowMaterial = null;
			projectedShadowMaterial = null;
			stencilOnlyShadowMaterial = null;
		}

		public void <>iFixBaseProxy_OnEnable()
		{
			base.OnEnable();
		}
	}
}
