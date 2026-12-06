using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AMNCOLGCLID
{
	public enum GPKEBHCPDEP
	{
		Straight,
		Bezier,
		Polyline
	}

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform MKLLFHOCHEB;

	private Image JBOALMDMKFM;

	private CanvasGroup KPBFJPDCEGC;

	public void JEDOLDGHLKB(Color DEMILDDLMBN)
	{
		JBOALMDMKFM.material.SetColor("_Color", DEMILDDLMBN);
	}

	public void NKICCIJLMBM(Vector3 IELCECJECBE, Vector3 LLMIPOFIFOC)
	{
		if (Mathf.Abs(LLMIPOFIFOC.y - IELCECJECBE.y) > 4f)
		{
			MKLLFHOCHEB.sizeDelta = new Vector2(Mathf.Abs(LLMIPOFIFOC.x - IELCECJECBE.x), Mathf.Abs(LLMIPOFIFOC.y - IELCECJECBE.y));
			MKLLFHOCHEB.anchoredPosition = new Vector2((LLMIPOFIFOC.x - IELCECJECBE.x >= 0f) ? 0f : (LLMIPOFIFOC.x - IELCECJECBE.x), (LLMIPOFIFOC.y - IELCECJECBE.y) / 2f);
			if (LLMIPOFIFOC.y - IELCECJECBE.y > 0f && LLMIPOFIFOC.x - IELCECJECBE.x > 0f)
			{
				JBOALMDMKFM.material.EnableKeyword("FLIP");
				JNMNNBPPHLE(GPKEBHCPDEP.Bezier);
			}
			else
			{
				JBOALMDMKFM.material.DisableKeyword("FLIP");
				JNMNNBPPHLE(GPKEBHCPDEP.Bezier);
			}
		}
	}

	public void GBCCALHEJPD(bool NMBFAHLNFFF)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		if (KPBFJPDCEGC != null)
		{
			if (NMBFAHLNFFF)
			{
				KPBFJPDCEGC.alpha = 1f;
			}
			else
			{
				KPBFJPDCEGC.alpha = 0f;
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MKLLFHOCHEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Line");
		JBOALMDMKFM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Line");
		KPBFJPDCEGC = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup");
	}

	public AMNCOLGCLID(Transform NMMILDIJDLE)
	{
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("story/BezierCurve.prefab");
		MHCKECCEIAH.CDGBJPIFIIN(gameObject, NMMILDIJDLE.gameObject);
		CABFAEFNFJI(gameObject.transform);
	}

	internal void LBLLFFKDNPH(bool PNPKGJGDIMB)
	{
		JBOALMDMKFM.material.SetColor("_Color", PNPKGJGDIMB ? OGHFECDKBND.HNPBOFONNFC : OGHFECDKBND.DFLEDHBFFFC);
		JBOALMDMKFM.material.SetColor("_ShadowColor", PNPKGJGDIMB ? OGHFECDKBND.FNFIPDODHHJ : OGHFECDKBND.NOEEKIIHEGD);
	}

	public void JNMNNBPPHLE(GPKEBHCPDEP PAPJDGEPNMB)
	{
		Material material = JBOALMDMKFM.material;
		material.DisableKeyword("BEZIERCURVE");
		material.DisableKeyword("POLYLINE");
		switch (PAPJDGEPNMB)
		{
		case GPKEBHCPDEP.Bezier:
			material.EnableKeyword("BEZIERCURVE");
			break;
		case GPKEBHCPDEP.Polyline:
			material.EnableKeyword("POLYLINE");
			break;
		}
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IIOABMACGMK.gameObject);
		}
	}

	public AMNCOLGCLID(Transform NMMILDIJDLE, bool HNJPBIFAIML)
	{
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Rogue2/BezierCurve.prefab");
		MHCKECCEIAH.CDGBJPIFIIN(gameObject, NMMILDIJDLE.gameObject);
		CABFAEFNFJI(gameObject.transform);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	internal void PDHGAEEHAEC(Vector3 IELCECJECBE, Vector3 LLMIPOFIFOC)
	{
		new Vector3(IELCECJECBE.x, LLMIPOFIFOC.y, IELCECJECBE.z);
		if (Mathf.Abs(LLMIPOFIFOC.y - IELCECJECBE.y) > 4f)
		{
			MKLLFHOCHEB.sizeDelta = new Vector2(Mathf.Abs(LLMIPOFIFOC.x - IELCECJECBE.x), Mathf.Abs(LLMIPOFIFOC.y - IELCECJECBE.y));
			MKLLFHOCHEB.anchoredPosition = new Vector2((LLMIPOFIFOC.x - IELCECJECBE.x >= 0f) ? 0f : (LLMIPOFIFOC.x - IELCECJECBE.x), (LLMIPOFIFOC.y - IELCECJECBE.y) / 2f);
			if (LLMIPOFIFOC.y - IELCECJECBE.y > 0f && LLMIPOFIFOC.x - IELCECJECBE.x > 0f)
			{
				JBOALMDMKFM.material.EnableKeyword("FLIP");
				JNMNNBPPHLE(GPKEBHCPDEP.Bezier);
			}
			else
			{
				JBOALMDMKFM.material.DisableKeyword("FLIP");
				JNMNNBPPHLE(GPKEBHCPDEP.Bezier);
			}
		}
		else if ((double)Mathf.Abs(LLMIPOFIFOC.y - IELCECJECBE.y) < 0.1)
		{
			MKLLFHOCHEB.sizeDelta = new Vector2(Mathf.Abs(LLMIPOFIFOC.x - IELCECJECBE.x), 0.01f);
			MKLLFHOCHEB.anchoredPosition = new Vector2(0f, 0f);
			JNMNNBPPHLE(GPKEBHCPDEP.Straight);
		}
	}

	public void BIDBEKLFPBK(Vector3 IELCECJECBE, Vector3 LLMIPOFIFOC, string LOFOELMBDBM, Color DEMILDDLMBN)
	{
		PDHGAEEHAEC(IELCECJECBE, LLMIPOFIFOC);
		Material material = JBOALMDMKFM.material;
		JBOALMDMKFM.color = DEMILDDLMBN;
		material.DisableKeyword("BEZIERCURVE");
		IIOABMACGMK.name = LOFOELMBDBM;
		float num = IELCECJECBE.y - LLMIPOFIFOC.y;
		MKLLFHOCHEB.anchoredPosition += new Vector2(10f, 0f);
		material.SetFloat("_Curve", 1f);
		material.SetFloat("_Width", 6f * (float)Screen.width / 1920f);
		if (num < -1f)
		{
			material.EnableKeyword("POLYLINE");
			material.SetFloat("_CurvePosition", 0.5f);
			return;
		}
		if (num > 1f)
		{
			material.EnableKeyword("POLYLINE");
			material.SetFloat("_CurvePosition", -0.5f);
			return;
		}
		material.EnableKeyword("STRAIGHT");
		material.SetFloat("_CurvePosition", -1f);
		material.SetFloat("_Width", 8f * (float)Screen.width / 1920f);
		MKLLFHOCHEB.sizeDelta = new Vector2(Mathf.Abs(LLMIPOFIFOC.x - IELCECJECBE.x), 5f);
	}
}
