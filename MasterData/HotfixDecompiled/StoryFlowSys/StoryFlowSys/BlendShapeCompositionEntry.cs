namespace StoryFlowSys
{
	[Serializable]
	public struct BlendShapeCompositionEntry
	{
		public string blendShape;

		[Range(0f, 2f)]
		public float ratio;
	}
}
