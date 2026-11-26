using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Collections/Dictionaries")]
[ExposeAsDefinition]
public class TryGetValueWithIntKey<T> : CallableFunctionNode<T, IDictionary<int, T>, int>
{
	public bool exists { get; private set; }

	public override T Invoke(IDictionary<int, T> dict, int key)
	{
		T value = default;
		exists = dict.TryGetValue(key, out value);
		return value;
	}
}
