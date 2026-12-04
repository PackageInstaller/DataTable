using ParadoxNotion;
using ParadoxNotion.Design;

namespace FlowCanvas.Nodes;

[Category("Operators/Any")]
[Name("=", 0)]
[Description("Any Equal To")]
public class AnyEqual : PureFunctionNode<bool, object, object>
{
	public override bool Invoke(object a, object b)
	{
		return ObjectUtils.AnyEquals(a, b);
	}
}
