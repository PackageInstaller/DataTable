using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Collections/Lists")]
[ExposeAsDefinition]
public class AddListItem<T> : CallableFunctionNode<IList<T>, List<T>, T>
{
	public override IList<T> Invoke(List<T> list, T item)
	{
		list.Add(item);
		return list;
	}
}
