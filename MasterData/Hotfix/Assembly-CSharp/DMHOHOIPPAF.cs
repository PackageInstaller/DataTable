using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DMHOHOIPPAF
{
	private Image BKOIDJAIBMC;

	private Text JNIFLDMOINM;

	private Animator KNLOEPNJDIK;

	private Transform BDPENFDOCPE;

	private RectTransform IHLBLBEHKEM;

	private RectTransform POMMBMKFGKD;

	public DMHOHOIPPAF(Transform IIHMKDNGOAA, bool HAJIDHAOLJF)
	{
		if (HAJIDHAOLJF)
		{
			CABFAEFNFJI(IIHMKDNGOAA);
		}
		else if (!(null == IIHMKDNGOAA))
		{
			Transform iIHMKDNGOAA = Object.Instantiate(IIHMKDNGOAA.GetComponent<ScrollListChild>().childItem, IIHMKDNGOAA);
			CABFAEFNFJI(iIHMKDNGOAA);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		BDPENFDOCPE = IIHMKDNGOAA;
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BKOIDJAIBMC = component.GMBACJEEACH<Image>("mImg_Icon");
		JNIFLDMOINM = component.GMBACJEEACH<Text>("mText_Description");
		KNLOEPNJDIK = component.GMBACJEEACH<Animator>("mAnimator_Root");
		IHLBLBEHKEM = component.GMBACJEEACH<RectTransform>("mTrans_NormalMode");
		POMMBMKFGKD = component.GMBACJEEACH<RectTransform>("mTrans_HeroMode");
	}

	public Transform PJAAFIACCHN()
	{
		return BDPENFDOCPE;
	}

	public void ELDIHKOMLMD(bool FGNIEEDGJLO)
	{
		IHLBLBEHKEM.KJKHOEOBEPE(!FGNIEEDGJLO);
		POMMBMKFGKD.KJKHOEOBEPE(FGNIEEDGJLO);
	}

	public void PKBKGFGNFBL(int IHCHOJFOAAJ, bool EGDPIJJJGJE = false)
	{
		if (IHCHOJFOAAJ != 0)
		{
			BDPENFDOCPE.KJKHOEOBEPE(JLDANEKNAAH: true);
			DDHFNMNJJGP dDHFNMNJJGP = HOMJKCMHFCE.DMGLMKFNMCJ(IHCHOJFOAAJ);
			JNIFLDMOINM.text = dDHFNMNJJGP.JNKJGPLPKNN.EFBNCCHMFCE;
			KNLOEPNJDIK.SetBool("Finish", EGDPIJJJGJE);
		}
		else
		{
			BDPENFDOCPE.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}
}
