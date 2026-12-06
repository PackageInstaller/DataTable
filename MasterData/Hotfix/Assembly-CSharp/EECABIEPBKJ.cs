using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using XLua.LuaUiBind;

public class EECABIEPBKJ
{
	private HCMEGELGGDA CBIJMMCFJHF;

	private HCMEGELGGDA BMFMMLALHPF;

	private int BPHPCOLCCNG;

	private readonly HBJELOBGBJN AJFFIPEEMKH;

	private readonly IMACBEIAMOK OGAHJJLDFAI;

	public Transform OKKPNFOPAAI;

	public ScrollListChild AMAFOEGFAFC;

	public GMLMGLPLHEM HDOJKPDDOGE;

	public GMLMGLPLHEM NAEDNNLJKDG;

	public MJHHFFNOCOA MNPLDLGBNGB;

	private HIDInputBindPage[] JNLPMJMKGHC;

	public void ABDJHMBFMBN(bool IMBDBDFDNLH)
	{
		if (CBIJMMCFJHF != null)
		{
			HDOJKPDDOGE?.ABDJHMBFMBN(IMBDBDFDNLH);
		}
		if (BMFMMLALHPF != null)
		{
			NAEDNNLJKDG?.ABDJHMBFMBN(IMBDBDFDNLH);
		}
		if (MNPLDLGBNGB != null)
		{
			MNPLDLGBNGB.ABDJHMBFMBN(IMBDBDFDNLH);
		}
	}

