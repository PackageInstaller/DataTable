using System;
using UnityEngine;

public class EHONBEPNAOA : MFGDPCEMNDN
{
	private KDDAAFEOACL NIOLHFHCENN;

	private int JFDBEBMJNEE;

	public KDDAAFEOACL KDDAAFEOACL => NIOLHFHCENN;

	public int JGHOMMNALCB => JFDBEBMJNEE;

	public EHONBEPNAOA(Transform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
	}

	public void ACJOBJIEFBO()
	{
		if (IIOABMACGMK.parent != null)
		{
			RectTransform component = IIOABMACGMK.GetComponent<RectTransform>();
			RectTransform component2 = IIOABMACGMK.parent.GetComponent<RectTransform>();
			component.anchorMin = component2.anchorMin;
			component.anchorMax = component2.anchorMax;
			component.pivot = component2.pivot;
			component.localPosition = new Vector3(0f, 0f, 0f);
			component.sizeDelta = component2.sizeDelta;
		}
	}

	public override void MACBMMFILFM(EOICOPLMKAL ANLDKKKCABK, Action<EOICOPLMKAL, MFGDPCEMNDN> FAPMMFAGJFE = null, int JFDBEBMJNEE = 0, bool CALJLOFNMCJ = false)
	{
		base.MACBMMFILFM(ANLDKKKCABK, FAPMMFAGJFE, JFDBEBMJNEE, CALJLOFNMCJ);
		if (NIOLHFHCENN == null)
		{
			NIOLHFHCENN = new KDDAAFEOACL();
		}
		NIOLHFHCENN.HFFBNOLPGEK = ANLDKKKCABK;
		NIOLHFHCENN.JGHOMMNALCB = JFDBEBMJNEE;
	}
}
