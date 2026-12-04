using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查AI切换阶段", 0)]
[Category("关卡Trigger/怪物")]
public class Flow_Condition_CheckAiPhase : Flow_Condition_Base
{
	[Header("MonsterInstance表ID， -1为不指定")]
	public int InstanceId = -1;

	[Header("阶段ID， -1为任意切换阶段")]
	public int PhaseId = -1;

	public override string name
	{
		get
		{
			if (-1 == PhaseId)
			{
				return $"检查AI发生任意切换阶段 \n怪物:{CheckEventName} id{InstanceId}";
			}
			return $"检查AI切换阶段至 {PhaseId} \n怪物:{CheckEventName} id{InstanceId}";
		}
	}
}
