namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct MagicClothSettingData(bool enable = true, int simulationFrequency = 90, int maxSimulationCountPerFrame = 3)
	{
		public bool enable = enable;

		[Range(30f, 150f)]
		public int simulationFrequency = simulationFrequency;

		[Range(1f, 5f)]
		public int maxSimulationCountPerFrame = maxSimulationCountPerFrame;
	}
}
