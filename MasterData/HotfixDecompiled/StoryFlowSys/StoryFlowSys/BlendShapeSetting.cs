namespace StoryFlowSys
{
	public struct BlendShapeSetting(float minVolume = -2.5f, float maxVolume = -1f, float smoothness = 0.1f, List<PhonemeBlendShapeInfo> phonemeBlendShapeTable = null)
	{
		public float MinVolume = minVolume;

		public float MaxVolume = maxVolume;

		public float Smoothness = smoothness;

		public List<PhonemeBlendShapeInfo> PhonemeBlendShapeTable = phonemeBlendShapeTable;
	}
}
