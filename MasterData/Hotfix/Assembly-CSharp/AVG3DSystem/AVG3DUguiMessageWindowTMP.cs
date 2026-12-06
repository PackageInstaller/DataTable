using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

namespace AVG3DSystem;

public class AVG3DUguiMessageWindowTMP : AVG3DUguiMessageWindow
{
	[SerializeField]
	private AVG3DTextMeshProNovelText textPro;

	[SerializeField]
	private AVG3DTextMeshProNovelText nameTextPro;

	private AVG3DUguiTextFadeTMP GOBMNMAAKJH;

	private bool FIGGPHFBGGE;

	private bool DODIOJALIDM;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton IIONNEKIAOB;

	private GFButton KCJKGAOLOFC;

	private GFButton MNNHGIKKGJP;

	private GFButton HCABFINJLFN;

	private GFButton FGGHLNEHCHH;

	private ScrollListChild BKCKJPCDKPH;

	private ScrollListChild DABBENFJMMI;

	private ScrollListChild DEFANKOPGBF;

	private ScrollListChild LCILMDFHHKC;

	private ScrollListChild KOBAKNAJOHL;

	private ScrollListChild MFNFCEPKHEC;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform NAHLIDPGGCC;

	private RectTransform KNOJBGGFKCC;

	private RectTransform ONIMNICLAAH;

	private Animator KNLOEPNJDIK;

	private RectTransform KNPGNGKDOJF;

	private RectTransform DCDAMMFCMNA;

	private RectTransform DOJEIBGMBOC;

	private RectTransform EDOGGLLBNCF;

	private RectTransform HFGHFMJGDEH;

	private Animator OHBFIBMEAPM;

	private RectTransform JMPHAIBJFKF;

	private RectTransform FPPALILKBKL;

	private GFButton CJEIGJMALJM;

	private RectTransform BGOOMKBLFIM;

	private RectTransform COMDBOCBDHM;

	public AVG3DTextMeshProNovelText FLGBPINEHEA => textPro;

	public AVG3DTextMeshProNovelText PINICLFFDGJ => nameTextPro;

	private void IGLKGKKCLEH(GameObject PJIBLJBPEAO)
	{
		if (engine.BAECKMHJHKB.MIOIPPFOFEG)
		{
			CPDOOBBJMNJ();
		}
	}

