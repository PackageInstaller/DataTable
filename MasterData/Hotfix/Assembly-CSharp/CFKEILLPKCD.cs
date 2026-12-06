using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utage;

public class CFKEILLPKCD
{
	public enum MGNPGFGEPIL
	{
		Lpa,
		Rpa,
		Comma,
		Unary,
		Binary,
		Substitution,
		Number,
		Value,
		Function
	}

	private const string IGHKMMAJLBI = "(";

	private const string OBMOEFMKDGD = ")";

	private const string ODOHMGFGDGP = ",";

	private const string MBGIFAKAADO = "!";

	private const string GECMJGOANIF = "*";

	private const string NCINLJDPDMM = "/";

	private const string ODCFGINCCNG = "%";

	public const string EKNCGEOGIGE = "+";

	public const string ONAFLJKJGBJ = "-";

	private const string PDMGGDGCBCF = ">=";

	private const string AKDKOMEOCJH = "<=";

	private const string NOJDNHJBCJC = ">";

	private const string IHLPLPPEDBB = "<";

	private const string GBOPCIBJHKP = "==";

	private const string BKHIPBDCBGO = "!=";

	private const string PNLHGNNKLEH = "&&";

	private const string BJBJNGEPBIG = "||";

	private const string OIIGAGKPKLB = "=";

	private const string AEBCNCICOEP = "+=";

	private const string GADODJHDALN = "-=";

	private const string LBJKCFNCEFB = "*=";

	private const string BODMNBBFHEO = "/=";

	private const string DDEFAGCCJKM = "%=";

	public static readonly CFKEILLPKCD KMMPOPHJOAJ = new CFKEILLPKCD("(", BLOEAALMCJH: false, MGNPGFGEPIL.Lpa, 0);

	public static readonly CFKEILLPKCD NDCKPOHPJCL = new CFKEILLPKCD(")", BLOEAALMCJH: false, MGNPGFGEPIL.Rpa, 0);

	public static readonly CFKEILLPKCD BGIGABINJAC = new CFKEILLPKCD(",", BLOEAALMCJH: false, MGNPGFGEPIL.Comma, 0);

	public static readonly CFKEILLPKCD KLOPIGPNABM = new CFKEILLPKCD("+", BLOEAALMCJH: false, MGNPGFGEPIL.Unary, 1);

	public static readonly CFKEILLPKCD DPPJHCFNPAI = new CFKEILLPKCD("-", BLOEAALMCJH: false, MGNPGFGEPIL.Unary, 1);

	private static readonly CFKEILLPKCD[] KBHAAHJFPNE = new CFKEILLPKCD[23]
	{
		KMMPOPHJOAJ,
		NDCKPOHPJCL,
		BGIGABINJAC,
		new CFKEILLPKCD(">=", BLOEAALMCJH: false, MGNPGFGEPIL.Binary, 4),
		new CFKEILLPKCD("<=", BLOEAALMCJH: false, MGNPGFGEPIL.Binary, 4),
		new CFKEILLPKCD(">", BLOEAALMCJH: false, MGNPGFGEPIL.Binary, 4),
		new CFKEILLPKCD("<", BLOEAALMCJH: false, MGNPGFGEPIL.Binary, 4),
		new CFKEILLPKCD("==", BLOEAALMCJH: false, MGNPGFGEPIL.Binary, 5),
		new CFKEILLPKCD("!=", BLOEAALMCJH: false, MGNPGFGEPIL.Binary, 5),
		new CFKEILLPKCD("&&", BLOEAALMCJH: false, MGNPGFGEPIL.Binary, 6),
		new CFKEILLPKCD("||", BLOEAALMCJH: false, MGNPGFGEPIL.Binary, 7),
		new CFKEILLPKCD("=", BLOEAALMCJH: false, MGNPGFGEPIL.Substitution, 8),
		new CFKEILLPKCD("+=", BLOEAALMCJH: false, MGNPGFGEPIL.Substitution, 8),
		new CFKEILLPKCD("-=", BLOEAALMCJH: false, MGNPGFGEPIL.Substitution, 8),
		new CFKEILLPKCD("*=", BLOEAALMCJH: false, MGNPGFGEPIL.Substitution, 8),
		new CFKEILLPKCD("/=", BLOEAALMCJH: false, MGNPGFGEPIL.Substitution, 8),
		new CFKEILLPKCD("%=", BLOEAALMCJH: false, MGNPGFGEPIL.Substitution, 8),
		new CFKEILLPKCD("!", BLOEAALMCJH: false, MGNPGFGEPIL.Unary, 1),
		new CFKEILLPKCD("*", BLOEAALMCJH: false, MGNPGFGEPIL.Binary, 2),
		new CFKEILLPKCD("/", BLOEAALMCJH: false, MGNPGFGEPIL.Binary, 2),
		new CFKEILLPKCD("%", BLOEAALMCJH: false, MGNPGFGEPIL.Binary, 2),
		new CFKEILLPKCD("+", BLOEAALMCJH: false, MGNPGFGEPIL.Binary, 3),
		new CFKEILLPKCD("-", BLOEAALMCJH: false, MGNPGFGEPIL.Binary, 3)
	};

