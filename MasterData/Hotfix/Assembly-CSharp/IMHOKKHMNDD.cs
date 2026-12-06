using System.Collections.Generic;
using SkillTimeline;
using UnityEngine.Playables;

public class IMHOKKHMNDD : BJNEEGGJKNG, FHEAPIMMDMC
{
	private List<FENFJNLAJKL> MGDCCPINNNL;

	private List<OODIILLDDNF> FDAILNGPDEG;

	private DAEAPCAOIMC JEDMEHGEMGP;

	private BatchFixedEffectAsset JKHOFDJEMCE;

	private BatchFixedEffectConfig BLFMJCMIAML;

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

	public override IReadOnlyList<BFMOFAPDGPC> IIEHALINBPN => FDAILNGPDEG;

	public override bool MFKHJAFHJLE => JEDMEHGEMGP.AKFBPHIKGDJ.IgnorePause;

	protected override void MHEEICBDOEE()
	{
		KAOCMKIKPFL();
		base.MHEEICBDOEE();
	}

	protected override void CAMJNPBGFDO(double KHKEMDLALPD, float PHLIBECGKMO)
	{
		base.CAMJNPBGFDO(KHKEMDLALPD, PHLIBECGKMO);
		if (MGDCCPINNNL == null)
		{
			return;
		}
		foreach (FENFJNLAJKL item in MGDCCPINNNL)
		{
			item.OFCHJEBIIKP();
		}
	}

	private void MPCNKJNKGOL()
	{
		IKCHAJCEOOO nAEMNHBEEAM = JOIDHDMLHHC();
		if (JPGGJIDOMLD(nAEMNHBEEAM))
		{
			int spawnCount = BLFMJCMIAML.SpawnCount;
			int[] iPHDFDKENFM = BLFMJCMIAML.CJCHJFKINPP();
			for (int i = 0; i < spawnCount; i++)
			{
				int cFABGGLCDGO = BatchFixedEffectConfig.GHMPPJJFJON(i, iPHDFDKENFM);
				KGBCPENHEFJ(nAEMNHBEEAM, cFABGGLCDGO);
			}
			double frameRate = IMEHFOJFKKB.KPOLCAJCBNO.editorSettings.frameRate;
			double duration = JKHOFDJEMCE.IFLHMKCLFLB(frameRate);
			PDIGEBOOBDJ.Clip.duration = duration;
			IMEHFOJFKKB.HBIFOLLIDPO();
		}
	}

	public override void ENMHGBMHIGA()
	{
		base.ENMHGBMHIGA();
		JEDMEHGEMGP = PDIGEBOOBDJ as DAEAPCAOIMC;
		JKHOFDJEMCE = PDIGEBOOBDJ as BatchFixedEffectAsset;
		BLFMJCMIAML = JKHOFDJEMCE.BatchConfig;
		if (JEDMEHGEMGP != null && !(JKHOFDJEMCE == null))
		{
			MGDCCPINNNL = global::CBJBMMNFNCJ<List<FENFJNLAJKL>>.BPNNBLKPKGL();
			MGDCCPINNNL.Clear();
			FDAILNGPDEG = global::CBJBMMNFNCJ<List<OODIILLDDNF>>.BPNNBLKPKGL();
			FDAILNGPDEG.Clear();
			if (!JEDMEHGEMGP.JIBEEHHLKDE)
			{
				MPCNKJNKGOL();
			}
		}
	}

	private bool JPGGJIDOMLD(IKCHAJCEOOO NAEMNHBEEAM)
	{
		GDEKFHEBPLB dMLAAAJAFLL = IMEHFOJFKKB.HMCIPCHCCCH;
		BuffTierCondition buffTierCondition = JEDMEHGEMGP.NHNGDLOBMPM;
		if (!IMEHFOJFKKB.ABEJGPBLGOF.GPKHBCJMCAF(dMLAAAJAFLL, buffTierCondition, NAEMNHBEEAM))
		{
			return false;
		}
		return true;
	}

