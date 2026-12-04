using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("自身切换至指定状态", 0)]
[Category("服务端/交互物/交互物自身Action")]
public class Flow_Action_ChangeInteractHandleStateSelf : Flow_SelfAction_Base
{
	[Header("目标交互状态ID")]
	public int TargetHandleStateId = -1;

	public override string name => $"切换交互状态至{TargetHandleStateId}";
}
