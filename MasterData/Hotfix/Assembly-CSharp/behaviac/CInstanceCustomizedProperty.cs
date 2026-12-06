namespace behaviac;

public class CInstanceCustomizedProperty<T> : CInstanceMember<T>
{
	private uint _id;

	public CInstanceCustomizedProperty(string instance, IInstanceMember indexMember, uint id)
		: base(instance, indexMember)
	{
		_id = id;
	}

	public override T GetValue(Agent self)
	{
		if (self != null)
		{
			Agent parentAgent = Utils.GetParentAgent(self, _instance);
			if (_indexMember != null)
			{
				int value = ((CInstanceMember<int>)_indexMember).GetValue(self);
				return parentAgent.GetVariable<T>(_id, value);
			}
			return parentAgent.GetVariable<T>(_id);
		}
		return default;
	}

	public override void SetValue(Agent self, T value)
	{
		Agent parentAgent = Utils.GetParentAgent(self, _instance);
		if (_indexMember != null)
		{
			int value2 = ((CInstanceMember<int>)_indexMember).GetValue(self);
			parentAgent.SetVariable("", _id, value, value2);
		}
		else
		{
			parentAgent.SetVariable("", _id, value);
		}
	}
}
