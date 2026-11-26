using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Collections/Dictionaries")]
[ExposeAsDefinition]
public class IntKeyDictionaryContainsValue<T> : CallableFunctionNode<bool, Dictionary<int, T>, T>
{
	public override bool Invoke(Dictionary<int, T> dict, T value)
	{
		return dict.ContainsValue(value);
	}
}
