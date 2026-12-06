using System;
using System.Collections.Generic;
using System.Diagnostics;

public static class NBKIOJMHMPO
{
	public const string BIKLIACGABD = "DARKOV_PERF_PROBE";

	private static readonly Dictionary<(string, Type), string> CLPEDDOPMMM = new Dictionary<(string, Type), string>();

	[Conditional("DARKOV_PERF_PROBE")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void CIHOBLAFLGL()
	{
	}

	public static string PGMBFLKLAMJ(string DOBECFGDNCH, Type PAPJDGEPNMB)
	{
		(string, Type) key = (DOBECFGDNCH, PAPJDGEPNMB);
		if (!CLPEDDOPMMM.TryGetValue(key, out var value))
		{
			value = DOBECFGDNCH + PAPJDGEPNMB.Name;
			CLPEDDOPMMM.Add(key, value);
		}
		return value;
	}

	[Conditional("DARKOV_PERF_PROBE")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void DPKIFEBIKEK(string GKDMIBHGCOH)
	{
	}
}
