using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MJAPMIEPKHJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private const int ICMOOFDCDEP = 5;

	private List<CCFBLKCHDCA> KGDLBEPCJAH = new List<CCFBLKCHDCA>();

	private List<CCFBLKCHDCA> FBFAMHPOPON = new List<CCFBLKCHDCA>();

	private List<EOICOPLMKAL> DJLFGDPMBPO = new List<EOICOPLMKAL>();

	private List<long>[] CFJNONMOGME = new List<long>[2];

	private int[] OJIEBKKJMFI = new int[2];

	private List<CCFBLKCHDCA>[] JNOCBOEPFJH = new List<CCFBLKCHDCA>[2];

	private List<CCFBLKCHDCA>[] FGFAMCCEOCM = new List<CCFBLKCHDCA>[2];

	private int KCAMJEAFNJO;

	private uint JDEJBDBHDCH;

	private static readonly Color BHMFPMPPENB = new Color(0f, 1f, 0f, 1f);

	private static readonly Color MLALHPNPMHN = new Color(1f, 1f, 1f, 1f);

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild OIFCPKPCIFE;

	private ScrollListChild PGEHHMHBMOL;

	private ScrollListChild NJFDCNEAAFB;

	private Button ANHICGNPPAE;

	private ScrollListChild PPLGMJOAEMI;

	private Button GLJAFDOOAKA;

	private Image DFPEIJKODBM;

	private Image GENCJIICMOH;

	private GFButton OMBLGEKENFA;

	private Button HILCJOFGADC;

	private Button MLACPHGAGAB;

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		for (int i = 0; i < CFJNONMOGME.Length; i++)
		{
			CFJNONMOGME[i] = new List<long>();
			OJIEBKKJMFI[i] = 0;
			JNOCBOEPFJH[i] = new List<CCFBLKCHDCA>();
			FGFAMCCEOCM[i] = new List<CCFBLKCHDCA>();
		}
		KGDLBEPCJAH.Clear();
		FBFAMHPOPON.Clear();
		IDPLBNHBINH();
		BKGOEAHLNJL();
		AGFAGCHLBPB(0);
	}

	private void NCGLFEFHADL(int JFDBEBMJNEE)
	{
		OJIEBKKJMFI[KCAMJEAFNJO] = JFDBEBMJNEE + 1;
		IFKIDIDPAIG();
		LKFIOKGGOHF();
	}

	private int FKELEJMFBCK(long GLMHFKJLMDP)
	{
		for (int i = 0; i < CFJNONMOGME.Length; i++)
		{
			if (CFJNONMOGME[i].Contains(GLMHFKJLMDP))
			{
				return i;
			}
		}
		return -1;
	}

	private void EBKHBDLNBLG()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIUniteGMChooseGunDialog, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
	}

	private void IFKIDIDPAIG()
	{
		int num = OJIEBKKJMFI[KCAMJEAFNJO];
		for (int i = 0; i < FBFAMHPOPON.Count; i++)
		{
			FBFAMHPOPON.get_Item(i).OHAIOICGFAL(i + 1 == num);
		}
	}

	private void DENJBMBEOFB()
	{
		for (int i = 0; i < KGDLBEPCJAH.Count; i++)
		{
			KGDLBEPCJAH.get_Item(i).OHAIOICGFAL(FKELEJMFBCK(DJLFGDPMBPO.get_Item(i).IHCHOJFOAAJ) >= 0);
		}
	}

	private void DBIGIGFGCIF()
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL(2f);
		if (CFJNONMOGME[0].Count == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL("第一组未上阵人形");
			return;
		}
		if (CFJNONMOGME[1].Count == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL("第二组未上阵人形");
			return;
		}
		FJCGPAFIHFP dataById = LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(JDEJBDBHDCH);
		if (dataById == null)
		{
			return;
		}
		IILCJCLDEJN iILCJCLDEJN = null;
		for (int i = 0; i < dataById.PFDFBLLGMIF.Count; i++)
		{
			IILCJCLDEJN dataById2 = LKPKEOCIFAI.DJHHOPIHPFD.GetDataById(dataById.PFDFBLLGMIF[i]);
			if (dataById2 != null && dataById2.ANPOOLOPBPL)
			{
				iILCJCLDEJN = dataById2;
				break;
			}
		}
		if (iILCJCLDEJN == null)
		{
			return;
		}
		HNOIJIAPLAD dataById3 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(iILCJCLDEJN.MKFKIGOPDGB);
		Dictionary<int, uint> eAKGILDPCCG = new Dictionary<int, uint>();
		Dictionary<int, uint> fDIGLCMGIJK = new Dictionary<int, uint>();
		LIAAFGPNAIC(iILCJCLDEJN, dataById, eAKGILDPCCG, fDIGLCMGIJK);
		List<List<uint>> list = new List<List<uint>>();
		for (int j = 0; j < CFJNONMOGME.Length; j++)
		{
			List<uint> list2 = new List<uint>();
			for (int k = 0; k < CFJNONMOGME[j].Count; k++)
			{
				list2.Add((uint)CFJNONMOGME[j].get_Item(k));
			}
			list.Add(list2);
		}
		List<int> list3 = new List<int>();
		for (int l = 0; l < CFJNONMOGME.Length; l++)
		{
			list3.Add(OJIEBKKJMFI[l]);
		}
		NKLBABKMABP.PDNHDPKADLI(eAKGILDPCCG, dataById3, JDEJBDBHDCH, 0, iILCJCLDEJN, fDIGLCMGIJK, list3, list);
		EBKHBDLNBLG();
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIUniteGMDialog, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGameCommandDialog, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
	}

	public MJAPMIEPKHJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		JDEJBDBHDCH = Convert.ToUInt32(BLBAOLKJKLI.CEGOMBCLFEM);
	}

	private void BKAOENDIDNE()
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL(2f);
			for (int i = 0; i < CFJNONMOGME.Length; i++)
			{
				CFJNONMOGME[i].Clear();
				OJIEBKKJMFI[i] = 0;
			}
			DENJBMBEOFB();
			IFKIDIDPAIG();
			CMOMCBJOHJB();
			LKFIOKGGOHF();
		}
	}

	private void AGFAGCHLBPB(int JFDBEBMJNEE)
	{
		KCAMJEAFNJO = JFDBEBMJNEE;
		ANHICGNPPAE.interactable = JFDBEBMJNEE != 0;
		GLJAFDOOAKA.interactable = JFDBEBMJNEE != 1;
		DFPEIJKODBM.color = ((JFDBEBMJNEE == 0) ? BHMFPMPPENB : MLALHPNPMHN);
		GENCJIICMOH.color = ((JFDBEBMJNEE == 1) ? BHMFPMPPENB : MLALHPNPMHN);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void IDPLBNHBINH()
	{
		DJLFGDPMBPO = Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK();
		for (int i = 0; i < DJLFGDPMBPO.Count; i++)
		{
			CCFBLKCHDCA cCFBLKCHDCA = new CCFBLKCHDCA(OIFCPKPCIFE.GHHMGPGKEBD());
			cCFBLKCHDCA.KENHJPCCCJB((uint)DJLFGDPMBPO.get_Item(i).IHCHOJFOAAJ, i, KDKDJPOEDCA);
			KGDLBEPCJAH.Add(cCFBLKCHDCA);
		}
	}

	private void LKFIOKGGOHF()
	{
		for (int i = 0; i < CFJNONMOGME.Length; i++)
		{
			ScrollListChild scrollListChild = ((i == 0) ? NJFDCNEAAFB : PPLGMJOAEMI);
			List<CCFBLKCHDCA> list = FGFAMCCEOCM[i];
			if (OJIEBKKJMFI[i] <= 0)
			{
				for (int num = list.Count - 1; num >= 0; num--)
				{
					scrollListChild.HPHCNHJIOMP(list.get_Item(num).IIOABMACGMK);
					list.RemoveAt(num);
				}
			}
			else
			{
				if (list.Count == 0)
				{
					list.Add(new CCFBLKCHDCA(scrollListChild.JBJILGPFMHJ()));
				}
				list.get_Item(0).NBMKMHAALLP(OJIEBKKJMFI[i], -1, null);
			}
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void JICGFLOGGDG()
	{
		AGFAGCHLBPB(0);
	}

	private void PIKAIABNGCI(AGBKCNCFBLL DCLLAGDHOLF, int BECGCGLLFNG, List<uint> PMPPFGODPKA, Dictionary<int, uint> LAHPDIGELNM)
	{
		if (DCLLAGDHOLF == null)
		{
			return;
		}
		for (int i = 0; i < DCLLAGDHOLF.OBADNIKPGMD.Count; i++)
		{
			if (PMPPFGODPKA.Contains(DCLLAGDHOLF.OBADNIKPGMD[i]))
			{
				LAHPDIGELNM.set_Item(BECGCGLLFNG, DCLLAGDHOLF.OBADNIKPGMD[i]);
			}
		}
	}

	private void BKGOEAHLNJL()
	{
		RepeatedField<ALFOOBAFOFO> gDGPGPFDLCE = Singleton<CHBCOICEBKF>.Instance.GDGPGPFDLCE;
		for (int i = 0; i < gDGPGPFDLCE.Count; i++)
		{
			int jONOLPJOCKG = i + 1;
			CCFBLKCHDCA cCFBLKCHDCA = new CCFBLKCHDCA(PGEHHMHBMOL.GHHMGPGKEBD());
			cCFBLKCHDCA.NBMKMHAALLP(jONOLPJOCKG, i, NCGLFEFHADL);
			FBFAMHPOPON.Add(cCFBLKCHDCA);
		}
	}

	private void CIFLGGOBMJO()
	{
		AGFAGCHLBPB(1);
	}

	private void LIAAFGPNAIC(IILCJCLDEJN GIFBOJLAMLE, FJCGPAFIHFP AMMIMNMLBLG, Dictionary<int, uint> EAKGILDPCCG, Dictionary<int, uint> FDIGLCMGIJK)
	{
		uint pAPNJOHELJJ = ((GIFBOJLAMLE.DBDMHNGGMGH != 0) ? GIFBOJLAMLE.DBDMHNGGMGH : GIFBOJLAMLE.MKFKIGOPDGB);
		string text = PlayerPrefs.GetString(DKNCFCHACPG.OKNHPBLDMFL(JDEJBDBHDCH, GIFBOJLAMLE.MKFKIGOPDGB), "");
		string text2 = PlayerPrefs.GetString(DKNCFCHACPG.OKNHPBLDMFL(JDEJBDBHDCH, pAPNJOHELJJ), "");
		List<uint> pMPPFGODPKA = ((text.Length > 0) ? (from s in text.Split('#')
			select uint.Parse(s)).ToList() : new List<uint>());
		List<uint> pMPPFGODPKA2 = ((text2.Length > 0) ? (from s in text2.Split('#')
			select uint.Parse(s)).ToList() : new List<uint>());
		for (int num = 0; num < AMMIMNMLBLG.IKAOMALKKKF.Count; num++)
		{
			PIKAIABNGCI(LKPKEOCIFAI.BGDNBADELOB.GetDataById(AMMIMNMLBLG.IKAOMALKKKF[num]), num, pMPPFGODPKA, EAKGILDPCCG);
		}
		for (int num2 = 0; num2 < AMMIMNMLBLG.FBAPPMJNHPI.Count; num2++)
		{
			PIKAIABNGCI(LKPKEOCIFAI.BGDNBADELOB.GetDataById(AMMIMNMLBLG.FBAPPMJNHPI[num2]), num2, pMPPFGODPKA2, FDIGLCMGIJK);
		}
	}

	private void FNPEFJKOMKG(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL(2f);
			EBKHBDLNBLG();
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OIFCPKPCIFE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GunContent");
		PGEHHMHBMOL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_SupportContent");
		NJFDCNEAAFB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_One");
		ANHICGNPPAE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ButtonOne");
		PPLGMJOAEMI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Two");
		GLJAFDOOAKA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ButtonTwo");
		DFPEIJKODBM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_One");
		GENCJIICMOH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Two");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Back");
		HILCJOFGADC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Reset");
		MLACPHGAGAB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Sure");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = FNPEFJKOMKG;
		HILCJOFGADC.onClick.AddListener(BKAOENDIDNE);
		MLACPHGAGAB.onClick.AddListener(DBIGIGFGCIF);
		ANHICGNPPAE.onClick.AddListener(JICGFLOGGDG);
		GLJAFDOOAKA.onClick.AddListener(CIFLGGOBMJO);
	}

	private void KDKDJPOEDCA(int JFDBEBMJNEE)
	{
		long num = DJLFGDPMBPO.get_Item(JFDBEBMJNEE).IHCHOJFOAAJ;
		int num2 = FKELEJMFBCK(num);
		List<long> list = CFJNONMOGME[KCAMJEAFNJO];
		if (num2 == KCAMJEAFNJO)
		{
			list.Remove(num);
		}
		else
		{
			if (list.Count >= 5)
			{
				PDOCNHDPILG.DLPJCGHFIBL("已达到最大上阵人数");
				return;
			}
			if (num2 >= 0)
			{
				CFJNONMOGME[num2].Remove(num);
			}
			list.Add(num);
		}
		DENJBMBEOFB();
		CMOMCBJOHJB();
	}

	private void CMOMCBJOHJB()
	{
		for (int i = 0; i < CFJNONMOGME.Length; i++)
		{
			ScrollListChild scrollListChild = ((i == 0) ? NJFDCNEAAFB : PPLGMJOAEMI);
			List<CCFBLKCHDCA> list = JNOCBOEPFJH[i];
			for (int num = list.Count - 1; num >= CFJNONMOGME[i].Count; num--)
			{
				scrollListChild.HPHCNHJIOMP(list.get_Item(num).IIOABMACGMK);
				list.RemoveAt(num);
			}
			for (int j = list.Count; j < CFJNONMOGME[i].Count; j++)
			{
				CCFBLKCHDCA item = new CCFBLKCHDCA(scrollListChild.JBJILGPFMHJ());
				list.Add(item);
			}
			for (int k = 0; k < list.Count; k++)
			{
				list.get_Item(k).KENHJPCCCJB((uint)CFJNONMOGME[i].get_Item(k), -1, null);
			}
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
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
}
