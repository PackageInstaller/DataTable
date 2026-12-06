using CommonFrameWork;
using GF2.Message;

public class JNCGDMJIPFM : GMGHLOGLJHG
{
	protected override void FAHBAIGEDHJ()
	{
		base.FAHBAIGEDHJ();
		Singleton<MessageSystemEx>.Instance.RemoveListener(NAOHNJFPNOP.LoginSucAndCanSendMessage, KJNHCNNOFOI);
	}

	public JNCGDMJIPFM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ == /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override async void IAEAODFINFO()
	{
		GGIPNFAELMM gGIPNFAELMM = LBAGFFMFJLC.FGHGKIBKNKH.EAKHHICFHPB();
		Singleton<OLOPEGPBALI>.Instance.BMDGBDEODEK(gGIPNFAELMM.IJFEJPCDBKJ, gGIPNFAELMM.ECMOCKMILON);
		if ((await LNLCLNHFGMF<IAPDMKMFHNP>(AFKDMDMGOAJ.MsgScDarkZoneLogin)).Item2 != ADACNNHIHMJ.Success)
		{
			KJFBKFFEHOJ(JBPOEBBEHFG.FailedBack);
		}
	}

	protected override void GDFIIIIBNKO()
	{
		base.GDFIIIIBNKO();
		Singleton<MessageSystemEx>.Instance.AddListener(NAOHNJFPNOP.LoginSucAndCanSendMessage, KJNHCNNOFOI);
	}

	private void KJNHCNNOFOI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KJFBKFFEHOJ(JBPOEBBEHFG.Success);
	}
}
