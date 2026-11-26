using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Collections/Dictionaries")]
[ExposeAsDefinition]
public class DictionaryContainsIntKey<T> : CallableFunctionNode<bool, IDictionary<int, T>, int>
{
	public override bool Invoke(IDictionary<int, T> dict, int key)
	{
		return dict.ContainsKey(key);
	}
}
