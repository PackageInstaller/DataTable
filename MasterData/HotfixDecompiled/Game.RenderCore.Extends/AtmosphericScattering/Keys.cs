namespace AtmosphericScattering
{
	public static class Keys
	{
		public static readonly int kRWintergalCPDensityLUT = Shader.PropertyToID((string)("_RWintegralCPDensityLUT"));

		public static readonly int kIntergalCPDensityLUT = Shader.PropertyToID((string)("_IntegralCPDensityLUT"));

		public static readonly int kRWhemiSphereRandomNormlizedVecLUT = Shader.PropertyToID((string)("_RWhemiSphereRandomNormlizedVecLUT"));

		public static readonly int kRWambientLUT = Shader.PropertyToID((string)("_RWambientLUT"));

		public static readonly int kRWinScatteringLUT = Shader.PropertyToID((string)("_RWinScatteringLUT"));

		public static readonly int kInScatteringLUT = Shader.PropertyToID((string)("_InScatteringLUT"));

		public static readonly int kRWsunOnSurfaceLUT = Shader.PropertyToID((string)("_RWsunOnSurfaceLUT"));

		public static readonly int kDensityScaleHeight = Shader.PropertyToID((string)("_DensityScaleHeight"));

		public static readonly int kPlanetRadius = Shader.PropertyToID((string)("_PlanetRadius"));

		public static readonly int kAtmosphereHeight = Shader.PropertyToID((string)("_AtmosphereHeight"));

		public static readonly int kSurfaceHeight = Shader.PropertyToID((string)("_SurfaceHeight"));

		public static readonly int kDistanceScale = Shader.PropertyToID((string)("_DistanceScale"));

		public static readonly int kScatteringR = Shader.PropertyToID((string)("_ScatteringR"));

		public static readonly int kScatteringM = Shader.PropertyToID((string)("_ScatteringM"));

		public static readonly int kExtinctionR = Shader.PropertyToID((string)("_ExtinctionR"));

		public static readonly int kExtinctionM = Shader.PropertyToID((string)("_ExtinctionM"));

		public static readonly int kIncomingLight = Shader.PropertyToID((string)("_LightFromOuterSpace"));

		public static readonly int kSunIntensity = Shader.PropertyToID((string)("_SunIntensity"));

		public static readonly int kSunMieG = Shader.PropertyToID((string)("_SunMieG"));

		public static readonly int kMieG = Shader.PropertyToID((string)("_MieG"));

		public const string kDebugExtinction = "_AP_DEBUG_EXTINCTION";

		public const string kDebugInscattering = "_AP_DEBUG_INSCATTERING";
	}
}
