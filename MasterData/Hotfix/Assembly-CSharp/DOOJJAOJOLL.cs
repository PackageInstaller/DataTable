using UnityEngine;
using UnityEngine.UI;

public class DOOJJAOJOLL : DBOOHNKJMPC
{
	public Text NLCCEKKHLGG;

	public Text OCLMFJOKEPM;

	public Text CFDCBJEOLOM;

	public CanvasGroup KPBFJPDCEGC;

	public override void GCOIBHGFMOC()
	{
		NLCCEKKHLGG = null;
		OCLMFJOKEPM = null;
		CFDCBJEOLOM = null;
	}

	public DOOJJAOJOLL(GameObject JNGEDDIBDCA)
		: base(JNGEDDIBDCA)
	{
	}

	public override void BECGLGNGOJH()
	{
		NLCCEKKHLGG = GLBFMEOGCKC.Find("UI_Info/Text_Type").GetComponent<Text>();
		OCLMFJOKEPM = GLBFMEOGCKC.Find("UI_Info/Text_TitleName").GetComponent<Text>();
		CFDCBJEOLOM = GLBFMEOGCKC.Find("UI_Info/Text_Description").GetComponent<Text>();
		KPBFJPDCEGC = GLBFMEOGCKC.gameObject.GetComponent<CanvasGroup>();
	}
}
