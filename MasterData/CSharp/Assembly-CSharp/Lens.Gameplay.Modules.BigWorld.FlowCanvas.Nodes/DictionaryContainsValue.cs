using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Collections/Dictionaries")]
[ExposeAsDefinition]
public class DictionaryContainsValue<T> : CallableFunctionNode<bool, Dictionary<string, T>, T>
{
	public override bool Invoke(Dictionary<string, T> dict, T value)
	{
		return dict.ContainsValue(value);
	}
}
