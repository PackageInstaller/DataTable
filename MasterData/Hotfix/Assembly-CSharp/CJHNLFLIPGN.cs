using UnityEngine;
using WXB;

public class CJHNLFLIPGN : GOAMCDGJHPO
{
	public Cartoon LMFONGIMFON;

	public override float IBBEGEDOOMP()
	{
		return (int)(FGCMPAFPBJP + LMFONGIMFON.space);
	}

	protected override void HLFEFAIDBKF(DFFIGFFNPIC MFEGNJHOFCM, NIHBKMJAKPI ODKPJDPIGOE, Rect ODKMBEEDKME)
	{
		float space = LMFONGIMFON.space;
		ODKMBEEDKME.x += space / 2f;
		ODKMBEEDKME.width -= space;
		MFEGNJHOFCM.MAKPCMNIJIN(ODKPJDPIGOE, this, LMFONGIMFON, ODKMBEEDKME);
	}

	protected override void MOFPHGPGKND()
	{
		LMFONGIMFON = null;
	}
}
