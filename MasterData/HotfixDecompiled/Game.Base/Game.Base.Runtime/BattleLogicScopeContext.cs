namespace Game.Base.Runtime
{
	public abstract class BattleLogicScopeContext
	{
		[ThreadStatic]
		protected static BattleLogicScopeContext activeContext;

		internal static BattleLogicScopeContext Active => activeContext;

		public static bool IsExecuting => activeContext != null;

		public abstract bool IsOnRunningLogicThread { get; }
	}
}
