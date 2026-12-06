namespace behaviac;

public class CAgentMethodBase<T> : CInstanceMember<T>, IMethod, IInstanceMember
{
	protected TValue<T> _returnValue;

	protected CAgentMethodBase()
	{
		_returnValue = new TValue<T>(default(T));
	}

	protected CAgentMethodBase(CAgentMethodBase<T> rhs)
	{
		_returnValue = rhs._returnValue.Clone();
	}

	public virtual IMethod Clone()
	{
		return null;
	}

	public virtual void Load(string instance, string[] paramStrs)
	{
	}

	public override void Run(Agent self)
	{
	}

	public override T GetValue(Agent self)
	{
		if ((object)self != null)
		{
			Run(self);
		}
		return _returnValue.value;
	}

	public virtual IValue GetIValue(Agent self)
	{
		if ((object)self != null)
		{
			Run(self);
		}
		return _returnValue;
	}

	public virtual IValue GetIValue(Agent self, IInstanceMember firstParam)
	{
		Agent parentAgent = Utils.GetParentAgent(self, _instance);
		firstParam.Run(parentAgent);
		return GetIValue(self);
	}

	public virtual void SetTaskParams(Agent self, BehaviorTreeTask treeTask)
	{
	}
}
