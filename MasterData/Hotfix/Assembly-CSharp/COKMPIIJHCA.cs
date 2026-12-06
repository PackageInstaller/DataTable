using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class COKMPIIJHCA
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text IOJBJAMMPDH;

	private Text PGNJGOFEKHH;

	private RectTransform CMKLGAFEKJI;

	private Text CACFOENHGOB;

	private RectTransform ODDAPEMABAE;

	private RectTransform DLABECIBKKA;

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public COKMPIIJHCA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(string EFAOABPGIJN, int NDOBIAFECEO, int MCIBPOANICH, Sprite HJANMMINPGN)
	{
		IOJBJAMMPDH.text = EFAOABPGIJN;
		DLABECIBKKA.EJIOKCJNFOL(HJANMMINPGN != null);
		if (HJANMMINPGN != null)
		{
			GCLAMIDCKEG.sprite = HJANMMINPGN;
		}
		ODDAPEMABAE.EJIOKCJNFOL(JMIBAFKJDJF: true);
		PGNJGOFEKHH.transform.EJIOKCJNFOL(JMIBAFKJDJF: false);
		CMKLGAFEKJI.transform.EJIOKCJNFOL(JMIBAFKJDJF: false);
		if (NDOBIAFECEO >= 0 && MCIBPOANICH >= 0)
		{
			PGNJGOFEKHH.transform.EJIOKCJNFOL(JMIBAFKJDJF: true);
			CMKLGAFEKJI.transform.EJIOKCJNFOL(JMIBAFKJDJF: true);
			PGNJGOFEKHH.text = NDOBIAFECEO.ToString();
			CACFOENHGOB.text = MCIBPOANICH.ToString();
			ColorUtility.TryParseHtmlString("#cddddc", out var color);
			ColorUtility.TryParseHtmlString("#f0af14", out var color2);
			if (MCIBPOANICH > NDOBIAFECEO)
			{
				CACFOENHGOB.color = color2;
			}
			else
			{
				CACFOENHGOB.color = color;
			}
		}
		else if (NDOBIAFECEO >= 0)
		{
			CACFOENHGOB.text = NDOBIAFECEO.ToString();
		}
		else
		{
			ODDAPEMABAE.EJIOKCJNFOL(JMIBAFKJDJF: false);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		IOJBJAMMPDH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Target");
		PGNJGOFEKHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1");
		CMKLGAFEKJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpIcon");
		CACFOENHGOB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num2");
		ODDAPEMABAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNum");
		DLABECIBKKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon");
	}
}
