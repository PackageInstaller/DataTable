using System.Collections;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Collections/Lists")]
[ExposeAsDefinition]
public class GetListItemIndex : PureFunctionNode<int, IList, object>
{
	public override int Invoke(IList list, object item)
	{
		return list.IndexOf(item);
	}
}
