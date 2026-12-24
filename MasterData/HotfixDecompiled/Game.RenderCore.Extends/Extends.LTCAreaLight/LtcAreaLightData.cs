namespace Extends.LTCAreaLight
{
	public static class LtcAreaLightData
	{
		public const int MaxLights = 8;

		public const int MaxTextureSlots = 4;

		public static readonly int Lut1Id = Shader.PropertyToID((string)("_LtcLut1"));

		public static readonly int Lut2Id = Shader.PropertyToID((string)("_LtcLut2"));

		public static readonly int FilteredDiffuseArrayId = Shader.PropertyToID((string)("_LtcFilteredDiffuseTextureArray"));

		public static readonly int FilteredSpecularArrayId = Shader.PropertyToID((string)("_LtcFilteredSpecularTextureArray"));

		public static readonly int FilterLevelCountId = Shader.PropertyToID((string)("_LtcFilterLevelCount"));

		public static readonly LtcAreaLightGpuBuffer Scene = new LtcAreaLightGpuBuffer("_LtcAreaLightCount", "_VGameLtcAreaLightPosSize", "_VGameLtcAreaLightRightWidth", "_VGameLtcAreaLightUpHeight", "_VGameLtcAreaLightNormal", "_VGameLtcAreaLightColorIntensity", "_VGameLtcAreaLightParams", "_VGameLtcAreaLightRangeParams");

		public static readonly LtcAreaLightGpuBuffer Character = new LtcAreaLightGpuBuffer("_LtcCharAreaLightCount", "_VGameLtcCharAreaLightPosSize", "_VGameLtcCharAreaLightRightWidth", "_VGameLtcCharAreaLightUpHeight", "_VGameLtcCharAreaLightNormal", "_VGameLtcCharAreaLightColorIntensity", "_VGameLtcCharAreaLightParams", "_VGameLtcCharAreaLightRangeParams");

		public static void Clear()
		{
			((LtcAreaLightGpuBuffer)(Scene)).Clear();
			((LtcAreaLightGpuBuffer)(Character)).Clear();
		}
	}
}
