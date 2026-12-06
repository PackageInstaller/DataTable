using System;
using System.Collections.Generic;

public class IAIJNCPCEOE : HCJBDCOCNMO
{
	public IReadOnlyList<int> MCECGOJNAPA;

	public ulong NFFKJPBFJEF;

	public long PPNEDNMHECB;

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		base.MHNDHHHNDFB(AGPGLEMOGIM, BELBFACBIAH);
		MCECGOJNAPA = Array.Empty<int>();
		if (!string.IsNullOrEmpty(AGPGLEMOGIM[1]))
		{
			string[] array = AGPGLEMOGIM[1].Split(FOLNGIKNDAM.BBGAPLBKDPF);
			if (array.Length != 0)
			{
				List<int> list = global::CBJBMMNFNCJ<List<int>>.BPNNBLKPKGL();
				string[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					if (int.TryParse(array2[i], out var result) && result != 0)
					{
						list.Add(result);
					}
				}
				MCECGOJNAPA = list.ToArray();
				JNIOMFNJBID.EJCOJJOOHFG(list);
			}
		}
		NFFKJPBFJEF = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[2].BBIDCLOJABF());
		PPNEDNMHECB = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[3].BBIDCLOJABF());
	}

	public IAIJNCPCEOE()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
