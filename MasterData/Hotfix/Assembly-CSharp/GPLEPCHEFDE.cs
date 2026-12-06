using System.Runtime.CompilerServices;

public class GPLEPCHEFDE
{
	[CompilerGenerated]
	private uint PODCBBBFBJM__BackingField;

	[CompilerGenerated]
	private uint CLJHCBFGOCL__BackingField;

	[CompilerGenerated]
	private uint DHMNHHGJCPL__BackingField;

	[CompilerGenerated]
	private uint BHHDAHJCFPM__BackingField;

	[CompilerGenerated]
	private uint DPJCOBPKLOL__BackingField;

	[CompilerGenerated]
	private uint OLFIGHLKFHB__BackingField;

	[CompilerGenerated]
	private uint IFIBOGBKBEA__BackingField;

	public uint EEKPIJAHOFK
	{
		[CompilerGenerated]
		get
		{
			return PODCBBBFBJM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PODCBBBFBJM__BackingField = value;
		}
	}

	public uint MHLBFDCIHJG
	{
		[CompilerGenerated]
		get
		{
			return CLJHCBFGOCL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CLJHCBFGOCL__BackingField = value;
		}
	}

	public uint ODMGAMKHBCC
	{
		[CompilerGenerated]
		get
		{
			return DHMNHHGJCPL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DHMNHHGJCPL__BackingField = value;
		}
	}

	public uint IJDPPLOPAIJ
	{
		[CompilerGenerated]
		get
		{
			return BHHDAHJCFPM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BHHDAHJCFPM__BackingField = value;
		}
	}

	public uint OMEBACNCLBF
	{
		[CompilerGenerated]
		get
		{
			return DPJCOBPKLOL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DPJCOBPKLOL__BackingField = value;
		}
	}

	public uint KIJPPMJDOHA
	{
		[CompilerGenerated]
		get
		{
			return OLFIGHLKFHB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OLFIGHLKFHB__BackingField = value;
		}
	}

	public uint KOCHLLCBFOB
	{
		[CompilerGenerated]
		get
		{
			return IFIBOGBKBEA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IFIBOGBKBEA__BackingField = value;
		}
	}

	public bool MKDHEDPIIJG => OMEBACNCLBF != 0;

	public void PKBKGFGNFBL(DOLMMFBECKG GLJCEGGBFHC)
	{
		EEKPIJAHOFK = GLJCEGGBFHC.EEKPIJAHOFK;
		MHLBFDCIHJG = GLJCEGGBFHC.MFBEFLKHIHE;
		ODMGAMKHBCC = GLJCEGGBFHC.ODMGAMKHBCC;
		IJDPPLOPAIJ = GLJCEGGBFHC.IJDPPLOPAIJ;
		GPADDNFBDPJ dataById = LKPKEOCIFAI.HINOFCFDEEM.GetDataById(MHLBFDCIHJG);
		if (dataById != null)
		{
			KIJPPMJDOHA = dataById.KLKBGNEDFOE;
			HPCBGDILPGO();
		}
	}

	public GPLEPCHEFDE()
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

	private void HPCBGDILPGO()
	{
		if (ODMGAMKHBCC != 0)
		{
			LNBAPPOCIFG dataById = LKPKEOCIFAI.EIAIDILJBDL.GetDataById(ODMGAMKHBCC);
			if (dataById != null)
			{
				OMEBACNCLBF = dataById.BDNBLOEGKKA;
			}
		}
		KOCHLLCBFOB = (KIJPPMJDOHA * (100 - OMEBACNCLBF) + 100 - 1) / 100;
	}

	public void LJJGFELKABK(uint MLIPNCDBNMN)
	{
		ODMGAMKHBCC = MLIPNCDBNMN;
		HPCBGDILPGO();
	}
}
