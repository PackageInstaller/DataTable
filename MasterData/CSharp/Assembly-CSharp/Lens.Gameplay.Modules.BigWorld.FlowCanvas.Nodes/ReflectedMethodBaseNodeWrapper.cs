using System;
using System.Reflection;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[DoNotList]
[Icon("", false, "GetRuntimeIconType")]
public abstract class ReflectedMethodBaseNodeWrapper : FlowNode, IReflectedWrapper
{
	[SerializeField]
	protected bool _callable;

	[SerializeField]
	protected bool _exposeParams;

	[SerializeField]
	protected int _exposedParamsCount;

	protected abstract ISerializedMethodBaseInfo serializedMethodBase { get; }

	private MethodBase method
	{
		get
		{
			if (serializedMethodBase == null)
			{
				return null;
			}
			return serializedMethodBase.GetMethodBase();
		}
	}

	public bool callable
	{
		get
		{
			return _callable;
		}
		set
		{
			if (_callable != value)
			{
				_callable = value;
				GatherPorts();
			}
		}
	}

	public bool exposeParams
	{
		get
		{
			return _exposeParams;
		}
		set
		{
			if (_exposeParams != value)
			{
				_exposeParams = value;
				_exposedParamsCount = Mathf.Max(_exposedParamsCount, 1);
				GatherPorts();
			}
		}
	}

	public int exposedParamsCount
	{
		get
		{
			return _exposedParamsCount;
		}
		set
		{
			if (_exposedParamsCount != value)
			{
				_exposedParamsCount = value;
				if (_exposedParamsCount <= 0)
				{
					_exposeParams = false;
				}
				GatherPorts();
			}
		}
	}

	ISerializedReflectedInfo IReflectedWrapper.GetSerializedInfo()
	{
		return serializedMethodBase;
	}

	public Type GetRuntimeIconType()
	{
		if (!(method != null))
		{
			return null;
		}
		return method.DeclaringType;
	}

	public abstract void SetMethodBase(MethodBase newMethod, object instance = null);

	public void SetDefaultParameterValues(MethodBase newMethod)
	{
		ParameterInfo[] parameters = newMethod.GetParameters();
		for (int i = 0; i < parameters.Length; i++)
		{
			ParameterInfo parameterInfo = parameters[i];
			if (parameterInfo.IsOptional && parameterInfo.DefaultValue != null)
			{
				string iD = parameters[i].Name;
				if (GetInputPort(iD) is ValueInput valueInput)
				{
					valueInput.serializedValue = parameterInfo.DefaultValue;
				}
			}
		}
	}

	public void SetDropInstanceReference(MethodBase newMethod, object instance = null)
	{
		if (instance != null && !newMethod.IsStatic)
		{
			ValueInput valueInput = (ValueInput)GetFirstInputOfType(instance.GetType());
			if (valueInput != null)
			{
				valueInput.serializedValue = instance;
			}
		}
	}
}
