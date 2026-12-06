using CommonFrameWork;
using GF2.Message;

public class HBBBADBKHDA
{
	public enum FHCAKBGNMBD
	{
		None,
		OnReconnectDisplayOpen,
		OnReconnectDisplayClose,
		OnDialogDisplayOpen,
		OnDialogDisplayClose
	}

	private KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF KDPBKHEIEPD;

	private FHCAKBGNMBD CPHJMNPNHJH;

	public HBBBADBKHDA()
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

	public void Update()
	{
		if (CPHJMNPNHJH == FHCAKBGNMBD.OnReconnectDisplayOpen && KDPBKHEIEPD == null)
		{
			KOOODOBOGBA.CEPFGOGEGON.EMKDEAHEJOG eMKDEAHEJOG = Singleton<KOOODOBOGBA>.Instance.NFACCGKJABF(LODPNJFOIBN.UIConnectingMaskPanel, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo) as KOOODOBOGBA.CEPFGOGEGON.EMKDEAHEJOG;
			KDPBKHEIEPD = eMKDEAHEJOG.GDFBCGBFABO;
			Singleton<MessageSystemEx>.Instance.SendMessage(4012u, null);
		}
		if (CPHJMNPNHJH != FHCAKBGNMBD.OnReconnectDisplayOpen && KDPBKHEIEPD != null)
		{
			Singleton<KOOODOBOGBA>.Instance.GCMPDPMGDHN(KDPBKHEIEPD);
			KDPBKHEIEPD = null;
		}
	}

	public void NBFHDABCPBK(FHCAKBGNMBD DCNCKLOKFJM)
	{
		if (DCNCKLOKFJM == FHCAKBGNMBD.None)
		{
			CPHJMNPNHJH = FHCAKBGNMBD.None;
		}
		if (CPHJMNPNHJH == FHCAKBGNMBD.OnDialogDisplayClose)
		{
			CPHJMNPNHJH = FHCAKBGNMBD.None;
		}
		if (CPHJMNPNHJH == FHCAKBGNMBD.OnReconnectDisplayClose)
		{
			CPHJMNPNHJH = FHCAKBGNMBD.None;
		}
		if (CPHJMNPNHJH < DCNCKLOKFJM)
		{
			CPHJMNPNHJH = DCNCKLOKFJM;
		}
	}
}
