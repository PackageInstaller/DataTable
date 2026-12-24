namespace VGame.YIUI.DungeonPrep
{
	public sealed class RecordSlotRule
	{
		public bool Locked;

		public string EmptyText;

		public HashSet<int> AllowedScriptIds;

		public int SelectCount = 1;

		public int MaxSelectCount = 1;
	}
}
