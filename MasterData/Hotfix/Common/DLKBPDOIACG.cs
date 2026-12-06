using System.Runtime.CompilerServices;

public struct DLKBPDOIACG
{
	[CompilerGenerated]
	private int BHGBLHPBCBG__BackingField;

	[CompilerGenerated]
	private int FLCIJPAKHGL__BackingField;

	private int GCHGKKPBKKI;

	private int GGHKGDKCMOM;

	public int EONOOGNOELK
	{
		[CompilerGenerated]
		get
		{
			return BHGBLHPBCBG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BHGBLHPBCBG__BackingField = value;
		}
	}

	public int OBHAFOKGNNP
	{
		[CompilerGenerated]
		get
		{
			return FLCIJPAKHGL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FLCIJPAKHGL__BackingField = value;
		}
	}

	public int JMJFAFKONOK
	{
		get
		{
			return GCHGKKPBKKI | EONOOGNOELK;
		}
		private set
		{
			GCHGKKPBKKI = value;
		}
	}

	public unsafe int KEPIDLIGELF
	{
		get
		{
			return GGHKGDKCMOM | OBHAFOKGNNP;
		}
		private set
		{
			//IL_0004: Invalid comparison between Unknown and F4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_0005: Stack underflow*/ == (float)(*(int*)(nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Invalid branch target*/;
		}
	}

	public bool HDHOGDCMPEA(int NALIIOEGOEI)
	{
		return (NALIIOEGOEI & KEPIDLIGELF) != 0;
	}

	public unsafe void NMJBIBHMIFL(int NALIIOEGOEI)
	{
		//IL_0004: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_0005: Stack underflow*/ == (float)(*(int*)(nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Invalid branch target*/;
	}

	public bool HDHOGDCMPEA(DLKBPDOIACG IELLMCKELLK)
	{
		return (IELLMCKELLK.JMJFAFKONOK & KEPIDLIGELF) != 0;
	}

	public DLKBPDOIACG(int IELLMCKELLK, int NALIIOEGOEI)
	{
		EONOOGNOELK = IELLMCKELLK;
		OBHAFOKGNNP = NALIIOEGOEI;
		GCHGKKPBKKI = IELLMCKELLK;
		GGHKGDKCMOM = NALIIOEGOEI;
	}

	public void NIJCKENBIHJ()
	{
		EONOOGNOELK = 0;
		OBHAFOKGNNP = 0;
		GCHGKKPBKKI = 0;
		GGHKGDKCMOM = 0;
	}

	public void PKBJDDMKOOD(int LCHEENAAGGA, bool BHPNDNOPFBE)
	{
		if (BHPNDNOPFBE)
		{
			GCHGKKPBKKI |= LCHEENAAGGA;
		}
		else
		{
			GGHKGDKCMOM |= LCHEENAAGGA;
		}
	}

	public DLKBPDOIACG(int NALIIOEGOEI)
	{
		EONOOGNOELK = 0;
		OBHAFOKGNNP = NALIIOEGOEI;
		GCHGKKPBKKI = 0;
		GGHKGDKCMOM = NALIIOEGOEI;
	}

	public void HNEKPLEGCMB(int LCHEENAAGGA, bool BHPNDNOPFBE)
	{
		if (BHPNDNOPFBE)
		{
			GCHGKKPBKKI &= ~LCHEENAAGGA;
		}
		else
		{
			GGHKGDKCMOM &= ~LCHEENAAGGA;
		}
	}
}
