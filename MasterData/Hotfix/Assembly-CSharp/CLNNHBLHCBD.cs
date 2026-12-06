using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CLNNHBLHCBD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class FOKNFOPANLL
	{
		public readonly IEnumerable<uint> DOAHHBCLPIB;

		public readonly Action<IList<uint>> PMOLGOKKBHD;

		public readonly uint DJPDPHPANEN;

		public readonly string GOLAOIABNFD;

		public FOKNFOPANLL(IEnumerable<uint> KHCIOABMCFN, Action<IList<uint>> HIDGCKCDFHO, uint LFLGEPEDAAH, string FGEANDDHBBM)
		{
			DOAHHBCLPIB = KHCIOABMCFN;
			PMOLGOKKBHD = HIDGCKCDFHO;
			DJPDPHPANEN = LFLGEPEDAAH;
			GOLAOIABNFD = FGEANDDHBBM;
		}
	}

	private Text LDIMAGLOLCN;

	private Text DCLHIBHKHKB;

	private Button GDAFPBPJKPG;

	private GFButton HIGLKNNEFLP;

	private Button MDOKDHOMPNJ;

	private Button EKLHLCICAGO;

	private Button AHPKDCHMMLK;

	private Button BLJOMMMLNOP;

	private Button HBFPGLICPFN;

	private RectTransform INDJIGPILHB;

	private ScrollListChild PJELKAAHGML;

	private ScrollListChild KKNFAEHGLGF;

	private ScrollListChild KGLIKDKECGD;

	private SuperGridScrollerController JGEMGFBLDLH;

	private SuperGridScrollerController HCAMGOAMCBD;

	private Text MDPHBEDHNFI;

	private RectTransform ABDALNLHEPI;

	private RectTransform OBOEPKHJEBJ;

	private RectTransform LCJBOPKNICI;

	private Text ODBKPPCJABF;

	private readonly List<uint> EDFLCFMBFAG = new List<uint>();

	private readonly List<HFCKPIMEEOP> HGIHBCLMEKB = new List<HFCKPIMEEOP>();

	private readonly List<JKJMBBELLHG> NAAAPOHFHMB = new List<JKJMBBELLHG>();

	private readonly List<JKJMBBELLHG> FACMNFJFJBI = new List<JKJMBBELLHG>();

	private ComScreenItemV2Assist JKIOEAEGBAP;

	private MDMJDHJHNHF OCAJLKFLGHK;

	private FOKNFOPANLL ADDKIFNONCJ;

	private void HKEMBJFPLKO()
	{
		foreach (LoopGridViewItem item in JGEMGFBLDLH.MPMPDFCPKKC())
		{
			((POHHMJFNEAD)item.DMLAAAJAFLL).FCFAEDFKFJE(EDFLCFMBFAG);
		}
	}

	private void LAJIMAHHHCI(List<JKJMBBELLHG> LAOCNDJGLHF)
	{
		List<JKJMBBELLHG> list = new List<JKJMBBELLHG>();
		foreach (uint item in EDFLCFMBFAG)
		{
			JKJMBBELLHG jKJMBBELLHG = null;
			for (int num = LAOCNDJGLHF.Count - 1; num >= 0; num--)
			{
				if (LAOCNDJGLHF.get_Item(num).GPNEDNDNELJ == item)
				{
					jKJMBBELLHG = LAOCNDJGLHF.get_Item(num);
					break;
				}
			}
			if (jKJMBBELLHG != null)
			{
				LAOCNDJGLHF.Remove(jKJMBBELLHG);
				list.Add(jKJMBBELLHG);
			}
		}
		if (JKIOEAEGBAP != null && JKIOEAEGBAP.IsReverse)
		{
			for (int num2 = list.Count - 1; num2 >= 0; num2--)
			{
				LAOCNDJGLHF.Insert(0, list.get_Item(num2));
			}
			return;
		}
		foreach (JKJMBBELLHG item2 in list)
		{
			LAOCNDJGLHF.Insert(0, item2);
		}
	}

	public CLNNHBLHCBD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void JANJCJEIHJC(HFCKPIMEEOP OIAPNLFMIFI)
	{
		OCAJLKFLGHK = OIAPNLFMIFI.MDOEPDEILIN;
		foreach (HFCKPIMEEOP item in HGIHBCLMEKB)
		{
			if (OCAJLKFLGHK == null)
			{
				item.OCJHPGDFPFE(item.MDOEPDEILIN == null);
			}
			else
			{
				item.OCJHPGDFPFE(item.MDOEPDEILIN != null && item.MDOEPDEILIN.BJHIGAPDGBP == OCAJLKFLGHK.BJHIGAPDGBP);
			}
		}
		FACMNFJFJBI.Clear();
		foreach (JKJMBBELLHG item2 in NAAAPOHFHMB)
		{
			if (OCAJLKFLGHK == null || EOICOPLMKAL.OMGACANCKJM(item2.BGNGHDPGLFL, OCAJLKFLGHK.IHCHOJFOAAJ))
			{
				FACMNFJFJBI.Add(item2);
			}
		}
		OBOEPKHJEBJ.gameObject.KLCJCELOAKB(FACMNFJFJBI.Count == 0);
		ABDALNLHEPI.gameObject.KLCJCELOAKB(FACMNFJFJBI.Count == 0);
		LAJIMAHHHCI(FACMNFJFJBI);
		JGEMGFBLDLH.NDHGHLJMJKB = FACMNFJFJBI.Count;
		JGEMGFBLDLH.OOBMAFNFHCM();
		if (JKIOEAEGBAP != null)
		{
			JKIOEAEGBAP.ELJBEGGFCNM(new List<JKJMBBELLHG>(FACMNFJFJBI));
		}
		HKEMBJFPLKO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = DHKANLEIBBF;
		Singleton<MessageSystemEx>.Instance.AddListener(211000u, HBGGAKNMBEP);
		Singleton<MessageSystemEx>.Instance.AddListener(211004u, NILIBLKNIGE);
		JGEMGFBLDLH.FNDPOPNPFMI = JLOIKKKBKDG;
		JGEMGFBLDLH.PLPAJEHLGFB = KPALKOKPGMA;
		ADDKIFNONCJ = (FOKNFOPANLL)MMCIMBBDCPD.CEGOMBCLFEM;
		MDPHBEDHNFI.text = ADDKIFNONCJ.GOLAOIABNFD;
		EDFLCFMBFAG.Clear();
		EDFLCFMBFAG.AddRange(ADDKIFNONCJ.DOAHHBCLPIB);
		DBAJCGGFNIK();
		BFMLDBBMELJ();
		KLCEIJNCGIN();
		LCJBOPKNICI.KJKHOEOBEPE(JLDANEKNAAH: true);
		ODBKPPCJABF.text = HOMJKCMHFCE.OEFJKLGKDEC(620063);
	}

	private void BFMLDBBMELJ()
	{
		HGIHBCLMEKB.Clear();
		HFCKPIMEEOP hFCKPIMEEOP = new HFCKPIMEEOP(PJELKAAHGML.GHHMGPGKEBD());
		hFCKPIMEEOP.CNOJEBGJKCK(null, JANJCJEIHJC);
		HGIHBCLMEKB.Add(hFCKPIMEEOP);
		foreach (MDMJDHJHNHF item in LKPKEOCIFAI.GJCANLMIECC.GetList())
		{
			if (item.AFOMHPCOFPG)
			{
				HFCKPIMEEOP hFCKPIMEEOP2 = new HFCKPIMEEOP(PJELKAAHGML.GHHMGPGKEBD());
				hFCKPIMEEOP2.CNOJEBGJKCK(item, JANJCJEIHJC);
				HGIHBCLMEKB.Add(hFCKPIMEEOP2);
			}
		}
		JANJCJEIHJC(hFCKPIMEEOP);
	}

	private int HIECJBJHNFP(uint GLMHFKJLMDP)
	{
		for (int i = 0; i < FACMNFJFJBI.Count; i++)
		{
			if (FACMNFJFJBI.get_Item(i).GPNEDNDNELJ == GLMHFKJLMDP)
			{
				return i;
			}
		}
		return -1;
	}

	protected override void FALCDMCOLAO()
	{
		LCJBOPKNICI.KJKHOEOBEPE(JLDANEKNAAH: false);
		foreach (HFCKPIMEEOP item in HGIHBCLMEKB)
		{
			item.MHEEICBDOEE();
		}
		HGIHBCLMEKB.Clear();
		if (JKIOEAEGBAP != null)
		{
			JKIOEAEGBAP.MHEEICBDOEE();
		}
		JKIOEAEGBAP = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(211000u, HBGGAKNMBEP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(211004u, NILIBLKNIGE);
		base.MHEEICBDOEE();
	}

	[CompilerGenerated]
	private void LIAMCIGPPPM()
	{
		MKIEGHHGOKO();
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = componentInChildren.GMBACJEEACH<Text>("mText_Text");
		DCLHIBHKHKB = componentInChildren.GMBACJEEACH<Text>("mText_Name");
		GDAFPBPJKPG = componentInChildren.GMBACJEEACH<Button>("mBtn_Close");
		HIGLKNNEFLP = componentInChildren.GMBACJEEACH<GFButton>("mBtn_CloseInfo");
		MDOKDHOMPNJ = componentInChildren.GMBACJEEACH<Button>("mBtn_GrpClose");
		EKLHLCICAGO = componentInChildren.GMBACJEEACH<Button>("mBtn_Confirm");
		AHPKDCHMMLK = componentInChildren.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		BLJOMMMLNOP = componentInChildren.GMBACJEEACH<Button>("mBtn_BtnChange");
		HBFPGLICPFN = componentInChildren.GMBACJEEACH<Button>("mBtn_BtnRemove");
		INDJIGPILHB = componentInChildren.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		PJELKAAHGML = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTabBtn");
		KKNFAEHGLGF = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_BtnScreen");
		KGLIKDKECGD = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreenList");
		JGEMGFBLDLH = componentInChildren.GMBACJEEACH<SuperGridScrollerController>("mList_Gun");
		HCAMGOAMCBD = componentInChildren.GMBACJEEACH<SuperGridScrollerController>("mList_Role");
		MDPHBEDHNFI = componentInChildren.GMBACJEEACH<Text>("mText_Title");
		ABDALNLHEPI = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Empty");
		OBOEPKHJEBJ = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_None");
		LCJBOPKNICI = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Tips");
		ODBKPPCJABF = componentInChildren.GMBACJEEACH<Text>("mText_Tips");
		EKLHLCICAGO.transform.parent.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
		JGEMGFBLDLH.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		JGEMGFBLDLH.NMPCLDOGAFD(LoopGridViewItem.DNEDBAFKGHA.Alpha);
		HCAMGOAMCBD.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		AHPKDCHMMLK.transform.parent.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		BLJOMMMLNOP.transform.parent.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		HBFPGLICPFN.transform.parent.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		PJELKAAHGML.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xE4*/;
	}

	private void KLCEIJNCGIN()
	{
		if (!(JKIOEAEGBAP != null))
		{
			JKIOEAEGBAP = Singleton<NNHAJKKJGGJ>.Instance.JKHPCDEFFDK(KKNFAEHGLGF.gameObject, NAAAPOHFHMB, () =>
			{
				MKIEGHHGOKO();
			}, null, MJFOEKIIKNI: true);
			JKIOEAEGBAP.IsMultipleChoice = true;
			JKIOEAEGBAP.FIJIBCGDPBJ();
			JKIOEAEGBAP.EEPHCCGGNCD(DNKBNPIIJHJ: true);
		}
	}

	private void MKIEGHHGOKO()
	{
		FACMNFJFJBI.Clear();
		JKIOEAEGBAP.LGCNDICBEGJ();
		if (JKIOEAEGBAP.FNOOFEDENDP() is List<JKJMBBELLHG> list)
		{
			LAJIMAHHHCI(list);
			FACMNFJFJBI.AddRange(list);
		}
		JGEMGFBLDLH.FHFAPLPACHG(FACMNFJFJBI.Count);
		JGEMGFBLDLH.OOBMAFNFHCM();
		PJELKAAHGML.gameObject.KLCJCELOAKB(JKIOEAEGBAP.FilterId == 0);
		OBOEPKHJEBJ.gameObject.KLCJCELOAKB(FACMNFJFJBI.Count == 0);
		ABDALNLHEPI.gameObject.KLCJCELOAKB(FACMNFJFJBI.Count == 0);
		HKEMBJFPLKO();
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		Action<IList<uint>> pMOLGOKKBHD = ADDKIFNONCJ.PMOLGOKKBHD;
		PMFPKGHKKNI(null);
		pMOLGOKKBHD?.Invoke(EDFLCFMBFAG);
	}

	private void KPALKOKPGMA(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < FACMNFJFJBI.Count && OIAPNLFMIFI.DMLAAAJAFLL is POHHMJFNEAD pOHHMJFNEAD)
		{
			JKJMBBELLHG gMNGLOIHKNN = FACMNFJFJBI.get_Item(JFDBEBMJNEE);
			HCICDJBBHHP.KIKEHDNOIMJ pAPJDGEPNMB = HCICDJBBHHP.KIKEHDNOIMJ.Formation;
			pOHHMJFNEAD.CNOJEBGJKCK(gMNGLOIHKNN, pAPJDGEPNMB);
			pOHHMJFNEAD.FCFAEDFKFJE(EDFLCFMBFAG);
		}
	}

	private void DBAJCGGFNIK()
	{
		NAAAPOHFHMB.Clear();
		List<EOICOPLMKAL> list = Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK();
		if (list == null)
		{
			return;
		}
		ulong fJLPDJOIEAI = Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.FMMHLGLPKKM;
		foreach (EOICOPLMKAL item2 in list)
		{
			bool flag = false;
			uint num = 0u;
			foreach (uint item3 in EDFLCFMBFAG)
			{
				if (item3 != item2.OMPKIALFHKL && Singleton<JPNCPBHPNLA>.Instance.LAIPKHFALMF(item3, item2.OMPKIALFHKL))
				{
					flag = true;
					num = item3;
					break;
				}
			}
			EOICOPLMKAL eOICOPLMKAL = null;
			eOICOPLMKAL = ((!flag) ? item2 : Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num));
			EOICOPLMKAL eOICOPLMKAL2 = EOICOPLMKAL.LKGMMCOEACJ(eOICOPLMKAL.OMPKIALFHKL);
			if (eOICOPLMKAL2 != null)
			{
				GBFPBLJIDCP gBFPBLJIDCP = new GBFPBLJIDCP();
				gBFPBLJIDCP.BJHIGAPDGBP = eOICOPLMKAL2.OMPKIALFHKL;
				gBFPBLJIDCP.GEHDGIPELJC = eOICOPLMKAL2.LLAAIHEOMDD;
				gBFPBLJIDCP.CBLHHMLLKCE = eOICOPLMKAL2.CBLHHMLLKCE;
				gBFPBLJIDCP.EIBILALLMAF = (uint)eOICOPLMKAL2.EIBILALLMAF;
				gBFPBLJIDCP.OKKOOLHAJIJ = eOICOPLMKAL2.BOHJCMEPBHO;
				JKJMBBELLHG item = new JKJMBBELLHG(fJLPDJOIEAI, gBFPBLJIDCP);
				NAAAPOHFHMB.Add(item);
			}
		}
		LAJIMAHHHCI(NAAAPOHFHMB);
		JGEMGFBLDLH.NDHGHLJMJKB = NAAAPOHFHMB.Count;
		JGEMGFBLDLH.OOBMAFNFHCM();
		HKEMBJFPLKO();
	}

	private List<int> AOHPEHALHMP()
	{
		List<int> list = new List<int>();
		foreach (uint item in EDFLCFMBFAG)
		{
			list.Add(HIECJBJHNFP(item));
		}
		return list;
	}

	private void HBGGAKNMBEP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(DKMPBDOFJNA.PGLIFEADPLM is JKJMBBELLHG jKJMBBELLHG))
		{
			return;
		}
		if (EDFLCFMBFAG.Contains(jKJMBBELLHG.GPNEDNDNELJ))
		{
			EDFLCFMBFAG.Remove(jKJMBBELLHG.GPNEDNDNELJ);
		}
		else
		{
			if (EDFLCFMBFAG.Count == ADDKIFNONCJ.DJPDPHPANEN)
			{
				EDFLCFMBFAG.RemoveAt(0);
			}
			EDFLCFMBFAG.Add(jKJMBBELLHG.GPNEDNDNELJ);
		}
		foreach (int item in AOHPEHALHMP())
		{
			JGEMGFBLDLH.OOBMAFNFHCM(item);
		}
		HKEMBJFPLKO();
	}

	private void JLOIKKKBKDG(LoopGridViewItem OIAPNLFMIFI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0003: Stack underflow*/ >> (int)/*Error near IL_0003: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xEC*/;
	}

	private void NILIBLKNIGE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JANJCJEIHJC(HGIHBCLMEKB.get_Item(0));
	}
}
