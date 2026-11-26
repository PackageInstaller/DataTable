using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Collections/Dictionaries")]
[ExposeAsDefinition]
public class TryGetValue<T> : CallableFunctionNode<T, IDictionary<string, T>, string>
{
	public bool exists { get; private set; }

	public override T Invoke(IDictionary<string, T> dict, string key)
	{
		T value = default;
		exists = dict.TryGetValue(key, out value);
		return value;
	}
}
