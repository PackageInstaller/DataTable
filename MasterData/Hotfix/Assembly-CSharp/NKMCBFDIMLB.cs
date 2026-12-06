using DarKov.UI;
using UnityEngine;

public sealed class NKMCBFDIMLB
{
	private readonly Transform[] CNJDCABBDGD;

	private CanvasGroup[] MGFIMFLFFCK;

	private bool OCNCPJMNMDM;

	private bool KIKBJOHNMKL;

	public NKMCBFDIMLB(Transform[] AKPDMDMOEBL)
	{
		CNJDCABBDGD = AKPDMDMOEBL;
	}

	public void COLDJCAAFOG()
	{
		if (!DarKovCursor.OFLINBOAMAL)
		{
			return;
		}
		if (MGFIMFLFFCK == null)
		{
			if (CNJDCABBDGD == null)
			{
				return;
			}
			MGFIMFLFFCK = new CanvasGroup[CNJDCABBDGD.Length];
			for (int i = 0; i < CNJDCABBDGD.Length; i++)
			{
				Transform transform = CNJDCABBDGD[i];
				if (!(transform == null))
				{
					CanvasGroup canvasGroup = transform.GetComponent<CanvasGroup>();
					if (canvasGroup == null)
					{
						canvasGroup = transform.gameObject.AddComponent<CanvasGroup>();
					}
					MGFIMFLFFCK[i] = canvasGroup;
				}
			}
		}
		bool flag = DarKovCursor.NFPCBJLKFBL;
		if (OCNCPJMNMDM && flag == KIKBJOHNMKL)
		{
			return;
		}
		for (int j = 0; j < MGFIMFLFFCK.Length; j++)
		{
			if (MGFIMFLFFCK[j] != null)
			{
				MGFIMFLFFCK[j].blocksRaycasts = flag;
			}
		}
		KIKBJOHNMKL = flag;
		OCNCPJMNMDM = true;
	}
}
