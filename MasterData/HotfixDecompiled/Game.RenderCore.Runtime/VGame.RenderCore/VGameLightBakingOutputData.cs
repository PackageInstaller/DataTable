namespace VGame.RenderCore
{
	[Serializable]
	public struct VGameLightBakingOutputData(LightBakingOutput bakingOutput)
	{
		[SerializeField]
		private int _probeOcclusionLightIndex = bakingOutput.probeOcclusionLightIndex;

		[SerializeField]
		private int _occlusionMaskChannel = bakingOutput.occlusionMaskChannel;

		[SerializeField]
		private LightmapBakeType _lightmapBakeType = bakingOutput.lightmapBakeType;

		[SerializeField]
		private MixedLightingMode _mixedLightingMode = bakingOutput.mixedLightingMode;

		[SerializeField]
		private bool _isBaked = bakingOutput.isBaked;

		public LightBakingOutput ToLightBakingOutput()
		{
			return new LightBakingOutput
			{
				probeOcclusionLightIndex = _probeOcclusionLightIndex,
				occlusionMaskChannel = _occlusionMaskChannel,
				lightmapBakeType = _lightmapBakeType,
				mixedLightingMode = _mixedLightingMode,
				isBaked = _isBaked
			};
		}
	}
}
