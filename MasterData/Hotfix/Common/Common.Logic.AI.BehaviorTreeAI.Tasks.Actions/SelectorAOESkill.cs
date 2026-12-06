using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Utils;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;
using GF2.FixedMath;
using UnityEngine;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class SelectorAOESkill : FilterAction
{
	private struct FilterAbilityMouldDesc
	{
		public Unique RoleId;

		public uint SkillId;

		public uint MoveGridId;

		public uint ReleaseGridId;

		public int SkillType;

		public int TargetCount;

		public (int GridX, int GridY) ReleaseGridPos;
	}

	public SharedSkillID SkillId;

	public SharedListOfSkill SkillList;

	public SharedListOfGrid MovableGirds;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("选单位时，是否只对自身释放")]
	public bool ReleaseFromMe;

	public SharedListOfPropertyRole TargetList;

	public SharedListOfSkill OutputSkillList;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("IsSelectGrid 为true时才有效")]
	public SharedListOfGrid OutputGridList;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("IsSelectGrid 为false时才有效")]
	public SharedListOfPropertyRole OutputTargetList;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("IsSelectGrid True和False 都会生效")]
	public SharedListOfGrid OutputMoveGridList;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("命中个数")]
	public SharedInt OutputHitCount;

	public bool IsSelectGrid = true;

	public bool SingleMoveGrid = true;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("0 全部阵营 1 友方 2 敌方")]
	public SharedInt FilterCanHurt;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("所有可以攻击的到单位集合")]
	public SharedListOfPropertyRole OutputCanHurt;

	private readonly List<FilterAbilityMouldDesc> FilterResultSkills = new List<FilterAbilityMouldDesc>(8);

	private readonly List<long> TargetOccupyGridList = new List<long>(8);

	private readonly List<AKMOPIFGKBB> AbilityTarget = new List<AKMOPIFGKBB>(8);

	private readonly List<NCNLJOAEJGK> AbilityTargetGrids = new List<NCNLJOAEJGK>();

	private readonly List<Unique> m_TargetListCache = new List<Unique>(64);

	[AKKEFECJKHH]
	private readonly Dictionary<(ushort, ushort), int> SeekTargetCache = new Dictionary<(ushort, ushort), int>(64);

	[AKKEFECJKHH]
	private bool CanOptimizeSeekCount;

	private static readonly Comparison<FilterAbilityMouldDesc> CacheComparison = (FilterAbilityMouldDesc lhs, FilterAbilityMouldDesc rhs) =>
	{
		if (lhs.TargetCount < rhs.TargetCount)
		{
			return 1;
		}
		if (lhs.TargetCount > rhs.TargetCount)
		{
			return -1;
		}
		if (3 == lhs.SkillType && 3 != rhs.SkillType)
		{
			return 1;
		}
		if (3 != lhs.SkillType && 3 == rhs.SkillType)
		{
			return -1;
		}
		if (lhs.SkillType > rhs.SkillType)
		{
			return 1;
		}
		return (lhs.SkillType < rhs.SkillType) ? (-1) : 0;
	};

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
		if (OutputSkillList.IsNone || (IsSelectGrid && OutputGridList.IsNone) || (!IsSelectGrid && OutputTargetList.IsNone) || m_BattleOwner == null)
		{
			return TaskStatus.Failure;
		}
		JHIPCCLDIPC field = mBattleField;
		List<Unique> canHurtEntities = global::CBJBMMNFNCJ<List<Unique>>.BPNNBLKPKGL();
		global::PPJPCMMKKCL<uint> pPJPCMMKKCL = global::CBJBMMNFNCJ<global::PPJPCMMKKCL<uint>>.BPNNBLKPKGL();
		List<NCNLJOAEJGK> skillRange = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		List<uint> occupyGirdCache = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		List<uint> list;
		if (SkillId.Value != 0)
		{
			list = AcquireStaticSkillCache();
			list.Add(SkillId.Value);
		}
		else
		{
			list = GetAllAbilityCache(SkillList);
		}
		m_TargetListCache.Clear();
		if (!TargetList.IsNone && TargetList.Value != null)
		{
			m_TargetListCache.AddRange(TargetList.Value);
			m_TargetListCache.ADOPLMCLILI();
		}
		List<uint> foreachCache = GetForeachCache(MovableGirds);
		GetAndCache(ref OutputTargetList, out var t);
		GetAndCache(ref OutputGridList, out var t2);
		GetAndCache(ref OutputSkillList, out var t3);
		GetAndCache(ref OutputMoveGridList, out var t4);
		OnCalculateOccupyGrid();
		m_BattleOwner.CIDMEPDFGNC(out IKEHNJBMBPO AAKDAINNPBB);
		PHFDIKEIGAG castArgs = field.CPDNCBEBIHJ.HKHLBCEAOPP(AAKDAINNPBB.PNLNNEAOHFK, 0u, IEIOMBOBBJB: false);
		foreach (uint item in list)
		{
			CGDNCFOLPIG abilityMould = AAKDAINNPBB.KDDGBCHFDKJ(item);
			if (abilityMould == null || !abilityMould.ECEIJDOKKNF())
			{
				continue;
			}
			CanOptimizeSeekCount = CanOptimizeLoop(abilityMould.OHJJNCNJCCN);
			MADPBOMAJEK skillRangeShape = abilityMould.HIMNGKNIIBB();
			bool flag = abilityMould.OHJJNCNJCCN.GFNLOHAAFDH.Count > 0;
			fix64 degree = CalcAtkAngle(abilityMould);
			foreach (uint item2 in foreachCache)
			{
				NCNLJOAEJGK moveGrid = m_GridMap.EFNOKNLJFLE(item2);
				if (moveGrid == null)
				{
					continue;
				}
				PFCALOHBMDJ castData = new PFCALOHBMDJ(moveGrid, m_BattleOwner.JJFJOECBHPM);
				skillRange.Clear();
				BattleBtUtils.GetGridsInSkillRangeAndInBound(field, abilityMould, moveGrid, degree, ref skillRange, (int)m_BattleOwner.AENAHKGIEBP);
				FilterSkillRange(abilityMould, skillRange);
				if (IsSelectGrid)
				{
					pPJPCMMKKCL.Clear();
					foreach (NCNLJOAEJGK item3 in skillRange)
					{
						if (pPJPCMMKKCL.Add(item3.GPNEDNDNELJ) && (!flag || FilterBuffRange(abilityMould, item3, moveGrid)))
						{
							occupyGirdCache.Clear();
							occupyGirdCache.Add(item3.GPNEDNDNELJ);
							NCNLJOAEJGK nCNLJOAEJGK = CNCNIMPHOAM.KPKBENKAJMD(m_GridMap, m_CoverQuery, m_BattlefieldInfoSystem, field.IDHPIPJFOED.HOGCGOBDGCH, castData, occupyGirdCache, KKKHLGEPPEJ.None, abilityMould.OHJJNCNJCCN, m_BattleOwner.BHHDFGNPJGE, skillRangeShape, StageSide.NAN, abilityMould, JHEMHIPNCMC: true, (PLAPAAOAAGG?)null);
							if (nCNLJOAEJGK != null)
							{
								OnFindTarget(castArgs, abilityMould, moveGrid, nCNLJOAEJGK, item3, new AKMOPIFGKBB(item3.GPNEDNDNELJ, KJJGJOKJEMG.eGrid), canHurtEntities);
							}
						}
					}
				}
				else if (ReleaseFromMe)
				{
					AttackBattleRole(m_BattleOwner);
				}
				else
				{
					if (m_TargetListCache.Count == 0)
					{
						continue;
					}
					foreach (Unique item4 in m_TargetListCache)
					{
						AttackBattleRole(GetBattleObject(item4));
					}
				}
				void AttackBattleRole(KPMGCBPIFBH skillTarget)
				{
					if (skillTarget != null)
					{
						NCNLJOAEJGK nCNLJOAEJGK2 = ((skillTarget == m_BattleOwner) ? moveGrid : skillTarget.BHHDFGNPJGE);
						bool flag2 = false;
						if (skillTarget.AENAHKGIEBP > 1)
						{
							uint num2 = skillTarget.AENAHKGIEBP / 2;
							foreach (NCNLJOAEJGK item5 in skillRange)
							{
								if (CGEMHMDNGBH.GILFOBPFLDA(item5.HMAFMFPMMAA - nCNLJOAEJGK2.HMAFMFPMMAA) <= num2 && CGEMHMDNGBH.GILFOBPFLDA(item5.PDJKLHDPGMC - nCNLJOAEJGK2.PDJKLHDPGMC) <= num2)
								{
									flag2 = true;
									break;
								}
							}
						}
						else
						{
							foreach (NCNLJOAEJGK item6 in skillRange)
							{
								if (item6.GPNEDNDNELJ == nCNLJOAEJGK2.GPNEDNDNELJ)
								{
									flag2 = true;
									break;
								}
							}
						}
						if (flag2 && abilityMould.NPIDAGJAJMK(m_Context, skillTarget, nCNLJOAEJGK2, moveGrid, m_BattleOwner.BHHDFGNPJGE))
						{
							occupyGirdCache.Clear();
							OEOECJDKKGM.NLIHLIECCCH(nCNLJOAEJGK2, skillTarget.AENAHKGIEBP, occupyGirdCache);
							NCNLJOAEJGK nCNLJOAEJGK3 = CNCNIMPHOAM.KPKBENKAJMD(m_GridMap, m_CoverQuery, m_BattlefieldInfoSystem, field.IDHPIPJFOED.HOGCGOBDGCH, castData, occupyGirdCache, skillTarget.JJFJOECBHPM, abilityMould.OHJJNCNJCCN, m_BattleOwner.BHHDFGNPJGE, skillRangeShape, StageSide.NAN, null, JHEMHIPNCMC: true, (PLAPAAOAAGG?)null);
							if (nCNLJOAEJGK3 != null)
							{
								OnFindTarget(castArgs, abilityMould, moveGrid, nCNLJOAEJGK3, nCNLJOAEJGK2, new AKMOPIFGKBB(skillTarget), canHurtEntities);
							}
						}
					}
				}
			}
		}
		if (FilterResultSkills.Count > 0)
		{
			if (list.Count > 1)
			{
				FilterSkill();
			}
			if (IsSelectGrid)
			{
				foreach (FilterAbilityMouldDesc filterResultSkill in FilterResultSkills)
				{
					OutputSkillList.Value.Add(filterResultSkill.SkillId);
					OutputGridList.Value.Add(filterResultSkill.ReleaseGridId);
					OutputMoveGridList.Value.Add(filterResultSkill.MoveGridId);
				}
			}
			else
			{
				foreach (FilterAbilityMouldDesc filterResultSkill2 in FilterResultSkills)
				{
					OutputSkillList.Value.Add(filterResultSkill2.SkillId);
					OutputTargetList.Value.Add(filterResultSkill2.RoleId);
					OutputMoveGridList.Value.Add(filterResultSkill2.MoveGridId);
				}
			}
			OutputHitCount.Value = FilterResultSkills.get_Item(0).TargetCount;
			FilterResultSkills.Clear();
			if (!OutputCanHurt.IsNone && OutputCanHurt.Value != null)
			{
				if (TargetList.Value != null)
				{
					for (int num = canHurtEntities.Count - 1; num >= 0; num--)
					{
						if (!m_TargetListCache.Contains(canHurtEntities.get_Item(num)))
						{
							canHurtEntities.RemoveAt(num);
						}
					}
				}
				OutputCanHurt.Value.Clear();
				int value = FilterCanHurt.Value;
				if (value == 0)
				{
					OutputCanHurt.Value.AddRange(canHurtEntities);
				}
				else
				{
					StageSide pNFHNANPDMG = m_BattleOwner.HPMLIOLJFFH;
					NMMLEKNMOPP nMMLEKNMOPP = field.IDHPIPJFOED;
					foreach (Unique item7 in canHurtEntities)
					{
						KPMGCBPIFBH kPMGCBPIFBH = nMMLEKNMOPP.DNBBMBFIJIP(item7);
						if (kPMGCBPIFBH != null)
						{
							if (value == 1 && FEIGEFKHBMM.KNHLHBEEDKK(pNFHNANPDMG, kPMGCBPIFBH.HPMLIOLJFFH))
							{
								OutputCanHurt.Value.Add(item7);
							}
							else if (value == 2 && FEIGEFKHBMM.OOGGGLJHJKG(pNFHNANPDMG, kPMGCBPIFBH.HPMLIOLJFFH))
							{
								OutputCanHurt.Value.Add(item7);
							}
						}
					}
				}
			}
		}
		field.CPDNCBEBIHJ.OCNLNJKOGBL(ref castArgs);
		AbilityTarget.Clear();
		AbilityTargetGrids.Clear();
		JNIOMFNJBID.EJCOJJOOHFG(canHurtEntities);
		JNIOMFNJBID.EJCOJJOOHFG(pPJPCMMKKCL);
		JNIOMFNJBID.EJCOJJOOHFG(skillRange);
		JNIOMFNJBID.EJCOJJOOHFG(occupyGirdCache);
		ReturnAndGetResult(ref OutputTargetList, t);
		ReturnAndGetResult(ref OutputGridList, t2);
		ReturnAndGetResult(ref OutputMoveGridList, t4);
		ClearSeekCache();
		return ReturnAndGetResult(ref OutputSkillList, t3);
	}

	private bool FilterBuffRange(CGDNCFOLPIG skillMould, NCNLJOAEJGK targetGrid, NCNLJOAEJGK releaseGrid)
	{
		if (skillMould.OHJJNCNJCCN.IMOIABNBOED)
		{
			if (targetGrid.GPNEDNDNELJ == releaseGrid.GPNEDNDNELJ)
			{
				return false;
			}
			if (mBattleField.GCHKIALMBPP.HIHGMJKGBID(targetGrid.GPNEDNDNELJ) != 0L)
			{
				return false;
			}
		}
		if (!skillMould.NPIDAGJAJMK(m_Context, null, targetGrid, releaseGrid, m_BattleOwner.BHHDFGNPJGE, IJGGILFGDLH.Ignore))
		{
			return false;
		}
		return true;
	}

	private void OnCalculateOccupyGrid()
	{
		TargetOccupyGridList.Clear();
		if (m_TargetListCache.Count <= 0)
		{
			return;
		}
		foreach (Unique item in m_TargetListCache)
		{
			uint num = GetBattleObject(item)?.BHHDFGNPJGE.GPNEDNDNELJ ?? 0;
			if (num != 0)
			{
				TargetOccupyGridList.Add(num);
			}
		}
	}

	private void OnFindTarget(PHFDIKEIGAG castArgs, CGDNCFOLPIG abilityMould, NCNLJOAEJGK moveGrid, NCNLJOAEJGK attackGrid, NCNLJOAEJGK releaseGrid, AKMOPIFGKBB target, List<Unique> canHurtEntities)
	{
		int value = 0;
		(ushort, ushort) key = (releaseGrid.HMAFMFPMMAA, releaseGrid.PDJKLHDPGMC);
		if (!CanOptimizeSeekCount || !SeekTargetCache.TryGetValue(key, out value))
		{
			castArgs.LIFDJHMDDOM = target;
			castArgs.HBHKMDAIGDL = attackGrid.GPNEDNDNELJ;
			castArgs.NKFBKHOICID = abilityMould.OHJJNCNJCCN.BJHIGAPDGBP;
			castArgs.HJPHKMOCNFH = releaseGrid.GPNEDNDNELJ;
			castArgs.IINLDHGMHLF = moveGrid.GPNEDNDNELJ;
			castArgs.FNNMJEHOMDN.Clear();
			castArgs.DIKLPLCILFH(mBattleField);
			mBattleField.AGPDMHOLDNP.HFFJNANHJNL.NHPIJJBGBCP(castArgs, castArgs.FNNMJEHOMDN.FANONNGJEPP, castArgs.FNNMJEHOMDN.JCIGIJMDBLA);
			castArgs.FNNMJEHOMDN.KJPHNKEFGAP();
			if (castArgs.FNNMJEHOMDN.CPKAEMIMMKK.Count > 0)
			{
				foreach (AKMOPIFGKBB item in castArgs.FNNMJEHOMDN.CPKAEMIMMKK)
				{
					if (item.PMNBAHFIOLA() && !canHurtEntities.Contains(item.LHDLJFHBFHA))
					{
						canHurtEntities.Add(item.LHDLJFHBFHA);
					}
				}
				AbilityTarget.Clear();
				AbilityTargetGrids.Clear();
				TakeBattleTargetId(castArgs.FNNMJEHOMDN.CPKAEMIMMKK);
				if (!TargetList.IsNone)
				{
					if (m_TargetListCache.Count <= 0)
					{
						return;
					}
					foreach (AKMOPIFGKBB item2 in AbilityTarget)
					{
						if ((KJJGJOKJEMG.eGrid != item2.NLCEOGLCJCH && m_TargetListCache.Contains(item2.LHDLJFHBFHA)) || (KJJGJOKJEMG.eGrid == item2.NLCEOGLCJCH && TargetOccupyGridList.Contains(item2.BJHIGAPDGBP)))
						{
							value++;
							AddBattleTargetGrid(item2);
						}
					}
				}
				else
				{
					value = AbilityTarget.Count;
					foreach (AKMOPIFGKBB item3 in AbilityTarget)
					{
						AddBattleTargetGrid(item3);
					}
				}
			}
			if (CanOptimizeSeekCount)
			{
				SeekTargetCache.Add(key, value);
			}
		}
		if (value <= 0)
		{
			return;
		}
		bool flag = true;
		for (int num = FilterResultSkills.Count - 1; num >= 0; num--)
		{
			FilterAbilityMouldDesc filterAbilityMouldDesc = FilterResultSkills.get_Item(num);
			if (filterAbilityMouldDesc.SkillId == abilityMould.OHJJNCNJCCN.IHCHOJFOAAJ)
			{
				if (filterAbilityMouldDesc.TargetCount > value)
				{
					flag = false;
					break;
				}
				if (filterAbilityMouldDesc.TargetCount < value)
				{
					FilterResultSkills.RemoveAt(num);
				}
				else
				{
					if (!SingleMoveGrid)
					{
						break;
					}
					int num2 = CalcBattleDist(releaseGrid.HMAFMFPMMAA, releaseGrid.PDJKLHDPGMC);
					int num3 = CalcBattleDist(filterAbilityMouldDesc.ReleaseGridPos.GridX, filterAbilityMouldDesc.ReleaseGridPos.GridY);
					if (num3 < num2)
					{
						flag = false;
						break;
					}
					if (num3 > num2)
					{
						FilterResultSkills.RemoveAt(num);
					}
					else
					{
						if (filterAbilityMouldDesc.ReleaseGridId > releaseGrid.GPNEDNDNELJ)
						{
							flag = false;
							break;
						}
						FilterResultSkills.RemoveAt(num);
					}
				}
			}
		}
		if (flag)
		{
			FilterResultSkills.Add(new FilterAbilityMouldDesc
			{
				RoleId = target.LHDLJFHBFHA,
				MoveGridId = moveGrid.GPNEDNDNELJ,
				ReleaseGridId = releaseGrid.GPNEDNDNELJ,
				SkillId = abilityMould.OHJJNCNJCCN.IHCHOJFOAAJ,
				SkillType = abilityMould.OHJJNCNJCCN.JBIKOJNGKIP,
				TargetCount = value,
				ReleaseGridPos = ValueTuple.Create((int)releaseGrid.HMAFMFPMMAA, (int)releaseGrid.PDJKLHDPGMC)
			});
		}
		void AddBattleTargetGrid(AKMOPIFGKBB battleTarget)
		{
			NCNLJOAEJGK nCNLJOAEJGK = battleTarget.MIBCJKCDMDG(mBattleField);
			if (nCNLJOAEJGK != null)
			{
				AbilityTargetGrids.Add(nCNLJOAEJGK);
			}
		}
		int CalcBattleDist(int gridX, int gridY)
		{
			int num4 = 0;
			foreach (NCNLJOAEJGK abilityTargetGrid in AbilityTargetGrids)
			{
				num4 += OEOECJDKKGM.MKPBIDFIDEH(gridX, gridY, abilityTargetGrid.HMAFMFPMMAA, abilityTargetGrid.PDJKLHDPGMC);
			}
			return num4;
		}
		void TakeBattleTargetId(List<AKMOPIFGKBB> targets)
		{
			foreach (AKMOPIFGKBB target2 in targets)
			{
				if (!AbilityTarget.Contains(target2))
				{
					AbilityTarget.Add(target2);
				}
			}
		}
	}

	private void FilterSkill()
	{
		BOEOHOCBNND.BMFMGKKPNFG(FilterResultSkills, CacheComparison);
		if (FilterResultSkills.Count <= 1)
		{
			return;
		}
		uint skillId = FilterResultSkills.get_Item(0).SkillId;
		for (int num = FilterResultSkills.Count - 1; num > 0; num--)
		{
			if (FilterResultSkills.get_Item(num).SkillId != skillId)
			{
				FilterResultSkills.RemoveAt(num);
			}
		}
	}

	private void ClearSeekCache()
	{
		SeekTargetCache.Clear();
	}

	private bool CanOptimizeLoop(HOOKCBGHHLC skillData)
	{
		if (!IsSelectGrid)
		{
			return false;
		}
		if (m_BattleOwner.HPMLIOLJFFH != StageSide.Player1)
		{
			return false;
		}
		int num = 1 << (int)(skillData.EENKFNCBIMA - 1);
		uint num2 = (uint)(1 << (int)(skillData.JMKJBPHBFJO - 1));
		if ((num & 3) != 0 && (num2 & 3) != 0)
		{
			if (skillData.EFCKECFGBJO.HOGLEHGEDLB != 3)
			{
				return skillData.EFCKECFGBJO.HOGLEHGEDLB == 2;
			}
			return true;
		}
		return false;
	}

	private void FilterSkillRange(CGDNCFOLPIG abilityMould, List<NCNLJOAEJGK> skillRange)
	{
		BNHJPKNHGOC iJIKJPIEEGG = abilityMould.OHJJNCNJCCN.IJIKJPIEEGG;
		if (iJIKJPIEEGG != BNHJPKNHGOC.TranslateSelf2AssignArea || m_BattleOwner.AENAHKGIEBP <= 1)
		{
			return;
		}
		for (int num = skillRange.Count - 1; num >= 0; num--)
		{
			if (!CNCNIMPHOAM.HOPILGHBKGC(skillRange.get_Item(num).GPNEDNDNELJ, Unique.MEKONCAOKFG(abilityMould.PNLNNEAOHFK), m_BattleOwner.AENAHKGIEBP, mBattleField.EMLACPILNKI()))
			{
				skillRange.RemoveAt(num);
			}
		}
	}

	private fix64 CalcAtkAngle(CGDNCFOLPIG abilityMould)
	{
		fix64 fix65 = fix64.Zero;
		if (abilityMould.OHJJNCNJCCN.IJIKJPIEEGG == BNHJPKNHGOC.OTS14NormalCharge)
		{
			fix65 = fix64.MEKONCAOKFG(Vector3.SignedAngle(Vector3.forward, m_BattleOwner.NLNIOFKGBOH, Vector3.up));
			if (fix64.GJFPPBMKEJA(fix65, fix64.MEKONCAOKFG(0)))
			{
				fix65 = fix64.PFGINIDOEPH(fix65, fix64.MEKONCAOKFG(360));
			}
		}
		return fix65;
	}
}
