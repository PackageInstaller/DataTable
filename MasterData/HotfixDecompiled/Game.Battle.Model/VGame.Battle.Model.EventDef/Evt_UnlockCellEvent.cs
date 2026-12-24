namespace VGame.Battle.Model.EventDef
{
	public struct Evt_UnlockCellEvent
	{
		public int instanceID;

		public Vector2_Int pos;

		public ESaveDataSource dataSource;

		public EventResult<bool> result;
	}
}
