using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Utils;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;
using GF2.FixedMath;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class FilterAOESkillMostTargetGrid : FilterAction
{
	public SharedListOfPropertyRole InputRole;

	public SharedSkillID InputSkill;

	public SharedBool SingleResult;

	public SharedListOfGrid OutputGrid;

	private readonly List<AKMOPIFGKBB> SkillTargets = new List<AKMOPIFGKBB>();

	public override TaskStatus OnUpdate()
	{
		m_BattleOwner.CIDMEPDFGNC(out IKEHNJBMBPO AAKDAINNPBB);
		CGDNCFOLPIG cGDNCFOLPIG = AAKDAINNPBB?.KDDGBCHFDKJ(InputSkill.Value);
		if (cGDNCFOLPIG == null)
		{
			return TaskStatus.Failure;
		}
		List<NCNLJOAEJGK> result = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		List<Unique> foreachCache = GetForeachCache(InputRole);
		if (!cGDNCFOLPIG.OHJJNCNJCCN.PHOIOIIFILL)
		{
			throw new Exception("FilterAOESkillMostTargetGrid only for PointSelectSkill");
		}
		int baseValue = int.MinValue;
		int currentDistance = int.MaxValue;
		BattleBtUtils.FindTargetArguments inputArgs = new BattleBtUtils.FindTargetArguments
		{
			AbilityMould = cGDNCFOLPIG,
			GridMap = m_GridMap,
			Context = m_Context,
			CurrentPoint = m_BattleOwner.BHHDFGNPJGE,
			SkillRangeShape = cGDNCFOLPIG.HIMNGKNIIBB()
		};
		foreach (NCNLJOAEJGK item in m_AIDecideStaticCache.OPNELKGHPMJ)
		{
			result.Clear();
			BattleBtUtils.GetGridsInSkillRangeAndInBound(mBattleField, cGDNCFOLPIG, item, fix64.MEKONCAOKFG(0), ref result, (int)m_BattleOwner.AENAHKGIEBP);
			inputArgs.CastData = new PFCALOHBMDJ(item, m_BattleOwner.JJFJOECBHPM);
			foreach (NCNLJOAEJGK item2 in result)
			{
				inputArgs.BattleTarget = new AKMOPIFGKBB(item2.GPNEDNDNELJ, KJJGJOKJEMG.eGrid);
				BattleBtUtils.AbilityFindTarget(ref inputArgs, SkillTargets, null);
				int num = 0;
				foreach (AKMOPIFGKBB skillTarget in SkillTargets)
				{
					if (foreachCache.Contains(skillTarget.LHDLJFHBFHA))
					{
						num++;
					}
				}
				if (num > 0)
				{
					TryCompareAddToOutput(ref baseValue, num, CompareMode.Great, ref currentDistance, DistanceMode.Linear, CompareMode.Less, OutputGrid, item.GPNEDNDNELJ, item2.GPNEDNDNELJ, SingleResult);
				}
			}
		}
		result.Clear();
		global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(result);
		return TaskStatus.Success;
	}
}
