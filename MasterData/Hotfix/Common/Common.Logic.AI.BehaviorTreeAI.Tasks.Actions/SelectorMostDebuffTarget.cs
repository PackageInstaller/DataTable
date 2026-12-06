using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

internal class SelectorMostDebuffTarget : FilterPropertyRoleAction
{
	private struct DebugObjectInfo
	{
		public Unique RoleId;

		public int DebuffCount;
	}

	public SharedListOfPropertyRole InputRoles;

	public uint TestBuffTag = 2u;

	public SharedBool SingleResult;

	public SharedListOfPropertyRole OutputRoles;

	[ThreadStatic]
	private static global::GBGBHFHOEKN<DebugObjectInfo> ResultsPQueue;

	private static readonly Comparison<DebugObjectInfo> S_SortBuffComparison = (DebugObjectInfo lhs, DebugObjectInfo rhs) =>
	{
		if (lhs.DebuffCount > rhs.DebuffCount)
		{
			return 1;
		}
		return (lhs.DebuffCount < rhs.DebuffCount) ? (-1) : lhs.RoleId.CompareTo(rhs.RoleId);
	};

	public override TaskStatus OnUpdate()
	{
		if (ResultsPQueue == null)
		{
			ResultsPQueue = new global::GBGBHFHOEKN<DebugObjectInfo>(16, S_SortBuffComparison);
		}
		List<Unique> foreachCache = GetForeachCache(InputRoles);
		GetAndCache(ref OutputRoles, out var t);
		global::GBGBHFHOEKN<DebugObjectInfo> resultsPQueue = ResultsPQueue;
		resultsPQueue.NIJCKENBIHJ();
		foreach (Unique item in foreachCache)
		{
			KPMGCBPIFBH battleObject = GetBattleObject(item);
			if (battleObject == null || !battleObject.CIDMEPDFGNC(out PAHBFDAMEIH AAKDAINNPBB))
			{
				continue;
			}
			int num = 0;
			foreach (EGIAOLOPOLM item2 in AAKDAINNPBB.DIKIAIPKKEG)
			{
				if (!item2.LADOMFNPHAO && (item2.OOFNHKBPKHK.NFFKJPBFJEF & TestBuffTag) != 0L)
				{
					num++;
				}
			}
			if (num > 0 && (resultsPQueue.PLOJGEPEHHL <= 0 || num >= resultsPQueue.ABAGPCLKKKO().DebuffCount))
			{
				resultsPQueue.KGCAKNEOCGF(new DebugObjectInfo
				{
					RoleId = item,
					DebuffCount = num
				});
			}
		}
		if (resultsPQueue.PLOJGEPEHHL > 0)
		{
			if (SingleResult.Value)
			{
				OutputRoles.Value.Add(resultsPQueue.ABAGPCLKKKO().RoleId);
			}
			else
			{
				int debuffCount = resultsPQueue.ABAGPCLKKKO().DebuffCount;
				while (resultsPQueue.PLOJGEPEHHL > 0)
				{
					DebugObjectInfo debugObjectInfo = resultsPQueue.KMDEGGEEDPL();
					if (debugObjectInfo.DebuffCount != debuffCount)
					{
						break;
					}
					OutputRoles.Value.Add(debugObjectInfo.RoleId);
				}
			}
			resultsPQueue.NIJCKENBIHJ();
		}
		return ReturnAndGetResult(ref OutputRoles, t);
	}
}
