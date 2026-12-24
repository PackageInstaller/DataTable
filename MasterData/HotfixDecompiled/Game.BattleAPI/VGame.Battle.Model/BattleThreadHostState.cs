namespace VGame.Battle.Model
{
	public enum BattleThreadHostState
	{
		Created,
		Starting,
		Running,
		StopRequested,
		Stopped,
		Faulted,
		Disposed
	}
}
