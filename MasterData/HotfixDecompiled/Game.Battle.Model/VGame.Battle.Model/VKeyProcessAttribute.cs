namespace VGame.Battle.Model
{
	public class VKeyProcessAttribute : BaseAttribute
	{
		public int vkey;

		public VKeyProcessAttribute(int vkey)
		{
			this.vkey = vkey;
		}
	}
}
