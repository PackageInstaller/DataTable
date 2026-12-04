using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查交互范围内玩家队伍变化", 0)]
[Category("关卡Trigger/交互物")]
public class Flow_Condition_PlayerTeamInBoundaryChange : Flow_Condition_Base
{
	[Header("InteractInstance表ID， -1为不指定")]
	public int InstanceId = -1;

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
				return $"检查范围内没有玩家 \n交互物:{CheckEventName} id{InstanceId}";
			}
			if (-1 == HandleStateId)
			{
				return $"检查范围内只有队伍【{TeamId}】 \n交互物:{CheckEventName} id{InstanceId}";
			}
			return $"检查范围内只有队伍【{TeamId}】且交互状态为【{HandleStateId}】 \n交互物:{CheckEventName} id{InstanceId}";
		}
	}
}
