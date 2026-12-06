using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DBFGHKKFHPP
{
	private Image GCLAMIDCKEG;

	private Image CLLLKFHNCLH;

	private Text BALPIFAECBK;

	private Text LJEBMNKIGFO;

	public void PKBKGFGNFBL(Sprite HJANMMINPGN, string BFMLOLHOLPC, string IMBDBDFDNLH, uint PAPJDGEPNMB = 0u)
	{
		GCLAMIDCKEG.gameObject.SetActive(PAPJDGEPNMB == 0);
		CLLLKFHNCLH?.gameObject.SetActive(PAPJDGEPNMB == 1);
		if (PAPJDGEPNMB == 1 && CLLLKFHNCLH != null)
		{
			CLLLKFHNCLH.sprite = HJANMMINPGN;
		}
		else
		{
			GCLAMIDCKEG.sprite = HJANMMINPGN;
		}
		BALPIFAECBK.text = BFMLOLHOLPC;
		LJEBMNKIGFO.text = IMBDBDFDNLH;
	}

	public DBFGHKKFHPP(Transform IIHMKDNGOAA)
	{
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = component.GMBACJEEACH<Image>("mImg_Icon");
		CLLLKFHNCLH = component.GMBACJEEACH<Image>("mImg_IconL");
		BALPIFAECBK = component.GMBACJEEACH<Text>("mText_Des");
		LJEBMNKIGFO = component.GMBACJEEACH<Text>("mText_Value");
	}
}
