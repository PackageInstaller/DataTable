using System;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

public static class IGJBEANGCOD
{
	public static string NHHOPCHEOKC = "0";

	private const string CAPHFJLCGLK = "TestAB.cs";

	private const string NCLIFJKEHNL = "TestABLogs";

	private const string BIDHICLOBGN = "TestAB_Module_Log.txt";

	private static readonly object PBDBEHMLLDB = new object();

	private static readonly string[] KNAFJCNAFFA = new string[2] { "[TestAB]", "TestCaseNo" };

	private static int LKKGEJKFIBH;

	private static string BCMHDHFIPFL;

	private static void ODIPGBGIBJA(string FJPEDDJOIPP, string OKCDJEBPNLL, LogType PAPJDGEPNMB)
	{
		if (HGLLCMIKHHE(FJPEDDJOIPP, OKCDJEBPNLL))
		{
			NAFGGNFJLPI(MDBJCHFKAGE(FJPEDDJOIPP, OKCDJEBPNLL, PAPJDGEPNMB));
		}
	}

	public static void KDJGOAOGOLM()
	{
		string arg = null;
		bool flag = false;
		lock (PBDBEHMLLDB)
		{
			if (LKKGEJKFIBH <= 0)
			{
				return;
			}
			LKKGEJKFIBH--;
			if (LKKGEJKFIBH > 0)
			{
				return;
			}
			Application.logMessageReceivedThreaded -= ODIPGBGIBJA;
			flag = true;
			arg = BCMHDHFIPFL;
		}
		if (flag)
		{
			NAFGGNFJLPI($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [INFO] TestAB module log writer shutdown. output={arg}");
		}
	}

	private static bool HGLLCMIKHHE(string FJPEDDJOIPP, string OKCDJEBPNLL)
	{
		if (!string.IsNullOrEmpty(OKCDJEBPNLL) && OKCDJEBPNLL.IndexOf("TestAB.cs", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		if (string.IsNullOrEmpty(FJPEDDJOIPP))
		{
			return false;
		}
		for (int i = 0; i < KNAFJCNAFFA.Length; i++)
		{
			if (FJPEDDJOIPP.IndexOf(KNAFJCNAFFA[i], StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
		}
		return false;
	}

	public static void NPDMGKJOMDO()
	{
		lock (PBDBEHMLLDB)
		{
			LKKGEJKFIBH++;
			if (LKKGEJKFIBH > 1)
			{
				return;
			}
			string text = Path.Combine(Application.persistentDataPath, "TestABLogs");
			Directory.CreateDirectory(text);
			BCMHDHFIPFL = Path.Combine(text, $"{DateTime.Now:yyyyMMddHHmmss}" + "TestAB_Module_Log.txt");
			Application.logMessageReceivedThreaded += ODIPGBGIBJA;
		}
		NAFGGNFJLPI($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [INFO] TestAB module log writer initialized. output={BCMHDHFIPFL}");
	}

	private static void NAFGGNFJLPI(string EFAOABPGIJN)
	{
		if (string.IsNullOrEmpty(EFAOABPGIJN))
		{
			return;
		}
		lock (PBDBEHMLLDB)
		{
			if (string.IsNullOrEmpty(BCMHDHFIPFL))
			{
				return;
			}
			try
			{
				File.AppendAllText(BCMHDHFIPFL, EFAOABPGIJN + Environment.NewLine, Encoding.UTF8);
			}
			catch
			{
			}
		}
	}

	private static string MDBJCHFKAGE(string FJPEDDJOIPP, string OKCDJEBPNLL, LogType PAPJDGEPNMB)
	{
		StringBuilder stringBuilder = new StringBuilder(512);
		stringBuilder.Append('[').Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture)).Append("] ");
		stringBuilder.Append('[').Append(PAPJDGEPNMB.ToString()).Append("] ");
		stringBuilder.Append(FJPEDDJOIPP ?? string.Empty);
		if (!string.IsNullOrEmpty(OKCDJEBPNLL))
		{
			stringBuilder.AppendLine();
			stringBuilder.Append(OKCDJEBPNLL);
		}
		return stringBuilder.ToString();
	}
}
