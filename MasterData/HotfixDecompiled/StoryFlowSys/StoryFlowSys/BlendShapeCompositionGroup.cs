namespace StoryFlowSys
{
	[Serializable]
	public class BlendShapeCompositionGroup
	{
		public string targetName;

		public List<BlendShapeCompositionEntry> entries = new List<BlendShapeCompositionEntry>();
	}
}
