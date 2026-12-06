using UnityEngine;

internal sealed class MEPABGOJBJJ
{
	private const string OBMPCABEPHF = "[VolumeTrigger]";

	private JBHMHOJFLMM[] CAIHPOKHLEB;

	private int ODPPCMDPEDG;

	private bool NKLKLOPPOMH;

	private float DAJCDMAMFBD;

	private bool DGJFAKBMIHL;

	internal JBHMHOJFLMM[] LGFMDEONNHI => CAIHPOKHLEB;

	internal int NPCFGIAJHHJ => ODPPCMDPEDG;

	internal void NIJCKENBIHJ()
	{
		CAIHPOKHLEB = null;
		ODPPCMDPEDG = 0;
		NKLKLOPPOMH = false;
		DAJCDMAMFBD = 0f;
		DGJFAKBMIHL = false;
	}

	private bool BKOJCCLCPJL(OABCCAIDJJH DCNCKLOKFJM, out NOIBENINIII BMKECDJALMK)
	{
		BMKECDJALMK = null;
		int num = DCNCKLOKFJM.PLOJGEPEHHL;
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		if (nOIBENINIII == null)
		{
			return false;
		}
		DGJFAKBMIHL = false;
		Vector3 ePHLMOAEEOJ = nOIBENINIII.FGFGFDDKLPC;
		BMKECDJALMK = nOIBENINIII;
		CNDHCHGCEMA[] array = DCNCKLOKFJM.KGCGOMHGGGG;
		for (int i = 0; i < num; i++)
		{
			ref CNDHCHGCEMA reference = ref array[i];
			if (!reference.JEKKLONAJKK)
			{
				continue;
			}
			bool flag = PHHNEBNGDAP.DAONJGCADCK(ref reference, ePHLMOAEEOJ, 0.1f, 1.8f) && PHHNEBNGDAP.OGMJGDCLEOA(ref reference, ePHLMOAEEOJ, reference.BPBGGLJHHIO, 0.1f, 1.8f);
			if (flag != reference.BPBGGLJHHIO)
			{
				HLLKLCIIBHM hLLKLCIIBHM = (flag ? HLLKLCIIBHM.Enter : HLLKLCIIBHM.Exit);
				if (!HLPNBCJEGLJ.DFAAKGNJLNJ(reference.APDEAGJFCDI, hLLKLCIIBHM))
				{
					reference.BPBGGLJHHIO = flag;
					continue;
				}
				if (reference.BFPDEPBEOAK == GHJBANOJLLM.Once && (flag ? reference.JFKJADCONEN : reference.AOBHDCGBKKH))
				{
					reference.BPBGGLJHHIO = flag;
					continue;
				}
				if (ODPPCMDPEDG >= CAIHPOKHLEB.Length)
				{
					ANPOCKIPPIM();
					continue;
				}
				CAIHPOKHLEB[ODPPCMDPEDG].JGHOMMNALCB = i;
				CAIHPOKHLEB[ODPPCMDPEDG].APDEAGJFCDI = hLLKLCIIBHM;
				ODPPCMDPEDG++;
				reference.BPBGGLJHHIO = flag;
			}
		}
		return ODPPCMDPEDG > 0;
	}

	public MEPABGOJBJJ()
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

	internal bool MONPAEBABBA(OABCCAIDJJH DCNCKLOKFJM, out NOIBENINIII BMKECDJALMK)
	{
		BMKECDJALMK = null;
		ODPPCMDPEDG = 0;
		if (DCNCKLOKFJM.PLOJGEPEHHL == 0)
		{
			return false;
		}
		DAJCDMAMFBD = 0f;
		return BKOJCCLCPJL(DCNCKLOKFJM, out BMKECDJALMK);
	}

	internal void GGMBBFPLMHH(int CCFNJIAIHMB)
	{
		ODPPCMDPEDG = 0;
		NKLKLOPPOMH = false;
		DAJCDMAMFBD = 0f;
		DGJFAKBMIHL = true;
		int num = Mathf.Max(CCFNJIAIHMB, 8);
		if (CAIHPOKHLEB == null || CAIHPOKHLEB.Length < num)
		{
			CAIHPOKHLEB = new JBHMHOJFLMM[num];
		}
	}

	internal bool JGKBJNMGBKI(OABCCAIDJJH DCNCKLOKFJM, float PHLIBECGKMO, out NOIBENINIII BMKECDJALMK)
	{
		BMKECDJALMK = null;
		ODPPCMDPEDG = 0;
		if (DCNCKLOKFJM.PLOJGEPEHHL == 0)
		{
			return false;
		}
		DAJCDMAMFBD += PHLIBECGKMO;
		if (DAJCDMAMFBD < 0.1f && !DGJFAKBMIHL)
		{
			return false;
		}
		DAJCDMAMFBD = 0f;
		return BKOJCCLCPJL(DCNCKLOKFJM, out BMKECDJALMK);
	}

	private void ANPOCKIPPIM()
	{
		if (!NKLKLOPPOMH)
		{
			NKLKLOPPOMH = true;
			ICGIBJMKKJL.JDBICMFCDPD("[VolumeTrigger] hit buffer full: cap={0}", CAIHPOKHLEB.Length);
		}
	}
}
