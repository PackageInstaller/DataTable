namespace VGame.YIUI
{
	public sealed class DisplayStoryPlan
	{
		public int LogicID;

		public DisplayContext Context;

		public Dictionary<string, object> Blackboard;

		public List<int> PreloadCharacterIds = new List<int>();
	}
}
