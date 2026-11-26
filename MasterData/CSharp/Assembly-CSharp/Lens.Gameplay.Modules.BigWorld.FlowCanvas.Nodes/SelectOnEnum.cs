using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[ExposeAsDefinition]
[ContextDefinedInputs(new Type[]
{
	typeof(Wild),
	typeof(Enum)
})]
[ContextDefinedOutputs(new Type[] { typeof(Wild) })]
[Category("Flow Controllers/Selectors")]
[Description("Select a Result value out of the input cases provided, based on an Enum")]
public class SelectOnEnum<T> : FlowControlNode
{
	[SerializeField]
	private SerializedTypeInfo _type;

	private Type type
	{
		get
		{
			return _type;
		}
		set
		{
			if (_type != value)
			{
				_type = new SerializedTypeInfo(value);
			}
		}
	}

	protected override void RegisterPorts()
	{
		if (type == null)
		{
			type = typeof(Enum);
		}
		ValueInput selector = AddValueInput(type.Name, type, "Enum");
		if (type != typeof(Enum))
		{
			string[] names = Enum.GetNames(type);
			ValueInput<T>[] cases = new ValueInput<T>[names.Length];
			for (int i = 0; i < names.Length; i++)
			{
				cases[i] = AddValueInput<T>("Is " + names[i], names[i]);
			}
			AddValueOutput("Result", "Value", () =>
			{
				object value = selector.value;
				int num = (int)Enum.Parse(value.GetType(), value.ToString());
				return cases[num].value;
			});
		}
	}

	public override Type GetNodeWildDefinitionType()
	{
		return typeof(Enum);
	}

	public override void OnPortConnected(Port port, Port otherPort)
	{
		if (type == typeof(Enum) && typeof(Enum).RTIsAssignableFrom(otherPort.type))
		{
			type = otherPort.type;
			GatherPorts();
		}
	}
}
