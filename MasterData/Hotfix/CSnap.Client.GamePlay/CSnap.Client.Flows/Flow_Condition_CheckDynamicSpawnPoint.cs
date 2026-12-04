using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查动态出生点", 0)]
[Category("关卡Trigger")]
public class Flow_Condition_CheckDynamicSpawnPoint : Flow_Condition_Base
{
	[Header("队伍ID")]
	public int TeamGroupId = 1;

	[Header("动态出生点批次")]
	public int DynamicIndex = 1;

	[Header("监听开启或关闭")]
	public FlowEnum_CommonOpenClose OpenClose = FlowEnum_CommonOpenClose.Open;

	public override string name
	{
		get
		{
			if (FlowEnum_CommonOpenClose.Open == OpenClose)
			{
				return $"监听队伍【{TeamGroupId}】动态出生点【{DynamicIndex}】开启";
			}
			return $"监听队伍【{TeamGroupId}】动态出生点【{DynamicIndex}】关闭";
		}
	}
}
