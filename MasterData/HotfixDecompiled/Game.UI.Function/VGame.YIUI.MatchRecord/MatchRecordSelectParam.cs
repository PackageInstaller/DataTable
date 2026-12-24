namespace VGame.YIUI.MatchRecord
{
	public class MatchRecordSelectParam
	{
		public MatchRecordPanelMode Mode = (MatchRecordPanelMode)(1);

		public int ScriptID;

		public List<int> ScriptIDs;

		public List<MemoryCardBriefData> SelectedDatas;

		public int SelectCount = 1;

		public int MaxSelectCount = 1;

		public Action<List<MemoryCardBriefData>> OnComplete;

		public HashSet<int> ExcludeCardIDs;

		public List<MemoryCardBriefData> ExternalSelectedDatas;
	}
}
