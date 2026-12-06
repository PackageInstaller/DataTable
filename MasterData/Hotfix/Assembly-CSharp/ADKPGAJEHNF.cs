using System.Collections.Generic;
using CommonFrameWork;

public static class ADKPGAJEHNF
{
	internal static PHOLGLFPJLJ NNAPDDIAKGO(LGCMJAFPENO JLBPPCKLMMJ, uint PAPNJOHELJJ, IDFNHLFDEMO CNIAKPFKFJF, uint IGHCJCMJNLC)
	{
		if (JLBPPCKLMMJ == null || JLBPPCKLMMJ.PGKHFAIIAJA == null || PAPNJOHELJJ == 0)
		{
			return null;
		}
		PHOLGLFPJLJ result = null;
		int num = 0;
		for (int i = 0; i < JLBPPCKLMMJ.PGKHFAIIAJA.Count; i++)
		{
			PHOLGLFPJLJ pHOLGLFPJLJ = JLBPPCKLMMJ.PGKHFAIIAJA.get_Item(i);
			if (pHOLGLFPJLJ != null && pHOLGLFPJLJ.GICFPAGICGE == PAPNJOHELJJ && pHOLGLFPJLJ.MMDABBJGEAC == CNIAKPFKFJF)
			{
				if (pHOLGLFPJLJ.PLICOCCGIGE == IGHCJCMJNLC)
				{
					return pHOLGLFPJLJ;
				}
				result = pHOLGLFPJLJ;
				num++;
			}
		}
		if (num != 1)
		{
			return null;
		}
		return result;
	}

	public static bool EJFKOLNJNDA(out FPICFBDDLLD DMLAAAJAFLL)
	{
		DMLAAAJAFLL = null;
		NAOGBCEJCKK nAOGBCEJCKK = DMAIBPDOCDD.MHLBKMBMMJI?.CEHFLNFNONE;
		uint num = nAOGBCEJCKK?.AIFCEJLKKGL ?? 0;
		if (num == 0)
		{
			num = nAOGBCEJCKK?.HJIANIHGBOK ?? 0;
		}
		if (num == 0)
		{
			return false;
		}
		if (nAOGBCEJCKK != null && nAOGBCEJCKK.IGOLOKJJOJP)
		{
			PHOLGLFPJLJ pHOLGLFPJLJ = Singleton<MHJIIPMGNOD>.Instance.JHKGMPMLCAI(nAOGBCEJCKK.KNFCBDDMIEK);
			if (pHOLGLFPJLJ != null && pHOLGLFPJLJ.GICFPAGICGE == num)
			{
				DMLAAAJAFLL = new FPICFBDDLLD(pHOLGLFPJLJ, nAOGBCEJCKK.DCPIBFHOHJJ, DHECAFCMFKM: false);
				return true;
			}
		}
		uint num2 = Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML;
		LGCMJAFPENO jLBPPCKLMMJ = Singleton<MHJIIPMGNOD>.Instance.JNFHFKHBFNE(num2);
		IDFNHLFDEMO cNIAKPFKFJF = Singleton<MHJIIPMGNOD>.Instance.NJCFDNEEOFE();
		uint iGHCJCMJNLC = Singleton<MHJIIPMGNOD>.Instance.MPKEECDGHAO(num2, cNIAKPFKFJF);
		PHOLGLFPJLJ pHOLGLFPJLJ2 = NNAPDDIAKGO(jLBPPCKLMMJ, num, cNIAKPFKFJF, iGHCJCMJNLC);
		if (pHOLGLFPJLJ2 == null)
		{
			return false;
		}
		List<uint> list = new List<uint>();
		List<ESEndgameProtocolSelectionData> list2 = Singleton<MHJIIPMGNOD>.Instance.JCIMDIPECGO(num2, pHOLGLFPJLJ2.PLICOCCGIGE);
		for (int i = 0; i < list2.Count; i++)
		{
			ESEndgameProtocolSelectionData eSEndgameProtocolSelectionData = list2.get_Item(i);
			if (eSEndgameProtocolSelectionData != null && eSEndgameProtocolSelectionData.EffectId != 0)
			{
				list.Add(eSEndgameProtocolSelectionData.EffectId);
			}
		}
		DMLAAAJAFLL = new FPICFBDDLLD(pHOLGLFPJLJ2, list, DHECAFCMFKM: true);
		return true;
	}
}
