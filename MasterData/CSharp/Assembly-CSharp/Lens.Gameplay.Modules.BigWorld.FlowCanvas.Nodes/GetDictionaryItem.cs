using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Collections/Dictionaries")]
[ExposeAsDefinition]
public class GetDictionaryItem<T> : CallableFunctionNode<T, IDictionary<string, T>, string>
{
	public override T Invoke(IDictionary<string, T> dict, string key)
	{
		return dict.get_Item(key);
	}
}
