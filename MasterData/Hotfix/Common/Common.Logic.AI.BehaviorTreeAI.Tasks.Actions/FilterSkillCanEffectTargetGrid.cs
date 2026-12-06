using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Utils;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;
using GF2.FixedMath;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class FilterSkillCanEffectTargetGrid : FilterAction
{
	public SharedListOfPropertyRole InputSkillRole;

	public SharedListOfGrid InputSkillGrid;

	public bool OnlyFullDamage;

	public SharedListOfGrid InputGrid;

	public SharedSkillID m_SkillID;

	public SharedListOfGrid Output;

	private readonly List<AKMOPIFGKBB> SkillTargets = new List<AKMOPIFGKBB>();

	private readonly List<COPEJOGGFMH> EffectSettlementCache = new List<COPEJOGGFMH>();

	public override TaskStatus OnUpdate()
	{
		m_BattleOwner.CIDMEPDFGNC(out IKEHNJBMBPO AAKDAINNPBB);
		CGDNCFOLPIG cGDNCFOLPIG = AAKDAINNPBB?.KDDGBCHFDKJ(m_SkillID.Value);
		if (cGDNCFOLPIG == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"{FriendlyName} can't found skill {m_SkillID.Value}");
			return TaskStatus.Failure;
		}
		if (!cGDNCFOLPIG.ECEIJDOKKNF())
		{
			return TaskStatus.Failure;
		}
		List<NCNLJOAEJGK> result = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		List<uint> foreachCache = GetForeachCache(InputGrid);
		GetAndCache(ref Output, out var t);
		Output.Value.Clear();
		if (!InputSkillRole.IsNone)
		{
			BattleBtUtils.FindTargetArguments inputArgs = new BattleBtUtils.FindTargetArguments
			{
				AbilityMould = cGDNCFOLPIG,
				GridMap = m_GridMap,
				Context = m_Context,
				CurrentPoint = m_BattleOwner.BHHDFGNPJGE,
				SkillRangeShape = cGDNCFOLPIG.HIMNGKNIIBB()
			};
			foreach (Unique item in InputSkillRole.Value)
			{
				KPMGCBPIFBH battleObject = GetBattleObject(item);
				if (battleObject == null)
				{
					continue;
				}
				inputArgs.TargetObject = battleObject;
				inputArgs.BattleTarget = new AKMOPIFGKBB(battleObject);
				foreach (uint item2 in foreachCache)
				{
					NCNLJOAEJGK nCNLJOAEJGK = m_GridMap.EFNOKNLJFLE(item2);
					NCNLJOAEJGK nBFCCOJHGKC = ((battleObject != m_BattleOwner) ? battleObject.BHHDFGNPJGE : nCNLJOAEJGK);
					if (cGDNCFOLPIG.OHJJNCNJCCN.AHMOMJHBDLN)
					{
						result.Clear();
						BattleBtUtils.GetGridsInSkillRangeAndInBound(mBattleField, cGDNCFOLPIG, nCNLJOAEJGK, fix64.Zero, ref result, 1, ignoreLayer: false);
						foreach (NCNLJOAEJGK item3 in result)
						{
							inputArgs.CastData = new PFCALOHBMDJ(nCNLJOAEJGK, m_BattleOwner.JJFJOECBHPM);
							inputArgs.MoveGridId = item2;
							inputArgs.BattleTarget = new AKMOPIFGKBB(item3);
							mBattleField.CPDNCBEBIHJ.FDNDLGGADNM(EffectSettlementCache);
							BattleBtUtils.AbilityFindTarget(ref inputArgs, SkillTargets, EffectSettlementCache);
							if (CheckAttackTarget(battleObject, item2))
							{
								break;
							}
						}
					}
					else if (cGDNCFOLPIG.NPIDAGJAJMK(m_Context, battleObject, nBFCCOJHGKC, nCNLJOAEJGK, m_BattleOwner.BHHDFGNPJGE, IJGGILFGDLH.Ignore))
					{
						inputArgs.CastData = new PFCALOHBMDJ(nCNLJOAEJGK, m_BattleOwner.JJFJOECBHPM);
						inputArgs.MoveGridId = item2;
						mBattleField.CPDNCBEBIHJ.FDNDLGGADNM(EffectSettlementCache);
						BattleBtUtils.AbilityFindTarget(ref inputArgs, SkillTargets, EffectSettlementCache);
						CheckAttackTarget(battleObject, item2);
					}
				}
			}
		}
		JNIOMFNJBID.EJCOJJOOHFG(result);
		return ReturnAndGetResult(ref Output, t);
	}

	private bool CheckAttackTarget(KPMGCBPIFBH targetRole, uint moveGridId)
	{
		if (SkillTargets.Contains(new AKMOPIFGKBB(targetRole)) || SkillTargets.Contains(new AKMOPIFGKBB(targetRole.BHHDFGNPJGE)))
		{
			if (!OnlyFullDamage)
			{
				Output.Value.Add(moveGridId);
				return true;
			}
			foreach (COPEJOGGFMH item in EffectSettlementCache)
			{
				if (item.NLCEOGLCJCH == PJMGLJMCBAL.Hurt && item is DCFHAJBMBJA { DOIKNOJGGDL: not 0, BCPFMOJMIKE: 0 })
				{
					Output.Value.Add(moveGridId);
					return true;
				}
			}
		}
		return false;
	}
}
