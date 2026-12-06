using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HCJCAJMKKGB : EAPMCHGOPJO
{
	private Image OKCLNDOCLFE;

	public HCJCAJMKKGB(Transform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
	}

	public void EGLJGOFGGEE(string HOLIGFLIEDK)
	{
		if (!OKCLNDOCLFE)
		{
			OKCLNDOCLFE = JKGCGJEILDL.GetComponent<LuaBindingNew>().GMBACJEEACH<Image>("mImg_Pic");
		}
		OKCLNDOCLFE.sprite = APCFNMEIDEM.FMDKIMCMDMB(HOLIGFLIEDK + ".png");
	}
}
