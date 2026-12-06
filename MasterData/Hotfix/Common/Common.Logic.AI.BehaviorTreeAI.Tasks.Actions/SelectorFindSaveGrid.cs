using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Utils;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class SelectorFindSaveGrid : FilterGridAction
{
	public int HalfCoverScope = 1;

	public int HighCoverScope = 1;

	public SharedListOfGrid Input;

	public SharedBool SingleResult;

	public SharedListOfGrid Output;

	public override TaskStatus OnUpdate()
	{
		TaskStatus taskStatus = base.OnUpdate();
		if (taskStatus != TaskStatus.Success)
		{
			return taskStatus;
		}
		List<uint> foreachCache = GetForeachCache(Input);
		int baseValue = int.MinValue;
		GetAndCache(ref Output, out var t);
		Output.Value.Clear();
		List<EKCFANBOHEA> list = global::CBJBMMNFNCJ<List<EKCFANBOHEA>>.BPNNBLKPKGL();
		int currentDistance = int.MaxValue;
		foreach (uint item in foreachCache)
		{
			int num = 0;
			foreach (KPMGCBPIFBH item2 in m_AIDecideStaticCache.JAEPKKLOMPN)
			{
				NCNLJOAEJGK attacker = item2.BHHDFGNPJGE;
				list.Clear();
				BattleBtUtils.GetShieldAndDefend(m_GridMap, m_CoverQuery, m_GridMap.EFNOKNLJFLE(item), attacker, list);
				foreach (EKCFANBOHEA item3 in list)
				{
					if (item3.MAOAIACCANA)
					{
						num = ((!item3.COOBGELKIEI) ? (num + HalfCoverScope) : (num + HighCoverScope));
					}
				}
			}
			if (num > 0)
			{
				TryCompareAddToOutput(ref baseValue, num, CompareMode.Great, ref currentDistance, DistanceMode.Path, CompareMode.Less, Output, m_BattleOwner.BHHDFGNPJGE.GPNEDNDNELJ, item, SingleResult);
			}
		}
		global::CBJBMMNFNCJ<List<EKCFANBOHEA>>.ReleaseGlobal(list);
		return ReturnAndGetResult(ref Output, t);
	}
}
