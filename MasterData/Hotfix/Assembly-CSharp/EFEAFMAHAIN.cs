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

public class EFEAFMAHAIN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class OFMEJNLIEHO
	{
		public readonly IEnumerable<uint> DOAHHBCLPIB;

		public readonly Action<IList<uint>> PMOLGOKKBHD;

		public readonly uint DJPDPHPANEN;

		public readonly string GOLAOIABNFD;

		public bool FDADIKLAIHG;

		public Action HCPHHBEOLJF;

		public OFMEJNLIEHO(IEnumerable<uint> KHCIOABMCFN, Action<IList<uint>> HIDGCKCDFHO, uint LFLGEPEDAAH, string FGEANDDHBBM)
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

	private RectTransform JJGICLFADDA;

	private readonly List<uint> EDFLCFMBFAG = new List<uint>();

	private readonly List<HFCKPIMEEOP> HGIHBCLMEKB = new List<HFCKPIMEEOP>();

	private readonly List<JKJMBBELLHG> NAAAPOHFHMB = new List<JKJMBBELLHG>();

	private List<JKJMBBELLHG> FACMNFJFJBI = new List<JKJMBBELLHG>();

	private ComScreenItemV2Assist JKIOEAEGBAP;

	private MDMJDHJHNHF OCAJLKFLGHK;

	private OFMEJNLIEHO ADDKIFNONCJ;

	private void KPALKOKPGMA(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < FACMNFJFJBI.Count && OIAPNLFMIFI.DMLAAAJAFLL is POHHMJFNEAD pOHHMJFNEAD)
		{
			JKJMBBELLHG gMNGLOIHKNN = FACMNFJFJBI.get_Item(JFDBEBMJNEE);
			pOHHMJFNEAD.CNOJEBGJKCK(gMNGLOIHKNN, HCICDJBBHHP.KIKEHDNOIMJ.Self, !ADDKIFNONCJ.FDADIKLAIHG, !ADDKIFNONCJ.FDADIKLAIHG, ADDKIFNONCJ.FDADIKLAIHG);
			if (ADDKIFNONCJ.FDADIKLAIHG)
			{
				pOHHMJFNEAD.BEICJPMPHEF();
			}
			if (EDFLCFMBFAG.Count > 0)
			{
				pOHHMJFNEAD.ELKDAMFGNAN(EDFLCFMBFAG.get_Item(0));
				pOHHMJFNEAD.ONCOFKDIFLG(EDFLCFMBFAG.get_Item(0));
			}
		}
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
		if (JKIOEAEGBAP != null)
		{
			JKIOEAEGBAP.ELJBEGGFCNM(new List<JKJMBBELLHG>(FACMNFJFJBI));
			FACMNFJFJBI = JKIOEAEGBAP.FNOOFEDENDP() as List<JKJMBBELLHG>;
		}
		LAJIMAHHHCI(FACMNFJFJBI);
		JGEMGFBLDLH.NDHGHLJMJKB = FACMNFJFJBI.Count;
		JGEMGFBLDLH.OOBMAFNFHCM();
		HKEMBJFPLKO();
	}

	private void HBGGAKNMBEP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(DKMPBDOFJNA.PGLIFEADPLM is JKJMBBELLHG jKJMBBELLHG))
		{
			return;
		}
		List<int> collection = AOHPEHALHMP();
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
		List<int> list = AOHPEHALHMP();
		list.AddRange(collection);
		foreach (int item in list)
		{
			JGEMGFBLDLH.OOBMAFNFHCM(item);
		}
		HKEMBJFPLKO();
	}

	[CompilerGenerated]
	private void KOMMOBICJMO()
	{
		MKIEGHHGOKO();
	}

	public EFEAFMAHAIN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void NILIBLKNIGE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JANJCJEIHJC(HGIHBCLMEKB.get_Item(0));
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
		ADDKIFNONCJ.HCPHHBEOLJF?.Invoke();
		Singleton<MessageSystemEx>.Instance.RemoveListener(211000u, HBGGAKNMBEP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(211004u, NILIBLKNIGE);
		base.MHEEICBDOEE();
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
		JJGICLFADDA = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_GrpInfo");
		EKLHLCICAGO.transform.parent.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
		JGEMGFBLDLH.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		JGEMGFBLDLH.NMPCLDOGAFD(LoopGridViewItem.DNEDBAFKGHA.Alpha);
		HCAMGOAMCBD.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		AHPKDCHMMLK.transform.parent.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		BLJOMMMLNOP.transform.parent.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		HBFPGLICPFN.transform.parent.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		PJELKAAHGML.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		JJGICLFADDA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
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
		ADDKIFNONCJ = (OFMEJNLIEHO)MMCIMBBDCPD.CEGOMBCLFEM;
		MDPHBEDHNFI.text = ADDKIFNONCJ.GOLAOIABNFD;
		EDFLCFMBFAG.Clear();
		EDFLCFMBFAG.AddRange(ADDKIFNONCJ.DOAHHBCLPIB);
		DBAJCGGFNIK();
		BFMLDBBMELJ();
		KLCEIJNCGIN();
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

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		ADDKIFNONCJ.PMOLGOKKBHD?.Invoke(EDFLCFMBFAG);
		if (!ADDKIFNONCJ.FDADIKLAIHG || EDFLCFMBFAG.Count > 0)
		{
			PMFPKGHKKNI(null);
		}
	}

	private void HKEMBJFPLKO()
	{
		foreach (LoopGridViewItem item in JGEMGFBLDLH.MPMPDFCPKKC())
		{
			POHHMJFNEAD pOHHMJFNEAD = (POHHMJFNEAD)item.DMLAAAJAFLL;
			if (EDFLCFMBFAG.Count > 0)
			{
				pOHHMJFNEAD.ELKDAMFGNAN(EDFLCFMBFAG.get_Item(0));
				pOHHMJFNEAD.ONCOFKDIFLG(EDFLCFMBFAG.get_Item(0));
			}
		}
	}

	private void DBAJCGGFNIK()
	{
		NAAAPOHFHMB.Clear();
		List<EOICOPLMKAL> list = Singleton<JPNCPBHPNLA>.Instance.AIHNOHMJAKL;
		if (ADDKIFNONCJ.FDADIKLAIHG)
		{
			list = Singleton<JPNCPBHPNLA>.Instance.JCCCFGDBOPE();
		}
		if (list == null)
		{
			return;
		}
		foreach (EOICOPLMKAL item2 in list)
		{
			ulong fJLPDJOIEAI = Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.FMMHLGLPKKM;
			GBFPBLJIDCP eJCDDLFFGEH = Singleton<JGOFFJBHLNJ>.Instance.NINMODLMPCJ(item2.OMPKIALFHKL);
			JKJMBBELLHG item = new JKJMBBELLHG(fJLPDJOIEAI, eJCDDLFFGEH);
			NAAAPOHFHMB.Add(item);
		}
		LAJIMAHHHCI(NAAAPOHFHMB);
	}

	private void KLCEIJNCGIN()
	{
		if (!(JKIOEAEGBAP != null))
		{
			JKIOEAEGBAP = Singleton<NNHAJKKJGGJ>.Instance.JKHPCDEFFDK(KKNFAEHGLGF.gameObject, NAAAPOHFHMB, () =>
			{
				MKIEGHHGOKO();
			}, null, MJFOEKIIKNI: true, ADDKIFNONCJ.FDADIKLAIHG);
			JKIOEAEGBAP.IsMultipleChoice = true;
			JKIOEAEGBAP.EEPHCCGGNCD(DNKBNPIIJHJ: true);
			FACMNFJFJBI = JKIOEAEGBAP.FNOOFEDENDP() as List<JKJMBBELLHG>;
			LAJIMAHHHCI(FACMNFJFJBI);
			JGEMGFBLDLH.NDHGHLJMJKB = FACMNFJFJBI.Count;
			JGEMGFBLDLH.OOBMAFNFHCM();
			HKEMBJFPLKO();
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
		JGEMGFBLDLH.FFBODONHIOJ();
		PJELKAAHGML.gameObject.KLCJCELOAKB(JKIOEAEGBAP.FilterId == 0);
		OBOEPKHJEBJ.gameObject.KLCJCELOAKB(FACMNFJFJBI.Count == 0);
		ABDALNLHEPI.gameObject.KLCJCELOAKB(FACMNFJFJBI.Count == 0);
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
}
