namespace behaviac;

public class CAgentMethodVoidBase : IMethod, IInstanceMember
{
	protected string _instance = "Self";

	public CAgentMethodVoidBase()
	{
	}

	public CAgentMethodVoidBase(CAgentMethodVoidBase rhs)
	{
		_instance = rhs._instance;
	}

	public virtual IMethod Clone()
	{
		return null;
	}

	public virtual void Load(string instance, string[] paramStrs)
	{
		_instance = instance;
	}

	public int GetCount(Agent self)
	{
		return 0;
	}

	public void SetValue(Agent self, IInstanceMember right, int index)
	{
	}

	public virtual void Run(Agent self)
	{
	}

	public IValue GetIValue(Agent self)
	{
		return null;
	}

	public object GetValueObject(Agent self)
	{
		return null;
	}

	public IValue GetIValue(Agent self, IInstanceMember firstParam)
	{
		return GetIValue(self);
	}

	public void SetValue(Agent self, IValue value)
	{
	}

	public void SetValue(Agent self, object value)
	{
	}

	public void SetValueAs(Agent self, IInstanceMember right)
	{
	}

	public void SetValue(Agent self, IInstanceMember right)
	{
	}

	public bool Compare(Agent self, IInstanceMember right, EOperatorType comparisonType)
	{
		return false;
	}

	public void Compute(Agent self, IInstanceMember right1, IInstanceMember right2, EOperatorType computeType)
	{
	}

	public virtual void SetTaskParams(Agent self, BehaviorTreeTask treeTask)
	{
	}
}
