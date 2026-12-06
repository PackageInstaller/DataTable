using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

public class HLCNGOEDPIL : HCJBDCOCNMO
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct EBBIDBFFHNN
	{
		public int idx;

		public string[] argContent;
	}

	public IReadOnlyList<int> MCECGOJNAPA;

	public ulong NFFKJPBFJEF;

	public long PPNEDNMHECB;

	public bool OCFBLCNHAAD;

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		EBBIDBFFHNN eBBIDBFFHNN = default;
		eBBIDBFFHNN.argContent = AGPGLEMOGIM;
		base.MHNDHHHNDFB(eBBIDBFFHNN.argContent, BELBFACBIAH);
		eBBIDBFFHNN.idx = 1;
		MCECGOJNAPA = Array.Empty<int>();
		string text = KNCHMAFPPFL(ref eBBIDBFFHNN);
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split(FOLNGIKNDAM.BBGAPLBKDPF);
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
		NFFKJPBFJEF = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(KNCHMAFPPFL(ref eBBIDBFFHNN).BBIDCLOJABF());
		PPNEDNMHECB = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(KNCHMAFPPFL(ref eBBIDBFFHNN).BBIDCLOJABF());
		OCFBLCNHAAD = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(KNCHMAFPPFL(ref eBBIDBFFHNN).BBIDCLOJABF());
	}

	[CompilerGenerated]
	internal static string KNCHMAFPPFL(ref EBBIDBFFHNN P_0)
	{
		if (P_0.idx < P_0.argContent.Length)
		{
			return P_0.argContent[P_0.idx++];
		}
		return string.Empty;
	}

	public HLCNGOEDPIL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
