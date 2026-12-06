using System.Collections.Generic;

internal sealed class ANGKNFEIFKM
{
	private readonly Dictionary<long, LGJBNFJMNIB> HHFJENLEJKI = new Dictionary<long, LGJBNFJMNIB>();

	private readonly Dictionary<ALMNMNOGBOG, CMJBPEFDOOH> PEACJLEBIJP = new Dictionary<ALMNMNOGBOG, CMJBPEFDOOH>();

	public bool EJFKOLNJNDA(long FJLPDJOIEAI, out LGJBNFJMNIB CIFGCLAPDHI)
	{
		CIFGCLAPDHI = default;
		if (FJLPDJOIEAI > 0)
		{
			return HHFJENLEJKI.TryGetValue(FJLPDJOIEAI, out CIFGCLAPDHI);
		}
		return false;
	}

	public void LAIPCIAOGNG(OMAMJJNBPBC PJANIOEBMFA, IReadOnlyList<ALMNMNOGBOG> EHOPELNFNEA)
	{
		HashSet<ALMNMNOGBOG> hashSet = new HashSet<ALMNMNOGBOG>(EHOPELNFNEA);
		HashSet<long> hashSet2 = null;
		foreach (ALMNMNOGBOG item in hashSet)
		{
			if (!PEACJLEBIJP.TryGetValue(item, out var value))
			{
				continue;
			}
			PEACJLEBIJP.Remove(item);
			if (!HHFJENLEJKI.TryGetValue(value.EEKPIJAHOFK, out var value2) || !value2.KEKELANMDNA.Equals(item))
			{
				continue;
			}
			HHFJENLEJKI.Remove(value.EEKPIJAHOFK);
			if (!PJANIOEBMFA.NGHAKBKGOLE(item, out var LIIAEDJDEMG) || !LIIAEDJDEMG.FHLKDIACLAG || LIIAEDJDEMG.BBIPLPPPFFN.EEKPIJAHOFK != value.EEKPIJAHOFK)
			{
				if (hashSet2 == null)
				{
					hashSet2 = new HashSet<long>();
				}
				hashSet2.Add(value.EEKPIJAHOFK);
			}
		}
		for (int i = 0; i < PJANIOEBMFA.CGEIPFNNNGC.Count; i++)
		{
			BFCFKANNMAA bFCFKANNMAA = PJANIOEBMFA.CGEIPFNNNGC.get_Item(i);
			if (bFCFKANNMAA != null && hashSet.Contains(bFCFKANNMAA.KEKELANMDNA) && bFCFKANNMAA.FHLKDIACLAG && bFCFKANNMAA.BBIPLPPPFFN.EEKPIJAHOFK > 0)
			{
				PEACJLEBIJP.set_Item(bFCFKANNMAA.KEKELANMDNA, bFCFKANNMAA.BBIPLPPPFFN);
				MLGDBEAAKIO(bFCFKANNMAA.KEKELANMDNA, bFCFKANNMAA.BBIPLPPPFFN);
			}
		}
		if (hashSet2 == null)
		{
			return;
		}
		foreach (long item2 in hashSet2)
		{
			DMJNALDEMLC(item2);
		}
	}

	private void MLGDBEAAKIO(ALMNMNOGBOG IJFEJPCDBKJ, CMJBPEFDOOH OIAPNLFMIFI)
	{
		if (!HHFJENLEJKI.TryGetValue(OIAPNLFMIFI.EEKPIJAHOFK, out var value) || ((IJFEJPCDBKJ.MJIMGKGBCKN != OEMMKKMNBFF.QuickBar || value.KEKELANMDNA.MJIMGKGBCKN == OEMMKKMNBFF.QuickBar) && (value.KEKELANMDNA.MJIMGKGBCKN == OEMMKKMNBFF.QuickBar || IJFEJPCDBKJ.CompareTo(value.KEKELANMDNA) >= 0) && (value.KEKELANMDNA.MJIMGKGBCKN != OEMMKKMNBFF.QuickBar || IJFEJPCDBKJ.MJIMGKGBCKN != OEMMKKMNBFF.QuickBar || IJFEJPCDBKJ.CompareTo(value.KEKELANMDNA) >= 0)))
		{
			HHFJENLEJKI.set_Item(OIAPNLFMIFI.EEKPIJAHOFK, new LGJBNFJMNIB(IJFEJPCDBKJ, OIAPNLFMIFI));
		}
	}

	public void FDCHEKJPFDJ(OMAMJJNBPBC MJCKAFAFJCH)
	{
		HHFJENLEJKI.Clear();
		PEACJLEBIJP.Clear();
		if (MJCKAFAFJCH == null)
		{
			return;
		}
		for (int i = 0; i < MJCKAFAFJCH.CGEIPFNNNGC.Count; i++)
		{
			BFCFKANNMAA bFCFKANNMAA = MJCKAFAFJCH.CGEIPFNNNGC.get_Item(i);
			if (bFCFKANNMAA != null && bFCFKANNMAA.FHLKDIACLAG && bFCFKANNMAA.BBIPLPPPFFN.EEKPIJAHOFK > 0)
			{
				PEACJLEBIJP.set_Item(bFCFKANNMAA.KEKELANMDNA, bFCFKANNMAA.BBIPLPPPFFN);
				MLGDBEAAKIO(bFCFKANNMAA.KEKELANMDNA, bFCFKANNMAA.BBIPLPPPFFN);
			}
		}
	}

	private void DMJNALDEMLC(long FJLPDJOIEAI)
	{
		HHFJENLEJKI.Remove(FJLPDJOIEAI);
		foreach (KeyValuePair<ALMNMNOGBOG, CMJBPEFDOOH> item in PEACJLEBIJP)
		{
			if (item.Value.EEKPIJAHOFK == FJLPDJOIEAI)
			{
				MLGDBEAAKIO(item.Key, item.Value);
			}
		}
	}

	public void NIJCKENBIHJ()
	{
		HHFJENLEJKI.Clear();
		PEACJLEBIJP.Clear();
	}
}
