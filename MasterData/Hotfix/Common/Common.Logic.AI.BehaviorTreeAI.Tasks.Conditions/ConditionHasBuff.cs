using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Conditions;

[TaskCategory("BattleOnly/Condition")]
internal class ConditionHasBuff : BattleCondition
{
	public SharedInt BuffId;

	public SharedInt BuffTierFloor = 1;

	public SharedInt BuffTierLimit = 99999;

	public override TaskStatus OnUpdate()
	{
		int value = BuffTierFloor.Value;
		int value2 = BuffTierLimit.Value;
		m_BattleOwner.CIDMEPDFGNC(out PAHBFDAMEIH AAKDAINNPBB);
		if (!BuffId.IsNone && AAKDAINNPBB != null && AAKDAINNPBB.ELGKOHNMLAJ(BuffId.Value, out var OCHPJOOGPJG) && !OCHPJOOGPJG.LADOMFNPHAO && OCHPJOOGPJG.NGPABPFGPOL >= value && OCHPJOOGPJG.NGPABPFGPOL <= value2)
		{
			return TaskStatus.Success;
		}
		return TaskStatus.Failure;
	}
}
