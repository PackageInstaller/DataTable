using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Flow Controllers/Switchers")]
[Description("Branch the Flow based on an enum value.\nPlease connect an Enum first for the options to show, or directly select the enum type with the relevant button bellow.")]
[ContextDefinedInputs(new Type[] { typeof(Enum) })]
public class SwitchEnum : FlowControlNode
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
			Dictionary<string, FlowOutput> cases = new Dictionary<string, FlowOutput>(names.Length);
			for (int i = 0; i < names.Length; i++)
			{
				cases.set_Item(names[i], AddFlowOutput(names[i]));
			}
			AddFlowInput("In", (Flow f) =>
			{
				cases.get_Item(selector.value.ToString()).Call(f);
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
