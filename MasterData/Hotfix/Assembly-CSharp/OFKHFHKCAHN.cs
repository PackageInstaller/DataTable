using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class OFKHFHKCAHN
{
	private readonly Dictionary<OEJACKPCJAB, AKHIBLOHJJK> BIAHANEFDPN = new Dictionary<OEJACKPCJAB, AKHIBLOHJJK>();

	private readonly HashSet<OEJACKPCJAB> GIBKOMEKIHF = new HashSet<OEJACKPCJAB>();

	private readonly HashSet<OEJACKPCJAB> IMLKEHGPJLA = new HashSet<OEJACKPCJAB>();

	private AKHIBLOHJJK IOBKFHHBHBO;

	[CompilerGenerated]
	private OEJACKPCJAB EBMDIIKJOLA__BackingField;

	public OEJACKPCJAB HDIMJGCGPGL
	{
		[CompilerGenerated]
		get
		{
			return EBMDIIKJOLA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EBMDIIKJOLA__BackingField = value;
		}
	}

	public bool IIIIEDEGGIB(OEJACKPCJAB GGFKMNJJDLE)
	{
		return GIBKOMEKIHF.Contains(GGFKMNJJDLE);
	}

	private void JGHFNCGFBCI(AKHIBLOHJJK DOOKDDOEPED)
	{
		if (!GIBKOMEKIHF.Contains(DOOKDDOEPED.FKCKMFIFDGD))
		{
			DOOKDDOEPED.LPGHBBNLIFA();
			DOOKDDOEPED.BNMIMODLHDJ();
			GIBKOMEKIHF.Add(DOOKDDOEPED.FKCKMFIFDGD);
		}
	}

	public bool CPOEGDGBKNB(OEJACKPCJAB GGFKMNJJDLE)
	{
		if (!BIAHANEFDPN.TryGetValue(GGFKMNJJDLE, out var value))
		{
			return false;
		}
		if (IOBKFHHBHBO == value)
		{
			value.OOBMAFNFHCM();
			return true;
		}
		JGHFNCGFBCI(value);
		IOBKFHHBHBO?.BNMIMODLHDJ();
		IOBKFHHBHBO = value;
		HDIMJGCGPGL = GGFKMNJJDLE;
		IOBKFHHBHBO.FJCKNDEFDKB();
		IOBKFHHBHBO.OOBMAFNFHCM();
		return true;
	}

	public void DFDGLBKDCCA()
	{
		foreach (AKHIBLOHJJK value in BIAHANEFDPN.Values)
		{
			if (GIBKOMEKIHF.Contains(value.FKCKMFIFDGD) && !IMLKEHGPJLA.Contains(value.FKCKMFIFDGD))
			{
				value.GCOIBHGFMOC();
			}
		}
		IMLKEHGPJLA.Clear();
		BIAHANEFDPN.Clear();
		GIBKOMEKIHF.Clear();
		IOBKFHHBHBO = null;
	}

	public void LFFNPCOHINC()
	{
		foreach (AKHIBLOHJJK value in BIAHANEFDPN.Values)
		{
			JGHFNCGFBCI(value);
		}
	}

	public void GDHFCIODHMD()
	{
		IOBKFHHBHBO?.OOBMAFNFHCM();
	}

	internal void JLDPDOKBGHD(AKHIBLOHJJK DOOKDDOEPED)
	{
		if (DOOKDDOEPED != null && IMLKEHGPJLA.Contains(DOOKDDOEPED.FKCKMFIFDGD) && BIAHANEFDPN.TryGetValue(DOOKDDOEPED.FKCKMFIFDGD, out var value) && value == DOOKDDOEPED)
		{
			if (IOBKFHHBHBO == DOOKDDOEPED)
			{
				IOBKFHHBHBO = null;
			}
			IMLKEHGPJLA.Remove(DOOKDDOEPED.FKCKMFIFDGD);
			GIBKOMEKIHF.Remove(DOOKDDOEPED.FKCKMFIFDGD);
			BIAHANEFDPN.Remove(DOOKDDOEPED.FKCKMFIFDGD);
		}
	}

	public T KGDDFJHHIJE<T>(OEJACKPCJAB GGFKMNJJDLE) where T : AKHIBLOHJJK
	{
		if (!BIAHANEFDPN.TryGetValue(GGFKMNJJDLE, out var value))
		{
			return null;
		}
		return value as T;
	}

	public void BCEKAAGLJID()
	{
		if (IOBKFHHBHBO is EMEKPCBMGEN eMEKPCBMGEN)
		{
			eMEKPCBMGEN.Update();
		}
	}

	public void HBADCEFODGB(AKHIBLOHJJK DOOKDDOEPED, bool AALHICFNJCF = true)
	{
		if (DOOKDDOEPED != null)
		{
			BIAHANEFDPN.set_Item(DOOKDDOEPED.FKCKMFIFDGD, DOOKDDOEPED);
			if (AALHICFNJCF)
			{
				IMLKEHGPJLA.Remove(DOOKDDOEPED.FKCKMFIFDGD);
			}
			else
			{
				IMLKEHGPJLA.Add(DOOKDDOEPED.FKCKMFIFDGD);
			}
		}
	}
}
