using System;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

[Serializable]
public class VariableArray
{
	[SerializeField]
	protected VariableType _arrayType;

	[SerializeField]
	protected VariableComponentType _componentType;

	[SerializeField]
	protected VariableElement[] _arrayValue = new VariableElement[0];

	public VariableType arrayType => _arrayType;

	public VariableComponentType componentType => _componentType;

	public VariableElement[] ArrayValue => _arrayValue;

	public virtual int ArrayValueCount => ArrayValue.Length;

	public virtual T GetValue<T>(int index)
	{
		return (T)GetValue(index);
	}

	public virtual object GetValue(int index)
	{
		if (index < 0 || index >= _arrayValue.Length)
		{
			return null;
		}
		return _arrayValue[index].GetValue(arrayType);
	}
}
