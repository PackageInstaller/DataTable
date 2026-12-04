using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("复合机关-检查子移动平台到达路点", 0)]
[Category("关卡Trigger/复合机关")]
public class Flow_Condition_OrganCheckDriftPlatformArrive : Flow_Condition_Base
{
	[Header("子物体编号")]
	public int ChildIndex = 1;

	[Header("到达第几个路点(从1开始)")]
	public int RoadTargetIndex = 1;

	public override string name => $"检测编号【{ChildIndex}】的移动平台到达第【{RoadTargetIndex}】个原始路点";
}
