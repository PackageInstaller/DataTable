using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JLMHMKNKKOL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum CGJGPPOEDCD
	{
		Random,
		Fixed
	}

	private CGJGPPOEDCD JHAKGGKHGGK;

	private bool EFCPIOAJNKF;

	private List<uint> NCDKNKNDIMD = new List<uint>();

	private List<LNHECHIEIEM> KBIBKOEHPIO = new List<LNHECHIEIEM>();

	private uint LBHOBBJNDJP = 7u;

	private bool NENHHNHDECP;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Button GDAFPBPJKPG;

	private GFButton BLDFAKMEHJA;

	private GFButton ECBMEDOHPHF;

	private GFButton DLOOICJMMMD;

	private Button MDOKDHOMPNJ;

	private Button AHPKDCHMMLK;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private Text LDIMAGLOLCN;

	private Animator LOBDOALHDCB;

	private Text GMKMFJMJLDD;

	private Animator HNIOHCMAHBC;

	private RectTransform CIMDINNKPIN;

	private RectTransform LGKGCFDAIOJ;

	private Text BJNFMPMMGFN;

	private Image AGOLDKEDGKJ;

	private void GDNFNEGKLLI(GameObject PJIBLJBPEAO)
	{
		if (JHAKGGKHGGK != CGJGPPOEDCD.Fixed)
		{
			JHAKGGKHGGK = CGJGPPOEDCD.Fixed;
			CONAICOCBPJ();
		}
	}

	private void MEONPHPPIFB(GameObject PJIBLJBPEAO)
	{
		if (JHAKGGKHGGK != CGJGPPOEDCD.Random)
		{
			JHAKGGKHGGK = CGJGPPOEDCD.Random;
			CONAICOCBPJ();
		}
	}

	private bool ALEAODFKDOD()
	{
		bool flag = Singleton<ELCLECKEIGP>.Instance.OJIPNCBFBGC();
		bool flag2 = Singleton<ELCLECKEIGP>.Instance.HEDBBIJBPJE();
		RepeatedField<uint> repeatedField = Singleton<ELCLECKEIGP>.Instance.HKJJGCHLGDG();
		bool flag3 = repeatedField.Count == NCDKNKNDIMD.Count && repeatedField.SequenceEqual(NCDKNKNDIMD);
		if (flag != (JHAKGGKHGGK == CGJGPPOEDCD.Random))
		{
			return true;
		}
		if (flag2 != EFCPIOAJNKF)
		{
			return true;
		}
		if (!flag3)
		{
			return true;
		}
		return false;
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(BLDFAKMEHJA).onClick = MEONPHPPIFB;
		MHCKECCEIAH.DCCGIKDBLPO(DLOOICJMMMD).onClick = GDNFNEGKLLI;
		MHCKECCEIAH.DCCGIKDBLPO(ECBMEDOHPHF).onClick = LEBJNLHBHMM;
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = DHKANLEIBBF;
		MLMKNPCIAIB(BEPKGMHGKDF.OnWelcomeSetGuns, CCJJLBMONNC);
		JHAKGGKHGGK = ((!Singleton<ELCLECKEIGP>.Instance.OJIPNCBFBGC()) ? CGJGPPOEDCD.Fixed : CGJGPPOEDCD.Random);
		CONAICOCBPJ();
		EFCPIOAJNKF = Singleton<ELCLECKEIGP>.Instance.HEDBBIJBPJE();
		LNAPGLNLDNH();
		foreach (uint item in Singleton<ELCLECKEIGP>.Instance.HKJJGCHLGDG())
		{
			NCDKNKNDIMD.Add(Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(item));
		}
		IDPLBNHBINH();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void AOFKKCJMOPD(LNHECHIEIEM OIAPNLFMIFI)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyChrSelDialog_Welcome, new BJNKMGMKGLB.LPLKPNLAIIG(EFCPIOAJNKF, NCDKNKNDIMD.ToList()));
	}

	private void CCJJLBMONNC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA != null && DKMPBDOFJNA.NGKDJOAJPGD is List<uint> nCDKNKNDIMD)
		{
			NCDKNKNDIMD = nCDKNKNDIMD;
			NENHHNHDECP = true;
		}
	}

	private void LEBJNLHBHMM(GameObject PJIBLJBPEAO)
	{
		EFCPIOAJNKF = !EFCPIOAJNKF;
		LNAPGLNLDNH();
		IDPLBNHBINH();
		FAALMOIFKAC.KJKHOEOBEPE(JLDANEKNAAH: false);
		FAALMOIFKAC.KJKHOEOBEPE(JLDANEKNAAH: true);
		PDOCNHDPILG.MEHAAEBGLAJ(EFCPIOAJNKF ? 901721 : 901722);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		BLDFAKMEHJA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnAll");
		ECBMEDOHPHF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnSet");
		DLOOICJMMMD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnChr");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		LOBDOALHDCB = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_BtnAll");
		GMKMFJMJLDD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_1");
		HNIOHCMAHBC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_BtnChr");
		CIMDINNKPIN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Ban");
		LGKGCFDAIOJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Ban_1");
		BJNFMPMMGFN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_2");
		AGOLDKEDGKJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBan");
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (ALEAODFKDOD())
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(901723), (object BPHHALPPCME) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			});
		}
		else
		{
			OBBAHOMKLNP();
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		if (!ALEAODFKDOD())
		{
			OBBAHOMKLNP();
			return;
		}
		if (JHAKGGKHGGK == CGJGPPOEDCD.Fixed && NCDKNKNDIMD.Count == 0)
		{
			PDOCNHDPILG.LMNJKPJOPIG(901718);
			return;
		}
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		repeatedField.AddRange(NCDKNKNDIMD);
		Singleton<ELCLECKEIGP>.Instance.JJGENJNAGML(JHAKGGKHGGK == CGJGPPOEDCD.Random, repeatedField, EFCPIOAJNKF ? 1u : 0u, (int JDDALMNFPKL) =>
		{
			if (JDDALMNFPKL == -1000001)
			{
				PDOCNHDPILG.MEHAAEBGLAJ(901719);
				OBBAHOMKLNP();
			}
		});
	}

	private void IDPLBNHBINH()
	{
		for (int i = 0; i < LBHOBBJNDJP; i++)
		{
			LNHECHIEIEM lNHECHIEIEM;
			if (i < KBIBKOEHPIO.Count)
			{
				lNHECHIEIEM = KBIBKOEHPIO.get_Item(i);
			}
			else
			{
				lNHECHIEIEM = new LNHECHIEIEM(FAALMOIFKAC.GHHMGPGKEBD());
				KBIBKOEHPIO.Add(lNHECHIEIEM);
			}
			if (i < NCDKNKNDIMD.Count)
			{
				lNHECHIEIEM.PKBKGFGNFBL(NCDKNKNDIMD.get_Item(i), AOFKKCJMOPD);
				if (EFCPIOAJNKF)
				{
					lNHECHIEIEM.OCJHPGDFPFE(AEGBDPPNNHC: true);
				}
				else
				{
					lNHECHIEIEM.IJLLKDOOGNI(AEGBDPPNNHC: true, i + 1);
				}
			}
			else
			{
				lNHECHIEIEM.NBOILJEKBNC(AOFKKCJMOPD);
				lNHECHIEIEM.OCJHPGDFPFE(AEGBDPPNNHC: false);
			}
		}
		ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(901716) + $"{NCDKNKNDIMD.Count}/{LBHOBBJNDJP}";
	}

	[CompilerGenerated]
	private void PHLOIHPBFBG(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CONAICOCBPJ()
	{
		if (JHAKGGKHGGK == CGJGPPOEDCD.Random)
		{
			LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(901724);
			GMKMFJMJLDD.text = HOMJKCMHFCE.OEFJKLGKDEC(901725);
			LOBDOALHDCB.SetBool("Sel", value: true);
			HNIOHCMAHBC.SetBool("Sel", value: false);
			CIMDINNKPIN.KJKHOEOBEPE(JLDANEKNAAH: false);
			LGKGCFDAIOJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(901725);
			GMKMFJMJLDD.text = HOMJKCMHFCE.OEFJKLGKDEC(901724);
			LOBDOALHDCB.SetBool("Sel", value: false);
			HNIOHCMAHBC.SetBool("Sel", value: true);
			CIMDINNKPIN.KJKHOEOBEPE(JLDANEKNAAH: true);
			LGKGCFDAIOJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (NENHHNHDECP)
		{
			NENHHNHDECP = false;
			IDPLBNHBINH();
			FAALMOIFKAC.KJKHOEOBEPE(JLDANEKNAAH: false);
			FAALMOIFKAC.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	private void LNAPGLNLDNH()
	{
		if (EFCPIOAJNKF)
		{
			BJNFMPMMGFN.text = HOMJKCMHFCE.OEFJKLGKDEC(901713);
			AGOLDKEDGKJ.sprite = APCFNMEIDEM.DJGMDMENJDO("Icon_Lobby_Random");
		}
		else
		{
			BJNFMPMMGFN.text = HOMJKCMHFCE.OEFJKLGKDEC(901712);
			AGOLDKEDGKJ.sprite = APCFNMEIDEM.DJGMDMENJDO("Icon_Lobby_Order");
		}
	}

	[CompilerGenerated]
	private void NAABLMMAGDJ(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL == -1000001)
		{
			PDOCNHDPILG.MEHAAEBGLAJ(901719);
			OBBAHOMKLNP();
		}
	}

	public JLMHMKNKKOL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}
}
