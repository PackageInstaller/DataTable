using System;
using System.Collections.Generic;
using SkillTimeline;

public class LOMFGABMMDA : BJNEEGGJKNG, OBMNMONDLEH, FHEAPIMMDMC, BDOGBKFKIHD
{
	private List<KAMACJICGHN> CPKNGONEFBO;

	private List<BFMOFAPDGPC> AABOFGBKDPE;

	private KFNPBPBEDDL GOMGELJFGEH;

	private BatchMultiProjectileAsset KFNMCAFOLNF;

	private BatchProjectileConfig BLFMJCMIAML;

	private List<IKCHAJCEOOO> JLELIADAAHG = new List<IKCHAJCEOOO>();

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

	public bool NOGLJMFNOCE => true;

	public override IReadOnlyList<BFMOFAPDGPC> IIEHALINBPN => AABOFGBKDPE;

	public override void ENMHGBMHIGA()
	{
		base.ENMHGBMHIGA();
		GOMGELJFGEH = PDIGEBOOBDJ as KFNPBPBEDDL;
		KFNMCAFOLNF = PDIGEBOOBDJ as BatchMultiProjectileAsset;
		BLFMJCMIAML = KFNMCAFOLNF.BatchConfig;
		if (GOMGELJFGEH != null && !(KFNMCAFOLNF == null))
		{
			CPKNGONEFBO = global::CBJBMMNFNCJ<List<KAMACJICGHN>>.BPNNBLKPKGL();
			CPKNGONEFBO.Clear();
			AABOFGBKDPE = global::CBJBMMNFNCJ<List<BFMOFAPDGPC>>.BPNNBLKPKGL();
			AABOFGBKDPE.Clear();
			if (!GOMGELJFGEH.NHMFCBDGKDF.BirthTiming.Equals(JECEHEFJDCF.RandomTime))
			{
				MPCNKJNKGOL();
			}
		}
	}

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

	protected override void MHEEICBDOEE()
	{
		IDEBLNIHNGP();
		if (AABOFGBKDPE != null)
		{
			global::CBJBMMNFNCJ<List<BFMOFAPDGPC>>.ReleaseGlobal(AABOFGBKDPE);
			AABOFGBKDPE = null;
		}
		base.MHEEICBDOEE();
	}

	private void MPCNKJNKGOL()
	{
		if (IMEHFOJFKKB.NPMIOJPAAME)
		{
			JNEBBBIFBPC(new IKCHAJCEOOO(IMEHFOJFKKB.HMCIPCHCCCH.MEPGNAHLAMK, 0L));
		}
		EIFBGCJNDIM();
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

	public void JNEBBBIFBPC(IKCHAJCEOOO IEELGIJIDAL)
	{
		if (!IMEHFOJFKKB.ABEJGPBLGOF.GPKHBCJMCAF(IMEHFOJFKKB.HMCIPCHCCCH, GOMGELJFGEH.NHNGDLOBMPM, IEELGIJIDAL))
		{
			return;
		}
		foreach (IKCHAJCEOOO item in JLELIADAAHG)
		{
			if (item.AANOMJOAADJ(IEELGIJIDAL))
			{
				return;
			}
		}
		JLELIADAAHG.Add(IEELGIJIDAL);
	}

	public override void CBBMKKMGCCE()
	{
		IDEBLNIHNGP();
		base.CBBMKKMGCCE();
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

	public override void GMEIEHPGMKC()
	{
		base.GMEIEHPGMKC();
		if (GOMGELJFGEH.NHMFCBDGKDF.BirthTiming.Equals(JECEHEFJDCF.RandomTime))
		{
			MPCNKJNKGOL();
		}
		foreach (KAMACJICGHN item in CPKNGONEFBO)
		{
			item.GMEIEHPGMKC();
		}
	}

	public void EIFBGCJNDIM()
	{
		int spawnCount = BLFMJCMIAML.SpawnCount;
		int[] iPHDFDKENFM = BLFMJCMIAML.CJCHJFKINPP();
		_ = GKAJGGPDEPI;
		for (int i = 0; i < spawnCount; i++)
		{
			int num = BatchProjectileConfig.GHMPPJJFJON(i, iPHDFDKENFM);
			foreach (IKCHAJCEOOO item2 in JLELIADAAHG)
			{
				OODIILLDDNF oODIILLDDNF = new OODIILLDDNF
				{
					DGOPIJBKFHA = GOMGELJFGEH.NHMFCBDGKDF.IsDamageDivide
				};
				if (item2.MEPGNAHLAMK != null)
				{
					oODIILLDDNF.AEBGIGLHENM = item2.MEPGNAHLAMK.GPNEDNDNELJ;
					oODIILLDDNF.EKOGLCCPAPK = item2.EKOGLCCPAPK;
				}
				int num2 = ((GOMGELJFGEH.NHMFCBDGKDF.BirthTiming == JECEHEFJDCF.RandomTime) ? GOMGELJFGEH.NHMFCBDGKDF.RandomBirthTimeCount : 0);
				if (num2 > 0)
				{
					num2 = new Random().Next(1, num2);
				}
				KAMACJICGHN item = new KAMACJICGHN(item2, oODIILLDDNF, GOMGELJFGEH, this, (float)GKAJGGPDEPI, num2 + num);
				CPKNGONEFBO.Add(item);
				AABOFGBKDPE.Add(oODIILLDDNF);
			}
		}
		if (CPKNGONEFBO.Count <= 0)
		{
			return;
		}
		double num3 = 0.0;
		foreach (KAMACJICGHN item3 in CPKNGONEFBO)
		{
			double num4 = item3.FHGFCABIMMN;
			if (num4 > num3)
			{
				num3 = num4;
			}
		}
		PDIGEBOOBDJ.Clip.duration = num3;
		IMEHFOJFKKB.HBIFOLLIDPO();
	}
}
