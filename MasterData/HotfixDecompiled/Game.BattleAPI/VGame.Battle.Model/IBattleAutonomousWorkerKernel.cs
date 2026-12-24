namespace VGame.Battle.Model
{
	public interface IBattleAutonomousWorkerKernel
	{
		BattleWorkerStep ExecuteScheduledTick(long externalTimeScaleRaw, bool externalPaused);
	}
}
