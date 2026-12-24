namespace Game.Base.UniScript.CanvasCore
{
	public class StoryServersCmdData
	{
		public int nodeID;

		public int exclusionGroup;

		public int cmd;

		public readonly List<object> args = new List<object>();

		public StoryServersCmdData()
		{
		}

		public StoryServersCmdData(int nodeID, int exclusionGroup, int cmd)
		{
			this.nodeID = nodeID;
			this.exclusionGroup = exclusionGroup;
			this.cmd = cmd;
		}
	}
}
