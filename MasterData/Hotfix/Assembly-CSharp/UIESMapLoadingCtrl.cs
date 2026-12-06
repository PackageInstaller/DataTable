using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class UIESMapLoadingCtrl : MonoBehaviour
{
	private LuaBindingNew EBPOFLJGDIC;

	private Text LLAAHDHCEPA;

	private Text JNIFLDMOINM;

	private Image GBPKIOJKBPO;

	private Slider CIGGFMFNPDC;

	private Image AIAAIEDJJII;

	private Text NJMNEIFLHJH;

	private Image MFCKFJOLPDG;

	private Text AEAEMNGPIFA;

	private TextImgColorList OLBHGFFEKIM;

	private RectTransform BOKLFFDBHHH;

	public void FAGHHFMMNLH()
	{
	}

	public void CFFPNCMJJOG(string JNKJGPLPKNN)
	{
		JNIFLDMOINM.text = JNKJGPLPKNN;
	}

	public void LIGIOGOIGHA(string NDLPGCBHKBJ)
	{
		Sprite sprite = APCFNMEIDEM.FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/ES/Loading/" + NDLPGCBHKBJ + ".png");
		GBPKIOJKBPO.sprite = sprite;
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

	private void OnDestroy()
	{
	}

	private void Awake()
	{
		if (EBPOFLJGDIC == null)
		{
			EBPOFLJGDIC = GetComponent<LuaBindingNew>();
			LLAAHDHCEPA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Map");
			JNIFLDMOINM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Description");
			GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
			CIGGFMFNPDC = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_Progress");
			AIAAIEDJJII = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Weather");
			NJMNEIFLHJH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Weather");
			MFCKFJOLPDG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Time");
			AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
			OLBHGFFEKIM = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mColor_Time");
			BOKLFFDBHHH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Weather");
		}
	}

	public void FBLDJAEJGLP(bool ECACABAAFDJ)
	{
		BOKLFFDBHHH.KJKHOEOBEPE(ECACABAAFDJ);
	}

	public void HEIOIBOCHLK()
	{
	}

	public UIESMapLoadingCtrl()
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

	public void PHAPPIBPKED(int CJKIMHCCNEJ)
	{
		CIGGFMFNPDC.value = (float)CJKIMHCCNEJ / 100f;
	}

	public void OGGCIBGBFGL(string FGEANDDHBBM)
	{
		LLAAHDHCEPA.text = FGEANDDHBBM;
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
}
