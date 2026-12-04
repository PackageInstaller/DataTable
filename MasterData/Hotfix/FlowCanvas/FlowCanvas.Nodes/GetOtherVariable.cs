using System;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace FlowCanvas.Nodes;

[Name("Get Other Of Type", 0)]
[Category("Variables/Blackboard")]
[Description("Use this to get a variable value from blackboards other than the one this flowscript is using")]
[ContextDefinedOutputs(new Type[] { typeof(Wild) })]
[ContextDefinedInputs(new Type[] { typeof(IBlackboard) })]
public class GetOtherVariable<T> : FlowNode
{
	public override string name => "Get Variable";

	protected override void RegisterPorts()
	{
		ValueInput<IBlackboard> bb = AddValueInput<IBlackboard>("Blackboard");
		ValueInput<string> varName = AddValueInput<string>("Variable");
		AddValueOutput("Value", () => bb.value.GetVariableValue<T>(varName.value));
	}
}
