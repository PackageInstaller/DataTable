using System.Collections.Generic;
using System.Runtime.CompilerServices;

public sealed class KDLPIMMJOOH
{
	private readonly Dictionary<uint, uint> FMINAJAIJCH;

	private readonly Dictionary<uint, HashSet<uint>> HJALNJOAOOK;

	[CompilerGenerated]
	private readonly uint IHBFONEAPEJ__BackingField;

	public uint JICINJDPCJL
	{
		[CompilerGenerated]
		get
		{
			return IHBFONEAPEJ__BackingField;
		}
	}

	public uint EAEOPJLJAPA => GIFLEMLALFL(JICINJDPCJL);

	public static KDLPIMMJOOH LFEJBIAGOFG()
	{
		return new KDLPIMMJOOH(0u, new Dictionary<uint, uint>(), new Dictionary<uint, HashSet<uint>>());
	}

	public bool OJKOCAHJMAD(uint ACOMAGONNML, uint PNFFHACFCAO)
	{
		if (ACOMAGONNML != 0 && PNFFHACFCAO != 0 && HJALNJOAOOK.TryGetValue(ACOMAGONNML, out var value))
		{
			return value.Contains(PNFFHACFCAO);
		}
		return false;
	}

	private KDLPIMMJOOH(uint AAJDACFOOAL, Dictionary<uint, uint> IMMNOGCAHDI, Dictionary<uint, HashSet<uint>> OEFOOJFAPNM)
	{
		IHBFONEAPEJ__BackingField = AAJDACFOOAL;
		FMINAJAIJCH = IMMNOGCAHDI;
		HJALNJOAOOK = OEFOOJFAPNM;
	}

	public Dictionary<uint, uint> LEFKNFDGGGJ()
	{
		return new Dictionary<uint, uint>(FMINAJAIJCH);
	}

	public static bool HLCMLHODOEA(uint AAJDACFOOAL, IEnumerable<KeyValuePair<uint, uint>> HILFEBNGGFD, IEnumerable<EMJNKIJHGKG> ODKGDFPCBIO, out KDLPIMMJOOH MJCKAFAFJCH, out string PGJKIKKCAPJ)
	{
		MJCKAFAFJCH = null;
		PGJKIKKCAPJ = string.Empty;
		if (AAJDACFOOAL == 0)
		{
			PGJKIKKCAPJ = "Selected season id must be greater than zero.";
			return false;
		}
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		if (HILFEBNGGFD != null)
		{
			foreach (KeyValuePair<uint, uint> item in HILFEBNGGFD)
			{
				if (item.Key == 0)
				{
					PGJKIKKCAPJ = "Season wall map contains an empty season id.";
					return false;
				}
				if (dictionary.ContainsKey(item.Key))
				{
					PGJKIKKCAPJ = $"Season wall map contains duplicated season {item.Key}.";
					return false;
				}
				dictionary.Add(item.Key, item.Value);
			}
		}
		Dictionary<uint, HashSet<uint>> dictionary2 = new Dictionary<uint, HashSet<uint>>();
		if (ODKGDFPCBIO != null)
		{
			foreach (EMJNKIJHGKG item2 in ODKGDFPCBIO)
			{
				if (item2.NEHAAJCANMG == 0 || item2.DDJBFOIOGCC == 0)
				{
					PGJKIKKCAPJ = "Unlocked loot record contains an empty id.";
					return false;
				}
				if (!dictionary2.TryGetValue(item2.NEHAAJCANMG, out var value))
				{
					value = new HashSet<uint>();
					dictionary2.Add(item2.NEHAAJCANMG, value);
				}
				value.Add(item2.DDJBFOIOGCC);
			}
		}
		MJCKAFAFJCH = new KDLPIMMJOOH(AAJDACFOOAL, dictionary, dictionary2);
		return true;
	}

	public IReadOnlyList<EMJNKIJHGKG> IKHFGEBEKLH()
	{
		List<EMJNKIJHGKG> list = new List<EMJNKIJHGKG>();
		foreach (KeyValuePair<uint, HashSet<uint>> item in HJALNJOAOOK)
		{
			foreach (uint item2 in item.Value)
			{
				list.Add(new EMJNKIJHGKG(item.Key, item2));
			}
		}
		list.Sort((EMJNKIJHGKG left, EMJNKIJHGKG right) =>
		{
			int num = left.NEHAAJCANMG.CompareTo(right.NEHAAJCANMG);
			return (num == 0) ? left.DDJBFOIOGCC.CompareTo(right.DDJBFOIOGCC) : num;
		});
		return list;
	}

	public uint GIFLEMLALFL(uint ACOMAGONNML)
	{
		if (ACOMAGONNML == 0 || !FMINAJAIJCH.TryGetValue(ACOMAGONNML, out var value))
		{
			return 0u;
		}
		return value;
	}
}
