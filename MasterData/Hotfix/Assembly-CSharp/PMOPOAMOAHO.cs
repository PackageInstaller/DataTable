using System;
using Unity.Profiling;

public class PMOPOAMOAHO : NNMDFGDHBIO
{
	private enum KKLHPDOADFJ
	{
		FrameStart,
		FrameUpdate,
		FrameEnd
	}

	private readonly JJLHGCCHEDD[] HKBKDILHFNJ = new JJLHGCCHEDD[16];

	private DMIHKOCAINA GMGDCLJMDPN;

	public DMIHKOCAINA KKKCENBMFKI => GMGDCLJMDPN;

	public static T GADLNOPEHOM<T>() where T : JJLHGCCHEDD
	{
		PMOPOAMOAHO pMOPOAMOAHO = DMAIBPDOCDD.FDBKGLOJOMP;
		if (pMOPOAMOAHO == null)
		{
			return null;
		}
		JJLHGCCHEDD[] hKBKDILHFNJ = pMOPOAMOAHO.HKBKDILHFNJ;
		for (int i = 0; i < hKBKDILHFNJ.Length; i++)
		{
			if (hKBKDILHFNJ[i] is T result)
			{
				return result;
			}
		}
		return null;
	}

	private static void LNKGGAMBIDN(JJLHGCCHEDD HLIPHBIPNJE, KKLHPDOADFJ AHBNDPBCEGH, float PHLIBECGKMO)
	{
		using (new ProfilerMarker(HLIPHBIPNJE.KKOEHKINBAI).Auto())
		{
			if (HLIPHBIPNJE == null)
			{
				return;
			}
			try
			{
				switch (AHBNDPBCEGH)
				{
				case KKLHPDOADFJ.FrameUpdate:
					HLIPHBIPNJE.ANFGKNDPANM(PHLIBECGKMO);
					break;
				case KKLHPDOADFJ.FrameStart:
					HLIPHBIPNJE.PAKCEIGMFDA();
					break;
				default:
					HLIPHBIPNJE.NHLCAJHFPLF();
					break;
				}
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
			}
		}
	}

	public override void BIAFEHHDHEF()
	{
		GMGDCLJMDPN = DMIHKOCAINA.DPKIFEBIKEK(DMAIBPDOCDD.GLGAAMDOICB);
		OACLLBBOHCP<PEMFKELGDOC>();
		OACLLBBOHCP<KOHAGOENEEJ>();
		OACLLBBOHCP<IGJOJNHDBNA>();
		OACLLBBOHCP<GBKHGKCNLLH>();
		OACLLBBOHCP<JEHKGONBNID>();
		OACLLBBOHCP<FJIPHGHOFHN>();
		OACLLBBOHCP<MDGOFGHHONG>();
		OACLLBBOHCP<CBHCLJLEOOO>();
		OACLLBBOHCP<PNFIPJOHGPC>();
		OACLLBBOHCP<IPMMOEODDHL>();
		OACLLBBOHCP<GPGCCNAJCIN>();
		OACLLBBOHCP<FPMDKMGFNJP>();
		OACLLBBOHCP<PAPAPGHMFAH>();
		MIDDBOIFEIK(OACLLBBOHCP<INDCODIBHHM>(), "DarKovVolumeTriggerSystem");
		OACLLBBOHCP<MADPHEKFNMM>();
		MIDDBOIFEIK(OACLLBBOHCP<JLIMJEELNFH>(), "DarKovPresentStageSystem");
		JJLHGCCHEDD[] hKBKDILHFNJ = HKBKDILHFNJ;
		foreach (JJLHGCCHEDD jJLHGCCHEDD in hKBKDILHFNJ)
		{
			if (jJLHGCCHEDD != null)
			{
				jJLHGCCHEDD.DNGOOEBKGBL(GMGDCLJMDPN);
				jJLHGCCHEDD.LPGHBBNLIFA();
			}
		}
	}

	public override void HFDIIEGCJFF()
	{
		PCLEPDCFHKD();
		GMGDCLJMDPN?.CIHOBLAFLGL();
		GMGDCLJMDPN = null;
	}

