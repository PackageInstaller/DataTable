public abstract class BattleBaseState
{
	public StateRunType RunType { get; protected set; }

	public virtual void Init()
	{
	}

	public abstract void Begin(BattleStateEventParam param);

	public abstract void End();

	public virtual void OnStateEvent(BattleStateEventType eventType, BattleStateEventParam param)
	{
	}
}
