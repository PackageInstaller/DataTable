using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GBANKONDPEH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum IBELPIGGGJE
	{
		TodayMessage,
		FavoriteMessage
	}

	private global::GCIBBJCGLOA<IBELPIGGGJE> PHKGDBAKJAK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private GFButton NBNDFNLLGDL;

	private ScrollListChild BDNNODILBOP;

	private RectTransform CLENDNPFPAO;

	private RectTransform ALAGMPDILJA;

	private RectTransform BJFJNMBJFOG;

	private RectTransform OHLCHCGPLKH;

	private RectTransform IMLJEMDDOCI;

	private RectTransform NMIHOILFFEM;

	private RectTransform GCBHAGMAPJA;

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		PHKGDBAKJAK.PPLJNFLDJLE();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		NBNDFNLLGDL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Collection");
		BDNNODILBOP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_LeftTab");
		CLENDNPFPAO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Message");
		ALAGMPDILJA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FavoriteMessage");
		BJFJNMBJFOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Snow");
		OHLCHCGPLKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sunny");
		IMLJEMDDOCI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Haze");
		NMIHOILFFEM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Rain");
		GCBHAGMAPJA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NewCollectionPoint");
	}

	private void FJKOIHNIMCF(MJBABAJDFAN APHNAKNEGED)
	{
		switch (APHNAKNEGED)
		{
		case MJBABAJDFAN.Sunny:
		case MJBABAJDFAN.Cloudy:
		case MJBABAJDFAN.HighTemperatures:
			BJFJNMBJFOG.KJKHOEOBEPE(JLDANEKNAAH: false);
			OHLCHCGPLKH.KJKHOEOBEPE(JLDANEKNAAH: true);
			IMLJEMDDOCI.KJKHOEOBEPE(JLDANEKNAAH: false);
			NMIHOILFFEM.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		case MJBABAJDFAN.Smoggy:
		case MJBABAJDFAN.FloatingDusty:
			BJFJNMBJFOG.KJKHOEOBEPE(JLDANEKNAAH: false);
			OHLCHCGPLKH.KJKHOEOBEPE(JLDANEKNAAH: false);
			IMLJEMDDOCI.KJKHOEOBEPE(JLDANEKNAAH: true);
			NMIHOILFFEM.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		case MJBABAJDFAN.Rainy:
		case MJBABAJDFAN.ThunderStorm:
		case MJBABAJDFAN.ColdWave:
			BJFJNMBJFOG.KJKHOEOBEPE(JLDANEKNAAH: false);
			OHLCHCGPLKH.KJKHOEOBEPE(JLDANEKNAAH: false);
			IMLJEMDDOCI.KJKHOEOBEPE(JLDANEKNAAH: false);
			NMIHOILFFEM.KJKHOEOBEPE(JLDANEKNAAH: true);
			break;
		case MJBABAJDFAN.Cool:
		case MJBABAJDFAN.Snowy:
		case MJBABAJDFAN.Windy:
			BJFJNMBJFOG.KJKHOEOBEPE(JLDANEKNAAH: true);
			OHLCHCGPLKH.KJKHOEOBEPE(JLDANEKNAAH: false);
			IMLJEMDDOCI.KJKHOEOBEPE(JLDANEKNAAH: false);
			NMIHOILFFEM.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		default:
			BJFJNMBJFOG.KJKHOEOBEPE(JLDANEKNAAH: false);
			OHLCHCGPLKH.KJKHOEOBEPE(JLDANEKNAAH: false);
			IMLJEMDDOCI.KJKHOEOBEPE(JLDANEKNAAH: false);
			NMIHOILFFEM.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		}
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = HCLBGANPGAM;
		MHCKECCEIAH.DCCGIKDBLPO(NBNDFNLLGDL).onClick = KOAJFKEJKDN;
	}

	public GBANKONDPEH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000e: Invalid comparison between I4 and F8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3.0 > -4.181865092658723E-162)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ != /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0018: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		}
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(NBNDFNLLGDL).onClick = null;
	}

	private void HCLBGANPGAM(GameObject ILBHDFODPJI)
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
		PHKGDBAKJAK = new global::GCIBBJCGLOA<IBELPIGGGJE>();
		PHKGDBAKJAK.LPGHBBNLIFA(CPKHKOELDJD, JLKBIMPMKME, null, null);
		PHKGDBAKJAK.MLOGMAKDOEA(IBELPIGGGJE.TodayMessage);
		FJKOIHNIMCF((MJBABAJDFAN)Singleton<MNHIKANILBN>.Instance.GOHPPGIFHJE().APHNAKNEGED);
		UIRedPointWatcher.FNHOIPPPNIL(GCBHAGMAPJA, "Main/Lobby/LobbyMessageBoard/NewCollection");
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		PHKGDBAKJAK.GCOIBHGFMOC();
		BDNNODILBOP.PNIJEOPHBEE();
		base.FALCDMCOLAO();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		PHKGDBAKJAK.PPLJNFLDJLE();
	}

	private global::ONKMKGKDLOA<object> JLKBIMPMKME(IBELPIGGGJE IEILGMKCPBD)
	{
		return IEILGMKCPBD switch
		{
			IBELPIGGGJE.TodayMessage => (global::ONKMKGKDLOA<object>)new ECEMCJPDAID(CLENDNPFPAO), 
			IBELPIGGGJE.FavoriteMessage => new FHEOABDBJPG(ALAGMPDILJA), 
			_ => null, 
		};
	}

	private global::ILIPKMFINDP<IBELPIGGGJE> CPKHKOELDJD(IBELPIGGGJE IEILGMKCPBD)
	{
		return new IAGKAFDMEAF(BDNNODILBOP.JBJILGPFMHJ());
	}

	private void KOAJFKEJKDN(GameObject ILBHDFODPJI)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyMessageBoardPlotPanel);
	}
}
