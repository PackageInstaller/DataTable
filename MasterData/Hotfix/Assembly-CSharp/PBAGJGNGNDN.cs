using System.Runtime.CompilerServices;
using UnityEngine;

public class PBAGJGNGNDN
{
	[CompilerGenerated]
	private sealed class DDEKIOIKDNO
	{
		public bool isHide;

		public string characterLabel;

		public string erroMsg;

		internal bool CPPFHBIHLFA(string tagName, string arg)
		{
			bool flag = false;
			if (!(tagName == "Off"))
			{
				if (tagName == "Character")
				{
					characterLabel = arg;
				}
				else
				{
					erroMsg = "Unknown Tag <" + tagName + ">";
					flag = true;
				}
			}
			else
			{
				isHide = true;
			}
			return !flag;
		}

		public DDEKIOIKDNO()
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
	private string JHHEMJFIEMP__BackingField;

	[CompilerGenerated]
	private string NAPBFBAKJEF__BackingField;

	[CompilerGenerated]
	private string NNLBHBGDDOJ__BackingField;

	[CompilerGenerated]
	private bool EJJABHEFHIK__BackingField;

	[CompilerGenerated]
	private MEEIPLDNLGD MHAJENIDMJF__BackingField;

	public string MJLOJFKOEED
	{
		[CompilerGenerated]
		get
		{
			return JHHEMJFIEMP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JHHEMJFIEMP__BackingField = value;
		}
	}

	public string IDBHMFEEAAF
	{
		[CompilerGenerated]
		get
		{
			return NAPBFBAKJEF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NAPBFBAKJEF__BackingField = value;
		}
	}

	public string LOPIOJPHBAN
	{
		[CompilerGenerated]
		get
		{
			return NNLBHBGDDOJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NNLBHBGDDOJ__BackingField = value;
		}
	}

	public bool PGFBCNEONGP
	{
		[CompilerGenerated]
		get
		{
			return EJJABHEFHIK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EJJABHEFHIK__BackingField = value;
		}
	}

	public MEEIPLDNLGD JIBIECDPJEN
	{
		[CompilerGenerated]
		get
		{
			return MHAJENIDMJF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MHAJENIDMJF__BackingField = value;
		}
	}

	public string ONKLCOABJKH => EFEBOJCHMBE.NGNMENMCAKI(IDBHMFEEAAF);

	public static string JDOKICDIFJA(ACBGLJFICDH IPGDKGJKDNO)
	{
		return LFELJMBGHAL.OODFFJALLOD(IPGDKGJKDNO.FOCEDAMJHHB(MINCEENPJJJ.Arg2, ""), (string tagName, string arg) =>
		{
			//IL_000e: Invalid comparison between Unknown and I4
			//IL_0017: Invalid comparison between Unknown and I4
			if ((int)/*Error: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ > /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000d: Stack underflow*/ > /*Error near IL_000d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0013: Stack underflow*/ < 7)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0015: Stack underflow*/ <= /*Error near IL_0015: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0019: Stack underflow*/ <= 45)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_001e: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0020: Stack underflow*/ <= /*Error near IL_0020: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0020: Unknown opcode: 0xCE*/;
		});
	}

	private PBAGJGNGNDN(string NKBLLIDEIHL, string CBJFCPEKEPN, string DMIMCAFFDKF, bool BLHNJHGKCPH, MEEIPLDNLGD GMJCMGJNLKM)
	{
		MJLOJFKOEED = NKBLLIDEIHL;
		IDBHMFEEAAF = CBJFCPEKEPN;
		LOPIOJPHBAN = DMIMCAFFDKF;
		PGFBCNEONGP = BLHNJHGKCPH;
		JIBIECDPJEN = GMJCMGJNLKM;
	}

	public static PBAGJGNGNDN CPHAJOBJLKL(ACBGLJFICDH IPGDKGJKDNO, GLLFEBCKJBA ELLEIHIFABD)
	{
		DDEKIOIKDNO CS_0024_003C_003E8__locals16 = new DDEKIOIKDNO();
		if (IPGDKGJKDNO.LNKLGJANIII(MINCEENPJJJ.Arg1))
		{
			return null;
		}
		string text = (CS_0024_003C_003E8__locals16.characterLabel = IPGDKGJKDNO.HILPMNCFCDD<string>(MINCEENPJJJ.Arg1));
		CS_0024_003C_003E8__locals16.isHide = false;
		CS_0024_003C_003E8__locals16.erroMsg = "";
		string text2 = LFELJMBGHAL.OODFFJALLOD(IPGDKGJKDNO.FOCEDAMJHHB(MINCEENPJJJ.Arg2, ""), (string tagName, string arg) =>
		{
			bool flag = false;
			if (!(tagName == "Off"))
			{
				if (tagName == "Character")
				{
					CS_0024_003C_003E8__locals16.characterLabel = arg;
				}
				else
				{
					CS_0024_003C_003E8__locals16.erroMsg = "Unknown Tag <" + tagName + ">";
					flag = true;
				}
			}
			else
			{
				CS_0024_003C_003E8__locals16.isHide = true;
			}
			return !flag;
		});
		if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals16.erroMsg))
		{
			Debug.LogError(CS_0024_003C_003E8__locals16.erroMsg);
			return null;
		}
		if (!ELLEIHIFABD.NMAKPEEDNPN.IFJABGMAMOB(CS_0024_003C_003E8__locals16.characterLabel))
		{
			return new PBAGJGNGNDN(CS_0024_003C_003E8__locals16.characterLabel, text, text2, CS_0024_003C_003E8__locals16.isHide, null);
		}
		FJNOHKJCHKK fJNOHKJCHKK = ELLEIHIFABD.NMAKPEEDNPN.JBMPKKPDEFD(CS_0024_003C_003E8__locals16.characterLabel, text2);
		if (fJNOHKJCHKK == null)
		{
			Debug.LogError(IPGDKGJKDNO.FADEOMNNLEI(CS_0024_003C_003E8__locals16.characterLabel + ", " + text2 + " is not contained in Character Sheet"));
			return null;
		}
		if (!string.IsNullOrEmpty(fJNOHKJCHKK.IDBHMFEEAAF) && text == CS_0024_003C_003E8__locals16.characterLabel)
		{
			text = fJNOHKJCHKK.IDBHMFEEAAF;
		}
		return new PBAGJGNGNDN(CS_0024_003C_003E8__locals16.characterLabel, text, text2, CS_0024_003C_003E8__locals16.isHide, fJNOHKJCHKK.JIBIECDPJEN);
	}
}
