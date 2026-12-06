using System.Collections.Generic;
using Utage;

public class HIGDLDHKHIP : MBCIDHLGJAD
{
	public bool CDKLIBABFIA(GLLFEBCKJBA LBAGFFMFJLC, ref List<ACBGLJFICDH> FLJNDKADJAK)
	{
		foreach (GPHNGNDLJBD item in LBPOADKAFHA)
		{
			if (!item.MNNOGIGCLJI)
			{
				ACBGLJFICDH aCBGLJFICDH = LBAGFFMFJLC.JGOBFFOHCHL.MOLEILHALND.HGPBMBBLMDP(item);
				if (aCBGLJFICDH != null)
				{
					FLJNDKADJAK.Add(aCBGLJFICDH);
				}
			}
		}
		return true;
	}

	public static HIGDLDHKHIP GNNEINKJMEB(string LOFOELMBDBM)
	{
		HIGDLDHKHIP hIGDLDHKHIP = new HIGDLDHKHIP();
		hIGDLDHKHIP.MOLMKCBPIAH = LOFOELMBDBM;
		hIGDLDHKHIP.GOPLCJDKLKP = LOFOELMBDBM;
		hIGDLDHKHIP.LBPOADKAFHA.Clear();
		return hIGDLDHKHIP;
	}

	public static void BFLOCFPGJIL(MBCIDHLGJAD JCMPGFFGENB, StringGrid DMLAAAJAFLL)
	{
		if (JCMPGFFGENB == null || DMLAAAJAFLL == null)
		{
			return;
		}
		List<StringGridRow> rows = DMLAAAJAFLL.Rows;
		if (rows == null || rows.Count < 2)
		{
			return;
		}
		JCMPGFFGENB.MOLMKCBPIAH = DMLAAAJAFLL.Name;
		JCMPGFFGENB.GOPLCJDKLKP = DMLAAAJAFLL.SheetName;
		JCMPGFFGENB.LBPOADKAFHA.Clear();
		string[] strings = rows.get_Item(0).Strings;
		if (strings == null || strings.Length < 1 || strings[0].StartsWith("//"))
		{
			return;
		}
		Dictionary<MINCEENPJJJ, int> dictionary = new Dictionary<MINCEENPJJJ, int>();
		for (int i = 0; i < strings.Length; i++)
		{
			if (GOHDHPEJODO.MCNMODKPJDJ(strings[i], out var IMBDBDFDNLH) && !dictionary.ContainsKey(IMBDBDFDNLH))
			{
				dictionary.Add(IMBDBDFDNLH, i);
			}
		}
		for (int j = 1; j < rows.Count; j++)
		{
			StringGridRow dMLAAAJAFLL = rows.get_Item(j);
			if (GPHNGNDLJBD.LDMFHOHMOBC(JCMPGFFGENB, dMLAAAJAFLL, dictionary, out var KJOPGNCHDOD))
			{
				JCMPGFFGENB.LBPOADKAFHA.Add(KJOPGNCHDOD);
			}
		}
	}

	public static HIGDLDHKHIP AFCCDIJHLBN(AdvImportScenarioSheet DMLAAAJAFLL)
	{
		HIGDLDHKHIP hIGDLDHKHIP = new HIGDLDHKHIP();
		BFLOCFPGJIL(hIGDLDHKHIP, DMLAAAJAFLL);
		return hIGDLDHKHIP;
	}
}
