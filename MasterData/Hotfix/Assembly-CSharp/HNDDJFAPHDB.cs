using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HNDDJFAPHDB : NMLFELCLBME
{
	private Text DCLHIBHKHKB;

	private Text POLLHGLNHMB;

	private Text BENCIODCELI;

	private Text MBONKMDDAOK;

	private GFButton FFMKONOGMHJ;

	private RectTransform BLDJJFDKDJN;

	private Image CKGMOEGALKN;

	private Image JACADCHOLAN;

	private Animator EOBHELMIIEL;

	private uint IBOBNDHJAHN;

	public uint BMLABNCKIAC => IBOBNDHJAHN;

	public void EKPALGJNNIE()
	{
		if (EOBHELMIIEL != null)
		{
			EOBHELMIIEL.SetTrigger("FadeIn");
		}
	}

	public void GHFBIPNAGJM(bool NMBFAHLNFFF)
	{
		FFMKONOGMHJ.interactable = NMBFAHLNFFF;
	}

	public override void OOBMAFNFHCM()
	{
		uint iBOBNDHJAHN = IBOBNDHJAHN;
		if (iBOBNDHJAHN != 0)
		{
			OKIMLLFDIBM dataById = LKPKEOCIFAI.ANMIEKDMOJP.GetDataById(iBOBNDHJAHN);
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.HFECNFHCGGM);
			DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			DCLHIBHKHKB.color = APCFNMEIDEM.ONJGAEDNGAH(dataById2.IILPPJKCLIO);
			BENCIODCELI.text = MCMDOCNFDEG.MKIMJLFHCNP(dataById);
			CKGMOEGALKN.DMDCAAIMKDO(APCFNMEIDEM.NKNPPPJIJLH(dataById.CICBJAGANKJ));
			JCJHBMKBKMJ dataById3 = LKPKEOCIFAI.OLCGBJHKGPO.GetDataById(dataById.LCHEENAAGGA);
			if (JACADCHOLAN != null)
			{
				JACADCHOLAN.color = APCFNMEIDEM.ONJGAEDNGAH(dataById2.LLHOLOLDGHL);
			}
			POLLHGLNHMB.text = dataById3.HFPBKKEMBMI.EFBNCCHMFCE;
			MBONKMDDAOK.transform.parent.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	protected override void FGHJMIMGFCH(bool GFDABLKFBKG)
	{
		BLDJJFDKDJN.gameObject.KLCJCELOAKB(GFDABLKFBKG);
		FFMKONOGMHJ.GetComponent<Animator>().SetInteger(AMNKFHIODAF.FBPKKOMEGMF, GFDABLKFBKG ? 1 : 0);
		CanvasGroup component = BLDJJFDKDJN.gameObject.GetComponent<CanvasGroup>();
		if ((bool)component)
		{
			component.alpha = (GFDABLKFBKG ? 1 : 0);
		}
	}

	protected override void IBFLLHDMMKE()
	{
		if (LNHBGBEAHIP)
		{
			LJIFGCCBABD(NGADOECMJMP: true);
		}
		base.IBFLLHDMMKE();
	}

	public HNDDJFAPHDB(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
		LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = componentInChildren.GMBACJEEACH<Text>("mText_Name");
		POLLHGLNHMB = componentInChildren.GMBACJEEACH<Text>("mText_Type");
		BENCIODCELI = componentInChildren.GMBACJEEACH<Text>("mText_Describe");
		MBONKMDDAOK = componentInChildren.GMBACJEEACH<Text>("mText_Chip");
		FFMKONOGMHJ = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Root");
		BLDJJFDKDJN = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Sel");
		CKGMOEGALKN = componentInChildren.GMBACJEEACH<Image>("mImage_Icon");
		JACADCHOLAN = componentInChildren.GMBACJEEACH<Image>("mImg_Rank");
		EOBHELMIIEL = componentInChildren.GMBACJEEACH<Animator>("mAnimator");
		BLDJJFDKDJN.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
	}

	public void PKBKGFGNFBL(uint DCLGHCDMDLC)
	{
		IBOBNDHJAHN = DCLGHCDMDLC;
	}
}
