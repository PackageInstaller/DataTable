using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Collections/Lists")]
[ExposeAsDefinition]
public class GetRandomListItem<T> : PureFunctionNode<T, IList<T>>
{
	public override T Invoke(IList<T> list)
	{
		if (list.Count <= 0)
		{
			return default;
		}
		return list.get_Item(UnityEngine.Random.Range(0, list.Count));
	}
}
