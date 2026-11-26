using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Collections/Lists")]
[ExposeAsDefinition]
public class MergeList<T> : PureFunctionNode<IList<T>, IList<T>, IList<T>>
{
	private List<T> result;

	public override IList<T> Invoke(IList<T> listA, IList<T> listB)
	{
		if (result == null)
		{
			result = new List<T>();
		}
		result.Clear();
		result.AddRange(listA);
		result.AddRange(listB);
		return result;
	}
}
