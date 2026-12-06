using System;
using System.Collections.Generic;
using SkillTimeline;
using UnityEngine.Playables;

public class BKKHHNKHDPN : BJNEEGGJKNG, BDOGBKFKIHD, FHEAPIMMDMC
{
	private List<FENFJNLAJKL> KKFKKMCPJAH;

	private List<BFMOFAPDGPC> AABOFGBKDPE;

	private DAEAPCAOIMC JEDMEHGEMGP;

	private MultiFixedEffectAsset DOLCMLANJNB;

	private ENJIIOHKCMA PHKNBAIAGMA;

	private double EABEAOMLBPF;

	private double AAFMIOIAIOM;

	private bool HGDMOLJPICF;

	private bool CAGPPMGPKMD;

	private List<IKCHAJCEOOO> JLELIADAAHG = new List<IKCHAJCEOOO>();

	public bool OHGADCLNHAD => JEDMEHGEMGP.AKFBPHIKGDJ.IsDamageDivide;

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

	public override IReadOnlyList<BFMOFAPDGPC> IIEHALINBPN => AABOFGBKDPE;

	protected override void JAEBAIJIJNN(double KHKEMDLALPD, float PHLIBECGKMO)
	{
		base.JAEBAIJIJNN(KHKEMDLALPD, PHLIBECGKMO);
		if (!HGDMOLJPICF)
		{
			foreach (FENFJNLAJKL item in KKFKKMCPJAH)
			{
				item.Update();
				item.CAHHANAPPPC((float)KHKEMDLALPD);
			}
		}
		if (PHKNBAIAGMA != null)
		{
			IJBNAJEJKMF(KHKEMDLALPD);
		}
	}

	public override void OnBehaviourPause(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		PHKNBAIAGMA?.FANBMNGPLKC();
	}

	public override void GMEIEHPGMKC()
	{
		base.GMEIEHPGMKC();
		if (JEDMEHGEMGP.JIBEEHHLKDE)
		{
			MPCNKJNKGOL();
		}
		foreach (FENFJNLAJKL item in KKFKKMCPJAH)
		{
			item.GMEIEHPGMKC();
		}
		PHKNBAIAGMA?.GMEIEHPGMKC();
	}

	protected override void FDBKEEIEEFO(double KHKEMDLALPD, float PHLIBECGKMO)
	{
		base.FDBKEEIEEFO(KHKEMDLALPD, PHLIBECGKMO);
		if (HGDMOLJPICF)
		{
			return;
		}
		foreach (FENFJNLAJKL item in KKFKKMCPJAH)
		{
			item.PADJHECFOCO();
		}
	}

	private void FNPAGKEFHLF()
	{
		if (CAGPPMGPKMD)
		{
			GHDAFPJGEHC();
			double frameRate = IMEHFOJFKKB.KPOLCAJCBNO.editorSettings.frameRate;
			PHKNBAIAGMA = new ENJIIOHKCMA(DOLCMLANJNB.EndActions, IMEHFOJFKKB, this, PDIGEBOOBDJ, AAFMIOIAIOM, frameRate);
		}
	}

	private void IJBNAJEJKMF(double KHKEMDLALPD)
	{
		if (PHKNBAIAGMA != null && !(KHKEMDLALPD < PHKNBAIAGMA.GKAJGGPDEPI))
		{
			JEPGBFGDODK();
			PHKNBAIAGMA.CAHHANAPPPC(KHKEMDLALPD, FFLKBJOAALM: true);
		}
	}

	private void CBDDODMKLHN()
	{
		if (JEDMEHGEMGP != null && (CAGPPMGPKMD || JEDMEHGEMGP.AKFBPHIKGDJ.BirthTiming == JECEHEFJDCF.FixedInterval))
		{
			PDIGEBOOBDJ.Clip.duration = EABEAOMLBPF;
			IMEHFOJFKKB.HBIFOLLIDPO();
		}
	}

	private void GHDAFPJGEHC()
	{
		if (PHKNBAIAGMA != null)
		{
			PHKNBAIAGMA.GCOIBHGFMOC();
			PHKNBAIAGMA = null;
		}
	}

