using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;

internal sealed class EIHHPPAADKL : IDisposable
{
	[CompilerGenerated]
	private sealed class PHGBAMLKPBJ
	{
		public LODPNJFOIBN panel;

		public object data;

		internal JMONJFCHFJH IEBHNDKBGIH()
		{
			return Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(panel, data);
		}

		public PHGBAMLKPBJ()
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

	[CompilerGenerated]
	private sealed class OCPEDJKCMOE
	{
		public EIHHPPAADKL request;

		internal void AMHGMNKBDAP(JMONJFCHFJH t, object data)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xCE*/;
		}

		public OCPEDJKCMOE()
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

		internal void CHABJOPFMKO(JMONJFCHFJH t, object data)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xCE*/;
		}
	}

	private static readonly HashSet<EIHHPPAADKL> CALGLMJKFMC = new HashSet<EIHHPPAADKL>();

	private JMONJFCHFJH CALAGKJPPDG;

	private long HNPMAKOFEGO;

	public static bool DGNIOFIBODL
	{
		get
		{
			CALGLMJKFMC.RemoveWhere((EIHHPPAADKL request) => request.CALAGKJPPDG != null && (request.CALAGKJPPDG.IKGLCCPIDLH() != request.HNPMAKOFEGO || !request.CALAGKJPPDG.AFFJPPPMDLD()));
			return CALGLMJKFMC.Count > 0;
		}
	}

	public void Dispose()
	{
		CALGLMJKFMC.Remove(this);
	}

	public static JMONJFCHFJH MOEEIJKEIHH(LODPNJFOIBN DOOKDDOEPED, object DMLAAAJAFLL = null)
	{
		PHGBAMLKPBJ pHGBAMLKPBJ = new PHGBAMLKPBJ();
		pHGBAMLKPBJ.panel = DOOKDDOEPED;
		pHGBAMLKPBJ.data = DMLAAAJAFLL;
		return LNKGGAMBIDN(() => Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(pHGBAMLKPBJ.panel, pHGBAMLKPBJ.data));
	}

	public static JMONJFCHFJH LNKGGAMBIDN(Func<JMONJFCHFJH> FDCNIHBPOAJ)
	{
		OCPEDJKCMOE CS_0024_003C_003E8__locals8 = new OCPEDJKCMOE();
		CS_0024_003C_003E8__locals8.request = new EIHHPPAADKL();
		CALGLMJKFMC.Add(CS_0024_003C_003E8__locals8.request);
		try
		{
			JMONJFCHFJH jMONJFCHFJH = FDCNIHBPOAJ();
			CS_0024_003C_003E8__locals8.request.CALAGKJPPDG = jMONJFCHFJH;
			CS_0024_003C_003E8__locals8.request.HNPMAKOFEGO = jMONJFCHFJH?.IKGLCCPIDLH() ?? (-1);
			if (jMONJFCHFJH is NJAHFIIIBEB.CEEEABDKJKP cEEEABDKJKP && jMONJFCHFJH.AFFJPPPMDLD() && CS_0024_003C_003E8__locals8.request.HNPMAKOFEGO != -1 && CALGLMJKFMC.Contains(CS_0024_003C_003E8__locals8.request))
			{
				cEEEABDKJKP.LANABCFKEAD((JMONJFCHFJH t, object data) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xCE*/;
				});
				cEEEABDKJKP.OPBAHKDGJKJ((JMONJFCHFJH t, object data) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xCE*/;
				});
			}
			else
			{
				CS_0024_003C_003E8__locals8.request.Dispose();
			}
			return jMONJFCHFJH;
		}
		catch
		{
			CS_0024_003C_003E8__locals8.request.Dispose();
			throw;
		}
	}

	public static void NIJCKENBIHJ()
	{
		CALGLMJKFMC.Clear();
	}

	public EIHHPPAADKL()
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
