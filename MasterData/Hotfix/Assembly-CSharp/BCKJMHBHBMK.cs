using System;
using UnityEngine;
using UnityEngine.UI;

public class BCKJMHBHBMK
{
	private const string NEGHGAHPKEE = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/MapIcon/";

	private const string PKNGFJDMPIJ = "/ES/Main/";

	public Transform IIOABMACGMK;

	private Image GCLAMIDCKEG;

	private Text HKBFFCPCLEB;

	public void PKBKGFGNFBL(string PPLJJKBFGDO, string NEAKPCLMCAM, string HKCDONDNPFM)
	{
		if (HKBFFCPCLEB != null)
		{
			HKBFFCPCLEB.text = HKCDONDNPFM ?? string.Empty;
		}
		if (!(GCLAMIDCKEG == null))
		{
			Sprite sprite = MPBGBOKFPOL(PPLJJKBFGDO);
			GCLAMIDCKEG.sprite = sprite;
			GCLAMIDCKEG.gameObject.JMHGAPHAOEO(sprite != null);
			GCLAMIDCKEG.color = KCGCAJDLFIA(NEAKPCLMCAM, GCLAMIDCKEG.color.a);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK?.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private static Sprite MPBGBOKFPOL(string PPLJJKBFGDO)
	{
		if (string.IsNullOrEmpty(PPLJJKBFGDO))
		{
			return null;
		}
		PPLJJKBFGDO = PPLJJKBFGDO.Trim();
		if (string.IsNullOrEmpty(PPLJJKBFGDO))
		{
			return null;
		}
		if (GPLKLFOMFKD(PPLJJKBFGDO))
		{
			Sprite sprite = APCFNMEIDEM.FMDKIMCMDMB(PPLJJKBFGDO);
			if (sprite != null)
			{
				return sprite;
			}
		}
		Sprite sprite2 = APCFNMEIDEM.FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/ES/PlayerDetails/MapIcon/" + NOCPEBCMGLB(PPLJJKBFGDO));
		if (sprite2 != null)
		{
			return sprite2;
		}
		return APCFNMEIDEM.FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/ES/Main/" + NOCPEBCMGLB(PPLJJKBFGDO));
	}

	private static Color KCGCAJDLFIA(string NEAKPCLMCAM, float NCAKKBGLALN)
	{
		if (string.IsNullOrEmpty(NEAKPCLMCAM))
		{
			return OGHFECDKBND.JPDCCPKBBJJ("FFFFFF", NCAKKBGLALN);
		}
		try
		{
			return OGHFECDKBND.JPDCCPKBBJJ(NEAKPCLMCAM.Trim(), NCAKKBGLALN);
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[UIESMapWeatherEventItem] 图标颜色配置非法。color=" + NEAKPCLMCAM + ", error=" + ex.Message);
			return OGHFECDKBND.JPDCCPKBBJJ("FFFFFF", NCAKKBGLALN);
		}
	}

	private static string NOCPEBCMGLB(string PPLJJKBFGDO)
	{
		if (!PPLJJKBFGDO.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
		{
			return PPLJJKBFGDO + ".png";
		}
		return PPLJJKBFGDO;
	}

	private T INLPAECDCGI<T>(params string[] DPNDBEBCAGB) where T : Component
	{
		if (IIOABMACGMK == null || DPNDBEBCAGB == null)
		{
			return null;
		}
		for (int i = 0; i < DPNDBEBCAGB.Length; i++)
		{
			Transform transform = IIOABMACGMK.Find(DPNDBEBCAGB[i]);
			if (!(transform == null))
			{
				T component = transform.GetComponent<T>();
				if (component != null)
				{
					return component;
				}
			}
		}
		return null;
	}

	private static bool GPLKLFOMFKD(string PPLJJKBFGDO)
	{
		if (!PPLJJKBFGDO.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase))
		{
			return PPLJJKBFGDO.StartsWith("Assets\\", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		GCLAMIDCKEG = INLPAECDCGI<Image>(new string[2] { "GrpIcon/Img_Icon", "Img_Icon" });
		HKBFFCPCLEB = INLPAECDCGI<Text>(new string[1] { "Text_Detail" });
	}

	public BCKJMHBHBMK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
