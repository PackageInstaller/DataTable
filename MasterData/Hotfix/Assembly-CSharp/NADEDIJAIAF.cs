using System.Collections.Generic;
using System.Text.RegularExpressions;

public static class NADEDIJAIAF
{
	private static readonly Regex OFHCNFLENON = new Regex("\\{(?<type>\\d+):(?<id>\\d+)\\}", RegexOptions.CultureInvariant);

	public static string KDLHDJPJMBD(string IMJEPJKHLDA)
	{
		if (string.IsNullOrEmpty(IMJEPJKHLDA))
		{
			return IMJEPJKHLDA;
		}
		return OFHCNFLENON.Replace(IMJEPJKHLDA, (Match match) => (!DNKFCHHCOBL(match, out var JJHIEGJDPCP) || !HAMCKPLOKBC.LJOPGANNILO(JJHIEGJDPCP, out var CBJNHMPKKCN) || string.IsNullOrEmpty(CBJNHMPKKCN.MOLMKCBPIAH)) ? match.Value : CBJNHMPKKCN.MOLMKCBPIAH);
	}

	public static bool ABLKEGIBIFG(string OBGGDNDAEMK, out JHLAFBDHAIA JJHIEGJDPCP)
	{
		JJHIEGJDPCP = default;
		if (string.IsNullOrEmpty(OBGGDNDAEMK))
		{
			return false;
		}
		int num = OBGGDNDAEMK.IndexOf(':');
		if (num <= 0 || num >= OBGGDNDAEMK.Length - 1 || OBGGDNDAEMK.IndexOf(':', num + 1) >= 0)
		{
			return false;
		}
		if (!int.TryParse(OBGGDNDAEMK.Substring(0, num), out var result) || !uint.TryParse(OBGGDNDAEMK.Substring(num + 1), out var result2))
		{
			return false;
		}
		JJHIEGJDPCP = new JHLAFBDHAIA(result, result2);
		return true;
	}

	public static List<ALMPEHALBOG> CHOOGPNOKJA(string OBGGDNDAEMK)
	{
		List<ALMPEHALBOG> list = new List<ALMPEHALBOG>();
		if (!ABLKEGIBIFG(OBGGDNDAEMK, out var JJHIEGJDPCP) || !HAMCKPLOKBC.LJOPGANNILO(JJHIEGJDPCP, out var CBJNHMPKKCN))
		{
			return list;
		}
		HashSet<JHLAFBDHAIA> pIKKAFMFDOL = new HashSet<JHLAFBDHAIA>();
		MLNKKJMGOPN(CBJNHMPKKCN, list, pIKKAFMFDOL);
		return list;
	}

	private static void MLNKKJMGOPN(ALMPEHALBOG CBJNHMPKKCN, List<ALMPEHALBOG> PLDNADKNAIA, HashSet<JHLAFBDHAIA> PIKKAFMFDOL)
	{
		if (!PIKKAFMFDOL.Add(CBJNHMPKKCN.OMLJOLDNBOE))
		{
			return;
		}
		PLDNADKNAIA.Add(new ALMPEHALBOG(CBJNHMPKKCN.OMLJOLDNBOE, CBJNHMPKKCN.MOLMKCBPIAH, KDLHDJPJMBD(CBJNHMPKKCN.CBKAMNBKFLA)));
		if (!string.IsNullOrEmpty(CBJNHMPKKCN.CBKAMNBKFLA))
		{
			foreach (Match item in OFHCNFLENON.Matches(CBJNHMPKKCN.CBKAMNBKFLA))
			{
				if (DNKFCHHCOBL(item, out var JJHIEGJDPCP) && !PIKKAFMFDOL.Contains(JJHIEGJDPCP) && HAMCKPLOKBC.LJOPGANNILO(JJHIEGJDPCP, out var CBJNHMPKKCN2))
				{
					MLNKKJMGOPN(CBJNHMPKKCN2, PLDNADKNAIA, PIKKAFMFDOL);
				}
			}
		}
		PIKKAFMFDOL.Remove(CBJNHMPKKCN.OMLJOLDNBOE);
	}

	private static bool DNKFCHHCOBL(Match EPJFKFADHLN, out JHLAFBDHAIA JJHIEGJDPCP)
	{
		JJHIEGJDPCP = default;
		if (EPJFKFADHLN == null || !int.TryParse(EPJFKFADHLN.Groups.get_Item("type").Value, out var result) || !uint.TryParse(EPJFKFADHLN.Groups.get_Item("id").Value, out var result2))
		{
			return false;
		}
		JJHIEGJDPCP = new JHLAFBDHAIA(result, result2);
		return true;
	}

	public static string MHNDHHHNDFB(string IMJEPJKHLDA)
	{
		if (string.IsNullOrEmpty(IMJEPJKHLDA))
		{
			return IMJEPJKHLDA;
		}
		return OFHCNFLENON.Replace(IMJEPJKHLDA, (Match match) => (!DNKFCHHCOBL(match, out var JJHIEGJDPCP) || !HAMCKPLOKBC.LJOPGANNILO(JJHIEGJDPCP, out var CBJNHMPKKCN) || string.IsNullOrEmpty(CBJNHMPKKCN.MOLMKCBPIAH)) ? match.Value : $"<keyword={JJHIEGJDPCP}>{CBJNHMPKKCN.MOLMKCBPIAH}</keyword>");
	}

	public static string AGIJELEGHFM(uint CMIJCFHPPEM)
	{
		AIDEPNELMKP dataById = LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(CMIJCFHPPEM, ignoreEmpty: true);
		if (dataById != null)
		{
			return MHNDHHHNDFB(dataById.BFMLOLHOLPC?.EFBNCCHMFCE);
		}
		return string.Empty;
	}
}
