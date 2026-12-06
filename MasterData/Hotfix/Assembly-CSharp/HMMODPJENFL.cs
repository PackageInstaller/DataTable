using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

public class HMMODPJENFL
{
	private enum NIKMLPHNFAM
	{
		Literal,
		Date,
		Thread,
		Level,
		Logger,
		Message,
		Newline
	}

	private struct JDJDJAGMGKP
	{
		public NIKMLPHNFAM HPJHGCMDJAB;

		public string DNKINNAGKKE;

		public int NFODMICELKC;
	}

	private readonly JDJDJAGMGKP[] ECBNODFJCAB;

	private readonly string BEADCCLDEJP;

	private static readonly Regex GNELANIGCCG = new Regex("%-?(\\d+)?(\\w+)", RegexOptions.Compiled);

	private static JDJDJAGMGKP[] EDPHFGGPEOH(string DMIMCAFFDKF)
	{
		List<JDJDJAGMGKP> list = new List<JDJDJAGMGKP>();
		int num = 0;
		foreach (Match item in GNELANIGCCG.Matches(DMIMCAFFDKF))
		{
			if (item.Index > num)
			{
				list.Add(new JDJDJAGMGKP
				{
					HPJHGCMDJAB = NIKMLPHNFAM.Literal,
					DNKINNAGKKE = DMIMCAFFDKF.Substring(num, item.Index - num)
				});
			}
			int result = 0;
			if (item.Groups.get_Item(1).Success)
			{
				int.TryParse(item.Groups.get_Item(1).Value, out result);
			}
			switch (item.Groups.get_Item(2).Value.ToLowerInvariant())
			{
			case "date":
				list.Add(new JDJDJAGMGKP
				{
					HPJHGCMDJAB = NIKMLPHNFAM.Date
				});
				break;
			case "thread":
				list.Add(new JDJDJAGMGKP
				{
					HPJHGCMDJAB = NIKMLPHNFAM.Thread
				});
				break;
			case "level":
				list.Add(new JDJDJAGMGKP
				{
					HPJHGCMDJAB = NIKMLPHNFAM.Level,
					NFODMICELKC = result
				});
				break;
			case "logger":
				list.Add(new JDJDJAGMGKP
				{
					HPJHGCMDJAB = NIKMLPHNFAM.Logger
				});
				break;
			case "message":
				list.Add(new JDJDJAGMGKP
				{
					HPJHGCMDJAB = NIKMLPHNFAM.Message
				});
				break;
			case "newline":
				list.Add(new JDJDJAGMGKP
				{
					HPJHGCMDJAB = NIKMLPHNFAM.Newline
				});
				break;
			default:
				list.Add(new JDJDJAGMGKP
				{
					HPJHGCMDJAB = NIKMLPHNFAM.Literal,
					DNKINNAGKKE = item.Value
				});
				break;
			}
			num = item.Index + item.Length;
		}
		if (num < DMIMCAFFDKF.Length)
		{
			list.Add(new JDJDJAGMGKP
			{
				HPJHGCMDJAB = NIKMLPHNFAM.Literal,
				DNKINNAGKKE = DMIMCAFFDKF.Substring(num)
			});
		}
		return list.ToArray();
	}

	private static string GMOEKDFHNLM(string ILNNHDBMNMF, int IBPHJBKAOAG)
	{
		if (IBPHJBKAOAG <= 0 || ILNNHDBMNMF.Length >= IBPHJBKAOAG)
		{
			return ILNNHDBMNMF;
		}
		return ILNNHDBMNMF.PadRight(IBPHJBKAOAG);
	}

	public string MHNDHHHNDFB(string LEPCOFHGCIJ, object DKMPBDOFJNA)
	{
		DateTime now = DateTime.Now;
		string value = Thread.CurrentThread.Name ?? Thread.CurrentThread.ManagedThreadId.ToString();
		string value2 = DKMPBDOFJNA?.ToString() ?? string.Empty;
		StringBuilder stringBuilder = new StringBuilder(256);
		JDJDJAGMGKP[] eCBNODFJCAB = ECBNODFJCAB;
		for (int i = 0; i < eCBNODFJCAB.Length; i++)
		{
			JDJDJAGMGKP jDJDJAGMGKP = eCBNODFJCAB[i];
			switch (jDJDJAGMGKP.HPJHGCMDJAB)
			{
			case NIKMLPHNFAM.Literal:
				stringBuilder.Append(jDJDJAGMGKP.DNKINNAGKKE);
				break;
			case NIKMLPHNFAM.Date:
				stringBuilder.Append(now.ToString("yyyy-MM-dd HH:mm:ss,fff"));
				break;
			case NIKMLPHNFAM.Thread:
				stringBuilder.Append(value);
				break;
			case NIKMLPHNFAM.Level:
				stringBuilder.Append(GMOEKDFHNLM(LEPCOFHGCIJ, jDJDJAGMGKP.NFODMICELKC));
				break;
			case NIKMLPHNFAM.Logger:
				stringBuilder.Append(BEADCCLDEJP);
				break;
			case NIKMLPHNFAM.Message:
				stringBuilder.Append(value2);
				break;
			case NIKMLPHNFAM.Newline:
				stringBuilder.Append(Environment.NewLine);
				break;
			}
		}
		return stringBuilder.ToString();
	}

	public HMMODPJENFL(JFIOOBCDKCO KJLDMPIDMEC)
	{
		BEADCCLDEJP = KJLDMPIDMEC.IGLHKNPINBB;
		ECBNODFJCAB = EDPHFGGPEOH(KJLDMPIDMEC.HPLEBFCHHBP);
	}
}
