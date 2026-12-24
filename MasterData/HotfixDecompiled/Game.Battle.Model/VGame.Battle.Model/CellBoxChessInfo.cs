namespace VGame.Battle.Model
{
	public class CellBoxChessInfo
	{
		[fsSerializeAs("chess_id")]
		public int chess_id;

		[fsSerializeAs("level")]
		public int level;

		[fsSerializeAs("instanceID")]
		public int instanceID;
	}
}
