using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

namespace AVG3DSystem;

public class AVG3DUguiMessageWindowLobbyPlotAvg : AVG3DUguiMessageWindow
{
	[SerializeField]
	private AVG3DTextMeshProNovelText textPro;

	[SerializeField]
	private AVG3DTextMeshProNovelText nameTextPro;

	private AVG3DUguiTextFadeTMP GOBMNMAAKJH;

	private bool FIGGPHFBGGE;

	private bool DODIOJALIDM;

	private AJKNCHEJGEA KDAHALFKHFE;

	private bool NEJKDKMFGGB;

	private bool PJKEFBGOFJK;

	private bool NFIBOKAFNBM;

	private AJKNCHEJGEA KADMKJLLEBP;

	private uint MKNGBNHOFAO;

	private bool PFDKDMLOFLC;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton HCABFINJLFN;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private RectTransform OGMAMEIPADH;

	private RectTransform BANMAPIFICH;

	private RectTransform OKLDBLBAHGG;

	private RectTransform MLOABHJEPEE;

	private Text DCLHIBHKHKB;

	private RectTransform DCDAMMFCMNA;

	private GFButton IIONNEKIAOB;

	private RectTransform NAHLIDPGGCC;

	private RectTransform GNKEGNGFDKH;

	private Animator KNLOEPNJDIK;

	private RectTransform PCHNICBJBHH;

	private RectTransform GNPECIAKBHE;

	private RectTransform JLFPCPPABAN;

	private Animator PNGHEMJMHNG;

	private GFButton FIMGLKGAPBB;

	private RectTransform BDPPCNAAPOA;

	private GFButton NJKHFNOFJOI;

	private RectTransform GEHKKECOABJ;

	private RectTransform KJKAMEKDEBF;

	private Text AGNAHENLAMG;

	private Animator BOFPBFPPNKC;

	public AVG3DTextMeshProNovelText FLGBPINEHEA => textPro;

	public AVG3DTextMeshProNovelText PINICLFFDGJ => nameTextPro;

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

