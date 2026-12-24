namespace VGame.YIUI.PVPBattleRecord
{
	public class YIUI_PVPBattleRecordComponent : Entity, IAwake, IDestroy
	{
		public const int HistoryPageSize = 18;

		public List<RecordCellData> RecordList = new List<RecordCellData>();

		public bool Loading;

		public bool NoMore;
	}
}
