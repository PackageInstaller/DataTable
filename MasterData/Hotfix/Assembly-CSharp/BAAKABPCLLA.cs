using System.Collections.Generic;
using GF2.Audio.Debugger;

internal static class BAAKABPCLLA
{
	internal const string IGIDACAHJMJ = "KeyEvidence/4";

	internal static Dictionary<string, string> ENLBOFHCEDO(Dictionary<string, string> FDFPJBBGPGP, Dictionary<string, string> BAGHMHCNPFB)
	{
		if (FDFPJBBGPGP == null)
		{
			return BAGHMHCNPFB;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(FDFPJBBGPGP);
		foreach (KeyValuePair<string, string> item in BAGHMHCNPFB)
		{
			dictionary.set_Item(item.Key, item.Value);
		}
		if (dictionary.Count > 128)
		{
			return BAGHMHCNPFB;
		}
		return dictionary;
	}

	internal static bool GMCJDHBCEON(long CENNJJCDMKL, long? BOECBHGHPOD)
	{
		if (BOECBHGHPOD.HasValue)
		{
			return CENNJJCDMKL == BOECBHGHPOD.Value;
		}
		return false;
	}

	internal static Dictionary<string, string> PBEGPCKAFCH(AudioProfilerEvent BAGHMHCNPFB, AudioProfilerEvent OLPFNENJJLB)
	{
		Dictionary<string, string> values = BAGHMHCNPFB.values;
		if (OLPFNENJJLB == null || values == null || BAGHMHCNPFB.stage != "AudioUtils.Play" || OLPFNENJJLB.stage != "AudioConfig" || OLPFNENJJLB.result != "Resolved" || BAGHMHCNPFB.requestId == 0L || BAGHMHCNPFB.requestId != OLPFNENJJLB.requestId || BAGHMHCNPFB.contextId != OLPFNENJJLB.contextId || BAGHMHCNPFB.operationId != OLPFNENJJLB.operationId || BAGHMHCNPFB.audioEpochId != OLPFNENJJLB.audioEpochId)
		{
			return values;
		}
		bool flag = OLPFNENJJLB.path != null && values.TryGetValue("path", out var value) && value == OLPFNENJJLB.path;
		bool flag2 = OLPFNENJJLB.audioType != null && values.TryGetValue("type", out var value2) && value2 == OLPFNENJJLB.audioType;
		if (!flag && !flag2)
		{
			return values;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(values);
		if (flag)
		{
			dictionary.Remove("path");
		}
		if (flag2)
		{
			dictionary.Remove("type");
		}
		return dictionary;
	}

	internal static bool HDFDHNKDAPB(AudioProfilerEvent NMMILDIJDLE, AudioProfilerEvent GCJPMPHCKAN, string NIENJFFKABG, int MHIIFPCNIKK)
	{
		if (NMMILDIJDLE != null && NMMILDIJDLE.requestId != 0L && NMMILDIJDLE.requestId == GCJPMPHCKAN.requestId && GCJPMPHCKAN.originId == 0L && NMMILDIJDLE.contextId == GCJPMPHCKAN.contextId && NMMILDIJDLE.operationId == GCJPMPHCKAN.operationId && NMMILDIJDLE.audioEpochId == GCJPMPHCKAN.audioEpochId && NMMILDIJDLE.actorId == GCJPMPHCKAN.actorId && NMMILDIJDLE.ownerId == GCJPMPHCKAN.ownerId && NMMILDIJDLE.scope == GCJPMPHCKAN.scope && (NMMILDIJDLE.path ?? NIENJFFKABG) == GCJPMPHCKAN.path)
		{
			return ((NMMILDIJDLE.audioId == 0) ? MHIIFPCNIKK : NMMILDIJDLE.audioId) == GCJPMPHCKAN.audioId;
		}
		return false;
	}

	internal static bool PNKJICDBBDM(AudioProfilerEvent NMMILDIJDLE, AudioProfilerEvent GCJPMPHCKAN, bool GJHIJBFMHDM)
	{
		if (!GJHIJBFMHDM)
		{
			return NMMILDIJDLE.attemptId == GCJPMPHCKAN.attemptId;
		}
		return false;
	}

	internal static Dictionary<string, string> JCCIOMCKNOH(Dictionary<string, string> FDFPJBBGPGP, Dictionary<string, string> BAGHMHCNPFB)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (KeyValuePair<string, string> item in BAGHMHCNPFB)
		{
			if (!FDFPJBBGPGP.TryGetValue(item.Key, out var value) || value != item.Value)
			{
				dictionary.Add(item.Key, item.Value);
			}
		}
		return dictionary;
	}
}
