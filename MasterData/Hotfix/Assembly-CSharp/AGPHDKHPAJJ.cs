using System;
using CommonFrameWork;

public class AGPHDKHPAJJ : MKNJMGPFHFM
{
	public override uint KAHJDEJDDFL()
	{
		uint num = MPIPLOOAEOJ;
		for (uint num2 = DAEIBPFGBIB; num2 < JNBGDIEACLI; num2++)
		{
			OMFMIFFICBG dataById = LKPKEOCIFAI.PCCIAPPBHLG.GetDataById(num2 + 1);
			num += dataById.GOLBJICPKEE;
		}
		return num - HLCPHAOIJGD;
	}

	public override void MPCNKJNKGOL(long IHCHOJFOAAJ)
	{
		MPIPLOOAEOJ = (HLCPHAOIJGD = Singleton<AccountNetCmdHandler>.Instance.DDJPHFIBOCN());
		JNBGDIEACLI = (DAEIBPFGBIB = Singleton<AccountNetCmdHandler>.Instance.GetLevel());
	}

	public override uint EFMGLPGPNEA()
	{
		uint num = Math.Min(JNBGDIEACLI + 1, (uint)LKPKEOCIFAI.HJEOEEHIBHG.BAOEPAKCDLP);
		return LKPKEOCIFAI.PCCIAPPBHLG.GetDataById(num)?.GOLBJICPKEE ?? 0;
	}

	public AGPHDKHPAJJ()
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

	public override void CNOJEBGJKCK()
	{
		MPIPLOOAEOJ = Singleton<AccountNetCmdHandler>.Instance.DDJPHFIBOCN();
		JNBGDIEACLI = Singleton<AccountNetCmdHandler>.Instance.GetLevel();
	}

	public override float DPAOBPBONMP()
	{
		uint num = Math.Min(JNBGDIEACLI + 1, (uint)LKPKEOCIFAI.HJEOEEHIBHG.BAOEPAKCDLP);
		OMFMIFFICBG dataById = LKPKEOCIFAI.PCCIAPPBHLG.GetDataById(num);
		if (dataById != null)
		{
			return (float)MPIPLOOAEOJ / (float)dataById.GOLBJICPKEE;
		}
		return 0f;
	}

	public override float FFOJLEHFFIM()
	{
		uint num = Math.Min(DAEIBPFGBIB + 1, (uint)LKPKEOCIFAI.HJEOEEHIBHG.BAOEPAKCDLP);
		OMFMIFFICBG dataById = LKPKEOCIFAI.PCCIAPPBHLG.GetDataById(num);
		if (dataById != null)
		{
			return (float)HLCPHAOIJGD / (float)dataById.GOLBJICPKEE;
		}
		return 0f;
	}
}
