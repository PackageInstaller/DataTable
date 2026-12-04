using System;
using System.Collections.Generic;
using ParadoxNotion.Design;
using ParadoxNotion.Services;

namespace FlowCanvas.Nodes;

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
