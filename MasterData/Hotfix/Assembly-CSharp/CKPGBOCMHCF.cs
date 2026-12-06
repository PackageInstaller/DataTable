using System.Collections.Generic;
using UnityEngine;

public class CKPGBOCMHCF : IIHFENCJAGM
{
	public float DIPEKABGOGE;

	public override float FDHMBFCAHEK()
	{
		return 0.01f;
	}

	public override void DILPHDJAIMG(float NEOOPPGEANC, DFFIGFFNPIC MFEGNJHOFCM, ref float MDLJCPCEJCM, ref uint LCPDOKBEDEK, List<NIHBKMJAKPI> CMEGDKFJNDL, float AIJEGINEDJP, float FFEENLBCEIF)
	{
		Vector2 vector = new Vector2(MDLJCPCEJCM + AIJEGINEDJP, FFEENLBCEIF);
		for (int i = 0; i < LCPDOKBEDEK; i++)
		{
			vector.y += CMEGDKFJNDL.get_Item(i).JNMGEKPDOCF;
		}
		float num = IIHFENCJAGM.DPBGPKPCBOL(AGFOOEIJDHF, EBIMMICBLBA, NEOOPPGEANC, CMEGDKFJNDL.get_Item((int)LCPDOKBEDEK).MDLJCPCEJCM, 0f);
		if (MDLJCPCEJCM + DIPEKABGOGE + num > NEOOPPGEANC)
		{
			LCPDOKBEDEK++;
			MDLJCPCEJCM = PGKEACMEAMM;
		}
		else
		{
			MDLJCPCEJCM += DIPEKABGOGE;
		}
		if (OOFPKAHMBLL)
		{
			LCPDOKBEDEK++;
			MDLJCPCEJCM = PGKEACMEAMM;
		}
	}

	public override float IBBEGEDOOMP()
	{
		return DIPEKABGOGE;
	}

	protected override void MOFPHGPGKND()
	{
		DIPEKABGOGE = 0f;
	}
}
