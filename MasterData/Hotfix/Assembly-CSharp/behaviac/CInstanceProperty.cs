namespace behaviac;

public class CInstanceProperty<T> : CInstanceMember<T>
{
	private CProperty<T> _property;

	public CInstanceProperty(string instance, IInstanceMember indexMember, CProperty<T> prop)
		: base(instance, indexMember)
	{
		_property = prop;
	}

	public override T GetValue(Agent self)
	{
		Agent parentAgent = Utils.GetParentAgent(self, _instance);
		if (_indexMember != null)
		{
			int value = ((CInstanceMember<int>)_indexMember).GetValue(self);
			return _property.GetValue(parentAgent, value);
		}
		return _property.GetValue(parentAgent);
	}

	public override void SetValue(Agent self, T value)
	{
		Agent parentAgent = Utils.GetParentAgent(self, _instance);
		if (_indexMember != null)
		{
			int value2 = ((CInstanceMember<int>)_indexMember).GetValue(self);
			_property.SetValue(parentAgent, value, value2);
		}
		else
		{
			_property.SetValue(parentAgent, value);
		}
	}
}