	public override void DMACILDKJIL()
	{
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (GMGDCLJMDPN == null)
		{
			return;
		}
		GMGDCLJMDPN.HIAOJFFNJJP.LLOGMAMPFNI(PHLIBECGKMO, GMGDCLJMDPN.KFFDPKCLPJH.JPAMMJKHJGE);
		ANONFFFAHIH.OKLKJLAPMGP(PHLIBECGKMO);
		bool flag = ANONFFFAHIH.EJCBMNDMHIE;
		float pHLIBECGKMO = PHLIBECGKMO;
		if (flag)
		{
			GMGDCLJMDPN.KFFDPKCLPJH.GPJCEFMIMFH();
		}
		else
		{
			pHLIBECGKMO = GMGDCLJMDPN.KFFDPKCLPJH.JLDEADOIBLM(PHLIBECGKMO);
		}
		using (new ProfilerMarker("SystemCall.FrameStart").Auto())
		{
			for (int i = 0; i < HKBKDILHFNJ.Length; i++)
			{
				LNKGGAMBIDN(HKBKDILHFNJ[i], KKLHPDOADFJ.FrameStart, pHLIBECGKMO);
			}
		}
		using (new ProfilerMarker("SystemCall.FrameUpdate").Auto())
		{
			for (int j = 0; j < HKBKDILHFNJ.Length; j++)
			{
				JJLHGCCHEDD jJLHGCCHEDD = HKBKDILHFNJ[j];
				if (jJLHGCCHEDD != null && (!flag || jJLHGCCHEDD.PNGDGPHKMAF))
				{
					KNNGIKHOMDP kNNGIKHOMDP = new KNNGIKHOMDP(GMGDCLJMDPN.HIAOJFFNJJP);
					LNKGGAMBIDN(jJLHGCCHEDD, KKLHPDOADFJ.FrameUpdate, pHLIBECGKMO);
					kNNGIKHOMDP.FDHMAAJLGKP(j, jJLHGCCHEDD);
				}
			}
		}
	}

	public T OACLLBBOHCP<T>() where T : JJLHGCCHEDD, new()
	{
		for (int i = 0; i < HKBKDILHFNJ.Length; i++)
		{
			if (HKBKDILHFNJ[i] == null)
			{
				HKBKDILHFNJ[i] = new T();
				return HKBKDILHFNJ[i] as T;
			}
			if (HKBKDILHFNJ[i] is T result)
			{
				return result;
			}
		}
		return null;
	}

	private static void MIDDBOIFEIK(JJLHGCCHEDD HLIPHBIPNJE, string LOFOELMBDBM)
	{
		if (HLIPHBIPNJE == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarKovSystemManager] system register failed, run \"DarkZone/生成枚举类型映射关系\": name={0}", LOFOELMBDBM);
		}
	}

	public static T KKEFBKJAOGA<T>() where T : JJLHGCCHEDD, new()
	{
		PMOPOAMOAHO pMOPOAMOAHO = DMAIBPDOCDD.FDBKGLOJOMP;
		if (pMOPOAMOAHO == null)
		{
			return null;
		}
		return pMOPOAMOAHO.OACLLBBOHCP<T>();
	}

	private void PCLEPDCFHKD()
	{
		for (int i = 0; i < HKBKDILHFNJ.Length; i++)
		{
			if (HKBKDILHFNJ[i] != null)
			{
				HKBKDILHFNJ[i].GCOIBHGFMOC();
				HKBKDILHFNJ[i] = null;
			}
		}
	}

	public override void IFEOEGOLKAI(float PHLIBECGKMO)
	{
		using (new ProfilerMarker("SystemCall.FrameEnd").Auto())
		{
			if (GMGDCLJMDPN != null)
			{
				KNNGIKHOMDP kNNGIKHOMDP = new KNNGIKHOMDP(GMGDCLJMDPN.HIAOJFFNJJP);
				for (int i = 0; i < HKBKDILHFNJ.Length; i++)
				{
					LNKGGAMBIDN(HKBKDILHFNJ[i], KKLHPDOADFJ.FrameEnd, PHLIBECGKMO);
				}
				kNNGIKHOMDP.OFCHJEBIIKP(OCCKGIHAAML.FrameEnd);
				GMGDCLJMDPN.HIAOJFFNJJP.PPPDJAGLCNH();
			}
		}
	}
}
