using System;
using System.Collections.Generic;
using SkillTimeline;

public class MPAHBPDHDPA : BJNEEGGJKNG, BDOGBKFKIHD, OBMNMONDLEH, FHEAPIMMDMC
{
	private List<KAMACJICGHN> GFPECCGDMFC;

	private List<BFMOFAPDGPC> AABOFGBKDPE;

	private KFNPBPBEDDL GOMGELJFGEH;

	private readonly List<IKCHAJCEOOO> KKFPINADNMB = new List<IKCHAJCEOOO>();

	public override IReadOnlyList<BFMOFAPDGPC> IIEHALINBPN => AABOFGBKDPE;

	public bool OHGADCLNHAD => GOMGELJFGEH.NHMFCBDGKDF.IsDamageDivide;

	public IReadOnlyList<ResultConfig> EDIOBOMOJAF => GOMGELJFGEH.CEKHKFINNAF;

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

	public override void CBBMKKMGCCE()
	{
		IDEBLNIHNGP();
		base.CBBMKKMGCCE();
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

	public override void GMEIEHPGMKC()
	{
		base.GMEIEHPGMKC();
		foreach (KAMACJICGHN item in GFPECCGDMFC)
		{
			item.GMEIEHPGMKC();
		}
	}

	private void AEHLMNKMHPP(int JFDBEBMJNEE, float JNHOOMJCPFB)
	{
		if (GOMGELJFGEH.NHMFCBDGKDF.SkillEffectRouteType == OHEOPOLHPCO.LighteningChain)
		{
			KAMACJICGHN kAMACJICGHN = GFPECCGDMFC.get_Item(JFDBEBMJNEE);
			if (JFDBEBMJNEE > 0 && !kAMACJICGHN.MLHFENEKBMO && JNHOOMJCPFB >= kAMACJICGHN.OLFFCCHBKAN)
			{
				int index = JFDBEBMJNEE - 1;
				KAMACJICGHN kAMACJICGHN2 = GFPECCGDMFC.get_Item(index);
				kAMACJICGHN.NAFONEEBIHI = kAMACJICGHN2.NOKABCIEPAB;
			}
		}
	}

	public void EIFBGCJNDIM()
	{
		int pKJCOBCGOLD = 0;
		switch (GOMGELJFGEH.NHMFCBDGKDF.BirthTiming)
		{
		case JECEHEFJDCF.FixTime:
			pKJCOBCGOLD = GOMGELJFGEH.NHMFCBDGKDF.FixBirthTimeCount;
			break;
		case JECEHEFJDCF.RandomTime:
			pKJCOBCGOLD = GOMGELJFGEH.NHMFCBDGKDF.RandomBirthTimeCount;
			break;
		case JECEHEFJDCF.FixedInterval:
			pKJCOBCGOLD = GOMGELJFGEH.NHMFCBDGKDF.FixedIntervalBirthTimeCount;
			break;
		}
		if (KKFPINADNMB == null)
		{
			return;
		}
		bool flag = GOMGELJFGEH.NHMFCBDGKDF.SkillEffectRouteType == OHEOPOLHPCO.LighteningChain;
		float num = 0f;
		float num2 = (float)GKAJGGPDEPI;
		for (int i = 0; i < KKFPINADNMB.Count; i++)
		{
			IKCHAJCEOOO iEELGIJIDAL = KKFPINADNMB.get_Item(i);
			OODIILLDDNF oODIILLDDNF = new OODIILLDDNF();
			oODIILLDDNF.DGOPIJBKFHA = GOMGELJFGEH.NHMFCBDGKDF.IsDamageDivide;
			if (iEELGIJIDAL.MEPGNAHLAMK != null)
			{
				oODIILLDDNF.AEBGIGLHENM = iEELGIJIDAL.MEPGNAHLAMK.GPNEDNDNELJ;
				oODIILLDDNF.EKOGLCCPAPK = iEELGIJIDAL.EKOGLCCPAPK;
			}
			int cFABGGLCDGO = EBCJPHEPGME.LCIAOBJOMHJ(i, pKJCOBCGOLD, KKFPINADNMB.Count, GOMGELJFGEH.NHMFCBDGKDF.BirthTiming);
			IKCHAJCEOOO? kONNAHKAFFP = null;
			if (flag && i > 0)
			{
				kONNAHKAFFP = KKFPINADNMB.get_Item(i - 1);
			}
			KAMACJICGHN kAMACJICGHN = new KAMACJICGHN(iEELGIJIDAL, oODIILLDDNF, GOMGELJFGEH, this, num2, cFABGGLCDGO, DKICLCIGCOE: false, GPNOLHAILDI: true, kONNAHKAFFP);
			GFPECCGDMFC.Add(kAMACJICGHN);
			AABOFGBKDPE.Add(oODIILLDDNF);
			float num3 = (flag ? (kAMACJICGHN.FHGFCABIMMN + num2 - (float)GKAJGGPDEPI) : kAMACJICGHN.FHGFCABIMMN);
			num = ((kAMACJICGHN.DLCDPKLAOJN > num) ? kAMACJICGHN.DLCDPKLAOJN : num);
			num2 = (flag ? kAMACJICGHN.DLCDPKLAOJN : num2);
			if (!IMEHFOJFKKB.NPMIOJPAAME)
			{
				if (i == 0)
				{
					PDIGEBOOBDJ.Clip.duration = num3;
				}
				else
				{
					PDIGEBOOBDJ.Clip.duration = Math.Max(PDIGEBOOBDJ.Clip.duration, num3);
				}
				IMEHFOJFKKB.HBIFOLLIDPO();
			}
		}
		foreach (KAMACJICGHN item in GFPECCGDMFC)
		{
			item.OADGFGMLDDJ(num);
		}
	}

	private void MEPKIIGIJGN(float JNHOOMJCPFB)
	{
		if (GFPECCGDMFC != null)
		{
			int i = 0;
			for (int count = GFPECCGDMFC.Count; i < count; i++)
			{
				AEHLMNKMHPP(i, JNHOOMJCPFB);
				GFPECCGDMFC.get_Item(i).CAHHANAPPPC(JNHOOMJCPFB);
			}
		}
	}

	public void JNEBBBIFBPC(IKCHAJCEOOO IEELGIJIDAL)
	{
		BuffTierCondition buffTierCondition = GOMGELJFGEH.NHNGDLOBMPM;
		if (!IMEHFOJFKKB.ABEJGPBLGOF.GPKHBCJMCAF(IMEHFOJFKKB.HMCIPCHCCCH, buffTierCondition, IEELGIJIDAL))
		{
			return;
		}
		if (GOMGELJFGEH.NHMFCBDGKDF.SkillEffectRouteType != OHEOPOLHPCO.LighteningChain)
		{
			foreach (IKCHAJCEOOO item in KKFPINADNMB)
			{
				if (item.AANOMJOAADJ(IEELGIJIDAL))
				{
					return;
				}
			}
		}
		KKFPINADNMB.Add(IEELGIJIDAL);
	}

	private void IDEBLNIHNGP()
	{
		if (GFPECCGDMFC == null)
		{
			return;
		}
		foreach (KAMACJICGHN item in GFPECCGDMFC)
		{
			item.GCOIBHGFMOC();
		}
		global::CBJBMMNFNCJ<List<KAMACJICGHN>>.ReleaseGlobal(GFPECCGDMFC);
		GFPECCGDMFC = null;
	}

	protected override void NCIJNCJAONK(double KHKEMDLALPD, float PHLIBECGKMO)
	{
		base.NCIJNCJAONK(KHKEMDLALPD, PHLIBECGKMO);
		MEPKIIGIJGN((float)KHKEMDLALPD);
	}

	protected override void KFNPOBNBJGA(double KHKEMDLALPD, float PHLIBECGKMO)
	{
		base.KFNPOBNBJGA(KHKEMDLALPD, PHLIBECGKMO);
		MEPKIIGIJGN((float)KHKEMDLALPD);
	}

	public override void ENMHGBMHIGA()
	{
		base.ENMHGBMHIGA();
		GOMGELJFGEH = PDIGEBOOBDJ as KFNPBPBEDDL;
		GFPECCGDMFC = global::CBJBMMNFNCJ<List<KAMACJICGHN>>.BPNNBLKPKGL();
		GFPECCGDMFC.Clear();
		AABOFGBKDPE = global::CBJBMMNFNCJ<List<BFMOFAPDGPC>>.BPNNBLKPKGL();
		AABOFGBKDPE.Clear();
		if (IMEHFOJFKKB.NPMIOJPAAME)
		{
			JNEBBBIFBPC(new IKCHAJCEOOO(IMEHFOJFKKB.HMCIPCHCCCH.MEPGNAHLAMK, 0L));
			EIFBGCJNDIM();
		}
	}

	protected override void JAEBAIJIJNN(double KHKEMDLALPD, float PHLIBECGKMO)
	{
		base.JAEBAIJIJNN(KHKEMDLALPD, PHLIBECGKMO);
		MEPKIIGIJGN((float)KHKEMDLALPD);
	}
}
