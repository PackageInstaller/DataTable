namespace UnityEngine.Rendering.Universal
{
	public struct LightData
	{
		public int mainLightIndex;

		public int additionalLightsCount;

		public int additionalLightsScatteringCount;

		public int maxPerObjectAdditionalLightsCount;

		public NativeArray<VisibleLight> visibleLights;

		public bool shadeAdditionalLightsPerVertex;

		public bool supportsMixedLighting;

		public bool reflectionProbeBoxProjection;

		public bool reflectionProbeBlending;

		public bool supportsLightLayers;

		public bool supportsAdditionalLights;
	}
}
