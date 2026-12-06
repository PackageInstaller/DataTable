using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NMKKINMABNA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class GHAPHCHDFIL
	{
		public List<HGJAIPKPBEM.OLIENHCBJBB> LDLNLDKLPCA = new List<HGJAIPKPBEM.OLIENHCBJBB>();

		private int FDBJJOFKMNE(HGJAIPKPBEM.OLIENHCBJBB MDANKFBCFDK, HGJAIPKPBEM.OLIENHCBJBB KOKKONFAHHP)
		{
			if (MDANKFBCFDK.KCCMFLEKIJF && !KOKKONFAHHP.KCCMFLEKIJF)
			{
				return -1;
			}
			if (!MDANKFBCFDK.KCCMFLEKIJF && KOKKONFAHHP.KCCMFLEKIJF)
			{
				return 1;
			}
			if (MDANKFBCFDK.BBLMCHADOPG && !KOKKONFAHHP.BBLMCHADOPG)
			{
				return -1;
			}
			if (!MDANKFBCFDK.BBLMCHADOPG && KOKKONFAHHP.BBLMCHADOPG)
			{
				return 1;
			}
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(MDANKFBCFDK.HFECNFHCGGM);
			OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(KOKKONFAHHP.HFECNFHCGGM);
			if (oIJFLKHENML.LLHOLOLDGHL != oIJFLKHENML2.LLHOLOLDGHL)
			{
				return oIJFLKHENML2.LLHOLOLDGHL - oIJFLKHENML.LLHOLOLDGHL;
			}
			if (MDANKFBCFDK.HFECNFHCGGM != KOKKONFAHHP.HFECNFHCGGM)
			{
				return (int)(MDANKFBCFDK.HFECNFHCGGM - KOKKONFAHHP.HFECNFHCGGM);
			}
			return (int)(KOKKONFAHHP.MBDABOECGJH - MDANKFBCFDK.MBDABOECGJH);
		}

		public void ALGJBGPHFEA()
		{
			LDLNLDKLPCA.Sort(FDBJJOFKMNE);
		}
	}

	private GHAPHCHDFIL GCEMMBPAAFA;

	private readonly Dictionary<LoopGridViewItem, HGJAIPKPBEM> OCHDGIGNBGP = new Dictionary<LoopGridViewItem, HGJAIPKPBEM>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private SuperGridScrollerController NJFPIEDOHLM;

	public void PKBKGFGNFBL(GHAPHCHDFIL DMLAAAJAFLL)
	{
		GCEMMBPAAFA = DMLAAAJAFLL ?? new GHAPHCHDFIL();
		if (EBPOFLJGDIC != null)
		{
			IPPHGLHMOEI();
		}
	}

	public static int KICPMCEONIJ(uint DONIJOKCEHD, uint CGPGLOBFACN)
	{
		return Singleton<MHJIIPMGNOD>.Instance.OAEMLGFKEAM(CGPGLOBFACN, DONIJOKCEHD);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void IPPHGLHMOEI()
	{
		NJFPIEDOHLM.NDHGHLJMJKB = GCEMMBPAAFA.LDLNLDKLPCA?.Count ?? 0;
		NJFPIEDOHLM.JDMHGECDCBO();
		NJFPIEDOHLM.ACJOBJIEFBO();
		NJFPIEDOHLM.CHCCOMGOCDF();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		NJFPIEDOHLM.FNDPOPNPFMI = HONDOEGBPHO;
		NJFPIEDOHLM.PLPAJEHLGFB = CGDACLBDJLC;
		PKBKGFGNFBL(GCEMMBPAAFA ?? (MMCIMBBDCPD.CEGOMBCLFEM as GHAPHCHDFIL));
	}

	protected override void FALCDMCOLAO()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = null;
		NJFPIEDOHLM.FNDPOPNPFMI = null;
		NJFPIEDOHLM.PLPAJEHLGFB = null;
		NJFPIEDOHLM.NDHGHLJMJKB = 0;
		foreach (HGJAIPKPBEM value in OCHDGIGNBGP.Values)
		{
			value.MHEEICBDOEE();
		}
		OCHDGIGNBGP.Clear();
		GCEMMBPAAFA = null;
		EBPOFLJGDIC = null;
		base.FALCDMCOLAO();
	}

	public static void PGGIPMNNIKI(uint MBHNJNEEPFA, uint CGPGLOBFACN)
	{
		LNBLFBJABLJ dataById = LKPKEOCIFAI.CAEPONNBGLL.GetDataById(MBHNJNEEPFA, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		float num = 1000f;
		uint num2 = dataById.NAOIPMOPGKO;
		GHAPHCHDFIL gHAPHCHDFIL = new GHAPHCHDFIL();
		float num3 = num - (float)num2;
		float num4 = 0f;
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		foreach (KeyValuePair<uint, uint> item2 in dataById.NNOIDBNBAEH)
		{
			uint key = item2.Key;
			uint num5 = item2.Value;
			if (dataById.CHKEHNEJAJE.TryGetValue(key, out var value) && value <= KICPMCEONIJ(key, CGPGLOBFACN))
			{
				num5 = 0u;
			}
			num4 += (float)num5;
			dictionary.Add(key, num5);
		}
		float num6 = num3 / num;
		foreach (KeyValuePair<uint, uint> item3 in dictionary)
		{
			uint key2 = item3.Key;
			uint value2 = item3.Value;
			int pOHLODEHOIE = -1;
			if (dataById.CHKEHNEJAJE.TryGetValue(key2, out var value3))
			{
				pOHLODEHOIE = Mathf.Max((int)value3 - KICPMCEONIJ(key2, CGPGLOBFACN), 0);
			}
			bool bBLMCHADOPG = key2 == dataById.ABEPOMDLFGA;
			float num7 = (float)value2 / num4 * num6;
			(float ProbabilityCount, List<DNGPEKOHODC.CEENKLFNPAL> DropParams) tuple = DNGPEKOHODC.BMAJJCPKOII(key2);
			var (num8, _) = tuple;
			foreach (DNGPEKOHODC.CEENKLFNPAL item4 in tuple.DropParams)
			{
				uint hFECNFHCGGM = item4.HFECNFHCGGM;
				uint mBDABOECGJH = item4.MBDABOECGJH;
				uint kJEOKHODGJG = item4.KJEOKHODGJG;
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(hFECNFHCGGM);
				if (oIJFLKHENML != null)
				{
					string text = $"{oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE} x{mBDABOECGJH}";
					string text2 = OGHFECDKBND.GLDLEFOBBIM(oIJFLKHENML.LLHOLOLDGHL);
					text = "<color=#" + text2 + ">" + text + "</color>";
					float pDEEOEDOEGA = ((num8 == 0f) ? 0f : ((float)kJEOKHODGJG * num7 / num8));
					HGJAIPKPBEM.OLIENHCBJBB item = new HGJAIPKPBEM.OLIENHCBJBB
					{
						GPCAEFFCAME = APCFNMEIDEM.NKNPPPJIJLH(hFECNFHCGGM),
						MONDENOGMIL = text,
						KDCNGBEJKMJ = BDICEHBIJCD(pDEEOEDOEGA),
						KCCMFLEKIJF = true,
						BBLMCHADOPG = bBLMCHADOPG,
						HFECNFHCGGM = hFECNFHCGGM,
						MBDABOECGJH = mBDABOECGJH,
						POHLODEHOIE = pOHLODEHOIE
					};
					gHAPHCHDFIL.LDLNLDKLPCA.Add(item);
				}
			}
		}
		if (num2 != 0)
		{
			gHAPHCHDFIL.LDLNLDKLPCA.Add(new HGJAIPKPBEM.OLIENHCBJBB
			{
				KDCNGBEJKMJ = BDICEHBIJCD((float)num2 / num),
				KCCMFLEKIJF = false,
				BBLMCHADOPG = false,
				HFECNFHCGGM = 0u,
				MBDABOECGJH = 0u,
				POHLODEHOIE = -1
			});
		}
		gHAPHCHDFIL.ALGJBGPHFEA();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESLotteryProbabilityDialog, gHAPHCHDFIL);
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
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		NJFPIEDOHLM = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGrid_Items");
	}

	private static string BDICEHBIJCD(float PDEEOEDOEGA)
	{
		return (PDEEOEDOEGA * 100f).ToString("F2") + "%";
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public NMKKINMABNA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void HONDOEGBPHO(LoopGridViewItem HPPBJHDCLJE)
	{
		OCHDGIGNBGP.Add(HPPBJHDCLJE, new HGJAIPKPBEM(HPPBJHDCLJE.transform));
	}

	private void CGDACLBDJLC(int JFDBEBMJNEE, LoopGridViewItem HPPBJHDCLJE)
	{
		OCHDGIGNBGP.get_Item(HPPBJHDCLJE).PKBKGFGNFBL(GCEMMBPAAFA.LDLNLDKLPCA.get_Item(JFDBEBMJNEE));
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

	private void PMFPKGHKKNI(GameObject BPNAMLNEDMJ)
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
}
