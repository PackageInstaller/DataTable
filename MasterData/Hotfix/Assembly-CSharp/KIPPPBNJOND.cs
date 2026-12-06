using UnityEngine;
using UnityEngine.UI;

public class KIPPPBNJOND : DBOOHNKJMPC
{
	public Text ACFOOOIEFCO;

	public Image CCPLPOLKEIL;

	public CanvasGroup KPBFJPDCEGC;

	public KIPPPBNJOND(GameObject JNGEDDIBDCA)
		: base(JNGEDDIBDCA)
	{
	}

	public override void BECGLGNGOJH()
	{
		ACFOOOIEFCO = GLBFMEOGCKC.Find("Root/GrpBg/Text").GetComponent<Text>();
		CCPLPOLKEIL = GLBFMEOGCKC.Find("Root/GrpBg/ImgBg").GetComponent<Image>();
		KPBFJPDCEGC = GLBFMEOGCKC.Find("Root").GetComponent<CanvasGroup>();
	}

	public override void GCOIBHGFMOC()
	{
		ACFOOOIEFCO = null;
	}
}
