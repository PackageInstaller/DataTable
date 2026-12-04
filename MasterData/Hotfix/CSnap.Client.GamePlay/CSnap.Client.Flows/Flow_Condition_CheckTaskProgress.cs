using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查任务进度", 0)]
[Category("关卡Trigger/任务")]
public class Flow_Condition_CheckTaskProgress : Flow_Condition_Base
{
	[Header("要检查的任务ID")]
	public long MissionID;

	[Header("进度千分比")]
	public int MissionProgress = 1000;

	public override string name => $"检查任务 {MissionID} 进度超过 {(float)MissionProgress * 0.1f}%";

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		OnChangedTips = AddFlowOutput("触发提示", "Tips");
	}
}
