using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DEIMPHBOEJP
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text CHFPMCKCACN;

	private Text GAHJMDNIGFF;

	private RectTransform PMDODLIHCME;

	private Text ALECGJNLLNK;

	private Image BKIONMAOIGH;

	private Image GCLAMIDCKEG;

	private Animator EOBHELMIIEL;

	private RectTransform LBJAMBJGDIO;

	public void MHEEICBDOEE()
	{
	}

	public void FFGCGIOHHCH(uint KJIHJJBIAOP)
	{
		LFAMKCIBPJF dataById = LKPKEOCIFAI.JEDKDPFBHDJ.GetDataById(KJIHJJBIAOP);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.OPEIOOGNNDD(dataById.HJANMMINPGN);
		LBJAMBJGDIO.KJKHOEOBEPE(KJIHJJBIAOP < 6);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public DEIMPHBOEJP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CHFPMCKCACN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Normal");
		GAHJMDNIGFF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Change");
		PMDODLIHCME = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTag");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		BKIONMAOIGH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Arrow");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		LBJAMBJGDIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLine");
	}

	public void HEFNMPNECFI(int APHANDKEJDG, int PFOFDJHFBLE = -1)
	{
		int num = PFOFDJHFBLE.CompareTo(APHANDKEJDG);
		if (PFOFDJHFBLE == -1)
		{
			num = 0;
		}
		CHFPMCKCACN.text = APHANDKEJDG.ToString();
		GAHJMDNIGFF.text = PFOFDJHFBLE.ToString();
		PMDODLIHCME.KJKHOEOBEPE(num != 0);
		Color color = OGHFECDKBND.JPDCCPKBBJJ((PFOFDJHFBLE < APHANDKEJDG) ? "FF5E41" : "26BACC");
		GAHJMDNIGFF.color = color;
		ALECGJNLLNK.color = color;
		BKIONMAOIGH.color = color;
		string text = (PFOFDJHFBLE - APHANDKEJDG).ToString();
		if (PFOFDJHFBLE > APHANDKEJDG)
		{
			text = "+" + text;
		}
		ALECGJNLLNK.text = text;
		BKIONMAOIGH.transform.localScale = new Vector3(1f, num, 1f);
		EOBHELMIIEL.SetBool("Bool", num == 0);
		AnimatorStateInfo currentAnimatorStateInfo = EOBHELMIIEL.GetCurrentAnimatorStateInfo(0);
		EOBHELMIIEL.Play(currentAnimatorStateInfo.fullPathHash, 0, 0f);
	}
}
