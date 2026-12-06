using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NPEKFPFJCGP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class FHDMBFBJMIE
	{
		public GFPEHLLPMFL JHDDKPHKEMC;

		public FHDMBFBJMIE()
		{
			JHDDKPHKEMC = GFPEHLLPMFL.MainRoom;
		}

		public FHDMBFBJMIE(GFPEHLLPMFL JHDDKPHKEMC)
		{
			this.JHDDKPHKEMC = JHDDKPHKEMC;
		}
	}

	public enum GFPEHLLPMFL
	{
		MainRoom,
		QuestRoom,
		WorkRoom
	}

	private FHDMBFBJMIE JKDLNFGCMHA;

	private GFPEHLLPMFL JHDDKPHKEMC;

	private GMALIIONJHH KPKAJIIDBMD;

	private EADFHMECELI KKEMKCFDBOL;

	private LKMHMIJIIKH LEAGMNJPJAF;

	private Transform OHDKKJCKHFD;

	private Transform HKOKOCPBHKF;

	private Transform DFEBEDDBKID;

	private uint JCNCOJKDONK;

	private bool POJPHENEIPM;

	private static bool PCANCGNMCIH;

	private LuaBindingNew EBPOFLJGDIC;

	private Button APGAMIJCDHE;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Button EPHCGCBPJMF;

	private Button ENLINPHIBHL;

	private Button EGJLMHGKDHA;

	private ScrollListChild KIIHCGPDAIL;

	private ScrollListChild MLNOJNJPPNM;

	private ScrollListChild GFNFFJLLHBA;

	private unsafe BIKHJNADLGI IADCFBGBEMO
	{
		get
		{
			_ = *(short*)5;
			/*Error near IL_0002: Invalid branch target*/;
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		IOAHPGBIFOF();
	}

	private void DLOFEACKEEJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = NNHIIEKMBGE;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = FFIHABJCMFF;
		MHCKECCEIAH.DCCGIKDBLPO(EPHCGCBPJMF).onClick = OOBAFFGPEAJ;
		MHCKECCEIAH.DCCGIKDBLPO(ENLINPHIBHL).onClick = IPGGEJHMHMH;
		MHCKECCEIAH.DCCGIKDBLPO(EGJLMHGKDHA).onClick = LPKNNJIGAIL;
	}

	private void FFIHABJCMFF(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	[CompilerGenerated]
	private void IDFBKLNMOCP(int BPHHALPPCME)
	{
		PCANCGNMCIH = false;
		if (BPHHALPPCME == -1000001 && BFNMHCFDELN == APPKLJPNHMB.Show)
		{
			ALOHINJCNFG();
		}
	}

	private void NNHIIEKMBGE(GameObject ILBHDFODPJI)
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

	private void GEDMJCMECNK()
	{
		HKOKOCPBHKF.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void IPGGEJHMHMH(GameObject PJIBLJBPEAO)
	{
		JHDDKPHKEMC = GFPEHLLPMFL.MainRoom;
		BNOFDEPACDJ(JHDDKPHKEMC);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void NDJOHJLCLKB()
	{
		OHDKKJCKHFD.KJKHOEOBEPE(JLDANEKNAAH: false);
		foreach (GDFEHAAFFIP item in Singleton<FOPPEEBGHKL>.Instance.DNEILMGMDOH)
		{
			if (item.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.Acceptable || item.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.ReadyToSubmit)
			{
				OHDKKJCKHFD.KJKHOEOBEPE(JLDANEKNAAH: true);
				break;
			}
		}
	}

	public NPEKFPFJCGP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		NGHOELNANMG = true;
		if (JKDLNFGCMHA != null)
		{
			JKDLNFGCMHA = BLBAOLKJKLI.CEGOMBCLFEM as FHDMBFBJMIE;
			JHDDKPHKEMC = JKDLNFGCMHA.JHDDKPHKEMC;
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		uint num = Singleton<MHJIIPMGNOD>.Instance.JICNCBDEDPC;
		if (!POJPHENEIPM || JCNCOJKDONK != num)
		{
			OMCIEFGPKIN(IADCFBGBEMO, DLKJKFDFOJE: false);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		APGAMIJCDHE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_TouchPad");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		EPHCGCBPJMF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnContact");
		ENLINPHIBHL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnPrepare");
		EGJLMHGKDHA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnOperate");
		KIIHCGPDAIL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Contact_0");
		MLNOJNJPPNM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Prepare_1");
		GFNFFJLLHBA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Operate_2");
	}

	public static void CBGJEAMDAKB()
	{
		if (PCANCGNMCIH)
		{
			return;
		}
		PCANCGNMCIH = true;
		Singleton<FOPPEEBGHKL>.Instance.BJIDIKFBHHG((int o) =>
		{
			PCANCGNMCIH = false;
			if (o == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideMainPanel);
			}
		});
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		Singleton<FOPPEEBGHKL>.Instance.BJIDIKFBHHG((int BPHHALPPCME) =>
		{
			PCANCGNMCIH = false;
			if (BPHHALPPCME == -1000001 && BFNMHCFDELN == APPKLJPNHMB.Show)
			{
				ALOHINJCNFG();
			}
		});
	}

	private void IOAHPGBIFOF()
	{
	}

	private void OOBAFFGPEAJ(GameObject PJIBLJBPEAO)
	{
		JHDDKPHKEMC = GFPEHLLPMFL.QuestRoom;
		BNOFDEPACDJ(JHDDKPHKEMC);
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		BIKHJNADLGI bIKHJNADLGI = IADCFBGBEMO;
		bIKHJNADLGI?.FCHGPGONDMM(KGLHBNLBMMA: true);
		PJFCEDLEMGI(bIKHJNADLGI);
		OMCIEFGPKIN(bIKHJNADLGI, DLKJKFDFOJE: true);
		BNOFDEPACDJ(JHDDKPHKEMC);
		MAIFJPCNBGP();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		OHDKKJCKHFD = EPHCGCBPJMF.transform.Find("Trans_RedPoint");
		HKOKOCPBHKF = ENLINPHIBHL.transform.Find("Trans_RedPoint");
		DFEBEDDBKID = EGJLMHGKDHA.transform.Find("Trans_RedPoint");
		if (JKDLNFGCMHA == null)
		{
			JHDDKPHKEMC = GFPEHLLPMFL.MainRoom;
		}
		DLOFEACKEEJ();
	}

	private void IMMFEMOHHJA()
	{
		DFEBEDDBKID.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void LPKNNJIGAIL(GameObject PJIBLJBPEAO)
	{
		JHDDKPHKEMC = GFPEHLLPMFL.WorkRoom;
		BNOFDEPACDJ(JHDDKPHKEMC);
	}

	private void OMCIEFGPKIN(BIKHJNADLGI EMFOILBADHK, bool DLKJKFDFOJE)
	{
		uint num = Singleton<MHJIIPMGNOD>.Instance.JICNCBDEDPC;
		if (EMFOILBADHK != null && EMFOILBADHK.IHLGKELEKLH(num, DLKJKFDFOJE))
		{
			JCNCOJKDONK = num;
			POJPHENEIPM = true;
		}
	}

	private void MAIFJPCNBGP()
	{
		NDJOHJLCLKB();
		GEDMJCMECNK();
		IMMFEMOHHJA();
	}

	private void PJFCEDLEMGI(BIKHJNADLGI EMFOILBADHK = null)
	{
		if (EMFOILBADHK == null)
		{
			EMFOILBADHK = IADCFBGBEMO;
		}
		EMFOILBADHK?.DPDAIHKINGD(Singleton<LOFJLNJOJHC>.Instance.AKHAIKLNADO?.FJJCGMPCCFB);
	}

	private void BNOFDEPACDJ(GFPEHLLPMFL JHDDKPHKEMC)
	{
		switch (JHDDKPHKEMC)
		{
		case GFPEHLLPMFL.MainRoom:
			if (KPKAJIIDBMD == null)
			{
				KPKAJIIDBMD = new GMALIIONJHH(MLNOJNJPPNM.GHHMGPGKEBD(), this);
			}
			MLNOJNJPPNM.KJKHOEOBEPE(JLDANEKNAAH: true);
			KIIHCGPDAIL.KJKHOEOBEPE(JLDANEKNAAH: false);
			GFNFFJLLHBA.KJKHOEOBEPE(JLDANEKNAAH: false);
			EPHCGCBPJMF.interactable = true;
			ENLINPHIBHL.interactable = false;
			EGJLMHGKDHA.interactable = true;
			KPKAJIIDBMD.ALOHINJCNFG();
			break;
		case GFPEHLLPMFL.QuestRoom:
			if (KKEMKCFDBOL == null)
			{
				KKEMKCFDBOL = new EADFHMECELI(KIIHCGPDAIL.GHHMGPGKEBD(), this);
			}
			MLNOJNJPPNM.KJKHOEOBEPE(JLDANEKNAAH: false);
			KIIHCGPDAIL.KJKHOEOBEPE(JLDANEKNAAH: true);
			GFNFFJLLHBA.KJKHOEOBEPE(JLDANEKNAAH: false);
			EPHCGCBPJMF.interactable = false;
			ENLINPHIBHL.interactable = true;
			EGJLMHGKDHA.interactable = true;
			KKEMKCFDBOL.ALOHINJCNFG();
			break;
		case GFPEHLLPMFL.WorkRoom:
			if (LEAGMNJPJAF == null)
			{
				LEAGMNJPJAF = new LKMHMIJIIKH(GFNFFJLLHBA.GHHMGPGKEBD(), this);
			}
			MLNOJNJPPNM.KJKHOEOBEPE(JLDANEKNAAH: false);
			KIIHCGPDAIL.KJKHOEOBEPE(JLDANEKNAAH: false);
			GFNFFJLLHBA.KJKHOEOBEPE(JLDANEKNAAH: true);
			EPHCGCBPJMF.interactable = true;
			ENLINPHIBHL.interactable = true;
			EGJLMHGKDHA.interactable = false;
			LEAGMNJPJAF.ALOHINJCNFG();
			break;
		}
	}
}
