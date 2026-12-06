using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class SelectorFindHasBuffTarget : FilterPropertyRoleAction
{
	public SharedInt BuffID;

	public SharedListOfPropertyRole Input;

	public SharedBool SingleResult;

	public SharedInt BuffTierFloor = 1;

	public SharedInt BuffTierLimit = 99999;

	public SharedListOfPropertyRole Output;

	public override TaskStatus OnUpdate()
	{
		TaskStatus taskStatus = base.OnUpdate();
		if (taskStatus != TaskStatus.Success)
		{
			return taskStatus;
		}
		List<Unique> foreachCache = GetForeachCache(Input);
		int baseValue = int.MinValue;
		int currentDistance = 0;
		int value = BuffTierFloor.Value;
		int value2 = BuffTierLimit.Value;
		GetAndCache(ref Output, out var t);
		Output.Value.Clear();
		foreach (Unique item in foreachCache)
		{
			KPMGCBPIFBH battleObject = GetBattleObject(item);
			if (battleObject != null && battleObject.CIDMEPDFGNC(out PAHBFDAMEIH AAKDAINNPBB))
			{
				EGIAOLOPOLM eGIAOLOPOLM = AAKDAINNPBB.DGMNJDMNPKG(BuffID.Value);
				if (eGIAOLOPOLM != null && !eGIAOLOPOLM.LADOMFNPHAO && eGIAOLOPOLM.NGPABPFGPOL >= value && eGIAOLOPOLM.NGPABPFGPOL <= value2)
				{
					TryCompareAddToOutput(ref baseValue, eGIAOLOPOLM.NGPABPFGPOL, CompareMode.Great, ref currentDistance, DistanceMode.Linear, CompareMode.Less, Output, item, m_BattleOwner.BHHDFGNPJGE.GPNEDNDNELJ, battleObject.BHHDFGNPJGE.GPNEDNDNELJ, SingleResult);
				}
			}
		}
		return ReturnAndGetResult(ref Output, t);
	}
}
