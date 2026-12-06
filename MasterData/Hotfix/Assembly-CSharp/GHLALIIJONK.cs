using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public abstract class GHLALIIJONK<T> : DJDGEINABAM where T : Enum
{
	private Action<T> JGGNGDGIOIG;

	private T LECBKDJAJDK;

	public void BGCCBOIPMOM(Action<T> GOLPOACKKBB)
	{
		JGGNGDGIOIG = GOLPOACKKBB;
	}

	public GHLALIIJONK(Transform IIHMKDNGOAA, T IEILGMKCPBD)
		: base(IIHMKDNGOAA)
	{
		LECBKDJAJDK = IEILGMKCPBD;
		MJLOJFKOEED.text = HOMJKCMHFCE.OEFJKLGKDEC(ECHJLEGGMKC(IEILGMKCPBD));
		JBELKOJLNIH.sprite = BLGLGDDFLGF(IEILGMKCPBD);
		MHCKECCEIAH.DCCGIKDBLPO(CMKFLNLEABM).onClick = (GameObject BPNAMLNEDMJ) =>
		{
			NFEEAAAFCMB(BPNAMLNEDMJ);
		};
	}

	[CompilerGenerated]
	private void NBGKNHHJAGP(GameObject BPNAMLNEDMJ)
	{
		NFEEAAAFCMB(BPNAMLNEDMJ);
	}

	public void PAGMLGLCHCP(bool JMIBAFKJDJF)
	{
		CMKFLNLEABM.interactable = JMIBAFKJDJF;
	}

	public abstract int ECHJLEGGMKC(T IEILGMKCPBD);

	public abstract Sprite BLGLGDDFLGF(T IEILGMKCPBD);

	public void NFEEAAAFCMB(GameObject ILBHDFODPJI)
	{
		JGGNGDGIOIG?.Invoke(LECBKDJAJDK);
	}
}
