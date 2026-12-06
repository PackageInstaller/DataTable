using CommonFrameWork;
using GF2.Message;

public sealed class LLJILNMAIEN : NNMDFGDHBIO, LKNPLACOLKF
{
	private bool JDNLGFFPFBA;

	private bool DIBKKHCPKOF;

	private bool LBIAFHJENIJ;

	private int DCAPAAGLBKA;

	private float FFKALOHGPNH;

	private float CAEGHPDPIAD;

	private JLIMJEELNFH PMENKMAIEBE;

	private EEFIHPPLCOE NEBODKGPJLG
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	private bool HHMIKLEKMNJ
	{
		get
		{
			if (!JDNLGFFPFBA && !DIBKKHCPKOF && !LBIAFHJENIJ)
			{
				return false;
			}
			JAMOCAFPCMF jAMOCAFPCMF = FMJCAMCFCAI;
			if (jAMOCAFPCMF != null && jAMOCAFPCMF.PKDGPAJBEAC)
			{
				return jAMOCAFPCMF.AJBMGBLPEIP;
			}
			return false;
		}
	}

	private bool DGHLLPACIFK => ((LKNPLACOLKF)this).DAFFKGOIDBM;

	private string JDDFNGEEOJD => $"opening awaitMainPanel={JDNLGFFPFBA} pending={DIBKKHCPKOF}" + $" retry={LBIAFHJENIJ}/{DCAPAAGLBKA}";

	private static JAMOCAFPCMF FMJCAMCFCAI => DMAIBPDOCDD.GAHKHDMPEMM?.FMJCAMCFCAI;

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (DIBKKHCPKOF)
		{
			if (NEMHJNFDJCK(PHLIBECGKMO))
			{
				DIBKKHCPKOF = false;
				ACKIHLEBINI();
			}
		}
		else if (LBIAFHJENIJ)
		{
			FFKALOHGPNH -= PHLIBECGKMO;
			if (!(FFKALOHGPNH > 0f))
			{
				ACKIHLEBINI();
			}
		}
	}

	private void ACKIHLEBINI()
	{
		LBIAFHJENIJ = false;
		JAMOCAFPCMF jAMOCAFPCMF = FMJCAMCFCAI;
		if (jAMOCAFPCMF == null || !jAMOCAFPCMF.PKDGPAJBEAC || !jAMOCAFPCMF.AJBMGBLPEIP)
		{
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.CutsceneProbe))
			{
				ICGIBJMKKJL.JDBICMFCDPD($"[CutsceneProbe] host give up opening, runner={jAMOCAFPCMF != null}" + $" running={jAMOCAFPCMF?.PKDGPAJBEAC ?? false}" + $" attached={jAMOCAFPCMF?.AJBMGBLPEIP ?? false}");
			}
		}
		else if (MADPHEKFNMM.IMEHFOJFKKB == null)
		{
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.CutsceneProbe))
			{
				ICGIBJMKKJL.JDBICMFCDPD("[CutsceneProbe] host retry opening, cutscene system missing");
			}
			MMFIKJIAKAE();
		}
		else
		{
			jAMOCAFPCMF.EOKPEDGDFEN();
		}
	}

	private bool NEMHJNFDJCK(float PHLIBECGKMO)
	{
		if (!GNHGHDGJDPP())
		{
			return true;
		}
		CAEGHPDPIAD += PHLIBECGKMO;
		if (CAEGHPDPIAD < 15f)
		{
			return false;
		}
		ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] loading panel still open after {CAEGHPDPIAD:F1}s, play opening anyway");
		return true;
	}

	private void FMKBBGMANLH()
	{
		JLIMJEELNFH jLIMJEELNFH = JLIMJEELNFH.IMEHFOJFKKB;
		if (jLIMJEELNFH != PMENKMAIEBE)
		{
			PMENKMAIEBE?.GNCHLMIOCBK(this);
			PMENKMAIEBE = jLIMJEELNFH;
			PMENKMAIEBE?.HBADCEFODGB(this);
		}
	}

	private static bool GNHGHDGJDPP()
	{
		return Singleton<KOOODOBOGBA>.Instance.NLHBNKALNLI(41210) != null;
	}

	public override void DMACILDKJIL()
	{
		FMKBBGMANLH();
		JDNLGFFPFBA = true;
		DIBKKHCPKOF = false;
		LBIAFHJENIJ = false;
		DCAPAAGLBKA = 0;
		FFKALOHGPNH = 0f;
		Singleton<MessageSystemEx>.Instance.RemoveListener(1010002u, FFBGIKAHIIP);
		Singleton<MessageSystemEx>.Instance.AddListener(1010002u, FFBGIKAHIIP);
	}

	private void MMFIKJIAKAE()
	{
		if (DCAPAAGLBKA >= 10)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[Cutscene] opening give up, cutscene system not ready");
			return;
		}
		DCAPAAGLBKA++;
		LBIAFHJENIJ = true;
		FFKALOHGPNH = 0.5f;
	}

	public override void HFDIIEGCJFF()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1010002u, FFBGIKAHIIP);
		JDNLGFFPFBA = false;
		DIBKKHCPKOF = false;
		LBIAFHJENIJ = false;
		DCAPAAGLBKA = 0;
		PMENKMAIEBE?.GNCHLMIOCBK(this);
		PMENKMAIEBE = null;
		FMJCAMCFCAI?.BACFGFJGMAP();
	}

	public override void BIAFEHHDHEF()
	{
		FMKBBGMANLH();
	}

	private void FFBGIKAHIIP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1010002u, FFBGIKAHIIP);
		JDNLGFFPFBA = false;
		DIBKKHCPKOF = true;
		CAEGHPDPIAD = 0f;
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.CutsceneProbe))
		{
			ICGIBJMKKJL.JDBICMFCDPD("[CutsceneProbe] host mainPanelStart received, opening pending");
		}
	}
}
