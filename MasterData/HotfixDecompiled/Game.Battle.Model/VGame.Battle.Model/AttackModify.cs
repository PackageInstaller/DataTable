namespace VGame.Battle.Model
{
	public class AttackModify
	{
		public ModifierHandle handler;

		public List<atkFliter> atkFliter = new List<atkFliter>();

		public int vaildTime = -1;

		public FP value = (FP)(0);

		public bool bUsed;
	}
}
