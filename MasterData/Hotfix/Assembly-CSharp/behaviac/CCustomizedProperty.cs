namespace behaviac;

public class CCustomizedProperty<T> : CProperty<T>, ICustomizedProperty, IProperty
{
	private uint _id;

	private T _defaultValue;

	public CCustomizedProperty(uint id, string name, string valueStr)
		: base(name)
	{
		_id = id;
		ValueConverter<T>.Convert(valueStr, out _defaultValue);
	}

	public override T GetValue(Agent self)
	{
		if (self != null && self.GetVarValue<T>(_id, out var value))
		{
			return value;
		}
		return _defaultValue;
	}

	public override void SetValue(Agent self, T value)
	{
		self.SetVarValue(_id, value);
	}

	public IInstantiatedVariable Instantiate()
	{
		T o = default;
		Utils.Clone(ref o, _defaultValue);
		return new CVariable<T>(Name, o);
	}
}
