using System.Collections;

namespace behaviac;

public class CVariable<T> : IInstantiatedVariable
{
	private T _value;

	private string _name;

	public string Name => _name;

	public CVariable(string name, T value)
	{
		Utils.Clone(ref _value, value);
		_name = name;
	}

	public CVariable(string name, string valueStr)
	{
		ValueConverter<T>.Convert(valueStr, out _value);
		_name = name;
	}

	public T GetValue(Agent self)
	{
		return _value;
	}

	public object GetValueObject(Agent self)
	{
		return _value;
	}

	public object GetValueObject(Agent self, int index)
	{
		if (!(_value is IList list))
		{
			return _value;
		}
		return list.get_Item(index);
	}

	public void SetValueFromString(Agent self, string valueStr)
	{
		ValueConverter<T>.Convert(valueStr, out _value);
	}

	public void SetValue(Agent self, T value)
	{
		_value = value;
	}

	public void SetValue(Agent self, object value)
	{
		SetValue(self, (T)value);
	}

	public void SetValue(Agent self, object value, int index)
	{
	}

	public void Log(Agent self)
	{
	}

	public void CopyTo(Agent pAgent)
	{
	}

	public void Save(ISerializableNode node)
	{
		CSerializationID chidlId = new CSerializationID("var");
		ISerializableNode serializableNode = node.newChild(chidlId);
		CSerializationID attrId = new CSerializationID("name");
		serializableNode.setAttr(attrId, _name);
		CSerializationID attrId2 = new CSerializationID("value");
		serializableNode.setAttr(attrId2, _value);
	}

	public IInstantiatedVariable clone()
	{
		return new CVariable<T>(_name, _value);
	}
}
