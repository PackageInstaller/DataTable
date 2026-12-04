using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查交互状态", 0)]
[Category("服务端/关卡trigger/交互物")]
public class Flow_Condition_CheckInteractHandleState : Flow_Condition_Base
{
	[Header("InteractInstance表ID， -1为不指定")]
	public int InstanceId = -1;

	[Header("交互状态ID")]
	public int HandleStateId = -1;

	[Header("检查数量")]
	public int CheckNum = 1;

	[Header("数量条件")]
	public Flow_Condition_CommonCompareType CompareType;

	public override string name => $"检查进入交互状态 {HandleStateId} \n交互物:{CheckEventName} id{InstanceId}";

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		OnChangedTips = AddFlowOutput("触发提示", "Tips");
	}
}
