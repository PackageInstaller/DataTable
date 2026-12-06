using System.Collections.Generic;

namespace behaviac;

public class CCustomizedArrayItemProperty<T> : CProperty<T>, ICustomizedProperty, IProperty
{
	private uint _parentId;

	public CCustomizedArrayItemProperty(uint parentId, string parentName)
		: base(parentName)
	{
		_parentId = parentId;
	}

	public override T GetValue(Agent self, int index)
	{
		List<T> variable = self.GetVariable<List<T>>(_parentId);
		if (variable != null)
		{
			return variable.get_Item(index);
		}
		return default;
	}

	public override void SetValue(Agent self, T value, int index)
	{
		List<T> variable = self.GetVariable<List<T>>(_parentId);
		if (variable != null)
		{
			variable.set_Item(index, value);
		}
	}

	public IInstantiatedVariable Instantiate()
	{
		return new CArrayItemVariable<T>(_parentId, Name);
	}
}
