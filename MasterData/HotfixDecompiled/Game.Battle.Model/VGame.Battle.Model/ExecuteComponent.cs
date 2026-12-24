namespace VGame.Battle.Model
{
	public class ExecuteComponent : Entity, IAwake, IDestroy, IReset, IBattleLogicComponent
	{
		public FP HpLineRatio;

		public FP ExecuteDamage;

		public object Source;

		public bool Enabled;
	}
}
