public static class ExponentialHeightFogShaderConstants
{
	public static readonly int InvViewProjectionMatrix = Shader.PropertyToID((string)("_ExponentialFogInvViewProjectionMatrix"));

	public static readonly int FogBasicParams = Shader.PropertyToID((string)("_ExponentialFogBasicParams"));

	public static readonly int FogDistanceParams = Shader.PropertyToID((string)("_ExponentialFogDistanceParams"));

	public static readonly int FogLayerParams0 = Shader.PropertyToID((string)("_ExponentialFogLayerParams0"));

	public static readonly int FogLayerParams1 = Shader.PropertyToID((string)("_ExponentialFogLayerParams1"));

	public static readonly int FogLayerParams2 = Shader.PropertyToID((string)("_ExponentialFogLayerParams2"));

	public static readonly int FogLayerParams3 = Shader.PropertyToID((string)("_ExponentialFogLayerParams3"));

	public static readonly int FogInscatteringColor = Shader.PropertyToID((string)("_ExponentialFogInscatteringColor"));

	public static readonly int SecondFogInscatteringColor = Shader.PropertyToID((string)("_ExponentialFogSecondInscatteringColor"));

	public static readonly int SkyAtmosphereAmbientContributionColorScale = Shader.PropertyToID((string)("_ExponentialFogSkyAtmosphereAmbientContributionColorScale"));

	public static readonly int DirectionalInscatteringColor = Shader.PropertyToID((string)("_ExponentialFogDirectionalInscatteringColor"));

	public static readonly int DirectionalInscatteringLightDirection = Shader.PropertyToID((string)("_ExponentialFogDirectionalInscatteringLightDirection"));
}
