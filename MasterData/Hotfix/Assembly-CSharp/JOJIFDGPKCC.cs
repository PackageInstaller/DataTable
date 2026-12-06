using System.Text;

public sealed class JOJIFDGPKCC : PFOHOGPEOAD
{
	private sealed class EGPMOBLIPHM
	{
		public bool DEKFDKHELHK;

		public int DNEECAMACGF;

		public long GHMLFLKPBGO;

		public EGPMOBLIPHM()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private const string NJLONMBECJE = "__es_entity_hud_play_state";

	private readonly int CMFGNPAGLIM;

	private readonly float FNPFBMCAIHG;

	private readonly float BFPGNKLOJKO;

	private bool NIJIFMKCDEC;

	private long KNFEBNFHIKL;

	private long ECPELJDFDAC;

	private EGPMOBLIPHM LINOBBOOCCB;

	protected override KJDPLLNIBGE KAFJNIDDLCP(ENDHLKKDEPG JDNMKPCKAOB)
	{
		EECGILIAIAN oJMGDPAPKNL = OJMGDPAPKNL;
		if (oJMGDPAPKNL == null)
		{
			return KJDPLLNIBGE.FAIL;
		}
		AMINIABJBLC aMINIABJBLC = JDNMKPCKAOB.KFFDPKCLPJH;
		long num = aMINIABJBLC.CNFHLMJFGAJ();
		EGPMOBLIPHM eGPMOBLIPHM = BEKFPDMFLLM(JDNMKPCKAOB);
		if (NIJIFMKCDEC && eGPMOBLIPHM != null && !IJDJKBNJBDN(eGPMOBLIPHM))
		{
			HONDOHHLBEO();
		}
		if (!NIJIFMKCDEC && eGPMOBLIPHM != null && KHLHJHAENLD(eGPMOBLIPHM, num))
		{
			NIJIFMKCDEC = true;
			KNFEBNFHIKL = eGPMOBLIPHM.GHMLFLKPBGO;
			LINOBBOOCCB = eGPMOBLIPHM;
		}
		if (NIJIFMKCDEC)
		{
			if (num < KNFEBNFHIKL)
			{
				return KJDPLLNIBGE.SUCC;
			}
			NOJPIFHIDAJ();
			HONDOHHLBEO();
			ECPELJDFDAC = num + (long)(BFPGNKLOJKO * (float)aMINIABJBLC.OGFJJJNPFAM());
			return KJDPLLNIBGE.SUCC;
		}
		if (num < ECPELJDFDAC)
		{
			return KJDPLLNIBGE.SUCC;
		}
		float num2 = oJMGDPAPKNL.PBLCNCNOFKC(CMFGNPAGLIM, FNPFBMCAIHG);
		if (num2 <= 0f)
		{
			return KJDPLLNIBGE.SUCC;
		}
		NIJIFMKCDEC = true;
		KNFEBNFHIKL = num + (long)(num2 * (float)aMINIABJBLC.OGFJJJNPFAM());
		LINOBBOOCCB = eGPMOBLIPHM;
		if (eGPMOBLIPHM != null)
		{
			eGPMOBLIPHM.DEKFDKHELHK = true;
			eGPMOBLIPHM.DNEECAMACGF = CMFGNPAGLIM;
			eGPMOBLIPHM.GHMLFLKPBGO = KNFEBNFHIKL;
		}
		return KJDPLLNIBGE.SUCC;
	}

	private bool IJDJKBNJBDN(EGPMOBLIPHM DCNCKLOKFJM)
	{
		if (DCNCKLOKFJM != null && DCNCKLOKFJM.DEKFDKHELHK && DCNCKLOKFJM.DNEECAMACGF == CMFGNPAGLIM)
		{
			return DCNCKLOKFJM.GHMLFLKPBGO == KNFEBNFHIKL;
		}
		return false;
	}

	private void HONDOHHLBEO()
	{
		NIJIFMKCDEC = false;
		KNFEBNFHIKL = 0L;
		LINOBBOOCCB = null;
	}

	private void NOJPIFHIDAJ()
	{
		if (LINOBBOOCCB != null && LINOBBOOCCB.DEKFDKHELHK && LINOBBOOCCB.DNEECAMACGF == CMFGNPAGLIM && LINOBBOOCCB.GHMLFLKPBGO == KNFEBNFHIKL)
		{
			LINOBBOOCCB.DEKFDKHELHK = false;
			LINOBBOOCCB.GHMLFLKPBGO = 0L;
		}
	}

	protected override void DBACIKCGNHB(StringBuilder NLPHAFMBOPM, ENDHLKKDEPG JDNMKPCKAOB)
	{
		long num = ((JDNMKPCKAOB?.KFFDPKCLPJH != null) ? JDNMKPCKAOB.KFFDPKCLPJH.CNFHLMJFGAJ() : 0);
		NLPHAFMBOPM.Append(" | emoji=").Append(CMFGNPAGLIM).Append(" seconds=")
			.Append(FNPFBMCAIHG)
			.Append(" cd=")
			.Append(BFPGNKLOJKO)
			.Append(" playing=")
			.Append(NIJIFMKCDEC)
			.Append(" playRemain=")
			.Append(KNFEBNFHIKL - num)
			.Append(" cdRemain=")
			.Append(ECPELJDFDAC - num);
	}

	private static EGPMOBLIPHM BEKFPDMFLLM(ENDHLKKDEPG JDNMKPCKAOB)
	{
		DDAGPFOHOGC dDAGPFOHOGC = JDNMKPCKAOB?.KMINPCPMAPL;
		if (dDAGPFOHOGC == null)
		{
			return null;
		}
		if (dDAGPFOHOGC.EJFKOLNJNDA("__es_entity_hud_play_state", out var IMBDBDFDNLH) && IMBDBDFDNLH is EGPMOBLIPHM result)
		{
			return result;
		}
		EGPMOBLIPHM eGPMOBLIPHM = new EGPMOBLIPHM();
		dDAGPFOHOGC.FEFCMDCNIAL("__es_entity_hud_play_state", eGPMOBLIPHM);
		return eGPMOBLIPHM;
	}

	private bool KHLHJHAENLD(EGPMOBLIPHM DCNCKLOKFJM, long NPCCFMGCDCI)
	{
		if (DCNCKLOKFJM != null && DCNCKLOKFJM.DEKFDKHELHK && DCNCKLOKFJM.DNEECAMACGF == CMFGNPAGLIM)
		{
			return NPCCFMGCDCI < DCNCKLOKFJM.GHMLFLKPBGO;
		}
		return false;
	}

	public override void PGOBNPCMNHA()
	{
		NOJPIFHIDAJ();
		HONDOHHLBEO();
	}

	public JOJIFDGPKCC(EECGILIAIAN FBDAJJHBKAD, int NBCAEGJOKDJ, float GBCDHGCNHLD, float NPGBDLEIDIM)
		: base(FBDAJJHBKAD)
	{
		CMFGNPAGLIM = NBCAEGJOKDJ;
		FNPFBMCAIHG = GBCDHGCNHLD;
		BFPGNKLOJKO = ((NPGBDLEIDIM < 0f) ? 0f : NPGBDLEIDIM);
	}
}
