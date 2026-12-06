using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FBGDHIALPLG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class MECBJAMDKGJ
	{
		public uint EGMMPPMFOHG;

		public Action FLENMJFHPKK;

		public MECBJAMDKGJ()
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

	private MECBJAMDKGJ IDGJLKCJKIE;

	private static readonly int JGOECKFMOCM = Animator.StringToHash("Special");

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text DCLHIBHKHKB;

	private Button GDAFPBPJKPG;

	private Animator KNLOEPNJDIK;

	private Text NDEADIHJNJC;

	private Text HFNPHAELKID;

	private Text DIBGMBONOKE;

	private Image DHAIJNHGOKM;

	private void HBACGGGLJHI()
	{
		GDAFPBPJKPG.ABKMCKCGHPF(NLDOADIGHNG);
		GDAFPBPJKPG.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void NLDOADIGHNG()
	{
		IDGJLKCJKIE.FLENMJFHPKK?.Invoke();
		OBBAHOMKLNP();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		uint eGMMPPMFOHG = IDGJLKCJKIE.EGMMPPMFOHG;
		bool value = LKPKEOCIFAI.EHLOAOPJPAI.GetDataById(eGMMPPMFOHG).PAPJDGEPNMB == 2;
		KNLOEPNJDIK.SetBool(JGOECKFMOCM, value);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		IDGJLKCJKIE = MMCIMBBDCPD.CEGOMBCLFEM as MECBJAMDKGJ;
		HBACGGGLJHI();
		AIAPDIMCHIA();
		PELHFINLPCK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		NDEADIHJNJC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextBottom");
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		DIBGMBONOKE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle_1");
		DHAIJNHGOKM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBg");
	}

	public FBGDHIALPLG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	private void AIAPDIMCHIA()
	{
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2.5f, (object BPHHALPPCME) =>
		{
			GDAFPBPJKPG.KJKHOEOBEPE(JLDANEKNAAH: true);
		});
	}

	[CompilerGenerated]
	private void KCHBCLLGHHH(object BPHHALPPCME)
	{
		GDAFPBPJKPG.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private void PELHFINLPCK()
	{
		KNLOEPNJDIK.Rebind();
		uint eGMMPPMFOHG = IDGJLKCJKIE.EGMMPPMFOHG;
		KEPPEMGMLGD dataById = LKPKEOCIFAI.EHLOAOPJPAI.GetDataById(eGMMPPMFOHG);
		DCLHIBHKHKB.text = dataById.FGEANDDHBBM.EFBNCCHMFCE;
		ALECGJNLLNK.text = dataById.GJECPLIHAHA.ToString("D2");
		HFNPHAELKID.text = dataById.FGEANDDHBBM.EFBNCCHMFCE;
		DIBGMBONOKE.text = dataById.FGEANDDHBBM.EFBNCCHMFCE;
		DHAIJNHGOKM.NOKAKOLECDM(MCMDOCNFDEG.NPDLJJOJGIK(eGMMPPMFOHG));
	}
}
