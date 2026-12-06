using System.Text.RegularExpressions;

public static class FJONMOLGDKF
{
	public static readonly string ILBELJDAAEA = "/XLua/LuaScripts/src/";

	public static string PDGPKFNLIIC(string NHCLPFIKJGP)
	{
		if (!DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.LuaJump))
		{
			return NHCLPFIKJGP;
		}
		string[] array = NHCLPFIKJGP.Split(FOLNGIKNDAM.AMCLHIDDLND);
		string pattern = "[\\w*\\/]*.lua:[0-9]*";
		string text = "";
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim();
			text2 = text2.Replace("[string \"", "").Replace("\"]", "");
			Match match = Regex.Match(text2, pattern, RegexOptions.Multiline);
			while (match.Success)
			{
				foreach (Group group in match.Groups)
				{
					text2 = text2.Replace(group.Value ?? "", JAGEIOIONHC("Assets" + ILBELJDAAEA + group.Value) ?? "");
				}
				match = match.NextMatch();
			}
			text = text + text2 + "\n";
		}
		return text;
	}

	public static string JAGEIOIONHC(string GJHJNIAJKOG)
	{
		string[] array = GJHJNIAJKOG.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		return "<a href=\"" + array[0] + "\" line=\"" + array[1] + "\">" + array[0] + ":" + array[1] + "</a>";
	}

	public static string JAGEIOIONHC(string JOGHPFEDGAN, int ODKPJDPIGOE)
	{
		JOGHPFEDGAN = JOGHPFEDGAN.Replace("[string \"", "").Replace("\"]", "");
		return $"<a href=\"{JOGHPFEDGAN}\" line=\"{ODKPJDPIGOE}\">{JOGHPFEDGAN}:{ODKPJDPIGOE}</a>";
	}
}
