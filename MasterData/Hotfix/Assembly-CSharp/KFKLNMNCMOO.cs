using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KFKLNMNCMOO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class EOHILIBMCPF
	{
		public uint CHMPLFFAEPM;

		public bool KHIEACLOKGJ;

		public uint FAKLPCHKDAF;

		public uint DBPBCKCJNBE;

		public List<uint> KBIICPOBAFD;

		public Action LBICNHFEIDA;

		public EOHILIBMCPF()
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

	private static readonly int PGDADGMPBIE = Animator.StringToHash("FadeIn");

	private static readonly int ABGAKEAGAGK = Animator.StringToHash("FadeOut");

	private static readonly int IBKCIHOHPAO = Animator.StringToHash("FadeIn01");

	private static readonly int NCDHHHDFGAI = Animator.StringToHash("FadeOut01");

	private EOHILIBMCPF FJOHFBDLKDH;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Text KFOACKKLHMP;

	private ScrollListChild PKFJLAGDEBM;

	private RectTransform NLAOAJCBEBO;

	private RectTransform FADLIAOMDFA;

	private ScrollListChild LBFCLLPICCC;

	private Animator IIELBLPBLKC;

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		FJOHFBDLKDH?.LBICNHFEIDA?.Invoke();
		base.FALCDMCOLAO();
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
	}

	private void JDCDBANLCCB(GameObject ILBHDFODPJI)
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		if (FJOHFBDLKDH.KHIEACLOKGJ)
		{
			HGIMCLHIOEK();
		}
		else
		{
			KEEAGPBOFJI();
		}
		new KIOMKEJGNHO(PKFJLAGDEBM.JBJILGPFMHJ()).EHHDIGMOFAA(BJMENJHCOMK.EFDKKADCAMA(), HOMJKCMHFCE.OEFJKLGKDEC(399216), BJMENJHCOMK.LAOGMANHGIN(EIJDILBKAGF.InvestigationTypeCombat));
		new KIOMKEJGNHO(PKFJLAGDEBM.JBJILGPFMHJ()).EHHDIGMOFAA(BJMENJHCOMK.MBFAPNEOJJN(), HOMJKCMHFCE.OEFJKLGKDEC(399217), FJOHFBDLKDH.DBPBCKCJNBE.ToString());
		new KIOMKEJGNHO(PKFJLAGDEBM.JBJILGPFMHJ()).EHHDIGMOFAA(BJMENJHCOMK.GFFCBDBIKDK(), HOMJKCMHFCE.OEFJKLGKDEC(399218), FJOHFBDLKDH.FAKLPCHKDAF.ToString());
		MIJGPIOECCC mIJGPIOECCC = Singleton<EJNANJKMKOA>.Instance.MKFFJFGCEEI(FJOHFBDLKDH.CHMPLFFAEPM);
		new KIOMKEJGNHO(PKFJLAGDEBM.JBJILGPFMHJ()).EHHDIGMOFAA(BJMENJHCOMK.PDKNPGHNKDB(), HOMJKCMHFCE.OEFJKLGKDEC(399219), $"{mIJGPIOECCC.OMDOIKFEDDI}/{mIJGPIOECCC.LJHELKJOAOD}");
		if (FJOHFBDLKDH.KBIICPOBAFD.Count > 0)
		{
			FADLIAOMDFA.KJKHOEOBEPE(JLDANEKNAAH: true);
			NLAOAJCBEBO.KJKHOEOBEPE(JLDANEKNAAH: false);
			for (int i = 0; i < FJOHFBDLKDH.KBIICPOBAFD.Count; i++)
			{
				COCAFHBMANJ cOCAFHBMANJ = new COCAFHBMANJ(LBFCLLPICCC.JBJILGPFMHJ());
				cOCAFHBMANJ.PBGMGGFDEEJ(FJOHFBDLKDH.KBIICPOBAFD.get_Item(i));
				FEJHIIBMOMM dataById = LKPKEOCIFAI.MJKMPFOLMJK.GetDataById(FJOHFBDLKDH.KBIICPOBAFD.get_Item(i));
				cOCAFHBMANJ.HDMHBMDFMPL(dataById.OLHNBCHIGML);
			}
		}
		else
		{
			FADLIAOMDFA.KJKHOEOBEPE(JLDANEKNAAH: false);
			NLAOAJCBEBO.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (FJOHFBDLKDH.KHIEACLOKGJ)
		{
			IIELBLPBLKC.SetTrigger(PGDADGMPBIE);
		}
		else
		{
			IIELBLPBLKC.SetTrigger(IBKCIHOHPAO);
		}
	}

	private void HGIMCLHIOEK()
	{
		KFOACKKLHMP.text = HOMJKCMHFCE.OEFJKLGKDEC(399215);
	}

	private void KEEAGPBOFJI()
	{
		KFOACKKLHMP.text = HOMJKCMHFCE.OEFJKLGKDEC(399222);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		KFOACKKLHMP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Result");
		PKFJLAGDEBM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_CombatInfo");
		NLAOAJCBEBO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardEmpty");
		FADLIAOMDFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward");
		LBFCLLPICCC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Reward");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
	}

	public KFKLNMNCMOO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		FJOHFBDLKDH = BLBAOLKJKLI.CEGOMBCLFEM as EOHILIBMCPF;
	}

	protected override void CBNHIAGIGNK()
	{
		if (FJOHFBDLKDH.KHIEACLOKGJ)
		{
			IIELBLPBLKC.SetTrigger(ABGAKEAGAGK);
		}
		else
		{
			IIELBLPBLKC.SetTrigger(NCDHHHDFGAI);
		}
		base.CBNHIAGIGNK();
	}
}
