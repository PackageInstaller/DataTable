namespace StoryFlowSequencer
{
	[Serializable]
	public class StoryFlowBlendShapeCompositionGroup
	{
		public string targetName;

		public List<StoryFlowBlendShapeCompositionEntry> entries = new List<StoryFlowBlendShapeCompositionEntry>();
	}
}
