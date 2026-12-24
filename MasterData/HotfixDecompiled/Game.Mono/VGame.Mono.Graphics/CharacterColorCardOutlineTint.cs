namespace VGame.Mono.Graphics
{
	[Serializable]
	public struct CharacterColorCardOutlineTint
	{
		public bool isOverride;

		[ColorUsage(true, true)]
		public Color color;

		public GlobalOutlineTintMode mode;

		[Range(0f, 1f)]
		public float progress;
	}
}
