using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[ExposeAsDefinition]
[ContextDefinedInputs(new Type[]
{
	typeof(Wild),
	typeof(GameObject)
})]
[ContextDefinedOutputs(new Type[] { typeof(Wild) })]
[Category("Flow Controllers/Selectors")]
[Description("Select a Result value out of the input cases provided, based on a GameObject's Tag")]
[HasRefreshButton]
public class SelectOnTag<T> : FlowControlNode
{
	[SerializeField]
	private string[] _tagNames;

	protected override void RegisterPorts()
	{
		ValueInput<GameObject> selector = AddValueInput<GameObject>("Value");
		ValueInput<T>[] cases = new ValueInput<T>[_tagNames.Length];
		for (int i = 0; i < cases.Length; i++)
		{
			cases[i] = AddValueInput<T>("Is " + _tagNames[i], i.ToString());
		}
		AddValueOutput("Result", "Value", () =>
		{
			string text = selector.value.tag;
			for (int j = 0; j < _tagNames.Length; j++)
			{
				if (_tagNames[j] == text)
				{
					return cases[j].value;
				}
			}
			return default;
		});
	}
}
