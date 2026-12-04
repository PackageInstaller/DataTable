using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("自身范围内玩家队伍变化", 0)]
[Category("交互物自身Trigger")]
public class Flow_Condition_PlayerTeamInBoundaryChangeSelf : Flow_Condition_Base
{
	[Header("玩家队伍ID，-1为没有玩家")]
	public int TeamId = -1;

	[Header("交互状态ID， 负数为不判断状态")]
	public int HandleStateId = -1;

	public override string name
	{
		get
		{
			if (-1 == TeamId)
			{
				return "检查范围内没有玩家";
			}
			if (-1 == HandleStateId)
			{
				return $"检查范围内只有队伍【{TeamId}】";
			}
			return $"检查范围内只有队伍【{TeamId}】且交互状态为【{HandleStateId}】 ";
		}
	}
}
