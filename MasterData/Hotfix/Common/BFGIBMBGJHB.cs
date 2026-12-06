using System;
using System.Collections.Generic;
using System.Diagnostics;

[DebuggerStepThrough]
internal static class BFGIBMBGJHB
{
	private static readonly Dictionary<string, int> GEMOMCFBBHB;

	private static readonly Dictionary<Type, int> EIFECGABGLC;

	public static bool MECLEDEDMPC(Type PAPJDGEPNMB)
	{
		return EIFECGABGLC.ContainsKey(PAPJDGEPNMB.FKHEJIFPIOM());
	}

	private static int MNGHFHFLAAG(string BJNNHCFLAGO, bool AJOFNDOOFFO)
	{
		switch (BJNNHCFLAGO)
		{
		case "++":
		case "--":
			BJNNHCFLAGO += (AJOFNDOOFFO ? "before" : "behind");
			break;
		case "+":
		case "-":
			BJNNHCFLAGO += (AJOFNDOOFFO ? "before" : null);
			break;
		}
		return GEMOMCFBBHB.get_Item(BJNNHCFLAGO);
	}

	static BFGIBMBGJHB()
	{
		GEMOMCFBBHB = new Dictionary<string, int>();
		GEMOMCFBBHB.Add("(", 100);
		GEMOMCFBBHB.Add(")", 100);
		GEMOMCFBBHB.Add("[", 100);
		GEMOMCFBBHB.Add("]", 100);
		GEMOMCFBBHB.Add(".", 13);
		GEMOMCFBBHB.Add("function()", 13);
		GEMOMCFBBHB.Add("index[]", 13);
		GEMOMCFBBHB.Add("++behind", 13);
		GEMOMCFBBHB.Add("--behind", 13);
		GEMOMCFBBHB.Add("new", 13);
		GEMOMCFBBHB.Add("typeof", 13);
		GEMOMCFBBHB.Add("checked", 13);
		GEMOMCFBBHB.Add("unchecked", 13);
		GEMOMCFBBHB.Add("->", 13);
		GEMOMCFBBHB.Add("++before", 12);
		GEMOMCFBBHB.Add("--before", 12);
		GEMOMCFBBHB.Add("+before", 12);
		GEMOMCFBBHB.Add("-before", 12);
		GEMOMCFBBHB.Add("!", 12);
		GEMOMCFBBHB.Add("~", 12);
		GEMOMCFBBHB.Add("convert()", 12);
		GEMOMCFBBHB.Add("sizeof", 12);
		GEMOMCFBBHB.Add("*", 11);
		GEMOMCFBBHB.Add("/", 11);
		GEMOMCFBBHB.Add("%", 11);
		GEMOMCFBBHB.Add("+", 10);
		GEMOMCFBBHB.Add("-", 10);
		GEMOMCFBBHB.Add("<<", 9);
		GEMOMCFBBHB.Add(">>", 9);
		GEMOMCFBBHB.Add(">", 8);
		GEMOMCFBBHB.Add("<", 8);
		GEMOMCFBBHB.Add(">=", 8);
		GEMOMCFBBHB.Add("<=", 8);
		GEMOMCFBBHB.Add("is", 8);
		GEMOMCFBBHB.Add("as", 8);
		GEMOMCFBBHB.Add("==", 7);
		GEMOMCFBBHB.Add("!=", 7);
		GEMOMCFBBHB.Add("&", 6);
		GEMOMCFBBHB.Add("^", 6);
		GEMOMCFBBHB.Add("|", 6);
		GEMOMCFBBHB.Add("&&", 5);
		GEMOMCFBBHB.Add("||", 5);
		GEMOMCFBBHB.Add("?", 5);
		GEMOMCFBBHB.Add("??", 4);
		GEMOMCFBBHB.Add("=", 4);
		GEMOMCFBBHB.Add("+=", 4);
		GEMOMCFBBHB.Add("-=", 4);
		GEMOMCFBBHB.Add("*=", 4);
		GEMOMCFBBHB.Add("/=", 4);
		GEMOMCFBBHB.Add("%=", 4);
		GEMOMCFBBHB.Add("&=", 4);
		GEMOMCFBBHB.Add("|=", 4);
		GEMOMCFBBHB.Add("^=", 4);
		GEMOMCFBBHB.Add(">>=", 4);
		GEMOMCFBBHB.Add("<<=", 4);
		EIFECGABGLC = new Dictionary<Type, int>();
		EIFECGABGLC.Add(typeof(byte), 1);
		EIFECGABGLC.Add(typeof(short), 2);
		EIFECGABGLC.Add(typeof(ushort), 3);
		EIFECGABGLC.Add(typeof(int), 4);
		EIFECGABGLC.Add(typeof(uint), 5);
		EIFECGABGLC.Add(typeof(long), 6);
		EIFECGABGLC.Add(typeof(ulong), 7);
		EIFECGABGLC.Add(typeof(float), 8);
		EIFECGABGLC.Add(typeof(double), 9);
		EIFECGABGLC.Add(typeof(decimal), 10);
	}

	public static int BMIGNLBMAOP(Type PAPJDGEPNMB)
	{
		return EIFECGABGLC.get_Item(PAPJDGEPNMB.FKHEJIFPIOM());
	}

	public static int MNGHFHFLAAG(NMACNIOGHKJ FLJLLILPOHI)
	{
		if (string.IsNullOrEmpty(FLJLLILPOHI.ODABMLGKIBL) || FLJLLILPOHI.GPNEDNDNELJ == HJAGEPFGBJC.CloseBrace || FLJLLILPOHI.GPNEDNDNELJ == HJAGEPFGBJC.Comma || FLJLLILPOHI.GPNEDNDNELJ == HJAGEPFGBJC.Colon)
		{
			return -1;
		}
		return MNGHFHFLAAG(FLJLLILPOHI.ODABMLGKIBL, AJOFNDOOFFO: false);
	}
}
