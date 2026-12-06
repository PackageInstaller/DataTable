using UnityEngine;
using UnityEngine.UI;

public class GGDIOMEJIGM : DBOOHNKJMPC
{
	public Text ACFOOOIEFCO;

	public Image CCPLPOLKEIL;

	public CanvasGroup KPBFJPDCEGC;

	public GGDIOMEJIGM(GameObject JNGEDDIBDCA)
		: base(JNGEDDIBDCA)
	{
	}

	public override void GCOIBHGFMOC()
	{
		ACFOOOIEFCO = null;
	}

	public override void BECGLGNGOJH()
	{
		ACFOOOIEFCO = GLBFMEOGCKC.Find("Hint/Text_Hint").GetComponent<Text>();
		CCPLPOLKEIL = GLBFMEOGCKC.Find("BG").GetComponent<Image>();
		KPBFJPDCEGC = GLBFMEOGCKC.gameObject.GetComponent<CanvasGroup>();
	}
}
