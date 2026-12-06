using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JLCHKJHMOFH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class LGKONEGNDLF
	{
		public uint itemId;

		internal bool PKDJMFLBFCF(HNPPFPGFFLC t)
		{
			return t.HFECNFHCGGM == (int)itemId;
		}

		public LGKONEGNDLF()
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
	}

	private List<GFDHNEMDHEP> NKHBPFLGMDF = new List<GFDHNEMDHEP>();

	private List<GFDHNEMDHEP> KPDIMNECGCP = new List<GFDHNEMDHEP>();

	private List<IFJNEPDJCDO> FDFCFNEHBIL = new List<IFJNEPDJCDO>();

	private List<PMACELNCFEH> PJBOHFOEPPA = new List<PMACELNCFEH>();

	private List<ODCPCCFKEHB> NLDLKNPNMEL = new List<ODCPCCFKEHB>();

	private List<ODCPCCFKEHB> ICDMMLOBFFI = new List<ODCPCCFKEHB>();

	private List<ODCPCCFKEHB> BOBBNFELFCK = new List<ODCPCCFKEHB>();

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform KDNLOHNPLBJ;

	private RectTransform NJGNJABMCBC;

	private RectTransform HMFCJOEIOIM;

	private Text DCLHIBHKHKB;

	private Text EHJJHDDOCPM;

	private Text OHNPNPGEJAH;

	private GFButton FEPJJAOFMLJ;

	private GFButton BFDBMABGMFB;

	private Animator IIELBLPBLKC;

	private Animator ECOIADBEELI;

	private Animator KHHIAHEADBK;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild OAMFBLPDCOF;

	private ScrollListChild CHKACNEFCOL;

	private ScrollListChild EAENLPKCAOP;

	private ScrollListChild NELODOOOEKD;

	private ScrollListChild BGKPDMLOMLM;

	private RectTransform JNPAAFHCKHA;

	private RectTransform KGAPKPOEFLN;

	private Button DLGIJCBELIG;

	private Button PFGAJCDENDG;

	private Text EOIALOAHDKN;

	private Text PKFKHBDEMNG;

	private AMONOMMLEJI PPKCPCNMHNA => Singleton<MHJIIPMGNOD>.Instance.LABKOPFMKLN;

	public JLCHKJHMOFH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void FMGKFHCONNH()
	{
		List<HNPPFPGFFLC> list = new List<HNPPFPGFFLC>();
		for (int num = (int)PPKCPCNMHNA.BNMOFKOHMOO; num >= 1; num--)
		{
			HOEEDENLMHN dataById = LKPKEOCIFAI.JHLNAJNPAEG.GetDataById(PPKCPCNMHNA.LDEGPPKONFJ * 1000 + num, ignoreEmpty: true);
			if (dataById != null)
			{
				foreach (KeyValuePair<uint, uint> item in dataById.LCMNOPGILLF)
				{
					HOHIFCAPLGA(list, item.Key, item.Value);
				}
			}
		}
		list = list.OrderByDescending((HNPPFPGFFLC item) =>
		{
			//IL_000c: Invalid comparison between Unknown and I4
			if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0011: Stack underflow*/ < 917253662)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0016: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			return (byte)/*Error near IL_0017: Stack underflow*/ != 0;
		}).ThenByDescending((HNPPFPGFFLC item) => HOMJKCMHFCE.OMFPOKKFHHO(item.HFECNFHCGGM).IILPPJKCLIO).ToList();
		foreach (HNPPFPGFFLC item2 in list)
		{
			ODCPCCFKEHB oDCPCCFKEHB = new ODCPCCFKEHB(EAENLPKCAOP.GHHMGPGKEBD());
			oDCPCCFKEHB.PKBKGFGNFBL((uint)item2.HFECNFHCGGM, item2.MBDABOECGJH);
			bool iDJOLHPECMD = HOMJKCMHFCE.OMFPOKKFHHO((uint)item2.HFECNFHCGGM).PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode() || HOMJKCMHFCE.OMFPOKKFHHO((uint)item2.HFECNFHCGGM).PAPJDGEPNMB == LGKMAACCKOO.EsGiftpick.GetHashCode();
			oDCPCCFKEHB.EMEKLHGJJBL(iDJOLHPECMD);
			NLDLKNPNMEL.Add(oDCPCCFKEHB);
		}
		foreach (NFDIPPMGKBL item3 in HOMJKCMHFCE.JGMJGFMGHIE((int)PPKCPCNMHNA.BJHIGAPDGBP))
		{
			if (item3.LDEGPPKONFJ == 1 || item3.DHHFGFLMJFF == 0)
			{
				continue;
			}
			foreach (KeyValuePair<uint, uint> item4 in item3.CICBJAGANKJ)
			{
				ODCPCCFKEHB oDCPCCFKEHB2 = new ODCPCCFKEHB(NELODOOOEKD.GHHMGPGKEBD());
				oDCPCCFKEHB2.PKBKGFGNFBL(item4.Key, (int)item4.Value);
				if ((long)HOMJKCMHFCE.OMFPOKKFHHO(item4.Key).PAPJDGEPNMB == 40)
				{
					oDCPCCFKEHB2.DAFEIGDONAF(IDJOLHPECMD: false);
				}
				ICDMMLOBFFI.Add(oDCPCCFKEHB2);
			}
		}
		foreach (HNPPFPGFFLC item5 in list)
		{
			ODCPCCFKEHB oDCPCCFKEHB3 = new ODCPCCFKEHB(BGKPDMLOMLM.GHHMGPGKEBD());
			oDCPCCFKEHB3.PKBKGFGNFBL((uint)item5.HFECNFHCGGM, item5.MBDABOECGJH);
			bool iDJOLHPECMD2 = HOMJKCMHFCE.OMFPOKKFHHO((uint)item5.HFECNFHCGGM).PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode() || HOMJKCMHFCE.OMFPOKKFHHO((uint)item5.HFECNFHCGGM).PAPJDGEPNMB == LGKMAACCKOO.EsGiftpick.GetHashCode();
			oDCPCCFKEHB3.EMEKLHGJJBL(iDJOLHPECMD2);
			BOBBNFELFCK.Add(oDCPCCFKEHB3);
		}
	}

	private string GPMOCDIGFDN()
	{
		HOEEDENLMHN dataById = LKPKEOCIFAI.JHLNAJNPAEG.GetDataById(PPKCPCNMHNA.LDEGPPKONFJ * 1000 + PPKCPCNMHNA.DAFFLHBBLIM, ignoreEmpty: true);
		if (dataById == null || dataById.LCMNOPGILLF.Count == 0)
		{
			return string.Empty;
		}
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(dataById.LCMNOPGILLF.Keys.First(), GCKPICGHAPN: true);
		if (oIJFLKHENML == null)
		{
			return string.Empty;
		}
		return oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE;
	}

	private void HABCOHILCNP(GameObject PJIBLJBPEAO)
	{
		Singleton<MHJIIPMGNOD>.Instance.NAHJAFNGBDI(INCOCGJCMFI.AdvanceTwo, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				IBEHLMFIKAB();
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(() =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(1183u, null);
					Singleton<MessageSystemEx>.Instance.SendMessage(1184u, null);
					OBBAHOMKLNP();
				}));
			}
		});
	}

	private void MHOJDANDDEK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		IBEHLMFIKAB();
	}

	[CompilerGenerated]
	private void CAINDEOENAD(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			IBEHLMFIKAB();
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.7f, (object obj) =>
			{
				/*Error: ldloca 42 (out-of-bounds)*/;
				/*Error near IL_0002: Unknown opcode: 0xAA*/;
			});
			OBBAHOMKLNP();
			Singleton<MessageSystemEx>.Instance.SendMessage(1183u, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(1184u, null);
		}
	}

	[CompilerGenerated]
	private void INDGHFBMFDC(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			IBEHLMFIKAB();
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(() =>
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1183u, null);
				Singleton<MessageSystemEx>.Instance.SendMessage(1184u, null);
				OBBAHOMKLNP();
			}));
		}
	}

	private void MEPAEHKIFGG(GameObject PJIBLJBPEAO)
	{
		uint num = FHLLEGEPJNH(LELONPLLBGJ());
		if (num != 0)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESWeaponShowPanel, new PIGPPHFINBI.IJJAMIPBLDF
			{
				JCLIANGLPBP = num
			});
		}
	}

	protected override void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1183u, MHOJDANDDEK);
		IOAAEEIDOJJ(NLDLKNPNMEL);
		IOAAEEIDOJJ(ICDMMLOBFFI);
		IOAAEEIDOJJ(BOBBNFELFCK);
		Singleton<MessageSystemEx>.Instance.SendMessage(1158u, null);
		base.FALCDMCOLAO();
	}

	protected override void ALOHINJCNFG()
	{
		//IL_0004: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		if ((float)/*Error near IL_0006: Stack underflow*/ > ((float[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xC4*/;
	}

	[CompilerGenerated]
	private void AHLMLOEPMFF()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1183u, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(1184u, null);
		OBBAHOMKLNP();
	}

	private uint LELONPLLBGJ()
	{
		if (PPKCPCNMHNA == null)
		{
			return 0u;
		}
		HOEEDENLMHN dataById = LKPKEOCIFAI.JHLNAJNPAEG.GetDataById(PPKCPCNMHNA.LDEGPPKONFJ * 1000 + PPKCPCNMHNA.DAFFLHBBLIM, ignoreEmpty: true);
		if (dataById == null)
		{
			return 0u;
		}
		if (dataById.FJAKANCAHKB?.OMLJOLDNBOE != null && dataById.FJAKANCAHKB.OMLJOLDNBOE.Count > 0)
		{
			return dataById.FJAKANCAHKB.OMLJOLDNBOE[0];
		}
		if (dataById.LCMNOPGILLF.Count == 0)
		{
			return 0u;
		}
		return dataById.LCMNOPGILLF.Keys.First();
	}

	private void IOAAEEIDOJJ(List<ODCPCCFKEHB> JPFCMHEDDEJ)
	{
		//Discarded unreachable code: IL_0007, IL_000d, IL_0010, IL_001d, IL_0024, IL_004b
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_0022: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	protected override void HEKGDJBHLCE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and F8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0006: Stack underflow*/ > ((double[])/*Error near IL_0004: Stack underflow*/)[checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/)])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xC4*/;
	}

	private void AHAAANFKJGJ()
	{
		for (int i = 0; i < NKHBPFLGMDF.Count; i++)
		{
			IFJNEPDJCDO iFJNEPDJCDO;
			if (i < FDFCFNEHBIL.Count)
			{
				iFJNEPDJCDO = FDFCFNEHBIL.get_Item(i);
			}
			else
			{
				iFJNEPDJCDO = new IFJNEPDJCDO(OAMFBLPDCOF.GHHMGPGKEBD());
				FDFCFNEHBIL.Add(iFJNEPDJCDO);
			}
			iFJNEPDJCDO.PKBKGFGNFBL(NKHBPFLGMDF.get_Item(i));
		}
		for (int j = 0; j < KPDIMNECGCP.Count; j++)
		{
			PMACELNCFEH pMACELNCFEH;
			if (j < PJBOHFOEPPA.Count)
			{
				pMACELNCFEH = PJBOHFOEPPA.get_Item(j);
			}
			else
			{
				pMACELNCFEH = new PMACELNCFEH(CHKACNEFCOL.GHHMGPGKEBD());
				PJBOHFOEPPA.Add(pMACELNCFEH);
			}
			pMACELNCFEH.PKBKGFGNFBL(KPDIMNECGCP.get_Item(j));
		}
	}

	private void NPDGGNGLOJM(GameObject PJIBLJBPEAO)
	{
		Singleton<MHJIIPMGNOD>.Instance.NAHJAFNGBDI(INCOCGJCMFI.AdvanceOne, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				IBEHLMFIKAB();
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.7f, (object obj) =>
				{
					/*Error: ldloca 42 (out-of-bounds)*/;
					/*Error near IL_0002: Unknown opcode: 0xAA*/;
				});
				OBBAHOMKLNP();
				Singleton<MessageSystemEx>.Instance.SendMessage(1183u, null);
				Singleton<MessageSystemEx>.Instance.SendMessage(1184u, null);
			}
		});
	}

	private new void OBBAHOMKLNP()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void HHCFHJJGPMA()
	{
		if (PPKCPCNMHNA == null)
		{
			return;
		}
		IIELBLPBLKC.SetTrigger("FadeIn");
		PKFKHBDEMNG.text = GPMOCDIGFDN();
		EOIALOAHDKN.text = PPKCPCNMHNA.LOFOELMBDBM.EFBNCCHMFCE;
		INCOCGJCMFI iNCOCGJCMFI = Singleton<MHJIIPMGNOD>.Instance.LJBPFMHEAEN;
		IBEHLMFIKAB();
		if (iNCOCGJCMFI == INCOCGJCMFI.Base || iNCOCGJCMFI == INCOCGJCMFI.None)
		{
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(PPKCPCNMHNA.CABDPFHGBFC);
			if (lDLDDKKCPLH != null)
			{
				EHJJHDDOCPM.text = lDLDDKKCPLH.EBPAKPNIJJE();
			}
		}
		LDLDDKKCPLH lDLDDKKCPLH2 = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE((iNCOCGJCMFI == INCOCGJCMFI.AdvanceOne) ? PPKCPCNMHNA.LLDEJBHFFOD : PPKCPCNMHNA.EFLLBMCNNLC);
		if (lDLDDKKCPLH2 != null)
		{
			OHNPNPGEJAH.text = lDLDDKKCPLH2.NPAELKKBLIA();
		}
		AHAAANFKJGJ();
		FMGKFHCONNH();
	}

	private void GEODFLMPBKA()
	{
		string[] array = Singleton<MHJIIPMGNOD>.Instance.LABKOPFMKLN.KEPMCHGAHIE.Split(';');
		uint[] array2 = array[0].Split(',').Select(uint.Parse).ToArray();
		uint[] array3 = array[1].Split(',').Select(uint.Parse).ToArray();
		for (int i = 0; i < array2.Length; i++)
		{
			NKHBPFLGMDF.Add(new GFDHNEMDHEP
			{
				LHDBHFGNLEJ = OHPJJGCICCD.TextDes,
				MOMEFAKPFBL = array2[i]
			});
		}
		for (int j = 0; j < array3.Length; j++)
		{
			bool bHGPMKAELMK = j >= array2.Length;
			KPDIMNECGCP.Add(new GFDHNEMDHEP
			{
				LHDBHFGNLEJ = OHPJJGCICCD.TextDes,
				MOMEFAKPFBL = array3[j],
				BHGPMKAELMK = bHGPMKAELMK
			});
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GEODFLMPBKA();
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = (GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(FEPJJAOFMLJ).onClick = NPDGGNGLOJM;
		MHCKECCEIAH.DCCGIKDBLPO(BFDBMABGMFB).onClick = HABCOHILCNP;
		MHCKECCEIAH.DCCGIKDBLPO(DLGIJCBELIG).onClick = MEPAEHKIFGG;
		MHCKECCEIAH.DCCGIKDBLPO(PFGAJCDENDG).onClick = JPBIGFJDHIF;
		Singleton<MessageSystemEx>.Instance.AddListener(1183u, MHOJDANDDEK);
		HHCFHJJGPMA();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KDNLOHNPLBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnCostBuy");
		NJGNJABMCBC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnCostBuy1");
		HMFCJOEIOIM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Mask");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EHJJHDDOCPM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum");
		OHNPNPGEJAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum1");
		FEPJJAOFMLJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnCostBuy");
		BFDBMABGMFB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnCostBuy1");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		ECOIADBEELI = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_BtnCostBuy");
		KHHIAHEADBK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_BtnCostBuy1");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		OAMFBLPDCOF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mNormalInfoList");
		CHKACNEFCOL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mPromateList");
		EAENLPKCAOP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mNormalReward");
		NELODOOOEKD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mPromateReward1");
		BGKPDMLOMLM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mPromateReward2");
		JNPAAFHCKHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bought1");
		KGAPKPOEFLN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bought2");
		DLGIJCBELIG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Details");
		PFGAJCDENDG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Video");
		EOIALOAHDKN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Season");
		PKFKHBDEMNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_1");
	}

	private static uint FHLLEGEPJNH(uint KOKKEMABOMA)
	{
		if (KOKKEMABOMA == 0)
		{
			return 0u;
		}
		MKMOGDHAEGO dataById = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(KOKKEMABOMA, ignoreEmpty: true);
		if (dataById != null)
		{
			return dataById.IHCHOJFOAAJ;
		}
		LKPKEOCIFAI.HOPDEKKEICI.ForcePreLoadAll();
		List<MKMOGDHAEGO> list = LKPKEOCIFAI.HOPDEKKEICI.GetList();
		if (list == null)
		{
			return 0u;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) != null && list.get_Item(i).FABHGKBLCDP == KOKKEMABOMA)
			{
				return list.get_Item(i).IHCHOJFOAAJ;
			}
		}
		return 0u;
	}

	private void JPBIGFJDHIF(GameObject PJIBLJBPEAO)
	{
		uint num = FHLLEGEPJNH(LELONPLLBGJ());
		if (num != 0)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESHandbookKillEffectVideoDialog, new CAMJOBJEOLF.BGPIPNMKCNC
			{
				JCLIANGLPBP = num
			});
		}
	}

	[CompilerGenerated]
	private void GLDBONHCHJN(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void HOHIFCAPLGA(List<HNPPFPGFFLC> JPFCMHEDDEJ, uint KOKKEMABOMA, uint KKNJLNOCKJM)
	{
		LGKONEGNDLF CS_0024_003C_003E8__locals3 = new LGKONEGNDLF();
		CS_0024_003C_003E8__locals3.itemId = KOKKEMABOMA;
		HNPPFPGFFLC hNPPFPGFFLC = JPFCMHEDDEJ.Find((HNPPFPGFFLC t) => t.HFECNFHCGGM == (int)CS_0024_003C_003E8__locals3.itemId);
		if (hNPPFPGFFLC != null)
		{
			hNPPFPGFFLC.MBDABOECGJH += (int)KKNJLNOCKJM;
			return;
		}
		JPFCMHEDDEJ.Add(new HNPPFPGFFLC
		{
			HFECNFHCGGM = (int)CS_0024_003C_003E8__locals3.itemId,
			MBDABOECGJH = (int)KKNJLNOCKJM
		});
	}

	private void IBEHLMFIKAB()
	{
		INCOCGJCMFI iNCOCGJCMFI = Singleton<MHJIIPMGNOD>.Instance.LJBPFMHEAEN;
		KDNLOHNPLBJ.KJKHOEOBEPE(iNCOCGJCMFI == INCOCGJCMFI.Base || iNCOCGJCMFI == INCOCGJCMFI.None);
		JNPAAFHCKHA.KJKHOEOBEPE(iNCOCGJCMFI == INCOCGJCMFI.AdvanceOne || iNCOCGJCMFI == INCOCGJCMFI.AdvanceTwo);
		NJGNJABMCBC.KJKHOEOBEPE(iNCOCGJCMFI != INCOCGJCMFI.AdvanceTwo);
		KGAPKPOEFLN.KJKHOEOBEPE(iNCOCGJCMFI == INCOCGJCMFI.AdvanceTwo);
	}
}
