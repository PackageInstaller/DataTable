using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GBLIPHPIKOP : DBOOHNKJMPC
{
	public Text ACFOOOIEFCO;

	public Image GBPKIOJKBPO;

	public Image LMOJAIEHJMC;

	public GBLIPHPIKOP(GameObject JNGEDDIBDCA)
		: base(JNGEDDIBDCA)
	{
	}

	public override void BECGLGNGOJH()
	{
		LuaBindingNew component = GLBFMEOGCKC.GetComponent<LuaBindingNew>();
		ACFOOOIEFCO = component.GMBACJEEACH<Text>("mText_Name");
		GBPKIOJKBPO = component.GMBACJEEACH<Image>("mImg_Bg");
		LMOJAIEHJMC = component.GMBACJEEACH<Image>("mImg_ImgIcon");
	}

	public override void GCOIBHGFMOC()
	{
		ACFOOOIEFCO = null;
	}
}
