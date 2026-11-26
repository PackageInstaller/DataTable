using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Collections/Lists")]
[ExposeAsDefinition]
public class ShuffleList<T> : CallableFunctionNode<IList<T>, IList<T>>
{
	public override IList<T> Invoke(IList<T> list)
	{
		for (int num = list.Count - 1; num > 0; num--)
		{
			int index = (int)Mathf.Floor(UnityEngine.Random.value * (float)(num + 1));
			T value = list.get_Item(num);
			list.set_Item(num, list.get_Item(index));
			list.set_Item(index, value);
		}
		return list;
	}
}
