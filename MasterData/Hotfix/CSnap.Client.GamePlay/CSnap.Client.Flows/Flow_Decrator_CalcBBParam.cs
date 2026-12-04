using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("变量计算器", 0)]
[Category("关卡装饰器")]
public class Flow_Decrator_CalcBBParam : Flow_Decrator_Base
{
	[Header("变量1")]
	public BBParameter<int> Param_1;

	[Header("变量2")]
	public BBParameter<int> Param_2;

	[Header("计算方式")]
	public FlowEnum_NumberCalcType CalcType;

	[Header("结果存储变量")]
	public BBParameter<int> Param_3;
}
