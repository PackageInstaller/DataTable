using System;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

[Serializable]
public class VariableElement
{
	[SerializeField]
	protected string _name;

	[SerializeField]
	protected UnityEngine.Object _objectValue;

	[SerializeField]
	protected string _dataValue;

	public virtual string name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	public object GetValue(VariableType variableType)
	{
		return variableType switch
		{
			VariableType.Boolean => (object)DataConverter.ToBoolean(_dataValue), 
			VariableType.Float => DataConverter.ToSingle(_dataValue), 
			VariableType.Integer => DataConverter.ToInt32(_dataValue), 
			VariableType.String => DataConverter.ToString(_dataValue), 
			VariableType.Color => DataConverter.ToColor(_dataValue), 
			VariableType.Vector2 => DataConverter.ToVector2(_dataValue), 
			VariableType.Vector3 => DataConverter.ToVector3(_dataValue), 
			VariableType.Vector4 => DataConverter.ToVector4(_dataValue), 
			VariableType.Object => _objectValue, 
			VariableType.GameObject => _objectValue, 
			VariableType.Component => _objectValue, 
			VariableType.Array => throw new NotSupportedException(), 
			_ => throw new NotSupportedException(), 
		};
	}
}
