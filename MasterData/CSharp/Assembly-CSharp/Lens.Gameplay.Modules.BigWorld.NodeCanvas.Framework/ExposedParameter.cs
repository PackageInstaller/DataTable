using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

[SpoofAOT]
public abstract class ExposedParameter
{
	private static readonly Dictionary<Type, Type> _closedTypeCache = new Dictionary<Type, Type>();

	public abstract string targetVariableID { get; }

	public abstract Type type { get; }

	public abstract object valueBoxed { get; set; }

	public abstract Variable varRefBoxed { get; }

	public abstract void Bind(IBlackboard blackboard);

	public abstract void UnBind();

	public static ExposedParameter CreateInstance(Variable target)
	{
		Type varType = target.varType;
		if (varType == typeof(float))
		{
			return new ExposedParameter<float>(target);
		}
		if (varType == typeof(int))
		{
			return new ExposedParameter<int>(target);
		}
		if (varType == typeof(bool))
		{
			return new ExposedParameter<bool>(target);
		}
		if (varType == typeof(string))
		{
			return new ExposedParameter<string>(target);
		}
		if (varType == typeof(Vector2))
		{
			return new ExposedParameter<Vector2>(target);
		}
		if (varType == typeof(Vector3))
		{
			return new ExposedParameter<Vector3>(target);
		}
		if (varType == typeof(Vector4))
		{
			return new ExposedParameter<Vector4>(target);
		}
		if (varType == typeof(Color))
		{
			return new ExposedParameter<Color>(target);
		}
		if (varType == typeof(List<int>))
		{
			return new ExposedParameter<List<int>>(target);
		}
		if (varType == typeof(List<float>))
		{
			return new ExposedParameter<List<float>>(target);
		}
		if (varType == typeof(List<string>))
		{
			return new ExposedParameter<List<string>>(target);
		}
		if (varType == typeof(List<Vector3>))
		{
			return new ExposedParameter<List<Vector3>>(target);
		}
		return CreateInstanceRare(target, varType);
	}

	private static ExposedParameter CreateInstanceRare(Variable target, Type t)
	{
		if (!_closedTypeCache.TryGetValue(t, out var value))
		{
			value = typeof(ExposedParameter<>).MakeGenericType(t);
			_closedTypeCache.set_Item(t, value);
		}
		return (ExposedParameter)Activator.CreateInstance(value, ReflectionTools.SingleTempArgsArray(target));
	}
}
public sealed class ExposedParameter<T> : ExposedParameter
{
	[SerializeField]
	private string _targetVariableID;

	[SerializeField]
	private T _value;

	public Variable<T> varRef { get; private set; }

	public override string targetVariableID => _targetVariableID;

	public override Type type => typeof(T);

	public override object valueBoxed
	{
		get
		{
			return value;
		}
		set
		{
			this.value = (T)value;
		}
	}

	public override Variable varRefBoxed => varRef;

	public T value
	{
		get
		{
			if (varRef == null || !Application.isPlaying)
			{
				return _value;
			}
			return varRef.value;
		}
		set
		{
			if (varRef != null && Application.isPlaying)
			{
				varRef.value = value;
			}
			_value = value;
		}
	}

	public ExposedParameter()
	{
	}

	public ExposedParameter(Variable target)
	{
		_targetVariableID = target.ID;
		_value = (T)target.value;
	}

	public override void Bind(IBlackboard blackboard)
	{
		if (varRef != null)
		{
			varRef.UnBind();
		}
		varRef = (Variable<T>)blackboard.GetVariableByID(targetVariableID);
		if (varRef != null)
		{
			varRef.BindGetSet(GetRawValue, SetRawValue);
		}
	}

	public override void UnBind()
	{
		if (varRef != null)
		{
			varRef.UnBind();
		}
	}

	private T GetRawValue()
	{
		return _value;
	}

	private void SetRawValue(T value)
	{
		_value = value;
	}
}
