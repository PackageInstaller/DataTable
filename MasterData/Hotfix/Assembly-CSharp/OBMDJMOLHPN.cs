using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class OBMDJMOLHPN : JMAENCEEPJE
{
	[CompilerGenerated]
	private bool OOOBEDPOFOP__BackingField;

	private static readonly List<string> OINNAPNKOAL = new List<string>
	{
		"align", "/align", "alpha", "color", "/color", "b", "/b", "i", "/i", "cspace",
		"/cspace", "font", "/font", "indent", "/indent", "line-height", "/line-height", "line-indent", "/line-indent", "link",
		"/link", "lowercase", "/lowercase", "uppercase", "/uppercase", "smallcaps", "/smallcaps", "margin", "/margin", "margin-left",
		"/margin-left", "margin-right", "/margin-right", "mark", "/mark", "mspace", "/mspace", "nobr", "/nobr", "page",
		"/page", "pos", "size", "/size", "space", "s", "/s", "u", "/u", "style",
		"/style", "sub", "/sub", "sup", "/sup", "voffset", "/voffset", "width", "/width", "gradient",
		"/gradient"
	};

	private bool JHBMHEFIJOK
	{
		[CompilerGenerated]
		get
		{
			return OOOBEDPOFOP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OOOBEDPOFOP__BackingField = value;
		}
	}

	protected override bool HPDBFGFHLIE(string LOFOELMBDBM, string CHLOOJCBMLD)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			return false;
		}
		if (JHBMHEFIJOK)
		{
			if (LOFOELMBDBM == "/noparse")
			{
				JHBMHEFIJOK = false;
				return true;
			}
			return false;
		}
		if (OINNAPNKOAL.Contains(LOFOELMBDBM))
		{
			return true;
		}
		if (LOFOELMBDBM.get_Chars(0) == '#')
		{
			return true;
		}
		switch (LOFOELMBDBM)
		{
		case "noparse":
			JHBMHEFIJOK = true;
			return true;
		case "sprite":
		case "sprite name":
		case "sprite index":
			FMIOAPNFEJG(CHLOOJCBMLD);
			return true;
		case "dash":
			AJDPLFLFCOB(CHLOOJCBMLD);
			AJDPLFLFCOB(CHLOOJCBMLD);
			return true;
		default:
			return base.HPDBFGFHLIE(LOFOELMBDBM, CHLOOJCBMLD);
		}
	}

	private unsafe string NKKDIILPADG(string DEMILDDLMBN)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and F8
		//IL_003e->IL0072: Incompatible stack heights: 0 vs 4
		//IL_003f->IL003f: Incompatible stack heights: 1 vs 0
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Not a type handle*/;
		}
		if (/*Error near IL_0021: Stack underflow*/ >= /*Error near IL_0021: Stack underflow*/)
		{
			if (/*Error near IL_0023: Stack underflow*/ < /*Error near IL_0023: Stack underflow*/)
			{
				/*Error near IL_0023: ldloca 139 (out-of-bounds)*/;
				/*Error near IL_0054: ldloca 121 (out-of-bounds)*/;
				/*Error near IL_0056: Unknown opcode: 0xCD*/;
			}
			/*Error near IL_0055: Not a type handle*/;
		}
		if (/*Error near IL_002f: Stack underflow*/ == /*Error near IL_0028: ldarg 74 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0034: Stack underflow*/ > checked(/*Error near IL_0032: Stack underflow*/ + /*Error near IL_002f: ldarg 6 (out-of-bounds)*/))
		{
			if (!((double)/*Error near IL_0037: Stack underflow*/ >= *(double*)(nint)/*Error near IL_0035: Stack underflow*/))
			{
				if ((int)/*Error near IL_003c: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_003e: Stack underflow*/ < /*Error near IL_003e: Stack underflow*/)
				{
					_ = 1;
					goto IL_003f;
				}
			}
			else
			{
				/*Error near IL_006c: ldloc 27 (out-of-bounds)*/;
				checked
				{
					_ = (nint)/*Error near IL_006e: ldarg 3 (out-of-bounds)*/;
					/*Error near IL_0070: ldarg 2 (out-of-bounds)*/;
					/*Error near IL_0071: ldloc 3 (out-of-bounds)*/;
				}
			}
			/*Error near IL_0072: Unknown opcode: 0xCC*/;
		}
		goto IL_003f;
		IL_003f:
		/*Error near IL_003f: Invalid field token*/;
	}

	public OBMDJMOLHPN(string EFAOABPGIJN, bool AKFAKGGKIBB = false)
		: base(EFAOABPGIJN, AKFAKGGKIBB)
	{
	}

	protected override BCOPAOMCBGN BKPGDANIPON(string NHNGOMHFGID, string LOFOELMBDBM, string CHLOOJCBMLD)
	{
		switch (LOFOELMBDBM)
		{
		case "color":
		{
			string text = NKKDIILPADG(CHLOOJCBMLD);
			return new BCOPAOMCBGN("<color=" + text + ">", LOFOELMBDBM, text);
		}
		case "group":
			return new BCOPAOMCBGN("<nobr>", "nobr", CHLOOJCBMLD);
		case "/group":
			return new BCOPAOMCBGN("</nobr>", "nobr", CHLOOJCBMLD);
		case "strike":
			return new BCOPAOMCBGN("<s>", "s", CHLOOJCBMLD);
		case "/strike":
			return new BCOPAOMCBGN("</s>", "/s", CHLOOJCBMLD);
		case "emoji":
			return new BCOPAOMCBGN("<sprite name=\"" + CHLOOJCBMLD + "\">", "sprite", CHLOOJCBMLD);
		case "dash":
		{
			int num = int.Parse(CHLOOJCBMLD);
			return new BCOPAOMCBGN("<nobr><space=0.25em><s> <space=" + (num - 1) + "em> </s><space=-0.25em></nobr>", LOFOELMBDBM, CHLOOJCBMLD);
		}
		case "ruby":
		case "/ruby":
		case "em":
		case "/em":
		case "tips":
		case "/tips":
		case "sound":
		case "/sound":
		case "speed":
		case "/speed":
		case "interval":
		case "param":
		case "format":
			return new BCOPAOMCBGN(NHNGOMHFGID, LOFOELMBDBM, CHLOOJCBMLD, DHLACEOINNO: true);
		default:
			return new BCOPAOMCBGN(NHNGOMHFGID, LOFOELMBDBM, CHLOOJCBMLD);
		}
	}
}
