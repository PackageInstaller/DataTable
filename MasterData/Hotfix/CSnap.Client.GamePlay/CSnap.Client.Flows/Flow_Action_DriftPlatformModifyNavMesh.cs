using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("移动平台修改导航网格", 0)]
[Category("关卡Action/交互物")]
public class Flow_Action_DriftPlatformModifyNavMesh : Flow_Action_Base
{
	[Header("InteractInstance表ID， -1为不指定")]
	public int InstanceId = -1;

	[Header("操作类型")]
	public FlowEnum_CommonOpenClose ToggleType = FlowEnum_CommonOpenClose.Open;

	public override string name
	{
		get
		{
			if (FlowEnum_CommonOpenClose.Open == ToggleType)
			{
				return $"移动平台:{TargetEventName} id{InstanceId} 添加到动态导航网格";
			}
			return $"移动平台:{TargetEventName} id{InstanceId} 移除出动态导航网格";
		}
	}
}
