using AVG3DSystem;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HHCFMHOJEKC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class GNLFGDLNCEJ
	{
		public GNLFGDLNCEJ()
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

	private enum PIDIBDFIPHN
	{
		DisplayMode,
		BlackMode,
		NormalMode
	}

	private bool HAHNJGOEIAN;

	private const float OJONFMBBAEH = 5f;

	private float GCOFJOPMKIG;

	private PIDIBDFIPHN MMMMDCALLPC;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EGGFMCMCMOK;

	private Button GDAFPBPJKPG;

	private Text FAGDOMMECDK;

	private Image HIFOGPFPEMJ;

	private Component OLAOPNMKFJM;

	private Image FEDBMNCILAF;

	private Button FPMNMLCKEML;

	private Button EPCMFJHOPCM;

	private Animator KNLOEPNJDIK;

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FAGDOMMECDK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NextText");
		HIFOGPFPEMJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Sence");
		OLAOPNMKFJM = EBPOFLJGDIC.GMBACJEEACH<Component>("mImg_ImgRound");
		FEDBMNCILAF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgSel");
		FPMNMLCKEML = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Mask");
		EPCMFJHOPCM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpAction");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	private void PEGPJJBOGGB()
	{
		GCOFJOPMKIG = 0f;
	}

	private void IHLDELEEGNP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.BAECKMHJHKB.POMFMHDNKKC.LPIHJHAMCGK(CKLPIAHBPMB.IJKFGJDLBMN.PowerSaving);
		MHCKECCEIAH.DCCGIKDBLPO(EPCMFJHOPCM).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = LDMOBHOJHNM;
		MHCKECCEIAH.DCCGIKDBLPO(FPMNMLCKEML).onClick = OEIFHPNIHAA;
		GMFALJIEHGL();
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager != null)
		{
			uint num = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.AGCBHDIAJLG;
			HIFOGPFPEMJ.sprite = Singleton<COGHNFFEMCF>.Instance.NBLMFCAFKHL(num, "L");
			EGGFMCMCMOK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(900623), LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num).NKJEENJHGMG.EFBNCCHMFCE);
		}
	}

	private void LDMOBHOJHNM(GameObject PJIBLJBPEAO)
	{
		PEGPJJBOGGB();
		if (MMMMDCALLPC == PIDIBDFIPHN.DisplayMode)
		{
			EPCMFJHOPCM.KJKHOEOBEPE(JLDANEKNAAH: true);
			KNLOEPNJDIK.ResetTrigger("Mask_FadeOut");
			KNLOEPNJDIK.ResetTrigger("Mask_FadeIn");
			KNLOEPNJDIK.SetTrigger("Mask_FadeOut");
			MMMMDCALLPC = PIDIBDFIPHN.NormalMode;
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(3f, () =>
		{
		});
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DEnd, IHLDELEEGNP);
		AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.BAECKMHJHKB.POMFMHDNKKC.LPIHJHAMCGK(CKLPIAHBPMB.IJKFGJDLBMN.Normal);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public HHCFMHOJEKC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (!HAHNJGOEIAN && MMMMDCALLPC != PIDIBDFIPHN.BlackMode)
		{
			if (GCOFJOPMKIG > 5f)
			{
				PEGPJJBOGGB();
				PIMCIIKNFKC();
			}
			GCOFJOPMKIG += Time.deltaTime;
		}
	}

	private void GMFALJIEHGL()
	{
		PEGPJJBOGGB();
		FPMNMLCKEML.KJKHOEOBEPE(JLDANEKNAAH: false);
		EPCMFJHOPCM.KJKHOEOBEPE(JLDANEKNAAH: false);
		MMMMDCALLPC = PIDIBDFIPHN.DisplayMode;
	}

	private void OEIFHPNIHAA(GameObject PJIBLJBPEAO)
	{
		PEGPJJBOGGB();
		PIMCIIKNFKC();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HAHNJGOEIAN = false;
		Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DEnd, IHLDELEEGNP);
	}

	private void PIMCIIKNFKC()
	{
		if (MMMMDCALLPC == PIDIBDFIPHN.DisplayMode || MMMMDCALLPC == PIDIBDFIPHN.NormalMode)
		{
			EPCMFJHOPCM.KJKHOEOBEPE(JLDANEKNAAH: false);
			MMMMDCALLPC = PIDIBDFIPHN.BlackMode;
			KNLOEPNJDIK.ResetTrigger("Mask_FadeOut");
			KNLOEPNJDIK.ResetTrigger("Mask_FadeIn");
			KNLOEPNJDIK.SetTrigger("Mask_FadeIn");
		}
		else if (MMMMDCALLPC == PIDIBDFIPHN.BlackMode)
		{
			EPCMFJHOPCM.KJKHOEOBEPE(JLDANEKNAAH: true);
			KNLOEPNJDIK.ResetTrigger("Mask_FadeOut");
			KNLOEPNJDIK.ResetTrigger("Mask_FadeIn");
			KNLOEPNJDIK.SetTrigger("Mask_FadeOut");
			MMMMDCALLPC = PIDIBDFIPHN.NormalMode;
		}
	}
}
