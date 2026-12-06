using System;
using System.Collections.Generic;
using SkillTimeline;

public class EGPIOCBMIII : BJNEEGGJKNG, OBMNMONDLEH, FHEAPIMMDMC
{
	private List<KAMACJICGHN> CPKNGONEFBO;

	private List<OODIILLDDNF> FDAILNGPDEG;

	private KFNPBPBEDDL GOMGELJFGEH;

	private BatchProjectileAsset OKDDFBFGIAE;

	private BatchProjectileConfig BLFMJCMIAML;

	public IReadOnlyList<ResultConfig> EDIOBOMOJAF => GOMGELJFGEH.CEKHKFINNAF;

	public bool OHGADCLNHAD => GOMGELJFGEH.NHMFCBDGKDF.IsDamageDivide;

	public double FJGEBJEBPJG
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}
	}

	public bool NOGLJMFNOCE
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public override IReadOnlyList<BFMOFAPDGPC> IIEHALINBPN => FDAILNGPDEG;

	protected override void KFNPOBNBJGA(double KHKEMDLALPD, float PHLIBECGKMO)
	{
		base.KFNPOBNBJGA(KHKEMDLALPD, PHLIBECGKMO);
		if (CPKNGONEFBO == null)
		{
			return;
		}
		foreach (KAMACJICGHN item in CPKNGONEFBO)
		{
			item.CAHHANAPPPC((float)KHKEMDLALPD);
		}
	}

	private void MPCNKJNKGOL()
	{
		IKCHAJCEOOO nAEMNHBEEAM = JOIDHDMLHHC();
		if (!JPGGJIDOMLD(nAEMNHBEEAM))
		{
			return;
		}
		int spawnCount = BLFMJCMIAML.SpawnCount;
		int[] iPHDFDKENFM = BLFMJCMIAML.CJCHJFKINPP();
		for (int i = 0; i < spawnCount; i++)
		{
			int cFABGGLCDGO = BatchProjectileConfig.GHMPPJJFJON(i, iPHDFDKENFM);
			DFGOOJIIJOP(nAEMNHBEEAM, cFABGGLCDGO);
		}
		if (CPKNGONEFBO.Count <= 0)
		{
			return;
		}
		double num = 0.0;
		foreach (KAMACJICGHN item in CPKNGONEFBO)
		{
			double num2 = item.FHGFCABIMMN;
			if (num2 > num)
			{
				num = num2;
			}
		}
		PDIGEBOOBDJ.Clip.duration = num;
		IMEHFOJFKKB.HBIFOLLIDPO();
	}

	public override void CBBMKKMGCCE()
	{
		IDEBLNIHNGP();
		base.CBBMKKMGCCE();
	}

	private IKCHAJCEOOO JOIDHDMLHHC()
	{
		if (IMEHFOJFKKB.HMCIPCHCCCH is GFKMDABLMPH gFKMDABLMPH)
		{
			return new IKCHAJCEOOO(gFKMDABLMPH.EJODENNLAPI);
		}
		if (IMEHFOJFKKB.HMCIPCHCCCH.BOJLBCHGMBD)
		{
			return new IKCHAJCEOOO(IMEHFOJFKKB.ABEJGPBLGOF.EFNOKNLJFLE(IMEHFOJFKKB.HMCIPCHCCCH.ADAMADEHEIE).DNDDFBCEICN);
		}
		return new IKCHAJCEOOO(IMEHFOJFKKB.HMCIPCHCCCH.MEPGNAHLAMK, IMEHFOJFKKB.HMCIPCHCCCH.MFEOIDBFDDN.EKOGLCCPAPK);
	}

	private void IDEBLNIHNGP()
	{
		if (CPKNGONEFBO == null)
		{
			return;
		}
		foreach (KAMACJICGHN item in CPKNGONEFBO)
		{
			item.GCOIBHGFMOC();
		}
		global::CBJBMMNFNCJ<List<KAMACJICGHN>>.ReleaseGlobal(CPKNGONEFBO);
		CPKNGONEFBO = null;
	}

	public override void GMEIEHPGMKC()
	{
		base.GMEIEHPGMKC();
		foreach (KAMACJICGHN item in CPKNGONEFBO)
		{
			item.GMEIEHPGMKC();
		}
	}

	private void DFGOOJIIJOP(IKCHAJCEOOO NAEMNHBEEAM, int CFABGGLCDGO)
	{
		OODIILLDDNF oODIILLDDNF = new OODIILLDDNF
		{
			DGOPIJBKFHA = GOMGELJFGEH.NHMFCBDGKDF.IsDamageDivide
		};
		GFKMDABLMPH gFKMDABLMPH = IMEHFOJFKKB.HMCIPCHCCCH as GFKMDABLMPH;
		if (gFKMDABLMPH == null && !IMEHFOJFKKB.HMCIPCHCCCH.BOJLBCHGMBD)
		{
			oODIILLDDNF.AEBGIGLHENM = IMEHFOJFKKB.HMCIPCHCCCH.MEPGNAHLAMK.GPNEDNDNELJ;
			oODIILLDDNF.EKOGLCCPAPK = IMEHFOJFKKB.HMCIPCHCCCH.MFEOIDBFDDN.EKOGLCCPAPK;
		}
		int num = ((GOMGELJFGEH.NHMFCBDGKDF.BirthTiming == JECEHEFJDCF.RandomTime) ? GOMGELJFGEH.NHMFCBDGKDF.RandomBirthTimeCount : 0);
		if (num > 0)
		{
			num = new Random().Next(1, num);
		}
		bool flag = false;
		if (gFKMDABLMPH != null)
		{
			oODIILLDDNF.DGOPIJBKFHA = false;
			flag = gFKMDABLMPH.EALEJMLPDDM;
		}
		KAMACJICGHN item = ((!flag) ? new KAMACJICGHN(NAEMNHBEEAM, oODIILLDDNF, GOMGELJFGEH, this, (float)GKAJGGPDEPI, num + CFABGGLCDGO) : new KAMACJICGHN(NAEMNHBEEAM, oODIILLDDNF, GOMGELJFGEH, this, (float)GKAJGGPDEPI, num + CFABGGLCDGO, DKICLCIGCOE: true));
		CPKNGONEFBO.Add(item);
		FDAILNGPDEG.Add(oODIILLDDNF);
	}

	private bool JPGGJIDOMLD(IKCHAJCEOOO NAEMNHBEEAM)
	{
		GDEKFHEBPLB dMLAAAJAFLL = IMEHFOJFKKB.HMCIPCHCCCH;
		BuffTierCondition buffTierCondition = GOMGELJFGEH.NHNGDLOBMPM;
		if (!IMEHFOJFKKB.ABEJGPBLGOF.GPKHBCJMCAF(dMLAAAJAFLL, buffTierCondition, NAEMNHBEEAM))
		{
			return false;
		}
		return true;
	}

	protected override void JAEBAIJIJNN(double KHKEMDLALPD, float PHLIBECGKMO)
	{
		base.JAEBAIJIJNN(KHKEMDLALPD, PHLIBECGKMO);
		if (CPKNGONEFBO == null)
		{
			return;
		}
		foreach (KAMACJICGHN item in CPKNGONEFBO)
		{
			item.CAHHANAPPPC((float)KHKEMDLALPD);
		}
	}

	public EGPIOCBMIII()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	public override void ENMHGBMHIGA()
	{
		base.ENMHGBMHIGA();
		GOMGELJFGEH = PDIGEBOOBDJ as KFNPBPBEDDL;
		OKDDFBFGIAE = PDIGEBOOBDJ as BatchProjectileAsset;
		BLFMJCMIAML = OKDDFBFGIAE.BatchConfig;
		if (GOMGELJFGEH != null && !(OKDDFBFGIAE == null))
		{
			CPKNGONEFBO = global::CBJBMMNFNCJ<List<KAMACJICGHN>>.BPNNBLKPKGL();
			CPKNGONEFBO.Clear();
			FDAILNGPDEG = global::CBJBMMNFNCJ<List<OODIILLDDNF>>.BPNNBLKPKGL();
			FDAILNGPDEG.Clear();
			MPCNKJNKGOL();
		}
	}

	protected override void NCIJNCJAONK(double KHKEMDLALPD, float PHLIBECGKMO)
	{
		base.NCIJNCJAONK(KHKEMDLALPD, PHLIBECGKMO);
		if (CPKNGONEFBO == null)
		{
			return;
		}
		foreach (KAMACJICGHN item in CPKNGONEFBO)
		{
			item.CAHHANAPPPC((float)KHKEMDLALPD);
		}
	}

	protected override void MHEEICBDOEE()
	{
		IDEBLNIHNGP();
		if (FDAILNGPDEG != null)
		{
			global::CBJBMMNFNCJ<List<OODIILLDDNF>>.ReleaseGlobal(FDAILNGPDEG);
			FDAILNGPDEG = null;
		}
		base.MHEEICBDOEE();
	}
}
