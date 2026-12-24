namespace DebugView
{
	public class RFDebugView : ScriptableRendererFeature
	{
		public static RFDebugView instance;

		private OverdrawPass overdrawOpaquePass;

		private OverdrawPass overdrawTransparentPass;

		private Shader overdraShader;

		private MeshInfoPass uv_OpaquePass;

		private MeshInfoPass uv_TransparentPass;

		private Shader meshinfoShader;

		private MeshInfoPass uv1_OpaquePass;

		private MeshInfoPass uv1_TransparentPass;

		private MeshInfoPass uv2_OpaquePass;

		private MeshInfoPass uv2_TransparentPass;

		private MeshInfoPass posWS_OpaquePass;

		private MeshInfoPass posWS_TransparentPass;

		private MeshInfoPass vertcol_OpaquePass;

		private MeshInfoPass vertcol_TransparentPass;

		private MeshInfoPass normalVert_OpaquePass;

		private MeshInfoPass normalVert_TransparentPass;

		private MeshInfoPass depth_OpaquePass;

		private MeshInfoPass depth_TransparentPass;

		private EmissiveMaskPass emi_OpaquePass;

		private EmissiveMaskPass emi_TransparentPass;

		private Shader emiShader;

		private CharacterInfoPass characterMask_OpaquePass;

		private CharacterInfoPass characterMask_TransparentPass;

		private CharacterInfoPass characterDepth_OpaquePass;

		private CharacterInfoPass characterDepth_TransparentPass;

		private Shader charainfoShader;

		private MipmapPass mipmapOpaquePass;

		private MipmapPass mipmapTransparentPass;

		private Shader mipmapShader;

		private ObjectIDPass objectIDOpaquePass;

		private ObjectIDPass objectIDTransparentPass;

		private ObjectIDPass materialIDOpaquePass;

		private ObjectIDPass materialIDTransparentPass;

		private AllObjectIDPass allObjectIDOpaquePass;

		private AllObjectIDPass allObjectIDTransparentPass;

		private AllObjectIDPass allMaterialIDOpaquePass;

		private AllObjectIDPass allMaterialIDTransparentPass;

		private Shader objectIDShader;

		private RendererPass rendererOpaquePass;

		private RendererPass rendererTransparentPass;

		private Shader rendererShader;

		public void OnValidate()
		{
		}

		public override void Create()
		{
			name = "DebugView";
			instance = this;
		}

		public void UpdateRenderers()
		{
			uv_OpaquePass?.UpdateRenderers();
			uv_TransparentPass?.UpdateRenderers();
			uv1_OpaquePass?.UpdateRenderers();
			uv1_TransparentPass?.UpdateRenderers();
			uv2_OpaquePass?.UpdateRenderers();
			uv2_TransparentPass?.UpdateRenderers();
			posWS_OpaquePass?.UpdateRenderers();
			posWS_TransparentPass?.UpdateRenderers();
			depth_OpaquePass?.UpdateRenderers();
			depth_TransparentPass?.UpdateRenderers();
			vertcol_OpaquePass?.UpdateRenderers();
			vertcol_TransparentPass?.UpdateRenderers();
			normalVert_OpaquePass?.UpdateRenderers();
			normalVert_TransparentPass?.UpdateRenderers();
			mipmapOpaquePass?.UpdateRenderers();
			mipmapTransparentPass?.UpdateRenderers();
			objectIDOpaquePass?.UpdateRenderers();
			objectIDTransparentPass?.UpdateRenderers();
			materialIDOpaquePass?.UpdateRenderers();
			materialIDTransparentPass?.UpdateRenderers();
			allObjectIDOpaquePass?.UpdateRenderers();
			allObjectIDTransparentPass?.UpdateRenderers();
			allMaterialIDOpaquePass?.UpdateRenderers();
			allMaterialIDTransparentPass?.UpdateRenderers();
			rendererOpaquePass?.UpdateRenderers();
			rendererTransparentPass?.UpdateRenderers();
			emi_OpaquePass?.UpdateRenderers();
			emi_TransparentPass?.UpdateRenderers();
			characterMask_OpaquePass?.UpdateRenderers();
			characterMask_TransparentPass?.UpdateRenderers();
			characterDepth_OpaquePass?.UpdateRenderers();
			characterDepth_TransparentPass?.UpdateRenderers();
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
		}
	}
}
