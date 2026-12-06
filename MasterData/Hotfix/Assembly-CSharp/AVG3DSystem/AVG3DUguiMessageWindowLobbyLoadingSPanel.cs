using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

namespace AVG3DSystem;

public class AVG3DUguiMessageWindowLobbyLoadingSPanel : AVG3DUguiMessageWindow
{
	[SerializeField]
	private AVG3DTextMeshProNovelText textPro;

	[SerializeField]
	private TMP_Text textPro1;

	[SerializeField]
	private TMP_Text textPro2;

	private AVG3DUguiTextFadeTMP GOBMNMAAKJH;

	private LuaBindingNew EBPOFLJGDIC;

	private Text PNDCIAEAIHM;

	private Button GDAFPBPJKPG;

	private Animator KNLOEPNJDIK;

	private RectTransform CEFANBCGBMJ;

	private RectTransform NAEPFFPGOLL;

	private RectTransform NOGLLCOBODM;

	private SmoothMask CPHHBKPDAJC;

	private SmoothMask EPAPCFBPJNJ;

	private SmoothMask DBADGLHNPFA;

	private GFButton HCABFINJLFN;

	private RectTransform CDJGOMODJAB;

	private RectTransform HDIHOHEIMMG;

	private RectTransform BEDBNOBALKJ;

	private RectTransform IMPFBHIMDPF;

	private RectTransform GOAOPLGCHIO;

	private Text APJGJEEANEN;

	private Text DPEHJGDKKHL;

	private Text BCBJLFDENNM;

	private RectTransform DDKJEHBNIIB;

	private RectTransform NAHLIDPGGCC;

	public AVG3DTextMeshProNovelText FLGBPINEHEA => textPro;

