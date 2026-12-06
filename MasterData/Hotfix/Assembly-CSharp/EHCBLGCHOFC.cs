using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EHCBLGCHOFC
{
	public IKACDEAPLHP DMLAAAJAFLL;

	public bool MLAEJJNBIAI;

	private const string IDPJJLAPHCM = "_RichManAbility_";

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	private Image IFJAPIDJFEP;

	private RectTransform HDNOCBKKKCH;

	public void OKDGDDLGOAH(bool FGHPJNKLJLD)
	{
		KNLOEPNJDIK.SetBool("Lock", FGHPJNKLJLD);
	}

	public void MAIFJPCNBGP()
	{
		bool flag = GameSettingConfig.GetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_RichManAbility_" + DMLAAAJAFLL.IHCHOJFOAAJ) == 1;
		HDNOCBKKKCH.KJKHOEOBEPE(!flag && MLAEJJNBIAI);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		IFJAPIDJFEP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Buff");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}

	public void PKBKGFGNFBL(IKACDEAPLHP GGIAKEEHKMJ)
	{
		DMLAAAJAFLL = GGIAKEEHKMJ;
		HCPMEFFIMNA dataById = LKPKEOCIFAI.MCICFOEIDJE.GetDataById(GGIAKEEHKMJ.AIGDKNCFJMJ[0]);
		IFJAPIDJFEP.sprite = APCFNMEIDEM.IIJIOGDLGDF(dataById.HJANMMINPGN);
		if (GGIAKEEHKMJ.KIAJINHPELL != 0)
		{
			MLAEJJNBIAI = Singleton<HNODGCDADKL>.Instance.LGCNBBKOJNI(GGIAKEEHKMJ.KIAJINHPELL);
		}
		else
		{
			MLAEJJNBIAI = true;
		}
		OKDGDDLGOAH(MLAEJJNBIAI);
		MAIFJPCNBGP();
	}

	public void EOKFAGFHLHN()
	{
		GameSettingConfig.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_RichManAbility_" + DMLAAAJAFLL.IHCHOJFOAAJ, 1);
		HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public EHCBLGCHOFC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