	private string LOFOELMBDBM;

	private bool BLOEAALMCJH;

	private MGNPGFGEPIL PAPJDGEPNMB;

	private int OFEAMDIDEMG;

	private object DCKLJADOBMN;

	private int NBAMPOABKNA;

	private const string JEMODPNIAKE = "Random";

	private const string ONIILJMNKHO = "RandomF";

	private const string AMNNKGPMACO = "Ceil";

	private const string OJMFLIDDPAI = "CeilToInt";

	private const string FJOJCFKKMHM = "Floor";

	private const string OOCGNNNFBKF = "FloorToInt";

	public string MOLMKCBPIAH => LOFOELMBDBM;

	public MGNPGFGEPIL NLCEOGLCJCH => PAPJDGEPNMB;

	public int GMMDDKGEFAI => OFEAMDIDEMG;

	public object GCHCBHBKPML
	{
		get
		{
			return DCKLJADOBMN;
		}
		set
		{
			DCKLJADOBMN = value;
		}
	}

	public int EJMMDGKMAIM => NBAMPOABKNA;

	public bool MECLEDEDMPC
	{
		get
		{
			MGNPGFGEPIL mGNPGFGEPIL = NLCEOGLCJCH;
			if ((uint)(mGNPGFGEPIL - 6) <= 1u)
			{
				return true;
			}
			return false;
		}
	}