	private IKCHAJCEOOO JOIDHDMLHHC()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0002: ldarg 192 (out-of-bounds)*/)
			{
				_ = /*Error near IL_0007: Stack underflow*/- /*Error near IL_0007: Stack underflow*/;
				_ = 2;
				/*Error near IL_0008: Unknown opcode: 0xC8*/;
			}
			/*Error near IL_003c: stloc 55 (out-of-bounds)*/;
			_ = 7;
			/*Error near IL_003f: ldarg 1 (out-of-bounds)*/;
			/*Error near IL_0040: Unknown opcode: 0xC4*/;
		}
		if (/*Error near IL_0023: Stack underflow*/ == /*Error near IL_0023: Stack underflow*/)
		{
			_ = /*Error near IL_0024: Stack underflow*/* /*Error near IL_0024: Stack underflow*/;
			_ = 8;
			/*Error near IL_0025: Unknown opcode: 0xC4*/;
		}
		if (/*Error near IL_0067: Stack underflow*/ != /*Error near IL_0067: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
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

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		if (MGDCCPINNNL == null)
		{
			return;
		}
		foreach (FENFJNLAJKL item in MGDCCPINNNL)
		{
			item.HKLAKNGBJHP();
		}
	}

	protected override void JAEBAIJIJNN(double KHKEMDLALPD, float PHLIBECGKMO)
	{
		base.JAEBAIJIJNN(KHKEMDLALPD, PHLIBECGKMO);
		if (MGDCCPINNNL == null)
		{
			return;
		}
		foreach (FENFJNLAJKL item in MGDCCPINNNL)
		{
			item.Update();
			item.CAHHANAPPPC((float)KHKEMDLALPD);
		}
	}

	private void KGBCPENHEFJ(IKCHAJCEOOO NAEMNHBEEAM, int CFABGGLCDGO)
	{
		OODIILLDDNF oODIILLDDNF = new OODIILLDDNF
		{
			DGOPIJBKFHA = JEDMEHGEMGP.AKFBPHIKGDJ.IsDamageDivide
		};
		if (!IMEHFOJFKKB.HMCIPCHCCCH.BOJLBCHGMBD)
		{
			oODIILLDDNF.AEBGIGLHENM = IMEHFOJFKKB.HMCIPCHCCCH.MEPGNAHLAMK.GPNEDNDNELJ;
			oODIILLDDNF.EKOGLCCPAPK = IMEHFOJFKKB.HMCIPCHCCCH.MFEOIDBFDDN.EKOGLCCPAPK;
		}
		FENFJNLAJKL item = new FENFJNLAJKL(IMEHFOJFKKB, this, JEDMEHGEMGP.AKFBPHIKGDJ, (float)GKAJGGPDEPI, NAEMNHBEEAM, oODIILLDDNF, PDIGEBOOBDJ, CFABGGLCDGO, PFACFDPNEPG: true);
		MGDCCPINNNL.Add(item);
		FDAILNGPDEG.Add(oODIILLDDNF);
	}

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

	public override void CBBMKKMGCCE()
	{
		KAOCMKIKPFL();
		base.CBBMKKMGCCE();
	}

	public override void OnBehaviourPause(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		if (MGDCCPINNNL == null)
		{
			return;
		}
		foreach (FENFJNLAJKL item in MGDCCPINNNL)
		{
			item.ABIHDILIDPE();
		}
	}

	protected override void FDBKEEIEEFO(double KHKEMDLALPD, float PHLIBECGKMO)
	{
		base.FDBKEEIEEFO(KHKEMDLALPD, PHLIBECGKMO);
		if (MGDCCPINNNL == null)
		{
			return;
		}
		foreach (FENFJNLAJKL item in MGDCCPINNNL)
		{
			item.PADJHECFOCO();
		}
	}

	public IMHOKKHMNDD()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}
}
