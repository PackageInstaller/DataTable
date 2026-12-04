using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("交互物切换至指定状态", 0)]
[Category("服务端/关卡/关卡Action/交互物")]
public class Flow_Action_ChangeInteractHandleState : Flow_Action_Base
{
	[Header("InteractInstance表ID， -1为不指定")]
	public int InstanceId = -1;

	[Header("目标交互状态ID")]
	public int TargetHandleStateId = -1;

	public override string name => $"切换交互状态至{TargetHandleStateId} \n 交互物:{TargetEventName} id{InstanceId}";
}
