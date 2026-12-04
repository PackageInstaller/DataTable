using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("占点归属变化触发", 0)]
[Category("交互物自身Trigger")]
public class Flow_Condition_OccupyOwnerChange : Flow_Condition_Base
{
	[Header("队伍id")]
	public ETeam TeamId;

	public override string name => $"占点归属变化触发 监听：{TeamId}";
}
