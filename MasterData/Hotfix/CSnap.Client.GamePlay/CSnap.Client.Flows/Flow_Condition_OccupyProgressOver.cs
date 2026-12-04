using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("占点进度超过阈值触发", 0)]
[Category("交互物自身Trigger")]
public class Flow_Condition_OccupyProgressOver : Flow_Condition_Base
{
	[Header("队伍id")]
	public ETeam TeamId;

	[Header("监听进度值百分比，区间[0-1]")]
	public float Progress;

	public override string name => $"队伍{TeamId}占点进度超过{Progress * 100f}%阈值触发";
}
