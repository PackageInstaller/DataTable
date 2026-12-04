using FlowCanvas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查变量", 0)]
[Category("关卡装饰器")]
public class Flow_Decrator_CheckBBParam : Flow_Decrator_Base
{
	[Header("要检查的变量")]
	public BBParameter<int> CheckParam;

	[Header("目标值")]
	public BBParameter<int> TargetParam;

	[Header("比较方式")]
	public Flow_Condition_CommonCompareType CompareType;

	private FlowOutput mSuccessOutput;

	private FlowOutput mFaulureOutput;

	public override string name => $"检查变量【{CheckParam.name}】\n目标值【{TargetParam.value}】 比较方式 【{CompareType}】";

	protected override void RegisterPorts()
	{
		mInput = AddFlowInput("INPUT", OnINPUT, "In");
		mSuccessOutput = AddFlowOutput("SUCCESS", "SUCCESS");
		mFaulureOutput = AddFlowOutput("FAILURE", "FAILURE");
	}
}
