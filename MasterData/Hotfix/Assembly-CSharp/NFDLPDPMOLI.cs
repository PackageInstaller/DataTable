using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NFDLPDPMOLI : DBOOHNKJMPC
{
	public Text ACHMCPDFFNM;

	public Text JNIFLDMOINM;

	public Image GCLAMIDCKEG;

	public Image KDCJNDIPCAP;

	public CanvasGroup KPBFJPDCEGC;

	public override void BECGLGNGOJH()
	{
		LuaBindingNew component = GLBFMEOGCKC.GetComponent<LuaBindingNew>();
		if (component != null)
		{
			ACHMCPDFFNM = component.JOKJKBCBJAG("mText_Title") as Text;
			JNIFLDMOINM = component.JOKJKBCBJAG("mText_Description") as Text;
			GCLAMIDCKEG = component.JOKJKBCBJAG("mImg_Icon") as Image;
			KDCJNDIPCAP = component.JOKJKBCBJAG("mImg_ChallengeIcon") as Image;
			KPBFJPDCEGC = GLBFMEOGCKC.GetComponent<CanvasGroup>();
		}
	}

	public NFDLPDPMOLI(GameObject JNGEDDIBDCA)
		: base(JNGEDDIBDCA)
	{
	}

	public override void GCOIBHGFMOC()
	{
	}
}
