namespace VGame.Battle.Model
{
	[ComponentOf(typeof(Scene))]
	public sealed class BattleWorkerServiceComponent : Entity, IAwake, IDestroy
	{
		internal IBattleThreadHost host;

		public IBattleThreadHost Host => host;
	}
}
