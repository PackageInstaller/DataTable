using System.Collections.Generic;

namespace behaviac;

public class CArrayItemVariable<T> : IInstantiatedVariable
{
	private string _name;

	private uint _parentId;

	public string Name => _name;

	public CArrayItemVariable(uint parentId, string name)
	{
		_parentId = parentId;
		_name = name;
	}

	public T GetValue(Agent self, int index)
	{
		IInstantiatedVariable instantiatedVariable = self.GetInstantiatedVariable(_parentId);
		if (instantiatedVariable != null)
		{
			if (typeof(T).IsValueType)
			{
				CVariable<List<T>> cVariable = (CVariable<List<T>>)instantiatedVariable;
				if (cVariable != null)
				{
					return cVariable.GetValue(self).get_Item(index);
				}
			}
			return (T)instantiatedVariable.GetValueObject(self, index);
		}
		return default;
	}

	public void SetValueFromString(Agent self, string valueStr)
	{
	}

	public void SetValue(Agent self, T value, int index)
	{
		CVariable<List<T>> cVariable = (CVariable<List<T>>)self.GetInstantiatedVariable(_parentId);
		if (cVariable != null)
		{
			cVariable.GetValue(self).set_Item(index, value);
		}
	}

	public object GetValueObject(Agent self)
	{
		return null;
	}

	public object GetValueObject(Agent self, int index)
	{
		return GetValue(self, index);
	}

	public void SetValue(Agent self, object value)
	{
	}

	public void SetValue(Agent self, object value, int index)
	{
		SetValue(self, (T)value, index);
	}

	public void Log(Agent self)
	{
	}

	public void CopyTo(Agent pAgent)
	{
	}

	public void Save(ISerializableNode node)
	{
	}

	public IInstantiatedVariable clone()
	{
		return new CArrayItemVariable<T>(_parentId, _name);
	}
}
