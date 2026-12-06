using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Utils;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;
using GF2.Data;
using GF2.FixedMath;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("Other/Soccer")]
internal class ActionSoccerResult : FilterAction
{
	public SharedListOfGrid MoveList;

	public SharedSkillID SkillID;

	public SharedListOfPropertyRole SkillTarget;

	public SharedListOfGrid OutputGrid;

	private const int NoRestrain_DisplacementId = 70272011;

	private const int RestrainId_DisplacementId = 70272012;

	private const int WillBreak_DisplacementId = 70272012;

	private readonly List<COPEJOGGFMH> EffectSettlementCache = new List<COPEJOGGFMH>();

	private readonly List<AKMOPIFGKBB> SkillTargets = new List<AKMOPIFGKBB>();

	private readonly List<(ushort gridX, ushort gridY, uint gridId)> GoalGrid = new List<(ushort, ushort, uint)>();

	private int RequireDirection;

	public override TaskStatus OnUpdate()
	{
		if (SkillID.IsNone || SkillTarget.IsNone)
		{
			return TaskStatus.Failure;
		}
		Unique dOGCJFDKLOB = ((SkillTarget.Value.Count > 0) ? SkillTarget.Value.get_Item(0) : Unique.Default);
		if (dOGCJFDKLOB.KHNDLPPBBCE() || !GetGoal())
		{
			NKPCJIMOOLG.HCACLDKOOCC("ActionSoccerResult 失败, 未找到足球单位 或 球门");
			return TaskStatus.Failure;
		}
		KPMGCBPIFBH kPMGCBPIFBH = mBattleField.IDHPIPJFOED.DNBBMBFIJIP(dOGCJFDKLOB);
		m_BattleOwner.CIDMEPDFGNC(out IKEHNJBMBPO AAKDAINNPBB);
		CGDNCFOLPIG cGDNCFOLPIG = AAKDAINNPBB.KDDGBCHFDKJ(SkillID.Value);
		if (cGDNCFOLPIG == null)
		{
			return TaskStatus.Failure;
		}
		GetAndCache(ref OutputGrid, out var t);
		BattleBtUtils.FindTargetArguments inputArgs = new BattleBtUtils.FindTargetArguments
		{
			AbilityMould = cGDNCFOLPIG,
			GridMap = m_GridMap,
			Context = m_Context,
			CurrentPoint = m_BattleOwner.BHHDFGNPJGE,
			SkillRangeShape = cGDNCFOLPIG.HIMNGKNIIBB(),
			TargetObject = kPMGCBPIFBH,
			BattleTarget = new AKMOPIFGKBB(kPMGCBPIFBH)
		};
		uint num = 0u;
		List<NCNLJOAEJGK> result = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		List<uint> foreachCache = GetForeachCache(MoveList);
		NCNLJOAEJGK nCNLJOAEJGK = kPMGCBPIFBH.BHHDFGNPJGE;
		NCNLJOAEJGK nCNLJOAEJGK2 = m_BattleOwner.BHHDFGNPJGE;
		uint soccerSkillMoveDist = GetSoccerSkillMoveDist(kPMGCBPIFBH);
		CheckSoccerAround(nCNLJOAEJGK);
		int num2 = ((RequireDirection == 0) ? GetGoalDist(nCNLJOAEJGK) : int.MaxValue);
		foreach (uint item in foreachCache)
		{
			NCNLJOAEJGK nCNLJOAEJGK3 = m_GridMap.EFNOKNLJFLE(item);
			if (nCNLJOAEJGK3 == null || !CheckSoccerDirValid(nCNLJOAEJGK3, nCNLJOAEJGK) || !cGDNCFOLPIG.NPIDAGJAJMK(m_Context, kPMGCBPIFBH, nCNLJOAEJGK, nCNLJOAEJGK3, m_BattleOwner.BHHDFGNPJGE))
			{
				continue;
			}
			inputArgs.MoveGridId = item;
			inputArgs.CastData = new PFCALOHBMDJ(nCNLJOAEJGK3, m_BattleOwner.JJFJOECBHPM);
			result.Clear();
			BattleBtUtils.GetGridsInSkillRangeAndInBound(mBattleField, cGDNCFOLPIG, nCNLJOAEJGK3, fix64.Zero, ref result, (int)m_BattleOwner.AENAHKGIEBP);
			if (!result.Contains(nCNLJOAEJGK))
			{
				continue;
			}
			mBattleField.CPDNCBEBIHJ.FDNDLGGADNM(EffectSettlementCache);
			SkillTargets.Clear();
			BattleBtUtils.AbilityFindTarget(ref inputArgs, SkillTargets, EffectSettlementCache);
			if (!SkillTargets.Contains(new AKMOPIFGKBB(kPMGCBPIFBH)))
			{
				continue;
			}
			int distForGoal = GetDistForGoal(nCNLJOAEJGK3, nCNLJOAEJGK, soccerSkillMoveDist);
			if (distForGoal < num2)
			{
				num2 = distForGoal;
				num = item;
			}
			if (distForGoal == num2 && num != 0)
			{
				int num3 = OEOECJDKKGM.MKPBIDFIDEH(nCNLJOAEJGK2.HMAFMFPMMAA, nCNLJOAEJGK2.PDJKLHDPGMC, OEOECJDKKGM.PNLPOAPCPPF(num), OEOECJDKKGM.MGPCLHCKCHA(num));
				int num4 = OEOECJDKKGM.MKPBIDFIDEH(nCNLJOAEJGK2.HMAFMFPMMAA, nCNLJOAEJGK2.PDJKLHDPGMC, nCNLJOAEJGK3.HMAFMFPMMAA, nCNLJOAEJGK3.PDJKLHDPGMC);
				if (num3 > num4)
				{
					num = item;
				}
			}
		}
		if (num != 0)
		{
			OutputGrid.Value.Add(num);
		}
		JNIOMFNJBID.EJCOJJOOHFG(result);
		return ReturnAndGetResult(ref OutputGrid, t);
	}

