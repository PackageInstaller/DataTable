using CommonFrameWork;
using GF2.Message;

public sealed class JHHDCHNJHHH : OIDHGFNNGGL
{
	private bool INJDIALOGLP;

	private void FAGAHPHCJAH(bool PLDNADKNAIA)
	{
		if (INJDIALOGLP != PLDNADKNAIA)
		{
			INJDIALOGLP = PLDNADKNAIA;
			Singleton<MessageSystemEx>.Instance.SendMessage(5010u, null, 21);
		}
	}

	public float IJILLMPIOLP(EGEBICHCFIF OHOBGIGFMNL)
	{
		Singleton<AccountNetCmdHandler>.Instance.FOMOLCKAMHD(FAGAHPHCJAH);
		return INJDIALOGLP ? 1 : 0;
	}

	public void PHFHIEMKNMH(EGEBICHCFIF OHOBGIGFMNL, float IMBDBDFDNLH)
	{
		Singleton<AccountNetCmdHandler>.Instance.PENFOJEHJPK();
		Singleton<MessageSystemEx>.Instance.SendMessage(5010u, null, 21);
	}

	public bool BKMHMDGCDIF(EGEBICHCFIF OHOBGIGFMNL)
	{
		if (!KBEBLHEANKM.LHPJEEKKJCE())
		{
			return false;
		}
		if (KBEBLHEANKM.BAJCCPMCAIN())
		{
			return false;
		}
		if (KBEBLHEANKM.OKNPILEHHAG())
		{
			return false;
		}
		if (!Singleton<AccountNetCmdHandler>.Instance.EOOIAOKBHOM())
		{
			return false;
		}
		return true;
	}

	public JHHDCHNJHHH()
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
