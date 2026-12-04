using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("自身范围内阵营变化", 0)]
[Category("服务端/交互物/交互物自身Trigger")]
public class Flow_Condition_TeamInBoundaryChangeSelf : Flow_Condition_Base
{
	[Header("检查类型")]
	public TeamInBoundaryChangeType CheckTeamType = TeamInBoundaryChangeType.BothPlayerAndMonster;

	[Header("交互状态ID， 负数为不判断状态")]
	public int HandleStateId = -1;

	public override string name
	{
		get
		{
			if (-1 == HandleStateId)
			{
				return $"检查范围内阵营{CheckTeamType}";
			}
			return $"检查范围内阵营{CheckTeamType}且当前状态为{HandleStateId}";
		}
	}
}
