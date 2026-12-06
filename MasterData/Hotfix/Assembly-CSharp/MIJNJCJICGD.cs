using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MIJNJCJICGD
{
	public enum NICAPHEALBF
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

	public MIJNJCJICGD(Transform NMMILDIJDLE)
	{
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Chess/BezierCurve.prefab");
		MHCKECCEIAH.CDGBJPIFIIN(gameObject, NMMILDIJDLE.gameObject);
		CABFAEFNFJI(gameObject.transform);
	}

	internal void LBLLFFKDNPH(bool PNPKGJGDIMB)
	{
		JBOALMDMKFM.material.SetColor("_Color", PNPKGJGDIMB ? OGHFECDKBND.HNPBOFONNFC : OGHFECDKBND.DFLEDHBFFFC);
		JBOALMDMKFM.material.SetColor("_ShadowColor", PNPKGJGDIMB ? OGHFECDKBND.FNFIPDODHHJ : OGHFECDKBND.NOEEKIIHEGD);
	}

	public void KHILHFCABDO(Vector3 HIBJHKBGELE, Vector2 MICLJJNHJEA, bool HCBPJENGBJG)
	{
		JBOALMDMKFM.material.SetFloat("_Curve", 1f);
		JNMNNBPPHLE(NICAPHEALBF.Polyline);
		if (HCBPJENGBJG)
		{
			MKLLFHOCHEB.sizeDelta = MICLJJNHJEA;
			MKLLFHOCHEB.anchoredPosition = HIBJHKBGELE;
			JBOALMDMKFM.material.EnableKeyword("FLIP");
		}
		else
		{
			MKLLFHOCHEB.sizeDelta = MICLJJNHJEA;
			MKLLFHOCHEB.anchoredPosition = new Vector3(HIBJHKBGELE.x, 0f - HIBJHKBGELE.y, HIBJHKBGELE.z);
			JBOALMDMKFM.material.DisableKeyword("FLIP");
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

	internal void PDHGAEEHAEC(Vector3 HIBJHKBGELE, Vector2 MICLJJNHJEA)
	{
		MKLLFHOCHEB.sizeDelta = MICLJJNHJEA;
		MKLLFHOCHEB.anchoredPosition = HIBJHKBGELE;
		JNMNNBPPHLE(NICAPHEALBF.Bezier);
	}

	public void JNMNNBPPHLE(NICAPHEALBF PAPJDGEPNMB)
	{
		Material material = JBOALMDMKFM.material;
		material.DisableKeyword("BEZIERCURVE");
		material.DisableKeyword("POLYLINE");
		switch (PAPJDGEPNMB)
		{
		case NICAPHEALBF.Bezier:
			material.EnableKeyword("BEZIERCURVE");
			break;
		case NICAPHEALBF.Polyline:
			material.EnableKeyword("POLYLINE");
			break;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void JEDOLDGHLKB(Color DEMILDDLMBN)
	{
		JBOALMDMKFM.material.SetColor("_Color", DEMILDDLMBN);
	}

	public void MHEEICBDOEE()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IIOABMACGMK.gameObject);
	}
}
