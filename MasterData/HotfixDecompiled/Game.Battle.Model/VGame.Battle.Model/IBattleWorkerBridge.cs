namespace VGame.Battle.Model
{
	public interface IBattleWorkerBridge
	{
		void AttachWorld(BattleExecutionContext context, Scene battleScene);

		bool DrainPresentation(BattleExecutionContext context, int maxCommands);

		void ReleaseContext(BattleExecutionContext context);

		bool RunExclusiveLogic(BattleExecutionContext context, string operation, System.Action action, bool readOnly = false);

		bool PostInput(BattleExecutionContext context, in BattleDirectInput input);

		bool PostExternalLogic(BattleExecutionContext context, in BattleExternalLogic request);

		bool PostDebugAction(BattleExecutionContext context, System.Action action, bool commitOnExit);

		bool TicksOnWorkerThread(BattleExecutionContext context);

		bool InCatchUpWindow(BattleExecutionContext context);
	}
}
