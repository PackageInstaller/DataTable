using System.Collections.Generic;
using SkillTimeline;
using UnityEngine.Playables;

public class ELMNLMMKFHK : BJNEEGGJKNG, BDOGBKFKIHD, FHEAPIMMDMC
{
	private List<FENFJNLAJKL> MGDCCPINNNL;

	private List<BFMOFAPDGPC> AABOFGBKDPE;

	private DAEAPCAOIMC JEDMEHGEMGP;

	private BatchMultiFixedEffectAsset FDGPHNCENMB;

	private BatchFixedEffectConfig BLFMJCMIAML;

	private ENJIIOHKCMA PHKNBAIAGMA;

	private double EABEAOMLBPF;

	private bool HGDMOLJPICF;

	private bool CAGPPMGPKMD;

	private bool BDEDLCCNKDI;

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

	private void KAOCMKIKPFL()
	{
		if (MGDCCPINNNL == null)
		{
			return;
		}
		foreach (FENFJNLAJKL item in MGDCCPINNNL)
		{
			item.GCOIBHGFMOC();
		}
		global::CBJBMMNFNCJ<List<FENFJNLAJKL>>.ReleaseGlobal(MGDCCPINNNL);
		MGDCCPINNNL = null;
	}

	protected override void KFNPOBNBJGA(double KHKEMDLALPD, float PHLIBECGKMO)
	{
		base.KFNPOBNBJGA(KHKEMDLALPD, PHLIBECGKMO);
		if (MGDCCPINNNL == null)
		{
			return;
		}
		foreach (FENFJNLAJKL item in MGDCCPINNNL)
		{
			item.BNMIMODLHDJ();
			item.CAHHANAPPPC((float)KHKEMDLALPD);
		}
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

	private void FNPAGKEFHLF()
	{
		if (CAGPPMGPKMD)
		{
			GHDAFPJGEHC();
			double frameRate = IMEHFOJFKKB.KPOLCAJCBNO.editorSettings.frameRate;
			PHKNBAIAGMA = new ENJIIOHKCMA(FDGPHNCENMB.EndActions, IMEHFOJFKKB, this, PDIGEBOOBDJ, PDIGEBOOBDJ.Clip.end, frameRate);
		}
	}

	public override void JCOAANCELMA()
	{
		BDEDLCCNKDI = true;
		GHDAFPJGEHC();
		CBDDODMKLHN();
		base.JCOAANCELMA();
	}

	private void CBDDODMKLHN()
	{
		if (CAGPPMGPKMD && JEDMEHGEMGP != null)
		{
			PDIGEBOOBDJ.Clip.duration = EABEAOMLBPF;
			IMEHFOJFKKB.HBIFOLLIDPO();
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

	public override void GMEIEHPGMKC()
	{
		base.GMEIEHPGMKC();
		if (JEDMEHGEMGP.JIBEEHHLKDE)
		{
			MPCNKJNKGOL();
		}
		foreach (FENFJNLAJKL item in MGDCCPINNNL)
		{
			item.GMEIEHPGMKC();
		}
		PHKNBAIAGMA?.GMEIEHPGMKC();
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

	private void IJBNAJEJKMF(double KHKEMDLALPD)
	{
		if (PHKNBAIAGMA != null && !(KHKEMDLALPD < PHKNBAIAGMA.GKAJGGPDEPI))
		{
			JEPGBFGDODK();
			PHKNBAIAGMA.CAHHANAPPPC(KHKEMDLALPD, FFLKBJOAALM: true);
		}
	}

	protected override void FDBKEEIEEFO(double KHKEMDLALPD, float PHLIBECGKMO)
	{
		base.FDBKEEIEEFO(KHKEMDLALPD, PHLIBECGKMO);
		if (MGDCCPINNNL == null || HGDMOLJPICF)
		{
			return;
		}
		foreach (FENFJNLAJKL item in MGDCCPINNNL)
		{
			item.PADJHECFOCO();
		}
	}

	public void EIFBGCJNDIM()
	{
		int spawnCount = BLFMJCMIAML.SpawnCount;
		int[] iPHDFDKENFM = BLFMJCMIAML.CJCHJFKINPP();
		int pKJCOBCGOLD = 0;
		if (JEDMEHGEMGP.AKFBPHIKGDJ.BirthTiming == JECEHEFJDCF.FixTime)
		{
			pKJCOBCGOLD = JEDMEHGEMGP.AKFBPHIKGDJ.FixBirthTimeCount;
		}
		else if (JEDMEHGEMGP.AKFBPHIKGDJ.BirthTiming == JECEHEFJDCF.RandomTime)
		{
			pKJCOBCGOLD = JEDMEHGEMGP.AKFBPHIKGDJ.RandomBirthTimeCount;
		}
		else if (JEDMEHGEMGP.AKFBPHIKGDJ.BirthTiming == JECEHEFJDCF.FixedInterval)
		{
			pKJCOBCGOLD = JEDMEHGEMGP.AKFBPHIKGDJ.FixedIntervalBirthTimeCount;
		}
		if (JLELIADAAHG != null)
		{
			for (int i = 0; i < spawnCount; i++)
			{
				int num = BatchFixedEffectConfig.GHMPPJJFJON(i, iPHDFDKENFM);
				for (int j = 0; j < JLELIADAAHG.Count; j++)
				{
					IKCHAJCEOOO nAEMNHBEEAM = JLELIADAAHG.get_Item(j);
					OODIILLDDNF oODIILLDDNF = new OODIILLDDNF();
					oODIILLDDNF.DGOPIJBKFHA = JEDMEHGEMGP.AKFBPHIKGDJ.IsDamageDivide;
					if (nAEMNHBEEAM.MEPGNAHLAMK != null)
					{
						oODIILLDDNF.AEBGIGLHENM = nAEMNHBEEAM.MEPGNAHLAMK.GPNEDNDNELJ;
						oODIILLDDNF.EKOGLCCPAPK = nAEMNHBEEAM.EKOGLCCPAPK;
					}
					int num2 = EBCJPHEPGME.LCIAOBJOMHJ(j, pKJCOBCGOLD, JLELIADAAHG.Count, JEDMEHGEMGP.AKFBPHIKGDJ.BirthTiming);
					num2 += num;
					FENFJNLAJKL item = new FENFJNLAJKL(IMEHFOJFKKB, this, JEDMEHGEMGP.AKFBPHIKGDJ, (float)GKAJGGPDEPI, nAEMNHBEEAM, oODIILLDDNF, PDIGEBOOBDJ, num2, PFACFDPNEPG: true);
					MGDCCPINNNL.Add(item);
					AABOFGBKDPE.Add(oODIILLDDNF);
				}
			}
		}
		if (MGDCCPINNNL.Count > 0)
		{
			double frameRate = IMEHFOJFKKB.KPOLCAJCBNO.editorSettings.frameRate;
			double duration = FDGPHNCENMB.IFLHMKCLFLB(frameRate);
			PDIGEBOOBDJ.Clip.duration = duration;
			IMEHFOJFKKB.HBIFOLLIDPO();
		}
		FNPAGKEFHLF();
	}

	protected override void JAEBAIJIJNN(double KHKEMDLALPD, float PHLIBECGKMO)
	{
		base.JAEBAIJIJNN(KHKEMDLALPD, PHLIBECGKMO);
		if (MGDCCPINNNL != null && !HGDMOLJPICF)
		{
			foreach (FENFJNLAJKL item in MGDCCPINNNL)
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

	private void GHDAFPJGEHC()
	{
		if (PHKNBAIAGMA != null)
		{
			PHKNBAIAGMA.GCOIBHGFMOC();
			PHKNBAIAGMA = null;
		}
	}

	public override void ENMHGBMHIGA()
	{
		base.ENMHGBMHIGA();
		JEDMEHGEMGP = PDIGEBOOBDJ as DAEAPCAOIMC;
		FDGPHNCENMB = PDIGEBOOBDJ as BatchMultiFixedEffectAsset;
		BLFMJCMIAML = FDGPHNCENMB.BatchConfig;
		if (JEDMEHGEMGP != null && !(FDGPHNCENMB == null))
		{
			EABEAOMLBPF = PDIGEBOOBDJ.Clip.duration;
			CAGPPMGPKMD = !IMEHFOJFKKB.NPMIOJPAAME && FDGPHNCENMB.EndActions != null && FDGPHNCENMB.EndActions.Count > 0;
			HGDMOLJPICF = false;
			BDEDLCCNKDI = false;
			MGDCCPINNNL = global::CBJBMMNFNCJ<List<FENFJNLAJKL>>.BPNNBLKPKGL();
			MGDCCPINNNL.Clear();
			AABOFGBKDPE = global::CBJBMMNFNCJ<List<BFMOFAPDGPC>>.BPNNBLKPKGL();
			AABOFGBKDPE.Clear();
			if (!JEDMEHGEMGP.JIBEEHHLKDE)
			{
				MPCNKJNKGOL();
			}
		}
	}

	private void JEPGBFGDODK()
	{
		if (HGDMOLJPICF)
		{
			return;
		}
		if (MGDCCPINNNL != null)
		{
			foreach (FENFJNLAJKL item in MGDCCPINNNL)
			{
				item.OFCHJEBIIKP();
			}
		}
		HGDMOLJPICF = true;
	}

	protected override void CAMJNPBGFDO(double KHKEMDLALPD, float PHLIBECGKMO)
	{
		IJBNAJEJKMF(KHKEMDLALPD);
		JEPGBFGDODK();
		KPGFLHKGDMO();
		CBDDODMKLHN();
		base.CAMJNPBGFDO(KHKEMDLALPD, PHLIBECGKMO);
	}

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		PHKNBAIAGMA?.EKELMLFAEFL();
	}

	public override void OnBehaviourPause(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		PHKNBAIAGMA?.FANBMNGPLKC();
	}
}
