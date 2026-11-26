using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Services;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Collections/Lists")]
[ExposeAsDefinition]
public class SetListItem<T> : CallableFunctionNode<IList<T>, IList<T>, int, T>
{
	public override IList<T> Invoke(IList<T> list, int index, T item)
	{
		try
		{
			list.set_Item(index, item);
		}
		catch (Exception exception)
		{
			Logger.LogException(exception, "Execution", parentNode);
		}
		return list;
	}
}
