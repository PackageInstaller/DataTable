using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IBMHMAJNPLL
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text PDBODOOLDOD;

	private Text ALECGJNLLNK;

	private Image GCLAMIDCKEG;

	private RectTransform KEHGLNKGCKO;

	private Text PGNJGOFEKHH;

	private Animator EOBHELMIIEL;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void HEFNMPNECFI(int APHANDKEJDG, int IDPNPHKPLCG = -1, int PFOFDJHFBLE = -1)
	{
		EOBHELMIIEL.SetBool("Bool", value: true);
		if (IDPNPHKPLCG < 0)
		{
			ALECGJNLLNK.text = APHANDKEJDG.ToString();
			return;
		}
		ALECGJNLLNK.text = $"{APHANDKEJDG} ({IDPNPHKPLCG}+<color=#df9e00ff>{APHANDKEJDG - IDPNPHKPLCG}</color>)";
		int num = PFOFDJHFBLE.CompareTo(APHANDKEJDG);
		if (PFOFDJHFBLE == -1)
		{
			num = 0;
		}
		EOBHELMIIEL.SetBool("Bool", num == 0);
		AnimatorStateInfo currentAnimatorStateInfo = EOBHELMIIEL.GetCurrentAnimatorStateInfo(0);
		EOBHELMIIEL.Play(currentAnimatorStateInfo.fullPathHash, 0, 0f);
		string text = ((PFOFDJHFBLE < APHANDKEJDG) ? "FF5E41" : "26BACC");
		PGNJGOFEKHH.text = $"<color=#{text}>{PFOFDJHFBLE}</color> ({IDPNPHKPLCG}+<color=#{text}>{PFOFDJHFBLE - IDPNPHKPLCG}</color>)";
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PDBODOOLDOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextName");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		KEHGLNKGCKO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bg");
		PGNJGOFEKHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
	}

	public void MHEEICBDOEE()
	{
	}

	public void FFGCGIOHHCH(uint KJIHJJBIAOP, bool LEIGNNAGDJL)
	{
		LFAMKCIBPJF dataById = LKPKEOCIFAI.JEDKDPFBHDJ.GetDataById(KJIHJJBIAOP);
		PDBODOOLDOD.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.OPEIOOGNNDD(dataById.HJANMMINPGN);
		KEHGLNKGCKO.KJKHOEOBEPE(LEIGNNAGDJL);
	}

	public IBMHMAJNPLL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
