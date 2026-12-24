namespace VGame.Battle.Model
{
	public class CellBoxBoardChessInfo
	{
		[fsSerializeAs("idx")]
		public int idx;

		[fsSerializeAs("pos")]
		public Vector2_Int pos;

		[fsSerializeAs("info")]
		public CellBoxChessInfo info = new CellBoxChessInfo();
	}
}
