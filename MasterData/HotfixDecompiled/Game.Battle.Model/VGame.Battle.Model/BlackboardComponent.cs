namespace VGame.Battle.Model
{
	[ComponentOf(typeof(Unit))]
	public class BlackboardComponent : Entity, IAwake, IDestroy, IReset, IBattleLogicComponent
	{
		public Dictionary<string, FP> FPValues = new Dictionary<string, FP>();

		public Dictionary<string, TSVector> VectorValues = new Dictionary<string, TSVector>();

		public Dictionary<string, object> ObjectValues = new Dictionary<string, object>();

		public Dictionary<string, List<FP>> ListFPValues = new Dictionary<string, List<FP>>();
	}
}
