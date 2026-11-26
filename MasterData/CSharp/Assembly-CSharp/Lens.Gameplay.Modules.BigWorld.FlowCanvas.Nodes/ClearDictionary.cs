using System.Collections;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Collections/Dictionaries")]
[ExposeAsDefinition]
public class ClearDictionary : CallableFunctionNode<IDictionary, IDictionary>
{
	public override IDictionary Invoke(IDictionary dict)
	{
		dict.Clear();
		return dict;
	}
}
