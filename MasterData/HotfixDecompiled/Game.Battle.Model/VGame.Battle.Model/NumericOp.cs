namespace VGame.Battle.Model
{
	public struct NumericOp(FP value, int id, object o)
	{
		public FP Value = value;

		public int Id = id;

		public object owner = o;
	}
}
