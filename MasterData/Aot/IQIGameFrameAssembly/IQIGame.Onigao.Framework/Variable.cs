using System;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

[Serializable]
public class Variable
{
	[SerializeField]
	protected string _name = "";

	[SerializeField]
	protected UnityEngine.Object _objectValue;

	[SerializeField]
	protected string _dataValue;

	[SerializeField]
	protected VariableType _variableType;

	[SerializeReference]
	protected VariableArray _variableArray;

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

	public virtual VariableType variableType => _variableType;

	public VariableArray variableArray => _variableArray;

	public int arrayValueCount
	{
		get
		{
			if (_variableArray != null)
			{
				return _variableArray.ArrayValueCount;
			}
			return 0;
		}
	}

	public virtual void SetValue<T>(T value)
	{
		SetValue((object)value);
	}

	public virtual T GetValue<T>()
	{
		return (T)GetValue();
	}

	public virtual void SetValue(object value)
	{
		switch (_variableType)
		{
		case VariableType.Boolean:
			_dataValue = DataConverter.GetString((bool)value);
			break;
		case VariableType.Float:
			_dataValue = DataConverter.GetString((float)value);
			break;
		case VariableType.Integer:
			_dataValue = DataConverter.GetString((int)value);
			break;
		case VariableType.String:
			_dataValue = DataConverter.GetString((string)value);
			break;
		case VariableType.Color:
			_dataValue = DataConverter.GetString((Color)value);
			break;
		case VariableType.Vector2:
			_dataValue = DataConverter.GetString((Vector2)value);
			break;
		case VariableType.Vector3:
			_dataValue = DataConverter.GetString((Vector3)value);
			break;
		case VariableType.Vector4:
			_dataValue = DataConverter.GetString((Vector4)value);
			break;
		case VariableType.Object:
			_objectValue = (UnityEngine.Object)value;
			break;
		case VariableType.GameObject:
			_objectValue = (GameObject)value;
			break;
		case VariableType.Component:
			_objectValue = (Component)value;
			break;
		case VariableType.Array:
			_variableArray = (VariableArray)value;
			break;
		default:
			throw new NotSupportedException();
		}
	}

	public virtual object GetValue()
	{
		return _variableType switch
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
			VariableType.Array => _variableArray, 
			_ => throw new NotSupportedException(), 
		};
	}
}
