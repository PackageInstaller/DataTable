using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RuntimeCharacterTimelineTestTouchControls : MonoBehaviour
{
	private const float IGIAIGDOICC = 84f;

	private const float OCCBKCIPFCC = 240f;

	private const float HJAFCICBANF = 360f;

	private const float EBDHEEBCEKH = 380f;

	private const float AIHFLENPICN = 250f;

	private const float LGIGMPGOMIF = 92f;

	private const float KJEFOKFNCKH = 16f;

	private UIJoystick OGIBJNBIHFC;

	private UILookPad DDHKOJEIAAL;

	private UIHoldButton CCJABNAGBON;

	private UIHoldButton EIKMCLCPKJH;

	private UIHoldButton DJICMLHDLHA;

	private static readonly Vector2 FBGCJBMHAPJ = new Vector2(0f, 0f);

	private static readonly Vector2 OFFJMAPCCOH = new Vector2(1f, 0f);

	public Vector2 FEEJPOONKEC
	{
		get
		{
			if (!(OGIBJNBIHFC != null))
			{
				return Vector2.zero;
			}
			return OGIBJNBIHFC.DNKINNAGKKE;
		}
	}

	public float MKAOHNMNKNB
	{
		get
		{
			float num = 0f;
			if (CCJABNAGBON != null && CCJABNAGBON.FEDDFGHEIIO)
			{
				num++;
			}
			if (EIKMCLCPKJH != null && EIKMCLCPKJH.FEDDFGHEIIO)
			{
				num--;
			}
			return num;
		}
	}

	public bool FGDIBKMDHNC
	{
		get
		{
			if (DJICMLHDLHA != null)
			{
				return DJICMLHDLHA.FEDDFGHEIIO;
			}
			return false;
		}
	}

	private static RectTransform KJAJFHBNGEC(RectTransform NMMILDIJDLE, string LOFOELMBDBM, Vector2 MKONEPKLJCF, Vector2 MICLJJNHJEA)
	{
		return INCEAGNNICF(NMMILDIJDLE, LOFOELMBDBM, new Vector2(0.5f, 0.5f), MKONEPKLJCF, MICLJJNHJEA);
	}

	private static TextMeshProUGUI CPJPBEFALAI(RectTransform NMMILDIJDLE, string EFAOABPGIJN, float KJAICMGBEOB)
	{
		TextMeshProUGUI textMeshProUGUI = GBLIKJEFNMK.PKDAKJPLAOJ(EFAOABPGIJN, NMMILDIJDLE, GFHFGNBNGKC.IIKACOPPOAI, 12);
		textMeshProUGUI.alignment = TextAlignmentOptions.Center;
		textMeshProUGUI.rectTransform.anchorMin = new Vector2(0f, 0f);
		textMeshProUGUI.rectTransform.anchorMax = new Vector2(1f, 0f);
		textMeshProUGUI.rectTransform.pivot = new Vector2(0.5f, 0f);
		textMeshProUGUI.rectTransform.offsetMin = new Vector2(0f, KJAICMGBEOB);
		textMeshProUGUI.rectTransform.offsetMax = new Vector2(0f, KJAICMGBEOB + 20f);
		return textMeshProUGUI;
	}

	private static Image GINGIIIALNF(RectTransform NMMILDIJDLE, string LOFOELMBDBM, Vector2 MKONEPKLJCF, int MICLJJNHJEA, float BHHDHJCMJDG, int DPFPGBEJCDM, Color DEMILDDLMBN, int CCFNJIAIHMB = 1)
	{
		Image image = GBLIKJEFNMK.PJLLCOJNIKA(KJAJFHBNGEC(NMMILDIJDLE, LOFOELMBDBM, MKONEPKLJCF, new Vector2(MICLJJNHJEA, MICLJJNHJEA)), DJIOLGHPPHJ: false);
		image.sprite = ABLHLILHKPO.KGEGCENDDOI(MICLJJNHJEA, Color.white, DPFPGBEJCDM, BHHDHJCMJDG, CCFNJIAIHMB);
		image.color = DEMILDDLMBN;
		return image;
	}

	public static RuntimeCharacterTimelineTestTouchControls LCDPGLOIAGK(RectTransform NMMILDIJDLE)
	{
		GameObject gameObject = new GameObject("TouchControls", typeof(RectTransform))
		{
			layer = NMMILDIJDLE.gameObject.layer
		};
		RectTransform rectTransform = (RectTransform)gameObject.transform;
		rectTransform.SetParent(NMMILDIJDLE, worldPositionStays: false);
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.offsetMin = Vector2.zero;
		rectTransform.offsetMax = Vector2.zero;
		RuntimeCharacterTimelineTestTouchControls runtimeCharacterTimelineTestTouchControls = gameObject.AddComponent<RuntimeCharacterTimelineTestTouchControls>();
		runtimeCharacterTimelineTestTouchControls.OGIBJNBIHFC = LLJPBAINLFH(rectTransform);
		runtimeCharacterTimelineTestTouchControls.DDHKOJEIAAL = EIODDLLIPIJ(rectTransform);
		KCOKFIKDDDF(rectTransform, runtimeCharacterTimelineTestTouchControls);
		return runtimeCharacterTimelineTestTouchControls;
	}

	public Vector2 GNDFFAFILJP()
	{
		if (!(DDHKOJEIAAL != null))
		{
			return Vector2.zero;
		}
		return DDHKOJEIAAL.ICJBOFLFMGL();
	}

	private static UIHoldButton BFDJHBGHKJD(RectTransform IIHMKDNGOAA, string LOFOELMBDBM, string NKBLLIDEIHL, float EIIHPDODKIO, float MDBKKEBHHDJ, float BHHDHJCMJDG, int MHNJEHKAFKO, int IEPMNJFIGIC, bool FPIHFMIBJEI)
	{
		RectTransform rectTransform = OJHOPOOHEPJ(IIHMKDNGOAA, LOFOELMBDBM, OFFJMAPCCOH, new Vector2(0f - EIIHPDODKIO, MDBKKEBHHDJ), new Vector2(92f, 92f));
		float num = 102f;
		Image image = GBLIKJEFNMK.PJLLCOJNIKA(KJAJFHBNGEC(rectTransform, "Rim", Vector2.zero, new Vector2(num, num)), DJIOLGHPPHJ: false);
		image.sprite = ABLHLILHKPO.BLNDDMAJEJN((int)num, Color.white, 2);
		Image image2 = GBLIKJEFNMK.PJLLCOJNIKA(KJAJFHBNGEC(rectTransform, "Bg", Vector2.zero, new Vector2(92f, 92f)));
		image2.sprite = ABLHLILHKPO.JHBOBDGJGDI(92, new Color(1f, 1f, 1f, 0.2f), new Color(1f, 1f, 1f, 0.05f), new Color(1f, 1f, 1f, 0.28f), 2);
		Image hJANMMINPGN = GINGIIIALNF(rectTransform, "Icon", new Vector2(0f, 9f), MHNJEHKAFKO, BHHDHJCMJDG, 5, GFHFGNBNGKC.KKCMCLENCKA, IEPMNJFIGIC);
		TextMeshProUGUI nKBLLIDEIHL = CPJPBEFALAI(rectTransform, NKBLLIDEIHL, 6f);
		UIHoldButton uIHoldButton = rectTransform.gameObject.AddComponent<UIHoldButton>();
		uIHoldButton.LPGHBBNLIFA(image2, image, hJANMMINPGN, nKBLLIDEIHL, FPIHFMIBJEI);
		return uIHoldButton;
	}

	private static UILookPad EIODDLLIPIJ(RectTransform IIHMKDNGOAA)
	{
		Vector2 mDEDNGEPNFM = new Vector2(-274f, 209f);
		float num = 500f;
		GBLIKJEFNMK.PJLLCOJNIKA(OJHOPOOHEPJ(IIHMKDNGOAA, "LookPadGlow", OFFJMAPCCOH, mDEDNGEPNFM, new Vector2(num, 370f)), DJIOLGHPPHJ: false).sprite = ABLHLILHKPO.CMLLHLICJLC((int)num, GFHFGNBNGKC.AKCIBBHEKCC, 2.2f);
		RectTransform rectTransform = OJHOPOOHEPJ(IIHMKDNGOAA, "LookPad", OFFJMAPCCOH, mDEDNGEPNFM, new Vector2(380f, 250f));
		Image jDCOHPIGGPM = GBLIKJEFNMK.MDMKFIGNCGK(rectTransform, GFHFGNBNGKC.FEMCFCCBGDN, GFHFGNBNGKC.KLHFFMJMCON, 28);
		GINGIIIALNF(rectTransform, "LookLeft", new Vector2(-48f, 0f), 44, 180f, 4, GFHFGNBNGKC.KKCMCLENCKA);
		GINGIIIALNF(rectTransform, "LookRight", new Vector2(48f, 0f), 44, 0f, 4, GFHFGNBNGKC.KKCMCLENCKA);
		GINGIIIALNF(rectTransform, "LookUp", new Vector2(0f, 42f), 30, 90f, 3, GFHFGNBNGKC.KPMAHLCJPEO);
		GINGIIIALNF(rectTransform, "LookDown", new Vector2(0f, -42f), 30, -90f, 3, GFHFGNBNGKC.KPMAHLCJPEO);
		CPJPBEFALAI(rectTransform, "视角", 10f);
		UILookPad uILookPad = rectTransform.gameObject.AddComponent<UILookPad>();
		uILookPad.LPGHBBNLIFA(jDCOHPIGGPM);
		return uILookPad;
	}

	public RuntimeCharacterTimelineTestTouchControls()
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

	private static void KCOKFIKDDDF(RectTransform IIHMKDNGOAA, RuntimeCharacterTimelineTestTouchControls LIAAANNOIJF)
	{
		float num = 108f;
		float num2 = 526f;
		float mDBKKEBHHDJ = 209f;
		LIAAANNOIJF.CCJABNAGBON = BFDJHBGHKJD(IIHMKDNGOAA, "Up", "升", num2, mDBKKEBHHDJ, 90f, 40, 1, FPIHFMIBJEI: false);
		LIAAANNOIJF.EIKMCLCPKJH = BFDJHBGHKJD(IIHMKDNGOAA, "Down", "降", num2 + num, mDBKKEBHHDJ, -90f, 40, 1, FPIHFMIBJEI: false);
		LIAAANNOIJF.DJICMLHDLHA = BFDJHBGHKJD(IIHMKDNGOAA, "Boost", "加速", num2 + num * 2f, mDBKKEBHHDJ, 0f, 46, 2, FPIHFMIBJEI: true);
	}

	private static RectTransform OJHOPOOHEPJ(RectTransform NMMILDIJDLE, string LOFOELMBDBM, Vector2 BFJLIJLCNDM, Vector2 MDEDNGEPNFM, Vector2 MICLJJNHJEA)
	{
		return INCEAGNNICF(NMMILDIJDLE, LOFOELMBDBM, BFJLIJLCNDM, MDEDNGEPNFM, MICLJJNHJEA);
	}

	private static UIJoystick LLJPBAINLFH(RectTransform IIHMKDNGOAA)
	{
		Vector2 mDEDNGEPNFM = new Vector2(204f, 204f);
		GBLIKJEFNMK.PJLLCOJNIKA(OJHOPOOHEPJ(IIHMKDNGOAA, "JoystickGlow", FBGCJBMHAPJ, mDEDNGEPNFM, new Vector2(360f, 360f)), DJIOLGHPPHJ: false).sprite = ABLHLILHKPO.CMLLHLICJLC(360, GFHFGNBNGKC.AKCIBBHEKCC, 1.6f);
		float num = 256f;
		Image image = GBLIKJEFNMK.PJLLCOJNIKA(OJHOPOOHEPJ(IIHMKDNGOAA, "JoystickRing", FBGCJBMHAPJ, mDEDNGEPNFM, new Vector2(num, num)), DJIOLGHPPHJ: false);
		image.sprite = ABLHLILHKPO.BLNDDMAJEJN((int)num, GFHFGNBNGKC.KLHFFMJMCON, 2);
		RectTransform rectTransform = OJHOPOOHEPJ(IIHMKDNGOAA, "Joystick", FBGCJBMHAPJ, mDEDNGEPNFM, new Vector2(240f, 240f));
		Image image2 = GBLIKJEFNMK.PJLLCOJNIKA(rectTransform);
		image2.sprite = ABLHLILHKPO.JHBOBDGJGDI(240, GFHFGNBNGKC.FEMCFCCBGDN, new Color(0f, 0f, 0f, 0.3f), GFHFGNBNGKC.KLHFFMJMCON, 2);
		float num2 = 76.799995f;
		GINGIIIALNF(rectTransform, "TickUp", new Vector2(0f, num2), 24, 90f, 4, GFHFGNBNGKC.KPMAHLCJPEO);
		GINGIIIALNF(rectTransform, "TickDown", new Vector2(0f, 0f - num2), 24, -90f, 4, GFHFGNBNGKC.KPMAHLCJPEO);
		GINGIIIALNF(rectTransform, "TickLeft", new Vector2(0f - num2, 0f), 24, 180f, 4, GFHFGNBNGKC.KPMAHLCJPEO);
		GINGIIIALNF(rectTransform, "TickRight", new Vector2(num2, 0f), 24, 0f, 4, GFHFGNBNGKC.KPMAHLCJPEO);
		RectTransform rectTransform2 = KJAJFHBNGEC(rectTransform, "Knob", Vector2.zero, new Vector2(96f, 96f));
		GBLIKJEFNMK.PJLLCOJNIKA(KJAJFHBNGEC(rectTransform2, "Glow", Vector2.zero, new Vector2(132f, 132f)), DJIOLGHPPHJ: false).sprite = ABLHLILHKPO.CMLLHLICJLC(132, new Color(0.29f, 0.6f, 1f, 0.24f), 1.6f);
		GBLIKJEFNMK.PJLLCOJNIKA(KJAJFHBNGEC(rectTransform2, "Ball", Vector2.zero, new Vector2(96f, 96f)), DJIOLGHPPHJ: false).sprite = ABLHLILHKPO.JHBOBDGJGDI(96, GFHFGNBNGKC.AFHBPLONDIM, GFHFGNBNGKC.KPBDMJNEFAJ, GFHFGNBNGKC.EFNHEEOEOMI, 2);
		GBLIKJEFNMK.PJLLCOJNIKA(KJAJFHBNGEC(rectTransform2, "Dot", new Vector2(0f, 15f), new Vector2(26f, 26f)), DJIOLGHPPHJ: false).sprite = ABLHLILHKPO.CMLLHLICJLC(26, new Color(1f, 1f, 1f, 0.6f), 1.4f);
		UIJoystick uIJoystick = rectTransform.gameObject.AddComponent<UIJoystick>();
		uIJoystick.LPGHBBNLIFA(rectTransform, rectTransform2, 96f, image2, image);
		return uIJoystick;
	}

	private static RectTransform INCEAGNNICF(RectTransform NMMILDIJDLE, string LOFOELMBDBM, Vector2 BFJLIJLCNDM, Vector2 KFLDKEJAGNM, Vector2 MICLJJNHJEA)
	{
		RectTransform rectTransform = (RectTransform)new GameObject(LOFOELMBDBM, typeof(RectTransform))
		{
			layer = NMMILDIJDLE.gameObject.layer
		}.transform;
		rectTransform.SetParent(NMMILDIJDLE, worldPositionStays: false);
		Vector2 anchorMin = (rectTransform.anchorMax = BFJLIJLCNDM);
		rectTransform.anchorMin = anchorMin;
		rectTransform.pivot = new Vector2(0.5f, 0.5f);
		rectTransform.sizeDelta = MICLJJNHJEA;
		rectTransform.anchoredPosition = KFLDKEJAGNM;
		return rectTransform;
	}
}
