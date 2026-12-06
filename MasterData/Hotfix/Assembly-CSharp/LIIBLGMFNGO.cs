using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LIIBLGMFNGO
{
	private Image ECECOEHKFPN;

	private Text CCLNEGHMPOF;

	public LIIBLGMFNGO(Transform IIHMKDNGOAA, uint DLLNHEHNJLO)
	{
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CCLNEGHMPOF = component.GMBACJEEACH<Text>("mText_Name");
		ECECOEHKFPN = component.GMBACJEEACH<Image>("mImg_Bg");
		HCOKJAMAEON dataById = LKPKEOCIFAI.ADJPMAEFCKE.GetDataById(DLLNHEHNJLO);
		if (dataById != null)
		{
			CCLNEGHMPOF.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			ColorUtility.TryParseHtmlString("#495f6733", out var color);
			ECECOEHKFPN.color = color;
		}
	}
}
