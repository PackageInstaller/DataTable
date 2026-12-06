public abstract class AIBaseState
{
	protected BaseAI _ai;

	protected BaseUnitCtrl _unit;

	protected AIState _currentState = AIState.None;

	public StateRunType RunType { get; protected set; }

	public virtual void InitState(BaseAI rootState, BaseUnitCtrl unit, AIState state)
	{
		_ai = rootState;
		_unit = unit;
		_currentState = state;
	}

	public virtual void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
	}

	public virtual AIState GetState()
	{
		return _currentState;
	}

	public abstract void Begin(AIStateParam param);

	public abstract void End();
}
