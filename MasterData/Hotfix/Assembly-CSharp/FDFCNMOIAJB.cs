using System.Collections.Generic;

public sealed class FDFCNMOIAJB
{
	private struct LBMNJCJNOFL
	{
		public uint EPEIBBMJFBF;

		public uint CINCEPAENNM;

		public BGMPCAPNMOC KKGEHCPMFDC;
	}

	private readonly List<LBMNJCJNOFL> BPFIAEGFEME = new List<LBMNJCJNOFL>();

	private uint COLPCCPGCIL;

	public int FCPKHNNCJHH => BPFIAEGFEME.Count;

	public bool FLKHFKCODLD(uint CBFDFEGPHDG)
	{
		if (CBFDFEGPHDG == 0)
		{
			return false;
		}
		for (int i = 0; i < BPFIAEGFEME.Count; i++)
		{
			if (BPFIAEGFEME.get_Item(i).CINCEPAENNM == CBFDFEGPHDG)
			{
				BPFIAEGFEME.RemoveAt(i);
				return true;
			}
		}
		return false;
	}

	public void NIJCKENBIHJ()
	{
		BPFIAEGFEME.Clear();
	}

	public void MJNCCADHGGJ(uint CKLDBOAJABB)
	{
		if (CKLDBOAJABB != 0)
		{
			for (int i = 0; i < BPFIAEGFEME.Count; i++)
			{
				LBMNJCJNOFL value = BPFIAEGFEME.get_Item(i);
				value.EPEIBBMJFBF += CKLDBOAJABB;
				BPFIAEGFEME.set_Item(i, value);
			}
		}
	}

	public void MKFFBBBBHOL(uint OHIEAEDCIGB)
	{
		while (BPFIAEGFEME.Count > 0 && ACICDLHOIDK.NKPPALFJDKH(OHIEAEDCIGB, BPFIAEGFEME.get_Item(0).EPEIBBMJFBF))
		{
			LBMNJCJNOFL lBMNJCJNOFL = BPFIAEGFEME.get_Item(0);
			BPFIAEGFEME.RemoveAt(0);
			lBMNJCJNOFL.KKGEHCPMFDC.DJFPAJAFIGI(OHIEAEDCIGB);
		}
	}

	public uint PJJBLLPIOFE(uint LNBJCOAAPKF, BGMPCAPNMOC IEELGIJIDAL)
	{
		if (IEELGIJIDAL == null)
		{
			return 0u;
		}
		uint num = ++COLPCCPGCIL;
		if (num == 0)
		{
			num = ++COLPCCPGCIL;
		}
		LBMNJCJNOFL item = new LBMNJCJNOFL
		{
			EPEIBBMJFBF = LNBJCOAAPKF,
			CINCEPAENNM = num,
			KKGEHCPMFDC = IEELGIJIDAL
		};
		int num2 = BPFIAEGFEME.Count;
		while (num2 > 0 && ACICDLHOIDK.MGKENBOMABJ(LNBJCOAAPKF, BPFIAEGFEME.get_Item(num2 - 1).EPEIBBMJFBF))
		{
			num2--;
		}
		BPFIAEGFEME.Insert(num2, item);
		return num;
	}
}
