namespace VGame.Battle.Model
{
	public interface IBattleSessionHost
	{
		void OnInitPreBattleCompleted(Scene battleScene);

		void RequestControlStart(Scene battleScene);

		bool TryQueueTriggerAI(Scene battleScene, bool onlyInBattle, out ETTask task);

		bool HasPendingTriggerAI(Scene battleScene);

		ETTask WaitTriggerAIIdle(Scene battleScene);

		void ResetForNewBattle(Scene battleScene);

		bool TryGetSimulate(Scene battleScene, out bool simulating, out bool finished);

		bool TryStopBeforeSceneDispose(Scene battleScene);
	}
}
