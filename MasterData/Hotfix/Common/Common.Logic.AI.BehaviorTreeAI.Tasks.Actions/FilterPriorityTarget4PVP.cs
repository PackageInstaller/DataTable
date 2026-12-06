using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class FilterPriorityTarget4PVP : FilterAction
{
	public SharedListOfPropertyRole InputTargets;

	public SharedListOfPropertyRole OutputTargets;

	private readonly List<Unique> OtherRole = new List<Unique>(16);

	public override TaskStatus OnUpdate()
	{
		if (OutputTargets.IsNone)
		{
			return TaskStatus.Failure;
		}
		OtherRole.Clear();
		List<Unique> foreachCache = GetForeachCache(InputTargets);
		GetAndCache(ref OutputTargets, out var t);
		foreach (Unique item in foreachCache)
		{
			KPMGCBPIFBH battleObject = GetBattleObject(item);
			if (battleObject != null)
			{
				if (battleObject.OCKGAKBIJOF<DIPMLPIPPPL>())
				{
					OutputTargets.Value.Add(item);
				}
				else
				{
					OtherRole.Add(item);
				}
			}
		}
		if (OutputTargets.Value.Count <= 0)
		{
			OutputTargets.Value.AddRange(OtherRole);
		}
		return ReturnAndGetResult(ref OutputTargets, t);
	}
}
