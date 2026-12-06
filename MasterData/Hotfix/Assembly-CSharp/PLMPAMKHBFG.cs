using UnityEngine;

public class PLMPAMKHBFG
{
	public Canvas HIGLIEHAPOC;

	public Canvas EDINKGFILPO;

	public Canvas DMIFKAKOGJJ;

	public CanvasGroup LNGNJFFNFCM;

	public CanvasGroup BPCBNKJCJPE;

	public GameObject CLAPEIJOKBD;

	public void HHJGCIHPNNN(GameObject DPIANJJDGGG, GameObject EMJOKOBEKCO)
	{
		DPIANJJDGGG.name = "UITransitionBlackBg";
		EMJOKOBEKCO.name = "EnhanceBlackBg";
		EDINKGFILPO = DPIANJJDGGG.GetComponent<Canvas>();
		DMIFKAKOGJJ = EMJOKOBEKCO.GetComponent<Canvas>();
		LNGNJFFNFCM = DPIANJJDGGG.GetComponent<CanvasGroup>();
		if (LNGNJFFNFCM != null)
		{
			LNGNJFFNFCM.alpha = 0f;
		}
		BPCBNKJCJPE = EMJOKOBEKCO.GetComponent<CanvasGroup>();
		if (BPCBNKJCJPE != null)
		{
			BPCBNKJCJPE.alpha = 0f;
		}
		Transform transform = EMJOKOBEKCO.transform.Find("Mask");
		if (transform != null)
		{
			CLAPEIJOKBD = transform.gameObject;
			transform.GGIKAPJFCNL<GFGamepadGuideMask>();
			CLAPEIJOKBD.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public PLMPAMKHBFG(GameObject JGOMHHKNFFK, GameObject DPIANJJDGGG, GameObject BPCBNKJCJPE)
	{
		HIGLIEHAPOC = JGOMHHKNFFK.GetComponent<Canvas>();
		if (DPIANJJDGGG != null && BPCBNKJCJPE != null)
		{
			HHJGCIHPNNN(DPIANJJDGGG, BPCBNKJCJPE);
		}
	}
}
