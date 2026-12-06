using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;
using GF2.Data;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

internal class SelectorCustomCompositeNode : FilterAction
{
	public SharedListOfPropertyRole InputRoles;

	public SharedInt TimeCount;

	public SharedSkillID SkillId;

	public SharedBool OutputIsPriority;

	public SharedBool OutputIsDefault;

	public SharedListOfPropertyRole OutputRoles;

	[Tooltip("调试用")]
	public uint DebugTableId;

	public override TaskStatus OnUpdate()
	{
		OutputIsDefault.Value = false;
		DHNPOBCKALI aiStrategyData = GetAiStrategyData(out var isDefault);
		if (isDefault)
		{
			OutputIsDefault.Value = true;
			return TaskStatus.Success;
		}
		if (aiStrategyData == null)
		{
			if (m_Context.EEJDOMEICDN.OIFJCLCEMOH)
			{
				NKPCJIMOOLG.GNFCOGGNDKE($"SelectorCustomCompositeNode {m_BattleOwner.MOLMKCBPIAH} 未找到技能:{SkillId.Value}的条件策略");
			}
			return TaskStatus.Failure;
		}
		if (aiStrategyData.IHAAMANEKNM == 0)
		{
			OutputIsDefault.Value = true;
			return TaskStatus.Success;
		}
		if (!OutputIsPriority.IsNone)
		{
			OutputIsPriority.Value = aiStrategyData.MOKPONPGBCE;
		}
		GetAndCache(ref OutputRoles, out var t);
		List<Unique> foreachCache = GetForeachCache(InputRoles);
		switch (aiStrategyData.IHAAMANEKNM)
		{
		case 1:
			SelectorPropertyTarget(foreachCache, aiStrategyData);
			break;
		case 2:
			SelectorFindHasBuffTypeTarget(foreachCache, aiStrategyData);
			break;
		case 3:
			SelectorFindHasWeaknessTarget(foreachCache, aiStrategyData);
			break;
		case 4:
			SelectorLinearNearestTargetV1(foreachCache, aiStrategyData);
			break;
		case 5:
			FilterElementSkillRole(foreachCache, aiStrategyData);
			break;
		default:
			NKPCJIMOOLG.HCACLDKOOCC($"SelectorCustomCompositeNode 发生错误, {DHNPOBCKALI.GGJEMGOCFIM} 表Id:{aiStrategyData.BJHIGAPDGBP} 未知的类型:{aiStrategyData.IHAAMANEKNM} 请检查Args字段:");
			break;
		}
		return ReturnAndGetResult(ref OutputRoles, t);
	}

	private DHNPOBCKALI GetAiStrategyData(out bool isDefault)
	{
		isDefault = false;
		if (DebugTableId != 0)
		{
			return LKPKEOCIFAI.MDHNJHFBAIP.GetDataById(DebugTableId);
		}
		m_BattleOwner.CIDMEPDFGNC(out MACPFNOHLDH AAKDAINNPBB);
		if (AAKDAINNPBB.PLEBFMIJEPB == null)
		{
			return null;
		}
		isDefault = AAKDAINNPBB.PLEBFMIJEPB.CHPODKEIAMO == NPJNHBGDNBJ.None;
		if (AAKDAINNPBB.PLEBFMIJEPB.MBHMFOJHHHP.Count > 0)
		{
			if (AAKDAINNPBB.PLEBFMIJEPB.CHPODKEIAMO != NPJNHBGDNBJ.Priority)
			{
				int value = TimeCount.Value;
				int index = value % AAKDAINNPBB.PLEBFMIJEPB.MBHMFOJHHHP.Count;
				LFFIFCCLOGH lFFIFCCLOGH = AAKDAINNPBB.PLEBFMIJEPB.MBHMFOJHHHP.get_Item(index);
				uint bOEJKPDMCBH = lFFIFCCLOGH.BOEJKPDMCBH;
				uint mPJEEGAGBPE = lFFIFCCLOGH.MPJEEGAGBPE;
				if (bOEJKPDMCBH != SkillId.Value)
				{
					NKPCJIMOOLG.HCACLDKOOCC($"AiSystem {m_BattleOwner.MOLMKCBPIAH} Ai策略[时间轴],第{value}次对应的技能不是{SkillId.Value} 而是:{lFFIFCCLOGH.BOEJKPDMCBH}");
					foreach (LFFIFCCLOGH item in AAKDAINNPBB.PLEBFMIJEPB.MBHMFOJHHHP)
					{
						if (item.BOEJKPDMCBH == SkillId.Value)
						{
							mPJEEGAGBPE = item.MPJEEGAGBPE;
							break;
						}
					}
				}
				return LKPKEOCIFAI.MDHNJHFBAIP.GetDataById(mPJEEGAGBPE);
			}
			foreach (LFFIFCCLOGH item2 in AAKDAINNPBB.PLEBFMIJEPB.MBHMFOJHHHP)
			{
				if (item2.BOEJKPDMCBH == SkillId.Value)
				{
					return LKPKEOCIFAI.MDHNJHFBAIP.GetDataById(item2.MPJEEGAGBPE);
				}
			}
		}
		return null;
	}

