namespace StoryFlowSequencer
{
	[Serializable]
	public struct StoryFlowProceduralEyesHalfCloseBsEntry
	{
		public string bsName;

		[Range(0f, 100f)]
		public float targetWeight;
	}
}
