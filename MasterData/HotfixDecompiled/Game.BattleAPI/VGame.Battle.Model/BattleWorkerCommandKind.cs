namespace VGame.Battle.Model
{
	public enum BattleWorkerCommandKind
	{
		None = 0,
		RunFrame = 1,
		Complete = 2,
		Stop = 3,
		EnqueueInput = 4,
		TriggerAI = 6,
		CloseAI = 7,
		PreBattleTick = 8,
		StartBattle = 9
	}
}
