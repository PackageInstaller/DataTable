using UnityEngine;
using UnityEngine.UI;

public static class CNGIIHMCKKL
{
	public const float EAKLPJIDJKI = 1920f;

	public const float PEAGPDALPHM = 1080f;

	public const float EIFIIMOGFOM = 0.5f;

	public const string CNCNJEAMMOA = "Mask";

	public const string GGNJOJBDAEP = "Content";

	public const string NNCIHIONDFN = "Root";

	public const string PHPDONIDMPO = "GrpDescribe";

	public const string FHOFBCCOHNB = "GrpBg";

	public const string JNLENMALOKF = "ImgBg";

	public const string MLIKLKLICDA = "GrpName";

	public const string KNBPMICFKEA = "Text_Name";

	public const string AKFHCLIFBCL = "Text_Details";

	public const string CCFDAKJPFPE = "NextScreen";

	private static Font BIELFJNLANG;

	public static Font BNMNMMHGAGP
	{
		get
		{
			if (BIELFJNLANG == null)
			{
				BIELFJNLANG = Resources.GetBuiltinResource<Font>("Arial.ttf");
			}
			return BIELFJNLANG;
		}
		set
		{
			BIELFJNLANG = value;
		}
	}

	public static Transform JICBBPKPFFC(Transform IIHMKDNGOAA, string LOFOELMBDBM)
	{
		if (IIHMKDNGOAA == null || string.IsNullOrEmpty(LOFOELMBDBM))
		{
			return null;
		}
		if (IIHMKDNGOAA.name == LOFOELMBDBM)
		{
			return IIHMKDNGOAA;
		}
		int childCount = IIHMKDNGOAA.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform transform = JICBBPKPFFC(IIHMKDNGOAA.GetChild(i), LOFOELMBDBM);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	public static Image BPDAEFCNHNN(RectTransform NMMILDIJDLE, string LOFOELMBDBM, bool OBOAPHGIHHI)
	{
		Image image = AFGIMAPGLEJ(NMMILDIJDLE, LOFOELMBDBM).gameObject.AddComponent<Image>();
		image.raycastTarget = OBOAPHGIHHI;
		return image;
	}

	public static RectTransform AFGIMAPGLEJ(RectTransform NMMILDIJDLE, string LOFOELMBDBM)
	{
		GameObject gameObject = new GameObject(LOFOELMBDBM, typeof(RectTransform));
		RectTransform component = gameObject.GetComponent<RectTransform>();
		component.SetParent(NMMILDIJDLE, worldPositionStays: false);
		component.localScale = Vector3.one;
		if (NMMILDIJDLE != null)
		{
			gameObject.layer = NMMILDIJDLE.gameObject.layer;
		}
		return component;
	}

	public static void FENHPJDONND(RectTransform ODKMBEEDKME, float FMPEEBGGHIL)
	{
		ODKMBEEDKME.anchorMin = new Vector2(0f, 0f);
		ODKMBEEDKME.anchorMax = new Vector2(1f, FMPEEBGGHIL);
		ODKMBEEDKME.offsetMin = Vector2.zero;
		ODKMBEEDKME.offsetMax = Vector2.zero;
	}

	public static void IACFIDKOBHI(RectTransform ODKMBEEDKME, float FMPEEBGGHIL)
	{
		float num = Mathf.Clamp01(FMPEEBGGHIL) * 0.5f;
		ODKMBEEDKME.anchorMin = new Vector2(0f, 0.5f - num);
		ODKMBEEDKME.anchorMax = new Vector2(1f, 0.5f + num);
		ODKMBEEDKME.offsetMin = Vector2.zero;
		ODKMBEEDKME.offsetMax = Vector2.zero;
	}

	public static Text PKDAKJPLAOJ(RectTransform NMMILDIJDLE, string LOFOELMBDBM, int JANPGDKKKIN, TextAnchor BFJLIJLCNDM)
	{
		Text text = AFGIMAPGLEJ(NMMILDIJDLE, LOFOELMBDBM).gameObject.AddComponent<Text>();
		text.font = BNMNMMHGAGP;
		text.fontSize = JANPGDKKKIN;
		text.alignment = BFJLIJLCNDM;
		text.color = Color.white;
		text.raycastTarget = false;
		text.horizontalOverflow = HorizontalWrapMode.Wrap;
		text.verticalOverflow = VerticalWrapMode.Overflow;
		return text;
	}

	public static void CNKNDIFCNKF(RectTransform ODKMBEEDKME)
	{
		ODKMBEEDKME.anchorMin = Vector2.zero;
		ODKMBEEDKME.anchorMax = Vector2.one;
		ODKMBEEDKME.offsetMin = Vector2.zero;
		ODKMBEEDKME.offsetMax = Vector2.zero;
	}

	public static void HHNFJCNFFPH(RectTransform ODKMBEEDKME, float LIAJHOKAFPH)
	{
		ODKMBEEDKME.offsetMin = new Vector2(LIAJHOKAFPH, LIAJHOKAFPH);
		ODKMBEEDKME.offsetMax = new Vector2(0f - LIAJHOKAFPH, 0f - LIAJHOKAFPH);
	}
}
