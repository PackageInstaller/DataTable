using System;
using ParadoxNotion.Design;
using UnityEngine;

namespace FlowCanvas.Nodes;

[Category("Flow Controllers/Switchers")]
[Description("Branch the Flow based on the tag of a GameObject value")]
[ContextDefinedInputs(new Type[] { typeof(GameObject) })]
[HasRefreshButton]
public class SwitchTag : FlowControlNode
{
	[SerializeField]
	private string[] _tagNames;

	protected override void RegisterPorts()
	{
		if (_tagNames == null)
		{
			return;
		}
		ValueInput<GameObject> selector = AddValueInput<GameObject>("Value");
		FlowOutput[] cases = new FlowOutput[_tagNames.Length];
		for (int i = 0; i < cases.Length; i++)
		{
			cases[i] = AddFlowOutput(_tagNames[i], i.ToString());
		}
		AddFlowInput("In", (Flow f) =>
		{
			for (int j = 0; j < _tagNames.Length; j++)
			{
				if (_tagNames[j] == selector.value.tag)
				{
					cases[j].Call(f);
				}
			}
		});
	}
}
