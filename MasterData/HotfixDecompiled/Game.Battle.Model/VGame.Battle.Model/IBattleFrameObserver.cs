namespace VGame.Battle.Model
{
	public interface IBattleFrameObserver
	{
		void OnStepped(BattlePlayerComponent player);
	}
}
