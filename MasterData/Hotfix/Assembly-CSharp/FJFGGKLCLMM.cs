using System.Collections.Generic;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FJFGGKLCLMM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint CJJKMPMJOGB;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private RectTransform DMJCCIDEPAN;

	private RectTransform HFGHFMJGDEH;

	private Text GJIIGJMLIFF;

	private Image EFEGNMHMMLE;

	private Button JKHPKCIHKHF;

	private Button GLPJIOOPPGJ;

	private Text FPLGFFOOFFM;

	private Image PEKNKEDCBFN;

	private ScrollListChild FAALMOIFKAC;

	private Button BGOGDPIEOJK;

	private Button LDMCOJJOOAK;

	private ScrollListChild EMDFAECEFCL;

	private Text MDPHBEDHNFI;

	private Button MDOKDHOMPNJ;

	private void FKANPMHAIEE(GameObject PJIBLJBPEAO)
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
		GIMMPEFFKPK();
	}

	private void FLDFFKGHGOO()
	{
		INFPEFNEJMB iNFPEFNEJMB = Singleton<ELCLECKEIGP>.Instance.OGIKFKDILNO(CJJKMPMJOGB);
		GJIIGJMLIFF.text = iNFPEFNEJMB?.NAHEPDAHGII?.LOFOELMBDBM?.EFBNCCHMFCE ?? "";
		MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(802032);
		string aMAMJPOEIAO = iNFPEFNEJMB?.NAHEPDAHGII?.DJHKCIMONGH ?? "Party1";
		PEKNKEDCBFN.sprite = APCFNMEIDEM.OEBPLOAOKNJ(aMAMJPOEIAO, "Icon_LobbyParty_Logo");
		EFEGNMHMMLE.sprite = APCFNMEIDEM.OEBPLOAOKNJ(aMAMJPOEIAO, "Icon_LobbyParty_Logo");
	}

	public FJFGGKLCLMM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		CJJKMPMJOGB = (uint)BLBAOLKJKLI.CEGOMBCLFEM;
	}

	private void KNCMIKCNCJG()
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
		{
			HFGHFMJGDEH.KJKHOEOBEPE(JLDANEKNAAH: true);
			DMJCCIDEPAN.KJKHOEOBEPE(JLDANEKNAAH: false);
			DNIGOOHDDAJ();
		}
		else
		{
			DMJCCIDEPAN.KJKHOEOBEPE(JLDANEKNAAH: true);
			HFGHFMJGDEH.KJKHOEOBEPE(JLDANEKNAAH: false);
			FLDFFKGHGOO();
		}
	}

	private void DNIGOOHDDAJ()
	{
		INFPEFNEJMB iNFPEFNEJMB = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.JCOMFDOMCBJ;
		AOCNCHBALPK aOCNCHBALPK = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.GOIMCNGCGPJ;
		FPLGFFOOFFM.text = aOCNCHBALPK?.LFCEIDHJLBJ?.IAIJNOLCJLE?.EFBNCCHMFCE ?? "";
		MDPHBEDHNFI.text = iNFPEFNEJMB?.NAHEPDAHGII?.LOFOELMBDBM?.EFBNCCHMFCE ?? "";
		FAALMOIFKAC.PNIJEOPHBEE();
		foreach (KGMCKCGNLHH item in MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.KBCNPIGHKIF)
		{
			new CHOJCHMDKGD(FAALMOIFKAC.JBJILGPFMHJ()).PKBKGFGNFBL(item);
		}
		EMDFAECEFCL.PNIJEOPHBEE();
		foreach (KeyValuePair<uint, uint> item2 in aOCNCHBALPK.LFCEIDHJLBJ.JLDPALMGCBE)
		{
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(EMDFAECEFCL.JBJILGPFMHJ());
			mJHJCPICCOD.OEFDOBHINHI(item2.Key, (int)item2.Value, 0L);
			mJHJCPICCOD.FJMNGEOGJKF(NJIEDNKDMOC: false);
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isPartyReviewing)
			{
				mJHJCPICCOD.FJMNGEOGJKF(NJIEDNKDMOC: true);
			}
		}
		string aMAMJPOEIAO = iNFPEFNEJMB?.NAHEPDAHGII?.DJHKCIMONGH ?? "Party1";
		PEKNKEDCBFN.sprite = APCFNMEIDEM.OEBPLOAOKNJ(aMAMJPOEIAO, "Icon_LobbyParty_Logo");
		EFEGNMHMMLE.sprite = APCFNMEIDEM.OEBPLOAOKNJ(aMAMJPOEIAO, "Icon_LobbyParty_Logo");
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

	private void MKAPDLDLNDM(GameObject PJIBLJBPEAO)
	{
		string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(802025);
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isPartyReviewing)
		{
			fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(802026);
		}
		MessageBox.IDEHOODMEJI(Singleton<ELCLECKEIGP>.Instance.NBNCOCKNHGI, fCMKJABEDAA, () =>
		{
			Singleton<ELCLECKEIGP>.Instance.CBOBGFJBHFE();
		});
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void GIMMPEFFKPK()
	{
		GDAFPBPJKPG.HNHNMLLJGOI(PMFPKGHKKNI);
		MDOKDHOMPNJ.HNHNMLLJGOI(PMFPKGHKKNI);
		JKHPKCIHKHF.HNHNMLLJGOI(FKANPMHAIEE);
		GLPJIOOPPGJ.HNHNMLLJGOI(CLGMFAHBEKC);
		BGOGDPIEOJK.HNHNMLLJGOI(MKAPDLDLNDM);
		LDMCOJJOOAK.HNHNMLLJGOI(PMFPKGHKKNI);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		KNCMIKCNCJG();
	}

	private void CLGMFAHBEKC(GameObject PJIBLJBPEAO)
	{
		Singleton<ELCLECKEIGP>.Instance.LLNIFLLHDHH(CJJKMPMJOGB);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DMJCCIDEPAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTip");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		GJIIGJMLIFF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TargetTitle");
		EFEGNMHMMLE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Logo");
		JKHPKCIHKHF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReturn");
		GLPJIOOPPGJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGoto");
		FPLGFFOOFFM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TargetTitle_1");
		PEKNKEDCBFN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Logo_1");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		BGOGDPIEOJK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReturn_1");
		LDMCOJJOOAK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGoto_1");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
	}
}
