using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

internal class SelectorMostAppointBuffTarget : FilterPropertyRoleAction
{
	private struct RecordBuffDesc
	{
		public Unique RoleId;

		public int BuffTier;
	}

	public SharedListOfPropertyRole InputRoles;

	public SharedInt BuffId;

	public SharedBool SingleResult;

	public SharedListOfPropertyRole OutputRoles;

	[ThreadStatic]
	private static global::GBGBHFHOEKN<RecordBuffDesc> S_ResultsQueue;

	private static readonly Comparison<RecordBuffDesc> S_SortBuffComparison = (RecordBuffDesc lhs, RecordBuffDesc rhs) =>
	{
		if (lhs.BuffTier > rhs.BuffTier)
		{
			return 1;
		}
		return (lhs.BuffTier < rhs.BuffTier) ? (-1) : lhs.RoleId.CompareTo(rhs.RoleId);
	};

	public override TaskStatus OnUpdate()
	{
		if (S_ResultsQueue == null)
		{
			S_ResultsQueue = new global::GBGBHFHOEKN<RecordBuffDesc>(16, S_SortBuffComparison);
		}
		global::GBGBHFHOEKN<RecordBuffDesc> s_ResultsQueue = S_ResultsQueue;
		s_ResultsQueue.NIJCKENBIHJ();
		List<Unique> foreachCache = GetForeachCache(InputRoles);
		GetAndCache(ref OutputRoles, out var t);
		foreach (Unique item in foreachCache)
		{
			GetBattleObject(item).CIDMEPDFGNC(out PAHBFDAMEIH AAKDAINNPBB);
			EGIAOLOPOLM eGIAOLOPOLM = AAKDAINNPBB?.DGMNJDMNPKG(BuffId.Value);
			if (eGIAOLOPOLM != null && !eGIAOLOPOLM.LADOMFNPHAO && (s_ResultsQueue.PLOJGEPEHHL == 0 || eGIAOLOPOLM.NGPABPFGPOL >= s_ResultsQueue.ABAGPCLKKKO().BuffTier))
			{
				s_ResultsQueue.KGCAKNEOCGF(new RecordBuffDesc
				{
					RoleId = item,
					BuffTier = eGIAOLOPOLM.NGPABPFGPOL
				});
			}
		}
		if (s_ResultsQueue.PLOJGEPEHHL > 0)
		{
			if (SingleResult.Value)
			{
				OutputRoles.Value.Add(s_ResultsQueue.ABAGPCLKKKO().RoleId);
			}
			else
			{
				int buffTier = s_ResultsQueue.ABAGPCLKKKO().BuffTier;
				while (s_ResultsQueue.PLOJGEPEHHL > 0)
				{
					RecordBuffDesc recordBuffDesc = s_ResultsQueue.KMDEGGEEDPL();
					if (recordBuffDesc.BuffTier != buffTier)
					{
						break;
					}
					OutputRoles.Value.Add(recordBuffDesc.RoleId);
				}
			}
			s_ResultsQueue.NIJCKENBIHJ();
		}
		return ReturnAndGetResult(ref OutputRoles, t);
	}

	public SelectorMostAppointBuffTarget()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/) < /*Error near IL_0003: ldloc 53 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
