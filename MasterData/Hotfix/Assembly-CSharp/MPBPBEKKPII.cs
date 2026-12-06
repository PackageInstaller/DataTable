using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MPBPBEKKPII : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private BBMLDPELHHH GBENGEIFJFO;

	private PAKOMJHNHEF OMPJMICDBND;

	private List<IIBGPFGIMKE> GKNODLGGJEB = new List<IIBGPFGIMKE>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild GAOOEMDPINM;

	private ScrollListChild BFDIFOOMICI;

	private ScrollListChild OHCBNPGNGIL;

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void FOGLGKIFBND(GameObject PJIBLJBPEAO)
	{
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void IJEKMAGCMCD()
	{
		for (int i = 0; i < 2; i++)
		{
			IIBGPFGIMKE iIBGPFGIMKE = new IIBGPFGIMKE(OHCBNPGNGIL.GHHMGPGKEBD());
			iIBGPFGIMKE.PKBKGFGNFBL((APNINOCKOFD)i, NPNPMMNIPOM);
			GKNODLGGJEB.Add(iIBGPFGIMKE);
		}
		NPNPMMNIPOM(APNINOCKOFD.AddGuild);
	}

	public override void KOEBHNEGABE(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB, bool CEHPAIFMFEJ = false, bool HCBGDFJMKCK = false)
	{
		base.KOEBHNEGABE(CALAGKJPPDG, LCHDHKPOFMB, CEHPAIFMFEJ, HCBGDFJMKCK);
		Singleton<BGOLELMCJCK>.Instance.PAPALGDPAPF = true;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		GAOOEMDPINM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_JoinIn_0");
		BFDIFOOMICI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_CreatNew_1");
		OHCBNPGNGIL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTopRightBtn");
	}

	private void NPNPMMNIPOM(APNINOCKOFD PAPJDGEPNMB)
	{
		for (int i = 0; i < GKNODLGGJEB.Count; i++)
		{
			GKNODLGGJEB.get_Item(i).LIFGEAPPCNK(i != (int)PAPJDGEPNMB);
		}
		switch (PAPJDGEPNMB)
		{
		case APNINOCKOFD.AddGuild:
			if (OMPJMICDBND == null)
			{
				OMPJMICDBND = new PAKOMJHNHEF(GAOOEMDPINM.GHHMGPGKEBD());
			}
			OMPJMICDBND.AGHHMENBCAK(IDJOLHPECMD: true);
			GBENGEIFJFO?.AGHHMENBCAK(IDJOLHPECMD: false);
			break;
		case APNINOCKOFD.CreateGuild:
			if (GBENGEIFJFO == null)
			{
				GBENGEIFJFO = new BBMLDPELHHH(BFDIFOOMICI.GHHMGPGKEBD());
			}
			OMPJMICDBND?.AGHHMENBCAK(IDJOLHPECMD: false);
			GBENGEIFJFO.AGHHMENBCAK(IDJOLHPECMD: true);
			break;
		}
	}

	private void CFDDNGDEHAC(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		IJEKMAGCMCD();
		Singleton<BGOLELMCJCK>.Instance.PAPALGDPAPF = true;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		OMPJMICDBND?.GNFJLAOAEMN();
		Singleton<BGOLELMCJCK>.Instance.PAPALGDPAPF = false;
	}

	private void FNPEFJKOMKG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGuildEditPanel);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NMGGHMIEONN();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		GBENGEIFJFO?.ALOHINJCNFG();
		OMPJMICDBND?.ALOHINJCNFG();
	}

	public MPBPBEKKPII(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void NMGGHMIEONN()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = FNPEFJKOMKG;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = CFDDNGDEHAC;
	}
}
