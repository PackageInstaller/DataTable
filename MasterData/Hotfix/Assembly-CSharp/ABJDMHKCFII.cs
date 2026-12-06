using CommonFrameWork;

public class ABJDMHKCFII : EPOKDMHLMBG
{
	public uint CEMLMEJLBMA
	{
		get
		{
			if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.UniteBattle))
			{
				return 0u;
			}
			if (Singleton<KILGDGPEMBF>.Instance.PLCOCACAEEC() && Singleton<KILGDGPEMBF>.Instance.LKKCGHJFOKJ() > 0)
			{
				return (uint)Singleton<KILGDGPEMBF>.Instance.LKKCGHJFOKJ();
			}
			return (uint)Singleton<KILGDGPEMBF>.Instance.KHKMMMPFIJG();
		}
	}

	public uint PHFCPKNENHD => Singleton<KILGDGPEMBF>.Instance.EEACBDHKFNO()?.PHFCPKNENHD ?? 0;

	public bool OEEANKAJDLH
	{
		get
		{
			if (Singleton<KILGDGPEMBF>.Instance.PLCOCACAEEC())
			{
				return Singleton<KILGDGPEMBF>.Instance.LKKCGHJFOKJ() > 0;
			}
			return false;
		}
	}

	public bool FNLGCMJABCJ => Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.UniteBattle);

	public ABJDMHKCFII()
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
