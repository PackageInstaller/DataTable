using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OJGKOCIAEIO : DBOOHNKJMPC
{
	public Text ACHMCPDFFNM;

	public Text JNIFLDMOINM;

	public Image HIFLHOMCCEK;

	public Image MFAHPGLGMLI;

	public CanvasGroup KPBFJPDCEGC;

	public OJGKOCIAEIO(GameObject JNGEDDIBDCA)
		: base(JNGEDDIBDCA)
	{
	}

	public override void GCOIBHGFMOC()
	{
	}

	public override void BECGLGNGOJH()
	{
		LuaBindingNew component = GLBFMEOGCKC.GetComponent<LuaBindingNew>();
		if (component != null)
		{
			HIFLHOMCCEK = component.JOKJKBCBJAG("mImg_Mail") as Image;
			MFAHPGLGMLI = component.JOKJKBCBJAG("mImg_Sign") as Image;
			ACHMCPDFFNM = component.JOKJKBCBJAG("mText_Tittle") as Text;
			JNIFLDMOINM = component.JOKJKBCBJAG("mText_Description") as Text;
			KPBFJPDCEGC = GLBFMEOGCKC.GetComponent<CanvasGroup>();
		}
	}
}