	private void CheckSoccerAround(NCNLJOAEJGK soccerGrid)
	{
		RequireDirection = 0;
		(ushort, ushort, uint) tuple = default;
		foreach (var item in GoalGrid)
		{
			if (item.gridY == soccerGrid.PDJKLHDPGMC)
			{
				tuple = item;
				break;
			}
		}
		if (tuple.Item3 == 0)
		{
			NKPCJIMOOLG.HCACLDKOOCC("ActionSoccerResult error occured, 未在和足球平行的格子上,找到球门 !!!!");
			return;
		}
		int num = tuple.Item1 - soccerGrid.HMAFMFPMMAA;
		NCNLJOAEJGK nCNLJOAEJGK = m_GridMap.KOABAJHAPNJ((ushort)(soccerGrid.HMAFMFPMMAA + CGEMHMDNGBH.MINEBGHIHKO(num)), soccerGrid.PDJKLHDPGMC);
		if (!Unique.HKCCDPJNJKL(mBattleField.GCHKIALMBPP.HIHGMJKGBID(nCNLJOAEJGK.GPNEDNDNELJ), out var FJLPDJOIEAI) || !IsBlockObject(FJLPDJOIEAI))
		{
			return;
		}
		bool flag = IsBlockDir(1);
		bool flag2 = IsBlockDir(-1);
		if (!(flag & flag2))
		{
			if (flag)
			{
				RequireDirection = 2;
			}
			else if (flag2)
			{
				RequireDirection = 1;
			}
			else
			{
				RequireDirection = 3;
			}
		}
		bool IsBlockDir(int offsetY)
		{
			NCNLJOAEJGK nCNLJOAEJGK2 = m_GridMap.KOABAJHAPNJ(soccerGrid.HMAFMFPMMAA, (ushort)(soccerGrid.PDJKLHDPGMC + offsetY));
			if (nCNLJOAEJGK2 != null)
			{
				if (!m_GridMap.BJLHJLFKMMM(nCNLJOAEJGK2))
				{
					return true;
				}
				_ = Unique.HKCCDPJNJKL(mBattleField.GCHKIALMBPP.HIHGMJKGBID(nCNLJOAEJGK2.GPNEDNDNELJ), out var FJLPDJOIEAI2) & IsBlockObject(FJLPDJOIEAI2);
				return true;
			}
			return true;
		}
	}

	private bool IsBlockObject(Unique objUid)
	{
		KPMGCBPIFBH kPMGCBPIFBH = mBattleField.IDHPIPJFOED.DNBBMBFIJIP(objUid);
		if (kPMGCBPIFBH == null || kPMGCBPIFBH.LADOMFNPHAO)
		{
			return false;
		}
		if (!kPMGCBPIFBH.OCKGAKBIJOF<AGECHJHCAIN>())
		{
			return false;
		}
		if (kPMGCBPIFBH.HPMLIOLJFFH != m_BattleOwner.HPMLIOLJFFH && kPMGCBPIFBH.GHJAMLFPGLG())
		{
			return true;
		}
		return false;
	}

	private bool CheckSoccerDirValid(NCNLJOAEJGK moveGrid, NCNLJOAEJGK soccerGrid)
	{
		if (RequireDirection == 0 || moveGrid.GPNEDNDNELJ == soccerGrid.GPNEDNDNELJ)
		{
			return true;
		}
		int num = CGEMHMDNGBH.GILFOBPFLDA(soccerGrid.HMAFMFPMMAA - moveGrid.HMAFMFPMMAA);
		int num2 = CGEMHMDNGBH.GILFOBPFLDA(soccerGrid.PDJKLHDPGMC - moveGrid.PDJKLHDPGMC);
		if (num > num2)
		{
			return false;
		}
		if (2 == RequireDirection)
		{
			return soccerGrid.PDJKLHDPGMC > moveGrid.PDJKLHDPGMC;
		}
		if (1 == RequireDirection)
		{
			return moveGrid.PDJKLHDPGMC > soccerGrid.PDJKLHDPGMC;
		}
		return num2 >= num;
	}

