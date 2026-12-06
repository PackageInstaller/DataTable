using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Utils;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.FixedMath;
using UnityEngine;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Special")]
[TaskDescription("特殊节点-找移动点和释法点都有某种元素类型的法术场的位置去放技能")]
internal class FilterElementMagicFieldGrid : FilterAction
{
	public SharedSkillID SkillID;

	public SharedListOfGrid MovableGirds;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("若有输入,只在此施法范围内找")]
	public SharedListOfGrid ReleaseGridsRange;

	public bool SingleResult;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("或的关系,只要包含此元素都通过")]
	public BTElementType ElementType = BTElementType.Dan_Shao;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("优先找技能范围内有此buff的单位")]
	public int BuffId;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("经过有buff单位的最少数量")]
	public int ThroughCnt;

	public SharedListOfGrid OutputMoveGridId;

	public SharedListOfGrid OutputReleaseGridId;

	public override TaskStatus OnUpdate()
	{
		NCBBBAPIJOB nCBBBAPIJOB = mBattleField.FPJLEKNLJGA;
		NLFNBAOCONH mCFCFONAKIL = mBattleField.BMEPLLHOOAJ;
		uint pBINKFAFJLM = (uint)(1 << (int)(ElementType - 1));
		global::PPJPCMMKKCL<uint> pPJPCMMKKCL = global::CBJBMMNFNCJ<global::PPJPCMMKKCL<uint>>.BPNNBLKPKGL();
		List<NCNLJOAEJGK> result = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		List<NCNLJOAEJGK> PLDNADKNAIA = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		global::PPJPCMMKKCL<uint> pPJPCMMKKCL2 = global::CBJBMMNFNCJ<global::PPJPCMMKKCL<uint>>.BPNNBLKPKGL();
		if (!ReleaseGridsRange.IsNone && ReleaseGridsRange.Value.Count > 0)
		{
			foreach (uint item2 in ReleaseGridsRange.Value)
			{
				pPJPCMMKKCL2.Add(item2);
			}
		}
		nCBBBAPIJOB.DCKGAFIGDAK(pBINKFAFJLM, pPJPCMMKKCL);
		GetAndCache(ref OutputMoveGridId, out var t);
		GetAndCache(ref OutputReleaseGridId, out var t2);
		if (pPJPCMMKKCL.Count > 0 && m_BattleOwner.CIDMEPDFGNC(out IKEHNJBMBPO AAKDAINNPBB))
		{
			SearchBuffObjGrid(list);
			List<uint> foreachCache = GetForeachCache(MovableGirds);
			CGDNCFOLPIG cGDNCFOLPIG = AAKDAINNPBB.KDDGBCHFDKJ(SkillID.Value);
			MADPBOMAJEK eFCKECFGBJO = cGDNCFOLPIG.OHJJNCNJCCN.EFCKECFGBJO;
			int oJOAGGABMAD = (int)cGDNCFOLPIG.OHJJNCNJCCN.MNJOIOEHOLD;
			int occupySize = (int)m_BattleOwner.AENAHKGIEBP;
			global::PPJPCMMKKCL<uint> pPJPCMMKKCL3 = global::CBJBMMNFNCJ<global::PPJPCMMKKCL<uint>>.BPNNBLKPKGL();
			foreach (uint item3 in foreachCache)
			{
				if (!pPJPCMMKKCL.Contains(item3))
				{
					continue;
				}
				NCNLJOAEJGK nCNLJOAEJGK = m_GridMap.EFNOKNLJFLE(item3);
				bool flag = false;
				BattleBtUtils.GetGridsInSkillRangeAndInBound(mBattleField, cGDNCFOLPIG, nCNLJOAEJGK, fix64.Zero, ref result, occupySize);
				foreach (NCNLJOAEJGK item4 in result)
				{
					uint item = item4.GPNEDNDNELJ;
					if (!pPJPCMMKKCL.Contains(item) || (pPJPCMMKKCL2.Count > 0 && !pPJPCMMKKCL2.Contains(item)))
					{
						continue;
					}
					if (list.Count > 0)
					{
						fix64 dLGKCNPIMMD = fix64.MEKONCAOKFG(GLOHNDDICHG.JMMDHFCPKEK(Vector3.forward, item4.FIKBKOKEOIB - nCNLJOAEJGK.FIKBKOKEOIB));
						CNCNIMPHOAM.ELAEOKOONPP(mCFCFONAKIL, item4, dLGKCNPIMMD, eFCKECFGBJO, ref PLDNADKNAIA, oJOAGGABMAD, nCNLJOAEJGK, (CNCNIMPHOAM.KIODIPANMDI?)null);
						int num = 0;
						foreach (NCNLJOAEJGK item5 in PLDNADKNAIA)
						{
							if (list.Contains(item5.GPNEDNDNELJ))
							{
								num++;
							}
						}
						if (num < ThroughCnt)
						{
							continue;
						}
					}
					if (!flag)
					{
						OutputMoveGridId.Value.Add(item3);
						flag = true;
					}
					if (!pPJPCMMKKCL3.Contains(item))
					{
						OutputReleaseGridId.Value.Add(item);
						pPJPCMMKKCL3.Add(item);
					}
					if (SingleResult)
					{
						break;
					}
				}
				if (SingleResult && OutputMoveGridId.Value.Count > 0)
				{
					break;
				}
			}
			JNIOMFNJBID.EJCOJJOOHFG(pPJPCMMKKCL3);
		}
		JNIOMFNJBID.EJCOJJOOHFG(pPJPCMMKKCL);
		JNIOMFNJBID.EJCOJJOOHFG(result);
		JNIOMFNJBID.EJCOJJOOHFG(PLDNADKNAIA);
		JNIOMFNJBID.EJCOJJOOHFG(list);
		JNIOMFNJBID.EJCOJJOOHFG(pPJPCMMKKCL2);
		ReturnAndGetResult(ref OutputMoveGridId, t);
		return ReturnAndGetResult(ref OutputReleaseGridId, t2);
	}

	private void SearchBuffObjGrid(List<uint> checkGrid)
	{
		if (ThroughCnt <= 0 || BuffId == 0)
		{
			return;
		}
		IReadOnlyList<NDNCLKONPHL> readOnlyList = mBattleField.IDHPIPJFOED.DEOEEOELGGA<PAHBFDAMEIH>();
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			PAHBFDAMEIH pAHBFDAMEIH = (PAHBFDAMEIH)readOnlyList.get_Item(i);
			if (pAHBFDAMEIH.DGMNJDMNPKG(BuffId) != null)
			{
				KPMGCBPIFBH kPMGCBPIFBH = pAHBFDAMEIH.MCJPFDOOONA;
				if (kPMGCBPIFBH != null && kPMGCBPIFBH.HDAEKGAKDGL)
				{
					checkGrid.Add(kPMGCBPIFBH.BMIIGAFHLBN);
				}
			}
		}
	}
}