	[CompilerGenerated]
	private void KAGMBPPHDKD(object BPHHALPPCME)
	{
		if (engine.Paused)
		{
			return;
		}
		int num = (int)(engine.IBLHFEPPAHI.MetaData.IHIKHPGJBMM - engine.FJGEBJEBPJG.LOKNOGHDFLN());
		if (0 < num)
		{
			MKNGBNHOFAO = (uint)num;
			DCLHIBHKHKB.text = NJLJGIPKOMP.APGLGPIHFEF(MKNGBNHOFAO);
		}
		else
		{
			MKNGBNHOFAO = 0u;
			DCLHIBHKHKB.text = NJLJGIPKOMP.APGLGPIHFEF(MKNGBNHOFAO);
		}
		if (0 > num)
		{
			OKLDBLBAHGG.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (KADMKJLLEBP != null)
			{
				KADMKJLLEBP.OFCHJEBIIKP();
				KADMKJLLEBP = null;
			}
			if (engine.IBLHFEPPAHI.MetaData != null && engine.IBLHFEPPAHI.MetaData.APGHCIACPMD != null)
			{
				engine.IBLHFEPPAHI.MetaData.APGHCIACPMD(new BIMHIAPDNGO.ALGGFIHAGHD());
			}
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

	private void FNGNNBIAFNC()
	{
		PFDKDMLOFLC = true;
		FLNCHNHOKFO(KeyCode.Escape, NLHEFBAELJH);
	}

	[CompilerGenerated]
	private void OEEDBOMHABB(object BPHHALPPCME)
	{
		BOFPBFPPNKC.SetTrigger("FadeOut");
		KDAHALFKHFE = null;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = gameObject.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HCABFINJLFN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Skip");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		OGMAMEIPADH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTop");
		BANMAPIFICH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnBack");
		OKLDBLBAHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Time");
		MLOABHJEPEE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Name");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		DCDAMMFCMNA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnShowLog");
		IIONNEKIAOB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ShowLog");
		NAHLIDPGGCC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Skip");
		GNKEGNGFDKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAudioText");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		PCHNICBJBHH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnHome");
		GNPECIAKBHE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnDescription");
		JLFPCPPABAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDescribe");
		PNGHEMJMHNG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpAudioText");
		FIMGLKGAPBB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Sound");
		BDPPCNAAPOA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnSound");
		NJKHFNOFJOI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_PowerSaving");
		GEHKKECOABJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnPowerSaving");
		KJKAMEKDEBF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bubble");
		AGNAHENLAMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Model");
		BOFPBFPPNKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Bubble");
	}

	private void HDCGINBPIAJ()
	{
		if (!PJKEFBGOFJK)
		{
			PJKEFBGOFJK = true;
			Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.AsmrParameterSet, JOHOPKFOFLE);
		}
	}

	private void JOHOPKFOFLE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		JOHOPKFOFLE(IHIJNGMLPPK.NGKDJOAJPGD as string);
	}

	private void CNHLLJBGBKL()
	{
		if (!NEJKDKMFGGB)
		{
			NEJKDKMFGGB = true;
			Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DToggleUI, DEDGJOJGGBI);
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

	private void KBLIDFDGDNO(GameObject PJIBLJBPEAO)
	{
		if (engine.BAECKMHJHKB.MIOIPPFOFEG)
		{
			HHCFMHOJEKC.GNLFGDLNCEJ lCHDHKPOFMB = new HHCFMHOJEKC.GNLFGDLNCEJ();
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyASMRPowerSavingDialog, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
	}

	private void IPLBNCOKCDG()
	{
		PFDKDMLOFLC = false;
		BJEJFHPLBJF(KeyCode.Escape);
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

	private void HDMBLCKMDAE()
	{
		if (PJKEFBGOFJK)
		{
			PJKEFBGOFJK = false;
			Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.AsmrParameterSet, JOHOPKFOFLE);
		}
	}

	public override void JMKFLBPPBNB(PJKAAPKBLLK CMGLDOCGDEA, float FBCEBIKDDKE = 0f)
	{
		if ((bool)FLGBPINEHEA)
		{
			AVG3DUguiManager.LAKABAJICPP pageShowType = AFCNKFAELJK.HFHHKHIGFJG.PageShowType;
			if ((uint)pageShowType <= 1u)
			{
				FLGBPINEHEA.AEEJFHGELBC(CMGLDOCGDEA.ODABMLGKIBL, FBCEBIKDDKE);
				if (CMGLDOCGDEA.ODABMLGKIBL.DPNNMBAJPLN == "" || CMGLDOCGDEA.ODABMLGKIBL.DPNNMBAJPLN == " ")
				{
					JLFPCPPABAN.KJKHOEOBEPE(JLDANEKNAAH: false);
				}
				else
				{
					JLFPCPPABAN.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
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
		FOLJHCFIPAA();
	}

	private void GOOCNGHFCMO()
	{
		if (engine.BAECKMHJHKB.MIOIPPFOFEG && !PFDKDMLOFLC)
		{
			FNGNNBIAFNC();
		}
	}

	private void FPACMHCIAJP(GameObject PJIBLJBPEAO)
	{
		if (engine.BAECKMHJHKB.MIOIPPFOFEG && !engine.IBLHFEPPAHI.MetaData.LCKMGCLKDGK)
		{
			BIMHIAPDNGO.MAJPIPOEAFN mAJPIPOEAFN = new BIMHIAPDNGO.MAJPIPOEAFN();
			mAJPIPOEAFN.HAGMJNENMFP = MKNGBNHOFAO;
			if (engine.IBLHFEPPAHI.MetaData != null && engine.IBLHFEPPAHI.MetaData.JFPLKKFDFMI != null)
			{
				LoggerHelper.Info("AVG3D AVG3DUguiMessageWindowLobbyPlotAvg CloseClick");
				engine.IBLHFEPPAHI.MetaData.JFPLKKFDFMI(mAJPIPOEAFN);
			}
			else
			{
				AFCNKFAELJK.JFBBAACJADL();
			}
		}
	}

	public override void NIJCKENBIHJ()
	{
		base.NIJCKENBIHJ();
		OEFKIPPIKBI();
		MKNGBNHOFAO = 0u;
		FIGGPHFBGGE = false;
		DODIOJALIDM = false;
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
		if (KADMKJLLEBP != null)
		{
			KADMKJLLEBP.OFCHJEBIIKP();
		}
		KDAHALFKHFE?.OFCHJEBIIKP();
		KDAHALFKHFE = null;
		KADMKJLLEBP = null;
		NFIBOKAFNBM = false;
		PFDKDMLOFLC = false;
		IPLBNCOKCDG();
	}

	private void JDFEJOGGDGK(GameObject PJIBLJBPEAO)
	{
		if (engine.BAECKMHJHKB.MIOIPPFOFEG)
		{
			NJFKDEONIIF.BDEOLEABNCF lCHDHKPOFMB = new NJFKDEONIIF.BDEOLEABNCF();
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbySetSoundDialog, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
	}

	private void DEDGJOJGGBI(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.PGLIFEADPLM is EJCGEHCEBMA { OKDLBOBNMEI: EIEIEILNICM.SkipButton } eJCGEHCEBMA)
		{
			NAHLIDPGGCC.KJKHOEOBEPE(eJCGEHCEBMA.HAMJCPFIONN);
		}
	}

	[CompilerGenerated]
	private void DBMPPPEGNEG()
	{
		JCKHCLDFIMG();
	}

	public override void FANBMNGPLKC()
	{
		if ((bool)FLGBPINEHEA)
		{
			FLGBPINEHEA.FANBMNGPLKC();
			IPLBNCOKCDG();
		}
	}

	protected override void BCEKAAGLJID()
	{
		if (!DOGHIDEMFJP || engine.Paused)
		{
			return;
		}
		if (AFCNKFAELJK.CAEHMHJDEHC.OFCHBADIANN == AVG3DUguiManager.OFJFAOGFNBD.Default)
		{
			if (AFCNKFAELJK.CAEHMHJDEHC.ILIAOPELLPH && (bool)FLGBPINEHEA)
			{
				FLGBPINEHEA.FGCFICIFPEG = AFCNKFAELJK.HFHHKHIGFJG.CGCGNAAIPCI;
			}
			FOLJHCFIPAA();
		}
		if (engine.MGBOHCMHCOJ.IPBIAMDJGJB == IIHAPHKNLBJ.ASMR)
		{
			if (KADMKJLLEBP == null && !NFIBOKAFNBM && engine.BAECKMHJHKB.HPLPHLEFEFM != null && engine.BAECKMHJHKB.HPLPHLEFEFM.JIHMJKMMILL.Contains(engine.IBLHFEPPAHI.MetaData.AGGDDIOIAMJ))
			{
				GMBABDPHHIL();
			}
			GOOCNGHFCMO();
		}
		else if (engine.MGBOHCMHCOJ.IPBIAMDJGJB == IIHAPHKNLBJ.TwoPeopleInteraction)
		{
			GOOCNGHFCMO();
		}
		else if (KADMKJLLEBP != null)
		{
			KADMKJLLEBP.OFCHJEBIIKP();
			KADMKJLLEBP = null;
			NFIBOKAFNBM = false;
		}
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

	public override void EDFDMEOJLAM(bool LHAKAMMMCHM)
	{
		if (HCABFINJLFN.interactable != LHAKAMMMCHM)
		{
			HCABFINJLFN.interactable = LHAKAMMMCHM;
		}
	}

	private void OEFKIPPIKBI()
	{
		if (NEJKDKMFGGB)
		{
			NEJKDKMFGGB = false;
			Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DToggleUI, DEDGJOJGGBI);
		}
	}

	public override void BABMPDNKPJF(bool JLDANEKNAAH)
	{
		IGGOPKPLDMH = () =>
		{
			JCKHCLDFIMG();
		};
		base.BABMPDNKPJF(JLDANEKNAAH);
		if (JLDANEKNAAH)
		{
			CNHLLJBGBKL();
			if (FLGBPINEHEA != null)
			{
				_ = FLGBPINEHEA.gameObject.activeInHierarchy;
			}
			if (PINICLFFDGJ != null && PINICLFFDGJ.gameObject.activeInHierarchy)
			{
				PINICLFFDGJ.MEGBENKDIPG("");
				PINICLFFDGJ.JGHIKIBDKHL(FEPNJMNBFFD: true);
			}
			if (engine.MGBOHCMHCOJ.IPBIAMDJGJB == IIHAPHKNLBJ.NoText)
			{
				if (!FIGGPHFBGGE)
				{
					PNGHEMJMHNG.SetTrigger("FadeOut");
					FIGGPHFBGGE = true;
					DODIOJALIDM = false;
				}
			}
			else if (!DODIOJALIDM)
			{
				if (!AVG3DMessageWindowManager.OpenDefaultWindowName)
				{
					PNGHEMJMHNG.SetTrigger("FadeIn");
				}
				DODIOJALIDM = true;
				FIGGPHFBGGE = false;
			}
			if (engine.MGBOHCMHCOJ.IPBIAMDJGJB == IIHAPHKNLBJ.ASMR)
			{
				HDCGINBPIAJ();
			}
		}
		else
		{
			OEFKIPPIKBI();
			if (engine.MGBOHCMHCOJ.IPBIAMDJGJB == IIHAPHKNLBJ.ASMR)
			{
				HDMBLCKMDAE();
			}
		}
	}

	private void JCKHCLDFIMG()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(HCABFINJLFN).onClick = PDFNNBGNCKF;
		MHCKECCEIAH.DCCGIKDBLPO(IIONNEKIAOB).onClick = GIJNFDDDMFE;
		MHCKECCEIAH.DCCGIKDBLPO(FIMGLKGAPBB).onClick = JDFEJOGGDGK;
		MHCKECCEIAH.DCCGIKDBLPO(NJKHFNOFJOI).onClick = KBLIDFDGDNO;
		NAHLIDPGGCC.KJKHOEOBEPE(AFCNKFAELJK.BAECKMHJHKB.FHOINIPDFLF.DGFNHEKFACP());
		LoggerHelper.Info($"engine.MessageWindowManager.CurrentUIType = {engine.MGBOHCMHCOJ.IPBIAMDJGJB}");
		if (engine.MGBOHCMHCOJ.IPBIAMDJGJB == IIHAPHKNLBJ.ASMR)
		{
			OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: true);
			MKFMPMFFOLA.KJKHOEOBEPE(JLDANEKNAAH: false);
			HKOJPDINBFE.KJKHOEOBEPE(JLDANEKNAAH: false);
			DCDAMMFCMNA.KJKHOEOBEPE(engine.AKFBPHIKGDJ.CAEEIDKOHMD);
			NLHEFBAELJH.KJKHOEOBEPE(JLDANEKNAAH: true);
			BDPPCNAAPOA.KJKHOEOBEPE(JLDANEKNAAH: true);
			FIMGLKGAPBB.KJKHOEOBEPE(JLDANEKNAAH: true);
			GEHKKECOABJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			NJKHFNOFJOI.KJKHOEOBEPE(JLDANEKNAAH: true);
			JOHOPKFOFLE(MEFPBKDAJMD.FBOIDJEJFNP());
			MEFPBKDAJMD.AMOOCLJDIKP();
			if (KADMKJLLEBP != null && NFIBOKAFNBM)
			{
				OKLDBLBAHGG.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else
			{
				OKLDBLBAHGG.KJKHOEOBEPE(JLDANEKNAAH: false);
				MKNGBNHOFAO = engine.IBLHFEPPAHI.MetaData.IHIKHPGJBMM;
			}
			GOOCNGHFCMO();
		}
		else if (engine.MGBOHCMHCOJ.IPBIAMDJGJB == IIHAPHKNLBJ.TwoPeopleInteraction)
		{
			OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: true);
			MKFMPMFFOLA.KJKHOEOBEPE(JLDANEKNAAH: false);
			HKOJPDINBFE.KJKHOEOBEPE(JLDANEKNAAH: false);
			DCDAMMFCMNA.KJKHOEOBEPE(engine.AKFBPHIKGDJ.CAEEIDKOHMD);
			NLHEFBAELJH.KJKHOEOBEPE(JLDANEKNAAH: true);
			OKLDBLBAHGG.KJKHOEOBEPE(JLDANEKNAAH: false);
			BDPPCNAAPOA.KJKHOEOBEPE(JLDANEKNAAH: false);
			FIMGLKGAPBB.KJKHOEOBEPE(JLDANEKNAAH: false);
			GEHKKECOABJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			NJKHFNOFJOI.KJKHOEOBEPE(JLDANEKNAAH: false);
			GOOCNGHFCMO();
		}
		else if (engine.MGBOHCMHCOJ.IPBIAMDJGJB == IIHAPHKNLBJ.NoText)
		{
			OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: true);
			MKFMPMFFOLA.KJKHOEOBEPE(JLDANEKNAAH: false);
			HKOJPDINBFE.KJKHOEOBEPE(JLDANEKNAAH: false);
			DCDAMMFCMNA.KJKHOEOBEPE(engine.AKFBPHIKGDJ.CAEEIDKOHMD);
			NLHEFBAELJH.KJKHOEOBEPE(JLDANEKNAAH: true);
			OKLDBLBAHGG.KJKHOEOBEPE(JLDANEKNAAH: false);
			BDPPCNAAPOA.KJKHOEOBEPE(JLDANEKNAAH: false);
			FIMGLKGAPBB.KJKHOEOBEPE(JLDANEKNAAH: false);
			GEHKKECOABJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			NJKHFNOFJOI.KJKHOEOBEPE(JLDANEKNAAH: false);
			GOOCNGHFCMO();
		}
		else
		{
			if (KADMKJLLEBP != null)
			{
				KADMKJLLEBP.OFCHJEBIIKP();
				KADMKJLLEBP = null;
				NFIBOKAFNBM = false;
			}
			OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (engine.IBLHFEPPAHI.MetaData.JINNJEGELDP)
		{
			NLHEFBAELJH.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (engine.IBLHFEPPAHI.MetaData.PKHEHCPBCPC)
		{
			DCDAMMFCMNA.KJKHOEOBEPE(JLDANEKNAAH: false);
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

	private void GMBABDPHHIL()
	{
		if (KADMKJLLEBP != null)
		{
			KADMKJLLEBP.OFCHJEBIIKP();
			KADMKJLLEBP = null;
			NFIBOKAFNBM = false;
		}
		if (!DOGHIDEMFJP)
		{
			return;
		}
		if (engine != null && engine.FJGEBJEBPJG != null)
		{
			engine.FJGEBJEBPJG.AALEIBPBFPL();
			engine.FJGEBJEBPJG.Reset();
		}
		OKLDBLBAHGG.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (engine.IBLHFEPPAHI.MetaData != null)
		{
			DCLHIBHKHKB.text = NJLJGIPKOMP.APGLGPIHFEF(engine.IBLHFEPPAHI.MetaData.IHIKHPGJBMM);
		}
		NFIBOKAFNBM = true;
		if (engine.IBLHFEPPAHI.MetaData != null)
		{
			_ = engine.IBLHFEPPAHI.MetaData.IHIKHPGJBMM;
		}
		KADMKJLLEBP = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPHHALPPCME) =>
		{
			if (!engine.Paused)
			{
				int num = (int)(engine.IBLHFEPPAHI.MetaData.IHIKHPGJBMM - engine.FJGEBJEBPJG.LOKNOGHDFLN());
				if (0 < num)
				{
					MKNGBNHOFAO = (uint)num;
					DCLHIBHKHKB.text = NJLJGIPKOMP.APGLGPIHFEF(MKNGBNHOFAO);
				}
				else
				{
					MKNGBNHOFAO = 0u;
					DCLHIBHKHKB.text = NJLJGIPKOMP.APGLGPIHFEF(MKNGBNHOFAO);
				}
				if (0 > num)
				{
					OKLDBLBAHGG.KJKHOEOBEPE(JLDANEKNAAH: false);
					if (KADMKJLLEBP != null)
					{
						KADMKJLLEBP.OFCHJEBIIKP();
						KADMKJLLEBP = null;
					}
					if (engine.IBLHFEPPAHI.MetaData != null && engine.IBLHFEPPAHI.MetaData.APGHCIACPMD != null)
					{
						engine.IBLHFEPPAHI.MetaData.APGHCIACPMD(new BIMHIAPDNGO.ALGGFIHAGHD());
					}
				}
			}
		}, null, -1);
	}

	private void PDFNNBGNCKF(GameObject PJIBLJBPEAO)
	{
		if (engine.BAECKMHJHKB.MIOIPPFOFEG)
		{
			AFCNKFAELJK.BAECKMHJHKB.FHOINIPDFLF.OEJCBBMJHLG();
		}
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

	private void JOHOPKFOFLE(string DHMDGHJLEGJ)
	{
		AGNAHENLAMG.text = DHMDGHJLEGJ;
		if (KDAHALFKHFE == null)
		{
			KJKAMEKDEBF.KJKHOEOBEPE(JLDANEKNAAH: false);
			KJKAMEKDEBF.KJKHOEOBEPE(JLDANEKNAAH: true);
			KDAHALFKHFE = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(3f, (object BPHHALPPCME) =>
			{
				BOFPBFPPNKC.SetTrigger("FadeOut");
				KDAHALFKHFE = null;
			});
		}
	}
}
