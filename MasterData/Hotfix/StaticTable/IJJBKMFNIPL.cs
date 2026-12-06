using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

public sealed class IJJBKMFNIPL : HCJBDCOCNMO
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct LCEELEKKBKA
	{
		public int idx;

		public string[] argContent;
	}

	public int GPKFJNBHPEA;

	public IReadOnlyList<int> MNLOBDNHMLN = Array.Empty<int>();

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		LCEELEKKBKA lCEELEKKBKA = default;
		lCEELEKKBKA.argContent = AGPGLEMOGIM;
		base.MHNDHHHNDFB(lCEELEKKBKA.argContent, BELBFACBIAH);
		lCEELEKKBKA.idx = 1;
		GPKFJNBHPEA = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(BBPKJFFHKLB(ref lCEELEKKBKA).BBIDCLOJABF());
		string text = BBPKJFFHKLB(ref lCEELEKKBKA);
		if (string.IsNullOrEmpty(text))
		{
			MNLOBDNHMLN = Array.Empty<int>();
			return;
		}
		string[] array = text.Split(FOLNGIKNDAM.BBGAPLBKDPF, StringSplitOptions.RemoveEmptyEntries);
		List<int> list = new List<int>(array.Length);
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (int.TryParse(array2[i], out var result))
			{
				list.Add(result);
			}
		}
		MNLOBDNHMLN = list;
	}

	[CompilerGenerated]
	internal static string BBPKJFFHKLB(ref LCEELEKKBKA P_0)
	{
		if (P_0.idx < P_0.argContent.Length)
		{
			return P_0.argContent[P_0.idx++];
		}
		return string.Empty;
	}
}
