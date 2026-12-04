using System.Collections.Generic;
using ParadoxNotion.Design;

namespace FlowCanvas.Nodes;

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
