using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Name("Set Of Type", 10)]
[Category("Variables/Blackboard")]
[Description("Set a Blackboard variable value")]
[ContextDefinedInputs(new Type[] { typeof(Wild) })]
public class SetVariable<T> : ParameterVariableNode
{
	[BlackboardOnly]
	public BBParameter<T> targetVariable;

	[HideInInspector]
	public OperationMethod operation;

	[HideInInspector]
	public bool perSecond;

	public override BBParameter parameter => targetVariable;

	public override string name => string.Format("{0}{1}{2}", targetVariable.ToString(), OperationTools.GetOperationString(operation), "Value");

	protected override void RegisterPorts()
	{
		FlowOutput o = AddFlowOutput("Out");
		ValueInput<T> v = AddValueInput<T>("Value");
		AddValueOutput("Value", () => targetVariable.value);
		AddFlowInput("In", (Flow f) =>
		{
			DoSet(v.value);
			o.Call(f);
		});
	}

	private void DoSet(T value)
	{
		if (operation != OperationMethod.Set)
		{
			if (typeof(T) == typeof(float))
			{
				targetVariable.value = (T)(object)OperationTools.Operate((float)(object)targetVariable.value, (float)(object)value, operation, perSecond ? Time.deltaTime : 1f);
			}
			else if (typeof(T) == typeof(int))
			{
				targetVariable.value = (T)(object)OperationTools.Operate((int)(object)targetVariable.value, (int)(object)value, operation);
			}
			else if (typeof(T) == typeof(Vector3))
			{
				targetVariable.value = (T)(object)OperationTools.Operate((Vector3)(object)targetVariable.value, (Vector3)(object)value, operation, perSecond ? Time.deltaTime : 1f);
			}
			else
			{
				targetVariable.value = value;
			}
		}
		else
		{
			targetVariable.value = value;
		}
	}
}
