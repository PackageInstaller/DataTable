using System;
using System.Collections.Generic;

public class HEOAPNMHEJM<TKey, TContent> : KKJBIFHOBME where TContent : JGDBDANENLA
{
	private Dictionary<TKey, TContent> PBCMBGAJPPC = new Dictionary<TKey, TContent>();

	private TKey GKNDBDHKPFH;

	private TContent HEHMMHKPOHM;

	private Func<TKey, TContent> KGLNDHONEBD;

	public TKey LJOGANMKFDA => GKNDBDHKPFH;

	public TContent GOEHODJKPNG()
	{
		return HEHMMHKPOHM;
	}

	public void OECFILBFIJL(TKey IHCHOJFOAAJ)
	{
		if (GKNDBDHKPFH.Equals(IHCHOJFOAAJ) && HEHMMHKPOHM != null)
		{
			return;
		}
		GKNDBDHKPFH = IHCHOJFOAAJ;
		if (HEHMMHKPOHM != null)
		{
			HEHMMHKPOHM.BNMIMODLHDJ();
		}
		if (!PBCMBGAJPPC.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			if (KGLNDHONEBD == null)
			{
				return;
			}
			value = KGLNDHONEBD(IHCHOJFOAAJ);
			PBCMBGAJPPC.Add(IHCHOJFOAAJ, value);
		}
		HEHMMHKPOHM = value;
		if (HEHMMHKPOHM != null)
		{
			HEHMMHKPOHM.FJCKNDEFDKB();
		}
	}

	public void GCOIBHGFMOC()
	{
		foreach (KeyValuePair<TKey, TContent> item in PBCMBGAJPPC)
		{
			item.Value.GCOIBHGFMOC();
		}
	}

	public void LPGHBBNLIFA(Func<TKey, TContent> ABJJAIHLJMI)
	{
		KGLNDHONEBD = ABJJAIHLJMI;
	}
}