	private int GetDistForGoal(NCNLJOAEJGK moveGrid, NCNLJOAEJGK soccerGrid, uint knockDist)
	{
		if (soccerGrid.GPNEDNDNELJ == moveGrid.GPNEDNDNELJ)
		{
			return int.MaxValue;
		}
		int num = soccerGrid.HMAFMFPMMAA - moveGrid.HMAFMFPMMAA;
		int num2 = soccerGrid.PDJKLHDPGMC - moveGrid.PDJKLHDPGMC;
		while (knockDist != 0)
		{
			uint iHCHOJFOAAJ = ((CGEMHMDNGBH.GILFOBPFLDA(num2) < CGEMHMDNGBH.GILFOBPFLDA(num)) ? OEOECJDKKGM.OOMJHFMKNCA((ushort)(soccerGrid.HMAFMFPMMAA + knockDist * CGEMHMDNGBH.MINEBGHIHKO(num)), soccerGrid.PDJKLHDPGMC) : OEOECJDKKGM.OOMJHFMKNCA(soccerGrid.HMAFMFPMMAA, (ushort)(soccerGrid.PDJKLHDPGMC + knockDist * CGEMHMDNGBH.MINEBGHIHKO(num2))));
			NCNLJOAEJGK nCNLJOAEJGK = m_GridMap.EFNOKNLJFLE(iHCHOJFOAAJ);
			if (nCNLJOAEJGK != null && m_GridMap.BJLHJLFKMMM(nCNLJOAEJGK))
			{
				return GetGoalDist(nCNLJOAEJGK);
			}
			knockDist--;
		}
		return GetGoalDist(soccerGrid);
	}

	private uint GetSoccerSkillMoveDist(KPMGCBPIFBH soccerObj)
	{
		bool flag = CNCNIMPHOAM.FCNOILMJIOH(m_Context, m_BattleOwner, soccerObj, SkillID.Value, HMHJGGHPKBG: false) | CNCNIMPHOAM.NACPKCDFNDG(m_BattleOwner, soccerObj, SkillID.Value);
		uint num;
		if (soccerObj.JMJGDAGECHD(DevelopProperty.WillValue) <= 0)
		{
			num = GetMoveDist(70272012);
		}
		else
		{
			num = ((!flag) ? GetMoveDist(70272011) : GetMoveDist(70272012));
		}
		return num / 100;
	}

	private int GetGoalDist(NCNLJOAEJGK grid)
	{
		int num = int.MaxValue;
		if (grid == null || grid.AFLEEEPAHJC || grid.LJENIPPOOHC || !m_GridMap.BJLHJLFKMMM(grid))
		{
			return num;
		}
		foreach (var item in GoalGrid)
		{
			int num2 = OEOECJDKKGM.MKPBIDFIDEH(grid.HMAFMFPMMAA, grid.PDJKLHDPGMC, item.gridX, item.gridY);
			if (num2 < num)
			{
				num = num2;
			}
		}
		return num;
	}

	private uint GetMoveDist(int tableId)
	{
		return (uint)(((int?)LKPKEOCIFAI.NILHOFNNNJI.GetDataById(tableId)?.CBMMNJHIOLH) ?? (-1));
	}

	private bool GetGoal()
	{
		StageSide stageSide = m_BattleOwner.HPMLIOLJFFH;
		int num = ((stageSide != StageSide.Player1) ? 10014 : 10013);
		GoalGrid.Clear();
		List<JMCEDPNENBP> JPFCMHEDDEJ = global::CBJBMMNFNCJ<List<JMCEDPNENBP>>.BPNNBLKPKGL();
		mBattleField.IIDJNMIKFKM.FMBCMHKFOBP(ref JPFCMHEDDEJ);
		foreach (JMCEDPNENBP item in JPFCMHEDDEJ)
		{
			if (item.FMOLDHPPOGG == num && item.IMKDJEACHCK != null)
			{
				uint[] lEEHDNDNNNK = item.IMKDJEACHCK.NPODFIPPNFM.LEEHDNDNNNK;
				foreach (uint num2 in lEEHDNDNNNK)
				{
					GoalGrid.Add((OEOECJDKKGM.PNLPOAPCPPF(num2), OEOECJDKKGM.MGPCLHCKCHA(num2), num2));
				}
				break;
			}
		}
		JNIOMFNJBID.EJCOJJOOHFG(JPFCMHEDDEJ);
		return GoalGrid.Count > 0;
	}
}
