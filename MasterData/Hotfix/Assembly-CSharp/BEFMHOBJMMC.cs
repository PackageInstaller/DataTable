using GF2.Data;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BEFMHOBJMMC
{
	private DOJMNCEFIOO AHIJDPKOADO;

	private int IMBDBDFDNLH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private Component ABDALNLHEPI;

	private RectTransform KOHKHIFGGOE;

	private Image GCLAMIDCKEG;

	public void PKBKGFGNFBL(DOJMNCEFIOO DMLAAAJAFLL, int IMBDBDFDNLH, uint BHEFEOACDDB)
	{
		AHIJDPKOADO = DMLAAAJAFLL;
		this.IMBDBDFDNLH = IMBDBDFDNLH;
		DCLHIBHKHKB.text = DMLAAAJAFLL.JNBNDPLPCHO.EFBNCCHMFCE;
		GCLAMIDCKEG.sprite = APCFNMEIDEM.LJKFCBPIPDA(AHIJDPKOADO.HJANMMINPGN);
		DevelopProperty developProperty = DMLAAAJAFLL.MGAHHAMNLIM.FGGNFGFHFCG();
		if (developProperty == DevelopProperty.Hit)
		{
			IMBDBDFDNLH += 1000;
		}
		switch (developProperty)
		{
		case DevelopProperty.MaxShieldHp:
		case DevelopProperty.ShieldHp:
		{
			NDKKJGECHNN dataById = LKPKEOCIFAI.NNEBDJDAEGM.GetDataById(BHEFEOACDDB);
			DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
			GCLAMIDCKEG.sprite = APCFNMEIDEM.LJKFCBPIPDA(dataById.HJANMMINPGN);
			if (IMBDBDFDNLH == 0)
			{
				IIOABMACGMK.gameObject.SetActive(value: false);
			}
			break;
		}
		case DevelopProperty.MaxAp:
			ALECGJNLLNK.text = Mathf.Floor(IMBDBDFDNLH / 100).ToString();
			break;
		default:
			if (IMBDBDFDNLH >= 1000000)
			{
				ALECGJNLLNK.text = "?";
			}
			else
			{
				ALECGJNLLNK.text = ((AHIJDPKOADO.PEHPKKFOKGN == 1) ? IMBDBDFDNLH.ToString() : (((float)IMBDBDFDNLH * 0.1f).ToString("F1") + "%"));
			}
			break;
		}
		ACICCCDGLIF(HAGLNLAFGNA: false);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public BEFMHOBJMMC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_Empty");
		KOHKHIFGGOE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Full");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	public void MHEEICBDOEE()
	{
	}

	public void ACICCCDGLIF(bool HAGLNLAFGNA)
	{
		if (ABDALNLHEPI != null)
		{
			ABDALNLHEPI.gameObject.SetActive(HAGLNLAFGNA);
		}
		if (KOHKHIFGGOE != null)
		{
			KOHKHIFGGOE.gameObject.SetActive(!HAGLNLAFGNA);
		}
		IIOABMACGMK.KJKHOEOBEPE(!HAGLNLAFGNA);
	}
}
