using System;
using System.Collections;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Description("Enumerate a value (usualy a list or array) for each of it's elements. Remember that you can also enumerate a Transform for it's children.")]
[Category("Flow Controllers/Iterators")]
[ContextDefinedInputs(new Type[] { typeof(IEnumerable) })]
[ContextDefinedOutputs(new Type[] { typeof(object) })]
public class ForEach : FlowControlNode
{
	private object currentObject;

	private int currentIndex;

	private bool broken;

	private ValueInput<IEnumerable> enumerableInput;

	protected override void RegisterPorts()
	{
		enumerableInput = AddValueInput<IEnumerable>("Value");
		AddValueOutput("Current", () => currentObject);
		AddValueOutput("Index", () => currentIndex);
		FlowOutput fCurrent = AddFlowOutput("Do");
		FlowOutput fFinish = AddFlowOutput("Done");
		AddFlowInput("In", (Flow f) =>
		{
			currentIndex = -1;
			IEnumerable value = enumerableInput.value;
			if (value == null)
			{
				fFinish.Call(f);
			}
			else
			{
				broken = false;
				f.BeginBreakBlock(() =>
				{
					broken = true;
				});
				foreach (object item in value)
				{
					if (broken)
					{
						break;
					}
					currentObject = item;
					currentIndex++;
					fCurrent.Call(f);
				}
				f.EndBreakBlock();
				fFinish.Call(f);
			}
		});
		AddFlowInput("Break", (Flow f) =>
		{
			broken = true;
		});
	}

	public override Type GetNodeWildDefinitionType()
	{
		return typeof(IEnumerable);
	}

	public override void OnPortConnected(Port port, Port otherPort)
	{
		if (port == enumerableInput)
		{
			Type enumerableElementType = otherPort.type.GetEnumerableElementType();
			if (enumerableElementType != null)
			{
				ReplaceWith(typeof(ForEach<>).RTMakeGenericType(enumerableElementType));
			}
		}
	}
}
[Description("Enumerate a value (usualy a list or array) for each of it's elements")]
[Category("Flow Controllers/Iterators")]
[ContextDefinedOutputs(new Type[] { typeof(Wild) })]
[ExposeAsDefinition]
public class ForEach<T> : FlowControlNode
{
	private T currentObject;

	private int currentIndex;

	private bool broken;

	protected override void RegisterPorts()
	{
		ValueInput<IEnumerable<T>> list = AddValueInput<IEnumerable<T>>("Value");
		AddValueOutput("Current", () => currentObject);
		AddValueOutput("Index", () => currentIndex);
		FlowOutput fCurrent = AddFlowOutput("Do");
		FlowOutput fFinish = AddFlowOutput("Done");
		AddFlowInput("In", (Flow f) =>
		{
			currentIndex = -1;
			IEnumerable<T> value = list.value;
			if (value == null)
			{
				fFinish.Call(f);
			}
			else
			{
				broken = false;
				f.BeginBreakBlock(() =>
				{
					broken = true;
				});
				foreach (T item in value)
				{
					if (broken)
					{
						break;
					}
					currentObject = item;
					currentIndex++;
					fCurrent.Call(f);
				}
				f.EndBreakBlock();
				fFinish.Call(f);
			}
		});
		AddFlowInput("Break", (Flow f) =>
		{
			broken = true;
		});
	}
}
