using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Collections/获取list长度")]
[Name("获取list长度", 0)]
[Description("输入一个List,获取List的长度,并输出int")]
[ExposeAsDefinition]
public class GetListLength<T> : PureFunctionNode<int, IList<T>>
{
	public override int Invoke(IList<T> list)
	{
		return list?.Count ?? 0;
	}
}