	private void LKBLNBOGICP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (CBIJMMCFJHF != null)
		{
			HDOJKPDDOGE?.OLODFDAJOEN();
		}
		if (BMFMMLALHPF != null)
		{
			NAEDNNLJKDG?.OLODFDAJOEN();
		}
		if (MNPLDLGBNGB != null)
		{
			MNPLDLGBNGB.OLODFDAJOEN();
			MNPLDLGBNGB.LKBLNBOGICP(IHIJNGMLPPK);
		}
		if (CBIJMMCFJHF != null && (StageSide)IHIJNGMLPPK.PGLIFEADPLM == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB)
		{
			if (CBIJMMCFJHF != null)
			{
				HDOJKPDDOGE?.LKBLNBOGICP(IHIJNGMLPPK);
			}
			if (BMFMMLALHPF != null)
			{
				NAEDNNLJKDG?.LKBLNBOGICP(IHIJNGMLPPK);
			}
		}
	}

	public void BCFPBHNMAOC()
	{
		CBIJMMCFJHF = null;
		BMFMMLALHPF = null;
		BPHPCOLCCNG = 0;
		if (HDOJKPDDOGE != null)
		{
			HDOJKPDDOGE?.FPNPPHIPMGF(IMBDBDFDNLH: false);
		}
		if (NAEDNNLJKDG != null)
		{
			NAEDNNLJKDG?.FPNPPHIPMGF(IMBDBDFDNLH: false);
		}
		if (MNPLDLGBNGB != null)
		{
			MNPLDLGBNGB?.FPNPPHIPMGF(IMBDBDFDNLH: false);
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(609u, NBEFJDCLNJB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(25u, LKBLNBOGICP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(18u, JFGPLALGIPM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(59u, EKLCHAELLFL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41u, LACIKEFPEMN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101138u, MAOOBOEDIJF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(659u, NEPGGHMKFPB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101182u, ABEJENOBBLM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(86u, GPFDJCBEDMP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1u, DCAEEHKGINO);
	}

	private bool DEKDJKJPDAH(long IHCHOJFOAAJ, out GMLMGLPLHEM MFEHOBPMCDK)
	{
		MFEHOBPMCDK = null;
		if (IHCHOJFOAAJ == CBIJMMCFJHF.GPNEDNDNELJ)
		{
			MFEHOBPMCDK = HDOJKPDDOGE;
			return true;
		}
		if (BMFMMLALHPF != null && IHCHOJFOAAJ == BMFMMLALHPF.GPNEDNDNELJ)
		{
			MFEHOBPMCDK = NAEDNNLJKDG;
			return true;
		}
		return false;
	}

	private void JFGPLALGIPM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (CBIJMMCFJHF != null)
		{
			AKPAGPLMFJM();
		}
	}

	private void CPGKOJDKDGJ()
	{
		if (NAEDNNLJKDG == null)
		{
			NAEDNNLJKDG = new GMLMGLPLHEM(AMAFOEGFAFC.childItem, OKKPNFOPAAI, 2u);
			JNLPMJMKGHC = OKKPNFOPAAI.GetComponentsInChildren<HIDInputBindPage>(includeInactive: true);
		}
		NAEDNNLJKDG?.MLCBIPNBJLE(BMFMMLALHPF);
		IJCKIEAGGPB();
	}

	public void MLCBIPNBJLE(HCMEGELGGDA IOJPEFJHEJM)
	{
		if (CBIJMMCFJHF != null)
		{
			HCFOMJIBDNP(IOJPEFJHEJM);
		}
		else
		{
			LPGHBBNLIFA(IOJPEFJHEJM);
		}
	}

	public void CENBINGNOFK(long MGCHOMNCHKJ)
	{
	}

	private void KBBDMNMADCC()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(609u, NBEFJDCLNJB);
		Singleton<MessageSystemEx>.Instance.AddListener(1u, DCAEEHKGINO);
		Singleton<MessageSystemEx>.Instance.AddListener(25u, LKBLNBOGICP);
		Singleton<MessageSystemEx>.Instance.AddListener(18u, JFGPLALGIPM);
		Singleton<MessageSystemEx>.Instance.AddListener(59u, EKLCHAELLFL);
		Singleton<MessageSystemEx>.Instance.AddListener(41u, LACIKEFPEMN);
		Singleton<MessageSystemEx>.Instance.AddListener(101138u, MAOOBOEDIJF);
		Singleton<MessageSystemEx>.Instance.AddListener(659u, NEPGGHMKFPB);
		Singleton<MessageSystemEx>.Instance.AddListener(101182u, ABEJENOBBLM);
		Singleton<MessageSystemEx>.Instance.AddListener(86u, GPFDJCBEDMP);
	}

	private void IJCKIEAGGPB()
	{
		HDOJKPDDOGE?.Update();
		NAEDNNLJKDG?.Update();
	}

	public void BKDJKDFBCPO()
	{
		bool flag = true;
		List<HCMEGELGGDA> list = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
		BPHPCOLCCNG = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.JPAPDACHEFJ.NBFKLDNBNEB;
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is OFFJEHPJNCP)
		{
			if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is OFFJEHPJNCP && (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is NPJHBDMNFLC || Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is NIEPFPNHMBO))
			{
				List<GEDOJPFMCMG> list2 = global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.BPNNBLKPKGL();
				Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.BNAPEFONOMC(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, list2);
				foreach (GEDOJPFMCMG item in list2)
				{
					if (item is HCMEGELGGDA hCMEGELGGDA && hCMEGELGGDA.BOJNNPENBGF.HGNGACCPDEC && hCMEGELGGDA.JMOLKKOFLPL && !hCMEGELGGDA.LADOMFNPHAO)
					{
						list.Add(hCMEGELGGDA);
						flag = false;
					}
				}
				global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.ReleaseGlobal(list2);
			}
		}
		else if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is IIOGOAAHIJH && Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is IIOGOAAHIJH && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is PEDGCHGFPEJ)
		{
			List<GEDOJPFMCMG> list3 = global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.BPNNBLKPKGL();
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.BNAPEFONOMC(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, list3);
			foreach (GEDOJPFMCMG item2 in list3)
			{
				if (item2 is HCMEGELGGDA hCMEGELGGDA2 && hCMEGELGGDA2.BOJNNPENBGF.HGNGACCPDEC && hCMEGELGGDA2.JMOLKKOFLPL && !hCMEGELGGDA2.LADOMFNPHAO)
				{
					list.Add(hCMEGELGGDA2);
					flag = false;
				}
			}
			global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.ReleaseGlobal(list3);
		}
		if (flag && CBIJMMCFJHF != null && list.Count == 0 && BPHPCOLCCNG <= 0)
		{
			BCFPBHNMAOC();
		}
		if (BPHPCOLCCNG > 0)
		{
			if (MNPLDLGBNGB == null)
			{
				MNPLDLGBNGB = new MJHHFFNOCOA(AMAFOEGFAFC.childItem, OKKPNFOPAAI);
			}
			MNPLDLGBNGB?.BKDJKDFBCPO();
			MNPLDLGBNGB?.MLCBIPNBJLE(BPHPCOLCCNG);
		}
		else if (list.Count == 1)
		{
			CBIJMMCFJHF = list.get_Item(0);
			BMFMMLALHPF = null;
			HCJEOIFODKL();
			BEIINPNAOKO();
			HDOJKPDDOGE?.BKDJKDFBCPO();
		}
		else if (list.Count == 2)
		{
			CBIJMMCFJHF = list.get_Item(0);
			BMFMMLALHPF = list.get_Item(1);
			BEIINPNAOKO();
			CPGKOJDKDGJ();
			HDOJKPDDOGE?.BKDJKDFBCPO();
			NAEDNNLJKDG?.BKDJKDFBCPO();
		}
		else
		{
			BCFPBHNMAOC();
		}
		global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobal(list);
	}

	public EECABIEPBKJ(IMACBEIAMOK PKMPMCDDGIE, Transform KMJIHGABOMM)
	{
		OGAHJJLDFAI = PKMPMCDDGIE;
		AJFFIPEEMKH = PKMPMCDDGIE.HFFOFCMHGFD;
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		OKKPNFOPAAI = component.GMBACJEEACH<Transform>("mTransBossSkill");
		AMAFOEGFAFC = component.GMBACJEEACH<ScrollListChild>("mScrollListChildBossSkill");
	}

	private void MAOOBOEDIJF(DNJBEJGCEKM IHIJNGMLPPK)
	{
	}

	private void HCJEOIFODKL()
	{
		if (HDOJKPDDOGE == null)
		{
			HDOJKPDDOGE = new GMLMGLPLHEM(AMAFOEGFAFC.childItem, OKKPNFOPAAI);
			JNLPMJMKGHC = OKKPNFOPAAI.GetComponentsInChildren<HIDInputBindPage>(includeInactive: true);
		}
		HDOJKPDDOGE?.MLCBIPNBJLE(CBIJMMCFJHF);
		if (NAEDNNLJKDG != null)
		{
			NAEDNNLJKDG.FPNPPHIPMGF(IMBDBDFDNLH: false);
		}
	}

	private void BEIINPNAOKO()
	{
		HDOJKPDDOGE?.MLCBIPNBJLE(CBIJMMCFJHF);
		HDOJKPDDOGE?.Update();
	}

	private void NEPGGHMKFPB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		switch ((OJEFCEALLMA)DKMPBDOFJNA.NGKDJOAJPGD)
		{
		case OJEFCEALLMA.BossAIData:
			AKPAGPLMFJM();
			HDOJKPDDOGE?.ECKGHIPLOKK();
			break;
		case OJEFCEALLMA.BossAITimeline:
			AKPAGPLMFJM();
			HDOJKPDDOGE?.ECKGHIPLOKK();
			break;
		}
	}

	private void EKLCHAELLFL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		_ = (long)IHIJNGMLPPK.PGLIFEADPLM;
		HDOJKPDDOGE?.EKLCHAELLFL(IHIJNGMLPPK);
		NAEDNNLJKDG?.EKLCHAELLFL(IHIJNGMLPPK);
		MNPLDLGBNGB?.EKLCHAELLFL(IHIJNGMLPPK);
	}

	private void DCAEEHKGINO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (MNPLDLGBNGB != null)
		{
			MNPLDLGBNGB.FIOFHCLCOBG();
		}
	}

	public void LPGHBBNLIFA(HCMEGELGGDA IOJPEFJHEJM)
	{
		CBIJMMCFJHF = IOJPEFJHEJM;
		KBBDMNMADCC();
		HCJEOIFODKL();
		BEIINPNAOKO();
	}

	public void LOBPLAJMABN(bool LHAKAMMMCHM)
	{
		if (JNLPMJMKGHC == null)
		{
			return;
		}
		HIDInputBindPage[] jNLPMJMKGHC = JNLPMJMKGHC;
		foreach (HIDInputBindPage hIDInputBindPage in jNLPMJMKGHC)
		{
			if (hIDInputBindPage != null)
			{
				if (LHAKAMMMCHM)
				{
					hIDInputBindPage.EKGIFIOJFDL();
				}
				else
				{
					hIDInputBindPage.IJHDOHIDJAF();
				}
			}
		}
	}

	public void OHFINPJHGHO()
	{
		if (CBIJMMCFJHF != null)
		{
			HDOJKPDDOGE?.OHFINPJHGHO();
		}
		if (BMFMMLALHPF != null)
		{
			NAEDNNLJKDG?.OHFINPJHGHO();
		}
		if (MNPLDLGBNGB != null)
		{
			MNPLDLGBNGB?.OHFINPJHGHO();
		}
	}

	public void LPGHBBNLIFA(int FAPMJIJIIIA)
	{
		BPHPCOLCCNG = FAPMJIJIIIA;
		KBBDMNMADCC();
		if (MNPLDLGBNGB == null)
		{
			MNPLDLGBNGB = new MJHHFFNOCOA(AMAFOEGFAFC.childItem, OKKPNFOPAAI);
			JNLPMJMKGHC = OKKPNFOPAAI.GetComponentsInChildren<HIDInputBindPage>(includeInactive: true);
		}
		MNPLDLGBNGB?.MLCBIPNBJLE(FAPMJIJIIIA);
	}

	public void CBNHIAGIGNK()
	{
		if (CBIJMMCFJHF != null)
		{
			HDOJKPDDOGE?.CBNHIAGIGNK();
		}
		if (BMFMMLALHPF != null)
		{
			NAEDNNLJKDG?.CBNHIAGIGNK();
		}
	}

	public void MHEEICBDOEE()
	{
		HDOJKPDDOGE?.MHEEICBDOEE();
		HDOJKPDDOGE = null;
		NAEDNNLJKDG?.MHEEICBDOEE();
		NAEDNNLJKDG = null;
		MNPLDLGBNGB?.MHEEICBDOEE();
		MNPLDLGBNGB = null;
		CBIJMMCFJHF = null;
		BMFMMLALHPF = null;
		BPHPCOLCCNG = 0;
	}

	private void NBEFJDCLNJB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!(IHIJNGMLPPK.PGLIFEADPLM is HCMEGELGGDA hCMEGELGGDA))
		{
			return;
		}
		if (BMFMMLALHPF != null)
		{
			if (hCMEGELGGDA.GPNEDNDNELJ == BMFMMLALHPF.GPNEDNDNELJ)
			{
				HCJEOIFODKL();
				BMFMMLALHPF = null;
			}
			else if (hCMEGELGGDA.GPNEDNDNELJ == CBIJMMCFJHF.GPNEDNDNELJ)
			{
				CBIJMMCFJHF = BMFMMLALHPF;
				HCJEOIFODKL();
				BMFMMLALHPF = null;
			}
		}
		else if (CBIJMMCFJHF == hCMEGELGGDA)
		{
			BCFPBHNMAOC();
		}
		if (MNPLDLGBNGB != null)
		{
			MNPLDLGBNGB.FIOFHCLCOBG();
		}
	}

	private void ABEJENOBBLM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB != Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM)
		{
			return;
		}
		_ = OGAHJJLDFAI.FFFGAJGEOLP;
		List<HCMEGELGGDA> list = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
		if (DKMPBDOFJNA.PGLIFEADPLM is HCMEGELGGDA hCMEGELGGDA)
		{
			list.Add(CBIJMMCFJHF);
			if (BMFMMLALHPF != null)
			{
				list.Add(BMFMMLALHPF);
			}
			IMACBEIAMOK iMACBEIAMOK = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<IMACBEIAMOK>(LODPNJFOIBN.UICombatMainPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			if (iMACBEIAMOK != null)
			{
				iMACBEIAMOK.JIMBEGHOAAG = false;
			}
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(51, new object[2] { list, hCMEGELGGDA }, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
		if (DKMPBDOFJNA.PGLIFEADPLM is uint num)
		{
			IMACBEIAMOK iMACBEIAMOK2 = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<IMACBEIAMOK>(LODPNJFOIBN.UICombatMainPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			if (iMACBEIAMOK2 != null)
			{
				iMACBEIAMOK2.JIMBEGHOAAG = false;
			}
			List<uint> list2 = (List<uint>)DKMPBDOFJNA.NGKDJOAJPGD;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(209, new object[2] { num, list2 }, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
		OGAHJJLDFAI.GDDIBPKILCI(DIFGLDKONEM: false, GJNONNLBMBE: true);
	}

	private void GPFDJCBEDMP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		HOOKCBGHHLC pAICNDDONKG = IHIJNGMLPPK.NGKDJOAJPGD as HOOKCBGHHLC;
		HDOJKPDDOGE?.LACIKEFPEMN(pAICNDDONKG);
		NAEDNNLJKDG?.LACIKEFPEMN(pAICNDDONKG);
		MNPLDLGBNGB?.LACIKEFPEMN(pAICNDDONKG);
	}

	private void AKPAGPLMFJM()
	{
		if (CBIJMMCFJHF != null)
		{
			HDOJKPDDOGE?.AKPAGPLMFJM();
		}
		if (BMFMMLALHPF != null)
		{
			NAEDNNLJKDG?.AKPAGPLMFJM();
		}
	}

	public void FPNPPHIPMGF(bool JLDANEKNAAH)
	{
		if (!JLDANEKNAAH || BPHPCOLCCNG > 0 || (CBIJMMCFJHF != null && !CBIJMMCFJHF.LADOMFNPHAO))
		{
			OKKPNFOPAAI.gameObject.SetActive((CBIJMMCFJHF != null || BPHPCOLCCNG > 0) & JLDANEKNAAH);
		}
	}

	private void LACIKEFPEMN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		NKHLABCOKNA nKHLABCOKNA = (IHIJNGMLPPK.NGKDJOAJPGD as CBECIGCMOBD)?.JJPDIFGCGDP.LLECENAFMBE;
		HDOJKPDDOGE?.LACIKEFPEMN(nKHLABCOKNA?.HNOBDDMAMNP);
		NAEDNNLJKDG?.LACIKEFPEMN(nKHLABCOKNA?.HNOBDDMAMNP);
		MNPLDLGBNGB?.LACIKEFPEMN(nKHLABCOKNA?.HNOBDDMAMNP);
	}

	public void HCFOMJIBDNP(HCMEGELGGDA IOJPEFJHEJM)
	{
		BMFMMLALHPF = IOJPEFJHEJM;
		CPGKOJDKDGJ();
	}
}
