using UnityEngine;
using UnityEngine.UI;

public class GAPKBNDMEKK : DBOOHNKJMPC
{
	public Text PBGFBAPMADH;

	public Image AANCOIKDHDI;

	public Image JNEKEAPAGPK;

	public Text CJGEEEOCCAC;

	public CanvasGroup KPBFJPDCEGC;

	public override void BECGLGNGOJH()
	{
		PBGFBAPMADH = GLBFMEOGCKC.Find("Title/Text_Title").GetComponent<Text>();
		AANCOIKDHDI = GLBFMEOGCKC.Find("ItemList/Trans_HLayout_ItemList/UICommonItemS/IconMask/Image_Icon").GetComponent<Image>();
		JNEKEAPAGPK = GLBFMEOGCKC.Find("ItemList/Trans_HLayout_ItemList/UICommonItemS/Image_ItemQualityImage").GetComponent<Image>();
		CJGEEEOCCAC = GLBFMEOGCKC.Find("ItemList/Trans_HLayout_ItemList/UICommonItemS/Text_Count").GetComponent<Text>();
		KPBFJPDCEGC = GLBFMEOGCKC.gameObject.GetComponent<CanvasGroup>();
	}

	public GAPKBNDMEKK(GameObject JNGEDDIBDCA)
		: base(JNGEDDIBDCA)
	{
	}
}
