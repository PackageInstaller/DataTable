using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("复合机关-修改子移动平台导航网格", 0)]
[Category("关卡Action/复合机关")]
public class Flow_Action_OrganModifyDpNavMesh : Flow_SelfAction_Base
{
	[Header("子物体编号")]
	public int ChildIndex;

	[Header("目标状态")]
	public FlowEnum_CommonOpenClose ToggleType = FlowEnum_CommonOpenClose.Open;

	public override string name
	{
		get
		{
			if (FlowEnum_CommonOpenClose.Open == ToggleType)
			{
				return $"编号【{ChildIndex}】的移动平台添加到动态导航网格";
			}
			return $"编号【{ChildIndex}】的移动平台移除出动态导航网格";
		}
	}
}
