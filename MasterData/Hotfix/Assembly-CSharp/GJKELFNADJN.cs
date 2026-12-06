using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GJKELFNADJN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum BFIKAEIDBMH
	{
		Cafe,
		Cook,
		Building
	}

	public class BEBHKHNHPJM
	{
		public BFIKAEIDBMH GOKAKGKOBEB;

		public string LABKAEMLGPH;

		public Action JFPNLPHGMGC;

		public Action PAOCLGIHOGN;

		public BEBHKHNHPJM()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private BEBHKHNHPJM PMPAIBDPJIO;

	private AJKNCHEJGEA POMJAFHMFNI;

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

	[CompilerGenerated]
	private float LBHPHEPHCAN()
	{
		return CPHHBKPDAJC.FillAmount;
	}

	[CompilerGenerated]
	private void OJKCGKIMCJD(object BPHHALPPCME)
	{
		LoggerHelper.Info("[BedroomUnlock] [UILobbyLoadingSPanel.SetAniState],DelayCallEnd");
		PMPAIBDPJIO.PAOCLGIHOGN?.Invoke();
		NLDOADIGHNG();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EPPIPHOEEOE();
		GDAFPBPJKPG.ABKMCKCGHPF(NLDOADIGHNG);
	}

	[CompilerGenerated]
	private void FKKOPILCCPC()
	{
		POMJAFHMFNI?.CMDIPCEEPHO();
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		PMPAIBDPJIO.JFPNLPHGMGC?.Invoke();
	}

	private void EPPIPHOEEOE()
	{
		LoggerHelper.Info("[BedroomUnlock] [UILobbyLoadingSPanel.SetAniState],StarAnim");
		PMPAIBDPJIO = (BEBHKHNHPJM)MMCIMBBDCPD.CEGOMBCLFEM;
		if (PMPAIBDPJIO != null)
		{
			CEFANBCGBMJ.KJKHOEOBEPE(PMPAIBDPJIO.GOKAKGKOBEB == BFIKAEIDBMH.Cafe);
			NAEPFFPGOLL.KJKHOEOBEPE(PMPAIBDPJIO.GOKAKGKOBEB == BFIKAEIDBMH.Building);
			NOGLLCOBODM.KJKHOEOBEPE(PMPAIBDPJIO.GOKAKGKOBEB == BFIKAEIDBMH.Cook);
			HCABFINJLFN.KJKHOEOBEPE(JLDANEKNAAH: false);
			PNDCIAEAIHM.text = PMPAIBDPJIO.LABKAEMLGPH;
			CPHHBKPDAJC.FillAmount = 0f;
			DOTween.To(() => CPHHBKPDAJC.FillAmount, (float DEFOAMHMDLH) =>
			{
				CPHHBKPDAJC.FillAmount = DEFOAMHMDLH;
			}, 1f, 1.5f);
			POMJAFHMFNI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object BPHHALPPCME) =>
			{
				LoggerHelper.Info("[BedroomUnlock] [UILobbyLoadingSPanel.SetAniState],DelayCallEnd");
				PMPAIBDPJIO.PAOCLGIHOGN?.Invoke();
				NLDOADIGHNG();
			});
		}
	}

	public GJKELFNADJN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void NLDOADIGHNG()
	{
		if (PMPAIBDPJIO.GOKAKGKOBEB == BFIKAEIDBMH.Building)
		{
			if (Singleton<KCCEOAPFOEH>.Instance.MLKJCANDMGC.MKBACBHADCP && Singleton<KCCEOAPFOEH>.Instance.MLKJCANDMGC.CGHFLKCLPIG != 0 && !Singleton<KCCEOAPFOEH>.Instance.APCHLAOOHJO)
			{
				DKGFBKGAMBF.PMOJKNFGDMF pMOJKNFGDMF = new DKGFBKGAMBF.PMOJKNFGDMF();
				pMOJKNFGDMF.GABHIJJKEOE = () =>
				{
					POMJAFHMFNI?.CMDIPCEEPHO();
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
					PMPAIBDPJIO.JFPNLPHGMGC?.Invoke();
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyLvUpDialog, pMOJKNFGDMF);
			}
			else
			{
				POMJAFHMFNI?.CMDIPCEEPHO();
				LoggerHelper.Info("[BedroomUnlock] [UILobbyLoadingSPanel.SetAniState],CloseUI(this)");
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
				PMPAIBDPJIO.JFPNLPHGMGC?.Invoke();
			}
		}
		else
		{
			POMJAFHMFNI?.CMDIPCEEPHO();
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			PMPAIBDPJIO.JFPNLPHGMGC?.Invoke();
		}
	}

	[CompilerGenerated]
	private void HFBFKBMBIKK(float DEFOAMHMDLH)
	{
		CPHHBKPDAJC.FillAmount = DEFOAMHMDLH;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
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

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		LoggerHelper.Info("[BedroomUnlock] [UILobbyLoadingSPanel.OnShowFinish] init");
		float alpha = KNLOEPNJDIK.transform.Find("GrpBg").GetComponent<CanvasGroup>().alpha;
		LoggerHelper.Info($"[BedroomUnlock] [UILobbyLoadingSPanel.OnShowFinish] alpha = {alpha}");
	}
}
