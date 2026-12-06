using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OHGEOGIJLDN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	internal sealed class HJIEICNHOEG
	{
		public readonly string GOLAOIABNFD;

		public readonly IList<JCENIBEDNEP> JPLODENBLEN;

		public readonly int PNOOLPOHLFB;

		public readonly int AFNCEFPEJHB;

		public HJIEICNHOEG(string FGEANDDHBBM, IList<JCENIBEDNEP> HGIHBCLMEKB, int MOBGPOBABKP, int OACCAEBLNGM)
		{
			GOLAOIABNFD = FGEANDDHBBM;
			JPLODENBLEN = HGIHBCLMEKB;
			PNOOLPOHLFB = ((!HHHHELFLIGF(MOBGPOBABKP)) ? 1 : MOBGPOBABKP);
			AFNCEFPEJHB = OACCAEBLNGM;
		}
	}

	[CompilerGenerated]
	private sealed class PLMIGIECCHG
	{
		public int param;

		public OHGEOGIJLDN _003C_003E4__this;

		public PLMIGIECCHG()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void JOPPMAAJAAG()
		{
			_003C_003E4__this.HNFDMIENHJF(param);
		}
	}

	[CompilerGenerated]
	private sealed class EINAJIEKBCI
	{
		public PCLOBKKPDMP row;

		public OHGEOGIJLDN _003C_003E4__this;

		public EINAJIEKBCI()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void HJKDNBMBIPO()
		{
			_003C_003E4__this.DLHPFCCJGKE(row);
		}
	}

	private static readonly int[] KELKADJPMOA = new int[2] { 1, 2 };

	private static readonly int[] EHIHDIFMJBE = new int[3] { 4, 5, 6 };

	private HJIEICNHOEG LOCOPFKAMLB;

	private List<JCENIBEDNEP> DNIEOPDCEAF;

	private int GAAELADNMLP;

	private int ECIHDEJFOJG;

	private readonly HashSet<int> MHLPNNGEJAP = new HashSet<int>();

	private readonly List<KEJABEAJKLM> BAPNHEDHKAH = new List<KEJABEAJKLM>();

	private DMKADGNKAHF IKDAPCMDKBB;

	private global::APPOJILLOII<int, int, int> HMNMPCOADIA;

	private bool NMPADCNOIIK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform DDKJEHBNIIB;

	private Animator KNLOEPNJDIK;

	private RectTransform DHHDLIMMEOJ;

	private Text MDPHBEDHNFI;

	private Text FJEAONFIMDO;

	private ScrollListChild AEBJHLDGDGB;

	private ScrollListChild HIFOHANFJCD;

	private ScrollRect OLIIPDMBPGG;

	private AutoScrollFade FEOMNIIFBHP;

	private Button GDAFPBPJKPG;

	private Button DFKHKPJCBEP;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		DHHDLIMMEOJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dialog");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		FJEAONFIMDO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_None");
		AEBJHLDGDGB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TabRoot");
		HIFOHANFJCD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_AttributeContent");
		OLIIPDMBPGG = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_AttributeList");
		FEOMNIIFBHP = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mAni_ScrollFade");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
	}

	private static bool HHHHELFLIGF(int BLBAOLKJKLI)
	{
		return PBBHPMGGMMH.JFFOOEIMHPH(BLBAOLKJKLI);
	}

	private void AJADEGGCNOK()
	{
		if (GDAFPBPJKPG != null)
		{
			GDAFPBPJKPG.onClick.RemoveListener(OBBAHOMKLNP);
		}
		if (DFKHKPJCBEP != null)
		{
			DFKHKPJCBEP.onClick.RemoveListener(OBBAHOMKLNP);
		}
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PEFEECLIDJG();
		PKBKGFGNFBL(MMCIMBBDCPD.CEGOMBCLFEM as HJIEICNHOEG);
		PPJDPJGPGIO();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (NMPADCNOIIK && LOCOPFKAMLB != null)
		{
			NMPADCNOIIK = false;
			for (int i = 0; i < BAPNHEDHKAH.Count; i++)
			{
				BAPNHEDHKAH.get_Item(i).AJAJGCBMDGJ();
			}
		}
	}

	private void FLEJFJGKAGE(RectTransform IEELGIJIDAL)
	{
		ScrollRect oLIIPDMBPGG = OLIIPDMBPGG;
		RectTransform rectTransform = oLIIPDMBPGG?.content;
		RectTransform rectTransform2 = oLIIPDMBPGG?.viewport;
		if (!(IEELGIJIDAL == null) && !(rectTransform == null) && !(rectTransform2 == null))
		{
			Canvas.ForceUpdateCanvases();
			LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
			Canvas.ForceUpdateCanvases();
			Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(rectTransform2, rectTransform);
			Bounds bounds2 = RectTransformUtility.CalculateRelativeRectTransformBounds(rectTransform2, IEELGIJIDAL);
			float num = bounds.size.y - rectTransform2.rect.height;
			if (num <= 0f)
			{
				oLIIPDMBPGG.verticalNormalizedPosition = 1f;
				return;
			}
			float num2 = bounds.max.y - bounds2.max.y;
			oLIIPDMBPGG.StopMovement();
			oLIIPDMBPGG.verticalNormalizedPosition = Mathf.Clamp01(1f - num2 / num);
		}
	}

	private bool HNAADJAOCGA(int BLBAOLKJKLI, int IMMJDDPMPDO)
	{
		JCENIBEDNEP jCENIBEDNEP = CLFKLDPMKCE(BLBAOLKJKLI);
		if (jCENIBEDNEP == null)
		{
			return false;
		}
		for (int i = 0; i < jCENIBEDNEP.LBPOADKAFHA.Count; i++)
		{
			if (jCENIBEDNEP.LBPOADKAFHA.get_Item(i).EEIHHPDOLBF == IMMJDDPMPDO)
			{
				return true;
			}
		}
		return false;
	}

	private void DBBPPHOCLEC(bool DMPECDGMLNL)
	{
		BAPNHEDHKAH.Clear();
		HIFOHANFJCD?.PNIJEOPHBEE();
		JCENIBEDNEP jCENIBEDNEP = CLFKLDPMKCE(GAAELADNMLP);
		bool flag = jCENIBEDNEP != null && jCENIBEDNEP.LBPOADKAFHA.Count > 0;
		FJEAONFIMDO.KJKHOEOBEPE(!flag);
		if (!flag)
		{
			return;
		}
		RectTransform rectTransform = null;
		for (int i = 0; i < jCENIBEDNEP.LBPOADKAFHA.Count; i++)
		{
			EINAJIEKBCI CS_0024_003C_003E8__locals11 = new EINAJIEKBCI();
			CS_0024_003C_003E8__locals11._003C_003E4__this = this;
			CS_0024_003C_003E8__locals11.row = jCENIBEDNEP.LBPOADKAFHA.get_Item(i);
			bool flag2 = MHLPNNGEJAP.Contains(CS_0024_003C_003E8__locals11.row.EEIHHPDOLBF);
			KEJABEAJKLM kEJABEAJKLM = new KEJABEAJKLM(BEJKHOPMDPE());
			BAPNHEDHKAH.Add(kEJABEAJKLM);
			kEJABEAJKLM.PKBKGFGNFBL(CS_0024_003C_003E8__locals11.row, flag2, IPIAOBFFPPP: false, () =>
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.DLHPFCCJGKE(CS_0024_003C_003E8__locals11.row);
			});
			if (ECIHDEJFOJG != 0 && CS_0024_003C_003E8__locals11.row.EEIHHPDOLBF == ECIHDEJFOJG)
			{
				rectTransform = kEJABEAJKLM.IIOABMACGMK as RectTransform;
			}
			if (!flag2)
			{
				kEJABEAJKLM.JGDLJNCCNHI();
				continue;
			}
			kEJABEAJKLM.CHHNILKHJAH();
			List<PCLOBKKPDMP> list = new List<PCLOBKKPDMP>();
			for (int num = 0; num < CS_0024_003C_003E8__locals11.row.LFGKKNMKONL.Count; num++)
			{
				PCLOBKKPDMP pCLOBKKPDMP = CS_0024_003C_003E8__locals11.row.LFGKKNMKONL.get_Item(num);
				if (pCLOBKKPDMP != null && pCLOBKKPDMP.DAMAFFHJCHG == 2 && pCLOBKKPDMP.DDFILLABJKL == CS_0024_003C_003E8__locals11.row.DDFILLABJKL && pCLOBKKPDMP.CIMJNDGGMHA == CS_0024_003C_003E8__locals11.row.EEIHHPDOLBF)
				{
					list.Add(pCLOBKKPDMP);
				}
			}
			kEJABEAJKLM.JFOPNOFFOEA(list);
		}
		if (DMPECDGMLNL && OLIIPDMBPGG != null)
		{
			if (rectTransform != null)
			{
				FLEJFJGKAGE(rectTransform);
				ECIHDEJFOJG = 0;
			}
			else
			{
				OLIIPDMBPGG.verticalNormalizedPosition = 1f;
			}
		}
	}

	private static List<JCENIBEDNEP> NJOIBAPIPIO(IList<JCENIBEDNEP> IMJEPJKHLDA)
	{
		List<JCENIBEDNEP> list = PBBHPMGGMMH.NCNJMPAJEPD();
		if (IMJEPJKHLDA == null)
		{
			return list;
		}
		for (int i = 0; i < IMJEPJKHLDA.Count; i++)
		{
			JCENIBEDNEP jCENIBEDNEP = IMJEPJKHLDA.get_Item(i);
			if (jCENIBEDNEP == null || !HHHHELFLIGF(jCENIBEDNEP.DDFILLABJKL))
			{
				continue;
			}
			JCENIBEDNEP jCENIBEDNEP2 = PBBHPMGGMMH.HKMKEJCKHDH(list, jCENIBEDNEP.DDFILLABJKL);
			if (jCENIBEDNEP2 == null)
			{
				continue;
			}
			List<PCLOBKKPDMP> lBPOADKAFHA = jCENIBEDNEP2.LBPOADKAFHA;
			for (int j = 0; j < jCENIBEDNEP.LBPOADKAFHA.Count; j++)
			{
				PCLOBKKPDMP pCLOBKKPDMP = jCENIBEDNEP.LBPOADKAFHA.get_Item(j);
				if (pCLOBKKPDMP != null && pCLOBKKPDMP.DAMAFFHJCHG == 1 && pCLOBKKPDMP.DDFILLABJKL == jCENIBEDNEP.DDFILLABJKL)
				{
					lBPOADKAFHA.Add(KBOGCIDGIAH(pCLOBKKPDMP));
				}
			}
		}
		return list;
	}

	internal void BFGDLCJNHGK(HJIEICNHOEG BLBAOLKJKLI)
	{
		PKBKGFGNFBL(BLBAOLKJKLI);
	}

	private void PPJDPJGPGIO()
	{
		PMNDGJJMIOH pMNDGJJMIOH = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK;
		pMNDGJJMIOH?.JFCDJJLOEBD.BKLNOBHICGJ(MMOONCONMHG);
		BGACFHCLAHH(pMNDGJJMIOH?.AGKLHECLKBL?.MFIOGNJJLCB);
	}

	private static PCLOBKKPDMP KBOGCIDGIAH(PCLOBKKPDMP IMJEPJKHLDA)
	{
		PCLOBKKPDMP pCLOBKKPDMP = new PCLOBKKPDMP
		{
			EEIHHPDOLBF = IMJEPJKHLDA.EEIHHPDOLBF,
			KDJCJGALJNF = IMJEPJKHLDA.KDJCJGALJNF,
			DDFILLABJKL = IMJEPJKHLDA.DDFILLABJKL,
			DAMAFFHJCHG = IMJEPJKHLDA.DAMAFFHJCHG,
			CIMJNDGGMHA = IMJEPJKHLDA.CIMJNDGGMHA,
			BHPCKKBDJKE = IMJEPJKHLDA.BHPCKKBDJKE,
			KCPECHFCGDA = IMJEPJKHLDA.KCPECHFCGDA,
			CBKAMNBKFLA = IMJEPJKHLDA.CBKAMNBKFLA,
			PDLJODGBIBL = IMJEPJKHLDA.PDLJODGBIBL
		};
		pCLOBKKPDMP.OANCLJDIAAL.AddRange(IMJEPJKHLDA.OANCLJDIAAL);
		for (int i = 0; i < IMJEPJKHLDA.LFGKKNMKONL.Count; i++)
		{
			PCLOBKKPDMP pCLOBKKPDMP2 = IMJEPJKHLDA.LFGKKNMKONL.get_Item(i);
			if (pCLOBKKPDMP2 != null)
			{
				pCLOBKKPDMP.LFGKKNMKONL.Add(KBOGCIDGIAH(pCLOBKKPDMP2));
			}
		}
		return pCLOBKKPDMP;
	}

	private Transform EKNAFAHKAEO()
	{
		return AEBJHLDGDGB?.DADLGCOOECC();
	}

	private void MMOONCONMHG(NOIBENINIII LHNLBNABPBD)
	{
		BGACFHCLAHH(LHNLBNABPBD?.MFIOGNJJLCB);
		NMPADCNOIIK = true;
	}

	private void PKBKGFGNFBL(HJIEICNHOEG BLBAOLKJKLI)
	{
		LOCOPFKAMLB = BLBAOLKJKLI ?? new HJIEICNHOEG(string.Empty, null, 1, 0);
		DNIEOPDCEAF = NJOIBAPIPIO(LOCOPFKAMLB.JPLODENBLEN);
		GAAELADNMLP = LOCOPFKAMLB.PNOOLPOHLFB;
		ECIHDEJFOJG = LOCOPFKAMLB.AFNCEFPEJHB;
		MHLPNNGEJAP.Clear();
		if (LOCOPFKAMLB.AFNCEFPEJHB != 0 && HNAADJAOCGA(GAAELADNMLP, LOCOPFKAMLB.AFNCEFPEJHB))
		{
			MHLPNNGEJAP.Add(LOCOPFKAMLB.AFNCEFPEJHB);
		}
		CPJBEGADIPP(DMPECDGMLNL: true);
	}

	public OHGEOGIJLDN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void NLFDBCKOOKC()
	{
		(DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK)?.JFCDJJLOEBD.MODICEEOPPK(MMOONCONMHG);
		BGACFHCLAHH(null);
	}

	private void PAPMHCHKBKD()
	{
		BAPNHEDHKAH.Clear();
		NMPADCNOIIK = false;
		AEBJHLDGDGB?.PNIJEOPHBEE();
		HIFOHANFJCD?.PNIJEOPHBEE();
		MHLPNNGEJAP.Clear();
		GAAELADNMLP = 0;
		ECIHDEJFOJG = 0;
		DNIEOPDCEAF = null;
		LOCOPFKAMLB = null;
	}

	private void DLHPFCCJGKE(PCLOBKKPDMP MBGNAOPMGKG)
	{
		if (MBGNAOPMGKG != null && MBGNAOPMGKG.DAMAFFHJCHG == 1)
		{
			if (!MHLPNNGEJAP.Contains(MBGNAOPMGKG.EEIHHPDOLBF))
			{
				MHLPNNGEJAP.Clear();
				MHLPNNGEJAP.Add(MBGNAOPMGKG.EEIHHPDOLBF);
			}
			else
			{
				MHLPNNGEJAP.Clear();
			}
			DBBPPHOCLEC(DMPECDGMLNL: false);
		}
	}

	private void HNFDMIENHJF(int BLBAOLKJKLI)
	{
		if (BLBAOLKJKLI != GAAELADNMLP && HHHHELFLIGF(BLBAOLKJKLI))
		{
			GAAELADNMLP = BLBAOLKJKLI;
			MHLPNNGEJAP.Clear();
			AGJAEHJDOFL();
			DBBPPHOCLEC(DMPECDGMLNL: true);
		}
	}

	private JCENIBEDNEP CLFKLDPMKCE(int BLBAOLKJKLI)
	{
		return PBBHPMGGMMH.HKMKEJCKHDH(DNIEOPDCEAF, BLBAOLKJKLI);
	}

	protected override void FALCDMCOLAO()
	{
		AJADEGGCNOK();
		NLFDBCKOOKC();
		PAPMHCHKBKD();
		base.FALCDMCOLAO();
	}

	private void KIGKEFLCNAH(int LALKNDJHFJA, int JOCLPKEJGPM, int AEPJJGGOCLM)
	{
		NMPADCNOIIK = true;
	}

	private void AGJAEHJDOFL()
	{
		AEBJHLDGDGB?.PNIJEOPHBEE();
		int[] array = ((GAAELADNMLP <= 2) ? KELKADJPMOA : EHIHDIFMJBE);
		for (int i = 0; i < array.Length; i++)
		{
			PLMIGIECCHG CS_0024_003C_003E8__locals7 = new PLMIGIECCHG();
			CS_0024_003C_003E8__locals7._003C_003E4__this = this;
			CS_0024_003C_003E8__locals7.param = array[i];
			JCENIBEDNEP jCENIBEDNEP = CLFKLDPMKCE(CS_0024_003C_003E8__locals7.param);
			CMNHMNIDFIB cMNHMNIDFIB = new CMNHMNIDFIB(EKNAFAHKAEO());
			cMNHMNIDFIB.PKBKGFGNFBL(jCENIBEDNEP.MOLMKCBPIAH, CS_0024_003C_003E8__locals7.param == GAAELADNMLP, () =>
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.HNFDMIENHJF(CS_0024_003C_003E8__locals7.param);
			});
			cMNHMNIDFIB.OCJHPGDFPFE(CS_0024_003C_003E8__locals7.param == GAAELADNMLP);
			cMNHMNIDFIB.KCKMOHCANIL(i != array.Length - 1);
		}
	}

	private Transform BEJKHOPMDPE()
	{
		return HIFOHANFJCD?.DADLGCOOECC();
	}

	private void BGACFHCLAHH(DMKADGNKAHF CMLFFOLCHBA)
	{
		if (IKDAPCMDKBB != CMLFFOLCHBA)
		{
			if (HMNMPCOADIA == null)
			{
				HMNMPCOADIA = KIGKEFLCNAH;
			}
			IKDAPCMDKBB?.NHHMLMMACDK(HMNMPCOADIA);
			IKDAPCMDKBB = CMLFFOLCHBA;
			IKDAPCMDKBB?.MODJBIPIJDB(HMNMPCOADIA);
		}
	}

	private void CPJBEGADIPP(bool DMPECDGMLNL)
	{
		AGJAEHJDOFL();
		DBBPPHOCLEC(DMPECDGMLNL);
	}

	private void PEFEECLIDJG()
	{
		_ = GDAFPBPJKPG != null;
		if (DFKHKPJCBEP != null)
		{
			DFKHKPJCBEP.onClick.AddListener(OBBAHOMKLNP);
		}
		KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, OBBAHOMKLNP);
	}
}
