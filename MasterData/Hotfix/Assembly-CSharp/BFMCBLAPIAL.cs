using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using IWanna;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BFMCBLAPIAL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint KFOELCDCOCP;

	private DBCCOMNDNNG PHIGFKFNCPM;

	private Action<uint> APJEEODGLIO;

	private List<AMMFHKCIDNM> KMIEIKIKEGH = new List<AMMFHKCIDNM>();

	private FLBEMHJFCPP KCNMFOKODKP;

	private AJKNCHEJGEA NKELIGBCKOL;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text BENCIODCELI;

	private Button GHINPAFHJAJ;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private SuperGridScrollerController PFJDPFPKFNH;

	private GFButton FOJILBINEMO;

	private Text DEICFGBNEJG;

	private Text APCGOKGBMKG;

	private RectTransform PMABDJPOHOI;

	private RectTransform EJAJOPKHJFF;

	private RectTransform HCCCMKBBEIF;

	private Text EEJDECBNIOP;

	private RectTransform HCDJLIAHJHP;

	private IWannaInfiniteScrollImage NNBHBMKJINK;

	private IWannaInfiniteScrollImage OPHDOGDBPFM;

	private void EMMKDJFFKDA()
	{
		uint aPFFOOCALJD = OEFDBCLGLED.APFFOOCALJD;
		LLOALFCNDHD dataById = LKPKEOCIFAI.KJJPPHEDOJL.GetDataById(aPFFOOCALJD);
		int num = 0;
		for (int num2 = dataById.GICFPAGICGE.Count - 1; num2 >= 0; num2--)
		{
			if (Singleton<OEFDBCLGLED>.Instance.MMEBNDACJAJ(dataById.GICFPAGICGE[num2]) != OEFDBCLGLED.IPEKGHGAOFF.TimeLocked)
			{
				num = num2;
				break;
			}
		}
		KFOELCDCOCP = dataById.GICFPAGICGE[num];
		Singleton<OEFDBCLGLED>.Instance.ENLBJBOLDEJ(KFOELCDCOCP);
		PFJDPFPKFNH.FNDPOPNPFMI = KFPHNKPNIPP;
		PFJDPFPKFNH.PLPAJEHLGFB = IBKHNIKNMJB;
		PFJDPFPKFNH.NDHGHLJMJKB = dataById.GICFPAGICGE.Count;
		PFJDPFPKFNH.OOBMAFNFHCM();
		PFJDPFPKFNH.CHMBEHKCGJE(num);
	}

	private void LPFMCAJHENM()
	{
		GJEIOACLKKK dataById = LKPKEOCIFAI.IOGPEGCCEAF.GetDataById(KFOELCDCOCP);
		if (KCNMFOKODKP != null)
		{
			if (KCNMFOKODKP.JOIKMLLLAEF == dataById.PEJHJCMIFHL)
			{
				return;
			}
			KCNMFOKODKP.GCOIBHGFMOC();
			KCNMFOKODKP = null;
		}
		KCNMFOKODKP = new FLBEMHJFCPP(dataById.PEJHJCMIFHL, "move", PMABDJPOHOI);
		KCNMFOKODKP.MMLKGEJFGGL();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BENCIODCELI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Describe");
		GHINPAFHJAJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReward");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		PFJDPFPKFNH = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGrid_Stage");
		FOJILBINEMO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_StartGame");
		DEICFGBNEJG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Limited");
		APCGOKGBMKG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StageName");
		PMABDJPOHOI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpineRoot");
		EJAJOPKHJFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpStarRoot");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		EEJDECBNIOP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TotalTime");
		HCDJLIAHJHP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Ground");
		NNBHBMKJINK = EBPOFLJGDIC.GMBACJEEACH<IWannaInfiniteScrollImage>("mScrollImg_Bg");
		OPHDOGDBPFM = EBPOFLJGDIC.GMBACJEEACH<IWannaInfiniteScrollImage>("mScrollImg_Ground");
	}

	private void CFHIPHDPNFF(DBCCOMNDNNG OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.OCPCPAPOHFG())
		{
			GJEIOACLKKK dataById = LKPKEOCIFAI.IOGPEGCCEAF.GetDataById(OIAPNLFMIFI.GICFPAGICGE);
			if (Singleton<OEFDBCLGLED>.Instance.KNPGPGKIGOM != null)
			{
				long bNAJLNADEPE = Singleton<OEFDBCLGLED>.Instance.KNPGPGKIGOM.PJGLDKEOBNI + (uint)dataById.AONOBFFFPFK;
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390289), NJLJGIPKOMP.DPNHHMCGAOC(bNAJLNADEPE)));
			}
		}
		else
		{
			KFOELCDCOCP = OIAPNLFMIFI.GICFPAGICGE;
			Singleton<OEFDBCLGLED>.Instance.ENLBJBOLDEJ(OIAPNLFMIFI.GICFPAGICGE);
			OIAPNLFMIFI.NFENBNCLNCP();
			APJEEODGLIO?.Invoke(KFOELCDCOCP);
			AANPNBJLCBI();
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

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		GOGMIOOAABJ();
		EDDDICCDIPB();
	}

	private void ONNIMGBJJNP()
	{
		NNBHBMKJINK.speed = Singleton<OEFDBCLGLED>.Instance.DFGEENGGLJM();
		string dODKGCADFJN = Singleton<OEFDBCLGLED>.Instance.IODLLKNFMCN();
		NNBHBMKJINK.EGLJGOFGGEE(APCFNMEIDEM.FMDKIMCMDMB(dODKGCADFJN));
		HCDJLIAHJHP.KJKHOEOBEPE(Singleton<OEFDBCLGLED>.Instance.OEABFKCPPBL());
		OPHDOGDBPFM.speed = Singleton<OEFDBCLGLED>.Instance.GFFCGMAJIFO();
		dODKGCADFJN = Singleton<OEFDBCLGLED>.Instance.AKAAIBFPFHJ();
		OPHDOGDBPFM.EGLJGOFGGEE(APCFNMEIDEM.FMDKIMCMDMB(dODKGCADFJN));
	}

	private void EDDDICCDIPB()
	{
		MCINDEECMHD();
		NKELIGBCKOL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, JCBBNLFLNAE, null, -1);
	}

	public void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		DBCCOMNDNNG dBCCOMNDNNG = new DBCCOMNDNNG(FJBGLHBOJJI.HEBBAPGFALO);
		APJEEODGLIO = (Action<uint>)Delegate.Combine(APJEEODGLIO, new Action<uint>(dBCCOMNDNNG.FDLGFJAAKGO));
		FJBGLHBOJJI.DMLAAAJAFLL = dBCCOMNDNNG;
	}

	public BFMCBLAPIAL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void MCINDEECMHD()
	{
		if (NKELIGBCKOL != null)
		{
			NKELIGBCKOL.OFCHJEBIIKP();
			NKELIGBCKOL = null;
		}
	}

	private void JCBBNLFLNAE(object BPNAMLNEDMJ)
	{
		if (Singleton<OEFDBCLGLED>.Instance.GEBDBPNBOKH())
		{
			MCINDEECMHD();
			return;
		}
		foreach (LoopGridViewItem item in PFJDPFPKFNH.MPMPDFCPKKC())
		{
			(item.DMLAAAJAFLL as DBCCOMNDNNG)?.FJIKJLHJPHK();
		}
		GOGMIOOAABJ();
	}

	private void JPACMFJFKLL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(FOJILBINEMO).onClick = JHPCBHOOPFN;
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(GHINPAFHJAJ).onClick = FKKHFNPNKLA;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JPACMFJFKLL();
		MLMKNPCIAIB(OCCHHEPOCNL.ThemeActivitySubmoduleEnd, EDKKFGOPADF);
		for (int i = 0; i < 5; i++)
		{
			Transform iIHMKDNGOAA = EJAJOPKHJFF.Find("Trans_GrpStarItem" + ((i == 0) ? "" : i.ToString()));
			KMIEIKIKEGH.Add(new AMMFHKCIDNM(iIHMKDNGOAA));
		}
		EMMKDJFFKDA();
		AANPNBJLCBI();
	}

	private void FKKHFNPNKLA(GameObject BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIPlatformRewardDialog);
	}

	private void JHPCBHOOPFN(GameObject BPHHALPPCME)
	{
		if (KFOELCDCOCP != 0 && !Singleton<OEFDBCLGLED>.Instance.GEBDBPNBOKH())
		{
			Singleton<FBMILMFLJFI>.Instance.OHAFFBCFBHA(KFOELCDCOCP);
		}
	}

	public void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		uint aPFFOOCALJD = OEFDBCLGLED.APFFOOCALJD;
		LLOALFCNDHD dataById = LKPKEOCIFAI.KJJPPHEDOJL.GetDataById(aPFFOOCALJD);
		DBCCOMNDNNG obj = OIAPNLFMIFI.DMLAAAJAFLL as DBCCOMNDNNG;
		obj.PKBKGFGNFBL(dataById.GICFPAGICGE[JFDBEBMJNEE], JFDBEBMJNEE);
		obj.CLDHMDLKHHP(CFHIPHDPNFF);
		obj.NKKEJDKGIKJ(dataById.GICFPAGICGE[JFDBEBMJNEE] == KFOELCDCOCP);
		obj.NFENBNCLNCP();
	}

	private void PMFPKGHKKNI(GameObject BPHHALPPCME)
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

	private void GOGMIOOAABJ()
	{
		HCCCMKBBEIF.transform.parent.KJKHOEOBEPE(Singleton<OEFDBCLGLED>.Instance.OPFAIHIOACK());
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		KCNMFOKODKP?.GCOIBHGFMOC();
		KCNMFOKODKP = null;
		MCINDEECMHD();
		APJEEODGLIO = null;
	}

	private void AANPNBJLCBI()
	{
		GJEIOACLKKK dataById = LKPKEOCIFAI.IOGPEGCCEAF.GetDataById(KFOELCDCOCP);
		BENCIODCELI.text = dataById.OMIBMHHMEMM.EFBNCCHMFCE;
		APCGOKGBMKG.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		DEICFGBNEJG.text = dataById.FJPEDDJOIPP.EFBNCCHMFCE;
		EEJDECBNIOP.text = FNOAEGPOJKD.BOKBNACOEGG(1f * (float)Singleton<OEFDBCLGLED>.Instance.PMHAPIHCIMF(KFOELCDCOCP) / 1000f);
		uint num = Singleton<OEFDBCLGLED>.Instance.DKJFOEJEANH(KFOELCDCOCP);
		for (int i = 0; i < 5; i++)
		{
			KMIEIKIKEGH.get_Item(i).AGHHMENBCAK(dataById.IMAICEODEPA > i);
			KMIEIKIKEGH.get_Item(i).HHJFKIFEALP(i < num);
		}
		ONNIMGBJJNP();
		LPFMCAJHENM();
		GOGMIOOAABJ();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		MCINDEECMHD();
	}

	private void EDKKFGOPADF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (BFNMHCFDELN != APPKLJPNHMB.Hide && ((uint[])DKMPBDOFJNA.NGKDJOAJPGD)[1] == 28001)
		{
			Singleton<FDBHFFLALCK>.Instance.ONFBCPBJIOB();
		}
	}
}
