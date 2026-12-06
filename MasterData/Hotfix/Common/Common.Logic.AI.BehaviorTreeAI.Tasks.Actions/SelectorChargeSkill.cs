using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Utils;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;
using GF2.FixedMath;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class SelectorChargeSkill : FilterAction
{
	private struct SearchResult
	{
		public uint MoveGrid;

		public uint ReleaseGrid;

		public Unique TargetId;

		public int ManhattanDistance;
	}

	public SharedListOfGrid InputGrids;

	public bool IsFilterCover = true;

	public SharedSkillID SkillId;

	public SharedListOfPropertyRole InputTargets;

	public bool IsSelectNearestEnemy = true;

	public SharedListOfPropertyRole OutputTargets;

	public SharedListOfGrid OutputMoveGrids;

	public SharedListOfGrid OutputSkillReleaseGrids;

	private readonly Func<KPMGCBPIFBH, bool> CachePredicate;

	public SelectorChargeSkill()
	{
		CachePredicate = (KPMGCBPIFBH s) => m_BattleOwner.JLDGECCJPBH(s);
	}

	public override TaskStatus OnUpdate()
	{
		if (!InputTargets.IsNone && InputTargets.Value.Count <= 0)
		{
			NKPCJIMOOLG.HCACLDKOOCC(FriendlyName + " InputTargets is empty");
			return TaskStatus.Failure;
		}
		List<Unique> foreachCache = GetForeachCache(InputTargets, CachePredicate);
		m_BattleOwner.CIDMEPDFGNC(out IKEHNJBMBPO AAKDAINNPBB);
		CGDNCFOLPIG cGDNCFOLPIG = AAKDAINNPBB?.KDDGBCHFDKJ(SkillId.Value);
		if (cGDNCFOLPIG == null || cGDNCFOLPIG.OHJJNCNJCCN.PMLNPMOKBCA != 8)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"{FriendlyName} {SkillId.Value} is not Charge Skill");
			return TaskStatus.Failure;
		}
		MNBHGAAKAKH mNBHGAAKAKH;
		if ((mNBHGAAKAKH = SearchDisplacementData(cGDNCFOLPIG)) != null)
		{
			m_BattleOwner.CIDMEPDFGNC(out OEMDHMIOMMN AAKDAINNPBB2);
			int lAIPKHAPFFA = AAKDAINNPBB2?.DOBFNAPICNJ((KNMLJJFBFOJ)mNBHGAAKAKH.NLCEOGLCJCH) ?? 0;
			NIFNAOLMANP hHAGKCPHIHM = CNCNIMPHOAM.GKIJOKJNHMF(mNBHGAAKAKH, lAIPKHAPFFA);
			SearchResult searchResult = default;
			List<uint> foreachCache2 = GetForeachCache(InputGrids);
			GetAndCache(ref OutputTargets, out var t);
			GetAndCache(ref OutputMoveGrids, out var t2);
			GetAndCache(ref OutputSkillReleaseGrids, out var t3);
			List<NCNLJOAEJGK> result = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
			ushort pJGNGFOCMJI = m_BattleOwner.BHHDFGNPJGE.HMAFMFPMMAA;
			ushort mGCLLMDKBCM = m_BattleOwner.BHHDFGNPJGE.PDJKLHDPGMC;
			foreach (uint item in foreachCache2)
			{
				NCNLJOAEJGK nCNLJOAEJGK = m_GridMap.EFNOKNLJFLE(item);
				result.Clear();
				BattleBtUtils.GetGridsInSkillRangeAndInBound(mBattleField, cGDNCFOLPIG, nCNLJOAEJGK, fix64.MEKONCAOKFG(0), ref result, (int)m_BattleOwner.AENAHKGIEBP);
				foreach (NCNLJOAEJGK item2 in result)
				{
					KOBEGALEFEO.ImpactResult impactResult = CNCNIMPHOAM.IIJIFLMCOFF(m_Context, m_BattleOwner, hHAGKCPHIHM, nCNLJOAEJGK, item2);
					if (impactResult == null || impactResult.HitRole == 0L)
					{
						continue;
					}
					if (IsFilterCover && impactResult.HitCover != null)
					{
						EKCFANBOHEA eKCFANBOHEA = m_CoverQuery.IOEFDHAJLCE(impactResult.HitCover.GPNEDNDNELJ);
						if (eKCFANBOHEA.COOBGELKIEI || eKCFANBOHEA.FLCALEBFJAH)
						{
							continue;
						}
					}
					KPMGCBPIFBH kPMGCBPIFBH = mBattleField.IDHPIPJFOED.DNBBMBFIJIP(Unique.MEKONCAOKFG(impactResult.HitRole));
					if (kPMGCBPIFBH != null && foreachCache.Contains(kPMGCBPIFBH.LHDLJFHBFHA))
					{
						int num = OEOECJDKKGM.MKPBIDFIDEH(kPMGCBPIFBH.BHHDFGNPJGE.HMAFMFPMMAA, kPMGCBPIFBH.BHHDFGNPJGE.PDJKLHDPGMC, pJGNGFOCMJI, mGCLLMDKBCM);
						if (searchResult.MoveGrid == 0 || ((!IsSelectNearestEnemy || num <= searchResult.ManhattanDistance) && (IsSelectNearestEnemy || num >= searchResult.ManhattanDistance)))
						{
							searchResult = new SearchResult
							{
								MoveGrid = item,
								ReleaseGrid = item2.GPNEDNDNELJ,
								TargetId = kPMGCBPIFBH.LHDLJFHBFHA,
								ManhattanDistance = num
							};
						}
					}
				}
			}
			if (searchResult.MoveGrid != 0)
			{
				OutputMoveGrids.Value.Add(searchResult.MoveGrid);
				OutputSkillReleaseGrids.Value.Add(searchResult.ReleaseGrid);
				OutputTargets.Value.Add(searchResult.TargetId);
			}
			global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(result);
			ReturnAndGetResult(ref OutputMoveGrids, t2);
			ReturnAndGetResult(ref OutputSkillReleaseGrids, t3);
			return ReturnAndGetResult(ref OutputTargets, t);
		}
		NKPCJIMOOLG.HCACLDKOOCC($"{FriendlyName} {SkillId.Value} doesn't found DisplacementData");
		return TaskStatus.Failure;
	}

	private static MNBHGAAKAKH SearchDisplacementData(CGDNCFOLPIG abilityMould)
	{
		BOMJLJFMICM[] array = abilityMould.OHJJNCNJCCN.JJJJFNFNCAI;
		foreach (BOMJLJFMICM bOMJLJFMICM in array)
		{
			if (bOMJLJFMICM != null && bOMJLJFMICM.NLCEOGLCJCH == PJMGLJMCBAL.Charge && bOMJLJFMICM is AIPLDKPAMHN aIPLDKPAMHN)
			{
				return LKPKEOCIFAI.NILHOFNNNJI.GetDataById(aIPLDKPAMHN.HIEIAKBBOAE);
			}
		}
		foreach (KeyValuePair<uint, HOOKCBGHHLC.NEJIHNOMHJB> item in abilityMould.OHJJNCNJCCN.LNLMNCEIODF)
		{
			array = item.Value.NGPFAPGFDPM;
			foreach (BOMJLJFMICM bOMJLJFMICM2 in array)
			{
				if (bOMJLJFMICM2 != null && bOMJLJFMICM2.NLCEOGLCJCH == PJMGLJMCBAL.Charge && bOMJLJFMICM2 is AIPLDKPAMHN aIPLDKPAMHN2)
				{
					return LKPKEOCIFAI.NILHOFNNNJI.GetDataById(aIPLDKPAMHN2.HIEIAKBBOAE);
				}
			}
		}
		return null;
	}
}
