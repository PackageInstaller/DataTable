using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("复合机关-切换子物体交互状态", 0)]
[Category("关卡Action/复合机关")]
public class Flow_Action_OrganChangeInteractHandleState : Flow_SelfAction_Base
{
	[Header("子物体编号")]
	public BBParameter<int> ChildIndex = 1;

	[Header("目标交互状态ID")]
	public int TargetHandleStateId = -1;

	public override string name => $"编号【{ChildIndex.value}】切换交互状态至【{TargetHandleStateId}】";
}
