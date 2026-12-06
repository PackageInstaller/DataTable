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
internal class FilterSkillEffectTargetGrid : FilterGridAction
{
	public SharedListOfGrid InputGrid;

	public SharedSkillID InputSkill;

	public SharedBool SingleResult;

	public SharedListOfPropertyRole InputRole;

	public SharedListOfGrid Output;

	public SharedUInt OutputEffectCount;

	private readonly List<AKMOPIFGKBB> SkillTargets = new List<AKMOPIFGKBB>();

	private BGNNJEKBEJL m_BattlefieldInfoSystem
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: ldarg 2 (out-of-bounds)*/;
			/*Error near IL_0003: Read out of bounds.*/;
		}
	}

	public override TaskStatus OnUpdate()
	{
		if (!InputGrid.IsNone && InputGrid.Value.Count > 1)
		{
			throw new Exception("InputGrid.Value.Count > 1");
		}
		m_BattleOwner.CIDMEPDFGNC(out IKEHNJBMBPO AAKDAINNPBB);
		CGDNCFOLPIG cGDNCFOLPIG = AAKDAINNPBB?.KDDGBCHFDKJ(InputSkill.Value);
		if (cGDNCFOLPIG == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"SkillId:{InputSkill.Value} 钱包：节点技能不是角色身上技能，去杀了配技能的人");
			return TaskStatus.Failure;
		}
		global::PPJPCMMKKCL<uint> pPJPCMMKKCL = global::CBJBMMNFNCJ<global::PPJPCMMKKCL<uint>>.BPNNBLKPKGL();
		List<NCNLJOAEJGK> result = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		uint num;
		int occupySize;
		if (!InputGrid.IsNone && InputGrid.Value.Count > 0)
		{
			num = InputGrid.Value.get_Item(0);
			long hHAILJJOAMP = m_BattlefieldInfoSystem.HIHGMJKGBID(num);
			occupySize = (int)(GetBattleObject(Unique.MEKONCAOKFG(hHAILJJOAMP))?.AENAHKGIEBP ?? 0);
		}
		else
		{
			num = m_BattleOwner.BHHDFGNPJGE.GPNEDNDNELJ;
			occupySize = (int)m_BattleOwner.AENAHKGIEBP;
		}
		result.Clear();
		NCNLJOAEJGK center = m_GridMap.EFNOKNLJFLE(num);
		BattleBtUtils.GetGridsInSkillRangeAndInBound(mBattleField, cGDNCFOLPIG, center, fix64.MEKONCAOKFG(0), ref result, occupySize);
		foreach (NCNLJOAEJGK item in result)
		{
			pPJPCMMKKCL.Add(item.GPNEDNDNELJ);
		}
		result.Clear();
		global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(result);
		NCNLJOAEJGK nCNLJOAEJGK = m_GridMap.EFNOKNLJFLE(num);
		bool flag = cGDNCFOLPIG.OHJJNCNJCCN.PHOIOIIFILL;
		int baseValue = int.MinValue;
		List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		list.Clear();
		int currentDistance = int.MaxValue;
		BattleBtUtils.FindTargetArguments inputArgs = new BattleBtUtils.FindTargetArguments
		{
			AbilityMould = cGDNCFOLPIG,
			GridMap = m_GridMap,
			Context = m_Context,
			CurrentPoint = m_BattleOwner.BHHDFGNPJGE,
			SkillRangeShape = cGDNCFOLPIG.HIMNGKNIIBB()
		};
		foreach (uint item2 in pPJPCMMKKCL)
		{
			NCNLJOAEJGK nCNLJOAEJGK2 = null;
			AKMOPIFGKBB battleTarget = default;
			list.Clear();
			if (!flag)
			{
				long num2 = m_BattlefieldInfoSystem.HIHGMJKGBID(item2);
				KPMGCBPIFBH battleObject = GetBattleObject(Unique.MEKONCAOKFG(num2));
				if (num2 != 0L)
				{
					OEOECJDKKGM.NLIHLIECCCH((battleObject == m_BattleOwner) ? nCNLJOAEJGK : battleObject.BHHDFGNPJGE, battleObject.AENAHKGIEBP, list);
					nCNLJOAEJGK2 = CNCNIMPHOAM.KPKBENKAJMD(PPGAIENCJIM: new PFCALOHBMDJ(nCNLJOAEJGK, m_BattleOwner.JJFJOECBHPM), MCFCFONAKIL: m_GridMap, IODBNOAGLBD: m_CoverQuery, OLHBNJPIPKA: m_BattlefieldInfoSystem, FHPLCOOECLF: mBattleField.IDHPIPJFOED.HOGCGOBDGCH, BGOJHGOKJKD: list, PGOMGCJDPLJ: battleObject.JJFJOECBHPM, LKALAAJENMF: cGDNCFOLPIG.OHJJNCNJCCN, LKJLCHBAMMH: m_BattleOwner.BHHDFGNPJGE, CELNJEOPKKL: cGDNCFOLPIG.HIMNGKNIIBB(), JHFANBOIACB: StageSide.NAN, KMFLLDEAIFL: null, JHEMHIPNCMC: true, KOGONGHOODG: (PLAPAAOAAGG?)null);
					battleTarget = new AKMOPIFGKBB(battleObject);
					inputArgs.TargetObject = battleObject;
				}
			}
			else
			{
				list.Add(item2);
				nCNLJOAEJGK2 = CNCNIMPHOAM.KPKBENKAJMD(PPGAIENCJIM: new PFCALOHBMDJ(nCNLJOAEJGK, m_BattleOwner.JJFJOECBHPM), MCFCFONAKIL: m_GridMap, IODBNOAGLBD: m_CoverQuery, OLHBNJPIPKA: m_BattlefieldInfoSystem, FHPLCOOECLF: mBattleField.IDHPIPJFOED.HOGCGOBDGCH, BGOJHGOKJKD: list, PGOMGCJDPLJ: KKKHLGEPPEJ.None, LKALAAJENMF: cGDNCFOLPIG.OHJJNCNJCCN, LKJLCHBAMMH: m_BattleOwner.BHHDFGNPJGE, CELNJEOPKKL: cGDNCFOLPIG.HIMNGKNIIBB(), JHFANBOIACB: StageSide.NAN, KMFLLDEAIFL: null, JHEMHIPNCMC: true, KOGONGHOODG: (PLAPAAOAAGG?)null);
				battleTarget = new AKMOPIFGKBB(item2, KJJGJOKJEMG.eGrid);
			}
			inputArgs.BattleTarget = battleTarget;
			if (nCNLJOAEJGK2 == null)
			{
				continue;
			}
			inputArgs.CastData = new PFCALOHBMDJ(m_BattleOwner.BHHDFGNPJGE, m_BattleOwner.JJFJOECBHPM);
			inputArgs.MoveGridId = m_BattleOwner.BMIIGAFHLBN;
			BattleBtUtils.AbilityFindTarget(ref inputArgs, SkillTargets, null);
			int num3 = 0;
			foreach (AKMOPIFGKBB skillTarget in SkillTargets)
			{
				if (skillTarget.PMNBAHFIOLA() && InputRole.Value.Contains(skillTarget.LHDLJFHBFHA))
				{
					num3++;
				}
			}
			if (num3 > 0)
			{
				TryCompareAddToOutput(ref baseValue, num3, CompareMode.Great, ref currentDistance, DistanceMode.Linear, CompareMode.Less, Output, nCNLJOAEJGK.GPNEDNDNELJ, item2, SingleResult);
			}
		}
		list.Clear();
		global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
		pPJPCMMKKCL.Clear();
		global::CBJBMMNFNCJ<global::PPJPCMMKKCL<uint>>.ReleaseGlobal(pPJPCMMKKCL);
		OutputEffectCount.Value = (uint)Math.Max(0, baseValue);
		if (Output.Value.Count <= 0)
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Success;
	}
}
