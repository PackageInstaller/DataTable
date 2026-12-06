using UnityEngine;
using UnityEngine.UI;

public class NLJBOOFEOFO : DBOOHNKJMPC
{
	public Text ACFOOOIEFCO;

	public Image CCPLPOLKEIL;

	public CanvasGroup KPBFJPDCEGC;

	public override void BECGLGNGOJH()
	{
		ACFOOOIEFCO = GLBFMEOGCKC.Find("Content/GrpText/Text_Hint").GetComponent<Text>();
		CCPLPOLKEIL = GLBFMEOGCKC.Find("Content/GrpBg/ImgBg").GetComponent<Image>();
		KPBFJPDCEGC = GLBFMEOGCKC.Find("Content").GetComponent<CanvasGroup>();
	}

	public NLJBOOFEOFO(GameObject JNGEDDIBDCA)
		: base(JNGEDDIBDCA)
	{
	}

	public override void GCOIBHGFMOC()
	{
		ACFOOOIEFCO = null;
	}
}
