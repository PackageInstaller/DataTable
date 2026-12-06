using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EEHABJAEJKH
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform HKBGGDMJFKF;

	private Text IANABMABCJD;

	private Text GJDCICPAIFF;

	private Image GCLAMIDCKEG;

	public EEHABJAEJKH(Transform NMMILDIJDLE)
	{
		string oICLNGFHCKK = "StoreExchange/Btn_StoreSkinItem.prefab";
		GameObject gameObject = Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(oICLNGFHCKK, MOAEJIFDJCF: false), NMMILDIJDLE);
		MHCKECCEIAH.CDGBJPIFIIN(gameObject.gameObject, NMMILDIJDLE.gameObject);
		CABFAEFNFJI(gameObject.transform);
	}

	public void KHIIEJHFING()
	{
		HKBGGDMJFKF.gameObject.SetActive(value: true);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HKBGGDMJFKF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNow");
		IANABMABCJD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BuyNum");
		GJDCICPAIFF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Price");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
		IIOABMACGMK = null;
	}

	public void PKBKGFGNFBL(DJAEJHDJLKL DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.LIHGKBDLEJN == DMLAAAJAFLL.OILCAEAKEGO)
		{
			IANABMABCJD.text = DMLAAAJAFLL.OILCAEAKEGO.ToString();
		}
		else if (DMLAAAJAFLL.LIHGKBDLEJN != 0)
		{
			IANABMABCJD.text = $"{DMLAAAJAFLL.OILCAEAKEGO}~{DMLAAAJAFLL.LIHGKBDLEJN}";
		}
		else
		{
			IANABMABCJD.text = $"{DMLAAAJAFLL.OILCAEAKEGO}~";
		}
		GJDCICPAIFF.text = DMLAAAJAFLL.LJIKGLFJAPD.ToString();
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(DMLAAAJAFLL.FNPLEGONLHE);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.IDCLFCHCJHK("Icon/Item", oIJFLKHENML.HJANMMINPGN);
		HKBGGDMJFKF.gameObject.SetActive(value: false);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public EEHABJAEJKH(Transform IIHMKDNGOAA, bool HAJIDHAOLJF)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void OGDBCMDNAII()
	{
		HKBGGDMJFKF.gameObject.SetActive(value: false);
	}
}
