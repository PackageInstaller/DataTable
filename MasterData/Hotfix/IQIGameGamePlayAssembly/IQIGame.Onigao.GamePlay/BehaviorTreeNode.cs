using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public abstract class BehaviorTreeNode : IReusableClass
{
	protected BehaviorTreeBlackboard blackboard;

	public string nodeName { get; set; }

	public uint MaxStore { get; }

	public virtual void Init(BehaviorTreeBlackboard blackboard)
	{
		this.blackboard = blackboard;
	}

	public abstract NodeState Execute();

	public virtual void OnEnter()
	{
	}

	public virtual void OnExit()
	{
	}

	public virtual void OnUpdate(float deltaTime)
	{
	}

	protected T GetBlackboardValue<T>(string key, T defaultValue = default(T))
	{
		return blackboard.GetValue(key, defaultValue);
	}

	protected void SetBlackboardValue<T>(string key, T value)
	{
		blackboard.SetValue(key, value);
	}

	public virtual void OnReset()
	{
		blackboard = null;
		nodeName = string.Empty;
	}
}
