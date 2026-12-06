using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GMGBEMGBALK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum AGFDCMAILDC
	{
		None,
		AirportAnim,
		Voice,
		Video,
		Info,
		WeaponShow,
		CloseUpPerformance,
		LobbyGacha,
		LobbyCookBuff,
		LobbyWelcome
	}

	public class EAOPHKOBHBM
	{
		public AGFDCMAILDC APDEAGJFCDI;

		public NNHPJALHDNM PPGDKONNEKJ;

		public int IILPPJKCLIO;

		public PlayableDirector EPMGGJIIBHF;

		public RepeatedField<PGCEMCDNEJI> NBGJBKAKGMN = new RepeatedField<PGCEMCDNEJI>();

		public Action IHEBBONMKON;

		public EAOPHKOBHBM(AGFDCMAILDC GEGHENLENEF, NNHPJALHDNM NKLOIHCAJOG, PlayableDirector DGHDEHALJAN, int LLHOLOLDGHL, RepeatedField<PGCEMCDNEJI> NMADCNHILHG)
		{
			APDEAGJFCDI = GEGHENLENEF;
			PPGDKONNEKJ = NKLOIHCAJOG;
			IILPPJKCLIO = LLHOLOLDGHL;
			EPMGGJIIBHF = DGHDEHALJAN;
			NBGJBKAKGMN = NMADCNHILHG;
		}

		public EAOPHKOBHBM(AGFDCMAILDC GEGHENLENEF, Action GMFGFHLGOJG)
		{
			APDEAGJFCDI = GEGHENLENEF;
			IHEBBONMKON = GMFGFHLGOJG;
		}
	}

	private NNHPJALHDNM NKLOIHCAJOG;

	private AGFDCMAILDC GEGHENLENEF;

	private PlayableDirector DGHDEHALJAN;

	private int LLHOLOLDGHL;

	private RepeatedField<PGCEMCDNEJI> NMADCNHILHG = new RepeatedField<PGCEMCDNEJI>();

	private Action GMFGFHLGOJG;

	private AJKNCHEJGEA IGGJIGCDGHA;

	private AJKNCHEJGEA DIELFDLFMOF;

	private bool LDIKKALICGJ;

	private bool CJOHABOLGAK;

	private float AHFJGDHJILD;

	private bool AHHBFNFKHFH;

	private PDKHMPBMHKA HOBNMLNFEPI;

	private HIDInputActionBinding GHNNJJABPOO;

	private LuaBindingNew EBPOFLJGDIC;

	private Button HAPHBIGIMBG;

	private GFButton INADDIKEGLM;

	private Text IFGBBALIPOJ;

	private Image AFHJMEJDGOA;

	private RectTransform GPIEPMLFKAI;

	private GFButton LCDNKKKLHAA;

	private GFButton FGGHLNEHCHH;

	private RectTransform FPKBBHPOEKB;

	private RectTransform OPAKNOAFOML;

	private RectTransform MJLHIJKFCMH;

	private RectTransform FGLOGIKDOMD;

	public GMGBEMGBALK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		NGHOELNANMG = true;
	}

	private void GODJCBGGBJO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.PGLIFEADPLM == null || DKMPBDOFJNA.NGKDJOAJPGD == null)
		{
			return;
		}
		GEGHENLENEF = (AGFDCMAILDC)DKMPBDOFJNA.PGLIFEADPLM;
		LDIKKALICGJ = (bool)DKMPBDOFJNA.NGKDJOAJPGD;
		switch (GEGHENLENEF)
		{
		case AGFDCMAILDC.None:
			HNPDKPBBNJF.EJIOKCJNFOL(HAPHBIGIMBG, JLDANEKNAAH: false);
			INADDIKEGLM.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
			break;
		case AGFDCMAILDC.Voice:
			if (DIELFDLFMOF != null)
			{
				DIELFDLFMOF.OFCHJEBIIKP();
				DIELFDLFMOF = null;
			}
			HNPDKPBBNJF.EJIOKCJNFOL(HAPHBIGIMBG, JLDANEKNAAH: false);
			INADDIKEGLM.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
			break;
		case AGFDCMAILDC.Video:
			HNPDKPBBNJF.EJIOKCJNFOL(HAPHBIGIMBG, JLDANEKNAAH: false);
			INADDIKEGLM.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
			break;
		case AGFDCMAILDC.Info:
			HNPDKPBBNJF.EJIOKCJNFOL(HAPHBIGIMBG, JLDANEKNAAH: false);
			INADDIKEGLM.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
			DIELFDLFMOF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
			{
				DIELFDLFMOF = null;
				HNPDKPBBNJF.EJIOKCJNFOL(HAPHBIGIMBG, JLDANEKNAAH: true);
				if (!AHHBFNFKHFH)
				{
					INADDIKEGLM.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
				}
			});
			break;
		case AGFDCMAILDC.WeaponShow:
			HNPDKPBBNJF.EJIOKCJNFOL(HAPHBIGIMBG, JLDANEKNAAH: false);
			INADDIKEGLM.gameObject.EJIOKCJNFOL(!LDIKKALICGJ);
			break;
		case AGFDCMAILDC.AirportAnim:
			break;
		}
	}

	protected override float JOAAKFCOFED()
	{
		return 0.01f;
	}

	private void OCANMHLPOGB(int AIBKLOOECFL = 0)
	{
		HNPDKPBBNJF.EJIOKCJNFOL(HAPHBIGIMBG, JLDANEKNAAH: false);
		INADDIKEGLM.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
		if (DGHDEHALJAN != null)
		{
			DGHDEHALJAN.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		}
		GEGHENLENEF = AGFDCMAILDC.None;
		AFLGNMIKNBO.DOMLIONKEHL lCHDHKPOFMB = new AFLGNMIKNBO.DOMLIONKEHL(NMADCNHILHG, AIBKLOOECFL, ILHKILMMMBA: true, null);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonGetGunPanel, lCHDHKPOFMB);
	}

	protected override float GOHGCLHMAKJ()
	{
		return 0.01f;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (GFInput.GetMouseButtonDown(0) && (GEGHENLENEF == AGFDCMAILDC.CloseUpPerformance || GEGHENLENEF == AGFDCMAILDC.LobbyGacha) && !AHHBFNFKHFH)
		{
			INADDIKEGLM.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
		}
	}

	[CompilerGenerated]
	private void LEEJEELIAJP(object BPHHALPPCME)
	{
		OCANMHLPOGB();
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(INADDIKEGLM).onClick = NJHONCFMKGF;
		MHCKECCEIAH.DCCGIKDBLPO(HAPHBIGIMBG).onClick = IKHJIFKKNNN;
	}

	private void ILINEMMHFGM(bool JLDANEKNAAH)
	{
		OPAKNOAFOML.gameObject.KLCJCELOAKB(JLDANEKNAAH);
	}

	protected virtual void AGPKECKIGAN(Vector2 IGMLPMEPABC, Vector2 MKEMAJFGGCH)
	{
		NKLOIHCAJOG = Singleton<FBMILMFLJFI>.Instance.ADBKNJLDDFI();
		if (NKLOIHCAJOG != null)
		{
			float num = Mathf.Max(0f, AHFJGDHJILD);
			float b = (((double)num > LKPKEOCIFAI.HJEOEEHIBHG.ODHFFABLNIG) ? (AHFJGDHJILD + (float)LKPKEOCIFAI.HJEOEEHIBHG.MGPKNDOHNJC * MKEMAJFGGCH.x) : (AHFJGDHJILD + MKEMAJFGGCH.x));
			AHFJGDHJILD = Mathf.Max(0f, b);
			float num2 = AHFJGDHJILD / ((float)Screen.width * 0.5f);
			NKLOIHCAJOG.EHHMHAEIKBK(Mathf.Min(1f, Mathf.Max(0f, num2)), LLHOLOLDGHL);
			NKLOIHCAJOG.KMPGIJCPIMN(MKEMAJFGGCH.x > 0f, LLHOLOLDGHL);
			if (num2 > 0f && num == 0f)
			{
				ILINEMMHFGM(JLDANEKNAAH: false);
			}
			else if (num2 == 0f && num > 0f)
			{
				ILINEMMHFGM(JLDANEKNAAH: true);
			}
			INADDIKEGLM.EJIOKCJNFOL(JMIBAFKJDJF: false);
		}
	}

	private void IPPHGLHMOEI()
	{
		switch (GEGHENLENEF)
		{
		case AGFDCMAILDC.None:
			HNPDKPBBNJF.EJIOKCJNFOL(HAPHBIGIMBG, JLDANEKNAAH: false);
			INADDIKEGLM.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
			LCDNKKKLHAA.EJIOKCJNFOL(JMIBAFKJDJF: false);
			break;
		case AGFDCMAILDC.AirportAnim:
			HNPDKPBBNJF.EJIOKCJNFOL(HAPHBIGIMBG, JLDANEKNAAH: false);
			INADDIKEGLM.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
			LCDNKKKLHAA.EJIOKCJNFOL(JMIBAFKJDJF: false);
			if (IGGJIGCDGHA != null)
			{
				IGGJIGCDGHA.OFCHJEBIIKP();
				IGGJIGCDGHA = null;
			}
			IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
			{
				INADDIKEGLM.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
				IGGJIGCDGHA = null;
			});
			break;
		case AGFDCMAILDC.CloseUpPerformance:
		case AGFDCMAILDC.LobbyGacha:
			HNPDKPBBNJF.EJIOKCJNFOL(HAPHBIGIMBG, JLDANEKNAAH: false);
			INADDIKEGLM.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
			LCDNKKKLHAA.EJIOKCJNFOL(JMIBAFKJDJF: false);
			FPKBBHPOEKB.KJKHOEOBEPE(JLDANEKNAAH: true);
			OPAKNOAFOML.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		case AGFDCMAILDC.LobbyCookBuff:
		case AGFDCMAILDC.LobbyWelcome:
			LCDNKKKLHAA.EJIOKCJNFOL(JMIBAFKJDJF: false);
			INADDIKEGLM.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
			break;
		case AGFDCMAILDC.Voice:
		case AGFDCMAILDC.Video:
		case AGFDCMAILDC.Info:
		case AGFDCMAILDC.WeaponShow:
			break;
		}
	}

	private void PEFEECLIDJG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(120006u, GLFGDDBJJHE);
		Singleton<MessageSystemEx>.Instance.AddListener(1212u, DCMNGOFKBDB);
		Singleton<MessageSystemEx>.Instance.AddListener(120007u, GODJCBGGBJO);
	}

	public void GIMHJEHLCLM()
	{
		AHHBFNFKHFH = true;
		INADDIKEGLM.EJIOKCJNFOL(JMIBAFKJDJF: false);
	}

	private void GLFGDDBJJHE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (GEGHENLENEF == AGFDCMAILDC.AirportAnim)
		{
			AHFJGDHJILD = 0f;
			CJOHABOLGAK = true;
			FPKBBHPOEKB.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			OPAKNOAFOML.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			Singleton<KCKFAOPPOGK>.Instance.DEMGDPBGADO();
			Singleton<KCKFAOPPOGK>.Instance.FDMKNGNFHJC += AGPKECKIGAN;
			HOBNMLNFEPI = new PDKHMPBMHKA();
			HOBNMLNFEPI.JHPBPHNNDNB();
			HOBNMLNFEPI.PNDCKMBAFJE = KANFNGNIGIL;
			GHNNJJABPOO = EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LeftStick_Right, FGLOGIKDOMD);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
		if (DIELFDLFMOF != null)
		{
			DIELFDLFMOF.OFCHJEBIIKP();
			DIELFDLFMOF = null;
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(120006u, GLFGDDBJJHE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1212u, DCMNGOFKBDB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(120007u, GODJCBGGBJO);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HAPHBIGIMBG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgSkip");
		INADDIKEGLM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_IconSkip");
		IFGBBALIPOJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Skip");
		AFHJMEJDGOA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Skip");
		GPIEPMLFKAI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NextTips");
		LCDNKKKLHAA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_NormalSkip");
		FGGHLNEHCHH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AllSkip");
		FPKBBHPOEKB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TouchPad");
		OPAKNOAFOML = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Drag");
		MJLHIJKFCMH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mHintContainer_TextNextTips_PS");
		FGLOGIKDOMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mHintContainer_Open_PS");
	}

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

	[CompilerGenerated]
	private void HFEOGGDDCBE(object BPHHALPPCME)
	{
		DIELFDLFMOF = null;
		HNPDKPBBNJF.EJIOKCJNFOL(HAPHBIGIMBG, JLDANEKNAAH: true);
		if (!AHHBFNFKHFH)
		{
			INADDIKEGLM.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
		}
	}

	[CompilerGenerated]
	private void LKMMBKFJBDF(object BPHHALPPCME)
	{
		INADDIKEGLM.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
		IGGJIGCDGHA = null;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		EAOPHKOBHBM eAOPHKOBHBM = MMCIMBBDCPD.CEGOMBCLFEM as EAOPHKOBHBM;
		GEGHENLENEF = eAOPHKOBHBM.APDEAGJFCDI;
		NKLOIHCAJOG = eAOPHKOBHBM.PPGDKONNEKJ;
		LLHOLOLDGHL = eAOPHKOBHBM.IILPPJKCLIO;
		DGHDEHALJAN = eAOPHKOBHBM.EPMGGJIIBHF;
		NMADCNHILHG = eAOPHKOBHBM.NBGJBKAKGMN;
		GMFGFHLGOJG = eAOPHKOBHBM.IHEBBONMKON;
		CABFAEFNFJI();
		if (NCLIFGJMABN.HMPIAHGAOHN())
		{
			HNPDKPBBNJF.EJIOKCJNFOL(GPIEPMLFKAI, JLDANEKNAAH: false);
		}
		EAIELJDFLDI();
		PEFEECLIDJG();
		IPPHGLHMOEI();
		EBPOFLJGDIC.MCLAGDIJIDN(MJLHIJKFCMH, 440036);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void KANFNGNIGIL(Vector2 MKEMAJFGGCH)
	{
		NKLOIHCAJOG = Singleton<FBMILMFLJFI>.Instance.ADBKNJLDDFI();
		if (NKLOIHCAJOG != null)
		{
			float num = Mathf.Max(0f, AHFJGDHJILD);
			float b = (((double)num > LKPKEOCIFAI.HJEOEEHIBHG.ODHFFABLNIG) ? (AHFJGDHJILD + (float)LKPKEOCIFAI.HJEOEEHIBHG.MGPKNDOHNJC * MKEMAJFGGCH.x * 8f) : (AHFJGDHJILD + MKEMAJFGGCH.x * 8f));
			AHFJGDHJILD = Mathf.Max(0f, b);
			float num2 = AHFJGDHJILD / ((float)Screen.width * 0.5f);
			NKLOIHCAJOG.EHHMHAEIKBK(Mathf.Min(1f, Mathf.Max(0f, num2)), LLHOLOLDGHL);
			NKLOIHCAJOG.KMPGIJCPIMN(MKEMAJFGGCH.x > 0f, LLHOLOLDGHL);
			if (num2 > 0f && num == 0f)
			{
				ILINEMMHFGM(JLDANEKNAAH: false);
			}
			else if (num2 == 0f && num > 0f)
			{
				ILINEMMHFGM(JLDANEKNAAH: true);
			}
			INADDIKEGLM.EJIOKCJNFOL(JMIBAFKJDJF: false);
		}
	}

	public void AAPHKPPDEKO()
	{
		LCDNKKKLHAA.KJKHOEOBEPE(JLDANEKNAAH: false);
		INADDIKEGLM.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
	}

	private int JBJHHBIHHFM()
	{
		for (int i = 0; i < NMADCNHILHG.Length; i++)
		{
			PGCEMCDNEJI pGCEMCDNEJI = NMADCNHILHG[i];
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(pGCEMCDNEJI.HFECNFHCGGM);
			if (dataById.PAPJDGEPNMB == 20)
			{
				EJNIMGOPKGL dataById2 = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(dataById.FJOHFBDLKDH[0]);
				if (Singleton<BJMKLHLNMJL>.Instance.JOHFAKLCDEM((uint)dataById.PAPJDGEPNMB, dataById2.IHCHOJFOAAJ))
				{
					return i + 1;
				}
			}
			else if (dataById.PAPJDGEPNMB == 10 && pGCEMCDNEJI.MBDABOECGJH != 0)
			{
				return i + 1;
			}
		}
		return 0;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CEPAKCEOFPJ()
	{
		switch (GEGHENLENEF)
		{
		case AGFDCMAILDC.AirportAnim:
		{
			FPKBBHPOEKB.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			OPAKNOAFOML.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			Singleton<KCKFAOPPOGK>.Instance.ACBMPDLGHJG();
			if (CJOHABOLGAK)
			{
				CJOHABOLGAK = false;
				Singleton<KCKFAOPPOGK>.Instance.FDMKNGNFHJC -= AGPKECKIGAN;
				HOBNMLNFEPI.FKBEHNIDJED();
				EBPOFLJGDIC.JPHOEGPCOOL(GHNNJJABPOO);
			}
			if (NKLOIHCAJOG != null)
			{
				NKLOIHCAJOG.BLHOHCJPIKK();
			}
			if (DGHDEHALJAN != null)
			{
				DGHDEHALJAN.Pause();
				DGHDEHALJAN.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			}
			int num = JBJHHBIHHFM();
			if (num == 0)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
				Singleton<MessageSystemEx>.Instance.SendMessage(42204u);
				MMLBDFBPCML.FJJFEFPANIN lCHDHKPOFMB = new MMLBDFBPCML.FJJFEFPANIN(NMADCNHILHG);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGachaResultPanel, lCHDHKPOFMB);
			}
			else
			{
				OCANMHLPOGB(num);
			}
			if (LLHOLOLDGHL == 3)
			{
				CGBMGEDJEOK.HOJGFFBKCPA(10026);
			}
			else if (LLHOLOLDGHL == 4)
			{
				CGBMGEDJEOK.HOJGFFBKCPA(10029);
			}
			else if (LLHOLOLDGHL == 5)
			{
				CGBMGEDJEOK.HOJGFFBKCPA(10032);
			}
			break;
		}
		case AGFDCMAILDC.WeaponShow:
			Singleton<FBMILMFLJFI>.Instance.JJAHGOLEEGG().BDJHHKGCBNI();
			break;
		case AGFDCMAILDC.Info:
			Singleton<MessageSystemEx>.Instance.SendMessage(120009u, null);
			break;
		case AGFDCMAILDC.Video:
			Singleton<MessageSystemEx>.Instance.SendMessage(120009u, null);
			break;
		case AGFDCMAILDC.Voice:
			break;
		}
	}

	private void IKHJIFKKNNN(GameObject PJIBLJBPEAO)
	{
		if (AHHBFNFKHFH)
		{
			CEPAKCEOFPJ();
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(120008u, GEGHENLENEF);
		}
	}

	private void NJHONCFMKGF(GameObject PJIBLJBPEAO)
	{
		GMFGFHLGOJG?.Invoke();
		GIMHJEHLCLM();
		CEPAKCEOFPJ();
	}

	private void DCMNGOFKBDB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FPKBBHPOEKB.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		OPAKNOAFOML.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		Singleton<KCKFAOPPOGK>.Instance.ACBMPDLGHJG();
		if (CJOHABOLGAK)
		{
			CJOHABOLGAK = false;
			Singleton<KCKFAOPPOGK>.Instance.FDMKNGNFHJC -= AGPKECKIGAN;
			HOBNMLNFEPI.FKBEHNIDJED();
			EBPOFLJGDIC.JPHOEGPCOOL(GHNNJJABPOO);
		}
		if (NKLOIHCAJOG != null)
		{
			NKLOIHCAJOG.BLHOHCJPIKK();
		}
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f + (float)LKPKEOCIFAI.HJEOEEHIBHG.KJIKFFNEEOK / 1000f, (object BPHHALPPCME) =>
		{
			OCANMHLPOGB();
		});
	}
}
