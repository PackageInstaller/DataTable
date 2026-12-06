using System.Collections.Generic;
using Activities.ActivityKittyCafe;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HBGNCNGPGDO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private GPCCMDPBJDP LBAGFFMFJLC;

	private bool PKMOINEKCNC;

	private Dictionary<JICEBKJMKHE.LAJLJKDMCJI, ADMEPPGFGHI> KMMFAPHPICP = new Dictionary<JICEBKJMKHE.LAJLJKDMCJI, ADMEPPGFGHI>(3);

	private Dictionary<JICEBKJMKHE.LAJLJKDMCJI, NFGMGLEHCMD> CALELGLPLBN = new Dictionary<JICEBKJMKHE.LAJLJKDMCJI, NFGMGLEHCMD>(3);

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMFMGBIJFIM;

	private ScrollListChild OMFEBGPCKLD;

	private ScrollListChild BKICPHPNJBG;

	private ScrollListChild EDJCHIGMNHL;

	private ScrollListChild OELPDGIFMNP;

	private ScrollListChild FKNOPFJLFNN;

	private ScrollListChild KCHIIIIHDFJ;

	private GFButton GGMOOAPGDEF;

	private RectTransform HDNOCBKKKCH;

	private Button GBFIIGIEPHC;

	private ScrollListChild EPILCIKIEKL(JICEBKJMKHE.LAJLJKDMCJI HKPINHJHKFA)
	{
		return HKPINHJHKFA switch
		{
			JICEBKJMKHE.LAJLJKDMCJI.CafeBaristaPage => BKICPHPNJBG, 
			JICEBKJMKHE.LAJLJKDMCJI._Start_ => EDJCHIGMNHL, 
			JICEBKJMKHE.LAJLJKDMCJI.CafeHandbookPage => OELPDGIFMNP, 
			_ => null, 
		};
	}

	private ScrollListChild NFFFDPMEHFP(JICEBKJMKHE.LAJLJKDMCJI LMOJOLOLOCJ)
	{
		return LMOJOLOLOCJ switch
		{
			JICEBKJMKHE.LAJLJKDMCJI.CafeBaristaPage => OMFEBGPCKLD, 
			JICEBKJMKHE.LAJLJKDMCJI._Start_ => FKNOPFJLFNN, 
			JICEBKJMKHE.LAJLJKDMCJI.CafeHandbookPage => KCHIIIIHDFJ, 
			_ => null, 
		};
	}

	private void FKKHFNPNKLA(GameObject ILBHDFODPJI)
	{
		bool flag = Singleton<LMAIIFAKIDH>.Instance.KALALEIPNKB();
		bool flag2 = Singleton<LMAIIFAKIDH>.Instance.MILOPPKPPBJ();
		if (!flag & flag2)
		{
			Singleton<LMAIIFAKIDH>.Instance.EEDNKIEJDAJ();
			return;
		}
		int num = Singleton<LMAIIFAKIDH>.Instance.HMAOAJGOOEK();
		JPAOCPEFLMB lCHDHKPOFMB = new JPAOCPEFLMB(LKPKEOCIFAI.OJMKKDIAAOG.GetDataById(num).NNPCEJCEHNE, flag);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrGiveRewardDialog, lCHDHKPOFMB);
	}

	public void FMCEKOHPLDB()
	{
		if (LBAGFFMFJLC.JEEJEINCEHB == JICEBKJMKHE.LAJLJKDMCJI.None)
		{
			AGFAGCHLBPB(JICEBKJMKHE.LAJLJKDMCJI._Start_, KOIOGLNOFPH: true);
		}
		else
		{
			CALELGLPLBN.get_Item(LBAGFFMFJLC.JEEJEINCEHB).OOBMAFNFHCM();
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		if (!PKMOINEKCNC)
		{
			PKMOINEKCNC = true;
			DFCLAJHAKPH();
		}
	}

	private void DFCLAJHAKPH()
	{
		for (JICEBKJMKHE.LAJLJKDMCJI lAJLJKDMCJI = JICEBKJMKHE.LAJLJKDMCJI._Start_; lAJLJKDMCJI < JICEBKJMKHE.LAJLJKDMCJI._End_; lAJLJKDMCJI++)
		{
			ADMEPPGFGHI aDMEPPGFGHI = new ADMEPPGFGHI(NFFFDPMEHFP(lAJLJKDMCJI).JBJILGPFMHJ(), lAJLJKDMCJI);
			aDMEPPGFGHI.BGCCBOIPMOM(HBJMHOHCLGO);
			KMMFAPHPICP.Add(lAJLJKDMCJI, aDMEPPGFGHI);
			EPILCIKIEKL(lAJLJKDMCJI).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMFMGBIJFIM).onClick = JFPLKKFDFMI;
		MHCKECCEIAH.DCCGIKDBLPO(GGMOOAPGDEF).onClick = FKKHFNPNKLA;
		MHCKECCEIAH.DCCGIKDBLPO(GBFIIGIEPHC).onClick = JFPLKKFDFMI;
		MLMKNPCIAIB(IHNIGKKFKBL.OnKittyCafeUpgrade, BMEGMOIFNIP);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void JFPLKKFDFMI(GameObject ILBHDFODPJI)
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

	public HBGNCNGPGDO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		PKMOINEKCNC = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is GPCCMDPBJDP)
		{
			GPCCMDPBJDP lBAGFFMFJLC = BLBAOLKJKLI.CEGOMBCLFEM as GPCCMDPBJDP;
			LBAGFFMFJLC = lBAGFFMFJLC;
		}
		else
		{
			LBAGFFMFJLC = new GPCCMDPBJDP();
			LBAGFFMFJLC.LPGHBBNLIFA();
		}
	}

	private void AGFAGCHLBPB(JICEBKJMKHE.LAJLJKDMCJI HKPINHJHKFA, bool KOIOGLNOFPH = false)
	{
		if (HKPINHJHKFA == JICEBKJMKHE.LAJLJKDMCJI.None)
		{
			return;
		}
		bool flag = KOIOGLNOFPH;
		JICEBKJMKHE.LAJLJKDMCJI jEEJEINCEHB = LBAGFFMFJLC.JEEJEINCEHB;
		LBAGFFMFJLC.JEEJEINCEHB = HKPINHJHKFA;
		GGMOOAPGDEF.KJKHOEOBEPE(JLDANEKNAAH: true);
		UIRedPointWatcher.FNHOIPPPNIL(HDNOCBKKKCH, "KittyCatRedRoot/KittyAllCollectionHandbook");
		if (jEEJEINCEHB != HKPINHJHKFA)
		{
			flag = true;
		}
		if (flag)
		{
			if (!CALELGLPLBN.ContainsKey(HKPINHJHKFA))
			{
				NFGMGLEHCMD nFGMGLEHCMD = JICEBKJMKHE.FFLKCKGDBHG(HKPINHJHKFA, EPILCIKIEKL(HKPINHJHKFA));
				nFGMGLEHCMD.LPGHBBNLIFA(LBAGFFMFJLC, HKPINHJHKFA, EPILCIKIEKL(HKPINHJHKFA).transform);
				CALELGLPLBN.Add(HKPINHJHKFA, nFGMGLEHCMD);
			}
			if (jEEJEINCEHB != JICEBKJMKHE.LAJLJKDMCJI.None)
			{
				CALELGLPLBN.get_Item(jEEJEINCEHB).BNMIMODLHDJ();
			}
			CALELGLPLBN.get_Item(HKPINHJHKFA).FJCKNDEFDKB();
			for (JICEBKJMKHE.LAJLJKDMCJI lAJLJKDMCJI = JICEBKJMKHE.LAJLJKDMCJI._Start_; lAJLJKDMCJI < JICEBKJMKHE.LAJLJKDMCJI._End_; lAJLJKDMCJI++)
			{
				KMMFAPHPICP.get_Item(lAJLJKDMCJI).JINJIGPGHJA(HKPINHJHKFA != lAJLJKDMCJI);
			}
		}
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMFMGBIJFIM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnClose");
		OMFEBGPCKLD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BtnBarista");
		BKICPHPNJBG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpBarista");
		EDJCHIGMNHL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpFestival");
		OELPDGIFMNP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpHandbook");
		FKNOPFJLFNN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BtnFestival");
		KCHIIIIHDFJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BtnHandbook");
		GGMOOAPGDEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reward");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		GBFIIGIEPHC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnClose2");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		foreach (KeyValuePair<JICEBKJMKHE.LAJLJKDMCJI, NFGMGLEHCMD> item in CALELGLPLBN)
		{
			item.Value.ENGADFKMDHK();
		}
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.PlayerController.OCHEEHEMFOP(DOPNDNCHIAB: true);
		base.FALCDMCOLAO();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void HBJMHOHCLGO(JICEBKJMKHE.LAJLJKDMCJI KCPGKLPIJMJ)
	{
		AGFAGCHLBPB(KCPGKLPIJMJ);
	}

	private void BMEGMOIFNIP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		uint num = (uint)IHIJNGMLPPK.PGLIFEADPLM;
		OJKBODMEJON.DOLMCBMKJPO lCHDHKPOFMB = new OJKBODMEJON.DOLMCBMKJPO(HDNMEONPGJK: true, num - 1, num);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeProsperUpDialog, lCHDHKPOFMB);
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.PlayerController.OCHEEHEMFOP(DOPNDNCHIAB: false);
		FMCEKOHPLDB();
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GBFIIGIEPHC).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(GGMOOAPGDEF).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(GGMOOAPGDEF).onClick = null;
	}
}
