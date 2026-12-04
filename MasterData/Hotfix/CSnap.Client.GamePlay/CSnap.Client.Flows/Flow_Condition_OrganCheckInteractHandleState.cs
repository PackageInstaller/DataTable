using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("复合机关-检查子物体交互状态", 0)]
[Category("关卡Trigger/复合机关")]
public class Flow_Condition_OrganCheckInteractHandleState : Flow_Condition_Base
{
	[Header("子物体编号，-1表示任意")]
	public BBParameter<int> ChildIndex = 1;

	[Header("目标交互状态，必须指定")]
	public int HandleStateId = -1;

	public override string name => $"监听子物体{ChildIndex.value}进入交互状态 {HandleStateId}";
}
