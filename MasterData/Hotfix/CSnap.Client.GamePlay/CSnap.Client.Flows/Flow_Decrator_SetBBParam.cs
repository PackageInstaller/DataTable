using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("设置变量", 0)]
[Category("关卡装饰器")]
public class Flow_Decrator_SetBBParam : Flow_Decrator_Base
{
	[Header("要设置的变量")]
	[BlackboardOnly]
	public BBParameter<int> TargetParam;

	[Header("要设置的值")]
	public BBParameter<int> ValueParam;

	public override string name => $"变量【{TargetParam.name}】的值设置为【{ValueParam.value}】";
}