	private void GIJNFDDDMFE(GameObject PJIBLJBPEAO)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0003: Stack underflow*/ / /*Error near IL_0003: Stack underflow*/> 4)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0007: Stack underflow*/* /*Error near IL_0007: Stack underflow*/;
		/*Error near IL_0007: Unknown opcode: 0xFA*/;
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

	public override void EPAEMFLAKDN()
	{
		if ((bool)iconBrPage)
		{
			iconBrPage.SetActive(value: false);
		}
		if (!gameObject.name.Equals(AVG3DMessageWindowManager.defaultWindowName) && rootChildren != null && rootChildren.activeInHierarchy)
		{
			if (rootChildren.GetComponent<UIFadeOutHelper>() != null)
			{
				rootChildren.GetComponent<UIFadeOutHelper>().NLDOADIGHNG(UIFadeOutHelper.FadeOut, () =>
				{
					rootChildren.SetActive(value: false);
				});
			}
			else
			{
				rootChildren.SetActive(value: false);
			}
		}
		FGEKIDFIMBE = false;
	}

	private void PDFNNBGNCKF(GameObject PJIBLJBPEAO)
	{
		if (engine.BAECKMHJHKB.MIOIPPFOFEG)
		{
			AFCNKFAELJK.BAECKMHJHKB.FHOINIPDFLF.OEJCBBMJHLG();
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = gameObject.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		IIONNEKIAOB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ShowLog");
		KCJKGAOLOFC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Visual");
		MNNHGIKKGJP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AutoPlay");
		HCABFINJLFN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Skip");
		FGGHLNEHCHH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AllSkip");
		BKCKJPCDKPH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BtnTalk1");
		DABBENFJMMI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BtnTalk2");
		DEFANKOPGBF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BtnTalk3");
		LCILMDFHHKC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BtnTalk4");
		KOBAKNAJOHL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BtnTalk5");
		MFNFCEPKHEC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BtnTalk6");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		NAHLIDPGGCC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Skip");
		KNOJBGGFKCC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AllSkip");
		ONIMNICLAAH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDialogue");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		KNPGNGKDOJF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnVisual");
		DCDAMMFCMNA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnShowLog");
		DOJEIBGMBOC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnAutoPlay");
		EDOGGLLBNCF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBg");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		OHBFIBMEAPM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpBottom");
		JMPHAIBJFKF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDotDeco");
		FPPALILKBKL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnMeiling");
		CJEIGJMALJM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Meiling");
		BGOOMKBLFIM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Live2dLeft");
		COMDBOCBDHM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Live2dRight");
	}

	private void ILEGOGFJBDM(GameObject PJIBLJBPEAO)
	{
		if (engine.BAECKMHJHKB.MIOIPPFOFEG)
		{
			AFCNKFAELJK.BAECKMHJHKB.FHOINIPDFLF.HMBFGKANKEO();
		}
	}

	public override void JFDGPGHLCKL(Action JJKNCOLEFOO)
	{
		base.JFDGPGHLCKL(JJKNCOLEFOO);
	}

	private void EHEHHJFEGKB(GameObject PJIBLJBPEAO)
	{
		if (engine.BAECKMHJHKB.MIOIPPFOFEG)
		{
			AFCNKFAELJK.ECPIINKIICN();
		}
	}

	public override void BABMPDNKPJF(bool JLDANEKNAAH)
	{
		IGGOPKPLDMH = () =>
		{
			if (engine.MGBOHCMHCOJ.IPBIAMDJGJB == IIHAPHKNLBJ.NoText && AVG3DMessageWindowManager.OpenNoTextWindowName)
			{
				ONIMNICLAAH.KJKHOEOBEPE(JLDANEKNAAH: false);
				if (!FIGGPHFBGGE)
				{
					OHBFIBMEAPM.SetTrigger("FadeOut");
					FIGGPHFBGGE = true;
					DODIOJALIDM = false;
				}
			}
			JCKHCLDFIMG();
		};
		base.BABMPDNKPJF(JLDANEKNAAH);
		IIONNEKIAOB.KJKHOEOBEPE(JLDANEKNAAH: true);
		KCJKGAOLOFC.KJKHOEOBEPE(JLDANEKNAAH: true);
		MNNHGIKKGJP.KJKHOEOBEPE(JLDANEKNAAH: true);
		ONIMNICLAAH.KJKHOEOBEPE(JLDANEKNAAH: true);
		JMPHAIBJFKF.KJKHOEOBEPE(JLDANEKNAAH: false);
		DOJEIBGMBOC.KJKHOEOBEPE(engine.AKFBPHIKGDJ.LMAKKJFFLEA);
		DCDAMMFCMNA.KJKHOEOBEPE(engine.AKFBPHIKGDJ.CAEEIDKOHMD);
		FPPALILKBKL.KJKHOEOBEPE(engine.IBLHFEPPAHI.MetaData.HMIFHBNLBCM);
		NAHLIDPGGCC.KJKHOEOBEPE(AFCNKFAELJK.BAECKMHJHKB.FHOINIPDFLF.DGFNHEKFACP());
		HCABFINJLFN.KJKHOEOBEPE(AFCNKFAELJK.BAECKMHJHKB.FHOINIPDFLF.DGFNHEKFACP());
		KNOJBGGFKCC.KJKHOEOBEPE(AFCNKFAELJK.BAECKMHJHKB.FHOINIPDFLF.ICLPPCLADIF());
		FGGHLNEHCHH.KJKHOEOBEPE(AFCNKFAELJK.BAECKMHJHKB.FHOINIPDFLF.ICLPPCLADIF());
		if (JLDANEKNAAH)
		{
			OHBFIBMEAPM.gameObject.SetActive(value: true);
			if (FLGBPINEHEA != null && FLGBPINEHEA.gameObject.activeInHierarchy)
			{
				FLGBPINEHEA.MEGBENKDIPG("");
				FLGBPINEHEA.JGHIKIBDKHL(FEPNJMNBFFD: true);
			}
			if (PINICLFFDGJ != null && PINICLFFDGJ.gameObject.activeInHierarchy)
			{
				PINICLFFDGJ.MEGBENKDIPG("");
				PINICLFFDGJ.JGHIKIBDKHL(FEPNJMNBFFD: true);
			}
			if (engine.MGBOHCMHCOJ.IPBIAMDJGJB == IIHAPHKNLBJ.NoText)
			{
				if (AVG3DMessageWindowManager.OpenNoTextWindowName)
				{
					ONIMNICLAAH.KJKHOEOBEPE(JLDANEKNAAH: false);
				}
				else if (!FIGGPHFBGGE)
				{
					OHBFIBMEAPM.SetTrigger("FadeOut");
					FIGGPHFBGGE = true;
					DODIOJALIDM = false;
				}
			}
		}
		else
		{
			FIGGPHFBGGE = false;
			DODIOJALIDM = false;
		}
	}

	protected override void OFDHBJLHMGL(AVG3DPage LHKIBIICEFP)
	{
		if (!FLGBPINEHEA)
		{
			return;
		}
		if (GOBMNMAAKJH == null)
		{
			GOBMNMAAKJH = FLGBPINEHEA.gameObject.GetComponent<AVG3DUguiTextFadeTMP>();
		}
		if (GOBMNMAAKJH != null && LHKIBIICEFP.ILEMEAMLAIK)
		{
			FLGBPINEHEA.DDEJBFGDKLL();
			FLGBPINEHEA.JGHIKIBDKHL();
			if ((bool)PINICLFFDGJ)
			{
				PINICLFFDGJ.DDEJBFGDKLL();
				PINICLFFDGJ.JGHIKIBDKHL();
			}
			GOBMNMAAKJH.HBBBCLOIDPP();
		}
	}

	public override void EDFDMEOJLAM(bool LHAKAMMMCHM)
	{
		if (HCABFINJLFN.interactable != LHAKAMMMCHM)
		{
			HCABFINJLFN.interactable = LHAKAMMMCHM;
		}
	}

	public override void FANBMNGPLKC()
	{
		if ((bool)FLGBPINEHEA)
		{
			FLGBPINEHEA.FANBMNGPLKC();
		}
	}

	private void JCKHCLDFIMG()
	{
		MHCKECCEIAH.DCCGIKDBLPO(HCABFINJLFN).onClick = PDFNNBGNCKF;
		MHCKECCEIAH.DCCGIKDBLPO(FGGHLNEHCHH).onClick = ILEGOGFJBDM;
		MHCKECCEIAH.DCCGIKDBLPO(IIONNEKIAOB).onClick = GIJNFDDDMFE;
		MHCKECCEIAH.DCCGIKDBLPO(KCJKGAOLOFC).onClick = IGLKGKKCLEH;
		MHCKECCEIAH.DCCGIKDBLPO(MNNHGIKKGJP).onClick = EHEHHJFEGKB;
		MHCKECCEIAH.DCCGIKDBLPO(CJEIGJMALJM).onClick = OLKGCBFIGKC;
		DOJEIBGMBOC.KJKHOEOBEPE(engine.AKFBPHIKGDJ.LMAKKJFFLEA);
		AKJCBIGAPDJ(engine.AKFBPHIKGDJ.BLMIFFFMNDC);
		GMMEOOPKAOG(engine.DKNAPGFFHBI.IMFMKLGPHBM == 0);
		DCDAMMFCMNA.KJKHOEOBEPE(engine.AKFBPHIKGDJ.CAEEIDKOHMD);
		if (AFCNKFAELJK.BAECKMHJHKB.FHOINIPDFLF != null)
		{
			NAHLIDPGGCC.KJKHOEOBEPE(AFCNKFAELJK.BAECKMHJHKB.FHOINIPDFLF.DGFNHEKFACP());
			HCABFINJLFN.KJKHOEOBEPE(AFCNKFAELJK.BAECKMHJHKB.FHOINIPDFLF.DGFNHEKFACP());
			KNOJBGGFKCC.KJKHOEOBEPE(AFCNKFAELJK.BAECKMHJHKB.FHOINIPDFLF.ICLPPCLADIF());
			FGGHLNEHCHH.KJKHOEOBEPE(AFCNKFAELJK.BAECKMHJHKB.FHOINIPDFLF.ICLPPCLADIF());
		}
	}

	public override void FAGHHFMMNLH(AVG3DMessageWindowManager CJDHCHDNDEG)
	{
		base.FAGHHFMMNLH(CJDHCHDNDEG);
		if ((bool)FLGBPINEHEA)
		{
			NBKJLOJDEAA = FLGBPINEHEA.LFPLAOOIIHC;
		}
		if ((bool)PINICLFFDGJ)
		{
			GGMFDFEMGBK = PINICLFFDGJ.LFPLAOOIIHC;
		}
		CABFAEFNFJI();
		CPDJGDLPEBI = KNLOEPNJDIK;
		NIJCKENBIHJ();
	}

	public override void JMKFLBPPBNB(PJKAAPKBLLK CMGLDOCGDEA, float FBCEBIKDDKE = 0f)
	{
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
		if ((bool)PINICLFFDGJ)
		{
			PINICLFFDGJ.NCLCMIPCIAI((CMGLDOCGDEA.IDBHMFEEAAF == "###") ? "" : CMGLDOCGDEA.IDBHMFEEAAF, FBCEBIKDDKE);
		}
		JIBFIJMGOII jIBFIJMGOII = readColorMode;
		if (jIBFIJMGOII != JIBFIJMGOII.None && jIBFIJMGOII == JIBFIJMGOII.Change)
		{
			if ((bool)FLGBPINEHEA)
			{
				FLGBPINEHEA.LFPLAOOIIHC = (AFCNKFAELJK.HFHHKHIGFJG.LHEMLGHEDHP() ? readColor : NBKJLOJDEAA);
			}
			if ((bool)PINICLFFDGJ)
			{
				PINICLFFDGJ.LFPLAOOIIHC = (AFCNKFAELJK.HFHHKHIGFJG.LHEMLGHEDHP() ? readColor : GGMFDFEMGBK);
			}
		}
		if (engine.MGBOHCMHCOJ.IPBIAMDJGJB != IIHAPHKNLBJ.NoText)
		{
			JMPHAIBJFKF.KJKHOEOBEPE(JLDANEKNAAH: true);
			HFGHFMJGDEH.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (!DODIOJALIDM)
			{
				ONIMNICLAAH.KJKHOEOBEPE(JLDANEKNAAH: true);
				OHBFIBMEAPM.SetTrigger("FadeIn");
				DODIOJALIDM = true;
				FIGGPHFBGGE = false;
			}
		}
		FOLJHCFIPAA();
	}

	private void OLKGCBFIGKC(GameObject PJIBLJBPEAO)
	{
		if (engine.BAECKMHJHKB.MIOIPPFOFEG)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyMeilingSettingDialog, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
	}

	public override void EKELMLFAEFL()
	{
		base.EKELMLFAEFL();
		if ((bool)FLGBPINEHEA)
		{
			FLGBPINEHEA.EKELMLFAEFL();
		}
	}

	public override void NIJCKENBIHJ()
	{
		base.NIJCKENBIHJ();
		if ((bool)FLGBPINEHEA)
		{
			FLGBPINEHEA.NIJCKENBIHJ();
		}
		if ((bool)PINICLFFDGJ)
		{
			PINICLFFDGJ.NIJCKENBIHJ();
		}
		if (!gameObject.name.Equals(AVG3DMessageWindowManager.defaultWindowName) && rootChildren != null)
		{
			rootChildren.SetActive(value: false);
		}
		FGEKIDFIMBE = false;
		FIGGPHFBGGE = false;
		DODIOJALIDM = false;
	}

	[CompilerGenerated]
	private void DDOPGLKIJKE()
	{
		rootChildren.SetActive(value: false);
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

	[CompilerGenerated]
	private void IEECJMLOFEL()
	{
		if (engine.MGBOHCMHCOJ.IPBIAMDJGJB == IIHAPHKNLBJ.NoText && AVG3DMessageWindowManager.OpenNoTextWindowName)
		{
			ONIMNICLAAH.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (!FIGGPHFBGGE)
			{
				OHBFIBMEAPM.SetTrigger("FadeOut");
				FIGGPHFBGGE = true;
				DODIOJALIDM = false;
			}
		}
		JCKHCLDFIMG();
	}
}
