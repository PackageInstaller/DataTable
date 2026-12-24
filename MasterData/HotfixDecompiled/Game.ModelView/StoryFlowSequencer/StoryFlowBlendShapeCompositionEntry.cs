namespace StoryFlowSequencer
{
	[Serializable]
	public struct StoryFlowBlendShapeCompositionEntry
	{
		public string blendShape;

		[Range(0f, 2f)]
		public float ratio;
	}
}
