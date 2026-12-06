using UnityEngine;
using UnityEngine.UI;

public class OMKFENECGAL : DBOOHNKJMPC
{
	public Text ACFOOOIEFCO;

	public Image CCPLPOLKEIL;

	public CanvasGroup KPBFJPDCEGC;

	public override void BECGLGNGOJH()
	{
		ACFOOOIEFCO = GLBFMEOGCKC.Find("Root/Text")?.GetComponent<Text>();
		if (ACFOOOIEFCO == null)
		{
			ACFOOOIEFCO = GLBFMEOGCKC.Find("Root/GrpContent/GrpTip/Text_Tip")?.GetComponent<Text>();
		}
		CCPLPOLKEIL = GLBFMEOGCKC.Find("Root/GrpBg/ImgBg")?.GetComponent<Image>();
		KPBFJPDCEGC = GLBFMEOGCKC.Find("Root")?.GetComponent<CanvasGroup>();
	}

	public OMKFENECGAL(GameObject JNGEDDIBDCA)
		: base(JNGEDDIBDCA)
	{
	}

	public override void GCOIBHGFMOC()
	{
		ACFOOOIEFCO = null;
	}
}
