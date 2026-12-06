using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FCPFJMCFCGM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class CAKHNMMAANH
	{
		public uint CNDOPKAALBE;

		public CAKHNMMAANH(uint GHKGFMEAKCM)
		{
			CNDOPKAALBE = GHKGFMEAKCM;
		}
	}

	private uint LLJFBGEOGHE;

	private BHBDHJEEHBC ICEEOKIEEPA;

	private uint GHKGFMEAKCM;

	private PPFOGGEBJNC IDPFLGLLMFL;

	private List<AGOFPLGPKPD> GBLGNOBFEOG = new List<AGOFPLGPKPD>();

	private List<OIJFLKHENML> PFAIGLKJCFI = new List<OIJFLKHENML>();

	private List<OIJFLKHENML> MEDKOIDPIIE = new List<OIJFLKHENML>();

	private int JEEJEINCEHB;

	private LuaBindingNew EBPOFLJGDIC;

	private Button DFKHKPJCBEP;

	private Button GDAFPBPJKPG;

	private Button JJANDLPLIGB;

	private Button HLBCLDBCECP;

	private SuperGridScrollerController KJANJDLOCEC;

	private ScrollListChild ADOFNHKNJLJ;

	private RectTransform IOLLKMKONGF;

	private RectTransform BGFODHLFIIB;

	private void NGDBENFKADG(BHBDHJEEHBC OIAPNLFMIFI)
	{
		if (ICEEOKIEEPA != null)
		{
			ICEEOKIEEPA.OCJHPGDFPFE(GFDABLKFBKG: false);
		}
		if (LLJFBGEOGHE == OIAPNLFMIFI.HFECNFHCGGM)
		{
			LLJFBGEOGHE = 0u;
			ICEEOKIEEPA = null;
		}
		else
		{
			LLJFBGEOGHE = OIAPNLFMIFI.HFECNFHCGGM;
			ICEEOKIEEPA = OIAPNLFMIFI;
			OIAPNLFMIFI.OCJHPGDFPFE(GFDABLKFBKG: true);
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private bool CACBLKDCAFB(OIJFLKHENML LMOJOLOLOCJ)
	{
		return LMOJOLOLOCJ.IHCHOJFOAAJ == LLJFBGEOGHE;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is BHBDHJEEHBC bHBDHJEEHBC)
		{
			OIJFLKHENML oEDJAIAEONJ = ((JEEJEINCEHB == 0) ? PFAIGLKJCFI.get_Item(JFDBEBMJNEE) : MEDKOIDPIIE.get_Item(JFDBEBMJNEE));
			bHBDHJEEHBC.CNOJEBGJKCK(oEDJAIAEONJ, NGDBENFKADG);
			if (bHBDHJEEHBC.HFECNFHCGGM == LLJFBGEOGHE)
			{
				ICEEOKIEEPA = bHBDHJEEHBC;
			}
			bHBDHJEEHBC.OCJHPGDFPFE(bHBDHJEEHBC.HFECNFHCGGM == LLJFBGEOGHE);
		}
	}

	private void EAIELJDFLDI()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(DFKHKPJCBEP).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(HLBCLDBCECP).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(JJANDLPLIGB).onClick = DHKANLEIBBF;
	}

	private void JANJCJEIHJC(int IEILGMKCPBD)
	{
		JEEJEINCEHB = IEILGMKCPBD;
		for (int i = 0; i <= 1; i++)
		{
			GBLGNOBFEOG.get_Item(i).LIFGEAPPCNK(IEILGMKCPBD != i);
		}
		List<OIJFLKHENML> list = ((JEEJEINCEHB == 0) ? PFAIGLKJCFI : MEDKOIDPIIE);
		KJANJDLOCEC.NDHGHLJMJKB = list.Count;
		KJANJDLOCEC.OOBMAFNFHCM();
		int num = list.FindIndex((OIJFLKHENML LMOJOLOLOCJ) => LMOJOLOLOCJ.IHCHOJFOAAJ == LLJFBGEOGHE);
		if (num >= 0)
		{
			KJANJDLOCEC.CHMBEHKCGJE(num);
		}
		else
		{
			KJANJDLOCEC.CHMBEHKCGJE(0);
		}
	}

	private void NKMKAMAAGBN()
	{
		IECBCGLGBGM iECBCGLGBGM = Singleton<HAICIEFCEOB>.Instance.EJPMLIBEKFI(GHKGFMEAKCM);
		if (iECBCGLGBGM != null && iECBCGLGBGM.LCHBPNMACIJ != 0)
		{
			LLJFBGEOGHE = iECBCGLGBGM.LCHBPNMACIJ;
		}
		List<int> list = new List<int> { 440005, 440024 };
		for (int i = 0; i <= 1; i++)
		{
			AGOFPLGPKPD item = new AGOFPLGPKPD(ADOFNHKNJLJ.GHHMGPGKEBD(), new FADFLBJMJCN
			{
				JGHOMMNALCB = i,
				MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(list.get_Item(i)),
				BPNKIHNBAED = JANJCJEIHJC
			});
			GBLGNOBFEOG.Add(item);
		}
		EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RB, GBLGNOBFEOG.get_Item(1).PJAAFIACCHN(), IOLLKMKONGF, PPMBNIEFEDN.Common_RT);
		EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LB, GBLGNOBFEOG.get_Item(0).PJAAFIACCHN(), BGFODHLFIIB, PPMBNIEFEDN.Common_LT);
		if (LLJFBGEOGHE != 0)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(LLJFBGEOGHE);
			if (dataById.PAPJDGEPNMB == 10)
			{
				JANJCJEIHJC(0);
			}
			else if (dataById.PAPJDGEPNMB == 20)
			{
				JANJCJEIHJC(1);
			}
		}
		else
		{
			JANJCJEIHJC(0);
		}
		EBPOFLJGDIC.DHNDPMHPEJB(KJANJDLOCEC.transform);
	}

	[CompilerGenerated]
	private void NGGKHKNPIFO(object BPHHALPPCME)
	{
		Singleton<HAICIEFCEOB>.Instance.PFABBAGJOOD(GHKGFMEAKCM, LLJFBGEOGHE, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			}
		});
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void ENJPCNPGOFH(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		if (LLJFBGEOGHE == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(107079));
			return;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(LLJFBGEOGHE);
		MessageBox.KMAIKLFCPGD(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(107086), dataById.LOFOELMBDBM.EFBNCCHMFCE), (object BPHHALPPCME) =>
		{
			Singleton<HAICIEFCEOB>.Instance.PFABBAGJOOD(GHKGFMEAKCM, LLJFBGEOGHE, (int FBALCCPOKGO) =>
			{
				if (FBALCCPOKGO == -1000001)
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
				}
			});
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CAKHNMMAANH cAKHNMMAANH = MMCIMBBDCPD.CEGOMBCLFEM as CAKHNMMAANH;
		GHKGFMEAKCM = cAKHNMMAANH.CNDOPKAALBE;
		IDPFLGLLMFL = LKPKEOCIFAI.GJLHJFLIMKG.GetDataById(GHKGFMEAKCM);
		LLJFBGEOGHE = 0u;
		ICEEOKIEEPA = null;
		CABFAEFNFJI();
		EAIELJDFLDI();
		PFAIGLKJCFI.Clear();
		MEDKOIDPIIE.Clear();
		foreach (uint item in IDPFLGLLMFL.KPLGEAHEPBG)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item);
			if (dataById != null)
			{
				if (dataById.PAPJDGEPNMB == 10)
				{
					PFAIGLKJCFI.Add(dataById);
				}
				else if (dataById.PAPJDGEPNMB == 20)
				{
					MEDKOIDPIIE.Add(dataById);
				}
			}
		}
		PFAIGLKJCFI.Sort((OIJFLKHENML a, OIJFLKHENML b) =>
		{
			PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(a.IHCHOJFOAAJ);
			bool flag = Singleton<JPNCPBHPNLA>.Instance.ODLAOFOHBLF(dataById2.HFEHAIICHFN);
			PCODPEIDJAH dataById3 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(b.IHCHOJFOAAJ);
			bool flag2 = Singleton<JPNCPBHPNLA>.Instance.ODLAOFOHBLF(dataById3.HFEHAIICHFN);
			return (flag != flag2) ? (flag ? 1 : (-1)) : 0;
		});
		MEDKOIDPIIE.Sort((OIJFLKHENML a, OIJFLKHENML b) =>
		{
			bool flag = Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC(20u, a.IHCHOJFOAAJ);
			bool flag2 = Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC(20u, b.IHCHOJFOAAJ);
			return (flag != flag2) ? (flag ? 1 : (-1)) : 0;
		});
		KJANJDLOCEC.FNDPOPNPFMI = IMEGMNLEKDE;
		KJANJDLOCEC.PLPAJEHLGFB = IBKHNIKNMJB;
		NKMKAMAAGBN();
	}

	private void IMEGMNLEKDE(LoopGridViewItem OIAPNLFMIFI)
	{
		BHBDHJEEHBC iMBDBDFDNLH = new BHBDHJEEHBC(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (AGOFPLGPKPD item in GBLGNOBFEOG)
		{
			item.MHEEICBDOEE();
		}
		GBLGNOBFEOG.Clear();
	}

	public FCPFJMCFCGM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		JJANDLPLIGB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Comfirm");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		KJANJDLOCEC = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mList_Content");
		ADOFNHKNJLJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSlc_Tab");
		IOLLKMKONGF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtn_TabRPS");
		BGFODHLFIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtn_TabLPS");
	}
}
