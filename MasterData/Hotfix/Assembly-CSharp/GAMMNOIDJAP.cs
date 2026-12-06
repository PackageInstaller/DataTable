using System.Collections.Generic;
using UnityEngine;

public class GAMMNOIDJAP : IIHFENCJAGM
{
	public Rect ODKMBEEDKME;

	private HFMKEFCNACE IFECOKPIPNB;

	public Color DEMILDDLMBN;

	public override float FDHMBFCAHEK()
	{
		return ODKMBEEDKME.height;
	}

	public override void DILPHDJAIMG(float NEOOPPGEANC, DFFIGFFNPIC MFEGNJHOFCM, ref float MDLJCPCEJCM, ref uint LCPDOKBEDEK, List<NIHBKMJAKPI> CMEGDKFJNDL, float AIJEGINEDJP, float FFEENLBCEIF)
	{
		MFEGNJHOFCM.FKDNDABONGI(null, this, IFECOKPIPNB, ODKMBEEDKME);
	}

	public override float IBBEGEDOOMP()
	{
		return ODKMBEEDKME.width;
	}

	public override void IPPLJAEKFGE(ref Vector2 FCAMGODHEKP, List<NIHBKMJAKPI> NMBKOAHJKPN, float NEOOPPGEANC, float MGKACLJINJA)
	{
	}

	protected override void MOFPHGPGKND()
	{
		if (IFECOKPIPNB != null)
		{
			IFECOKPIPNB.EGFHCKOEIMD();
			IFECOKPIPNB = null;
		}
	}

	public void JCDBOJLIDBB(HFMKEFCNACE IFECOKPIPNB)
	{
		this.IFECOKPIPNB = IFECOKPIPNB;
		this.IFECOKPIPNB.DDKJHBAGJNB();
	}
}
