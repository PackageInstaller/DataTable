using System;
using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class AJKOMNDGNJL : Singleton<AJKOMNDGNJL>
{
	private List<int> EHGNNONDCHJ;

	private void EGPDDICDGFO(AAFJFPCGFGF FJIJPJEHALB)
	{
		if (EHGNNONDCHJ != null && EHGNNONDCHJ.Contains(FJIJPJEHALB.IBHNLJJEAMN))
		{
			return;
		}
		if (FJIJPJEHALB.IBHNLJJEAMN == -2010000)
		{
			string fGEANDDHBBM = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(64L).NHIJNFCHPLL);
			string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(260070);
			MessageBox.FJCKNDEFDKB(fGEANDDHBBM, fCMKJABEDAA, null, (object obj) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Invalid comparison between Unknown and Obj
				if (/*Error near IL_0007: Stack underflow*/ > (/*Error near IL_0002: Stack underflow*/ & 3))
				{
					/*Error: Invalid branch target*/;
				}
				if ((object)/*Error near IL_000a: Stack underflow*/ != ((object[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				_ = 6;
				/*Error: End of method reached without returning.*/;
			}, ONFDAMPJGNA: true, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
			return;
		}
		if (FJIJPJEHALB.IBHNLJJEAMN == -11200)
		{
			IGNHIHMNJPB dKMPBDOFJNA = new IGNHIHMNJPB();
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, (int ret) =>
			{
				if (ret == -1000001)
				{
					LoggerHelper.Error("CS_GetCurrStage Callback!");
					Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
					Singleton<AccountNetCmdHandler>.Instance.PLFJIHMFPOB();
				}
			});
			return;
		}
		int num = Mathf.Abs(FJIJPJEHALB.IBHNLJJEAMN);
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.TestErrorCode))
		{
			PDOCNHDPILG.DLPJCGHFIBL("错误码: " + num);
		}
		else if (num < Mathf.Abs(-1000000) || num > Mathf.Abs(-2000000))
		{
			string empty = string.Empty;
			empty = ((num >= Mathf.Abs(-1000000)) ? CEPCJPNFBIC.OLJNPGFPNFD(num) : HOMJKCMHFCE.OEFJKLGKDEC((int)(LKPKEOCIFAI.IPPDADJLIGP.GetDataById(num)?.MOMEFAKPFBL ?? 0)));
			if (empty.Equals("undefined"))
			{
				empty = "undefined:" + num;
			}
			PDOCNHDPILG.DLPJCGHFIBL(empty);
			try
			{
				LoggerHelper.Error($"{FJIJPJEHALB}  define {(OOBABDMOAKP)FJIJPJEHALB.IBHNLJJEAMN}");
			}
			catch (Exception ex)
			{
				LoggerHelper.Error(ex.ToString());
			}
		}
	}

	private void DNMBGNEOJPI()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AAFJFPCGFGF>(AFKDMDMGOAJ.MsgScReportError, EGPDDICDGFO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EMAFBAPHDDL>(AFKDMDMGOAJ.MsgScReportWarning, HPJEFNCGMIE);
		Singleton<OLOPEGPBALI>.Instance.KEMKLMMMDIH<AAFJFPCGFGF>(AFKDMDMGOAJ.MsgScReportError, EGPDDICDGFO);
	}

	private void JELBJONPGEB()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<AAFJFPCGFGF>(AFKDMDMGOAJ.MsgScReportError, EGPDDICDGFO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<EMAFBAPHDDL>(AFKDMDMGOAJ.MsgScReportWarning, HPJEFNCGMIE);
		Singleton<OLOPEGPBALI>.Instance.FNLJCPIAHAA<AAFJFPCGFGF>(AFKDMDMGOAJ.MsgScReportError, EGPDDICDGFO);
	}

	public void GCOIBHGFMOC()
	{
		JELBJONPGEB();
	}

	private void OLHJJEJJGNP(AAFJFPCGFGF FJIJPJEHALB)
	{
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: Unknown opcode: 0xCC*/;
	}

	public void LPGHBBNLIFA(List<int> NBNFEANCJNA = null)
	{
		DNMBGNEOJPI();
		EHGNNONDCHJ = NBNFEANCJNA;
	}

	private void HPJEFNCGMIE(EMAFBAPHDDL FJIJPJEHALB)
	{
		if (FJIJPJEHALB.IBHNLJJEAMN == -10007)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(1111));
		}
		_ = $"ServerResponseError: protocol_id:{FJIJPJEHALB.IMEGLDFKOOA},error_no:{FJIJPJEHALB.IBHNLJJEAMN},error_msg:{FJIJPJEHALB.KHFNKFFHFAL}";
	}
}
