using System.Collections.Generic;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查交互范围内单位数量", 0)]
[Category("服务端/关卡trigger/交互物")]
public class Flow_Condition_CheckInteractBoundaryNum : Flow_Condition_Base
{
	[Header("InteractInstance表ID， -1为不指定")]
	public int InstanceId = -1;

	[Header("阵营类型")]
	public FlowEnum_CommonTeamType CheckTeamType = FlowEnum_CommonTeamType.Player;

	[Header("比较数量")]
	public int CheckNum = 1;

	[Header("比较方式")]
	public Flow_Condition_CommonCompareType CompareType;

	[Header("筛选怪物ID，不填为不筛选(阵营类型为怪物时生效)")]
	public List<int> MonsterIdList;

	[Header("筛选怪物种族(阵营类型为怪物时生效)")]
	public FlowEnum_CheckMonsterRaceType MonsterRace;

	public override string name
	{
		get
		{
			if (CheckTeamType == FlowEnum_CommonTeamType.Player)
			{
				return $"检查范围内玩家数量 {CompareType} {CheckTeamType} \n交互物:{CheckEventName} id{InstanceId}";
			}
			if (CheckTeamType == FlowEnum_CommonTeamType.Monster)
			{
				return $"检查范围内怪物数量 {CompareType} {CheckTeamType} \n交互物:{CheckEventName} id{InstanceId}";
			}
			return $"检查范围内其他单位数量 {CompareType} {CheckTeamType} \n交互物:{CheckEventName} id{InstanceId}";
		}
	}

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		OnChangedTips = AddFlowOutput("触发提示", "Tips");
	}
}
