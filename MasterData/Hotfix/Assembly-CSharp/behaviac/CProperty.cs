namespace behaviac;

public class CProperty<T> : IProperty
{
	private string _name;

	public string Name => _name;

	public CProperty(string name)
	{
		_name = name;
	}

	public IInstanceMember CreateInstance(string instance, IInstanceMember indexMember)
	{
		return new CInstanceProperty<T>(instance, indexMember, this);
	}

	public IValue CreateIValue()
	{
		return new TValue<T>(default(T));
	}

	public object GetValueObject(Agent self)
	{
		return GetValue(self);
	}

	public object GetValueObject(Agent self, int index)
	{
		return GetValue(self, index);
	}

	public void SetValueFromString(Agent self, string valueStr)
	{
		ValueConverter<T>.Convert(valueStr, out var result);
		SetValue(self, result);
	}

	public void SetValue(Agent self, IInstanceMember right)
	{
		T value = ((CInstanceMember<T>)right).GetValue(self);
		SetValue(self, value);
	}

	public virtual void SetValue(Agent self, T value)
	{
	}

	public virtual void SetValue(Agent self, T value, int index)
	{
	}

	public virtual T GetValue(Agent self)
	{
		return default;
	}

	public virtual T GetValue(Agent self, int index)
	{
		return default;
	}
}
