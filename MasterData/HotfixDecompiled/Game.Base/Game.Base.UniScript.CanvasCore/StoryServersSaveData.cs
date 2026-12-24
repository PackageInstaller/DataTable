namespace Game.Base.UniScript.CanvasCore
{
	public class StoryServersSaveData : IComparable<StoryServersSaveData>
	{
		public int storyID;

		public List<StoryServersCmdData> nodes;

		public StoryServersSaveData(int storyID)
		{
			this.storyID = storyID;
		}

		public int CompareTo(StoryServersSaveData other)
		{
			return ((other == null) ? 0 : 1) switch
			{
				1 => storyID.CompareTo(other.storyID), 
				_ => 1, 
			};
		}
	}
}
