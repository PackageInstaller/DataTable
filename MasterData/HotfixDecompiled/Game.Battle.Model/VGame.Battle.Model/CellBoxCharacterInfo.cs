namespace VGame.Battle.Model
{
	public class CellBoxCharacterInfo
	{
		[fsSerializeAs("ip_id")]
		public int ip_id;

		[fsSerializeAs("vtype_id_list")]
		public List<int> vtype_id_list = new List<int>();
	}
}
