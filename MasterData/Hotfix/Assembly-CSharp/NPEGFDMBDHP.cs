using CommonFrameWork;

public class NPEGFDMBDHP : MKNJMGPFHFM
{
	private EOICOPLMKAL LFKMKHDANDG;

	public override void MPCNKJNKGOL(long IHCHOJFOAAJ)
	{
		LFKMKHDANDG = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(IHCHOJFOAAJ);
		MPIPLOOAEOJ = (HLCPHAOIJGD = 0u);
		JNBGDIEACLI = (DAEIBPFGBIB = LFKMKHDANDG.JJDBINEHHEK);
	}

	public override float DPAOBPBONMP()
	{
		DNBMAADLBOI dataById = LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(JNBGDIEACLI + 1);
		if (dataById != null)
		{
			return (float)MPIPLOOAEOJ / (float)dataById.GOLBJICPKEE;
		}
		return 0f;
	}

	public override void CNOJEBGJKCK()
	{
		MPIPLOOAEOJ = 0u;
		JNBGDIEACLI = LFKMKHDANDG.JJDBINEHHEK;
	}

	public override uint EFMGLPGPNEA()
	{
		return LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(JNBGDIEACLI + 1)?.GOLBJICPKEE ?? 0;
	}

	public override float FFOJLEHFFIM()
	{
		DNBMAADLBOI dataById = LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(DAEIBPFGBIB + 1);
		if (dataById != null)
		{
			return (float)HLCPHAOIJGD / (float)dataById.GOLBJICPKEE;
		}
		return 0f;
	}

	public override uint KAHJDEJDDFL()
	{
		uint num = MPIPLOOAEOJ;
		for (uint num2 = DAEIBPFGBIB; num2 < JNBGDIEACLI; num2++)
		{
			DNBMAADLBOI dataById = LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(num2 + 1);
			num += dataById.GOLBJICPKEE;
		}
		return num - HLCPHAOIJGD;
	}

	public NPEGFDMBDHP()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((ushort)/*Error near IL_0002: ldloc 0 (out-of-bounds)*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
