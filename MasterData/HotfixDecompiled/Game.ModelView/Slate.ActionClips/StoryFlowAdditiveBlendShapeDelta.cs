namespace Slate.ActionClips
{
	[Serializable]
	public class StoryFlowAdditiveBlendShapeDelta
	{
		public string rendererPath;

		public string shapeName;

		public float weightDelta;

		public StoryFlowAdditiveBlendShapeDelta()
		{
		}

		public StoryFlowAdditiveBlendShapeDelta(string rendererPath, string shapeName, float weightDelta)
		{
			this.rendererPath = rendererPath;
			this.shapeName = shapeName;
			this.weightDelta = weightDelta;
		}
	}
}
