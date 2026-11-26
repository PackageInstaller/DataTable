using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Collections/Dictionaries")]
[ExposeAsDefinition]
public class DictionaryContainsKey<T> : CallableFunctionNode<bool, IDictionary<string, T>, string>
{
	public override bool Invoke(IDictionary<string, T> dict, string key)
	{
		return dict.ContainsKey(key);
	}
}
