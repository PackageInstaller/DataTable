using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Client.Flows;

[Name("检查交互范围内阵营变化", 0)]
[Category("服务端/关卡trigger/交互物")]
public class Flow_Condition_TeamInBoundaryChange : Flow_Condition_Base
{
	[ParadoxNotion.Design.Header("InteractInstance表ID， -1为不指定")]
	[SerializeField]
	public int InstanceId = -1;

	[ParadoxNotion.Design.Header("检查类型")]
	[SerializeField]
	public TeamInBoundaryChangeType CheckTeamType = TeamInBoundaryChangeType.BothPlayerAndMonster;

	[ParadoxNotion.Design.Header("交互状态ID， 负数为不判断状态")]
	[SerializeField]
	public int HandleStateId = -1;

	public override string name
	{
		get
		{
			if (-1 == HandleStateId)
			{
				return $"检查范围内阵营{CheckTeamType} \n交互物:{CheckEventName} id{InstanceId}";
			}
			return $"检查范围内阵营{CheckTeamType}且当前状态为{HandleStateId} \n交互物:{CheckEventName} id{InstanceId}";
		}
	}
}