	public override void JMKFLBPPBNB(PJKAAPKBLLK CMGLDOCGDEA, float FBCEBIKDDKE = 0f)
	{
		if (!GOAOPLGCHIO.gameObject.activeSelf)
		{
			GOAOPLGCHIO.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else if (!IMPFBHIMDPF.gameObject.activeSelf)
		{
			IMPFBHIMDPF.KJKHOEOBEPE(JLDANEKNAAH: true);
			textPro2.SetText(FLGBPINEHEA.NHEIJLGMBFL.DPNNMBAJPLN);
		}
		else
		{
			BEDBNOBALKJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			textPro1.SetText(textPro2.text);
			textPro2.SetText(FLGBPINEHEA.NHEIJLGMBFL.DPNNMBAJPLN);
		}
		if ((bool)FLGBPINEHEA)
		{
			AVG3DUguiManager.LAKABAJICPP pageShowType = AFCNKFAELJK.HFHHKHIGFJG.PageShowType;
			if ((uint)pageShowType <= 1u)
			{
				FLGBPINEHEA.AEEJFHGELBC(CMGLDOCGDEA.ODABMLGKIBL, FBCEBIKDDKE);
			}
			if (GOBMNMAAKJH == null)
			{
				GOBMNMAAKJH = FLGBPINEHEA.gameObject.GetComponent<AVG3DUguiTextFadeTMP>();
			}
			if (GOBMNMAAKJH != null)
			{
				GOBMNMAAKJH.OMPKOFAEFDO = AFCNKFAELJK.AKFBPHIKGDJ.FGFJPNIGAIG();
			}
		}
		JIBFIJMGOII jIBFIJMGOII = readColorMode;
		if (jIBFIJMGOII != JIBFIJMGOII.None && jIBFIJMGOII == JIBFIJMGOII.Change && (bool)FLGBPINEHEA)
		{
			FLGBPINEHEA.LFPLAOOIIHC = (AFCNKFAELJK.HFHHKHIGFJG.LHEMLGHEDHP() ? readColor : NBKJLOJDEAA);
		}
		FOLJHCFIPAA();
	}

	public override void EPAEMFLAKDN()
	{
		if ((bool)iconBrPage)
		{
			iconBrPage.SetActive(value: false);
		}
		if (!gameObject.name.Equals(AVG3DMessageWindowManager.defaultWindowName) && rootChildren != null)
		{
			rootChildren.SetActive(value: false);
		}
		FGEKIDFIMBE = false;
	}

	[CompilerGenerated]
	private void DANNOBEDPDL(GameObject BPHHALPPCME)
	{
		if (engine.BAECKMHJHKB.MIOIPPFOFEG)
		{
			AFCNKFAELJK.BAECKMHJHKB.FHOINIPDFLF.OEJCBBMJHLG();
		}
	}

	protected override void BCEKAAGLJID()
	{
		if (DOGHIDEMFJP && AFCNKFAELJK.CAEHMHJDEHC.OFCHBADIANN == AVG3DUguiManager.OFJFAOGFNBD.Default)
		{
			if (AFCNKFAELJK.CAEHMHJDEHC.ILIAOPELLPH && (bool)FLGBPINEHEA)
			{
				FLGBPINEHEA.FGCFICIFPEG = AFCNKFAELJK.HFHHKHIGFJG.CGCGNAAIPCI;
			}
			FOLJHCFIPAA();
		}
	}

	public override void FANBMNGPLKC()
	{
		if ((bool)FLGBPINEHEA)
		{
			FLGBPINEHEA.FANBMNGPLKC();
		}
	}

	public override void FAGHHFMMNLH(AVG3DMessageWindowManager CJDHCHDNDEG)
	{
		base.FAGHHFMMNLH(CJDHCHDNDEG);
		if ((bool)FLGBPINEHEA)
		{
			NBKJLOJDEAA = FLGBPINEHEA.LFPLAOOIIHC;
		}
		CABFAEFNFJI();
		CPDJGDLPEBI = KNLOEPNJDIK;
		NIJCKENBIHJ();
	}

	protected override void FOLJHCFIPAA()
	{
		switch (AFCNKFAELJK.HFHHKHIGFJG.PageShowType)
		{
		case AVG3DUguiManager.LAKABAJICPP.Normal:
			HKMOMIGPOLN(iconBrPage, !AFCNKFAELJK.HFHHKHIGFJG.CLHDGOPDAPO);
			break;
		case AVG3DUguiManager.LAKABAJICPP.Timeline:
			HKMOMIGPOLN(iconBrPage, JLDANEKNAAH: false);
			break;
		}
	}

	[CompilerGenerated]
	private void OKLAEKDEBOP()
	{
		JCKHCLDFIMG();
	}

	protected override void OFDHBJLHMGL(AVG3DPage LHKIBIICEFP)
	{
		if ((bool)FLGBPINEHEA)
		{
			if (GOBMNMAAKJH == null)
			{
				GOBMNMAAKJH = FLGBPINEHEA.gameObject.GetComponent<AVG3DUguiTextFadeTMP>();
			}
			if (GOBMNMAAKJH != null && LHKIBIICEFP.ILEMEAMLAIK)
			{
				FLGBPINEHEA.DDEJBFGDKLL();
				FLGBPINEHEA.JGHIKIBDKHL();
				GOBMNMAAKJH.HBBBCLOIDPP();
			}
		}
	}

	public override void NIJCKENBIHJ()
	{
		base.NIJCKENBIHJ();
		if ((bool)FLGBPINEHEA)
		{
			FLGBPINEHEA.NIJCKENBIHJ();
		}
		if (!gameObject.name.Equals(AVG3DMessageWindowManager.defaultWindowName) && rootChildren != null)
		{
			rootChildren.SetActive(value: false);
		}
		FGEKIDFIMBE = false;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = gameObject.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		PNDCIAEAIHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		CEFANBCGBMJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Coffee");
		NAEPFFPGOLL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Broom");
		NOGLLCOBODM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Pan");
		CPHHBKPDAJC = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpBar_Broom");
		EPAPCFBPJNJ = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpBar_Pan");
		DBADGLHNPFA = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpBar_Coffee");
		HCABFINJLFN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Skip");
		CDJGOMODJAB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tip");
		HDIHOHEIMMG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBuffTip");
		BEDBNOBALKJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tip1");
		IMPFBHIMDPF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tip2");
		GOAOPLGCHIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tip3");
		APJGJEEANEN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip1");
		DPEHJGDKKHL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip2");
		BCBJLFDENNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip3");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		NAHLIDPGGCC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Skip");
	}

