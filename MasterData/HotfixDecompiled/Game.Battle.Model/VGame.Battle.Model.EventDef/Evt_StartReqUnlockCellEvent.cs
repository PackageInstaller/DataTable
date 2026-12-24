namespace VGame.Battle.Model.EventDef
{
	public struct Evt_StartReqUnlockCellEvent
	{
		public int boardID;

		public int idx;

		public ESaveDataSource dataSource;

		public EventResult<int> result;
	}
}
