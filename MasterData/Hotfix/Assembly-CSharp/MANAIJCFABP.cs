using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class MANAIJCFABP
{
	[CompilerGenerated]
	private readonly List<PHBLMNHEHAD> KDJLCHAHFLM__BackingField = new List<PHBLMNHEHAD>();

	private readonly Dictionary<string, int> KEGLKPDLLMH = new Dictionary<string, int>();

	public List<PHBLMNHEHAD> BHNMCKJEKOB
	{
		[CompilerGenerated]
		get
		{
			return KDJLCHAHFLM__BackingField;
		}
	}

	public bool HNAKEFLJINN(string JJHIEGJDPCP, out PHBLMNHEHAD IAODALOHIHI)
	{
		IAODALOHIHI = null;
		if (!KEGLKPDLLMH.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return false;
		}
		IAODALOHIHI = BHNMCKJEKOB.get_Item(value);
		return IAODALOHIHI != null;
	}

	public void NIJCKENBIHJ()
	{
		BHNMCKJEKOB.Clear();
		KEGLKPDLLMH.Clear();
	}

	public bool ACCAGLNMMJF(PHBLMNHEHAD IAODALOHIHI)
	{
		if (KEGLKPDLLMH.ContainsKey(IAODALOHIHI.OMLJOLDNBOE))
		{
			return false;
		}
		int count = BHNMCKJEKOB.Count;
		BHNMCKJEKOB.Add(IAODALOHIHI);
		KEGLKPDLLMH.Add(IAODALOHIHI.OMLJOLDNBOE, count);
		return true;
	}

	public bool FGDCLGDEPHG(string JJHIEGJDPCP)
	{
		return KEGLKPDLLMH.ContainsKey(JJHIEGJDPCP);
	}
}
