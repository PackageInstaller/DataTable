using System;
using ParadoxNotion.Design;
using UnityEngine;

namespace FlowCanvas.Nodes;

[Name("Self", 100)]
[Category("Variables")]
[Description("Returns the Owner GameObject")]
[ContextDefinedOutputs(new Type[] { typeof(GameObject) })]
public class OwnerVariable : FlowNode
{
	public override string name => "<size=20>SELF</size>";

	protected override void RegisterPorts()
	{
		AddValueOutput("Value", () => (!graphAgent) ? null : graphAgent.gameObject);
	}
}
