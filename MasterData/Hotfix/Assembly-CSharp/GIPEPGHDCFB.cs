using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GIPEPGHDCFB
{
	private Image GCLAMIDCKEG;

	private Text DCLHIBHKHKB;

	public void FEFCMDCNIAL(string LOFOELMBDBM, string HJANMMINPGN)
	{
		DCLHIBHKHKB.text = LOFOELMBDBM;
		if (string.IsNullOrEmpty(HJANMMINPGN))
		{
			GCLAMIDCKEG.gameObject.SetActive(value: false);
			return;
		}
		GCLAMIDCKEG.gameObject.SetActive(value: true);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.INFDKHBCLGO(HJANMMINPGN);
	}

	public void ACDCGNKIMBO(uint DLLNHEHNJLO)
	{
		JCJHBMKBKMJ dataById = LKPKEOCIFAI.OLCGBJHKGPO.GetDataById(DLLNHEHNJLO);
		if (dataById != null)
		{
			FEFCMDCNIAL(dataById.HFPBKKEMBMI.EFBNCCHMFCE, dataById.HJANMMINPGN);
		}
	}

	public void EENGBLGJKBB(uint DLLNHEHNJLO)
	{
		ELKMHGBIGDD dataById = LKPKEOCIFAI.LBOIHEKPNBC.GetDataById(DLLNHEHNJLO);
		if (dataById != null)
		{
			FEFCMDCNIAL(dataById.HFPBKKEMBMI.EFBNCCHMFCE, dataById.HJANMMINPGN);
		}
	}

	public void OBANEGIAPJH(uint CNHOCHNLFNM)
	{
		PNLFMPHBADK dataById = LKPKEOCIFAI.DACEGIKHFLO.GetDataById(CNHOCHNLFNM);
		if (dataById != null)
		{
			FEFCMDCNIAL(dataById.LOFOELMBDBM.EFBNCCHMFCE, dataById.HJANMMINPGN);
		}
	}

	public GIPEPGHDCFB(Transform IIHMKDNGOAA)
	{
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = component.GMBACJEEACH<Image>("mImg_Icon");
		DCLHIBHKHKB = component.GMBACJEEACH<Text>("mText_Name");
	}

	public void JJFFPDMIJKH(uint CNHOCHNLFNM, uint PLBJLNMMDCI)
	{
		EBKDDIEBKNH dataById = LKPKEOCIFAI.JFAJFNOCONN.GetDataById(CNHOCHNLFNM);
		if (dataById != null)
		{
			FEFCMDCNIAL($"+{PLBJLNMMDCI}", dataById.DBCFOPGIJNN);
		}
	}
}
