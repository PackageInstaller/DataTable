using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class ActionAddList : BattleAction
{
	public List<SharedListOfPropertyRole> AddRoles;

	public List<SharedListOfGrid> AddGrids;

	public List<SharedListOfSkill> AddSkills;

	public SharedListOfPropertyRole sumRole;

	public SharedListOfGrid sumGrid;

	public SharedListOfSkill sumSkill;

	public override TaskStatus OnUpdate()
	{
		List<Unique> list = global::CBJBMMNFNCJ<List<Unique>>.BPNNBLKPKGL();
		List<uint> list2 = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		int num = (int)(0u | (OnSum(AddRoles, sumRole, list) ? 1u : 0u) | (OnSum(AddGrids, sumGrid, list2) ? 1u : 0u)) | (OnSum(AddSkills, sumSkill, list2) ? 1 : 0);
		global::CBJBMMNFNCJ<List<Unique>>.ReleaseGlobal(list);
		global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list2);
		if (num == 0)
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Success;
	}

	private static bool OnSum<T1, T2>(List<T1> listShared, T1 sumResult, List<T2> resultCache) where T1 : SharedVariable<List<T2>>
	{
		if (listShared.Count <= 0 || sumResult.Value == null)
		{
			return false;
		}
		resultCache.Clear();
		foreach (T1 item in listShared)
		{
			if (item.Value == null)
			{
				continue;
			}
			foreach (T2 item2 in item.Value)
			{
				if (!resultCache.Contains(item2))
				{
					resultCache.Add(item2);
				}
			}
		}
		if (resultCache.Count > 0)
		{
			sumResult.Value.Clear();
			sumResult.Value.AddRange(resultCache);
		}
		return resultCache.Count > 0;
	}
}
