using System;
using System.Collections.Generic;

public class CIPCGCNHLHF : HCJBDCOCNMO
{
	public IReadOnlyList<uint> FBIHLBAPAJK;

	public CIPCGCNHLHF()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		base.MHNDHHHNDFB(AGPGLEMOGIM, BELBFACBIAH);
		string[] array = AGPGLEMOGIM[1].Split(FOLNGIKNDAM.BBGAPLBKDPF);
		FBIHLBAPAJK = Array.Empty<uint>();
		if (array.Length == 0)
		{
			return;
		}
		List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!string.IsNullOrEmpty(text) && uint.TryParse(text, out var result) && result != 0)
			{
				list.Add(result);
			}
		}
		if (list.Count > 0)
		{
			FBIHLBAPAJK = list.ToArray();
		}
		JNIOMFNJBID.EJCOJJOOHFG(list);
	}
}
