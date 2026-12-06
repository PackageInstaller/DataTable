using UnityEngine;

public class POPEEGIHAAO
{
	public Canvas EDINKGFILPO;

	public CanvasGroup LNGNJFFNFCM;

	public void HHJGCIHPNNN(GameObject DPIANJJDGGG)
	{
		DPIANJJDGGG.name = "UITransitionBlackBg";
		EDINKGFILPO = DPIANJJDGGG.GetComponent<Canvas>();
		LNGNJFFNFCM = DPIANJJDGGG.GetComponent<CanvasGroup>();
		if (LNGNJFFNFCM != null)
		{
			LNGNJFFNFCM.alpha = 0f;
		}
	}

	public POPEEGIHAAO(GameObject DPIANJJDGGG)
	{
		if (DPIANJJDGGG != null)
		{
			HHJGCIHPNNN(DPIANJJDGGG);
		}
	}
}
