using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Google.Protobuf;

public class BDNAHCANFJC
{
	[CompilerGenerated]
	private sealed class BIJICLLNJBK
	{
		public Dictionary<uint, EOICOPLMKAL> dict;

		public Func<GBFPBLJIDCP, EOICOPLMKAL> _003C_003E9__3;

		public BIJICLLNJBK()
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

		internal List<EOICOPLMKAL> FJGKFMFEFJC(List<GBFPBLJIDCP> s)
		{
			return s.Select((GBFPBLJIDCP g) => (!dict.ContainsKey(g.BJHIGAPDGBP)) ? null : dict.get_Item(g.BJHIGAPDGBP)).Where((EOICOPLMKAL d) =>
			{
				if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}).ToList();
		}

		internal EOICOPLMKAL MGILMEBJDPK(GBFPBLJIDCP g)
		{
			if (!dict.ContainsKey(g.BJHIGAPDGBP))
			{
				return null;
			}
			return dict.get_Item(g.BJHIGAPDGBP);
		}
	}

	[CompilerGenerated]
	private long NDMIOGIJOAJ__BackingField;

	[CompilerGenerated]
	private uint MDDGLBLMPKP__BackingField;

	[CompilerGenerated]
	private uint GFCOBKJGGLL__BackingField;

	[CompilerGenerated]
	private FAKAOGGEFPN BECGDIKGELC__BackingField;

	[CompilerGenerated]
	private List<List<GBFPBLJIDCP>> PCDPMGAAGAE__BackingField;

	[CompilerGenerated]
	private List<List<EOICOPLMKAL>> CIANGCBDOAJ__BackingField;

	public long IJKEAFKNBND
	{
		[CompilerGenerated]
		get
		{
			return NDMIOGIJOAJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NDMIOGIJOAJ__BackingField = value;
		}
	}

	public uint IILPPJKCLIO
	{
		[CompilerGenerated]
		get
		{
			return MDDGLBLMPKP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MDDGLBLMPKP__BackingField = value;
		}
	}

	public uint PFINJNBFBFG
	{
		[CompilerGenerated]
		get
		{
			return GFCOBKJGGLL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GFCOBKJGGLL__BackingField = value;
		}
	}

	public FAKAOGGEFPN ELNACDAMPEL
	{
		[CompilerGenerated]
		get
		{
			return BECGDIKGELC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BECGDIKGELC__BackingField = value;
		}
	}

	public List<List<GBFPBLJIDCP>> NNLNCDFHMCM
	{
		[CompilerGenerated]
		get
		{
			return PCDPMGAAGAE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PCDPMGAAGAE__BackingField = value;
		}
	}

	public List<List<EOICOPLMKAL>> HMMFINICALG
	{
		[CompilerGenerated]
		get
		{
			return CIANGCBDOAJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CIANGCBDOAJ__BackingField = value;
		}
	}

	public BDNAHCANFJC(uint OAENJCJJELG, GGKGDBCGNHI JJFCCPGGFEN)
	{
		PFINJNBFBFG = OAENJCJJELG;
		IILPPJKCLIO = (uint)JJFCCPGGFEN.IILPPJKCLIO;
		IJKEAFKNBND = JJFCCPGGFEN.BNPFPFMGHMC.BNPFPFMGHMC.IJKEAFKNBND;
		ELNACDAMPEL = AccountNetCmdHandler.MBOFIKPHPBM(JJFCCPGGFEN.BNPFPFMGHMC.BNPFPFMGHMC.DLKHDPHKFON);
		NNLNCDFHMCM = ((IEnumerable<ECPAPIINCNE>)JJFCCPGGFEN.BNPFPFMGHMC.BNPFPFMGHMC.NNLNCDFHMCM).Select((Func<ECPAPIINCNE, List<GBFPBLJIDCP>>)((ECPAPIINCNE g) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: ldloc 0 (out-of-bounds)*/;
			/*Error near IL_0003: stloc 1 (out-of-bounds)*/;
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 6;
			/*Error near IL_0008: Read out of bounds.*/;
		})).ToList();
		JIMPPIBOEHI(JJFCCPGGFEN.BNPFPFMGHMC.GPONLGMEOKP);
	}

	public BDNAHCANFJC(int LLHOLOLDGHL, uint OAENJCJJELG, FHEAFHAGOOG.JCMEKKKJKDB.EKAHGKINKEA JJFCCPGGFEN)
	{
		PFINJNBFBFG = OAENJCJJELG;
		IILPPJKCLIO = (uint)LLHOLOLDGHL;
		IJKEAFKNBND = JJFCCPGGFEN.IJKEAFKNBND;
		ELNACDAMPEL = AccountNetCmdHandler.MBOFIKPHPBM(JJFCCPGGFEN.DLKHDPHKFON);
		NNLNCDFHMCM = ((IEnumerable<ECPAPIINCNE>)JJFCCPGGFEN.NNLNCDFHMCM).Select((Func<ECPAPIINCNE, List<GBFPBLJIDCP>>)((ECPAPIINCNE g) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: ldloc 0 (out-of-bounds)*/;
			/*Error near IL_0003: stloc 1 (out-of-bounds)*/;
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 6;
			/*Error near IL_0008: Read out of bounds.*/;
		})).ToList();
	}

	public void JIMPPIBOEHI(ByteString DMLAAAJAFLL)
	{
		BIJICLLNJBK CS_0024_003C_003E8__locals3 = new BIJICLLNJBK();
		CS_0024_003C_003E8__locals3.dict = ((IEnumerable<KeyValuePair<uint, CEAEFDODDFO>>)AccountNetCmdHandler.GIPNMGBCHHP<CHFAHGALBGD>(DMLAAAJAFLL.ToByteArray()).NNLNCDFHMCM).ToDictionary((Func<KeyValuePair<uint, CEAEFDODDFO>, uint>)((KeyValuePair<uint, CEAEFDODDFO> key) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Invalid branch target*/;
		}), (Func<KeyValuePair<uint, CEAEFDODDFO>, EOICOPLMKAL>)((KeyValuePair<uint, CEAEFDODDFO> pair) =>
		{
			EOICOPLMKAL eOICOPLMKAL = new EOICOPLMKAL();
			eOICOPLMKAL.PKBKGFGNFBL(pair.Value);
			return eOICOPLMKAL;
		}));
		HMMFINICALG = NNLNCDFHMCM.Select((List<GBFPBLJIDCP> s) => s.Select((GBFPBLJIDCP g) => (!CS_0024_003C_003E8__locals3.dict.ContainsKey(g.BJHIGAPDGBP)) ? null : CS_0024_003C_003E8__locals3.dict.get_Item(g.BJHIGAPDGBP)).Where((EOICOPLMKAL d) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}).ToList()).ToList();
	}
}
