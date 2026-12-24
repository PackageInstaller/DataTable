namespace VGame.Battle.Model.EventDef
{
	public struct Evt_CleanCellEvent
	{
		public int instanceID;

		public ESaveDataSource dataSource;

		public EventResult<bool> result;
	}
}
