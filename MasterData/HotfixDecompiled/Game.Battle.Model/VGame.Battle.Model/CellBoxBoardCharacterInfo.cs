namespace VGame.Battle.Model
{
	public class CellBoxBoardCharacterInfo
	{
		[fsSerializeAs("ip_id")]
		public int ip_id;

		[fsSerializeAs("select_vtype_id_list")]
		public List<int> select_vtype_id_list = new List<int>();

		[fsSerializeAs("vtype_list")]
		public List<CellBoxBoardCharacterVtypeInfo> vtype_list = new List<CellBoxBoardCharacterVtypeInfo>();
	}
}
