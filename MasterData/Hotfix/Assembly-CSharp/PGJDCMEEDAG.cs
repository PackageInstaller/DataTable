using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class PGJDCMEEDAG
{
	[CompilerGenerated]
	private uint DEHMCIBJGKP__BackingField;

	public readonly Dictionary<int, ONAFGOPJOGC> AHOGBLJAPCD = new Dictionary<int, ONAFGOPJOGC>();

	public uint LPONIGMCBGN
	{
		[CompilerGenerated]
		get
		{
			return DEHMCIBJGKP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DEHMCIBJGKP__BackingField = value;
		}
	}

	public bool OHEKODKKPNF(FKLGDKPLALF DCGFHPJOBND)
	{
		if (AHOGBLJAPCD.Count == 0)
		{
			return false;
		}
		foreach (KeyValuePair<int, ONAFGOPJOGC> item in AHOGBLJAPCD)
		{
			if (item.Value.ELHPLKABHIO(DCGFHPJOBND))
			{
				return true;
			}
		}
		return false;
	}

	public Dictionary<int, bool> IPHMGNCACJJ(PGJDCMEEDAG OMEBJGCDCCG)
	{
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		foreach (KeyValuePair<int, ONAFGOPJOGC> item in AHOGBLJAPCD)
		{
			OMEBJGCDCCG.AHOGBLJAPCD.TryGetValue(item.Key, out var value);
			if (value == null || !value.NOCAOMBINEE(item.Value))
			{
				dictionary.Add(item.Key, value: false);
			}
			else if (!dictionary.ContainsKey(item.Key))
			{
				dictionary.Add(item.Key, value: true);
			}
		}
		return dictionary;
	}

	public PGJDCMEEDAG(PGJDCMEEDAG CAEIBDGGNJG)
	{
		LPONIGMCBGN = CAEIBDGGNJG.LPONIGMCBGN;
		AHOGBLJAPCD.Clear();
		foreach (KeyValuePair<int, ONAFGOPJOGC> item in CAEIBDGGNJG.AHOGBLJAPCD)
		{
			AHOGBLJAPCD.Add(item.Key, new ONAFGOPJOGC(item.Value));
		}
	}

	public PGJDCMEEDAG(KCDIFBIOEOF GKKDLCGGJMI, uint NLICOIEBJDC)
	{
		LPONIGMCBGN = NLICOIEBJDC;
		AHOGBLJAPCD.Clear();
		for (int i = 0; i < GKKDLCGGJMI.BEFEMBCODGO.Count; i++)
		{
			CLCENBPJDCN cLCENBPJDCN = GKKDLCGGJMI.BEFEMBCODGO[i];
			if (cLCENBPJDCN.DIBGGMDKABI.Count != 0 || cLCENBPJDCN.IBMDJBHLJBM.Count != 0)
			{
				ONAFGOPJOGC value = new ONAFGOPJOGC(LPONIGMCBGN, cLCENBPJDCN);
				AHOGBLJAPCD.Add(i, value);
			}
		}
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (!(BPNAMLNEDMJ is PGJDCMEEDAG pGJDCMEEDAG))
		{
			return false;
		}
		if (!LPONIGMCBGN.Equals(pGJDCMEEDAG.LPONIGMCBGN))
		{
			return false;
		}
		if (AHOGBLJAPCD.Count != pGJDCMEEDAG.AHOGBLJAPCD.Count)
		{
			return false;
		}
		foreach (KeyValuePair<int, ONAFGOPJOGC> item in AHOGBLJAPCD)
		{
			pGJDCMEEDAG.AHOGBLJAPCD.TryGetValue(item.Key, out var value);
			if (value == null)
			{
				return false;
			}
			if (!item.Value.NOCAOMBINEE(value))
			{
				return false;
			}
		}
		return true;
	}
}
