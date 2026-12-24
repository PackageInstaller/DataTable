namespace VGame.Battle.Model
{
	public enum BattleWorkerResultKind
	{
		None,
		Started,
		FrameCompleted,
		Completed,
		Faulted,
		Stopped,
		SessionAttached,
		DetachAck,
		BattleStarted
	}
}
