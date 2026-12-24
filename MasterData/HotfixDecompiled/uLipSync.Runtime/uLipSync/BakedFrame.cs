namespace uLipSync
{
	[Serializable]
	public struct BakedFrame
	{
		public float volume;

		public List<BakedPhonemeRatio> phonemes;

		public static BakedFrame zero => new BakedFrame
		{
			volume = 0f,
			phonemes = new List<BakedPhonemeRatio>()
		};
	}
}