	public override void EKELMLFAEFL()
	{
		base.EKELMLFAEFL();
		if ((bool)FLGBPINEHEA)
		{
			FLGBPINEHEA.EKELMLFAEFL();
		}
	}

	protected override void HKMOMIGPOLN(GameObject HJANMMINPGN, bool JLDANEKNAAH)
	{
		if (HJANMMINPGN == null)
		{
			return;
		}
		if (!AFCNKFAELJK.CAEHMHJDEHC.ILIAOPELLPH)
		{
			HJANMMINPGN.SetActive(value: false);
			return;
		}
		HJANMMINPGN.SetActive(!AFCNKFAELJK.AKFBPHIKGDJ.LOBBBCCNBKF & JLDANEKNAAH);
		if (JLDANEKNAAH && isLinkPositionIconBrPage)
		{
			HJANMMINPGN.transform.localPosition = FLGBPINEHEA.BFGPLOJFKFM;
		}
	}

	public override void EDFDMEOJLAM(bool LHAKAMMMCHM)
	{
		if (HCABFINJLFN.interactable != LHAKAMMMCHM)
		{
			HCABFINJLFN.interactable = LHAKAMMMCHM;
		}
	}

	public override void BABMPDNKPJF(bool JLDANEKNAAH)
	{
		IGGOPKPLDMH = () =>
		{
			JCKHCLDFIMG();
		};
		NAHLIDPGGCC.KJKHOEOBEPE(AFCNKFAELJK.BAECKMHJHKB.FHOINIPDFLF.DGFNHEKFACP());
		HCABFINJLFN.KJKHOEOBEPE(AFCNKFAELJK.BAECKMHJHKB.FHOINIPDFLF.DGFNHEKFACP());
		NAEPFFPGOLL.KJKHOEOBEPE(JLDANEKNAAH: false);
		base.BABMPDNKPJF(JLDANEKNAAH);
		if (JLDANEKNAAH)
		{
			CDJGOMODJAB.KJKHOEOBEPE(JLDANEKNAAH: false);
			HDIHOHEIMMG.KJKHOEOBEPE(JLDANEKNAAH: true);
			BEDBNOBALKJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			IMPFBHIMDPF.KJKHOEOBEPE(JLDANEKNAAH: false);
			GOAOPLGCHIO.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (FLGBPINEHEA != null && FLGBPINEHEA.gameObject.activeInHierarchy)
			{
				FLGBPINEHEA.MEGBENKDIPG(" ");
				FLGBPINEHEA.JGHIKIBDKHL(FEPNJMNBFFD: true);
			}
		}
	}

	private void JCKHCLDFIMG()
	{
		NAHLIDPGGCC.KJKHOEOBEPE(AFCNKFAELJK.BAECKMHJHKB.FHOINIPDFLF.DGFNHEKFACP());
		HCABFINJLFN.KJKHOEOBEPE(AFCNKFAELJK.BAECKMHJHKB.FHOINIPDFLF.DGFNHEKFACP());
		MHCKECCEIAH.DCCGIKDBLPO(HCABFINJLFN).onClick = (GameObject BPHHALPPCME) =>
		{
			if (engine.BAECKMHJHKB.MIOIPPFOFEG)
			{
				AFCNKFAELJK.BAECKMHJHKB.FHOINIPDFLF.OEJCBBMJHLG();
			}
		};
	}
}
