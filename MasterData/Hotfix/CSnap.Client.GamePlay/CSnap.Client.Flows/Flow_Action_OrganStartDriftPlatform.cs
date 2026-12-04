using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("复合机关-开启子移动平台", 0)]
[Category("关卡Action/复合机关")]
public class Flow_Action_OrganStartDriftPlatform : Flow_SelfAction_Base
{
	[Header("子物体编号")]
	public int ChildIndex;

	[Header("起始路点编号")]
	public BBParameter<int> StartRoadPoint;

	[Header("目标路点编号")]
	public BBParameter<int> TargetRoadPoint;

	[Header("需要依次经过中间路点")]
	public bool SequenceMove = true;

	public override string name
	{
		get
		{
			if (TargetRoadPoint == null)
			{
				return "ERROR！！！没有设置目标路点！！！";
			}
			if (StartRoadPoint == null)
			{
				return "ERROR！！！没有设置起始路点！！！";
			}
			if (SequenceMove)
			{
				return $"编号【{ChildIndex}】的移动平台从路点【{StartRoadPoint.value}】顺序移动到路点【{TargetRoadPoint.value}】";
			}
			return $"编号【{ChildIndex}】的移动平台从路点【{StartRoadPoint.value}】直接移动到路点【{TargetRoadPoint.value}】";
		}
	}
}