	protected override void KFNPOBNBJGA(double KHKEMDLALPD, float PHLIBECGKMO)
	{
		base.KFNPOBNBJGA(KHKEMDLALPD, PHLIBECGKMO);
		foreach (FENFJNLAJKL item in KKFKKMCPJAH)
		{
			item.BNMIMODLHDJ();
			item.CAHHANAPPPC((float)KHKEMDLALPD);
		}
	}

	private void MPCNKJNKGOL()
	{
		if (IMEHFOJFKKB.NPMIOJPAAME)
		{
			JNEBBBIFBPC(new IKCHAJCEOOO(IMEHFOJFKKB.HMCIPCHCCCH.MEPGNAHLAMK, 0L));
		}
		EIFBGCJNDIM();
	}

	protected override void MHEEICBDOEE()
	{
		GHDAFPJGEHC();
		KAOCMKIKPFL();
		CBDDODMKLHN();
		if (AABOFGBKDPE != null)
		{
			global::CBJBMMNFNCJ<List<BFMOFAPDGPC>>.ReleaseGlobal(AABOFGBKDPE);
			AABOFGBKDPE = null;
		}
		base.MHEEICBDOEE();
	}

	private void KAOCMKIKPFL()
	{
		if (KKFKKMCPJAH == null)
		{
			return;
		}
		foreach (FENFJNLAJKL item in KKFKKMCPJAH)
		{
			item.GCOIBHGFMOC();
		}
		global::CBJBMMNFNCJ<List<FENFJNLAJKL>>.ReleaseGlobal(KKFKKMCPJAH);
		KKFKKMCPJAH = null;
	}

	public override void ENMHGBMHIGA()
	{
		base.ENMHGBMHIGA();
		JEDMEHGEMGP = PDIGEBOOBDJ as DAEAPCAOIMC;
		DOLCMLANJNB = PDIGEBOOBDJ as MultiFixedEffectAsset;
		if (JEDMEHGEMGP != null)
		{
			EABEAOMLBPF = PDIGEBOOBDJ.Clip.duration;
			CAGPPMGPKMD = !IMEHFOJFKKB.NPMIOJPAAME && DOLCMLANJNB?.EndActions != null && DOLCMLANJNB.EndActions.Count > 0;
			AAFMIOIAIOM = PDIGEBOOBDJ.Clip.end;
			HGDMOLJPICF = false;
			KKFKKMCPJAH = global::CBJBMMNFNCJ<List<FENFJNLAJKL>>.BPNNBLKPKGL();
			KKFKKMCPJAH.Clear();
			AABOFGBKDPE = global::CBJBMMNFNCJ<List<BFMOFAPDGPC>>.BPNNBLKPKGL();
			AABOFGBKDPE.Clear();
			if (!JEDMEHGEMGP.JIBEEHHLKDE)
			{
				MPCNKJNKGOL();
			}
		}
	}

