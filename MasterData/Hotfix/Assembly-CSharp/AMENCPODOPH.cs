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

public class AMENCPODOPH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class FBKOAPDFICO
	{
		public readonly bool NBKMGGKKBNE;

		public readonly IEnumerable<uint> DOAHHBCLPIB;

		public readonly IEnumerable<uint> BMOLOBPHIGK;

		public readonly Action<IList<uint>, IList<uint>> PMOLGOKKBHD;

		public readonly uint DJPDPHPANEN;

		public readonly string GOLAOIABNFD;

		public FBKOAPDFICO(bool MMJNLDEKKJH, IEnumerable<uint> KHCIOABMCFN, IEnumerable<uint> IBFEOKPDDIH, Action<IList<uint>, IList<uint>> HIDGCKCDFHO, uint LFLGEPEDAAH, string FGEANDDHBBM)
		{
			NBKMGGKKBNE = MMJNLDEKKJH;
			DOAHHBCLPIB = KHCIOABMCFN;
			BMOLOBPHIGK = IBFEOKPDDIH;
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

	private bool MMJNLDEKKJH;

	private readonly List<uint> EDFLCFMBFAG = new List<uint>();

	private List<uint> PODAKKOBLHB;

	private readonly List<HFCKPIMEEOP> HGIHBCLMEKB = new List<HFCKPIMEEOP>();

	private readonly List<JKJMBBELLHG> NAAAPOHFHMB = new List<JKJMBBELLHG>();

	private readonly List<JKJMBBELLHG> FACMNFJFJBI = new List<JKJMBBELLHG>();

	private ComScreenItemV2Assist JKIOEAEGBAP;

	private MDMJDHJHNHF OCAJLKFLGHK;

	private FBKOAPDFICO ADDKIFNONCJ;

	private void DBAJCGGFNIK()
	{
		NAAAPOHFHMB.Clear();
		List<EOICOPLMKAL> list = Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK();
		if (list == null)
		{
			return;
		}
		foreach (EOICOPLMKAL item3 in list)
		{
			ulong fJLPDJOIEAI = Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.FMMHLGLPKKM;
			GBFPBLJIDCP eJCDDLFFGEH = Singleton<JGOFFJBHLNJ>.Instance.NINMODLMPCJ(item3.OMPKIALFHKL);
			JKJMBBELLHG item = new JKJMBBELLHG(fJLPDJOIEAI, eJCDDLFFGEH);
			NAAAPOHFHMB.Add(item);
		}
		if (MMJNLDEKKJH)
		{
			EKLJLHLAIFM eKLJLHLAIFM = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ;
			if (eKLJLHLAIFM != null)
			{
				for (int i = 0; i < eKLJLHLAIFM.LNCEEEKAGBJ(); i++)
				{
					NDHMMAOAIGH nDHMMAOAIGH = eKLJLHLAIFM.BFDCKDFPLCC(i);
					if (nDHMMAOAIGH.LDANMBHJFMP())
					{
						continue;
					}
					for (int j = 0; j < nDHMMAOAIGH.HKBCLHLLPBK(); j++)
					{
						JABKANNGELA jABKANNGELA = nDHMMAOAIGH.POAEDOKBCBL(j);
						if (jABKANNGELA.OMPKIALFHKL != 0)
						{
							ulong fJLPDJOIEAI2 = Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.FMMHLGLPKKM;
							EOICOPLMKAL eOICOPLMKAL = EOICOPLMKAL.HDKOLHJFODF(jABKANNGELA);
							JKJMBBELLHG item2 = new JKJMBBELLHG(fJLPDJOIEAI2, new GBFPBLJIDCP
							{
								BJHIGAPDGBP = eOICOPLMKAL.OMPKIALFHKL,
								GEHDGIPELJC = eOICOPLMKAL.LLAAIHEOMDD,
								CBLHHMLLKCE = eOICOPLMKAL.CBLHHMLLKCE,
								EIBILALLMAF = (uint)eOICOPLMKAL.EIBILALLMAF,
								OKKOOLHAJIJ = eOICOPLMKAL.BOHJCMEPBHO,
								BOFNDDFNGMD = (uint)(i + 1)
							});
							NAAAPOHFHMB.Add(item2);
						}
					}
				}
			}
		}
		LAJIMAHHHCI(NAAAPOHFHMB);
		JGEMGFBLDLH.NDHGHLJMJKB = NAAAPOHFHMB.Count;
		JGEMGFBLDLH.OOBMAFNFHCM();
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
		ADDKIFNONCJ = (FBKOAPDFICO)MMCIMBBDCPD.CEGOMBCLFEM;
		MDPHBEDHNFI.text = ADDKIFNONCJ.GOLAOIABNFD;
		MMJNLDEKKJH = ADDKIFNONCJ.NBKMGGKKBNE;
		EDFLCFMBFAG.Clear();
		EDFLCFMBFAG.AddRange(ADDKIFNONCJ.DOAHHBCLPIB);
		if (MMJNLDEKKJH)
		{
			PODAKKOBLHB = new List<uint>();
			PODAKKOBLHB.AddRange(ADDKIFNONCJ.BMOLOBPHIGK);
		}
		DBAJCGGFNIK();
		BFMLDBBMELJ();
		KLCEIJNCGIN();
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

	protected override void FALCDMCOLAO()
	{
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

	private List<int> AOHPEHALHMP()
	{
		List<int> list = new List<int>();
		for (int i = 0; i < EDFLCFMBFAG.Count; i++)
		{
			uint gLMHFKJLMDP = EDFLCFMBFAG.get_Item(i);
			uint mMCPMPPMPFD = ((PODAKKOBLHB != null) ? PODAKKOBLHB.get_Item(i) : 0u);
			list.Add(HIECJBJHNFP(gLMHFKJLMDP, mMCPMPPMPFD));
		}
		return list;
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

	private void LAJIMAHHHCI(List<JKJMBBELLHG> LAOCNDJGLHF)
	{
		List<JKJMBBELLHG> list = new List<JKJMBBELLHG>();
		for (int i = 0; i < EDFLCFMBFAG.Count; i++)
		{
			uint mFPHJPLKMOJ = EDFLCFMBFAG.get_Item(i);
			JKJMBBELLHG jKJMBBELLHG = null;
			for (int num = LAOCNDJGLHF.Count - 1; num >= 0; num--)
			{
				if (Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(LAOCNDJGLHF.get_Item(num).GPNEDNDNELJ) == Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(mFPHJPLKMOJ) && (PODAKKOBLHB == null || LAOCNDJGLHF.get_Item(num).BOFNDDFNGMD == PODAKKOBLHB.get_Item(i)))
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
		foreach (JKJMBBELLHG item in list)
		{
			LAOCNDJGLHF.Insert(0, item);
		}
	}

	private void KPALKOKPGMA(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < FACMNFJFJBI.Count && OIAPNLFMIFI.DMLAAAJAFLL is POHHMJFNEAD pOHHMJFNEAD)
		{
			JKJMBBELLHG gMNGLOIHKNN = FACMNFJFJBI.get_Item(JFDBEBMJNEE);
			pOHHMJFNEAD.CNOJEBGJKCK(gMNGLOIHKNN, HCICDJBBHHP.KIKEHDNOIMJ.Self);
			pOHHMJFNEAD.FCFAEDFKFJE(EDFLCFMBFAG, PODAKKOBLHB);
		}
	}

	public AMENCPODOPH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void NILIBLKNIGE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JANJCJEIHJC(HGIHBCLMEKB.get_Item(0));
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		ADDKIFNONCJ.PMOLGOKKBHD?.Invoke(EDFLCFMBFAG, PODAKKOBLHB);
		PMFPKGHKKNI(null);
	}

	private void HBGGAKNMBEP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(DKMPBDOFJNA.PGLIFEADPLM is JKJMBBELLHG jKJMBBELLHG))
		{
			return;
		}
		if (MMJNLDEKKJH)
		{
			bool flag = false;
			for (int i = 0; i < EDFLCFMBFAG.Count; i++)
			{
				if (EDFLCFMBFAG.get_Item(i) == jKJMBBELLHG.GPNEDNDNELJ && PODAKKOBLHB.get_Item(i) == jKJMBBELLHG.BOFNDDFNGMD)
				{
					EDFLCFMBFAG.RemoveAt(i);
					PODAKKOBLHB.RemoveAt(i);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				if (EDFLCFMBFAG.Count == ADDKIFNONCJ.DJPDPHPANEN)
				{
					EDFLCFMBFAG.RemoveAt(0);
					PODAKKOBLHB.RemoveAt(0);
				}
				EDFLCFMBFAG.Add(jKJMBBELLHG.GPNEDNDNELJ);
				PODAKKOBLHB.Add(jKJMBBELLHG.BOFNDDFNGMD);
			}
		}
		else if (EDFLCFMBFAG.Contains(jKJMBBELLHG.GPNEDNDNELJ))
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
		HKEMBJFPLKO();
	}

	private void HKEMBJFPLKO()
	{
		foreach (LoopGridViewItem item in JGEMGFBLDLH.MPMPDFCPKKC())
		{
			((POHHMJFNEAD)item.DMLAAAJAFLL).FCFAEDFKFJE(EDFLCFMBFAG, PODAKKOBLHB);
		}
	}

	private int HIECJBJHNFP(uint GLMHFKJLMDP, uint MMCPMPPMPFD)
	{
		for (int i = 0; i < FACMNFJFJBI.Count; i++)
		{
			JKJMBBELLHG jKJMBBELLHG = FACMNFJFJBI.get_Item(i);
			if (jKJMBBELLHG.GPNEDNDNELJ == GLMHFKJLMDP && jKJMBBELLHG.BOFNDDFNGMD == MMCPMPPMPFD)
			{
				return i;
			}
		}
		return -1;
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
			JKIOEAEGBAP.EEPHCCGGNCD(DNKBNPIIJHJ: true);
		}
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
			if (JKIOEAEGBAP.FNOOFEDENDP() is List<JKJMBBELLHG> collection)
			{
				FACMNFJFJBI.Clear();
				FACMNFJFJBI.AddRange(collection);
				JGEMGFBLDLH.NDHGHLJMJKB = FACMNFJFJBI.Count;
				JGEMGFBLDLH.OOBMAFNFHCM();
			}
		}
		HKEMBJFPLKO();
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
		EKLHLCICAGO.transform.parent.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
		JGEMGFBLDLH.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		JGEMGFBLDLH.NMPCLDOGAFD(LoopGridViewItem.DNEDBAFKGHA.Alpha);
		HCAMGOAMCBD.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		AHPKDCHMMLK.transform.parent.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		BLJOMMMLNOP.transform.parent.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		HBFPGLICPFN.transform.parent.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		PJELKAAHGML.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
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
		JGEMGFBLDLH.FFBODONHIOJ();
		PJELKAAHGML.gameObject.KLCJCELOAKB(JKIOEAEGBAP.FilterId == 0);
		OBOEPKHJEBJ.gameObject.KLCJCELOAKB(FACMNFJFJBI.Count == 0);
		ABDALNLHEPI.gameObject.KLCJCELOAKB(FACMNFJFJBI.Count == 0);
		HKEMBJFPLKO();
	}

	[CompilerGenerated]
	private void LIAMCIGPPPM()
	{
		MKIEGHHGOKO();
	}
}
