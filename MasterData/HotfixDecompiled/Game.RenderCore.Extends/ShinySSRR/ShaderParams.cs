namespace ShinySSRR
{
	public static class ShaderParams
	{
		public static int MainTex = Shader.PropertyToID((string)("_MainTex"));

		public static int NoiseTex = Shader.PropertyToID((string)("_NoiseTex"));

		public static int BumpMap = Shader.PropertyToID((string)("_BumpMap"));

		public static int BumpMap_ST = Shader.PropertyToID((string)("_BumpMap_ST"));

		public static int BumpMap_Scale = Shader.PropertyToID((string)("_BumpScale"));

		public static int BaseMap_ST = Shader.PropertyToID((string)("_BaseMap_ST"));

		public static int MetallicGradientTex = Shader.PropertyToID((string)("_MetallicGradientTex"));

		public static int SmoothnessGradientTex = Shader.PropertyToID((string)("_SmoothnessGradientTex"));

		public static int SkyboxCubemap = Shader.PropertyToID((string)("_SkyboxCubemap"));

		public static int CameraDepthTexture = Shader.PropertyToID((string)("_CameraDepthTexture"));

		public static int CameraNormalsTexture = Shader.PropertyToID((string)("_CameraNormalsTexture"));

		public static int MotionVectorTexture = Shader.PropertyToID((string)("_MotionVectorTexture"));

		public static int HistoryJitterOffset = Shader.PropertyToID((string)("_SSRHistoryJitterOffset"));

		public static int CameraGBuffer0 = Shader.PropertyToID((string)("_GBuffer0"));

		public static int CameraGBuffer1 = Shader.PropertyToID((string)("_GBuffer1"));

		public static int CameraGBuffer2 = Shader.PropertyToID((string)("_GBuffer2"));

		public static int Color = Shader.PropertyToID((string)("_Color"));

		public static int BaseColor = Shader.PropertyToID((string)("_BaseColor"));

		public static int Smoothness = Shader.PropertyToID((string)("_Smoothness"));

		public static int Reflectivity = Shader.PropertyToID((string)("_Metallic"));

		public static int SmoothnessMap = Shader.PropertyToID((string)("_SmoothnessMap"));

		public static int MetallicGlossMap = Shader.PropertyToID((string)("_MetallicGlossMap"));

		public static int VGameLitMode = Shader.PropertyToID((string)("_VGameLitMode"));

		public static int VGameLitParams0 = Shader.PropertyToID((string)("_VGameLitParams0"));

		public static int VGameLitParams1 = Shader.PropertyToID((string)("_VGameLitParams1"));

		public static int MaterialData = Shader.PropertyToID((string)("_MaterialData"));

		public static int DistortionData = Shader.PropertyToID((string)("_DistortionData"));

		public static int SSRSettings = Shader.PropertyToID((string)("_SSRSettings"));

		public static int SSRSettings2 = Shader.PropertyToID((string)("_SSRSettings2"));

		public static int SSRSettings3 = Shader.PropertyToID((string)("_SSRSettings3"));

		public static int SSRSettings4 = Shader.PropertyToID((string)("_SSRSettings4"));

		public static int SSRSettings5 = Shader.PropertyToID((string)("_SSRSettings5"));

		public static int SSRSettings6 = Shader.PropertyToID((string)("_SSRSettings6"));

		public static int SSRSettings7 = Shader.PropertyToID((string)("_SSRSettings7"));

		public static int SSRBlurStrength = Shader.PropertyToID((string)("_SSRBlurStrength"));

		public static int WorldToViewDir = Shader.PropertyToID((string)("_WorldToViewDir"));

		public static int ViewToWorldDir = Shader.PropertyToID((string)("_ViewToWorldDir"));

		public static int CameraViewDir = Shader.PropertyToID((string)("_CameraViewDir"));

		public static int MinimumBlur = Shader.PropertyToID((string)("_MinimumBlur"));

		public static int StencilValue = Shader.PropertyToID((string)("_StencilValue"));

		public static int StencilCompareFunction = Shader.PropertyToID((string)("_StencilCompareFunction"));

		public static int TemporalResponseSpeed = Shader.PropertyToID((string)("_TemporalResponseSpeed"));

		public static int MinimumThickness = Shader.PropertyToID((string)("_MinimumThickness"));

		public static int BoundsMin = Shader.PropertyToID((string)("_SSRBoundsMin"));

		public static int BoundsSize = Shader.PropertyToID((string)("_SSRBoundsSize"));

		public static int DarkReflectionsIntensity = Shader.PropertyToID((string)("_DarkReflectionsIntensity"));

		public static int DebugDepthVisRange = Shader.PropertyToID((string)("_DebugDepthVisRange"));

		public static int DebugDepthMipLevel = Shader.PropertyToID((string)("_DebugDepthMipLevel"));

		public static int HiZSrcMip = Shader.PropertyToID((string)("_HiZSrcMip"));

		public static int HiZMaxLevel = Shader.PropertyToID((string)("_HiZMaxLevel"));

		public static int HiZMaxIter = Shader.PropertyToID((string)("_HiZMaxIter"));

		public static int ColorTex = Shader.PropertyToID((string)("_ColorTex"));

		public static int RayCast = Shader.PropertyToID((string)("_RayCastRT"));

		public static int BlurRT = Shader.PropertyToID((string)("_BlurRT"));

		public static int ReflectionsTex = Shader.PropertyToID((string)("_ReflectionsRT"));

		public static int NaNBuffer = Shader.PropertyToID((string)("_NaNBuffer"));

		public static int PrevResolveNameId = Shader.PropertyToID((string)("_PrevResolve"));

		public static int TempAcum = Shader.PropertyToID((string)("_TempAcum"));

		public static int DownscaledDepthRT = Shader.PropertyToID((string)("_DownscaledShinyDepthRT"));

		public const string DownscaledBackDepthTextureName = "_DownscaledShinyBackDepthRT";

		public static int DownscaledBackDepthRT = Shader.PropertyToID((string)("_DownscaledShinyBackDepthRT"));

		public static int HiZSourceRT = Shader.PropertyToID((string)("_HiZSourceRT"));

		public const string SKW_JITTER = "SSR_JITTER";

		public const string SKW_NORMALMAP = "SSR_NORMALMAP";

		public const string SKW_SCREEN_SPACE_NORMALS = "SSR_SCREEN_SPACE_NORMALS";

		public const string SKW_DENOISE = "SSR_DENOISE";

		public const string SKW_SMOOTHNESSMAP = "SSR_SMOOTHNESSMAP";

		public const string SKW_REFINE_THICKNESS = "SSR_THICKNESS_FINE";

		public const string SKW_METALLIC_WORKFLOW = "SSR_METALLIC_WORKFLOW";

		public const string SKW_BACK_FACES = "SSR_BACK_FACES";

		public const string SKW_CUSTOM_SMOOTHNESS_METALLIC_PASS = "SSR_CUSTOM_SMOOTHNESS_METALLIC_PASS";

		public const string SKW_SKYBOX = "SSR_SKYBOX";

		public const string SKW_LIMIT_BOUNDS = "SSR_LIMIT_BOUNDS";

		public const string SKW_DARK_REFLECTIONS = "SSR_DARK_REFLECTIONS";

		public const string SKW_METALLIC_BOOST = "SSR_METALLIC_BOOST";

		public const string SKW_DEBUG_STEPS = "SSR_DEBUG_STEPS";

		public const string SKW_HIZ = "SSR_HIZ";

		public const string SKW_NONLINEAR_ACCEL = "SSR_NONLINEAR_ACCEL";
	}
}
