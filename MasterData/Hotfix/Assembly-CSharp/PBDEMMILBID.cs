using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PBDEMMILBID : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum NHFEKCKCAFJ
	{
		Open_None,
		Open_Normal,
		Open_Season
	}

	private bool DGAECKMEPMB;

	private List<OEBCPOINKJD> FINNOHCMKKH;

	private List<IKAFDAABAOH> CAJBBGDEPJP;

	private List<MOHIIAGNJIK> BBDNFNBJHHD;

	private OEBCPOINKJD OIDOCNKKEIF;

	private List<EKINMHMCPAC> NOBPFMLCLBF = new List<EKINMHMCPAC>();

	private List<HOALBBIDICP> OJCNBEHAGBC = new List<HOALBBIDICP>();

	private bool FFLOBPPFHPI;

	private bool DBBAIHGBCKM;

	private bool IFGDLJNMINK = true;

	private int IJLOPNCMDGL;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Button KOAFIKLDLFD;

	private Button OIGMNCDGCGA;

	private RectTransform MBMCIEDOFJP;

	private VirtualListEx KLHILANBEMD;

	private RectTransform HFGHFMJGDEH;

	private Animator KNLOEPNJDIK;

	private RectTransform FEIIJEOKLLL;

	private RectTransform NPNEFPGGDDK;

	private RectTransform MAPDGMOMDNL;

	private RectTransform BBGDNKDBHNH;

	private Component IJNCFPIEPKC;

	private VirtualListEx EGDFPCIDLNM;

	private GridLayoutGroup MGPNGPJMNEM;

	private Text MDPHBEDHNFI;

	private RectTransform LKCFALGKMPB;

	private GFButton LKDKMKOPMKA;

	private Text AEAEMNGPIFA;

	private RectTransform PGEDIBINFDB;

	private GFButton OMPJOGDCPEE;

	private GFButton CAPPOJEGOHJ;

	private RectTransform IGIMDGPDEIJ;

	private RectTransform LJNFEDKAGCM;

	private RectTransform KGPEPCOGEAD;

	private RectTransform GKKJAHHNOID;

	private RectTransform IIFEABDNMHO;

	private GFButton MMHBMAPMJII;

	private UICountdown FKBJAPFABAK;

	private Animator FAGLOHLMNHE;

	private Animator LCEFPAHLGAJ;

	private RectTransform FKAJBHILGFF;

	private RectTransform CLINMDDNFEA;

	private RectTransform DPHDEJIFDFB;

	private RectTransform PBGKNNGJEIP;

	private RectTransform GNOOOKHNMEK;

	private void NDGFBONDJJP()
	{
		GridLayoutGroup mGPNGPJMNEM = MGPNGPJMNEM;
		double num = Math.Ceiling((HNPDKPBBNJF.LMCJEDNDHFI(LKCFALGKMPB.gameObject).x - (float)FNCOAHGDLBB.GCPHMHPPGMF) / 2f);
		mGPNGPJMNEM.padding = new RectOffset((int)num, (int)num, 0, 0);
		mGPNGPJMNEM.spacing = new Vector2(FNCOAHGDLBB.APAHDPJOMKI, 0f);
		FNCOAHGDLBB.HIPKPADELOF = num;
	}

	private void HDBOPKPGPOJ(bool AEJGEANLHHN)
	{
		IIFEABDNMHO.KJKHOEOBEPE(AEJGEANLHHN);
		IGIMDGPDEIJ.KJKHOEOBEPE(!AEJGEANLHHN);
		HNPDKPBBNJF.EJIOKCJNFOL(GNOOOKHNMEK, AEJGEANLHHN);
	}

	private void BIGOIFJPEIN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(560037), (object o) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		});
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		FFLOBPPFHPI = true;
	}

	private void NBJIMADHGDJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISimCombatMythicRewardDialog);
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		DGAECKMEPMB = true;
	}

	private void LLHKPMOKFFI()
	{
		GridLayoutGroup mGPNGPJMNEM = MGPNGPJMNEM;
		RectTransform layoutRoot = MHCKECCEIAH.LBDMPBPAJNK(MGPNGPJMNEM.transform);
		RectOffset padding = mGPNGPJMNEM.padding;
		padding.right += FNCOAHGDLBB.LCEOGELPJIK / 2;
		mGPNGPJMNEM.padding = padding;
		LayoutRebuilder.ForceRebuildLayoutImmediate(layoutRoot);
		float num = 0f - HFGHFMJGDEH.rect.x - (float)(OIDOCNKKEIF.FBLOLLOFEGM * FNCOAHGDLBB.GCPHMHPPGMF);
		num -= (float)(FNCOAHGDLBB.LCEOGELPJIK / 2);
		UITweenManager.EFOMLBHKPCH(HFGHFMJGDEH, num, FNCOAHGDLBB.MKDNHCMJOIN);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (!HNPDKPBBNJF.HKAJBNMPFNJ(AEAEMNGPIFA))
		{
			AEAEMNGPIFA.text = Singleton<HNKJJLDNLFI>.Instance.GAFMDCEAGHO();
		}
	}

	[CompilerGenerated]
	private void LMJMBAPGELF(GameObject BPNAMLNEDMJ)
	{
		ONMDNJLIPDN();
		FNCOAHGDLBB.GHPPJLDBJGD = 0u;
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UISimCombatMythicMainPanel);
	}

	[CompilerGenerated]
	private void MGBNNONKDCI(object BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void PONOFENBEPB(GameObject BPNAMLNEDMJ)
	{
		if (OIDOCNKKEIF.FBLOLLOFEGM != 0)
		{
			EMFOPKNDLKC(FINNOHCMKKH.get_Item((int)(OIDOCNKKEIF.FBLOLLOFEGM - 1)));
		}
	}

	private void MGBCIINKMIL()
	{
		IGIMDGPDEIJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		for (int i = 0; i < OJCNBEHAGBC.Count; i++)
		{
			if (NOBPFMLCLBF.Count > i)
			{
				NOBPFMLCLBF.get_Item(i).PKBKGFGNFBL(OJCNBEHAGBC.get_Item(i), null);
				continue;
			}
			switch (i)
			{
			case 0:
			{
				EKINMHMCPAC eKINMHMCPAC3 = new EKINMHMCPAC(LJNFEDKAGCM);
				eKINMHMCPAC3.PKBKGFGNFBL(OJCNBEHAGBC.get_Item(i), null);
				NOBPFMLCLBF.Add(eKINMHMCPAC3);
				break;
			}
			case 1:
			{
				EKINMHMCPAC eKINMHMCPAC2 = new EKINMHMCPAC(KGPEPCOGEAD);
				eKINMHMCPAC2.PKBKGFGNFBL(OJCNBEHAGBC.get_Item(i), null);
				NOBPFMLCLBF.Add(eKINMHMCPAC2);
				break;
			}
			case 2:
			{
				EKINMHMCPAC eKINMHMCPAC = new EKINMHMCPAC(GKKJAHHNOID);
				eKINMHMCPAC.PKBKGFGNFBL(OJCNBEHAGBC.get_Item(i), null);
				NOBPFMLCLBF.Add(eKINMHMCPAC);
				break;
			}
			}
		}
		FKAJBHILGFF.KJKHOEOBEPE(Singleton<LMKIDGKIIJK>.Instance.MAAMFKBJMNO.Count > 0);
	}

	private void IMAGGDJMNNL(GameObject PJIBLJBPEAO)
	{
		IIFEABDNMHO.KJKHOEOBEPE(JLDANEKNAAH: true);
		IGIMDGPDEIJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		EPJFMAPMPKD(BPLAIKECKJD: true);
		IFGDLJNMINK = true;
		HNPDKPBBNJF.EJIOKCJNFOL(GNOOOKHNMEK, JLDANEKNAAH: true);
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPNAMLNEDMJ) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
		ALIAKHALMGG();
		Singleton<HNKJJLDNLFI>.Instance.NACJGGANEDF();
		uint lMPKNNDBFFF = Singleton<HNKJJLDNLFI>.Instance.HEOMKHKAJHD();
		if (Singleton<HNKJJLDNLFI>.Instance.OBAGNDJFAEB(lMPKNNDBFFF))
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISimCombatMythicRewardDialog);
		}
	}

	private void ONMDNJLIPDN()
	{
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		OIDOCNKKEIF = null;
		KNLOEPNJDIK.SetTrigger("FadeOut");
		KLHILANBEMD.FNNNLCDHABH(DIHJNMIPNJM);
		DGAECKMEPMB = false;
	}

	private void KFKKOJBDCNC(GameObject PJIBLJBPEAO)
	{
		uint num = 1501u;
		if (KMFCALOKEKL != null)
		{
			num = KMFCALOKEKL.DPILHEMFMBE;
		}
		if (!IFGDLJNMINK)
		{
			num = 1502u;
		}
		if (Singleton<EAEEOLAIHFF>.Instance.DMKJADKIIBF(OLPOAGEFGMA.All).IndexOf(num) != -1)
		{
			OIEOAAKHNDM oIEOAAKHNDM = new OIEOAAKHNDM();
			oIEOAAKHNDM.NIGNAOPNOIE = num;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuidePPTDialog, oIEOAAKHNDM);
		}
		else
		{
			DLHAOHNLNBL dLHAOHNLNBL = new DLHAOHNLNBL();
			dLHAOHNLNBL.NIGNAOPNOIE = (int)num;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComGuideDialogV2PPT, dLHAOHNLNBL);
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		List<JKPHDKCBFJB> gIBENIAFBNJ = Singleton<HNKJJLDNLFI>.Instance.OICPBKIPBCP();
		PGEDIBINFDB.gameObject.JMHGAPHAOEO(Singleton<HNKJJLDNLFI>.Instance.BKMMKGFLCGJ(gIBENIAFBNJ).Count > 0);
		CLINMDDNFEA.KJKHOEOBEPE(Singleton<HNKJJLDNLFI>.Instance.BEJMJAJHKFM());
		DPHDEJIFDFB.KJKHOEOBEPE(Singleton<LMKIDGKIIJK>.Instance.NJDMPAIDLJC());
		if (DGAECKMEPMB)
		{
			DGAECKMEPMB = false;
			return;
		}
		if (!FFLOBPPFHPI)
		{
			HNCJCJHNOML();
		}
		FFLOBPPFHPI = false;
		uint lMPKNNDBFFF = Singleton<HNKJJLDNLFI>.Instance.HEOMKHKAJHD();
		bool flag = (DBBAIHGBCKM = Singleton<HNKJJLDNLFI>.Instance.OBAGNDJFAEB(lMPKNNDBFFF));
		OMDECPMKPJJ();
		bool flag2 = OOBKLJGPPLD();
		HDBOPKPGPOJ(flag2);
		EPJFMAPMPKD(flag2);
		if (flag2)
		{
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPNAMLNEDMJ) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			});
			ALIAKHALMGG();
			Singleton<HNKJJLDNLFI>.Instance.NACJGGANEDF();
			if (flag)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISimCombatMythicRewardDialog);
			}
		}
		else
		{
			Singleton<LMKIDGKIIJK>.Instance.HBMKKOPEIJP();
			if (Singleton<LMKIDGKIIJK>.Instance.EKFAAIENOBO())
			{
				MGBCIINKMIL();
			}
			if (Singleton<LMKIDGKIIJK>.Instance.NJDMPAIDLJC())
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISimCombatMythicNewSeasonDialog);
				Singleton<LMKIDGKIIJK>.Instance.IFHIHDJKAKN(Singleton<LMKIDGKIIJK>.Instance.OPCKGEOCIDD());
			}
		}
		DPHDEJIFDFB.KJKHOEOBEPE(Singleton<LMKIDGKIIJK>.Instance.NJDMPAIDLJC());
	}

	[CompilerGenerated]
	private void EDGFLPJBOJP()
	{
		KOAFIKLDLFD.gameObject.JMHGAPHAOEO(OIDOCNKKEIF.FBLOLLOFEGM != 0);
		OIGMNCDGCGA.gameObject.JMHGAPHAOEO(OIDOCNKKEIF.FBLOLLOFEGM != FINNOHCMKKH.get_Item(FINNOHCMKKH.Count - 1).FBLOLLOFEGM);
	}

	private void IHKPIHEGHGF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OJCNBEHAGBC.Clear();
		uint num = Singleton<LMKIDGKIIJK>.Instance.HBMKKOPEIJP();
		LNIJADLJNDL dataById = LKPKEOCIFAI.GJABBFHCAJN.GetDataById(num, ignoreEmpty: true);
		if (dataById != null)
		{
			RepeatedField<uint> repeatedField = dataById.NMCLPAKMMLC;
			if (repeatedField != null)
			{
				for (int i = 0; i < repeatedField.Count; i++)
				{
					HOALBBIDICP dataById2 = LKPKEOCIFAI.PFANBALMIKP.GetDataById(repeatedField[i]);
					OJCNBEHAGBC.Add(dataById2);
				}
			}
			uint num2 = Singleton<LMKIDGKIIJK>.Instance.OPCKGEOCIDD();
			if (num2 != 0)
			{
				long jLKKOINJCJM = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(num2)?.DPNEGCDHJHI ?? 0;
				FKBJAPFABAK.GMBABDPHHIL(jLKKOINJCJM);
			}
			if (num != 0)
			{
				MGBCIINKMIL();
			}
		}
		OMDECPMKPJJ();
		bool flag = OOBKLJGPPLD();
		if (!flag && Singleton<LMKIDGKIIJK>.Instance.NJDMPAIDLJC())
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISimCombatMythicNewSeasonDialog);
			Singleton<LMKIDGKIIJK>.Instance.IFHIHDJKAKN(Singleton<LMKIDGKIIJK>.Instance.OPCKGEOCIDD());
		}
		HDBOPKPGPOJ(flag);
		EPJFMAPMPKD(flag);
		CLINMDDNFEA.KJKHOEOBEPE(Singleton<HNKJJLDNLFI>.Instance.BEJMJAJHKFM());
		DPHDEJIFDFB.KJKHOEOBEPE(Singleton<LMKIDGKIIJK>.Instance.NJDMPAIDLJC());
	}

	[CompilerGenerated]
	private void INOHNJOIGMM(GameObject BPNAMLNEDMJ)
	{
		ONMDNJLIPDN();
		FNCOAHGDLBB.GHPPJLDBJGD = 0u;
		Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NMGGHMIEONN();
	}

	private void ALIAKHALMGG()
	{
		for (int num = HFGHFMJGDEH.childCount - 1; num >= 0; num--)
		{
			HFGHFMJGDEH.GetChild(num).gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		for (int num2 = MAPDGMOMDNL.childCount - 1; num2 >= 0; num2--)
		{
			MAPDGMOMDNL.GetChild(num2).gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		KLHILANBEMD.FNNNLCDHABH(DIHJNMIPNJM);
		KLHILANBEMD.OMPOFONKAJJ(DIHJNMIPNJM);
		for (int i = 0; i < BBDNFNBJHHD.Count; i++)
		{
			OEBCPOINKJD oEBCPOINKJD;
			if (FINNOHCMKKH.Count <= i)
			{
				oEBCPOINKJD = new OEBCPOINKJD(HFGHFMJGDEH);
				FINNOHCMKKH.Add(oEBCPOINKJD);
			}
			else
			{
				oEBCPOINKJD = FINNOHCMKKH.get_Item(i);
			}
			oEBCPOINKJD.PKBKGFGNFBL(i, BBDNFNBJHHD.get_Item(i));
			oEBCPOINKJD.BIAOPJMJOEO(EMFOPKNDLKC);
			IKAFDAABAOH iKAFDAABAOH;
			if (CAJBBGDEPJP.Count <= i)
			{
				iKAFDAABAOH = new IKAFDAABAOH(MAPDGMOMDNL);
				CAJBBGDEPJP.Add(iKAFDAABAOH);
			}
			else
			{
				iKAFDAABAOH = CAJBBGDEPJP.get_Item(i);
			}
			iKAFDAABAOH.PKBKGFGNFBL(i + 1);
		}
		EBCHIAHOEKM();
	}

	private void HPGKHNIGJOC()
	{
		MFPBCEEADJK dataById = LKPKEOCIFAI.JJLJKOKFEAD.GetDataById(25L);
		MDPHBEDHNFI.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
	}

	private void PHLDJPJEFPJ()
	{
		ALIAKHALMGG();
	}

	protected override bool HCDKEKMLENA()
	{
		return DBBAIHGBCKM;
	}

	public void MFLGHEMEIBL(bool NGADOECMJMP)
	{
		OMPJOGDCPEE.interactable = NGADOECMJMP;
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1855u, MGBLPPIMEMD);
		MHCKECCEIAH.DCCGIKDBLPO(OMPJOGDCPEE).onClick = AFDFNDBPGMF;
		MHCKECCEIAH.DCCGIKDBLPO(CAPPOJEGOHJ).onClick = IMAGGDJMNNL;
		MHCKECCEIAH.DCCGIKDBLPO(MMHBMAPMJII).onClick = ILFOHFEBIBI;
		MHCKECCEIAH.DCCGIKDBLPO(HKOJPDINBFE).onClick = KFKKOJBDCNC;
		Singleton<MessageSystemEx>.Instance.AddListener(1858u, CIPLIGIJPFJ);
		Singleton<MessageSystemEx>.Instance.AddListener(1857u, BIGOIFJPEIN);
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1855u, MGBLPPIMEMD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1858u, CIPLIGIJPFJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1857u, BIGOIFJPEIN);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		KOAFIKLDLFD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLeft");
		OIGMNCDGCGA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnRight");
		MBMCIEDOFJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Normal");
		KLHILANBEMD = EBPOFLJGDIC.GMBACJEEACH<VirtualListEx>("mVirtualListEx_ChapterList");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		FEIIJEOKLLL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgNormalBg");
		NPNEFPGGDDK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgChallengeBg");
		MAPDGMOMDNL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NumContent");
		BBGDNKDBHNH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_IconNow");
		IJNCFPIEPKC = EBPOFLJGDIC.GMBACJEEACH<Component>("mAnimator_ChangeMode");
		EGDFPCIDLNM = EBPOFLJGDIC.GMBACJEEACH<VirtualListEx>("mVirtualListEx_ChapterNumTextList");
		MGPNGPJMNEM = EBPOFLJGDIC.GMBACJEEACH<GridLayoutGroup>("mGridLayoutGroup_Content");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		LKCFALGKMPB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_VirtualListEx");
		LKDKMKOPMKA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ShowAward");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		PGEDIBINFDB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mRedPoint");
		OMPJOGDCPEE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Season");
		CAPPOJEGOHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Normal");
		IGIMDGPDEIJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Season");
		LJNFEDKAGCM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Seaon_Chapter1");
		KGPEPCOGEAD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Seaon_Chapte2");
		GKKJAHHNOID = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Seaon_Chapte3");
		IIFEABDNMHO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNormal");
		MMHBMAPMJII = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_HardHistroy");
		FKBJAPFABAK = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_TimeHard");
		FAGLOHLMNHE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_BtnNormal");
		LCEFPAHLGAJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_BtnSeason");
		FKAJBHILGFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_HardHistory");
		CLINMDDNFEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mRedPoint_BtnNormal");
		DPHDEJIFDFB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mRedPoint_BtnSeason");
		PBGKNNGJEIP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnAll");
		GNOOOKHNMEK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PS");
	}

	public PBDEMMILBID(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		IJLOPNCMDGL = Convert.ToInt32(BLBAOLKJKLI.CEGOMBCLFEM);
	}

	[CompilerGenerated]
	private void BJEIFKBGONO(object BPNAMLNEDMJ)
	{
		uint num = Singleton<HNKJJLDNLFI>.Instance.MGMFHBALOHL();
		MOHIIAGNJIK dataById = LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(num);
		OEBCPOINKJD oEBCPOINKJD = null;
		if (dataById.MOCPBJJIDNB == 1)
		{
			oEBCPOINKJD = FINNOHCMKKH.get_Item(FINNOHCMKKH.Count - 1);
		}
		else
		{
			oEBCPOINKJD = ((num < FINNOHCMKKH.Count) ? FINNOHCMKKH.get_Item((int)(num - 1)) : FINNOHCMKKH.get_Item(FINNOHCMKKH.Count - 1));
		}
		EMFOPKNDLKC(oEBCPOINKJD);
	}

	private void EBCHIAHOEKM()
	{
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(2, (object BPNAMLNEDMJ) =>
		{
			uint num = Singleton<HNKJJLDNLFI>.Instance.MGMFHBALOHL();
			MOHIIAGNJIK dataById = LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(num);
			OEBCPOINKJD oEBCPOINKJD = null;
			oEBCPOINKJD = ((dataById.MOCPBJJIDNB == 1) ? FINNOHCMKKH.get_Item(FINNOHCMKKH.Count - 1) : ((num < FINNOHCMKKH.Count) ? FINNOHCMKKH.get_Item((int)(num - 1)) : FINNOHCMKKH.get_Item(FINNOHCMKKH.Count - 1)));
			EMFOPKNDLKC(oEBCPOINKJD);
		});
	}

	private void EMFOPKNDLKC(OEBCPOINKJD OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null)
		{
			if (OIDOCNKKEIF != null)
			{
				OIDOCNKKEIF.OCJHPGDFPFE(HAGLNLAFGNA: false);
			}
			OIAPNLFMIFI.OCJHPGDFPFE(HAGLNLAFGNA: true);
			OIDOCNKKEIF = OIAPNLFMIFI;
			FNCOAHGDLBB.GHPPJLDBJGD = OIAPNLFMIFI.FBLOLLOFEGM;
			GBLMPMMILEK((int)OIAPNLFMIFI.FBLOLLOFEGM, () =>
			{
				KOAFIKLDLFD.gameObject.JMHGAPHAOEO(OIDOCNKKEIF.FBLOLLOFEGM != 0);
				OIGMNCDGCGA.gameObject.JMHGAPHAOEO(OIDOCNKKEIF.FBLOLLOFEGM != FINNOHCMKKH.get_Item(FINNOHCMKKH.Count - 1).FBLOLLOFEGM);
			});
		}
	}

	private void GBLMPMMILEK(int JFDBEBMJNEE, TweenCallback JJKNCOLEFOO)
	{
		KLHILANBEMD.StopMovement();
		int num = FINNOHCMKKH.Count - JFDBEBMJNEE;
		float num2 = HNPDKPBBNJF.LMCJEDNDHFI(LKCFALGKMPB.gameObject).x / 2f;
		double num3 = ((double)(num - 1) + 0.5) * (double)FNCOAHGDLBB.GCPHMHPPGMF - (double)num2 + (double)((num - 1) * FNCOAHGDLBB.APAHDPJOMKI) + FNCOAHGDLBB.HIPKPADELOF;
		float x = HNPDKPBBNJF.MCFLPDCOAHE(HFGHFMJGDEH.gameObject).x;
		if (num3 < 0.0)
		{
			num3 = 0.0;
		}
		else if (num3 > (double)x)
		{
			num3 = x;
		}
		UITweenManager.EFOMLBHKPCH(HFGHFMJGDEH, (float)num3, FNCOAHGDLBB.MKDNHCMJOIN, JJKNCOLEFOO);
		float bHPNAHLMIHE = 0f - MAPDGMOMDNL.rect.x - (float)((JFDBEBMJNEE - 1) * FNCOAHGDLBB.FKPIHEJNJLE);
		UITweenManager.EFOMLBHKPCH(MAPDGMOMDNL, bHPNAHLMIHE, FNCOAHGDLBB.MKDNHCMJOIN, JJKNCOLEFOO);
	}

	[CompilerGenerated]
	private void PJGAGFHGELN()
	{
		OIDOCNKKEIF.FABOJDPIMLK();
	}

	private void OMDECPMKPJJ()
	{
		FAGLOHLMNHE.SetBool("UnLocked", value: true);
		LCEFPAHLGAJ.SetBool("UnLocked", Singleton<LMKIDGKIIJK>.Instance.EKFAAIENOBO());
	}

	private void CIPLIGIJPFJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FKAJBHILGFF.KJKHOEOBEPE(Singleton<LMKIDGKIIJK>.Instance.MAAMFKBJMNO.Count > 0);
	}

	private void HNCJCJHNOML()
	{
		if (Singleton<HNKJJLDNLFI>.Instance.DCIMJCHPEIG() == 3)
		{
			string text = Singleton<HNKJJLDNLFI>.Instance.PNBBLGNOHGC();
			if (text.Length > 0)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISimCombatMythicUnLockDialog, text);
				Singleton<HNKJJLDNLFI>.Instance.OIFKIDKIFMF();
			}
		}
	}

	public void EPJFMAPMPKD(bool BPLAIKECKJD)
	{
		MFLGHEMEIBL(BPLAIKECKJD);
		BFPGEBDEKJA(!BPLAIKECKJD);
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

	private void AFDFNDBPGMF(GameObject PJIBLJBPEAO)
	{
		if (Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(43001))
		{
			return;
		}
		if (!Singleton<LMKIDGKIIJK>.Instance.EKFAAIENOBO())
		{
			PDOCNHDPILG.LMNJKPJOPIG(560009);
			return;
		}
		IIFEABDNMHO.KJKHOEOBEPE(JLDANEKNAAH: false);
		IGIMDGPDEIJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		EPJFMAPMPKD(BPLAIKECKJD: false);
		IFGDLJNMINK = false;
		HNPDKPBBNJF.EJIOKCJNFOL(GNOOOKHNMEK, JLDANEKNAAH: false);
		MGBCIINKMIL();
		if (Singleton<LMKIDGKIIJK>.Instance.NJDMPAIDLJC())
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISimCombatMythicNewSeasonDialog);
			Singleton<LMKIDGKIIJK>.Instance.IFHIHDJKAKN(Singleton<LMKIDGKIIJK>.Instance.OPCKGEOCIDD());
		}
		DPHDEJIFDFB.KJKHOEOBEPE(Singleton<LMKIDGKIIJK>.Instance.NJDMPAIDLJC());
	}

	public void BFPGEBDEKJA(bool NGADOECMJMP)
	{
		CAPPOJEGOHJ.interactable = NGADOECMJMP;
	}

	private void DIHJNMIPNJM(object IKDKPBFGCLO)
	{
		float num = HNPDKPBBNJF.LMCJEDNDHFI(LKCFALGKMPB.gameObject).x / 2f;
		double num2 = (double)(HFGHFMJGDEH.anchoredPosition.x + num) - FNCOAHGDLBB.HIPKPADELOF;
		int count = FINNOHCMKKH.Count;
		int num3 = 1;
		int num4 = 9999999;
		for (int i = 1; i <= count; i++)
		{
			double num5 = (double)FNCOAHGDLBB.GCPHMHPPGMF * ((double)(i - 1) + 0.5) + (double)((i - 1) * FNCOAHGDLBB.APAHDPJOMKI);
			double num6 = Math.Abs(num2 - num5);
			if ((double)num4 > num6)
			{
				num3 = i;
				num4 = (int)num6;
			}
		}
		num3 = FINNOHCMKKH.Count - num3 + 1;
		EMFOPKNDLKC(FINNOHCMKKH.get_Item(num3 - 1));
	}

	private void ILFOHFEBIBI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISimCombatMythicRecordDialog);
	}

	private void MGBLPPIMEMD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (Singleton<HNKJJLDNLFI>.Instance.AHMKPEHKCBN > 0)
		{
			MOHIIAGNJIK dataById = LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(Singleton<HNKJJLDNLFI>.Instance.AHMKPEHKCBN);
			bool flag = true;
			for (int i = 0; i < BBDNFNBJHHD.Count; i++)
			{
				if (BBDNFNBJHHD.get_Item(i).MOCPBJJIDNB == 1)
				{
					BBDNFNBJHHD.set_Item(i, dataById);
					flag = false;
				}
			}
			if (flag)
			{
				BBDNFNBJHHD.Add(dataById);
			}
		}
		else
		{
			bool flag2 = false;
			int index = -1;
			for (int num = BBDNFNBJHHD.Count - 1; num >= 0; num--)
			{
				if (BBDNFNBJHHD.get_Item(num).MOCPBJJIDNB == 1)
				{
					BBDNFNBJHHD.RemoveAt(num);
					flag2 = true;
					index = num;
				}
			}
			if (flag2)
			{
				FINNOHCMKKH.RemoveAt(index);
				CAJBBGDEPJP.RemoveAt(index);
			}
		}
		ALIAKHALMGG();
	}

	private bool OOBKLJGPPLD()
	{
		PBGKNNGJEIP.KJKHOEOBEPE(Singleton<LMKIDGKIIJK>.Instance.BIJEDLEMBHF());
		IFGDLJNMINK = true;
		if (!Singleton<LMKIDGKIIJK>.Instance.EKFAAIENOBO())
		{
			IFGDLJNMINK = true;
			return IFGDLJNMINK;
		}
		if (Singleton<LMKIDGKIIJK>.Instance.NMJCGKEIJAF() > 0)
		{
			IFGDLJNMINK = Singleton<LMKIDGKIIJK>.Instance.NMJCGKEIJAF() == 1;
			Singleton<LMKIDGKIIJK>.Instance.FLLFPIGEOOJ();
			return IFGDLJNMINK;
		}
		if (IJLOPNCMDGL == 1)
		{
			IFGDLJNMINK = true;
			return IFGDLJNMINK;
		}
		if (IJLOPNCMDGL == 2)
		{
			IFGDLJNMINK = false;
			return IFGDLJNMINK;
		}
		List<JKPHDKCBFJB> gIBENIAFBNJ = Singleton<HNKJJLDNLFI>.Instance.OICPBKIPBCP();
		if (Singleton<HNKJJLDNLFI>.Instance.BKMMKGFLCGJ(gIBENIAFBNJ).Count > 0)
		{
			IFGDLJNMINK = true;
			return IFGDLJNMINK;
		}
		IFGDLJNMINK = false;
		return IFGDLJNMINK;
	}

	private void NMGGHMIEONN()
	{
		DGAECKMEPMB = false;
		FINNOHCMKKH = new List<OEBCPOINKJD>();
		CAJBBGDEPJP = new List<IKAFDAABAOH>();
		BBDNFNBJHHD = new List<MOHIIAGNJIK>();
		OIDOCNKKEIF = null;
		if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC)
		{
			FNCOAHGDLBB.APAHDPJOMKI = -47;
		}
		else
		{
			FNCOAHGDLBB.APAHDPJOMKI = -110;
		}
		FNCOAHGDLBB.INENOKDFMBI = true;
		for (int i = 0; i < LKPKEOCIFAI.DIIIDJKAMAD.Count; i++)
		{
			MOHIIAGNJIK mOHIIAGNJIK = LKPKEOCIFAI.DIIIDJKAMAD[i];
			if (mOHIIAGNJIK.MOCPBJJIDNB != 1)
			{
				BBDNFNBJHHD.Add(mOHIIAGNJIK);
			}
		}
		if (Singleton<HNKJJLDNLFI>.Instance.AHMKPEHKCBN > 0)
		{
			MOHIIAGNJIK dataById = LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(Singleton<HNKJJLDNLFI>.Instance.AHMKPEHKCBN);
			BBDNFNBJHHD.Add(dataById);
		}
		OJCNBEHAGBC.Clear();
		uint num = Singleton<LMKIDGKIIJK>.Instance.HBMKKOPEIJP();
		LNIJADLJNDL dataById2 = LKPKEOCIFAI.GJABBFHCAJN.GetDataById(num, ignoreEmpty: true);
		if (dataById2 != null)
		{
			RepeatedField<uint> repeatedField = dataById2.NMCLPAKMMLC;
			if (repeatedField != null)
			{
				for (int j = 0; j < repeatedField.Count; j++)
				{
					HOALBBIDICP dataById3 = LKPKEOCIFAI.PFANBALMIKP.GetDataById(repeatedField[j]);
					OJCNBEHAGBC.Add(dataById3);
				}
			}
			uint num2 = Singleton<LMKIDGKIIJK>.Instance.OPCKGEOCIDD();
			if (num2 != 0)
			{
				long jLKKOINJCJM = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(num2)?.DPNEGCDHJHI ?? 0;
				FKBJAPFABAK.GMBABDPHHIL(jLKKOINJCJM);
			}
			Singleton<LMKIDGKIIJK>.Instance.DNENHIDFDLO();
		}
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject BPNAMLNEDMJ) =>
		{
			ONMDNJLIPDN();
			FNCOAHGDLBB.GHPPJLDBJGD = 0u;
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UISimCombatMythicMainPanel);
		};
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = (GameObject BPNAMLNEDMJ) =>
		{
			ONMDNJLIPDN();
			FNCOAHGDLBB.GHPPJLDBJGD = 0u;
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		};
		MHCKECCEIAH.DCCGIKDBLPO(KOAFIKLDLFD).onClick = (GameObject BPNAMLNEDMJ) =>
		{
			if (OIDOCNKKEIF.FBLOLLOFEGM != 0)
			{
				EMFOPKNDLKC(FINNOHCMKKH.get_Item((int)(OIDOCNKKEIF.FBLOLLOFEGM - 1)));
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(OIGMNCDGCGA).onClick = (GameObject BPNAMLNEDMJ) =>
		{
			if (OIDOCNKKEIF.FBLOLLOFEGM != FINNOHCMKKH.get_Item(FINNOHCMKKH.Count - 1).FBLOLLOFEGM)
			{
				EMFOPKNDLKC(FINNOHCMKKH.get_Item((int)(OIDOCNKKEIF.FBLOLLOFEGM + 1)));
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(LKDKMKOPMKA).onClick = NBJIMADHGDJ;
		PGEDIBINFDB.GetComponent<UICommonContainer>().HFMJBAMEBMN();
		HPGKHNIGJOC();
		BKLNOBHICGJ();
		EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, GNOOOKHNMEK, () =>
		{
			OIDOCNKKEIF.FABOJDPIMLK();
		});
		FFLOBPPFHPI = false;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < FINNOHCMKKH.Count; i++)
		{
			FINNOHCMKKH.get_Item(i).MHEEICBDOEE();
		}
		for (int j = 0; j < CAJBBGDEPJP.Count; j++)
		{
			CAJBBGDEPJP.get_Item(j).MHEEICBDOEE();
		}
		FINNOHCMKKH.Clear();
		CAJBBGDEPJP.Clear();
		MODICEEOPPK();
		DGAECKMEPMB = false;
	}

	[CompilerGenerated]
	private void IAHBHHEEFHN(GameObject BPNAMLNEDMJ)
	{
		if (OIDOCNKKEIF.FBLOLLOFEGM != FINNOHCMKKH.get_Item(FINNOHCMKKH.Count - 1).FBLOLLOFEGM)
		{
			EMFOPKNDLKC(FINNOHCMKKH.get_Item((int)(OIDOCNKKEIF.FBLOLLOFEGM + 1)));
		}
	}

	[CompilerGenerated]
	private void EDBKHJOJEOK(object BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
