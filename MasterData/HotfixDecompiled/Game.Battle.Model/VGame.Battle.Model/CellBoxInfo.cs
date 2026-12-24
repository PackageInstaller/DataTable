namespace VGame.Battle.Model
{
	public class CellBoxInfo
	{
		[fsSerializeAs("team_name")]
		public string team_name;

		[fsSerializeAs("select_board_instance_id")]
		public int select_board_instance_id;

		[fsSerializeAs("label_list")]
		public List<string> label_list = new List<string>();

		[fsSerializeAs("board_list")]
		public List<CellBoxBoardInfo> board_list = new List<CellBoxBoardInfo>();

		[fsSerializeAs("chess_list")]
		public List<CellBoxChessInfo> chess_list = new List<CellBoxChessInfo>();

		[fsSerializeAs("character_list")]
		public List<CellBoxCharacterInfo> character_list = new List<CellBoxCharacterInfo>();
	}
}