	private static object KJHDOJMPIKN(float EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, float KIGFCKJIJIA)
	{
		return FLJLLILPOHI.LOFOELMBDBM switch
		{
			"+=" => (object)(EGFNLOJKJML + KIGFCKJIJIA), 
			"-=" => EGFNLOJKJML - KIGFCKJIJIA, 
			"*=" => EGFNLOJKJML * KIGFCKJIJIA, 
			"/=" => EGFNLOJKJML / KIGFCKJIJIA, 
			"%=" => EGFNLOJKJML % KIGFCKJIJIA, 
			_ => throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM)), 
		};
	}

	private void CPHAJOBJLKL(string LOFOELMBDBM, bool BLOEAALMCJH, MGNPGFGEPIL PAPJDGEPNMB, int OFEAMDIDEMG, object DCKLJADOBMN)
	{
		this.LOFOELMBDBM = LOFOELMBDBM;
		this.BLOEAALMCJH = BLOEAALMCJH;
		this.PAPJDGEPNMB = PAPJDGEPNMB;
		this.OFEAMDIDEMG = OFEAMDIDEMG;
		this.DCKLJADOBMN = DCKLJADOBMN;
	}

	public static CFKEILLPKCD LCHLNFECOMK(CFKEILLPKCD IMBDBDFDNLH, CFKEILLPKCD FLJLLILPOHI)
	{
		return new CFKEILLPKCD("", BLOEAALMCJH: false, MGNPGFGEPIL.Number, 0, EIPFGNILKEL(IMBDBDFDNLH.DCKLJADOBMN, FLJLLILPOHI));
	}

	private static object BEDMDNMCELK(float EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, string KIGFCKJIJIA)
	{
		string lOFOELMBDBM = FLJLLILPOHI.LOFOELMBDBM;
		if (lOFOELMBDBM == "+")
		{
			return EGFNLOJKJML + KIGFCKJIJIA;
		}
		throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
	}

	private static object IIAFELBCJME(bool EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, bool KIGFCKJIJIA)
	{
		string lOFOELMBDBM = FLJLLILPOHI.LOFOELMBDBM;
		if (!(lOFOELMBDBM == "=="))
		{
			if (lOFOELMBDBM == "!=")
			{
				return EGFNLOJKJML != KIGFCKJIJIA;
			}
			throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
		}
		return EGFNLOJKJML == KIGFCKJIJIA;
	}

	private static object EIPFGNILKEL(object IMBDBDFDNLH, CFKEILLPKCD FLJLLILPOHI)
	{
		switch (FLJLLILPOHI.LOFOELMBDBM)
		{
		case "!":
			if (IMBDBDFDNLH is bool)
			{
				return !(bool)IMBDBDFDNLH;
			}
			throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
		case "+":
			if (IMBDBDFDNLH is float)
			{
				return IMBDBDFDNLH;
			}
			if (IMBDBDFDNLH is int)
			{
				return IMBDBDFDNLH;
			}
			throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
		case "-":
			if (IMBDBDFDNLH is float)
			{
				return 0f - (float)IMBDBDFDNLH;
			}
			if (IMBDBDFDNLH is int)
			{
				return -(int)IMBDBDFDNLH;
			}
			throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
		default:
			throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
		}
	}

	private static object BEDMDNMCELK(string EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, float KIGFCKJIJIA)
	{
		string lOFOELMBDBM = FLJLLILPOHI.LOFOELMBDBM;
		if (lOFOELMBDBM == "+")
		{
			return EGFNLOJKJML + KIGFCKJIJIA;
		}
		throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
	}

	private static bool LHJPPMEDOAC(string LOFOELMBDBM, out CFKEILLPKCD FLJLLILPOHI)
	{
		switch (LOFOELMBDBM)
		{
		case "Random":
		case "RandomF":
			FLJLLILPOHI = new CFKEILLPKCD(LOFOELMBDBM, BLOEAALMCJH: false, MGNPGFGEPIL.Function, 0);
			FLJLLILPOHI.NBAMPOABKNA = 2;
			return true;
		case "Ceil":
		case "CeilToInt":
		case "Floor":
		case "FloorToInt":
			FLJLLILPOHI = new CFKEILLPKCD(LOFOELMBDBM, BLOEAALMCJH: false, MGNPGFGEPIL.Function, 0);
			FLJLLILPOHI.NBAMPOABKNA = 1;
			return true;
		default:
			FLJLLILPOHI = null;
			return false;
		}
	}

	private static object KJHDOJMPIKN(string EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, float KIGFCKJIJIA)
	{
		string lOFOELMBDBM = FLJLLILPOHI.LOFOELMBDBM;
		if (lOFOELMBDBM == "+=")
		{
			return EGFNLOJKJML + KIGFCKJIJIA;
		}
		throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
	}

	private static object PMLNFAMANFO(object EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, object KIGFCKJIJIA)
	{
		switch (FLJLLILPOHI.LOFOELMBDBM)
		{
		case "*":
		case "/":
		case "%":
		case "+":
		case "-":
		case ">":
		case "<":
		case ">=":
		case "<=":
			return FOHMKCBPAHG(EGFNLOJKJML, FLJLLILPOHI, KIGFCKJIJIA);
		case "==":
		case "!=":
			return PKFLPLIIBAA(EGFNLOJKJML, FLJLLILPOHI, KIGFCKJIJIA);
		case "&&":
		case "||":
			return OCEBMFPBHGF(EGFNLOJKJML, FLJLLILPOHI, KIGFCKJIJIA);
		default:
			throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
		}
	}

	private static object BEDMDNMCELK(string EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, int KIGFCKJIJIA)
	{
		string lOFOELMBDBM = FLJLLILPOHI.LOFOELMBDBM;
		if (lOFOELMBDBM == "+")
		{
			return EGFNLOJKJML + KIGFCKJIJIA;
		}
		throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
	}

	public static CFKEILLPKCD HNEOOLCJJJG(CFKEILLPKCD EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, CFKEILLPKCD KIGFCKJIJIA, Func<string, object, bool> FCHACJCCCJP)
	{
		EGFNLOJKJML.DCKLJADOBMN = FEIKAGGADNH(EGFNLOJKJML.DCKLJADOBMN, FLJLLILPOHI, KIGFCKJIJIA.DCKLJADOBMN);
		if (EGFNLOJKJML.PAPJDGEPNMB == MGNPGFGEPIL.Value && !FCHACJCCCJP(EGFNLOJKJML.LOFOELMBDBM, EGFNLOJKJML.DCKLJADOBMN))
		{
			throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperateSubstition, FLJLLILPOHI.LOFOELMBDBM, EGFNLOJKJML.DCKLJADOBMN));
		}
		return EGFNLOJKJML;
	}

	private static object FOHMKCBPAHG(object EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, object KIGFCKJIJIA)
	{
		if (EGFNLOJKJML is int)
		{
			if (KIGFCKJIJIA is int)
			{
				return BEDMDNMCELK((int)EGFNLOJKJML, FLJLLILPOHI, (int)KIGFCKJIJIA);
			}
			if (KIGFCKJIJIA is float)
			{
				return BEDMDNMCELK((int)EGFNLOJKJML, FLJLLILPOHI, (float)KIGFCKJIJIA);
			}
			if (KIGFCKJIJIA is string)
			{
				return BEDMDNMCELK((int)EGFNLOJKJML, FLJLLILPOHI, (string)KIGFCKJIJIA);
			}
		}
		else if (EGFNLOJKJML is float)
		{
			if (KIGFCKJIJIA is int)
			{
				return BEDMDNMCELK((float)EGFNLOJKJML, FLJLLILPOHI, (int)KIGFCKJIJIA);
			}
			if (KIGFCKJIJIA is float)
			{
				return BEDMDNMCELK((float)EGFNLOJKJML, FLJLLILPOHI, (float)KIGFCKJIJIA);
			}
			if (KIGFCKJIJIA is string)
			{
				return BEDMDNMCELK((float)EGFNLOJKJML, FLJLLILPOHI, (string)KIGFCKJIJIA);
			}
		}
		else if (EGFNLOJKJML is string)
		{
			if (KIGFCKJIJIA is int)
			{
				return BEDMDNMCELK((string)EGFNLOJKJML, FLJLLILPOHI, (int)KIGFCKJIJIA);
			}
			if (KIGFCKJIJIA is float)
			{
				return BEDMDNMCELK((string)EGFNLOJKJML, FLJLLILPOHI, (float)KIGFCKJIJIA);
			}
			if (KIGFCKJIJIA is string)
			{
				return BEDMDNMCELK((string)EGFNLOJKJML, FLJLLILPOHI, (string)KIGFCKJIJIA);
			}
		}
		throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
	}

	public CFKEILLPKCD(string LOFOELMBDBM, bool BLOEAALMCJH, MGNPGFGEPIL PAPJDGEPNMB, int OFEAMDIDEMG, object DCKLJADOBMN)
	{
		CPHAJOBJLKL(LOFOELMBDBM, BLOEAALMCJH, PAPJDGEPNMB, OFEAMDIDEMG, DCKLJADOBMN);
	}

	private static object PKFLPLIIBAA(object EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, object KIGFCKJIJIA)
	{
		if (EGFNLOJKJML is int)
		{
			if (KIGFCKJIJIA is int)
			{
				return IIAFELBCJME((int)EGFNLOJKJML, FLJLLILPOHI, (int)KIGFCKJIJIA);
			}
			if (KIGFCKJIJIA is float)
			{
				return IIAFELBCJME((int)EGFNLOJKJML, FLJLLILPOHI, (float)KIGFCKJIJIA);
			}
		}
		else if (EGFNLOJKJML is float)
		{
			if (KIGFCKJIJIA is int)
			{
				return IIAFELBCJME((float)EGFNLOJKJML, FLJLLILPOHI, (int)KIGFCKJIJIA);
			}
			if (KIGFCKJIJIA is float)
			{
				return IIAFELBCJME((float)EGFNLOJKJML, FLJLLILPOHI, (float)KIGFCKJIJIA);
			}
		}
		else if (EGFNLOJKJML is bool)
		{
			if (KIGFCKJIJIA is bool)
			{
				return IIAFELBCJME((bool)EGFNLOJKJML, FLJLLILPOHI, (bool)KIGFCKJIJIA);
			}
		}
		else if (EGFNLOJKJML is string && KIGFCKJIJIA is string)
		{
			return IIAFELBCJME((string)EGFNLOJKJML, FLJLLILPOHI, (string)KIGFCKJIJIA);
		}
		throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
	}

	private static object BEDMDNMCELK(int EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, int KIGFCKJIJIA)
	{
		return FLJLLILPOHI.LOFOELMBDBM switch
		{
			"*" => (object)(EGFNLOJKJML * KIGFCKJIJIA), 
			"/" => EGFNLOJKJML / KIGFCKJIJIA, 
			"%" => EGFNLOJKJML % KIGFCKJIJIA, 
			"+" => EGFNLOJKJML + KIGFCKJIJIA, 
			"-" => EGFNLOJKJML - KIGFCKJIJIA, 
			">" => EGFNLOJKJML > KIGFCKJIJIA, 
			"<" => EGFNLOJKJML < KIGFCKJIJIA, 
			">=" => EGFNLOJKJML >= KIGFCKJIJIA, 
			"<=" => EGFNLOJKJML <= KIGFCKJIJIA, 
			_ => throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM)), 
		};
	}

	public static bool EDPFIAAENOE(char EPCMFJADIGC)
	{
		//IL_0004: Invalid comparison between I4 and Unknown
		//IL_0007: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			if ((int)checked((sbyte)/*Error near IL_0003: Stack underflow*/) <= (int)/*Error near IL_0003: ldarg 1 (out-of-bounds)*/)
			{
				if ((int)/*Error near IL_0009: Stack underflow*/ <= 2)
				{
					/*Error near IL_0009: Metadata token must be either a methoddef, memberref or methodspec*/;
				}
				if (/*Error near IL_0045: Stack underflow*/ <= /*Error near IL_0045: Stack underflow*/)
				{
					if (/*Error near IL_0047: Stack underflow*/ > /*Error near IL_0047: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0049: Stack underflow*/ > /*Error near IL_0049: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0049: Invalid branch target*/;
				}
				if (/*Error near IL_0069: Stack underflow*/ < /*Error near IL_0069: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_006e: Stack underflow*/ == /*Error near IL_006e: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_006e: Read out of bounds.*/;
			}
			/*Error near IL_0040: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
		/*Error near IL_0013: Not a type handle*/;
	}

	private static object BEDMDNMCELK(string EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, bool KIGFCKJIJIA)
	{
		string lOFOELMBDBM = FLJLLILPOHI.LOFOELMBDBM;
		if (lOFOELMBDBM == "+")
		{
			return EGFNLOJKJML + KIGFCKJIJIA;
		}
		throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
	}

	private static object BEDMDNMCELK(string EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, string KIGFCKJIJIA)
	{
		string lOFOELMBDBM = FLJLLILPOHI.LOFOELMBDBM;
		if (lOFOELMBDBM == "+")
		{
			return EGFNLOJKJML + KIGFCKJIJIA;
		}
		throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
	}

	private static object KJHDOJMPIKN(int EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, float KIGFCKJIJIA)
	{
		return FLJLLILPOHI.LOFOELMBDBM switch
		{
			"+=" => (object)((float)EGFNLOJKJML + KIGFCKJIJIA), 
			"-=" => (float)EGFNLOJKJML - KIGFCKJIJIA, 
			"*=" => (float)EGFNLOJKJML * KIGFCKJIJIA, 
			"/=" => (float)EGFNLOJKJML / KIGFCKJIJIA, 
			"%=" => (float)EGFNLOJKJML % KIGFCKJIJIA, 
			_ => throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM)), 
		};
	}

	private unsafe static bool IFGLDOFPPJC(string EFBNCCHMFCE, out string JFGBHGJLBMI)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_0046: Invalid comparison between Unknown and I
		//IL_0041: Invalid comparison between Ref and F8
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I8
		//IL_0033: Invalid comparison between Unknown and I4
		//IL_001e->IL0044: Incompatible stack heights: 0 vs 1
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if ((int)/*Error near IL_0005: Stack underflow*/ >= 5)
			{
				if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
				{
					/*Error near IL_0042: Invalid branch target*/;
				}
				if (/*Error near IL_0011: Stack underflow*/ <= /*Error near IL_0011: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0013: Stack underflow*/ < /*Error near IL_0013: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0016: Stack underflow*/ >= /*Error near IL_0016: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001b: Stack underflow*/ >= /*Error near IL_001b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_001e: Stack underflow*/ <= 3)
				{
					goto IL_0044;
				}
				if ((long)/*Error near IL_002c: Stack underflow*/ >= (int)(byte)(/*Error near IL_001f: Stack underflow*/ & /*Error near IL_001f: Stack underflow*/) / 3545196045181465399L)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_002e: Stack underflow*/ < /*Error near IL_002e: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0035: Stack underflow*/ >= 785799520)
				{
					/*Error: Invalid branch target*/;
				}
			}
			if ((int)/*Error near IL_0037: Stack underflow*/ != 0)
			{
				if (Unsafe.AreSame(ref Unsafe.As<string, byte>(ref JFGBHGJLBMI), ref *(byte*)3.371224284466919E-57))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0048: Stack underflow*/ > /*Error near IL_0048: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_004d: Stack underflow*/ > /*Error near IL_004d: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
			}
			goto IL_004d;
		}
		uint num = (uint)/*Error near IL_0044: Stack underflow*/;
		goto IL_0044;
		IL_004d:
		_ = 8;
		/*Error: End of method reached without returning.*/;
		IL_0044:
		if ((nint)/*Error near IL_0048: Stack underflow*/ > (nint)((Array)(/*Error near IL_0045: Stack underflow*/ & num)).LongLength)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_004d: Stack underflow*/ > /*Error near IL_004d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		goto IL_004d;
	}

	private static object KJHDOJMPIKN(int EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, int KIGFCKJIJIA)
	{
		return FLJLLILPOHI.LOFOELMBDBM switch
		{
			"+=" => (object)(EGFNLOJKJML + KIGFCKJIJIA), 
			"-=" => EGFNLOJKJML - KIGFCKJIJIA, 
			"*=" => EGFNLOJKJML * KIGFCKJIJIA, 
			"/=" => EGFNLOJKJML / KIGFCKJIJIA, 
			"%=" => EGFNLOJKJML % KIGFCKJIJIA, 
			_ => throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM)), 
		};
	}

	private static object BEDMDNMCELK(int EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, string KIGFCKJIJIA)
	{
		string lOFOELMBDBM = FLJLLILPOHI.LOFOELMBDBM;
		if (lOFOELMBDBM == "+")
		{
			return EGFNLOJKJML + KIGFCKJIJIA;
		}
		throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
	}

	private static object KJHDOJMPIKN(int EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, string KIGFCKJIJIA)
	{
		string lOFOELMBDBM = FLJLLILPOHI.LOFOELMBDBM;
		if (lOFOELMBDBM == "+=")
		{
			return EGFNLOJKJML + KIGFCKJIJIA;
		}
		throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
	}

	private static object IIAFELBCJME(int EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, float KIGFCKJIJIA)
	{
		string lOFOELMBDBM = FLJLLILPOHI.LOFOELMBDBM;
		if (!(lOFOELMBDBM == "=="))
		{
			if (lOFOELMBDBM == "!=")
			{
				return (float)EGFNLOJKJML != KIGFCKJIJIA;
			}
			throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
		}
		return (float)EGFNLOJKJML == KIGFCKJIJIA;
	}

	private static object IIAFELBCJME(float EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, float KIGFCKJIJIA)
	{
		string lOFOELMBDBM = FLJLLILPOHI.LOFOELMBDBM;
		if (!(lOFOELMBDBM == "=="))
		{
			if (lOFOELMBDBM == "!=")
			{
				return EGFNLOJKJML != KIGFCKJIJIA;
			}
			throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
		}
		return EGFNLOJKJML == KIGFCKJIJIA;
	}

	private static object BEDMDNMCELK(float EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, int KIGFCKJIJIA)
	{
		return FLJLLILPOHI.LOFOELMBDBM switch
		{
			"*" => (object)(EGFNLOJKJML * (float)KIGFCKJIJIA), 
			"/" => EGFNLOJKJML / (float)KIGFCKJIJIA, 
			"%" => EGFNLOJKJML % (float)KIGFCKJIJIA, 
			"+" => EGFNLOJKJML + (float)KIGFCKJIJIA, 
			"-" => EGFNLOJKJML - (float)KIGFCKJIJIA, 
			">" => EGFNLOJKJML > (float)KIGFCKJIJIA, 
			"<" => EGFNLOJKJML < (float)KIGFCKJIJIA, 
			">=" => EGFNLOJKJML >= (float)KIGFCKJIJIA, 
			"<=" => EGFNLOJKJML <= (float)KIGFCKJIJIA, 
			_ => throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM)), 
		};
	}

	private static object KJHDOJMPIKN(float EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, int KIGFCKJIJIA)
	{
		return FLJLLILPOHI.LOFOELMBDBM switch
		{
			"+=" => (object)(EGFNLOJKJML + (float)KIGFCKJIJIA), 
			"-=" => EGFNLOJKJML - (float)KIGFCKJIJIA, 
			"*=" => EGFNLOJKJML * (float)KIGFCKJIJIA, 
			"/=" => EGFNLOJKJML / (float)KIGFCKJIJIA, 
			"%=" => EGFNLOJKJML % (float)KIGFCKJIJIA, 
			_ => throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM)), 
		};
	}

	private static object KJHDOJMPIKN(float EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, string KIGFCKJIJIA)
	{
		string lOFOELMBDBM = FLJLLILPOHI.LOFOELMBDBM;
		if (lOFOELMBDBM == "+=")
		{
			return EGFNLOJKJML + KIGFCKJIJIA;
		}
		throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
	}

	private static object OCEBMFPBHGF(object EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, object KIGFCKJIJIA)
	{
		if (EGFNLOJKJML is bool && KIGFCKJIJIA is bool)
		{
			return MFEFFLMLOKK((bool)EGFNLOJKJML, FLJLLILPOHI, (bool)KIGFCKJIJIA);
		}
		throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
	}

	public static CFKEILLPKCD GHJJAHMKKDM(CFKEILLPKCD FLJLLILPOHI, CFKEILLPKCD[] FJOHFBDLKDH)
	{
		switch (FLJLLILPOHI.LOFOELMBDBM)
		{
		case "Random":
		{
			int num2 = UnityEngine.Random.Range(ExpressionCast.ToInt(FJOHFBDLKDH[0].DCKLJADOBMN), ExpressionCast.ToInt(FJOHFBDLKDH[1].DCKLJADOBMN) + 1);
			return new CFKEILLPKCD("", BLOEAALMCJH: false, MGNPGFGEPIL.Number, 0, num2);
		}
		case "RandomF":
		{
			float num = UnityEngine.Random.Range(ExpressionCast.ToFloat(FJOHFBDLKDH[0].DCKLJADOBMN), ExpressionCast.ToFloat(FJOHFBDLKDH[1].DCKLJADOBMN));
			return new CFKEILLPKCD("", BLOEAALMCJH: false, MGNPGFGEPIL.Number, 0, num);
		}
		case "Ceil":
			return new CFKEILLPKCD("", BLOEAALMCJH: false, MGNPGFGEPIL.Number, 0, Mathf.Ceil(ExpressionCast.ToFloat(FJOHFBDLKDH[0].DCKLJADOBMN)));
		case "CeilToInt":
			return new CFKEILLPKCD("", BLOEAALMCJH: false, MGNPGFGEPIL.Number, 0, Mathf.CeilToInt(ExpressionCast.ToFloat(FJOHFBDLKDH[0].DCKLJADOBMN)));
		case "Floor":
			return new CFKEILLPKCD("", BLOEAALMCJH: false, MGNPGFGEPIL.Number, 0, Mathf.Floor(ExpressionCast.ToFloat(FJOHFBDLKDH[0].DCKLJADOBMN)));
		case "FloorToInt":
			return new CFKEILLPKCD("", BLOEAALMCJH: false, MGNPGFGEPIL.Number, 0, Mathf.FloorToInt(ExpressionCast.ToFloat(FJOHFBDLKDH[0].DCKLJADOBMN)));
		default:
			throw new Exception("Unkonw Function :" + FLJLLILPOHI.LOFOELMBDBM);
		}
	}

	public static CFKEILLPKCD MCPEBFBINMJ(string GOLBJICPKEE, int JFDBEBMJNEE)
	{
		CFKEILLPKCD[] kBHAAHJFPNE = KBHAAHJFPNE;
		foreach (CFKEILLPKCD cFKEILLPKCD in kBHAAHJFPNE)
		{
			if (!cFKEILLPKCD.BLOEAALMCJH && cFKEILLPKCD.LOFOELMBDBM.Length <= GOLBJICPKEE.Length - JFDBEBMJNEE && GOLBJICPKEE.IndexOf(cFKEILLPKCD.LOFOELMBDBM, JFDBEBMJNEE, cFKEILLPKCD.LOFOELMBDBM.Length) == JFDBEBMJNEE)
			{
				return cFKEILLPKCD;
			}
		}
		return null;
	}

	private static object KJHDOJMPIKN(string EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, string KIGFCKJIJIA)
	{
		string lOFOELMBDBM = FLJLLILPOHI.LOFOELMBDBM;
		if (lOFOELMBDBM == "+=")
		{
			return EGFNLOJKJML + KIGFCKJIJIA;
		}
		throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
	}

	private static object BEDMDNMCELK(bool EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, string KIGFCKJIJIA)
	{
		string lOFOELMBDBM = FLJLLILPOHI.LOFOELMBDBM;
		if (lOFOELMBDBM == "+")
		{
			return EGFNLOJKJML + KIGFCKJIJIA;
		}
		throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
	}

	public CFKEILLPKCD(string LOFOELMBDBM, bool BLOEAALMCJH, MGNPGFGEPIL PAPJDGEPNMB, int OFEAMDIDEMG)
	{
		CPHAJOBJLKL(LOFOELMBDBM, BLOEAALMCJH, PAPJDGEPNMB, OFEAMDIDEMG, null);
	}

	private static object IIAFELBCJME(string EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, string KIGFCKJIJIA)
	{
		string lOFOELMBDBM = FLJLLILPOHI.LOFOELMBDBM;
		if (!(lOFOELMBDBM == "=="))
		{
			if (lOFOELMBDBM == "!=")
			{
				return EGFNLOJKJML != KIGFCKJIJIA;
			}
			throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
		}
		return EGFNLOJKJML == KIGFCKJIJIA;
	}

	private static object KJHDOJMPIKN(string EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, int KIGFCKJIJIA)
	{
		string lOFOELMBDBM = FLJLLILPOHI.LOFOELMBDBM;
		if (lOFOELMBDBM == "+=")
		{
			return EGFNLOJKJML + KIGFCKJIJIA;
		}
		throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
	}

	private static object BEDMDNMCELK(int EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, float KIGFCKJIJIA)
	{
		return FLJLLILPOHI.LOFOELMBDBM switch
		{
			"*" => (object)((float)EGFNLOJKJML * KIGFCKJIJIA), 
			"/" => (float)EGFNLOJKJML / KIGFCKJIJIA, 
			"%" => (float)EGFNLOJKJML % KIGFCKJIJIA, 
			"+" => (float)EGFNLOJKJML + KIGFCKJIJIA, 
			"-" => (float)EGFNLOJKJML - KIGFCKJIJIA, 
			">" => (float)EGFNLOJKJML > KIGFCKJIJIA, 
			"<" => (float)EGFNLOJKJML < KIGFCKJIJIA, 
			">=" => (float)EGFNLOJKJML >= KIGFCKJIJIA, 
			"<=" => (float)EGFNLOJKJML <= KIGFCKJIJIA, 
			_ => throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM)), 
		};
	}

	private static object IIAFELBCJME(int EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, int KIGFCKJIJIA)
	{
		string lOFOELMBDBM = FLJLLILPOHI.LOFOELMBDBM;
		if (!(lOFOELMBDBM == "=="))
		{
			if (lOFOELMBDBM == "!=")
			{
				return EGFNLOJKJML != KIGFCKJIJIA;
			}
			throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
		}
		return EGFNLOJKJML == KIGFCKJIJIA;
	}

	private static object MFEFFLMLOKK(bool EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, bool KIGFCKJIJIA)
	{
		string lOFOELMBDBM = FLJLLILPOHI.LOFOELMBDBM;
		if (!(lOFOELMBDBM == "&&"))
		{
			if (lOFOELMBDBM == "||")
			{
				return EGFNLOJKJML | KIGFCKJIJIA;
			}
			throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
		}
		return EGFNLOJKJML & KIGFCKJIJIA;
	}

	public static CFKEILLPKCD PPOADFOKKGH(CFKEILLPKCD EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, CFKEILLPKCD KIGFCKJIJIA)
	{
		return new CFKEILLPKCD("", BLOEAALMCJH: false, MGNPGFGEPIL.Number, 0, PMLNFAMANFO(EGFNLOJKJML.DCKLJADOBMN, FLJLLILPOHI, KIGFCKJIJIA.DCKLJADOBMN));
	}

	private static object IIAFELBCJME(float EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, int KIGFCKJIJIA)
	{
		string lOFOELMBDBM = FLJLLILPOHI.LOFOELMBDBM;
		if (!(lOFOELMBDBM == "=="))
		{
			if (lOFOELMBDBM == "!=")
			{
				return EGFNLOJKJML != (float)KIGFCKJIJIA;
			}
			throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
		}
		return EGFNLOJKJML == (float)KIGFCKJIJIA;
	}

	public static CFKEILLPKCD MNJFEDLLIKH(string LOFOELMBDBM)
	{
		if (LOFOELMBDBM.Length == 0)
		{
			Debug.LogError(" Token is enmpty");
		}
		if (int.TryParse(LOFOELMBDBM, out var result))
		{
			return new CFKEILLPKCD(LOFOELMBDBM, BLOEAALMCJH: false, MGNPGFGEPIL.Number, 0, result);
		}
		if (WrapperUnityVersion.TryParseFloatGlobal(LOFOELMBDBM, out var val))
		{
			return new CFKEILLPKCD(LOFOELMBDBM, BLOEAALMCJH: false, MGNPGFGEPIL.Number, 0, val);
		}
		if (bool.TryParse(LOFOELMBDBM, out var result2))
		{
			return new CFKEILLPKCD(LOFOELMBDBM, BLOEAALMCJH: false, MGNPGFGEPIL.Number, 0, result2);
		}
		if (IFGLDOFPPJC(LOFOELMBDBM, out var JFGBHGJLBMI))
		{
			return new CFKEILLPKCD(LOFOELMBDBM, BLOEAALMCJH: false, MGNPGFGEPIL.Number, 0, JFGBHGJLBMI);
		}
		if (LHJPPMEDOAC(LOFOELMBDBM, out var FLJLLILPOHI))
		{
			return FLJLLILPOHI;
		}
		return new CFKEILLPKCD(LOFOELMBDBM, BLOEAALMCJH: false, MGNPGFGEPIL.Value, 0);
	}

	private static object BEDMDNMCELK(float EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, float KIGFCKJIJIA)
	{
		return FLJLLILPOHI.LOFOELMBDBM switch
		{
			"*" => (object)(EGFNLOJKJML * KIGFCKJIJIA), 
			"/" => EGFNLOJKJML / KIGFCKJIJIA, 
			"%" => EGFNLOJKJML % KIGFCKJIJIA, 
			"+" => EGFNLOJKJML + KIGFCKJIJIA, 
			"-" => EGFNLOJKJML - KIGFCKJIJIA, 
			">" => EGFNLOJKJML > KIGFCKJIJIA, 
			"<" => EGFNLOJKJML < KIGFCKJIJIA, 
			">=" => EGFNLOJKJML >= KIGFCKJIJIA, 
			"<=" => EGFNLOJKJML <= KIGFCKJIJIA, 
			_ => throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM)), 
		};
	}

	private static object FEIKAGGADNH(object EGFNLOJKJML, CFKEILLPKCD FLJLLILPOHI, object KIGFCKJIJIA)
	{
		if (FLJLLILPOHI.LOFOELMBDBM == "=")
		{
			return KIGFCKJIJIA;
		}
		if (EGFNLOJKJML is int)
		{
			if (KIGFCKJIJIA is int)
			{
				return KJHDOJMPIKN((int)EGFNLOJKJML, FLJLLILPOHI, (int)KIGFCKJIJIA);
			}
			if (KIGFCKJIJIA is float)
			{
				return KJHDOJMPIKN((int)EGFNLOJKJML, FLJLLILPOHI, (float)KIGFCKJIJIA);
			}
			if (KIGFCKJIJIA is string)
			{
				return KJHDOJMPIKN((int)EGFNLOJKJML, FLJLLILPOHI, (string)KIGFCKJIJIA);
			}
		}
		else if (EGFNLOJKJML is float)
		{
			if (KIGFCKJIJIA is int)
			{
				return KJHDOJMPIKN((float)EGFNLOJKJML, FLJLLILPOHI, (int)KIGFCKJIJIA);
			}
			if (KIGFCKJIJIA is float)
			{
				return KJHDOJMPIKN((float)EGFNLOJKJML, FLJLLILPOHI, (float)KIGFCKJIJIA);
			}
			if (KIGFCKJIJIA is string)
			{
				return KJHDOJMPIKN((float)EGFNLOJKJML, FLJLLILPOHI, (string)KIGFCKJIJIA);
			}
		}
		else if (EGFNLOJKJML is string)
		{
			if (KIGFCKJIJIA is int)
			{
				return KJHDOJMPIKN((string)EGFNLOJKJML, FLJLLILPOHI, (int)KIGFCKJIJIA);
			}
			if (KIGFCKJIJIA is float)
			{
				return KJHDOJMPIKN((string)EGFNLOJKJML, FLJLLILPOHI, (float)KIGFCKJIJIA);
			}
			if (KIGFCKJIJIA is string)
			{
				return KJHDOJMPIKN((string)EGFNLOJKJML, FLJLLILPOHI, (string)KIGFCKJIJIA);
			}
		}
		throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.ExpressionOperator, FLJLLILPOHI.LOFOELMBDBM));
	}
}
