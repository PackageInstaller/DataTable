namespace VGame.Battle.Model
{
	public interface IBattleInlineWorkerKernel
	{
		void EnterInlineTurn();

		void LeaveInlineTurn();
	}
}
