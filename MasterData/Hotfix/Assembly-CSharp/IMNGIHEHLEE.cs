using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IMNGIHEHLEE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<AGOFPLGPKPD> GBLGNOBFEOG = new List<AGOFPLGPKPD>();

	private List<IGCCPECCPAN> JEIHBJAGFFH = new List<IGCCPECCPAN>();

	private int AFAIAHOHDHJ;

	private Dictionary<string, List<HFPBIIGAJOD>> DJNOPBJGDPE = new Dictionary<string, List<HFPBIIGAJOD>>();

	private List<DJMNOFOJABI> BPKJGKBOIPD = new List<DJMNOFOJABI>();

	private bool BKDCGPAPAIK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Button NMLEDDFACCG;

	private ScrollListChild PJELKAAHGML;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EMDFAECEFCL;

	private SuperGridScrollerController CMKMNMPAKDE;

	private Component FAJBEEIJNAI;

	private RectTransform KHHICBDFKJD;

	private RectTransform BPFDEOEGMAK;

	private RectTransform AEJKHIPKDNJ;

	private void OOHOFPOJEMC()
	{
		for (int i = 0; i < 2; i++)
		{
			FADFLBJMJCN fADFLBJMJCN = new FADFLBJMJCN();
			AGOFPLGPKPD aGOFPLGPKPD = null;
			fADFLBJMJCN.JGHOMMNALCB = i;
			fADFLBJMJCN.MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(390118 + i);
			fADFLBJMJCN.BPNKIHNBAED = JANJCJEIHJC;
			aGOFPLGPKPD = ((i < GBLGNOBFEOG.Count) ? GBLGNOBFEOG.get_Item(i) : new AGOFPLGPKPD(PJELKAAHGML.GHHMGPGKEBD(), fADFLBJMJCN));
			GBLGNOBFEOG.Add(aGOFPLGPKPD);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JOPOBCPDHCB();
		BKDCGPAPAIK = (bool)MMCIMBBDCPD.CEGOMBCLFEM;
		if (!BKDCGPAPAIK)
		{
			Singleton<BGOLELMCJCK>.Instance.OBJBBGKJJOA((int BPHHALPPCME) =>
			{
				CIBHKKGJLFC();
			});
		}
		CIBHKKGJLFC();
	}

	public void ACOBGGMABBJ()
	{
		OMCGHEGEINM();
		PHMOFNBBECK();
	}

	private void CIBHKKGJLFC()
	{
		CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
		OOHOFPOJEMC();
		JANJCJEIHJC(0);
		ACOBGGMABBJ();
	}

	public void PNIKAMABPBP()
	{
		ACOBGGMABBJ();
		AEBKICMOJDL(AFAIAHOHDHJ);
	}

	public void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		IGCCPECCPAN item = (IGCCPECCPAN)(FJBGLHBOJJI.DMLAAAJAFLL = new IGCCPECCPAN(FJBGLHBOJJI.HEBBAPGFALO));
		if (!JEIHBJAGFFH.Contains(item))
		{
			JEIHBJAGFFH.Add(item);
		}
	}

	public void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		IGCCPECCPAN iGCCPECCPAN = OIAPNLFMIFI.DMLAAAJAFLL as IGCCPECCPAN;
		NIEEKLHGOHN lBOLHFNOJOC = null;
		bool cEDIIINDDMP = false;
		switch (AFAIAHOHDHJ)
		{
		case 0:
			lBOLHFNOJOC = Singleton<BGOLELMCJCK>.Instance.OJLDPCOOJGE.get_Item(JFDBEBMJNEE);
			cEDIIINDDMP = true;
			break;
		case 1:
			lBOLHFNOJOC = Singleton<BGOLELMCJCK>.Instance.KJAJMHNJAPK.get_Item(JFDBEBMJNEE);
			cEDIIINDDMP = false;
			break;
		}
		iGCCPECCPAN.PKBKGFGNFBL(lBOLHFNOJOC, PMGIOAHOADI, PNIKAMABPBP, cEDIIINDDMP);
	}

	private void JANJCJEIHJC(int JFDBEBMJNEE)
	{
		NMLEDDFACCG.KJKHOEOBEPE(JFDBEBMJNEE == 0 && Singleton<BGOLELMCJCK>.Instance.IPCFBPEPCOJ() > 0);
		AEJKHIPKDNJ.KJKHOEOBEPE(JFDBEBMJNEE == 0 && Singleton<BGOLELMCJCK>.Instance.IPCFBPEPCOJ() > 0);
		GBLGNOBFEOG.get_Item(AFAIAHOHDHJ).LIFGEAPPCNK(NGADOECMJMP: true);
		AFAIAHOHDHJ = JFDBEBMJNEE;
		GBLGNOBFEOG.get_Item(AFAIAHOHDHJ).LIFGEAPPCNK(NGADOECMJMP: false);
		AEBKICMOJDL(JFDBEBMJNEE);
	}

	[CompilerGenerated]
	private void NEMOCKFBIPA(int BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		Singleton<BGOLELMCJCK>.Instance.OBJBBGKJJOA((int DCAPJGFNDFA) =>
		{
			if (DCAPJGFNDFA == -1000001)
			{
				ACOBGGMABBJ();
				PNIKAMABPBP();
			}
		});
	}

	public void PMGIOAHOADI(bool CEDIIINDDMP)
	{
		Singleton<BGOLELMCJCK>.Instance.CPIEMIMBBAH();
		if ((CEDIIINDDMP && AFAIAHOHDHJ == 0) || (!CEDIIINDDMP && AFAIAHOHDHJ == 1))
		{
			AEBKICMOJDL(AFAIAHOHDHJ);
		}
	}

	public IMNGIHEHLEE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void JOPOBCPDHCB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = CELMFPJHJGO;
	}

	private void CELMFPJHJGO(GameObject PJIBLJBPEAO)
	{
		Singleton<BGOLELMCJCK>.Instance.CPNLCEDKBID(0uL, GFPBBHNADGJ: true, (int BPHHALPPCME) =>
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			Singleton<BGOLELMCJCK>.Instance.OBJBBGKJJOA((int DCAPJGFNDFA) =>
			{
				if (DCAPJGFNDFA == -1000001)
				{
					ACOBGGMABBJ();
					PNIKAMABPBP();
				}
			});
		});
	}

	private void AEBKICMOJDL(int JFDBEBMJNEE)
	{
		switch (JFDBEBMJNEE)
		{
		case 0:
		{
			int count2 = Singleton<BGOLELMCJCK>.Instance.OJLDPCOOJGE.Count;
			BPFDEOEGMAK.KJKHOEOBEPE(count2 == 0);
			CMKMNMPAKDE.NDHGHLJMJKB = count2;
			CMKMNMPAKDE.OOBMAFNFHCM();
			break;
		}
		case 1:
		{
			int count = Singleton<BGOLELMCJCK>.Instance.KJAJMHNJAPK.Count;
			BPFDEOEGMAK.KJKHOEOBEPE(count == 0);
			CMKMNMPAKDE.NDHGHLJMJKB = count;
			CMKMNMPAKDE.OOBMAFNFHCM();
			break;
		}
		}
		NMLEDDFACCG.KJKHOEOBEPE(JFDBEBMJNEE == 0 && Singleton<BGOLELMCJCK>.Instance.IPCFBPEPCOJ() > 0);
		AEJKHIPKDNJ.KJKHOEOBEPE(JFDBEBMJNEE == 0 && Singleton<BGOLELMCJCK>.Instance.IPCFBPEPCOJ() > 0);
	}

	[CompilerGenerated]
	private void LIOCFCAJGFG(int BPHHALPPCME)
	{
		CIBHKKGJLFC();
	}

	private void PHMOFNBBECK()
	{
		int num = 0;
		foreach (KeyValuePair<string, List<HFPBIIGAJOD>> item in DJNOPBJGDPE)
		{
			_ = item.Value;
			DJMNOFOJABI dJMNOFOJABI = null;
			if (BPKJGKBOIPD.Count <= num)
			{
				dJMNOFOJABI = new DJMNOFOJABI(EMDFAECEFCL.GHHMGPGKEBD());
				BPKJGKBOIPD.Add(dJMNOFOJABI);
			}
			else
			{
				dJMNOFOJABI = BPKJGKBOIPD.get_Item(num);
			}
			num++;
			dJMNOFOJABI.PKBKGFGNFBL(item.Value, item.Key, MIEOHLEINND: true);
		}
		KHHICBDFKJD.KJKHOEOBEPE(num == 0);
	}

	private void FPACMHCIAJP(GameObject PJIBLJBPEAO)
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		PJELKAAHGML = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTabBtn");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		FAJBEEIJNAI = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_InfoItem");
		KHHICBDFKJD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LeftEmpty");
		BPFDEOEGMAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EmptyRight");
		AEJKHIPKDNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Action");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < GBLGNOBFEOG.Count; i++)
		{
			GBLGNOBFEOG.get_Item(i).MHEEICBDOEE();
		}
		for (int j = 0; j < BPKJGKBOIPD.Count; j++)
		{
			BPKJGKBOIPD.get_Item(j).MHEEICBDOEE();
		}
		for (int k = 0; k < JEIHBJAGFFH.Count; k++)
		{
			JEIHBJAGFFH.get_Item(k).MHEEICBDOEE();
		}
		JEIHBJAGFFH.Clear();
		BPKJGKBOIPD.Clear();
	}

	private void OMCGHEGEINM()
	{
		List<HFPBIIGAJOD> fNPFFDKIBNN = Singleton<BGOLELMCJCK>.Instance.FNPFFDKIBNN;
		DJNOPBJGDPE.Clear();
		for (int i = 0; i < fNPFFDKIBNN.Count; i++)
		{
			DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(fNPFFDKIBNN.get_Item(i).GNBGNKJJAKF.KBHCBAHHAOO);
			string key = $"{dateTime.Month:D2}/{dateTime.Day:D2}";
			if (DJNOPBJGDPE.TryGetValue(key, out var value))
			{
				value.Add(fNPFFDKIBNN.get_Item(i));
				continue;
			}
			List<HFPBIIGAJOD> list = new List<HFPBIIGAJOD>();
			list.Add(fNPFFDKIBNN.get_Item(i));
			DJNOPBJGDPE.Add(key, list);
		}
	}

	[CompilerGenerated]
	private void CEALAEKNHIP(int DCAPJGFNDFA)
	{
		if (DCAPJGFNDFA == -1000001)
		{
			ACOBGGMABBJ();
			PNIKAMABPBP();
		}
	}
}
