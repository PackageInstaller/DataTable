using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Utils;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;
using GF2.FixedMath;
using UnityEngine;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskDescription("AOE节点的 多次选敌版本, 目前仅用于克莱妲")]
[TaskCategory("BattleOnly/Special")]
internal class SelectMultiTargetAOESkill : FilterAction
{
	[BehaviorDesigner.Runtime.Tasks.Tooltip("输入技能id")]
	public SharedSkillID InputSkillId;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("可移动范围")]
	public SharedListOfGrid MovableGrids;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("目标列表,若不填或为None,则任何单位都算")]
	public SharedListOfPropertyRole TargetList;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("最终移动格")]
	public SharedListOfGrid OutputMoveGrid;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("第一个施法点")]
	public SharedUInt FirstCastGrid;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("第二个施法点")]
	public SharedUInt SecondCastGrid;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("释放的技能Id")]
	public SharedUInt OutputSkillId;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("攻击到的敌人数量")]
	public int AttackCount;

	public override TaskStatus OnUpdate()
	{
		if (InputSkillId.Value == 0)
		{
			return TaskStatus.Failure;
		}
		if (!m_BattleOwner.CIDMEPDFGNC(out IKEHNJBMBPO AAKDAINNPBB) || !AAKDAINNPBB.PMKJBMJBBJK(InputSkillId.Value, out var DEKFPGKMALC) || DEKFPGKMALC.OHJJNCNJCCN.NLAEOOEAOAH.Count == 0)
		{
			return TaskStatus.Failure;
		}
		IReadOnlyList<HOOKCBGHHLC.LCKCJBJFGJD> readOnlyList = DEKFPGKMALC.OHJJNCNJCCN.NLAEOOEAOAH;
		HOOKCBGHHLC.LCKCJBJFGJD lCKCJBJFGJD = readOnlyList.get_Item(readOnlyList.Count - 1);
		if (!AAKDAINNPBB.PMKJBMJBBJK(lCKCJBJFGJD.GPAOPDMHHFH, out var DEKFPGKMALC2))
		{
			return TaskStatus.Failure;
		}
		AttackCount = 0;
		uint value = 0u;
		uint value2 = 0u;
		uint item = 0u;
		bool flag = false;
		List<uint> foreachCache = GetForeachCache(MovableGrids);
		GetAndCache(ref OutputMoveGrid, out var t);
		List<NCNLJOAEJGK> result = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		List<NCNLJOAEJGK> result2 = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		List<Unique> list = global::CBJBMMNFNCJ<List<Unique>>.BPNNBLKPKGL();
		JHIPCCLDIPC jHIPCCLDIPC = mBattleField;
		PHFDIKEIGAG LOEHBICNKLO = jHIPCCLDIPC.CPDNCBEBIHJ.HKHLBCEAOPP(m_BattleOwner.LHDLJFHBFHA, 0u, IEIOMBOBBJB: false);
		int occupySize = (int)m_BattleOwner.AENAHKGIEBP;
		foreach (uint item2 in foreachCache)
		{
			NCNLJOAEJGK nCNLJOAEJGK = jHIPCCLDIPC.BMEPLLHOOAJ.EFNOKNLJFLE(item2);
			BattleBtUtils.GetGridsInSkillRangeAndInBound(jHIPCCLDIPC, DEKFPGKMALC, nCNLJOAEJGK, fix64.Zero, ref result, occupySize);
			NCNLJOAEJGK attackGrid = nCNLJOAEJGK;
			list.Clear();
			foreach (NCNLJOAEJGK item3 in result)
			{
				OnFindTarget(LOEHBICNKLO, DEKFPGKMALC, nCNLJOAEJGK, attackGrid, item3, new AKMOPIFGKBB(item3), list);
				NCNLJOAEJGK nCNLJOAEJGK2 = item3;
				if (lCKCJBJFGJD.KAHDJAMOPAL == EGMKKKPPMHD.MakerPoint)
				{
					nCNLJOAEJGK2 = nCNLJOAEJGK;
				}
				fix64 degree = fix64.Zero;
				if (lCKCJBJFGJD.MKIGJMODNKC == LNPAGILKPIN.PreReleaseDir)
				{
					degree = fix64.MEKONCAOKFG(GLOHNDDICHG.JMMDHFCPKEK(Vector3.forward, nCNLJOAEJGK2.FIKBKOKEOIB - nCNLJOAEJGK.FIKBKOKEOIB));
				}
				BattleBtUtils.GetGridsInSkillRangeAndInBound(jHIPCCLDIPC, DEKFPGKMALC, nCNLJOAEJGK, degree, ref result2, occupySize);
				foreach (NCNLJOAEJGK item4 in result2)
				{
					OnFindTarget(LOEHBICNKLO, DEKFPGKMALC2, nCNLJOAEJGK2, nCNLJOAEJGK2, item4, new AKMOPIFGKBB(item3), list);
					if (list.Count > 0 && list.Count > AttackCount)
					{
						AttackCount = list.Count;
						value = item3.GPNEDNDNELJ;
						value2 = item4.GPNEDNDNELJ;
						item = nCNLJOAEJGK.GPNEDNDNELJ;
						flag = true;
					}
				}
			}
		}
		if (flag)
		{
			FirstCastGrid.Value = value;
			SecondCastGrid.Value = value2;
			OutputSkillId.Value = lCKCJBJFGJD.GPAOPDMHHFH;
			OutputMoveGrid.Value.Add(item);
		}
		jHIPCCLDIPC.CPDNCBEBIHJ.OCNLNJKOGBL(ref LOEHBICNKLO);
		JNIOMFNJBID.EJCOJJOOHFG(result);
		JNIOMFNJBID.EJCOJJOOHFG(result2);
		JNIOMFNJBID.EJCOJJOOHFG(list);
		return ReturnAndGetResult(ref OutputMoveGrid, t);
	}

	private void OnFindTarget(PHFDIKEIGAG castArgs, CGDNCFOLPIG abilityMould, NCNLJOAEJGK moveGrid, NCNLJOAEJGK attackGrid, NCNLJOAEJGK releaseGrid, AKMOPIFGKBB target, List<Unique> canHurtEntities)
	{
		JHIPCCLDIPC jHIPCCLDIPC = mBattleField;
		castArgs.LIFDJHMDDOM = target;
		castArgs.HBHKMDAIGDL = attackGrid.GPNEDNDNELJ;
		castArgs.NKFBKHOICID = abilityMould.OHJJNCNJCCN.BJHIGAPDGBP;
		castArgs.HJPHKMOCNFH = releaseGrid.GPNEDNDNELJ;
		castArgs.IINLDHGMHLF = moveGrid.GPNEDNDNELJ;
		castArgs.FNNMJEHOMDN.Clear();
		castArgs.DIKLPLCILFH(jHIPCCLDIPC);
		jHIPCCLDIPC.AGPDMHOLDNP.HFFJNANHJNL.NHPIJJBGBCP(castArgs, castArgs.FNNMJEHOMDN.FANONNGJEPP, castArgs.FNNMJEHOMDN.JCIGIJMDBLA);
		castArgs.FNNMJEHOMDN.KJPHNKEFGAP();
		if (castArgs.FNNMJEHOMDN.CPKAEMIMMKK.Count <= 0)
		{
			return;
		}
		foreach (AKMOPIFGKBB item in castArgs.FNNMJEHOMDN.CPKAEMIMMKK)
		{
			if (item.PMNBAHFIOLA() && !canHurtEntities.Contains(item.LHDLJFHBFHA))
			{
				canHurtEntities.Add(item.LHDLJFHBFHA);
			}
		}
		if (TargetList.Value == null || TargetList.Value.Count <= 0)
		{
			return;
		}
		for (int num = canHurtEntities.Count - 1; num >= 0; num--)
		{
			if (!TargetList.Value.Contains(canHurtEntities.get_Item(num)))
			{
				canHurtEntities.RemoveAt(num);
			}
		}
	}
}
