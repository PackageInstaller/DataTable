using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DJLDNAJPCDN
{
	private LuaBindingNew CHGDHFKLIFB;

	private GameObject EHINKEJEODJ;

	private GameObject NCIOLBOIGAD;

	private Animation OHGHBHJNOIB;

	private Image BAKNLNFBBLI;

	private Image LEIDLPINBDB;

	private Image COJLMIHINLL;

	private Transform OPLOLKPLMJN;

	private CanvasGroup KPBFJPDCEGC;

	private Transform OCJJGAOBAFC;

	public MDMJDHJHNHF PINNDMLNHDM;

	public GCHJFNAHLGD DIGBKPFPCMB;

	public DJLDNAJPCDN FGLHDPHNHHJ;

	public void MHEEICBDOEE()
	{
		Object.Destroy(EHINKEJEODJ);
	}

	public void CDGBJPIFIIN(Transform PPJGFEAOAKE)
	{
		OCJJGAOBAFC.SetParent(PPJGFEAOAKE);
	}

	public void FPNPPHIPMGF(bool JLDANEKNAAH)
	{
		EHINKEJEODJ.gameObject.SetActive(JLDANEKNAAH);
	}

	public void DGGKOILCEBJ(float NCAKKBGLALN)
	{
		if (KPBFJPDCEGC != null)
		{
			KPBFJPDCEGC.alpha = NCAKKBGLALN;
		}
	}

	public void AKAOCLMNGLG()
	{
		if (OPLOLKPLMJN.gameObject.activeSelf)
		{
			OPLOLKPLMJN.gameObject.SetActive(value: false);
		}
		OHGHBHJNOIB.Stop("Ani_ComBatElementItem_GrpRelease_T");
	}

	public void GGMBBFPLMHH()
	{
		OCJJGAOBAFC.localPosition = Vector3.zero;
		OCJJGAOBAFC.localScale = Vector3.one;
	}

	public void PNBMFHKKNFO(bool GNCHFNJNEJA = true)
	{
		if (!OPLOLKPLMJN.gameObject.activeSelf)
		{
			OPLOLKPLMJN.gameObject.SetActive(value: true);
		}
		OHGHBHJNOIB.Play("Ani_ComBatElementItem_GrpRelease_T");
	}

	public bool KFLNGOJDEFP()
	{
		if ((bool)EHINKEJEODJ && EHINKEJEODJ != null)
		{
			return true;
		}
		return false;
	}

	public DJLDNAJPCDN(Transform NMMILDIJDLE = null)
	{
		EHINKEJEODJ = Singleton<KACKDCBAFGE>.Instance.LPDINHOOIPE<GameObject>("Combat/ComBatElementItemTips.prefab", NMMILDIJDLE);
		CHGDHFKLIFB = EHINKEJEODJ.transform.GetComponent<LuaBindingNew>();
		OHGHBHJNOIB = CHGDHFKLIFB.GMBACJEEACH<Animation>("mAnimRelease");
		BAKNLNFBBLI = CHGDHFKLIFB.GMBACJEEACH<Image>("mImgRelease");
		LEIDLPINBDB = CHGDHFKLIFB.GMBACJEEACH<Image>("mImgReleaseSel");
		COJLMIHINLL = CHGDHFKLIFB.GMBACJEEACH<Image>("mImgReleaseGlow");
		OPLOLKPLMJN = CHGDHFKLIFB.GMBACJEEACH<Transform>("mTransRelease");
		KPBFJPDCEGC = CHGDHFKLIFB.GMBACJEEACH<CanvasGroup>("mCanvasGroup");
		OCJJGAOBAFC = CHGDHFKLIFB.GMBACJEEACH<Transform>("mRoot");
	}
}
