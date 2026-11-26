using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Collections/Lists")]
[ExposeAsDefinition]
public class GetListItem<T> : PureFunctionNode<T, IList<T>, int>
{
	public override T Invoke(IList<T> list, int index)
	{
		try
		{
			return list.get_Item(index);
		}
		catch
		{
			return default;
		}
	}
}