	private void SelectorPropertyTarget(List<Unique> roles, DHNPOBCKALI data)
	{
		if (!(data.HBGAEJJJOLO is EPINLINLKAB ePINLINLKAB))
		{
			return;
		}
		DevelopProperty bGKPJEDGPHK = (DevelopProperty)ePINLINLKAB.BGKPJEDGPHK;
		DevelopProperty kKMKFNEFHPK = (DevelopProperty)ePINLINLKAB.KKMKFNEFHPK;
		int? mostVal = null;
		foreach (Unique role in roles)
		{
			KPMGCBPIFBH kPMGCBPIFBH = mBattleField.IDHPIPJFOED.DNBBMBFIJIP(role);
			if (kPMGCBPIFBH != null)
			{
				int rolePropertyValue = GetRolePropertyValue(kPMGCBPIFBH, bGKPJEDGPHK, kKMKFNEFHPK);
				FilterMaxOrMin(rolePropertyValue, ref mostVal, ePINLINLKAB.GANGKMBMCBA, role, ePINLINLKAB.MHLMAMDLDGO);
			}
		}
	}

	private void SelectorFindHasBuffTypeTarget(List<Unique> roles, DHNPOBCKALI data)
	{
		LLOGLBJIMOA hBGAEJJJOLO;
		if (!((hBGAEJJJOLO = data.HBGAEJJJOLO) is PJDMDIGELBP))
		{
			return;
		}
		PJDMDIGELBP aiNodeParam = (PJDMDIGELBP)(object)hBGAEJJJOLO;
		List<EGIAOLOPOLM> list = global::CBJBMMNFNCJ<List<EGIAOLOPOLM>>.BPNNBLKPKGL();
		foreach (Unique role in roles)
		{
			KPMGCBPIFBH kPMGCBPIFBH = mBattleField.IDHPIPJFOED.DNBBMBFIJIP(role);
			if (kPMGCBPIFBH == null || !kPMGCBPIFBH.CIDMEPDFGNC(out PAHBFDAMEIH AAKDAINNPBB))
			{
				continue;
			}
			AAKDAINNPBB.OCLCEHELBIM(aiNodeParam.NFFKJPBFJEF, list);
			if ((!aiNodeParam.AOPLGLFGGIA) ? (list.Count == 0) : CompareRet(list.Count))
			{
				OutputRoles.Value.Add(role);
				if (aiNodeParam.GANGKMBMCBA)
				{
					break;
				}
			}
		}
		JNIOMFNJBID.EJCOJJOOHFG(list);
		bool CompareRet(int cnt)
		{
			return ((BTCompareType)aiNodeParam.NOCFCDPFKMN) switch
			{
				BTCompareType.LessThan => cnt < aiNodeParam.AOILAFNNPMO, 
				BTCompareType.LessThanOrEqualTo => cnt <= aiNodeParam.AOILAFNNPMO, 
				BTCompareType.EqualTo => cnt == aiNodeParam.AOILAFNNPMO, 
				BTCompareType.NotEqualTo => cnt != aiNodeParam.AOILAFNNPMO, 
				BTCompareType.GreaterThanOrEqualTo => cnt >= aiNodeParam.AOILAFNNPMO, 
				BTCompareType.GreaterThan => cnt > aiNodeParam.AOILAFNNPMO, 
				_ => false, 
			};
		}
	}

	private void SelectorFindHasWeaknessTarget(List<Unique> roles, DHNPOBCKALI data)
	{
		if (!(data.HBGAEJJJOLO is KOEOHDEJKKK { EFGPFIDHMIO: var eFGPFIDHMIO } kOEOHDEJKKK))
		{
			return;
		}
		foreach (Unique role in roles)
		{
			if ((mBattleField.IDHPIPJFOED.DNBBMBFIJIP(role).LMBCPBEHLAE() & eFGPFIDHMIO) != 0 == kOEOHDEJKKK.ICCKPNKGKMJ)
			{
				OutputRoles.Value.Add(role);
				if (kOEOHDEJKKK.GANGKMBMCBA)
				{
					break;
				}
			}
		}
	}

