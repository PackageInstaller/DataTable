using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Utils;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;
using GF2.FixedMath;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class DynamicCellReleasePoint : FilterAction
{
	public SharedSkillID SkillID;

	public SharedListOfGrid MoveGrids;

	public SharedListOfPropertyRole TargetList;

	[Tooltip("怪物级别 1:小怪 2:精英 3:Boss. 填写后优先以此级别的怪物做最大数量的生效范围统计, 若目标中不存在此级别怪物, 则无视此参数. 0:不启用")]
	public int EnemyLevel;

	public SharedUInt OutReleaseGrid;

	public SharedUInt OutMoveGrid;

	private readonly List<AKMOPIFGKBB> SkillTargets = new List<AKMOPIFGKBB>();

	public override TaskStatus OnUpdate()
	{
		KPMGCBPIFBH battleOwner = m_BattleOwner;
		if (battleOwner == null || SkillID.IsNone || OutReleaseGrid.IsNone || OutMoveGrid.IsNone)
		{
			return TaskStatus.Failure;
		}
		if (!battleOwner.CIDMEPDFGNC(out IKEHNJBMBPO AAKDAINNPBB))
		{
			return TaskStatus.Failure;
		}
		CGDNCFOLPIG cGDNCFOLPIG = AAKDAINNPBB.KDDGBCHFDKJ(SkillID.Value);
		if (cGDNCFOLPIG == null)
		{
			return TaskStatus.Failure;
		}
		List<Unique> foreachCache = GetForeachCache(TargetList);
		if (foreachCache.Count <= 0)
		{
			return TaskStatus.Failure;
		}
		List<Unique> list = null;
		if (EnemyLevel > 0)
		{
			List<Unique> list2 = new List<Unique>(foreachCache.Count);
			foreach (Unique item in foreachCache)
			{
				KPMGCBPIFBH kPMGCBPIFBH = mBattleField.IDHPIPJFOED.DNBBMBFIJIP(item);
				if (kPMGCBPIFBH != null && kPMGCBPIFBH.PBOPALFNLKK(out var LLHOLOLDGHL) && LLHOLOLDGHL == (uint)EnemyLevel)
				{
					list2.Add(item);
				}
			}
			if (list2.Count > 0)
			{
				list = list2;
			}
		}
		List<Unique> list3 = list ?? foreachCache;
		BattleBtUtils.FindTargetArguments inputArgs = new BattleBtUtils.FindTargetArguments
		{
			AbilityMould = cGDNCFOLPIG,
			GridMap = m_GridMap,
			Context = m_Context,
			CurrentPoint = battleOwner.BHHDFGNPJGE,
			SkillRangeShape = cGDNCFOLPIG.HIMNGKNIIBB()
		};
		List<NCNLJOAEJGK> result = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		List<uint> foreachCache2 = GetForeachCache(MoveGrids);
		uint value = 0u;
		uint value2 = 0u;
		int num = 0;
		int num2 = -1;
		foreach (uint item2 in foreachCache2)
		{
			NCNLJOAEJGK nCNLJOAEJGK = m_GridMap.EFNOKNLJFLE(item2);
			if (nCNLJOAEJGK == null)
			{
				continue;
			}
			result.Clear();
			BattleBtUtils.GetGridsInSkillRangeAndInBound(mBattleField, cGDNCFOLPIG, nCNLJOAEJGK, fix64.MEKONCAOKFG(0), ref result, (int)battleOwner.AENAHKGIEBP);
			inputArgs.CastData = new PFCALOHBMDJ(nCNLJOAEJGK, battleOwner.JJFJOECBHPM);
			inputArgs.MoveGridId = item2;
			foreach (NCNLJOAEJGK item3 in result)
			{
				inputArgs.BattleTarget = new AKMOPIFGKBB(item3.GPNEDNDNELJ, KJJGJOKJEMG.eGrid);
				BattleBtUtils.AbilityFindTarget(ref inputArgs, SkillTargets, null);
				int num3 = 0;
				foreach (AKMOPIFGKBB skillTarget in SkillTargets)
				{
					if (list3.Contains(skillTarget.LHDLJFHBFHA))
					{
						num3++;
					}
				}
				if (num3 > num || (num3 == num && result.Count > num2))
				{
					num = num3;
					num2 = result.Count;
					value = item2;
					value2 = item3.GPNEDNDNELJ;
				}
			}
		}
		result.Clear();
		global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(result);
		if (num <= 0)
		{
			return TaskStatus.Failure;
		}
		OutMoveGrid.Value = value;
		OutReleaseGrid.Value = value2;
		return TaskStatus.Success;
	}
}
