using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("复合机关-监听子移动平台选择路点", 0)]
[Category("关卡Trigger/复合机关")]
public class Flow_Condition_OrganCheckDriftPlatformSelectRoadTarget : Flow_Condition_Base
{
	[Header("子物体编号")]
	public int ChildIndex = 1;

	[Header("存储选择结果")]
	public BBParameter<int> SaveVariable;

	public override string name => $"检测编号【{ChildIndex}】的移动平台选择原始路点";
}
