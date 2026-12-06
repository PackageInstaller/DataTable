using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EMHDJIPBPLJ
{
	private enum GGBMILLHOPB
	{
		FadeIn,
		FadeOut,
		FadeInOut
	}

	private GameObject EHFHBGECCKN;

	private Text BDKDNNPIEDO;

	private Image DPALLAMJDAL;

	private Animator GDADPEBJCFJ;

	private Animation LIGNBGBFBLO;

	private object CJCNPNHPIMH;

	private LuaBindingNew KGHGAFJJHCL;

	public KMPFLAKLOMF.FBFOMFLBAKJ PAPJDGEPNMB;

	public EMHDJIPBPLJ(KMPFLAKLOMF.FBFOMFLBAKJ FPOPELPHALP, GameObject OIAPNLFMIFI)
	{
		PAPJDGEPNMB = FPOPELPHALP;
		EHFHBGECCKN = OIAPNLFMIFI;
		BIPHEMFGAFD();
	}

	public bool JFDGPGHLCKL()
	{
		if (PAPJDGEPNMB == KMPFLAKLOMF.FBFOMFLBAKJ.Direction || PAPJDGEPNMB == KMPFLAKLOMF.FBFOMFLBAKJ.Resource)
		{
			IFBKCOHBJFK(GDADPEBJCFJ, GGBMILLHOPB.FadeOut);
			return true;
		}
		return false;
	}

	public void FJCKNDEFDKB(string FCMKJABEDAA, Sprite HJANMMINPGN, bool BOGGAFBDAMH, int NJFJAFGJMBC, string MMDKNPEHOJJ, object LCHDHKPOFMB = null)
	{
		EHFHBGECCKN.SetActive(value: true);
		bool flag = !string.IsNullOrEmpty(FCMKJABEDAA);
		BDKDNNPIEDO.gameObject.SetActive(flag);
		if (flag)
		{
			BDKDNNPIEDO.text = FCMKJABEDAA;
			BDKDNNPIEDO.color = BJELBPNBMGF.JPDCCPKBBJJ(MMDKNPEHOJJ);
		}
		CJCNPNHPIMH = LCHDHKPOFMB;
		if (DPALLAMJDAL != null)
		{
			bool flag2 = HJANMMINPGN != null;
			DPALLAMJDAL.transform.parent.gameObject.SetActive(flag2);
			if (flag2)
			{
				DPALLAMJDAL.sprite = HJANMMINPGN;
			}
		}
		EHFHBGECCKN.transform.SetAsLastSibling();
		IGFNPMIDKOB();
		if (!BOGGAFBDAMH)
		{
			JCPAAFJFPBI(NJFJAFGJMBC);
		}
	}

	private void BIPHEMFGAFD()
	{
		KGHGAFJJHCL = EHFHBGECCKN.GetComponent<LuaBindingNew>();
		BDKDNNPIEDO = KGHGAFJJHCL.GMBACJEEACH<Text>("mText_Title");
		DPALLAMJDAL = KGHGAFJJHCL.GMBACJEEACH<Image>("mImage_Icon");
		GDADPEBJCFJ = KGHGAFJJHCL.GMBACJEEACH<Animator>("mAnimator_Root");
		LIGNBGBFBLO = KGHGAFJJHCL.GMBACJEEACH<Animation>("mAnimation_Root");
	}

	public void IGFNPMIDKOB()
	{
		if (PAPJDGEPNMB == KMPFLAKLOMF.FBFOMFLBAKJ.Buff)
		{
			Image image = KGHGAFJJHCL.GMBACJEEACH<Image>("mImage_Buff");
			Color color = (CJCNPNHPIMH.OEBLPCEKBCC(IEMBGKKIHJK: false) ? BJELBPNBMGF.JPDCCPKBBJJ("D44535") : BJELBPNBMGF.JPDCCPKBBJJ("0F1A1E"));
			color.a = 217f / 255f;
			image.color = color;
		}
	}

	public void BNMIMODLHDJ()
	{
		EHFHBGECCKN.SetActive(value: false);
	}

	private void IFBKCOHBJFK(Animator JODIKCJCEIP, GGBMILLHOPB PMKMHMOLIID)
	{
		switch (PMKMHMOLIID)
		{
		case GGBMILLHOPB.FadeIn:
			GDADPEBJCFJ.SetTrigger("FadeIn");
			GDADPEBJCFJ.ResetTrigger("FadeOut");
			break;
		case GGBMILLHOPB.FadeOut:
			GDADPEBJCFJ.ResetTrigger("FadeIn");
			GDADPEBJCFJ.SetTrigger("FadeOut");
			break;
		case GGBMILLHOPB.FadeInOut:
			GDADPEBJCFJ.SetTrigger("FadeInOut");
			break;
		}
	}

	public void JCPAAFJFPBI(int NJFJAFGJMBC)
	{
		if (PAPJDGEPNMB == KMPFLAKLOMF.FBFOMFLBAKJ.Buff)
		{
			bool flag = CJCNPNHPIMH.OEBLPCEKBCC(IEMBGKKIHJK: false);
			GDADPEBJCFJ.SetTrigger(flag ? "Debuff_FadeInOut" : "Buff_FadeInOut");
		}
		else if (PAPJDGEPNMB == KMPFLAKLOMF.FBFOMFLBAKJ.Resource)
		{
			GDADPEBJCFJ.SetInteger("Switch", NJFJAFGJMBC);
			IFBKCOHBJFK(GDADPEBJCFJ, GGBMILLHOPB.FadeIn);
		}
		else if (PAPJDGEPNMB == KMPFLAKLOMF.FBFOMFLBAKJ.Direction)
		{
			IFBKCOHBJFK(GDADPEBJCFJ, GGBMILLHOPB.FadeIn);
		}
	}
}
