using UnityEngine;
using UnityEngine.UI;

internal static class PEJNMIDKAOO
{
	public static Button JLMICOGNMBA(Transform DJCLBCOFAOF)
	{
		if (DJCLBCOFAOF == null)
		{
			return null;
		}
		Button component = DJCLBCOFAOF.GetComponent<Button>();
		if (component != null)
		{
			return component;
		}
		UIContainer component2 = DJCLBCOFAOF.GetComponent<UIContainer>();
		if (!(component2 != null))
		{
			return DJCLBCOFAOF.GetComponentInChildren<Button>(includeInactive: true);
		}
		return component2.BAELAHFIHKD();
	}

	public static void FCHGPGONDMM(Button IGFOELMFLOP, bool KGLHBNLBMMA)
	{
		if (IGFOELMFLOP == null)
		{
			return;
		}
		Transform transform = IGFOELMFLOP.transform;
		while (transform != null)
		{
			if (transform.GetComponent<UIContainer>() != null)
			{
				transform.gameObject.JMHGAPHAOEO(KGLHBNLBMMA);
				return;
			}
			transform = transform.parent;
		}
		IGFOELMFLOP.gameObject.JMHGAPHAOEO(KGLHBNLBMMA);
	}
}
