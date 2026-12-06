using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using Lobby.MiniGame.Butt;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OENMFCEBBFJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class BGANHFACONL
	{
		public OENMFCEBBFJ _003C_003E4__this;

		public Action callback;

		internal void NAOAEDKLLDC(object a)
		{
			_003C_003E4__this.APCFHMHAEKL.KJKHOEOBEPE(JLDANEKNAAH: false);
			_003C_003E4__this.OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: true);
			_003C_003E4__this.AHOANAEOMJL.KJKHOEOBEPE(JLDANEKNAAH: true);
			_003C_003E4__this.GNFHEGJOLAO.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (_003C_003E4__this.FKIHIKCOBCO.BPLKEPJDKHM == FGHGOHFDFDO.Countdown)
			{
				_003C_003E4__this.KNLOEPNJDIK.Play("FadeIn", 0, 0f);
			}
			callback?.Invoke();
		}

		public BGANHFACONL()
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct DEJJCFKKADN
	{
		public bool isAttackSuccess;

		public Character character;
	}

	[CompilerGenerated]
	private sealed class BGPGLEOIMFC
	{
		public OENMFCEBBFJ _003C_003E4__this;

		public Animator animator;

		public BGPGLEOIMFC()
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

		internal void AHKDNPPILNG(object a)
		{
			if (_003C_003E4__this.CFBKIDADOAD == null || !_003C_003E4__this.CFBKIDADOAD.isKillState)
			{
				animator?.SetTrigger("Normal");
			}
		}
	}

	private Enemy KBCLADGPODN;

	private float KLDBIJLMANH;

	private float MFFCCKBDJHC;

	private AJKNCHEJGEA OAEENCIHHJD;

	private AJKNCHEJGEA CKPNIALPPPE;

	private AJKNCHEJGEA AKEGJFBFGDK;

	private Button[] EBOLJDFEFMK = new Button[3];

	private MDMGFAOKIFM[] OIDCOLHINBJ = new MDMGFAOKIFM[3];

	private Animator[] FIGEMKNHGAO = new Animator[3];

	private Animator[] CHEDDKJNGIB = new Animator[3];

	private Image[] IOHEEMPAFBN = new Image[3];

	private Text[] JAOEOGAKHAP = new Text[3];

	private bool[] KKDCBNLDCJO = new bool[3];

	private float BJELMGBDHEM;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MOBIIGJPMNG;

	private Text HEEEDECIMOM;

	private Text BALPIFAECBK;

	private Text NHPFLPCEEAA;

	private GFButton HOCFEBPOJPG;

	private GFButton EAPMEDKONBB;

	private GFButton LICLOOONLNA;

	private GFButton JCMEPKJLOEC;

	private GFButton LKICIHOIAKH;

	private GFButton HJCNOEJCDCP;

	private GFButton JAEDKJJGNCB;

	private GFButton CNGKLLAMINE;

	private Button ENAKONMMKFN;

	private Button PFKGIMADLFD;

	private Button NOPFFKHNHIF;

	private Animator KNLOEPNJDIK;

	private SmoothMask JIOGBBNINNP;

	private SmoothMask AMKFPJFJEFP;

	private RectTransform GFBONDOPCBL;

	private RectTransform EINPDHMMHNO;

	private RectTransform HEJJMLHGJHM;

	private RectTransform NCCFHJOPKDB;

	private RectTransform NGAHPFDKDBB;

	private RectTransform MANEJMOICKM;

	private RectTransform BPHFDKHMCAP;

	private RectTransform FJEIHNKJHGF;

	private RectTransform APCFHMHAEKL;

	private RectTransform OGMAMEIPADH;

	private RectTransform AHOANAEOMJL;

	private RectTransform NKPLKEBPCCL;

	private RectTransform FBALFFAEKEN;

	private Animator KHKKKMJHMNA;

	private Animator DIJCCHGKDNH;

	private PCKeyComponent BGAHBEODJDA;

	private Animator BDJABNDHHEF;

	private Animator PIDBEKOIBDO;

	private Image LBHEJMDLBEI;

	private Image PHJKNCJFIFM;

	private RectTransform BPEBLCAEELJ;

	private RectTransform IKFGBBOIPCE;

	private RectTransform GBOCAMAICFM;

	private RectTransform ALKLEMEHFKH;

	private RectTransform AOIFAJFFMMC;

	private RectTransform NOKDHKLIANA;

	private RectTransform OHCAOHADBAJ;

	private RectTransform HEJBGGLFFAH;

	private RectTransform NAKPGCJKCJL;

	private RectTransform DCJFLEKGLLC;

	private RectTransform GNFHEGJOLAO;

	private RectTransform OHKMBHIGNEL;

	private Animator HOFMJOIKCKO;

	private Image DPJBKDDKKMJ;

	private Image FNGFCDLLPDF;

	private Animator OECCBNDFGDL;

	private Image LHCLFBIHKOF;

	private Image BNENLPLIOGG;

	private RectTransform GKEGCNDJJFM;

	private RectTransform PDOLIMOKOKO;

	private RectTransform JLNLCOGKFIB;

	private RectTransform BPBBHMGPGFB;

	private RectTransform HDOMICDOHCC;

	private RectTransform GOJNBLBPGPN;

	private Animator BNOLIDPODPN;

	private Animator NFFFCMAIPIG;

	private RectTransform LCBHGCAMGGN;

	private RectTransform KCBCHFJKKPM;

	private Image AFOPGENGAKN;

	private Image HACLNJMGDIJ;

	private PCKeyComponent GAHCIDJAOLO;

	private unsafe DFMLKOMDEMF FKIHIKCOBCO
	{
		get
		{
			if (*(byte*)3 == 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Invalid branch target*/;
		}
	}

	private Character PEDFIIILEGO => FKIHIKCOBCO.PEDFIIILEGO;

	private Character CFBKIDADOAD => FKIHIKCOBCO.CFBKIDADOAD;

	private void PJHMHEFMHIK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Character character = DKMPBDOFJNA.NGKDJOAJPGD as Character;
		KBCLADGPODN = character as Enemy;
		JLNLCOGKFIB.KJKHOEOBEPE(KBCLADGPODN == PEDFIIILEGO);
		BPBBHMGPGFB.KJKHOEOBEPE(KBCLADGPODN == CFBKIDADOAD);
	}

	[CompilerGenerated]
	private void ENOGBGDBGLC()
	{
		FKIHIKCOBCO.JOLEDCPEHGK();
	}

	private void BEGNIPNLNFA(GameObject PJIBLJBPEAO)
	{
		NJOGBBOLJDG(2);
	}

	private void DCKOBNKKBMK(MDMGFAOKIFM CDIPFANGEPI)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.BPLKEPJDKHM != FGHGOHFDFDO.Playing || KBCLADGPODN == null || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FIGMIKGFJBN - BJELMGBDHEM < 0.5f)
		{
			return;
		}
		BJELMGBDHEM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FIGMIKGFJBN;
		RepeatedField<uint> repeatedField = (KBCLADGPODN.isLeft ? FKIHIKCOBCO.BFEPKIKLONG.CODEPPAIDJJ : FKIHIKCOBCO.ABKNCGMEBHI.CODEPPAIDJJ);
		uint num = 0u;
		if (KBCLADGPODN.CHDFDGDMIHC(CDIPFANGEPI) == 0)
		{
			if (repeatedField.Count >= 3)
			{
				num = repeatedField[2];
			}
			IMJBPAIIFCC(KBCLADGPODN.isLeft, CDIPFANGEPI, 4);
		}
		else if (!KBCLADGPODN.OPMOCMHILKM(CDIPFANGEPI))
		{
			if (repeatedField.Count >= 3)
			{
				num = repeatedField[2];
			}
			KBCLADGPODN.GJPALAHPBGC(CDIPFANGEPI, 1u);
			FKIHIKCOBCO.EGDGIKOPCAB((uint)CDIPFANGEPI, IHOIGMMENMC.Fail);
			IMJBPAIIFCC(KBCLADGPODN.isLeft, CDIPFANGEPI, 3);
		}
		else
		{
			bool flag = KBCLADGPODN.CIBLJOIEJNK(CDIPFANGEPI);
			if (flag)
			{
				if (repeatedField.Count >= 1)
				{
					num = repeatedField[0];
				}
				FKIHIKCOBCO.EGDGIKOPCAB((uint)CDIPFANGEPI, IHOIGMMENMC.GreatSuccess);
			}
			else
			{
				if (repeatedField.Count >= 2)
				{
					num = repeatedField[1];
				}
				FKIHIKCOBCO.EGDGIKOPCAB((uint)CDIPFANGEPI, IHOIGMMENMC.Success);
			}
			IMJBPAIIFCC(KBCLADGPODN.isLeft, CDIPFANGEPI, flag ? 1 : 2);
		}
		if (num != 0)
		{
			HDFKLJFDGLD dataById = LKPKEOCIFAI.DMHANJNNHHD.GetDataById(num);
			if (KBCLADGPODN.isLeft)
			{
				AFOPGENGAKN.sprite = APCFNMEIDEM.NPPBJCMDLCL(dataById.HJANMMINPGN);
			}
			else
			{
				HACLNJMGDIJ.sprite = APCFNMEIDEM.NPPBJCMDLCL(dataById.HJANMMINPGN);
			}
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		bool flag = GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile;
		BPEBLCAEELJ.KJKHOEOBEPE(flag);
		IKFGBBOIPCE.KJKHOEOBEPE(!flag);
		BGAHBEODJDA.KJKHOEOBEPE(!flag);
		if (FKIHIKCOBCO.BPLKEPJDKHM == FGHGOHFDFDO.Initing)
		{
			return;
		}
		bool flag2 = (PEDFIIILEGO != null && PEDFIIILEGO.isKillState) || (CFBKIDADOAD != null && CFBKIDADOAD.isKillState);
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			if (FKIHIKCOBCO.BPLKEPJDKHM == FGHGOHFDFDO.Playing)
			{
				if (!flag2 && Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<HFBLAAFLAGO>(LODPNJFOIBN.UILobbyButtGamePauseDialog) == null)
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyButtGamePauseDialog);
				}
			}
			else if (FKIHIKCOBCO.BPLKEPJDKHM == FGHGOHFDFDO.Pause)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.JOLEDCPEHGK();
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyButtGamePauseDialog);
			}
		}
		if (FKIHIKCOBCO.BPLKEPJDKHM == FGHGOHFDFDO.Playing)
		{
			if (Input.GetKeyDown(KeyCode.P) && !flag2)
			{
				OEOPMDLNFED(null);
			}
			if ((Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1)) && KKDCBNLDCJO[0])
			{
				OMAFDHPBEIO(null);
				JBJCDODKHOA(flag ? EAPMEDKONBB : LKICIHOIAKH);
			}
			if ((Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2)) && KKDCBNLDCJO[1])
			{
				PDBMGPBHOJN(null);
				JBJCDODKHOA(flag ? LICLOOONLNA : HJCNOEJCDCP);
			}
			if ((Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3)) && KKDCBNLDCJO[2])
			{
				BEGNIPNLNFA(null);
				JBJCDODKHOA(flag ? JCMEPKJLOEC : JAEDKJJGNCB);
			}
		}
		MOBIIGJPMNG.text = PEDFIIILEGO.hp.ToString();
		HEEEDECIMOM.text = CFBKIDADOAD.hp.ToString();
		JIOGBBNINNP.enabled = false;
		AMKFPJFJEFP.enabled = false;
		float num = (float)PEDFIIILEGO.hp / (float)PEDFIIILEGO.maxHp;
		float num2 = (float)CFBKIDADOAD.hp / (float)CFBKIDADOAD.maxHp;
		EAKPKFFGCOH(348f * num + 24f);
		PADNMBELDLI(348f * num2 + 24f);
		if ((float)PEDFIIILEGO.hp > (float)PEDFIIILEGO.maxHp * 0.5f)
		{
			GFBONDOPCBL.KJKHOEOBEPE(JLDANEKNAAH: true);
			EINPDHMMHNO.KJKHOEOBEPE(JLDANEKNAAH: false);
			HEJJMLHGJHM.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else if (PEDFIIILEGO.hp > PEDFIIILEGO.kill_line)
		{
			GFBONDOPCBL.KJKHOEOBEPE(JLDANEKNAAH: false);
			EINPDHMMHNO.KJKHOEOBEPE(JLDANEKNAAH: true);
			HEJJMLHGJHM.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			GFBONDOPCBL.KJKHOEOBEPE(JLDANEKNAAH: false);
			EINPDHMMHNO.KJKHOEOBEPE(JLDANEKNAAH: false);
			HEJJMLHGJHM.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		if ((float)CFBKIDADOAD.hp > (float)CFBKIDADOAD.maxHp * 0.5f)
		{
			NCCFHJOPKDB.KJKHOEOBEPE(JLDANEKNAAH: true);
			NGAHPFDKDBB.KJKHOEOBEPE(JLDANEKNAAH: false);
			MANEJMOICKM.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else if (CFBKIDADOAD.hp > CFBKIDADOAD.kill_line)
		{
			NCCFHJOPKDB.KJKHOEOBEPE(JLDANEKNAAH: false);
			NGAHPFDKDBB.KJKHOEOBEPE(JLDANEKNAAH: true);
			MANEJMOICKM.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			NCCFHJOPKDB.KJKHOEOBEPE(JLDANEKNAAH: false);
			NGAHPFDKDBB.KJKHOEOBEPE(JLDANEKNAAH: false);
			MANEJMOICKM.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		if (KLDBIJLMANH > 0f)
		{
			KLDBIJLMANH -= Time.deltaTime;
			if (KLDBIJLMANH <= 0f)
			{
				AOIFAJFFMMC.KJKHOEOBEPE(JLDANEKNAAH: false);
				ALKLEMEHFKH.KJKHOEOBEPE(JLDANEKNAAH: false);
				NOKDHKLIANA.KJKHOEOBEPE(JLDANEKNAAH: false);
				KLDBIJLMANH = 0f;
			}
		}
		if (MFFCCKBDJHC > 0f)
		{
			MFFCCKBDJHC -= Time.deltaTime;
			if (MFFCCKBDJHC <= 0f)
			{
				NAKPGCJKCJL.KJKHOEOBEPE(JLDANEKNAAH: false);
				HEJBGGLFFAH.KJKHOEOBEPE(JLDANEKNAAH: false);
				DCJFLEKGLLC.KJKHOEOBEPE(JLDANEKNAAH: false);
				MFFCCKBDJHC = 0f;
			}
		}
		if (!PEDFIIILEGO.KGEJCEIPAIJ())
		{
			GBOCAMAICFM.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (!CFBKIDADOAD.KGEJCEIPAIJ())
		{
			OHCAOHADBAJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		HDOMICDOHCC.KJKHOEOBEPE(PEDFIIILEGO.nextAttackDodgeCostRateAmount > 0f);
		GOJNBLBPGPN.KJKHOEOBEPE(CFBKIDADOAD.nextAttackDodgeCostRateAmount > 0f);
		NBHDKLKGGIJ();
	}

	private void PDBMGPBHOJN(GameObject PJIBLJBPEAO)
	{
		NJOGBBOLJDG(1);
	}

	private void BGEMJKKKBEC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DEJJCFKKADN dEJJCFKKADN = default;
		dEJJCFKKADN.character = DKMPBDOFJNA.PGLIFEADPLM as Character;
		dEJJCFKKADN.isAttackSuccess = (bool)DKMPBDOFJNA.NGKDJOAJPGD;
		if (dEJJCFKKADN.character.isLeft)
		{
			IHJEFGCACGE(AOIFAJFFMMC, ALKLEMEHFKH, NOKDHKLIANA, GBOCAMAICFM, HOFMJOIKCKO, DPJBKDDKKMJ, FNGFCDLLPDF, ref dEJJCFKKADN);
			KLDBIJLMANH = 1f;
		}
		else
		{
			IHJEFGCACGE(NAKPGCJKCJL, HEJBGGLFFAH, DCJFLEKGLLC, OHCAOHADBAJ, OECCBNDFGDL, LHCLFBIHKOF, BNENLPLIOGG, ref dEJJCFKKADN);
			MFFCCKBDJHC = 1f;
		}
	}

	private void PADNMBELDLI(float NBKNJLCPBGH)
	{
		NCCFHJOPKDB.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, NBKNJLCPBGH);
		NGAHPFDKDBB.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, NBKNJLCPBGH);
		MANEJMOICKM.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, NBKNJLCPBGH);
	}

	[CompilerGenerated]
	internal static void IHJEFGCACGE(Transform DMABCFMOFHP, Transform PILOKHBHECN, Transform MJNBNDJBNBA, Transform GJKMLANHGDD, Animator AMJHEMMKAOJ, Image NDOBIAFECEO, Image MCIBPOANICH, ref DEJJCFKKADN P_7)
	{
		DMABCFMOFHP.KJKHOEOBEPE(JLDANEKNAAH: false);
		PILOKHBHECN.KJKHOEOBEPE(JLDANEKNAAH: false);
		MJNBNDJBNBA.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (P_7.isAttackSuccess)
		{
			DMABCFMOFHP.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			PILOKHBHECN.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		if (P_7.character.KGEJCEIPAIJ())
		{
			if (GJKMLANHGDD.gameObject.activeSelf)
			{
				AMJHEMMKAOJ.SetTrigger("Switch");
			}
			else
			{
				GJKMLANHGDD.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			int num = P_7.character.CHEOKAHJEPF();
			if (num < 10)
			{
				NDOBIAFECEO.KJKHOEOBEPE(JLDANEKNAAH: true);
				MCIBPOANICH.KJKHOEOBEPE(JLDANEKNAAH: false);
				NDOBIAFECEO.sprite = APCFNMEIDEM.CBCCOEEJCOB($"UIRes/Atlas/Lobby/ButtGame/Img_LobbyButtGameMain_Num{num}");
			}
			else
			{
				NDOBIAFECEO.KJKHOEOBEPE(JLDANEKNAAH: true);
				MCIBPOANICH.KJKHOEOBEPE(JLDANEKNAAH: true);
				NDOBIAFECEO.sprite = APCFNMEIDEM.CBCCOEEJCOB($"UIRes/Atlas/Lobby/ButtGame/Img_LobbyButtGameMain_Num{num / 10}");
				MCIBPOANICH.sprite = APCFNMEIDEM.CBCCOEEJCOB($"UIRes/Atlas/Lobby/ButtGame/Img_LobbyButtGameMain_Num{num % 10}");
			}
		}
	}

	private void BNBHFBPAMNB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		BJELMGBDHEM = 0f;
		HHDCMEGGCPN();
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

	private void IMJBPAIIFCC(bool OCIDBBHAIGP, MDMGFAOKIFM CDIPFANGEPI, int DCNCKLOKFJM)
	{
		int value = 0;
		switch (DCNCKLOKFJM)
		{
		case 1:
			value = 1;
			break;
		case 2:
			value = 3;
			break;
		case 3:
			value = 2;
			break;
		case 4:
			value = 4;
			break;
		}
		string text = "";
		switch (DCNCKLOKFJM)
		{
		case 1:
			text = HOMJKCMHFCE.OEFJKLGKDEC(802540);
			break;
		case 2:
			text = HOMJKCMHFCE.OEFJKLGKDEC(802541);
			break;
		case 3:
			text = HOMJKCMHFCE.OEFJKLGKDEC(802542);
			break;
		case 4:
			text = HOMJKCMHFCE.OEFJKLGKDEC(802543);
			break;
		}
		if (OCIDBBHAIGP)
		{
			GKEGCNDJJFM.KJKHOEOBEPE(JLDANEKNAAH: false);
			GKEGCNDJJFM.KJKHOEOBEPE(JLDANEKNAAH: true);
			BALPIFAECBK.text = text;
			BNOLIDPODPN.SetInteger("New Int", value);
			if (CKPNIALPPPE != null)
			{
				CKPNIALPPPE.OFCHJEBIIKP();
			}
			CKPNIALPPPE = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.333f, (object ACCGGGPIHAM) =>
			{
				GKEGCNDJJFM.KJKHOEOBEPE(JLDANEKNAAH: false);
			});
		}
		else
		{
			PDOLIMOKOKO.KJKHOEOBEPE(JLDANEKNAAH: false);
			PDOLIMOKOKO.KJKHOEOBEPE(JLDANEKNAAH: true);
			NHPFLPCEEAA.text = text;
			NFFFCMAIPIG.SetInteger("New Int", value);
			if (AKEGJFBFGDK != null)
			{
				AKEGJFBFGDK.OFCHJEBIIKP();
			}
			AKEGJFBFGDK = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.333f, (object ACCGGGPIHAM) =>
			{
				PDOLIMOKOKO.KJKHOEOBEPE(JLDANEKNAAH: false);
			});
		}
	}

	private void NJOGBBOLJDG(int MFKPKHGPOCK)
	{
		if (MFKPKHGPOCK >= 0 && MFKPKHGPOCK < OIDCOLHINBJ.Length)
		{
			MDMGFAOKIFM mDMGFAOKIFM = OIDCOLHINBJ[MFKPKHGPOCK];
			if (mDMGFAOKIFM > (MDMGFAOKIFM)0)
			{
				DCKOBNKKBMK(mDMGFAOKIFM);
			}
		}
	}

	private void ANMKCGKAPGF(GameObject PJIBLJBPEAO)
	{
		if ((!(PEDFIIILEGO != null) || !PEDFIIILEGO.isKillState) && (!(CFBKIDADOAD != null) || !CFBKIDADOAD.isKillState))
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyButtGamePauseDialog);
		}
	}

	public OENMFCEBBFJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		NGHOELNANMG = true;
	}

	private void NBHDKLKGGIJ()
	{
		if (KBCLADGPODN == null)
		{
			return;
		}
		for (int i = 0; i < 3; i++)
		{
			MDMGFAOKIFM mDMGFAOKIFM = OIDCOLHINBJ[i];
			if (mDMGFAOKIFM > (MDMGFAOKIFM)0)
			{
				NPJFJLILBKG dataById = LKPKEOCIFAI.NJPEBEKAJMJ.GetDataById((long)mDMGFAOKIFM);
				if (dataById != null)
				{
					CHEDDKJNGIB[i].SetInteger("Color", dataById.CLPHJBMIPPD);
				}
				IOHEEMPAFBN[i].fillAmount = KBCLADGPODN.INMIMNDPFDB(mDMGFAOKIFM);
				if (IOHEEMPAFBN[i].fillAmount > 0f && !EFBLCDAHBND(CHEDDKJNGIB[i], "FadeIn"))
				{
					CHEDDKJNGIB[i].Play("FadeIn");
				}
				else if (IOHEEMPAFBN[i].fillAmount == 0f && !EFBLCDAHBND(CHEDDKJNGIB[i], "FadeOut"))
				{
					CHEDDKJNGIB[i].Play("FadeOut");
				}
				uint num = KBCLADGPODN.CHDFDGDMIHC(mDMGFAOKIFM);
				JAOEOGAKHAP[i].text = num.ToString();
				FIGEMKNHGAO[i].SetBool("Bool", num == 0);
			}
		}
		Button[] eBOLJDFEFMK = EBOLJDFEFMK;
		for (int j = 0; j < eBOLJDFEFMK.Length; j++)
		{
			eBOLJDFEFMK[j].interactable = FKIHIKCOBCO.BPLKEPJDKHM == FGHGOHFDFDO.Playing;
		}
	}

	[CompilerGenerated]
	private void AEDPMOGCJFI(object ACCGGGPIHAM)
	{
		GKEGCNDJJFM.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void IEJFEJCHAIB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((DKMPBDOFJNA.PGLIFEADPLM as Character).isLeft)
		{
			LCBHGCAMGGN.KJKHOEOBEPE(JLDANEKNAAH: false);
			LCBHGCAMGGN.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			KCBCHFJKKPM.KJKHOEOBEPE(JLDANEKNAAH: false);
			KCBCHFJKKPM.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		Animator[] cHEDDKJNGIB = CHEDDKJNGIB;
		for (int i = 0; i < cHEDDKJNGIB.Length; i++)
		{
			cHEDDKJNGIB[i].Play("FadeOut");
		}
	}

	private void GGIGOAPLFED(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((DKMPBDOFJNA.PGLIFEADPLM as Character).isLeft)
		{
			AOIFAJFFMMC.KJKHOEOBEPE(JLDANEKNAAH: false);
			ALKLEMEHFKH.KJKHOEOBEPE(JLDANEKNAAH: false);
			NOKDHKLIANA.KJKHOEOBEPE(JLDANEKNAAH: false);
			NOKDHKLIANA.KJKHOEOBEPE(JLDANEKNAAH: true);
			KLDBIJLMANH = 1f;
		}
		else
		{
			NAKPGCJKCJL.KJKHOEOBEPE(JLDANEKNAAH: false);
			HEJBGGLFFAH.KJKHOEOBEPE(JLDANEKNAAH: false);
			DCJFLEKGLLC.KJKHOEOBEPE(JLDANEKNAAH: false);
			DCJFLEKGLLC.KJKHOEOBEPE(JLDANEKNAAH: true);
			MFFCCKBDJHC = 1f;
		}
	}

	private bool EFBLCDAHBND(Animator JODIKCJCEIP, string BJJOMCGHLOM)
	{
		if (!JODIKCJCEIP.GetCurrentAnimatorStateInfo(0).IsName(BJJOMCGHLOM))
		{
			if (JODIKCJCEIP.IsInTransition(0))
			{
				return JODIKCJCEIP.GetNextAnimatorStateInfo(0).IsName(BJJOMCGHLOM);
			}
			return false;
		}
		return true;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (OAEENCIHHJD != null)
		{
			OAEENCIHHJD.OFCHJEBIIKP();
		}
		if (CKPNIALPPPE != null)
		{
			CKPNIALPPPE.OFCHJEBIIKP();
		}
		if (AKEGJFBFGDK != null)
		{
			AKEGJFBFGDK.OFCHJEBIIKP();
		}
	}

	[CompilerGenerated]
	private void MOLDDOMAJOP(object ACCGGGPIHAM)
	{
		PDOLIMOKOKO.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MOBIIGJPMNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumL");
		HEEEDECIMOM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumR");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		NHPFLPCEEAA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des_1");
		HOCFEBPOJPG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Settings");
		EAPMEDKONBB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnItem1");
		LICLOOONLNA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnItem2");
		JCMEPKJLOEC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnItem3");
		LKICIHOIAKH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnItem1_1");
		HJCNOEJCDCP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnItem2_1");
		JAEDKJJGNCB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnItem3_1");
		CNGKLLAMINE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnDetails");
		ENAKONMMKFN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_InputKeyIcon_PC");
		PFKGIMADLFD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_InputKeyIcon_PC_1");
		NOPFFKHNHIF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_InputKeyIcon_PC_2");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		JIOGBBNINNP = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpBar");
		AMKFPJFJEFP = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpBar_1");
		GFBONDOPCBL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBar");
		EINPDHMMHNO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBar2");
		HEJJMLHGJHM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBar3");
		NCCFHJOPKDB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBar_1");
		NGAHPFDKDBB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBar2_1");
		MANEJMOICKM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBar3_1");
		BPHFDKHMCAP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgDot");
		FJEIHNKJHGF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgDot_1");
		APCFHMHAEKL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTimeText");
		OGMAMEIPADH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTop");
		AHOANAEOMJL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTopInfo");
		NKPLKEBPCCL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBg2");
		FBALFFAEKEN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBg2_1");
		KHKKKMJHMNA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpProgressL");
		DIJCCHGKDNH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpProgressR");
		BGAHBEODJDA = EBPOFLJGDIC.GMBACJEEACH<PCKeyComponent>("mPCKeyComponent_Btn_InputKeyIcon_PC");
		BDJABNDHHEF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpProgressBar");
		PIDBEKOIBDO = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpProgressBar_1");
		LBHEJMDLBEI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Chr");
		PHJKNCJFIFM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Chr_1");
		BPEBLCAEELJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnAction");
		IKFGBBOIPCE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnActionPC");
		GBOCAMAICFM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCombo");
		ALKLEMEHFKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSuccess01");
		AOIFAJFFMMC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSuccess");
		NOKDHKLIANA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpMiss");
		OHCAOHADBAJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCombo_1");
		HEJBGGLFFAH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSuccess01_1");
		NAKPGCJKCJL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSuccess_1");
		DCJFLEKGLLC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpMiss_1");
		GNFHEGJOLAO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLeft");
		OHKMBHIGNEL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRight");
		HOFMJOIKCKO = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpCombo");
		DPJBKDDKKMJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNum1");
		FNGFCDLLPDF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNum2");
		OECCBNDFGDL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpCombo_1");
		LHCLFBIHKOF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNum1_1");
		BNENLPLIOGG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNum2_1");
		GKEGCNDJJFM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEffectL");
		PDOLIMOKOKO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEffectR");
		JLNLCOGKFIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SupportIcon");
		BPBBHMGPGFB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SupportIcon_1");
		HDOMICDOHCC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Debuff");
		GOJNBLBPGPN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Debuff_1");
		BNOLIDPODPN = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpEffectL");
		NFFFCMAIPIG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpEffectR");
		LCBHGCAMGGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Recover");
		KCBCHFJKKPM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Recover_1");
		AFOPGENGAKN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Chr_2");
		HACLNJMGDIJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Chr_3");
		GAHCIDJAOLO = EBPOFLJGDIC.GMBACJEEACH<PCKeyComponent>("mPCKeyComponent_InputKeyIcon");
	}

	private void OEOPMDLNFED(GameObject PJIBLJBPEAO)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.BPLKEPJDKHM == FGHGOHFDFDO.Playing)
		{
			FKIHIKCOBCO.CGCIJAFOEMM();
			FMLMAJHMLHJ.OCNBIONDGBD lCHDHKPOFMB = new FMLMAJHMLHJ.OCNBIONDGBD
			{
				BFINOCJCHDM = 0u,
				CDINNLJGAOJ = FKIHIKCOBCO.LJHJIADJGLI,
				JFDLCLPGJPJ = () =>
				{
					FKIHIKCOBCO.JOLEDCPEHGK();
				}
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyButtGameItemDialog, lCHDHKPOFMB);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(HOCFEBPOJPG).onClick = ANMKCGKAPGF;
		ButtonEventTriggerListener.GMBACJEEACH(CNGKLLAMINE).onClick = OEOPMDLNFED;
		ButtonEventTriggerListener.GMBACJEEACH(EAPMEDKONBB).onDown = OMAFDHPBEIO;
		ButtonEventTriggerListener.GMBACJEEACH(LICLOOONLNA).onDown = PDBMGPBHOJN;
		ButtonEventTriggerListener.GMBACJEEACH(JCMEPKJLOEC).onDown = BEGNIPNLNFA;
		MLMKNPCIAIB(DFAADKCLGBC.SetEnemySupport, PJHMHEFMHIK);
		MLMKNPCIAIB(DFAADKCLGBC.SwitchPanelShowHide, MOCHJKMDCOO);
		MLMKNPCIAIB(DFAADKCLGBC.OnRestartGame, BNBHFBPAMNB);
		MLMKNPCIAIB(DFAADKCLGBC.BeginCountdown, FDNBDGOEMLN);
		MLMKNPCIAIB(DFAADKCLGBC.OnAttackDodgeSuccess, BGEMJKKKBEC);
		MLMKNPCIAIB(DFAADKCLGBC.OnAttackDodgeFail, GGIGOAPLFED);
		MLMKNPCIAIB(DFAADKCLGBC.OnCharacterHpRecover, IEJFEJCHAIB);
		BPHFDKHMCAP.anchoredPosition = new Vector3((0f - (float)PEDFIIILEGO.kill_line) / (float)PEDFIIILEGO.maxHp * 350f, 0f, 0f);
		FJEIHNKJHGF.anchoredPosition = new Vector3((float)CFBKIDADOAD.kill_line / (float)CFBKIDADOAD.maxHp * 350f, 0f, 0f);
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(FKIHIKCOBCO.BFEPKIKLONG.NFNNCOGKONI);
		if (dataById != null)
		{
			LBHEJMDLBEI.sprite = APCFNMEIDEM.ICELCMNAENC("Avatar_Head_" + dataById.CLPIBAHMDDP + "UP");
		}
		OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(FKIHIKCOBCO.ABKNCGMEBHI.NFNNCOGKONI);
		if (dataById2 != null)
		{
			PHJKNCJFIFM.sprite = APCFNMEIDEM.ICELCMNAENC("Avatar_Head_" + dataById2.CLPIBAHMDDP + "UP");
		}
		new JLAOALIBKFD(BGAHBEODJDA.GPJCOMGOKNB().transform).MHCBHMHCEJC("ESC");
		new JLAOALIBKFD(GAHCIDJAOLO.GPJCOMGOKNB().transform).MHCBHMHCEJC("P");
		PAJHHBEOKAA pAJHHBEOKAA = new PAJHHBEOKAA(ENAKONMMKFN.transform);
		pAJHHBEOKAA.NHAONKJBFNO("1");
		pAJHHBEOKAA.INGPHANAFGI(JMIBAFKJDJF: false);
		PAJHHBEOKAA pAJHHBEOKAA2 = new PAJHHBEOKAA(PFKGIMADLFD.transform);
		pAJHHBEOKAA2.NHAONKJBFNO("2");
		pAJHHBEOKAA2.INGPHANAFGI(JMIBAFKJDJF: false);
		PAJHHBEOKAA pAJHHBEOKAA3 = new PAJHHBEOKAA(NOPFFKHNHIF.transform);
		pAJHHBEOKAA3.NHAONKJBFNO("3");
		pAJHHBEOKAA3.INGPHANAFGI(JMIBAFKJDJF: false);
		bool flag = GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile;
		GFButton[] array = new GFButton[3]
		{
			flag ? EAPMEDKONBB : LKICIHOIAKH,
			flag ? LICLOOONLNA : HJCNOEJCDCP,
			flag ? JCMEPKJLOEC : JAEDKJJGNCB
		};
		EBOLJDFEFMK[0] = array[0].GetComponent<LuaBindingNew>().GMBACJEEACH<Button>("mBtn_Self");
		EBOLJDFEFMK[1] = array[1].GetComponent<LuaBindingNew>().GMBACJEEACH<Button>("mBtn_Self");
		EBOLJDFEFMK[2] = array[2].GetComponent<LuaBindingNew>().GMBACJEEACH<Button>("mBtn_Self");
		FIGEMKNHGAO[0] = array[0].GetComponent<LuaBindingNew>().GMBACJEEACH<Animator>("mAnimator_Self");
		FIGEMKNHGAO[1] = array[1].GetComponent<LuaBindingNew>().GMBACJEEACH<Animator>("mAnimator_Self");
		FIGEMKNHGAO[2] = array[2].GetComponent<LuaBindingNew>().GMBACJEEACH<Animator>("mAnimator_Self");
		CHEDDKJNGIB[0] = array[0].GetComponent<LuaBindingNew>().GMBACJEEACH<Animator>("mAnimator_Root");
		CHEDDKJNGIB[1] = array[1].GetComponent<LuaBindingNew>().GMBACJEEACH<Animator>("mAnimator_Root");
		CHEDDKJNGIB[2] = array[2].GetComponent<LuaBindingNew>().GMBACJEEACH<Animator>("mAnimator_Root");
		IOHEEMPAFBN[0] = array[0].GetComponent<LuaBindingNew>().GMBACJEEACH<Image>("mImg_ImgBar");
		IOHEEMPAFBN[1] = array[1].GetComponent<LuaBindingNew>().GMBACJEEACH<Image>("mImg_ImgBar");
		IOHEEMPAFBN[2] = array[2].GetComponent<LuaBindingNew>().GMBACJEEACH<Image>("mImg_ImgBar");
		JAOEOGAKHAP[0] = array[0].GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Num");
		JAOEOGAKHAP[1] = array[1].GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Num");
		JAOEOGAKHAP[2] = array[2].GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Num");
		MapField<uint, uint> mapField = FKIHIKCOBCO.LJHJIADJGLI?.PDEEOEDOEGA;
		if (mapField != null)
		{
			List<uint> list = mapField.Keys.OrderBy((uint k) => k).Take(3).ToList();
			for (int num = 0; num < list.Count; num++)
			{
				OIDCOLHINBJ[num] = (MDMGFAOKIFM)list.get_Item(num);
			}
		}
		for (int num2 = 0; num2 < 3; num2++)
		{
			LuaBindingNew component = array[num2].GetComponent<LuaBindingNew>();
			Image image = component.GMBACJEEACH<Image>("mImg_ImgIcon");
			Transform aAKDAINNPBB = component.GMBACJEEACH<Transform>("mTrans_Empty");
			Transform aAKDAINNPBB2 = component.GMBACJEEACH<Transform>("mTrans_Root");
			MDMGFAOKIFM mDMGFAOKIFM = OIDCOLHINBJ[num2];
			NPJFJLILBKG nPJFJLILBKG = ((mDMGFAOKIFM > (MDMGFAOKIFM)0) ? LKPKEOCIFAI.NJPEBEKAJMJ.GetDataById((long)mDMGFAOKIFM) : null);
			if (nPJFJLILBKG != null)
			{
				KKDCBNLDCJO[num2] = true;
				image.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/Lobby/ButtGame/" + nPJFJLILBKG.IDCPLKBJNPM);
				aAKDAINNPBB2.KJKHOEOBEPE(JLDANEKNAAH: true);
				aAKDAINNPBB.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			else
			{
				aAKDAINNPBB2.KJKHOEOBEPE(JLDANEKNAAH: false);
				aAKDAINNPBB.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
		HHDCMEGGCPN();
	}

	private void FDNBDGOEMLN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		BGANHFACONL CS_0024_003C_003E8__locals9 = new BGANHFACONL();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.callback = DKMPBDOFJNA.NGKDJOAJPGD as Action;
		APCFHMHAEKL.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (OAEENCIHHJD != null)
		{
			OAEENCIHHJD.OFCHJEBIIKP();
		}
		OAEENCIHHJD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(3f, (object a) =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.APCFHMHAEKL.KJKHOEOBEPE(JLDANEKNAAH: false);
			CS_0024_003C_003E8__locals9._003C_003E4__this.OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: true);
			CS_0024_003C_003E8__locals9._003C_003E4__this.AHOANAEOMJL.KJKHOEOBEPE(JLDANEKNAAH: true);
			CS_0024_003C_003E8__locals9._003C_003E4__this.GNFHEGJOLAO.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (CS_0024_003C_003E8__locals9._003C_003E4__this.FKIHIKCOBCO.BPLKEPJDKHM == FGHGOHFDFDO.Countdown)
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.KNLOEPNJDIK.Play("FadeIn", 0, 0f);
			}
			CS_0024_003C_003E8__locals9.callback?.Invoke();
		});
	}

	private void JBJCDODKHOA(GFButton IGFOELMFLOP)
	{
		BGPGLEOIMFC CS_0024_003C_003E8__locals6 = new BGPGLEOIMFC();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.animator = IGFOELMFLOP.GetComponent<Animator>();
		CS_0024_003C_003E8__locals6.animator?.SetTrigger("Pressed");
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.25f, (object a) =>
		{
			if (CS_0024_003C_003E8__locals6._003C_003E4__this.CFBKIDADOAD == null || !CS_0024_003C_003E8__locals6._003C_003E4__this.CFBKIDADOAD.isKillState)
			{
				CS_0024_003C_003E8__locals6.animator?.SetTrigger("Normal");
			}
		});
	}

	private void OMAFDHPBEIO(GameObject PJIBLJBPEAO)
	{
		NJOGBBOLJDG(0);
	}

	private void EAKPKFFGCOH(float NBKNJLCPBGH)
	{
		GFBONDOPCBL.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, NBKNJLCPBGH);
		EINPDHMMHNO.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, NBKNJLCPBGH);
		HEJJMLHGJHM.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, NBKNJLCPBGH);
	}

	private void HHDCMEGGCPN()
	{
		APCFHMHAEKL.KJKHOEOBEPE(JLDANEKNAAH: false);
		OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: false);
		AHOANAEOMJL.KJKHOEOBEPE(JLDANEKNAAH: false);
		GNFHEGJOLAO.KJKHOEOBEPE(JLDANEKNAAH: false);
		AOIFAJFFMMC.KJKHOEOBEPE(JLDANEKNAAH: false);
		ALKLEMEHFKH.KJKHOEOBEPE(JLDANEKNAAH: false);
		NOKDHKLIANA.KJKHOEOBEPE(JLDANEKNAAH: false);
		GBOCAMAICFM.KJKHOEOBEPE(JLDANEKNAAH: false);
		NAKPGCJKCJL.KJKHOEOBEPE(JLDANEKNAAH: false);
		HEJBGGLFFAH.KJKHOEOBEPE(JLDANEKNAAH: false);
		DCJFLEKGLLC.KJKHOEOBEPE(JLDANEKNAAH: false);
		OHCAOHADBAJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		GKEGCNDJJFM.KJKHOEOBEPE(JLDANEKNAAH: false);
		PDOLIMOKOKO.KJKHOEOBEPE(JLDANEKNAAH: false);
		KLDBIJLMANH = 0f;
		MFFCCKBDJHC = 0f;
		NKPLKEBPCCL.KJKHOEOBEPE(JLDANEKNAAH: false);
		FBALFFAEKEN.KJKHOEOBEPE(JLDANEKNAAH: false);
		LCBHGCAMGGN.KJKHOEOBEPE(JLDANEKNAAH: false);
		KCBCHFJKKPM.KJKHOEOBEPE(JLDANEKNAAH: false);
		Button[] eBOLJDFEFMK = EBOLJDFEFMK;
		for (int i = 0; i < eBOLJDFEFMK.Length; i++)
		{
			eBOLJDFEFMK[i].interactable = false;
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void MOCHJKMDCOO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0008: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ >= (int)checked((sbyte)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000d: Stack underflow*/ == (ushort)/*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3u <= 4294967192u)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ > /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0014: Read out of bounds.*/;
	}
}
