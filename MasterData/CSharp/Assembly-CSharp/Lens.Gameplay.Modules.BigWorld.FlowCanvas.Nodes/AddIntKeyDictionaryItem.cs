using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Collections/Dictionaries")]
[ExposeAsDefinition]
public class AddIntKeyDictionaryItem<T> : CallableFunctionNode<IDictionary<int, T>, IDictionary<int, T>, int, T>
{
	public override IDictionary<int, T> Invoke(IDictionary<int, T> dict, int key, T item)
	{
		dict.Add(key, item);
		return dict;
	}
}
