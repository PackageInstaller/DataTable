using System;
using System.Linq;
using System.Reflection;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

public class ReflectedMethodNodeWrapper : ReflectedMethodBaseNodeWrapper
{
	[SerializeField]
	private SerializedMethodInfo _method;

	private BaseReflectedMethodNode reflectedMethodNode { get; set; }

	private MethodInfo method => _method;

	protected override ISerializedMethodBaseInfo serializedMethodBase => _method;

	public override string name
	{
		get
		{
			if (method != null)
			{
				ReflectionTools.MethodType specialNameType = ReflectionTools.MethodType.Normal;
				string value = method.FriendlyName(out specialNameType);
				if (specialNameType == ReflectionTools.MethodType.Operator)
				{
					ReflectionTools.op_FriendlyNamesShort.TryGetValue(method.Name, out value);
					return value;
				}
				value = value.SplitCamelCase();
				if (method.IsGenericMethod)
				{
					value += $" ({method.RTGetGenericArguments().First().FriendlyName()})";
				}
				if (!method.IsStatic || method.IsExtensionMethod())
				{
					return value;
				}
				return $"{method.DeclaringType.FriendlyName()}.{value}";
			}
			if (_method != null)
			{
				return _method.AsString().FormatError();
			}
			return "NOT SET";
		}
	}

	public override void SetMethodBase(MethodBase newMethod, object instance = null)
	{
		if (newMethod is MethodInfo)
		{
			SetMethod((MethodInfo)newMethod, instance);
		}
	}

	private void SetMethod(MethodInfo newMethod, object instance = null)
	{
		if (newMethod.IsGenericMethodDefinition)
		{
			Type firstGenericParameterConstraintType = newMethod.GetFirstGenericParameterConstraintType();
			newMethod = newMethod.MakeGenericMethod(firstGenericParameterConstraintType);
		}
		newMethod = newMethod.GetBaseDefinition();
		_method = new SerializedMethodInfo(newMethod);
		_callable = newMethod.ReturnType == typeof(void);
		GatherPorts();
		SetDropInstanceReference(newMethod, instance);
		SetDefaultParameterValues(newMethod);
	}

	public override void OnPortConnected(Port port, Port otherPort)
	{
		if (method.IsGenericMethod)
		{
			MethodInfo methodInfo = FlowNode.TryGetNewGenericMethodForWild(method.GetFirstGenericParameterConstraintType(), port.type, otherPort.type, method);
			if (methodInfo != null)
			{
				_method = new SerializedMethodInfo(methodInfo);
				GatherPorts();
			}
		}
	}

	public override Type GetNodeWildDefinitionType()
	{
		return method.GetFirstGenericParameterConstraintType();
	}

	protected override void RegisterPorts()
	{
		if (!(method == null))
		{
			ReflectedMethodRegistrationOptions options = new ReflectedMethodRegistrationOptions
			{
				callable = callable,
				exposeParams = exposeParams,
				exposedParamsCount = exposedParamsCount
			};
			reflectedMethodNode = BaseReflectedMethodNode.GetMethodNode(method, options);
			if (reflectedMethodNode != null)
			{
				reflectedMethodNode.RegisterPorts(this, options);
			}
		}
	}
}
