using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;

public static class ECNFMICNNBG
{
	[CompilerGenerated]
	private sealed class IIFLDJKDJFF
	{
		public Action<int> callback;

		public string context;

		public IIFLDJKDJFF()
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

		internal void GJOBODJBFLA(int errorCodeNo)
		{
			callback?.Invoke(errorCodeNo);
			if (errorCodeNo != -1000001)
			{
				Debug.LogError("<color=red>GM命令失败!!!</color>");
				PDOCNHDPILG.DLPJCGHFIBL("执行GM命令失败！");
			}
			else
			{
				Debug.LogError("<color=red>执行" + context + "命令！</color>");
				PDOCNHDPILG.DLPJCGHFIBL("执行" + context + "命令！");
			}
		}
	}

	private static readonly Dictionary<string, BNACKHIGNDJ> HMGFOCALONM;

	private static List<string> GEJCEEOPIAG;

	private static int GBJMJCPDGKG;

	private static List<string> EAIAHHCGJAH;

	private static IEnumerable<CJGDGOGJDFI> INMPOFPBOLH(string LBAGFFMFJLC)
	{
		List<CJGDGOGJDFI> list = new List<CJGDGOGJDFI>();
		if (string.IsNullOrWhiteSpace(LBAGFFMFJLC))
		{
			return list;
		}
		string[] array = LBAGFFMFJLC.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		foreach (string lBAGFFMFJLC in array)
		{
			list.Add(IMAFFHFEGFL(lBAGFFMFJLC));
		}
		return list;
	}

	public static void CGOLMBEAJIA(IEnumerable<CJGDGOGJDFI> FLJNDKADJAK)
	{
		if (FLJNDKADJAK == null)
		{
			return;
		}
		foreach (CJGDGOGJDFI item in FLJNDKADJAK)
		{
			CGOLMBEAJIA(item);
		}
	}

	public static void CGOLMBEAJIA(string OGPIJNJCOBD)
	{
		try
		{
			CGOLMBEAJIA(INMPOFPBOLH(OGPIJNJCOBD));
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"<color=red>{arg}</color>");
		}
	}

	static ECNFMICNNBG()
	{
		HMGFOCALONM = new Dictionary<string, BNACKHIGNDJ>();
		GEJCEEOPIAG = new List<string>();
		GBJMJCPDGKG = 10;
		EAIAHHCGJAH = new List<string>();
		HMGFOCALONM.Add("UnlockRecordroomPlot".ToLower(), new LNNCIOECJCH());
		HMGFOCALONM.Add("UnlockRecordroomCG".ToLower(), new APPEKIHNNBH());
		HMGFOCALONM.Add("VideoTestPlay".ToLower(), new INOHGCCCAGD());
	}

	public static void OKOHFEDGMEM(string FCGLILBLMCA)
	{
		if (FCGLILBLMCA != null && !FCGLILBLMCA.Equals(""))
		{
			if (GEJCEEOPIAG.Count >= GBJMJCPDGKG)
			{
				GEJCEEOPIAG.RemoveAt(0);
			}
			if (GEJCEEOPIAG.Contains(FCGLILBLMCA))
			{
				GEJCEEOPIAG.Remove(FCGLILBLMCA);
			}
			GEJCEEOPIAG.Add(FCGLILBLMCA);
			GmMacroTypePanel.Intance.JGIKMJDFEHG();
		}
	}

	public static List<string> GDGKBEENFLM()
	{
		EAIAHHCGJAH.Clear();
		for (int num = GEJCEEOPIAG.Count - 1; num >= 0; num--)
		{
			EAIAHHCGJAH.Add(GEJCEEOPIAG.get_Item(num));
		}
		return EAIAHHCGJAH;
	}

	public static void CGOLMBEAJIA(CJGDGOGJDFI IPGDKGJKDNO)
	{
		IPGDKGJKDNO?.CGOLMBEAJIA();
	}

	private static CJGDGOGJDFI IMAFFHFEGFL(string LBAGFFMFJLC)
	{
		if (string.IsNullOrWhiteSpace(LBAGFFMFJLC))
		{
			return null;
		}
		if (FDOLLMJIFDA.JOPPJJBJILA(LBAGFFMFJLC.Trim()))
		{
			return new OLMAHFNCNEF(LBAGFFMFJLC);
		}
		string[] array = LBAGFFMFJLC.Split('@');
		if (array.Length != 2)
		{
			LoggerHelper.Error("<color=red>GM解析失败: " + LBAGFFMFJLC + "</color>");
			return null;
		}
		string key = array[0].ToLower();
		string lBAGFFMFJLC = array[1].ToLower();
		if (!HMGFOCALONM.TryGetValue(key, out var value))
		{
			return null;
		}
		return value.EOKMEBKMKNC(lBAGFFMFJLC);
	}

	public static void LDNJPDCLLGC(string LBAGFFMFJLC, Action<int> JJKNCOLEFOO)
	{
		IIFLDJKDJFF CS_0024_003C_003E8__locals6 = new IIFLDJKDJFF();
		CS_0024_003C_003E8__locals6.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals6.context = LBAGFFMFJLC;
		CGOLMBEAJIA(new global::NFAFDIIFOCP<HGLGKEONNKK>(new HGLGKEONNKK
		{
			BJCJGFONDCH = CS_0024_003C_003E8__locals6.context
		}, (int errorCodeNo) =>
		{
			CS_0024_003C_003E8__locals6.callback?.Invoke(errorCodeNo);
			if (errorCodeNo != -1000001)
			{
				Debug.LogError("<color=red>GM命令失败!!!</color>");
				PDOCNHDPILG.DLPJCGHFIBL("执行GM命令失败！");
			}
			else
			{
				Debug.LogError("<color=red>执行" + CS_0024_003C_003E8__locals6.context + "命令！</color>");
				PDOCNHDPILG.DLPJCGHFIBL("执行" + CS_0024_003C_003E8__locals6.context + "命令！");
			}
		}));
	}
}
