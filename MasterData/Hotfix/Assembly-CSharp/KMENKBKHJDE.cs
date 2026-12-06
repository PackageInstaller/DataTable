using System;
using System.Collections.Generic;
using UnityEngine;

public static class KMENKBKHJDE
{
	public static IFFKOMPCMJO HLCMLHODOEA(ELAPDEDAMPL BHKOGGJAKCO)
	{
		NKHLABCOKNA nKHLABCOKNA = BHKOGGJAKCO?.ICPENDHLJIM?.LLECENAFMBE;
		if (BHKOGGJAKCO?.LDFLGEGOBLD != null || nKHLABCOKNA == null || nKHLABCOKNA.HNOBDDMAMNP.IJIKJPIEEGG != BNHJPKNHGOC.VolleyFire || nKHLABCOKNA.BJAKBBCDHGF == null)
		{
			return null;
		}
		IFFKOMPCMJO iFFKOMPCMJO = new IFFKOMPCMJO(Debug.LogException);
		FBEBMCGNPJG fBEBMCGNPJG = iFFKOMPCMJO.HBADCEFODGB(BHKOGGJAKCO.CHOJAILHNIJ.GPNEDNDNELJ, nKHLABCOKNA.HCJPPENCLFB);
		List<IPCJELAACNL> list = new List<IPCJELAACNL>();
		HashSet<long> hashSet = new HashSet<long> { BHKOGGJAKCO.CHOJAILHNIJ.GPNEDNDNELJ };
		JPIBEPHOMCD jPIBEPHOMCD = BHKOGGJAKCO.IMGJCKONECM.DKOAFMOOAJI;
		GEDOJPFMCMG gEDOJPFMCMG = BHKOGGJAKCO.CHOJAILHNIJ as GEDOJPFMCMG;
		try
		{
			foreach (GGIAAFEAFKI item2 in nKHLABCOKNA.BJAKBBCDHGF)
			{
				if (item2 == null || !hashSet.Add(item2.GPNEDNDNELJ))
				{
					Debug.LogWarning("[VolleySkill] 忽略空、重复或与本体共用行动角色的齐射参与者。");
					continue;
				}
				if (!(jPIBEPHOMCD.FCEHIPINJJN(item2.GPNEDNDNELJ) is BALGKLDJEIK { GFBBPOKJGNF: GFBBPOKJGNF.kAlive, AEMIODFJKKJ: not null } bALGKLDJEIK) || bALGKLDJEIK.AEMIODFJKKJ.JLJJLHALGAD == null || bALGKLDJEIK.KOPOLCBDIDH == null || (gEDOJPFMCMG != null && bALGKLDJEIK.BNFMIPDHKBK != gEDOJPFMCMG.BNFMIPDHKBK))
				{
					Debug.LogWarning($"[VolleySkill] 召唤物 {item2.GPNEDNDNELJ} 无法参与本次表演，跳过。");
					continue;
				}
				KOOFPOAHCEA kOOFPOAHCEA = null;
				FBEBMCGNPJG fBEBMCGNPJG2 = null;
				try
				{
					NKHLABCOKNA nKHLABCOKNA2 = nKHLABCOKNA.FEIHGHHAHHE(item2);
					kOOFPOAHCEA = new KOOFPOAHCEA(BHKOGGJAKCO.IMGJCKONECM, nKHLABCOKNA, nKHLABCOKNA2, bALGKLDJEIK);
					if (!kOOFPOAHCEA.AFFJPPPMDLD)
					{
						Debug.LogWarning($"[VolleySkill] 召唤物 {bALGKLDJEIK.GPNEDNDNELJ} 的 Timeline 构建失败，跳过。");
						continue;
					}
					fBEBMCGNPJG2 = iFFKOMPCMJO.HBADCEFODGB(bALGKLDJEIK.GPNEDNDNELJ, nKHLABCOKNA2.HCJPPENCLFB, PEPENMNKCJB: true);
					IPCJELAACNL item = BEBKIADNBIB.HPIEIMFHBDH(bALGKLDJEIK, nKHLABCOKNA2, kOOFPOAHCEA, fBEBMCGNPJG2, BHKOGGJAKCO.BCMPMEJIKCC, BHKOGGJAKCO.KOLJIPGDAKL);
					list.Add(item);
					kOOFPOAHCEA = null;
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
					fBEBMCGNPJG2?.EJBJELPPIMC(JEOCDBIGPGD: false);
				}
				finally
				{
					kOOFPOAHCEA?.GCOIBHGFMOC();
				}
			}
			if (list.Count == 0)
			{
				iFFKOMPCMJO.Dispose();
				return null;
			}
			BHKOGGJAKCO.NLJBGJNIKEG(fBEBMCGNPJG);
			iFFKOMPCMJO.Start(fBEBMCGNPJG);
			foreach (IPCJELAACNL item3 in list)
			{
				BHKOGGJAKCO.IMGJCKONECM.JBGLABAJHFF.PMGDPILBKOB(item3);
			}
			return iFFKOMPCMJO;
		}
		catch (Exception exception2)
		{
			Debug.LogException(exception2);
			iFFKOMPCMJO.CMDIPCEEPHO("召唤物齐射组构建失败");
			iFFKOMPCMJO.Dispose();
			return null;
		}
	}
}
