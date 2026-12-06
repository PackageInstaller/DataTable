using System;
using System.Collections.Generic;

public sealed class MPEOIAILCKL
{
	private readonly JADKPBNJBIO HADGEIKMIKH;

	public MPEOIAILCKL(JADKPBNJBIO CGBMOMBNDDG = null)
	{
		HADGEIKMIKH = CGBMOMBNDDG ?? new JADKPBNJBIO();
	}

	public FDHPPPDPEDM DJJEKAIFFGL(OMAMJJNBPBC MJCKAFAFJCH, OEMMKKMNBFF NCJKIEALEDC, OEMMKKMNBFF FJDBBIIGJGH)
	{
		if (MJCKAFAFJCH == null)
		{
			throw new ArgumentNullException("snapshot");
		}
		IReadOnlyList<BFCFKANNMAA> readOnlyList = MJCKAFAFJCH.NHKOHIHINDJ(NCJKIEALEDC);
		IReadOnlyList<BFCFKANNMAA> readOnlyList2 = MJCKAFAFJCH.NHKOHIHINDJ(FJDBBIIGJGH);
		List<BFCFKANNMAA> list = new List<BFCFKANNMAA>(readOnlyList2.Count);
		for (int i = 0; i < readOnlyList2.Count; i++)
		{
			if (readOnlyList2.get_Item(i).LHAPGCHAHPP && !readOnlyList2.get_Item(i).FHLKDIACLAG)
			{
				list.Add(readOnlyList2.get_Item(i));
			}
		}
		List<ENKAOBOOAPG> list2 = new List<ENKAOBOOAPG>();
		int num = 0;
		int j = 0;
		for (int k = 0; k < readOnlyList.Count; k++)
		{
			BFCFKANNMAA bFCFKANNMAA = readOnlyList.get_Item(k);
			if (bFCFKANNMAA.FHLKDIACLAG && bFCFKANNMAA.BBIPLPPPFFN.EOJFIBDOMOI && (NCJKIEALEDC != OEMMKKMNBFF.TempBag || bFCFKANNMAA.BBIPLPPPFFN.JBGNPIIMCGA))
			{
				num++;
				HMHABPDEHMH FEIMEFLPJGM;
				for (; j < list.Count && !HADGEIKMIKH.AKDGPIDJFHN(MJCKAFAFJCH, bFCFKANNMAA.BBIPLPPPFFN, list.get_Item(j).KEKELANMDNA, out FEIMEFLPJGM); j++)
				{
				}
				if (j < list.Count)
				{
					list2.Add(new ENKAOBOOAPG(bFCFKANNMAA.KEKELANMDNA, list.get_Item(j).KEKELANMDNA, bFCFKANNMAA.BBIPLPPPFFN));
					j++;
				}
			}
		}
		if (num == 0)
		{
			return new FDHPPPDPEDM(MJCKAFAFJCH.LOJJJJDGOKB, list2, 0, NJKMOAHODND.SourceEmpty);
		}
		int gDFBLPNEOKB = num - list2.Count;
		return new FDHPPPDPEDM(MJCKAFAFJCH.LOJJJJDGOKB, list2, gDFBLPNEOKB, (list2.Count == 0) ? NJKMOAHODND.TargetSpaceInsufficient : NJKMOAHODND.None);
	}
}
