namespace VGame.Battle.Model
{
	public class CellBoxBoardInfo
	{
		[fsSerializeAs("board_id")]
		public int board_id;

		[fsSerializeAs("instance_id")]
		public int instance_id;

		[fsSerializeAs("chess_list")]
		public List<CellBoxBoardChessInfo> chess_list = new List<CellBoxBoardChessInfo>();

		[fsSerializeAs("character_list")]
		public List<CellBoxBoardCharacterInfo> character_list = new List<CellBoxBoardCharacterInfo>();

		[fsSerializeAs("unlock_cell_list")]
		public List<Vector2_Int> unlock_cell_list = new List<Vector2_Int>();

		[fsSerializeAs("feature_list")]
		public List<int> feature_list = new List<int>();

		[fsSerializeAs("tactic_list")]
		public List<int> tactic_list = new List<int>();
	}
}
