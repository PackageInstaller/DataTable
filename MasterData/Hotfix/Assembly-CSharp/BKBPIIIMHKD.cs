using System.Runtime.CompilerServices;
using CommonFrameWork;
using MiniGames.TpsShoot;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BKBPIIIMHKD
{
	private bool IJGAICFJAOB;

	private float MGDKBABICII;

	private float NIIFDJDJMNP = 2f;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton GMCAIFACNEO;

	private Image NNGEOFFJMIE;

	private AniTime APHIOGJBKGB;

	private RectTransform BIKDNDBOLHC;

	private RectTransform FPAAHPEGGEP;

	private Text PKFKHBDEMNG;

	private Image GBPKIOJKBPO;

	private Animator ACEIBPHJOCO;

	public void PGJADCCEKKB()
	{
		BDLEHLFJDAA missionSkillData = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.missionSkillData;
		ECBFEHIABAI curMissionData = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curMissionData;
		if (missionSkillData != null && curMissionData != null)
		{
			BIKDNDBOLHC.KJKHOEOBEPE(JLDANEKNAAH: false);
			FPAAHPEGGEP.KJKHOEOBEPE(JLDANEKNAAH: true);
			DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(596001);
			PKFKHBDEMNG.text = missionSkillData.LOFOELMBDBM.EFBNCCHMFCE;
			GBPKIOJKBPO.sprite = LAAOOEIGHKJ.CBCCOEEJCOB(curMissionData.KOEOHACHIOF);
			IJGAICFJAOB = true;
			MGDKBABICII = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
			AGHHMENBCAK(IDJOLHPECMD: true);
			ACEIBPHJOCO.SetInteger("Skill", 1);
		}
	}

	public void LGHHAJCCLMA()
	{
		PIDNCFFGPAH charSkillData = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.charSkillData;
		if (charSkillData != null)
		{
			BIKDNDBOLHC.KJKHOEOBEPE(JLDANEKNAAH: false);
			FPAAHPEGGEP.KJKHOEOBEPE(JLDANEKNAAH: true);
			DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(596029);
			PKFKHBDEMNG.text = charSkillData.LOFOELMBDBM.EFBNCCHMFCE;
			GBPKIOJKBPO.sprite = LAAOOEIGHKJ.CBCCOEEJCOB(charSkillData.HJANMMINPGN);
			IJGAICFJAOB = true;
			MGDKBABICII = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
			AGHHMENBCAK(IDJOLHPECMD: true);
			ACEIBPHJOCO.SetInteger("Skill", 1);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GMCAIFACNEO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TpsShootSkillTipItem");
		NNGEOFFJMIE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgAvatar");
		APHIOGJBKGB = EBPOFLJGDIC.GMBACJEEACH<AniTime>("mAniTime_Root");
		BIKDNDBOLHC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAvatar");
		FPAAHPEGGEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSkill");
		PKFKHBDEMNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_1");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		ACEIBPHJOCO = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_TpsShootSkillTipItem");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public BKBPIIIMHKD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void Update()
	{
		if (IJGAICFJAOB && MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime - MGDKBABICII >= NIIFDJDJMNP)
		{
			IJGAICFJAOB = false;
			APHIOGJBKGB.NLDOADIGHNG("FadeOut", () =>
			{
				AGHHMENBCAK(IDJOLHPECMD: false);
			});
		}
	}

	[CompilerGenerated]
	private void MKIOAAMFPKG()
	{
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public void MHEEICBDOEE()
	{
	}
}
