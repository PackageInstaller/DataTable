namespace Game.Base.UniScript.CanvasCore.Design
{
	[AttributeUsage(AttributeTargets.Class)]
	public class StoryTypeAttribute : Attribute
	{
		public readonly List<int> storyType = new List<int>();

		public StoryTypeAttribute(int storyType)
		{
			this.storyType.Add(storyType);
		}

		public StoryTypeAttribute(int storyType, int storyType2)
		{
			this.storyType.Add(storyType);
			this.storyType.Add(storyType2);
		}
	}
}
