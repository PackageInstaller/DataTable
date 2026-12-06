using UnityEngine;
using UnityEngine.UI;

public class HJPMOGJLPNI : DBOOHNKJMPC
{
	public Text ACFOOOIEFCO;

	public Image CCPLPOLKEIL;

	public CanvasGroup KPBFJPDCEGC;

	public override void BECGLGNGOJH()
	{
		ACFOOOIEFCO = GLBFMEOGCKC.Find("Hint/Text_Hint").GetComponent<Text>();
		CCPLPOLKEIL = GLBFMEOGCKC.Find("BG").GetComponent<Image>();
		KPBFJPDCEGC = GLBFMEOGCKC.gameObject.GetComponent<CanvasGroup>();
	}

	public HJPMOGJLPNI(GameObject JNGEDDIBDCA)
		: base(JNGEDDIBDCA)
	{
	}

	public override void GCOIBHGFMOC()
	{
		ACFOOOIEFCO = null;
	}
}
