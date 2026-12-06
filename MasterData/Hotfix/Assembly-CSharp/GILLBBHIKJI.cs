using CommonFrameWork;
using GF2.Message;

public class GILLBBHIKJI : DNPPMBDEKAD
{
	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(60003u, IJPODGDABOP);
	}

	protected override void OLNIFKIPHBG(object KLEKEKBHFIK, FEJCEGEILEB ILCDDLDDHCM)
	{
		if ((ILCDDLDDHCM as EEKHLLMLCPF).OMNMOPANPAB == JDMEEOAMAEI.GIHKAGKCKEL.HKEAMBENCAC())
		{
			base.OLNIFKIPHBG(KLEKEKBHFIK, ILCDDLDDHCM);
		}
	}

	private void IJPODGDABOP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JDMEEOAMAEI.GIHKAGKCKEL.PFJDKMCMFFE();
		OBOONDNMPED<KJCGKFDHPEK>(JDMEEOAMAEI);
		Singleton<MessageSystemEx>.Instance.SendMessage(NAOHNJFPNOP.LoginSucAndCanSendMessage, null, null);
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, global::LKIEDBJHDOG<KKCKODPIGNM> PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(NAOHNJFPNOP.LoginSuc, IJPODGDABOP);
	}

	public GILLBBHIKJI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldarg 146 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void PNOLCFCCOBC(object KLEKEKBHFIK, FEJCEGEILEB ILCDDLDDHCM)
	{
		if ((ILCDDLDDHCM as ALAEJLBAKAF).OMNMOPANPAB == JDMEEOAMAEI.GIHKAGKCKEL.HKEAMBENCAC())
		{
			JDMEEOAMAEI.GIHKAGKCKEL.FAHDBEACMNB();
			Singleton<MessageSystemEx>.Instance.SendMessage(NAOHNJFPNOP.ConnectSuc, null, null);
			POAKOALJNFE.MAGIOHFNPJF();
		}
	}

	protected override void FNOOHJDLLME(object KLEKEKBHFIK, FEJCEGEILEB ILCDDLDDHCM)
	{
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Unknown opcode: 0xFF*/;
		}
		if ((int)/*Error near IL_0048: Stack underflow*/ != 4)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0049: Stack underflow*/- /*Error near IL_0049: Stack underflow*/;
		/*Error near IL_0049: Not a type handle*/;
	}
}
