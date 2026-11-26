using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Collections/Dictionaries")]
[ExposeAsDefinition]
public class GetIntKeyDictionaryItem<T> : CallableFunctionNode<T, IDictionary<int, T>, int>
{
	public override T Invoke(IDictionary<int, T> dict, int key)
	{
		return dict.get_Item(key);
	}
}
