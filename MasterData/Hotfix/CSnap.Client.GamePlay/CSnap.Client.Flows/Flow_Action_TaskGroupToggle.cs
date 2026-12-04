using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("任务组开关", 0)]
[Category("关卡Action/任务")]
public class Flow_Action_TaskGroupToggle : Flow_Action_Base
{
	[Header("任务组ID")]
	public int GroupId = -1;

	[Header("触发操作")]
	public FlowEnum_CommonOpenClose ToggleType = FlowEnum_CommonOpenClose.Open;

	public override string name
	{
		get
		{
			if (FlowEnum_CommonOpenClose.Open == ToggleType)
			{
				return $"开启任务组 {GroupId}";
			}
			return $"关闭任务组 {GroupId}";
		}
	}
}
