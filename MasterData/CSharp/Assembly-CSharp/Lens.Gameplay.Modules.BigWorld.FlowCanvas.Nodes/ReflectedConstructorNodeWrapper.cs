using System.Reflection;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

public class ReflectedConstructorNodeWrapper : ReflectedMethodBaseNodeWrapper
{
	[SerializeField]
	private SerializedConstructorInfo _constructor;

	private BaseReflectedConstructorNode reflectedConstructorNode { get; set; }

	private ConstructorInfo constructor => _constructor;

	protected override ISerializedMethodBaseInfo serializedMethodBase => _constructor;

	public override string name
	{
		get
		{
			if (constructor != null)
			{
				return $"New {constructor.DeclaringType.FriendlyName()} ()";
			}
			if (_constructor != null)
			{
				return _constructor.AsString().FormatError();
			}
			return "NOT SET";
		}
	}

	public override void SetMethodBase(MethodBase newMethod, object instance = null)
	{
		if (newMethod is ConstructorInfo)
		{
			SetConstructor((ConstructorInfo)newMethod);
		}
	}

	private void SetConstructor(ConstructorInfo newConstructor)
	{
		_constructor = new SerializedConstructorInfo(newConstructor);
		GatherPorts();
		SetDefaultParameterValues(newConstructor);
	}

	protected override void RegisterPorts()
	{
		if (!(constructor == null))
		{
			ReflectedMethodRegistrationOptions options = new ReflectedMethodRegistrationOptions
			{
				callable = callable,
				exposeParams = exposeParams,
				exposedParamsCount = exposedParamsCount
			};
			reflectedConstructorNode = BaseReflectedConstructorNode.GetConstructorNode(constructor, options);
			if (reflectedConstructorNode != null)
			{
				reflectedConstructorNode.RegisterPorts(this, options);
			}
		}
	}
}
