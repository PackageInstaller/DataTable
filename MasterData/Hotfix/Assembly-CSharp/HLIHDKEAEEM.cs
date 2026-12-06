using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HLIHDKEAEEM
{
	private GameObject FGLHDPHNHHJ;

	private Transform EANLGNOHIBE;

	private Text IDMENACMHKO;

	private Image APGJPKJIGOH;

	private Animator GOLIDGCGDEA;

	public bool KFLNGOJDEFP()
	{
		if ((bool)FGLHDPHNHHJ && FGLHDPHNHHJ != null)
		{
			return true;
		}
		return false;
	}

	public void FPNPPHIPMGF(bool IMBDBDFDNLH)
	{
		if (FGLHDPHNHHJ.activeSelf != IMBDBDFDNLH)
		{
			FGLHDPHNHHJ.SetActive(IMBDBDFDNLH);
		}
	}

	public void JHKBBAOEMDB(bool IMBDBDFDNLH)
	{
		EANLGNOHIBE.gameObject.SetActive(IMBDBDFDNLH);
	}

	public void FJCKNDEFDKB(string EFBNCCHMFCE, EMCJAECHMIJ JFAFDFMNDAA = EMCJAECHMIJ.Benefit)
	{
		IDMENACMHKO.text = EFBNCCHMFCE;
		IDMENACMHKO.text = EFBNCCHMFCE;
		if (!FGLHDPHNHHJ.activeSelf)
		{
			FGLHDPHNHHJ.SetActive(value: true);
		}
		ColorUtility.TryParseHtmlString("#" + JCDJGMKHCPD.BFOLBIFNKMC[(int)JFAFDFMNDAA], out var color);
		if (APGJPKJIGOH != null)
		{
			color.a = 160f / 255f;
			APGJPKJIGOH.color = color;
		}
		GOLIDGCGDEA.ResetTrigger("FadeIn");
		GOLIDGCGDEA.ResetTrigger("FadeOut");
		GOLIDGCGDEA.SetTrigger("FadeIn");
	}

	public HLIHDKEAEEM(Transform PPJGFEAOAKE = null)
	{
		FGLHDPHNHHJ = Singleton<KACKDCBAFGE>.Instance.LPDINHOOIPE<GameObject>("Combat/NameplateElementShowItemV3.prefab", PPJGFEAOAKE);
		LuaBindingNew component = FGLHDPHNHHJ.GetComponent<LuaBindingNew>();
		IDMENACMHKO = component.GMBACJEEACH<Text>("mTxtName");
		EANLGNOHIBE = component.GMBACJEEACH<Transform>("mRoot");
		APGJPKJIGOH = component.GMBACJEEACH<Image>("mImgBg");
		GOLIDGCGDEA = FGLHDPHNHHJ.GetComponent<Animator>();
		GOLIDGCGDEA.keepAnimatorControllerStateOnDisable = true;
		BNMIMODLHDJ();
	}

	public void LMJEEKKJPBE()
	{
		if (GOLIDGCGDEA != null)
		{
			GOLIDGCGDEA.Rebind();
		}
	}

	public void CDGBJPIFIIN(Transform PPJGFEAOAKE)
	{
		FGLHDPHNHHJ.transform.SetParent(PPJGFEAOAKE);
	}

	public void GCOIBHGFMOC()
	{
		if (FGLHDPHNHHJ != null)
		{
			Object.Destroy(FGLHDPHNHHJ);
		}
	}

	public void GGMBBFPLMHH()
	{
		FGLHDPHNHHJ.transform.localScale = Vector3.one;
		FGLHDPHNHHJ.transform.localPosition = Vector3.zero;
	}

	public void BNMIMODLHDJ()
	{
		GOLIDGCGDEA.ResetTrigger("FadeIn");
		GOLIDGCGDEA.ResetTrigger("FadeOut");
		GOLIDGCGDEA.SetTrigger("FadeOut");
	}
}
