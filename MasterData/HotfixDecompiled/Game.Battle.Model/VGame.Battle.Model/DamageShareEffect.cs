namespace VGame.Battle.Model
{
	public class DamageShareEffect
	{
		public int Id;

		public object Source;

		public EDamageShareMode Mode;

		public int Priority;

		public FP SelfWeight;

		public FP Slot2Weight;

		public FP Slot3Weight;

		public FP SelfMulti = FP.One;
	}
}
