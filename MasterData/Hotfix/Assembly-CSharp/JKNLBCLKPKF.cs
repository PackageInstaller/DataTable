using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using IWanna;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JKNLBCLKPKF : IMHDGKKLJKO
{
	private FLBEMHJFCPP KCNMFOKODKP;

	private List<AMMFHKCIDNM> AKOCMHDKHGN = new List<AMMFHKCIDNM>();

	private bool MBPKMCOPCLM;

	private LuaBindingNew EBPOFLJGDIC;

	private Text HFNPHAELKID;

	private Button DBMNIHKPFEJ;

	private Button EKLHLCICAGO;

	private RectTransform GPIOKNLKGIB;

	private RectTransform DKDEJLOACEG;

	private Text AEAEMNGPIFA;

	private Text MJLBPIDMCJF;

	private RectTransform PMABDJPOHOI;

	private RectTransform NPALDGJJAIH;

	private void KCBODEKLFAL(GameObject BPHHALPPCME)
	{
		if (MBPKMCOPCLM)
		{
			return;
		}
		MBPKMCOPCLM = true;
		IWannaGameLauncher.Instance.HBGHGKJEBNF(FBGAJJKBFBK: false, null, () =>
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
		}, PLKNBCMFIPE.DBBDMJHGHCK.Win);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		DBMNIHKPFEJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Again");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		GPIOKNLKGIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AllCollect");
		DKDEJLOACEG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpStar");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		MJLBPIDMCJF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SucDesc");
		PMABDJPOHOI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpineRoot");
		NPALDGJJAIH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NewRecord");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void MDCAAFNNLMJ(GameObject BPHHALPPCME)
	{
		if (!MBPKMCOPCLM)
		{
			MBPKMCOPCLM = true;
			IWannaGameLauncher.Instance.OLFGIFGBBLJ();
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		BCEJMPBBNAB.IMEHFOJFKKB.IFEGFFBNLGJ(1u);
		BCEJMPBBNAB.IMEHFOJFKKB.ECDHPKPEJLA(OMLFDMBPECE: true);
	}

	private void LPFMCAJHENM()
	{
		if (KCNMFOKODKP != null)
		{
			if (KCNMFOKODKP.JOIKMLLLAEF == DLKKBCBFDIO.PEJHJCMIFHL)
			{
				return;
			}
			KCNMFOKODKP.GCOIBHGFMOC();
			KCNMFOKODKP = null;
		}
		KCNMFOKODKP = new FLBEMHJFCPP(DLKKBCBFDIO.PEJHJCMIFHL, "happy", PMABDJPOHOI, EJOBNIPELGF: true);
		KCNMFOKODKP.MMLKGEJFGGL();
	}

	public JKNLBCLKPKF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		MBPKMCOPCLM = false;
	}

	private void JPACMFJFKLL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(DBMNIHKPFEJ).onClick = KCBODEKLFAL;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = MDCAAFNNLMJ;
	}

	[CompilerGenerated]
	private void GDEFBKLDFOM()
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

	private void AANPNBJLCBI()
	{
		AEAEMNGPIFA.text = FNOAEGPOJKD.BOKBNACOEGG(AJBEGINAEJG.TotalTimeSinceStartup);
		MJLBPIDMCJF.text = DLKKBCBFDIO.EODCAOFMCJG.EFBNCCHMFCE;
		uint num = Singleton<OEFDBCLGLED>.Instance.PMHAPIHCIMF(IWannaGameSave.Instance.GameSave.StartStage);
		if (num == 0)
		{
			NPALDGJJAIH.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			NPALDGJJAIH.KJKHOEOBEPE((uint)(AJBEGINAEJG.TotalTimeSinceStartup * 1000f) < num);
		}
		for (int i = 0; i < 5; i++)
		{
			AKOCMHDKHGN.get_Item(i).AGHHMENBCAK(DLKKBCBFDIO.IMAICEODEPA > i);
			AKOCMHDKHGN.get_Item(i).HHJFKIFEALP(i < AJBEGINAEJG.CollectCoin);
		}
		GPIOKNLKGIB.KJKHOEOBEPE(AJBEGINAEJG.CollectCoin == DLKKBCBFDIO.CPNDFIDKOMJ);
		LPFMCAJHENM();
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		for (int i = 0; i < 5; i++)
		{
			Transform iIHMKDNGOAA = DKDEJLOACEG.Find("Trans_GrpStarItem" + ((i == 0) ? "" : i.ToString()));
			AKOCMHDKHGN.Add(new AMMFHKCIDNM(iIHMKDNGOAA));
		}
		MLLNNPOCEDM.GGIKAPJFCNL<IWannaPauseMask>();
		JPACMFJFKLL();
		AANPNBJLCBI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		KCNMFOKODKP?.GCOIBHGFMOC();
		KCNMFOKODKP = null;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}
}
