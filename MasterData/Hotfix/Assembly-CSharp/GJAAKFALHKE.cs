using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

public class GJAAKFALHKE
{
	[CompilerGenerated]
	private static string NANJHCKALHD__BackingField;

	public static string FNDFCCECELB
	{
		[CompilerGenerated]
		get
		{
			return NANJHCKALHD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NANJHCKALHD__BackingField = value;
		}
	}

	public static List<DGKFBFMCHNF> MCJIKJFDIIN(string AGPFDALLONL)
	{
		Match match = new Regex(FNDFCCECELB, RegexOptions.ExplicitCapture | RegexOptions.Singleline).Match(AGPFDALLONL);
		if (match.Groups.get_Item("error").Length > 0)
		{
			throw new BBHCBDFOBMF("Messed up brackets");
		}
		List<DGKFBFMCHNF> list = (from m in (from Capture p in match.Groups.get_Item("code").Captures
				select new
				{
					Type = OAPHAPDDHBF.Code,
					Value = p.Value,
					Index = p.Index
				}).Concat(from Capture p in match.Groups.get_Item("text").Captures
				select new
				{
					Type = OAPHAPDDHBF.Text,
					Value = PMGOMGBFJBB(p.Value),
					Index = p.Index
				}).Concat(from Capture p in match.Groups.get_Item("eval").Captures
				select new
				{
					Type = OAPHAPDDHBF.Eval,
					Value = p.Value,
					Index = p.Index
				})
			orderby m.Index
			select new DGKFBFMCHNF(m.Type, m.Value)).ToList();
		if (list.Count == 0)
		{
			throw new BBHCBDFOBMF("Empty template");
		}
		return list;
	}

	private static string APPFEDJEAJM()
	{
		string text = "(?<error>((?!<%).)*%>)";
		string text2 = "(?<text>((?!<%).)+)";
		string text3 = "(?<nocode><%=?%>)";
		string text4 = "<%(?<code>[^=]((?!<%|%>).)*)%>";
		string text5 = "<%=(?<eval>((?!<%|%>).)*)%>";
		string text6 = "(?<error><%.*)";
		string text7 = "(?<error>^$)";
		return "(" + text + "|" + text2 + "|" + text3 + "|" + text4 + "|" + text5 + "|" + text6 + "|" + text7 + ")*";
	}

	private static string PMGOMGBFJBB(string NJLELAOLJLP)
	{
		return NJLELAOLJLP.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\"", "\\\"")
			.Replace("\n", "\\n")
			.Replace("\t", "\\t")
			.Replace("\r", "\\r")
			.Replace("\b", "\\b")
			.Replace("\f", "\\f")
			.Replace("\a", "\\a")
			.Replace("\v", "\\v")
			.Replace("\0", "\\0");
	}

	static GJAAKFALHKE()
	{
		FNDFCCECELB = APPFEDJEAJM();
	}

	public GJAAKFALHKE()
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
