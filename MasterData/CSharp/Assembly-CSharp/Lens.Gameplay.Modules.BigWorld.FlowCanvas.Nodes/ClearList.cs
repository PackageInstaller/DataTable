using System.Collections;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Collections/Lists")]
public class ClearList : CallableFunctionNode<IList, IList>
{
	public override IList Invoke(IList list)
	{
		list.Clear();
		return list;
	}
}
