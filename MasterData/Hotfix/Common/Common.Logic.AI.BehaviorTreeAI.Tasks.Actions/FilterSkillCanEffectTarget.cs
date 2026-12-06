using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Utils;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class FilterSkillCanEffectTarget : FilterPropertyRoleAction
{
	public SharedSkillID SkillID;

	public SharedListOfPropertyRole InputSkillRole;

	public SharedListOfGrid InputMoveGrid;

	public bool OnlyFullDamage;

	public SharedListOfPropertyRole Output;

	private readonly Func<KPMGCBPIFBH, bool> CachePredicate;

	private readonly List<AKMOPIFGKBB> SkillTargets = new List<AKMOPIFGKBB>();

	private readonly List<COPEJOGGFMH> EffectSettlementCache = new List<COPEJOGGFMH>();

	public FilterSkillCanEffectTarget()
	{
		CachePredicate = (KPMGCBPIFBH s) => m_BattleOwner.JLDGECCJPBH(s);
	}

	public override TaskStatus OnUpdate()
	{
		m_BattleOwner.CIDMEPDFGNC(out IKEHNJBMBPO AAKDAINNPBB);
		CGDNCFOLPIG cGDNCFOLPIG = AAKDAINNPBB?.KDDGBCHFDKJ(SkillID.Value);
		if (cGDNCFOLPIG == null)
		{
			NKPCJIMOOLG.GNFCOGGNDKE($"AiSystem {FriendlyName} can't found skill {SkillID.Value}");
			return TaskStatus.Failure;
		}
		List<uint> foreachCache = GetForeachCache(InputMoveGrid);
		GetAndCache(ref Output, out var t);
		Output.Value.Clear();
		List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		List<Unique> foreachCache2 = GetForeachCache(InputSkillRole, CachePredicate);
		if (cGDNCFOLPIG.OHJJNCNJCCN.PPILGABAILJ)
		{
			BattleBtUtils.FindTargetArguments inputArgs = new BattleBtUtils.FindTargetArguments
			{
				AbilityMould = cGDNCFOLPIG,
				GridMap = m_GridMap,
				Context = m_Context,
				CurrentPoint = m_BattleOwner.BHHDFGNPJGE,
				SkillRangeShape = cGDNCFOLPIG.HIMNGKNIIBB()
			};
			foreach (Unique item in foreachCache2)
			{
				KPMGCBPIFBH battleObject = GetBattleObject(item);
				if (battleObject == null || battleObject.LADOMFNPHAO)
				{
					continue;
				}
				inputArgs.TargetObject = battleObject;
				inputArgs.BattleTarget = new AKMOPIFGKBB(battleObject);
				foreach (uint item2 in foreachCache)
				{
					NCNLJOAEJGK nCNLJOAEJGK = m_GridMap.EFNOKNLJFLE(item2);
					NCNLJOAEJGK nBFCCOJHGKC = ((battleObject != m_BattleOwner) ? battleObject.BHHDFGNPJGE : nCNLJOAEJGK);
					if (!cGDNCFOLPIG.NPIDAGJAJMK(m_Context, battleObject, nBFCCOJHGKC, m_GridMap.EFNOKNLJFLE(item2), m_BattleOwner.BHHDFGNPJGE))
					{
						continue;
					}
					inputArgs.CastData = new PFCALOHBMDJ(nCNLJOAEJGK, m_BattleOwner.JJFJOECBHPM);
					inputArgs.MoveGridId = item2;
					mBattleField.CPDNCBEBIHJ.FDNDLGGADNM(EffectSettlementCache);
					BattleBtUtils.AbilityFindTarget(ref inputArgs, SkillTargets, EffectSettlementCache);
					if (!SkillTargets.Contains(new AKMOPIFGKBB(battleObject)) && !SkillTargets.Contains(new AKMOPIFGKBB(battleObject.BHHDFGNPJGE)))
					{
						continue;
					}
					if (!OnlyFullDamage)
					{
						Output.Value.Add(item);
						break;
					}
					bool flag = false;
					foreach (COPEJOGGFMH item3 in EffectSettlementCache)
					{
						if (item3.NLCEOGLCJCH == PJMGLJMCBAL.Hurt && item3 is DCFHAJBMBJA { BCPFMOJMIKE: 0 })
						{
							Output.Value.Add(item);
							flag = true;
							break;
						}
					}
					if (flag)
					{
						break;
					}
				}
			}
		}
		list.Clear();
		mBattleField.CPDNCBEBIHJ.FDNDLGGADNM(EffectSettlementCache);
		return ReturnAndGetResult(ref Output, t);
	}
}