	public void EIFBGCJNDIM()
	{
		int pKJCOBCGOLD = 0;
		switch (JEDMEHGEMGP.AKFBPHIKGDJ.BirthTiming)
		{
		case JECEHEFJDCF.FixTime:
			pKJCOBCGOLD = JEDMEHGEMGP.AKFBPHIKGDJ.FixBirthTimeCount;
			break;
		case JECEHEFJDCF.RandomTime:
			pKJCOBCGOLD = JEDMEHGEMGP.AKFBPHIKGDJ.RandomBirthTimeCount;
			break;
		case JECEHEFJDCF.FixedInterval:
			pKJCOBCGOLD = JEDMEHGEMGP.AKFBPHIKGDJ.FixedIntervalBirthTimeCount;
			break;
		}
		if (JLELIADAAHG != null)
		{
			for (int i = 0; i < JLELIADAAHG.Count; i++)
			{
				IKCHAJCEOOO nAEMNHBEEAM = JLELIADAAHG.get_Item(i);
				OODIILLDDNF oODIILLDDNF = new OODIILLDDNF();
				oODIILLDDNF.DGOPIJBKFHA = JEDMEHGEMGP.AKFBPHIKGDJ.IsDamageDivide;
				if (nAEMNHBEEAM.MEPGNAHLAMK != null)
				{
					oODIILLDDNF.AEBGIGLHENM = nAEMNHBEEAM.MEPGNAHLAMK.GPNEDNDNELJ;
					oODIILLDDNF.EKOGLCCPAPK = nAEMNHBEEAM.EKOGLCCPAPK;
				}
				int cFABGGLCDGO = EBCJPHEPGME.LCIAOBJOMHJ(i, pKJCOBCGOLD, JLELIADAAHG.Count, JEDMEHGEMGP.AKFBPHIKGDJ.BirthTiming);
				FENFJNLAJKL item = new FENFJNLAJKL(IMEHFOJFKKB, this, JEDMEHGEMGP.AKFBPHIKGDJ, (float)GKAJGGPDEPI, nAEMNHBEEAM, oODIILLDDNF, PDIGEBOOBDJ, cFABGGLCDGO, PFACFDPNEPG: true);
				KKFKKMCPJAH.Add(item);
				AABOFGBKDPE.Add(oODIILLDDNF);
			}
		}
		OMIPOCDPLBC();
		FNPAGKEFHLF();
	}

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		PHKNBAIAGMA?.EKELMLFAEFL();
	}

	private void JEPGBFGDODK()
	{
		if (HGDMOLJPICF)
		{
			return;
		}
		if (KKFKKMCPJAH != null)
		{
			foreach (FENFJNLAJKL item in KKFKKMCPJAH)
			{
				item.OFCHJEBIIKP();
			}
		}
		HGDMOLJPICF = true;
	}

	private void OMIPOCDPLBC()
	{
		JECEHEFJDCF birthTiming = JEDMEHGEMGP.AKFBPHIKGDJ.BirthTiming;
		int count = KKFKKMCPJAH.Count;
		double num = EABEAOMLBPF;
		if (birthTiming == JECEHEFJDCF.FixedInterval && count > 0)
		{
			double frameRate = IMEHFOJFKKB.KPOLCAJCBNO.editorSettings.frameRate;
			int fixedIntervalBirthTimeCount = JEDMEHGEMGP.AKFBPHIKGDJ.FixedIntervalBirthTimeCount;
			int num2 = (JLELIADAAHG.Count - 1) * fixedIntervalBirthTimeCount;
			num += (double)num2 / frameRate;
		}
		AAFMIOIAIOM = PDIGEBOOBDJ.Clip.start + num;
		if (Math.Abs(PDIGEBOOBDJ.Clip.duration - num) > 1.401298464324817E-45)
		{
			PDIGEBOOBDJ.Clip.duration = num;
			IMEHFOJFKKB.HBIFOLLIDPO();
		}
	}

	public override void JCOAANCELMA()
	{
		GHDAFPJGEHC();
		CBDDODMKLHN();
		base.JCOAANCELMA();
	}

	public void JNEBBBIFBPC(IKCHAJCEOOO IEELGIJIDAL)
	{
		if (!IMEHFOJFKKB.ABEJGPBLGOF.GPKHBCJMCAF(IMEHFOJFKKB.HMCIPCHCCCH, JEDMEHGEMGP.NHNGDLOBMPM, IEELGIJIDAL))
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

	protected override void CAMJNPBGFDO(double KHKEMDLALPD, float PHLIBECGKMO)
	{
		IJBNAJEJKMF(KHKEMDLALPD);
		JEPGBFGDODK();
		KPGFLHKGDMO();
		CBDDODMKLHN();
		base.CAMJNPBGFDO(KHKEMDLALPD, PHLIBECGKMO);
	}

	private void KPGFLHKGDMO()
	{
		PHKNBAIAGMA?.OFCHJEBIIKP();
	}

	public override void CBBMKKMGCCE()
	{
		IJBNAJEJKMF(PDIGEBOOBDJ.Clip.end);
		GHDAFPJGEHC();
		KAOCMKIKPFL();
		CBDDODMKLHN();
		base.CBBMKKMGCCE();
	}
}
