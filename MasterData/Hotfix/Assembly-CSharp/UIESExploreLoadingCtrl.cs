using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class UIESExploreLoadingCtrl : MonoBehaviour
{
	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text JNIFLDMOINM;

	private SmoothMask EAOJBOJCAGD;

	private Image GBPKIOJKBPO;

	private Image AIAAIEDJJII;

	private Text NJMNEIFLHJH;

	private Image MFCKFJOLPDG;

	private Text AEAEMNGPIFA;

	private TextImgColorList OLBHGFFEKIM;

	private RectTransform BOKLFFDBHHH;

	public void FBLDJAEJGLP(bool ECACABAAFDJ)
	{
		BOKLFFDBHHH.KJKHOEOBEPE(ECACABAAFDJ);
	}

	public void PHAPPIBPKED(int CJKIMHCCNEJ)
	{
		EAOJBOJCAGD.FillAmount = (float)CJKIMHCCNEJ / 100f;
	}

	public void FAGHHFMMNLH()
	{
	}

	public void CAHHANAPPPC(JAHHDNIMOIC AMMODNCBIGI)
	{
		if (AMMODNCBIGI != JAHHDNIMOIC.None)
		{
			NBFHGAPMCPO dataById = LKPKEOCIFAI.OODILOLLFGA.GetDataById((uint)AMMODNCBIGI);
			if (dataById != null)
			{
				AEAEMNGPIFA.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
				Sprite sprite = APCFNMEIDEM.FMDKIMCMDMB(string.Format("{0}/ES/Main/{1}.png", "Assets/_UI/UIRes/Atlas", dataById.HJANMMINPGN));
				MFCKFJOLPDG.sprite = sprite;
				OLBHGFFEKIM.PNEEPLALPDA((int)(AMMODNCBIGI - 1));
			}
		}
	}

	public void OGGCIBGBFGL(string FGEANDDHBBM)
	{
		MDPHBEDHNFI.text = FGEANDDHBBM;
	}

	private void Awake()
	{
		if (EBPOFLJGDIC == null)
		{
			EBPOFLJGDIC = GetComponent<LuaBindingNew>();
			MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
			JNIFLDMOINM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Description");
			EAOJBOJCAGD = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_ImgMask");
			GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
			AIAAIEDJJII = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Weather");
			NJMNEIFLHJH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Weather");
			MFCKFJOLPDG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Time");
			AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
			OLBHGFFEKIM = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mColor_Time");
			BOKLFFDBHHH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Weather");
		}
	}

	public void MKBFFOAHNFM(uint APHNAKNEGED)
	{
		BBEOHKGEHIK dataById = LKPKEOCIFAI.NDGDFFJEIHB.GetDataById(APHNAKNEGED);
		if (dataById != null)
		{
			NJMNEIFLHJH.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			Sprite sprite = APCFNMEIDEM.EBHDBNMGPPG(dataById.HJANMMINPGN);
			AIAAIEDJJII.sprite = sprite;
		}
	}

	public void LIGIOGOIGHA(string NDLPGCBHKBJ)
	{
		Sprite sprite = APCFNMEIDEM.FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/ES/Loading/" + NDLPGCBHKBJ + ".png");
		GBPKIOJKBPO.sprite = sprite;
	}

	public void HEIOIBOCHLK()
	{
	}

	public void CFFPNCMJJOG(string JNKJGPLPKNN)
	{
		JNIFLDMOINM.text = JNKJGPLPKNN;
	}

	public UIESExploreLoadingCtrl()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void OnDestroy()
	{
	}
}
