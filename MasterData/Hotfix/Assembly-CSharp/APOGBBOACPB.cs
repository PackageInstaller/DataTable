using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class APOGBBOACPB
{
	private const int JAIJOLIODAF = 10;

	private Transform AEJIEAJPGNL;

	private Text PGHOEFJNFAA;

	private Text ACNJMPGLMOL;

	private Text BKMIFDNBOEO;

	private Transform EMKEFNHDHLD;

	private Text PDFMLOAFJOJ;

	private Transform BPICJPFPLFK;

	private Text DIGAMIBOCFI;

	private Image ILKAFMANABD;

	private Transform POMMJLKJHKC;

	private Transform GFNAKOGCIIP;

	private Text BNLKODAFIDE;

	private CMNMBFLLOEL JHIAHFJGNNL;

	private List<OIEDKJFJBHO> EJBNFINMDFE = new List<OIEDKJFJBHO>();

	private bool DLDOFAFOKGD;

	private const string DBFLKEFEJJL = "#00a0e933";

	private const string CPAEBIFPDIO = "#c9c8ce33";

	private const string PNFEDLPOMGH = "#ffffff";

	private const string CHBOJMNNJCI = "#ff5e41";

	public void ONFDJIIIIEF(bool IDJOLHPECMD, EKCFANBOHEA FGKOBABLIJG = null, bool GJNONNLBMBE = false, bool HFHBKAIPEHN = true)
	{
		if (FGKOBABLIJG == null || FGKOBABLIJG.BFNMHCFDELN == BOKGBPANEEH.Destruction)
		{
			IDJOLHPECMD = false;
		}
		if (JHIAHFJGNNL == null)
		{
			JHIAHFJGNNL = new CMNMBFLLOEL(AEJIEAJPGNL.gameObject, BNNFHJFCMOF: false);
		}
		if (IDJOLHPECMD)
		{
			JHIAHFJGNNL.FJCKNDEFDKB(HFHBKAIPEHN);
		}
		else
		{
			JHIAHFJGNNL.AKPGFBCHOBE(GJNONNLBMBE);
		}
		DLDOFAFOKGD = IDJOLHPECMD;
		if (FGKOBABLIJG == null)
		{
			return;
		}
		AFHHPBFIOKF aFHHPBFIOKF = FGKOBABLIJG.DMLAAAJAFLL;
		PGHOEFJNFAA.text = JPKBLHJDOAI.MEKONCAOKFG(aFHHPBFIOKF.DLMMEJEBGMA);
		ACNJMPGLMOL.text = JPKBLHJDOAI.MEKONCAOKFG(aFHHPBFIOKF.LAPMFNNLGFA);
		BKMIFDNBOEO.text = JPKBLHJDOAI.MEKONCAOKFG(aFHHPBFIOKF.LLHABEEEIJO);
		int num = FGKOBABLIJG.DEEMCNEINFB / 10;
		int[] array = CICBDNJLIBA.KPHHGDBFBEB(FGKOBABLIJG.DMLAAAJAFLL.EOLHMBDOALG);
		int num2 = array[0];
		if (array.Length > 1 && FGKOBABLIJG.DMLAAAJAFLL.OKLNDPPIPMO.Length > 1 && FGKOBABLIJG.DEEMCNEINFB == FGKOBABLIJG.DMLAAAJAFLL.OKLNDPPIPMO[1])
		{
			num2 = array[1];
		}
		BPICJPFPLFK.gameObject.SetActive(num2 != 0);
		switch (num2)
		{
		case 1:
		{
			ColorUtility.TryParseHtmlString("#c9c8ce33", out var color2);
			ILKAFMANABD.color = color2;
			break;
		}
		case 2:
		{
			ColorUtility.TryParseHtmlString("#00a0e933", out var color);
			ILKAFMANABD.color = color;
			break;
		}
		}
		DIGAMIBOCFI.text = $"{num.ToString()}%";
		uint num3 = FGKOBABLIJG.DMLAAAJAFLL.MDAPKAJNEAM;
		bool flag = FGKOBABLIJG.JALEOFCGLJO && num3 < 99 && FGKOBABLIJG.MDAPKAJNEAM != 0;
		POMMJLKJHKC.gameObject.SetActive(flag);
		if (flag)
		{
			uint num4 = ((num3 > 10) ? 10u : num3);
			for (int i = 0; i < num4; i++)
			{
				OIEDKJFJBHO oIEDKJFJBHO = IFEEIEHIMGI(i);
				oIEDKJFJBHO.FPNPPHIPMGF(IDJOLHPECMD: true);
				oIEDKJFJBHO.GFLBMHNJPDB(FGKOBABLIJG.MDAPKAJNEAM > i);
				oIEDKJFJBHO.PIPIMDCEPHC(i == 0 && FGKOBABLIJG.MDAPKAJNEAM == 1);
			}
			BNLKODAFIDE.text = FGKOBABLIJG.MDAPKAJNEAM.ToString();
			if (FGKOBABLIJG.MDAPKAJNEAM == 1)
			{
				ColorUtility.TryParseHtmlString("#ff5e41", out var color3);
				BNLKODAFIDE.color = color3;
			}
			else
			{
				ColorUtility.TryParseHtmlString("#ffffff", out var color4);
				BNLKODAFIDE.color = color4;
			}
		}
	}

	public void ONFDJIIIIEF(bool IDJOLHPECMD, bool GJNONNLBMBE = false, bool HFHBKAIPEHN = true)
	{
		if (JHIAHFJGNNL == null)
		{
			JHIAHFJGNNL = new CMNMBFLLOEL(AEJIEAJPGNL.gameObject, BNNFHJFCMOF: false);
		}
		if (IDJOLHPECMD && DLDOFAFOKGD)
		{
			JHIAHFJGNNL.FJCKNDEFDKB(HFHBKAIPEHN);
			return;
		}
		JHIAHFJGNNL.AKPGFBCHOBE(GJNONNLBMBE);
		DLDOFAFOKGD = false;
	}

	public APOGBBOACPB(GameObject INHIAHGFODG, Transform NKHNOBNKIEO)
	{
		AEJIEAJPGNL = Object.Instantiate(INHIAHGFODG, NKHNOBNKIEO, worldPositionStays: false).transform;
		LuaBindingNew component = AEJIEAJPGNL.GetComponent<LuaBindingNew>();
		PGHOEFJNFAA = component.GMBACJEEACH<Text>("mText_Name");
		ACNJMPGLMOL = component.GMBACJEEACH<Text>("mText_Des");
		BKMIFDNBOEO = component.GMBACJEEACH<Text>("mText_Type");
		BPICJPFPLFK = component.GMBACJEEACH<Transform>("mCoverReduceNum");
		DIGAMIBOCFI = component.GMBACJEEACH<Text>("mText_CoverReduceNum");
		ILKAFMANABD = component.GMBACJEEACH<Image>("mCoverReducBg");
		POMMJLKJHKC = component.GMBACJEEACH<Transform>("mCoverDurable");
		GFNAKOGCIIP = component.GMBACJEEACH<Transform>("mCoverDurableItem");
		BNLKODAFIDE = component.GMBACJEEACH<Text>("mCoverDurableText");
		AEJIEAJPGNL.gameObject.SetActive(value: false);
		BPICJPFPLFK.gameObject.SetActive(value: false);
	}

	public OIEDKJFJBHO IFEEIEHIMGI(int JFDBEBMJNEE)
	{
		if (EJBNFINMDFE.Count <= JFDBEBMJNEE)
		{
			GameObject gameObject = null;
			gameObject = ((JFDBEBMJNEE != 0) ? Object.Instantiate(GFNAKOGCIIP.gameObject, GFNAKOGCIIP.parent, worldPositionStays: false) : GFNAKOGCIIP.gameObject);
			OIEDKJFJBHO oIEDKJFJBHO = new OIEDKJFJBHO(gameObject);
			EJBNFINMDFE.Add(oIEDKJFJBHO);
			return oIEDKJFJBHO;
		}
		return EJBNFINMDFE.get_Item(JFDBEBMJNEE);
	}
}
