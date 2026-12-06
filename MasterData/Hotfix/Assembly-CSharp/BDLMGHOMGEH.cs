using System.Collections.Generic;

internal sealed class BDLMGHOMGEH : LOMEODGEMOO
{
	private readonly List<PlayerDetailsCustomMapMarkerData> DLJCGPPDCMG;

	public void FDJBNFOCFGA(List<EKBHOIHCBHH> JNPKKNPHAOK)
	{
		if (JNPKKNPHAOK == null || DLJCGPPDCMG == null)
		{
			return;
		}
		uint pAPNJOHELJJ = OAPJEDFGEFL.IDLNKEFBOMD();
		for (int i = 0; i < DLJCGPPDCMG.Count; i++)
		{
			if (EMFCNBONCPE.HLCMLHODOEA(DLJCGPPDCMG.get_Item(i), pAPNJOHELJJ, out var PHLKCLEGDFM))
			{
				JNPKKNPHAOK.Add(PHLKCLEGDFM);
			}
		}
	}

	public BDLMGHOMGEH(List<PlayerDetailsCustomMapMarkerData> BMBLLMALKOE)
	{
		DLJCGPPDCMG = BMBLLMALKOE;
	}
}
