namespace VGame.Battle.Model
{
	public interface IBattleLogicTickTimerService
	{
		void BeginBattle();

		void Advance();
	}
}