	private void SelectorLinearNearestTargetV1(List<Unique> roles, DHNPOBCKALI data)
	{
		if (!(data.HBGAEJJJOLO is IGCNLBGLDKE iGCNLBGLDKE))
		{
			return;
		}
		StageSide gGNMENPODEC = m_BattleOwner.HPMLIOLJFFH;
		NCNLJOAEJGK end = m_BattleOwner.BHHDFGNPJGE;
		int? mostVal = null;
		foreach (Unique role in roles)
		{
			KPMGCBPIFBH kPMGCBPIFBH = mBattleField.IDHPIPJFOED.DNBBMBFIJIP(role);
			if (kPMGCBPIFBH != null)
			{
				StageSide pNFHNANPDMG = kPMGCBPIFBH.HPMLIOLJFFH;
				bool flag = false;
				if (iGCNLBGLDKE.ECFMGKKFGDM == 0)
				{
					flag = true;
				}
				else if (iGCNLBGLDKE.ECFMGKKFGDM == 1 && FEIGEFKHBMM.KNHLHBEEDKK(pNFHNANPDMG, gGNMENPODEC))
				{
					flag = true;
				}
				else if (iGCNLBGLDKE.ECFMGKKFGDM == 2 && FEIGEFKHBMM.OOGGGLJHJKG(pNFHNANPDMG, gGNMENPODEC))
				{
					flag = true;
				}
				if (flag)
				{
					int curVal = FilterAction.CalculateGridPointLength(kPMGCBPIFBH.BHHDFGNPJGE, end);
					FilterMaxOrMin(curVal, ref mostVal, iGCNLBGLDKE.GANGKMBMCBA, role, !iGCNLBGLDKE.PLBOMGLCENC);
				}
			}
		}
	}

	private void FilterElementSkillRole(List<Unique> roles, DHNPOBCKALI data)
	{
		if (!(data.HBGAEJJJOLO is FJHKKIKDGPC fJHKKIKDGPC))
		{
			return;
		}
		foreach (Unique role in roles)
		{
			KPMGCBPIFBH kPMGCBPIFBH = mBattleField.IDHPIPJFOED.DNBBMBFIJIP(role);
			if (kPMGCBPIFBH == null || !kPMGCBPIFBH.CIDMEPDFGNC(out JHPMCBGCEDG AAKDAINNPBB))
			{
				continue;
			}
			int num = -1;
			if (MEIMFDABNLB.Preset == AAKDAINNPBB.MIABCLNMFMN.EIJECAKIIIM)
			{
				HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(AAKDAINNPBB.MIABCLNMFMN.OMPKIALFHKL, ignoreEmpty: true);
				if (dataById != null)
				{
					num = (int)dataById.BGNGHDPGLFL;
				}
			}
			else
			{
				PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(AAKDAINNPBB.MIABCLNMFMN.OMPKIALFHKL, ignoreEmpty: true);
				if (dataById2 != null)
				{
					num = (int)dataById2.BGNGHDPGLFL;
				}
			}
			if (num == -1 || num != fJHKKIKDGPC.BGNGHDPGLFL)
			{
				continue;
			}
			if (fJHKKIKDGPC.GANGKMBMCBA && OutputRoles.Value.Count != 0)
			{
				if (OutputRoles.Value.get_Item(0).BitId < role.BitId)
				{
					OutputRoles.Value.set_Item(0, role);
				}
			}
			else
			{
				OutputRoles.Value.Add(role);
			}
		}
	}

	private bool FilterMaxOrMin(int curVal, ref int? mostVal, bool singleResult, Unique objId, bool isSelectMax)
	{
		if (!mostVal.HasValue)
		{
			OutputRoles.Value.Add(objId);
			mostVal = curVal;
			return true;
		}
		if (isSelectMax)
		{
			if (curVal < mostVal)
			{
				return false;
			}
		}
		else if (curVal > mostVal)
		{
			return false;
		}
		if (curVal == mostVal)
		{
			if (singleResult)
			{
				return false;
			}
			OutputRoles.Value.Add(objId);
			return true;
		}
		mostVal = curVal;
		OutputRoles.Value.Clear();
		OutputRoles.Value.Add(objId);
		return true;
	}
}
