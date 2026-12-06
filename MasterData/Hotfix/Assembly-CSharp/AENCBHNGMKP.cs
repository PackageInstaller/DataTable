using System;
using System.Collections.Generic;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AENCBHNGMKP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class FIONMOANHAM
	{
		public uint EIGGGKAIBMI;

		public int KMIACNBHFIH;

		public int KOLANKPIEKJ;

		public List<uint> MJBEIBBKNIN;

		public Action LBICNHFEIDA;

		public FIONMOANHAM()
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

	private FIONMOANHAM FJOHFBDLKDH;

	private List<OGICEGNKIIO> BBMHALKJDDP = new List<OGICEGNKIIO>();

	private List<COCAFHBMANJ> JOKMAGDKKIA = new List<COCAFHBMANJ>();

	private LuaBindingNew EBPOFLJGDIC;

	private Animator OJKFPJOMLLA;

	private Button GDAFPBPJKPG;

	private ScrollListChild BAELEOIGFOD;

	private ScrollListChild GHBNELPHPCD;

	private RectTransform NLAOAJCBEBO;

	private RectTransform KBHEPBIBDCO;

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

	public AENCBHNGMKP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		FJOHFBDLKDH = BLBAOLKJKLI.CEGOMBCLFEM as FIONMOANHAM;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OJKFPJOMLLA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnima_Root");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		BAELEOIGFOD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Content");
		GHBNELPHPCD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Rewards");
		NLAOAJCBEBO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardEmpty");
		KBHEPBIBDCO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Rewards");
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		for (int i = 0; i < BBMHALKJDDP.Count; i++)
		{
			BBMHALKJDDP.get_Item(i).MHEEICBDOEE();
		}
		BBMHALKJDDP.Clear();
		BAELEOIGFOD.PNIJEOPHBEE();
		for (int j = 0; j < JOKMAGDKKIA.Count; j++)
		{
			JOKMAGDKKIA.get_Item(j).MHEEICBDOEE();
		}
		JOKMAGDKKIA.Clear();
		GHBNELPHPCD.PNIJEOPHBEE();
		FJOHFBDLKDH.LBICNHFEIDA?.Invoke();
		base.FALCDMCOLAO();
	}

	private void IFPIOEPCKGD()
	{
		OGICEGNKIIO oGICEGNKIIO = new OGICEGNKIIO(BAELEOIGFOD.JBJILGPFMHJ());
		Sprite hJANMMINPGN = APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Guild/Main/Icon_GuildWarSettlement_Efficiency");
		oGICEGNKIIO.PKBKGFGNFBL(hJANMMINPGN, HOMJKCMHFCE.OEFJKLGKDEC(399236), BJMENJHCOMK.LAOGMANHGIN(EIJDILBKAGF.InvestigationTypeCollect));
		BBMHALKJDDP.Add(oGICEGNKIIO);
		OGICEGNKIIO oGICEGNKIIO2 = new OGICEGNKIIO(BAELEOIGFOD.JBJILGPFMHJ());
		Sprite hJANMMINPGN2 = APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Guild/Main/Icon_GuildWarBattleSettlement_2");
		oGICEGNKIIO2.PKBKGFGNFBL(hJANMMINPGN2, HOMJKCMHFCE.OEFJKLGKDEC(399237), FJOHFBDLKDH.EIGGGKAIBMI.ToString());
		BBMHALKJDDP.Add(oGICEGNKIIO2);
		Sprite hJANMMINPGN3 = APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Guild/Main/Icon_GuildWarSettlement_Action");
		OGICEGNKIIO oGICEGNKIIO3 = new OGICEGNKIIO(BAELEOIGFOD.JBJILGPFMHJ());
		oGICEGNKIIO3.PKBKGFGNFBL(hJANMMINPGN3, HOMJKCMHFCE.OEFJKLGKDEC(399238), (-FJOHFBDLKDH.KMIACNBHFIH).ToString());
		BBMHALKJDDP.Add(oGICEGNKIIO3);
		OGICEGNKIIO oGICEGNKIIO4 = new OGICEGNKIIO(BAELEOIGFOD.JBJILGPFMHJ());
		oGICEGNKIIO4.PKBKGFGNFBL(hJANMMINPGN3, HOMJKCMHFCE.OEFJKLGKDEC(399239), FJOHFBDLKDH.KOLANKPIEKJ.ToString());
		BBMHALKJDDP.Add(oGICEGNKIIO4);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		if (FJOHFBDLKDH == null)
		{
			LoggerHelper.Error("面板需要有合法的输入参数才能打开");
			OBBAHOMKLNP();
		}
		else
		{
			IFPIOEPCKGD();
			BGLOMPPCOBC();
		}
	}

	private void BGLOMPPCOBC()
	{
		int count = FJOHFBDLKDH.MJBEIBBKNIN.Count;
		KBHEPBIBDCO.KJKHOEOBEPE(count > 0);
		NLAOAJCBEBO.KJKHOEOBEPE(count <= 0);
		for (int i = 0; i < count; i++)
		{
			COCAFHBMANJ cOCAFHBMANJ;
			if (i < JOKMAGDKKIA.Count)
			{
				cOCAFHBMANJ = JOKMAGDKKIA.get_Item(i);
			}
			else
			{
				cOCAFHBMANJ = new COCAFHBMANJ(GHBNELPHPCD.JBJILGPFMHJ());
				JOKMAGDKKIA.Add(cOCAFHBMANJ);
			}
			cOCAFHBMANJ.AGHHMENBCAK(IDJOLHPECMD: true);
			uint num = FJOHFBDLKDH.MJBEIBBKNIN.get_Item(i);
			FEJHIIBMOMM dataById = LKPKEOCIFAI.MJKMPFOLMJK.GetDataById(num);
			cOCAFHBMANJ.PBGMGGFDEEJ(num);
			cOCAFHBMANJ.HDMHBMDFMPL(dataById.OLHNBCHIGML);
		}
		for (int j = count; j < JOKMAGDKKIA.Count; j++)
		{
			JOKMAGDKKIA.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}
}
