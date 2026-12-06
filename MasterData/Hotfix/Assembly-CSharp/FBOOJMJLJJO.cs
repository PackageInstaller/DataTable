using CommonFrameWork;
using MiniGames.TpsShoot;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FBOOJMJLJJO
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image LMOJAIEHJMC;

	private Image NJMEDPLGNPG;

	private Animator KNLOEPNJDIK;

	private GFButton BHMBNPHKLKN;

	private RectTransform FPNBPIMEKFH;

	private RectTransform ODDAPEMABAE;

	private Text ALECGJNLLNK;

	private Text GEABHAKNBNK;

	public void HACMGHNIMIE()
	{
		uint num = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.player.charData.PAICNDDONKG;
		PIDNCFFGPAH dataById = LKPKEOCIFAI.ECKJMIPHPKB.GetDataById(num);
		if (dataById != null)
		{
			LMOJAIEHJMC.sprite = APCFNMEIDEM.CBCCOEEJCOB(dataById.HJANMMINPGN);
		}
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		NJMEDPLGNPG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgProgress");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		FPNBPIMEKFH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAdd");
		ODDAPEMABAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNum");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GEABHAKNBNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TimeAdd");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void EFNODPDPDBH()
	{
		float fillAmount = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.NEFNAJJKNHK();
		NJMEDPLGNPG.fillAmount = fillAmount;
		bool flag = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.PLFFMPBPBJJ();
		BHMBNPHKLKN.interactable = flag;
		if (!flag)
		{
			KNLOEPNJDIK.SetInteger("State", 2);
		}
		else if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.MHFOJBEMEEA())
		{
			KNLOEPNJDIK.SetInteger("State", 1);
		}
		else
		{
			KNLOEPNJDIK.SetInteger("State", 0);
		}
	}

	public void HMGLPNBAMIJ()
	{
		float fillAmount = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.NIAKLFMAMNG();
		NJMEDPLGNPG.fillAmount = fillAmount;
		bool flag = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.missionSkillChargeNum != 0;
		if (!flag)
		{
			KNLOEPNJDIK.SetInteger("State", 2);
		}
		else if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.MHFOJBEMEEA())
		{
			KNLOEPNJDIK.SetInteger("State", 1);
		}
		else
		{
			KNLOEPNJDIK.SetInteger("State", 0);
		}
		BHMBNPHKLKN.interactable = flag || !MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.MHFOJBEMEEA();
		ALECGJNLLNK.text = $"{MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.missionSkillChargeNum}";
	}

	public void DNFHALJBKAI()
	{
		Material dJJEAPHOLIM = AGAKLCLLJEN.IJHPDJCCLJE(NJMEDPLGNPG);
		AGAKLCLLJEN.MGHDDJJGMBG(dJJEAPHOLIM, "_Segments", MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.missionSkillData.IHDHNGABEDC);
		AGAKLCLLJEN.MGHDDJJGMBG(dJJEAPHOLIM, "_Rotation", 90f);
		ODDAPEMABAE.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public FBOOJMJLJJO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void CLIJIKDEBBL()
	{
		if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.missionSkillData != null)
		{
			LMOJAIEHJMC.sprite = APCFNMEIDEM.CBCCOEEJCOB(MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.missionSkillData.HJANMMINPGN);
		}
	}
}
