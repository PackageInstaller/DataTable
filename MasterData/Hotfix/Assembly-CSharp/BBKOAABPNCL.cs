using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UI.UIGizmos.uHyperTextExtensions;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BBKOAABPNCL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class NEPFKNMLOHG
	{
		public PACDLCIAFCK JJMOIGJDDKD;

		public NEPFKNMLOHG()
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

	[CompilerGenerated]
	private sealed class CACDNKOJPNN
	{
		public Action callback;

		public CACDNKOJPNN()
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

		internal void IGNIDDJIIPF(long l)
		{
			callback?.Invoke();
		}
	}

	public const float GKJJEEGLABG = 0.5f;

	private PACDLCIAFCK HGCCOLKLDEG;

	private OKMDJIKCJDH HPGGDJDIBMF;

	private Color NIOIBPIOMLA = new Color(239f / 255f, 239f / 255f, 239f / 255f, 130f / 255f);

	private Color OIHBKPMDHOJ = new Color(1f, 94f / 255f, 65f / 255f, 1f);

	private List<GPJHPAMNCBP> BAPNHEDHKAH = new List<GPJHPAMNCBP>();

	private IDisposable HPHCFOOCNGN;

	private int CBAGBCEOLNO;

	private int FJCBFEIJFLN;

	private MapField<uint, uint> OCGOKFPFHIA = new MapField<uint, uint>();

	private MapField<uint, uint> BBPENKEBGBN = new MapField<uint, uint>();

	private int MNMNHHMGGHP;

	private bool FGLJOFODDNM;

	private bool NENOJGFPHBO;

	private MJHJCPICCOD OJCOAJFIPAD;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BNNDBLPMKPB;

	private Text ALECGJNLLNK;

	private Text DCLHIBHKHKB;

	private Text KGMMMCNIDNE;

	private Text MHMAIOOJJDF;

	private Text HJLIJCIHNEL;

	private Text LDIMAGLOLCN;

	private Text JPKIFHNOCDI;

	private GFButton KCALLPGJFFH;

	private GFButton FODLOMDHGDL;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button KCCCPHBKILA;

	private ScrollListChild NFEDMCDKLOO;

	private ScrollListChild KOAOKFEEHHA;

	private Text POLLHGLNHMB;

	private Image IGDLLOEKMBM;

	private Image OKPEIDJDKMK;

	private Image MFKJAPBBBAB;

	private RectTransform MJKGDNNHMPL;

	private Image GENNNAJLKEE;

	private RectTransform AINOGPCAFML;

	private RectTransform ENGIOHPDIIG;

	private UIRichText ANCPPAMDNAI;

	private Image NKJJAEKHBPJ;

	private RectTransform HIOPHBGNIJC;

	private ScrollListChild ECGBDKGILCI;

	private RectTransform FOLDOKCOMHP;

	private RectTransform LCJBOPKNICI;

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			OBBAHOMKLNP();
			if (HGCCOLKLDEG.KEEKFHNNPDB)
			{
				KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.NLHBNKALNLI(1803);
				if (mCCHHLJGDBF != null)
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrWeaponPartsPowerUpPanelV4);
				}
			}
		};
		ButtonEventTriggerListener.GMBACJEEACH(MKFMPMFFOLA.gameObject).onClick = (GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(KCALLPGJFFH.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			PFCBNILGKHM();
		};
		ButtonEventTriggerListener.GMBACJEEACH(FODLOMDHGDL.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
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
		};
		ButtonEventTriggerListener.GMBACJEEACH(KCCCPHBKILA.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			BBEPFDFEBOL();
		};
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public BBKOAABPNCL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		NEPFKNMLOHG nEPFKNMLOHG = BLBAOLKJKLI.CEGOMBCLFEM as NEPFKNMLOHG;
		HGCCOLKLDEG = nEPFKNMLOHG.JJMOIGJDDKD;
	}

	private void OLDDPPFABDO()
	{
		int childCount = KOAOKFEEHHA.transform.childCount;
		if (childCount > HGCCOLKLDEG.NPFPOGHDAFD.Count)
		{
			for (int num = childCount - 1; num >= HGCCOLKLDEG.NPFPOGHDAFD.Count; num--)
			{
				KOAOKFEEHHA.transform.GetChild(num).KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		BAPNHEDHKAH = new List<GPJHPAMNCBP>();
		CBAGBCEOLNO = 0;
		OCGOKFPFHIA = new MapField<uint, uint>();
		BBPENKEBGBN = new MapField<uint, uint>();
		for (int i = 0; i < HGCCOLKLDEG.NPFPOGHDAFD.Count; i++)
		{
			Transform transform = ((childCount <= i) ? KOAOKFEEHHA.GHHMGPGKEBD() : KOAOKFEEHHA.transform.GetChild(i));
			transform.KJKHOEOBEPE(JLDANEKNAAH: true);
			GPJHPAMNCBP gPJHPAMNCBP = new GPJHPAMNCBP(transform);
			PPBLPOHELCD pPBLPOHELCD = HGCCOLKLDEG.FILHAICHNNC.get_Item(i);
			gPJHPAMNCBP.PKBKGFGNFBL(HGCCOLKLDEG, (int)pPBLPOHELCD.OILEHOGJLKP, pPBLPOHELCD, HFFMPBOADJK);
			CBAGBCEOLNO += pPBLPOHELCD.GILGNJIDNGD + pPBLPOHELCD.EFPMHAMPMEB;
			BBPENKEBGBN.Add(pPBLPOHELCD.OILEHOGJLKP, (uint)(pPBLPOHELCD.GILGNJIDNGD + pPBLPOHELCD.EFPMHAMPMEB));
			BAPNHEDHKAH.Add(gPJHPAMNCBP);
		}
	}

	[CompilerGenerated]
	private void DKLJOPCFGAJ(int ONIFPOFFDEJ)
	{
		DLODMMBEMDK(NGADOECMJMP: true);
		if (ONIFPOFFDEJ == -1000001)
		{
			EFAIIPKDOGK();
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PCPANOLKFGF();
		AKPGDDINLKP();
		BCMGLEJMOKJ();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		HPHCFOOCNGN?.Dispose();
		HPHCFOOCNGN = null;
		foreach (GPJHPAMNCBP item in BAPNHEDHKAH)
		{
			item.ENGADFKMDHK();
		}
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

	private void JCAGGFOAOOJ(Action JJKNCOLEFOO)
	{
		CACDNKOJPNN CS_0024_003C_003E8__locals2 = new CACDNKOJPNN();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		HPHCFOOCNGN?.Dispose();
		HPHCFOOCNGN = Observable.Timer(TimeSpan.FromSeconds(0.5)).Subscribe((long l) =>
		{
			CS_0024_003C_003E8__locals2.callback?.Invoke();
		});
	}

	[CompilerGenerated]
	private void HHLKBHJIABC(GameObject PJIBLJBPEAO)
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

	private void BBEPFDFEBOL()
	{
		if (!FGLJOFODDNM || !NENOJGFPHBO)
		{
			PDOCNHDPILG.LMNJKPJOPIG(252007);
		}
		else if (FJCBFEIJFLN == 0)
		{
			PDOCNHDPILG.LMNJKPJOPIG(252008);
		}
		else if (HGCCOLKLDEG.AIDPJEAJFIO == 0)
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(252006), (object BPHHALPPCME) =>
			{
				EBBOFINCNMC();
			});
		}
		else
		{
			EBBOFINCNMC();
		}
	}

	[CompilerGenerated]
	private void HDDKOMGKFNB(GameObject PJIBLJBPEAO)
	{
		PFCBNILGKHM();
	}

	[CompilerGenerated]
	private void PNNLCFCEPLF(GameObject PJIBLJBPEAO)
	{
		BBEPFDFEBOL();
	}

	[CompilerGenerated]
	private void KKKABNGOMEJ()
	{
		DLODMMBEMDK(NGADOECMJMP: true);
	}

	private void LIBMGKDBOIK()
	{
		int num = FJCBFEIJFLN;
		if (num <= 0)
		{
			num = 1;
		}
		DHHMIOLJNMD dataById = LKPKEOCIFAI.PMDDLJCMICC.GetDataById(num + HGCCOLKLDEG.AIDPJEAJFIO);
		if (dataById == null)
		{
			return;
		}
		uint num2 = dataById.CDKOPCHEHOC.Keys.First();
		dataById.PJAAKFGAPCD.Keys.First();
		uint num3 = 0u;
		uint num4 = 0u;
		for (int i = (int)(HGCCOLKLDEG.AIDPJEAJFIO + 1); i <= num + HGCCOLKLDEG.AIDPJEAJFIO; i++)
		{
			DHHMIOLJNMD dataById2 = LKPKEOCIFAI.PMDDLJCMICC.GetDataById(i);
			if (dataById2 == null)
			{
				return;
			}
			num3 += dataById2.CDKOPCHEHOC.Values.First();
			num4 += dataById2.PJAAKFGAPCD.Values.First();
		}
		OJCOAJFIPAD.OEFDOBHINHI(num2, num, 0L, NNDHIEINDCA: true, DFCNLEAMKFG: true);
		int num5 = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(num2, MDNIILLFDAD: false, 0L);
		NENOJGFPHBO = num5 >= num;
		MNMNHHMGGHP = (int)num4;
		FGLJOFODDNM = BNGMAKOMKFF.PEOPPCIPEDO >= MNMNHHMGGHP;
		HJLIJCIHNEL.text = BNGMAKOMKFF.PEOPPCIPEDO.ToString();
		JPKIFHNOCDI.text = MNMNHHMGGHP.ToString();
		if (!FGLJOFODDNM)
		{
			HJLIJCIHNEL.color = OIHBKPMDHOJ;
		}
		else
		{
			HJLIJCIHNEL.color = NIOIBPIOMLA;
		}
	}

	private void EFAIIPKDOGK()
	{
		HPGGDJDIBMF.NEKENOLFAJM(HGCCOLKLDEG.OCPCPAPOHFG);
	}

	[CompilerGenerated]
	private void CDHMCOCAFPL(bool JNFINIOCLBP)
	{
		DLODMMBEMDK(NGADOECMJMP: false);
		if (JNFINIOCLBP == HGCCOLKLDEG.OCPCPAPOHFG)
		{
			return;
		}
		Singleton<IDIKFEAIMIJ>.Instance.PIEHBJDEJFE(HGCCOLKLDEG.IHCHOJFOAAJ, (int ONIFPOFFDEJ) =>
		{
			DLODMMBEMDK(NGADOECMJMP: true);
			if (ONIFPOFFDEJ == -1000001)
			{
				EFAIIPKDOGK();
			}
		});
	}

	private void AKPGDDINLKP()
	{
		Transform iIHMKDNGOAA = ((NFEDMCDKLOO.transform.childCount <= 0) ? NFEDMCDKLOO.GHHMGPGKEBD() : NFEDMCDKLOO.transform.GetChild(0));
		HPGGDJDIBMF = new OKMDJIKCJDH(iIHMKDNGOAA);
		EFAIIPKDOGK();
		HPGGDJDIBMF.KFEHMMKEJLO((bool JNFINIOCLBP) =>
		{
			DLODMMBEMDK(NGADOECMJMP: false);
			if (JNFINIOCLBP != HGCCOLKLDEG.OCPCPAPOHFG)
			{
				Singleton<IDIKFEAIMIJ>.Instance.PIEHBJDEJFE(HGCCOLKLDEG.IHCHOJFOAAJ, (int ONIFPOFFDEJ) =>
				{
					DLODMMBEMDK(NGADOECMJMP: true);
					if (ONIFPOFFDEJ == -1000001)
					{
						EFAIIPKDOGK();
					}
				});
			}
		});
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		PKBKGFGNFBL();
	}

	private void LHDKAFMINKC()
	{
		AINOGPCAFML.KJKHOEOBEPE(!HGCCOLKLDEG.KEEKFHNNPDB);
	}

	private void PKBKGFGNFBL()
	{
		IOAHPGBIFOF();
		HGCCOLKLDEG = Singleton<IDIKFEAIMIJ>.Instance.MHIEAHFDHOL(HGCCOLKLDEG.IHCHOJFOAAJ);
		LHDKAFMINKC();
		IMGHLAAAHKD();
		OLDDPPFABDO();
		MNBCNOONEKO mNBCNOONEKO = HGCCOLKLDEG.CDLJAPOLIKM;
		NKJJAEKHBPJ.KJKHOEOBEPE(mNBCNOONEKO != null);
		FOLDOKCOMHP.KJKHOEOBEPE(mNBCNOONEKO != null);
		if (mNBCNOONEKO != null)
		{
			PACDLCIAFCK.FAAAIHNJPFF(BNNDBLPMKPB, null, mNBCNOONEKO, HGCCOLKLDEG);
			NKJJAEKHBPJ.sprite = APCFNMEIDEM.FBMOGCADFJD(mNBCNOONEKO.HOLIGFLIEDK, LEMLBJJJKHP: false);
			string text = HGCCOLKLDEG.LNABHCKBNJK();
			ANCPPAMDNAI.text = text;
		}
		ALECGJNLLNK.text = "";
		DCLHIBHKHKB.text = HGCCOLKLDEG.LOFOELMBDBM;
		KGMMMCNIDNE.text = HGCCOLKLDEG.JPDDHGOBJKP.MOLMKCBPIAH.EFBNCCHMFCE;
		MHMAIOOJJDF.text = HGCCOLKLDEG.LOKLIAGOKCL;
		GENNNAJLKEE.sprite = APCFNMEIDEM.LEBANBDENFK(HGCCOLKLDEG.HJANMMINPGN);
		PACDLCIAFCK.EGPALPACCIF(OKPEIDJDKMK, HGCCOLKLDEG, JMPDKDGPGGJ: false);
		MFKJAPBBBAB.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)HGCCOLKLDEG.LLHOLOLDGHL, MFKJAPBBBAB.color.a);
		FJCBFEIJFLN = 0;
		LIBMGKDBOIK();
	}

	[CompilerGenerated]
	private void FNCFOIBOCHG(int ONIFPOFFDEJ)
	{
		DLODMMBEMDK(NGADOECMJMP: true);
		if (ONIFPOFFDEJ == -1000001)
		{
			DLODMMBEMDK(NGADOECMJMP: false);
			JCAGGFOAOOJ(() =>
			{
				DLODMMBEMDK(NGADOECMJMP: true);
			});
			PKBKGFGNFBL();
			if (HGCCOLKLDEG.ENMAPBCHELL)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrWeaponPartsPolarityPlusLimitedDialog, HGCCOLKLDEG);
			}
			HGCCOLKLDEG.ANHBOOFBFNA(null);
		}
	}

	[CompilerGenerated]
	private void AFLNALJIAAE(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		if (HGCCOLKLDEG.KEEKFHNNPDB)
		{
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.NLHBNKALNLI(1803);
			if (mCCHHLJGDBF != null)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrWeaponPartsPowerUpPanelV4);
			}
		}
	}

	[CompilerGenerated]
	private void NJGCEJFCBLP(object BPHHALPPCME)
	{
		EBBOFINCNMC();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		BNNDBLPMKPB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Skill");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		KGMMMCNIDNE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type1");
		MHMAIOOJJDF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Quality");
		HJLIJCIHNEL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Before");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		JPKIFHNOCDI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_After");
		KCALLPGJFFH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpConsume");
		FODLOMDHGDL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BackPolarity");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		KCCCPHBKILA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_PolarityPlus");
		NFEDMCDKLOO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BtnLock");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
		IGDLLOEKMBM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_TypeIcon");
		OKPEIDJDKMK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_PolarityIcon");
		MFKJAPBBBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine");
		MJKGDNNHMPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MaxLevel");
		GENNNAJLKEE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeaponPartsIcon");
		AINOGPCAFML = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnPolarity");
		ENGIOHPDIIG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Polaritied");
		ANCPPAMDNAI = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mUIRichText_GroupDescribe");
		NKJJAEKHBPJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SuitIcon");
		HIOPHBGNIJC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Consume");
		ECGBDKGILCI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Item");
		FOLDOKCOMHP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Skill");
		LCJBOPKNICI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tips");
	}

	private void HFFMPBOADJK(int JFDBEBMJNEE, int JGHFMFGANDP)
	{
		if (!OCGOKFPFHIA.ContainsKey((uint)JFDBEBMJNEE))
		{
			OCGOKFPFHIA.Add((uint)JFDBEBMJNEE, (uint)JGHFMFGANDP);
		}
		else
		{
			long num = OCGOKFPFHIA[(uint)JFDBEBMJNEE] + JGHFMFGANDP;
			num = (uint)Mathf.Clamp(num, 0f, BBPENKEBGBN[(uint)JFDBEBMJNEE]);
			OCGOKFPFHIA[(uint)JFDBEBMJNEE] = (uint)num;
		}
		FJCBFEIJFLN += JGHFMFGANDP;
		FJCBFEIJFLN = Mathf.Clamp(FJCBFEIJFLN, 0, CBAGBCEOLNO);
		LIBMGKDBOIK();
	}

	private void IOAHPGBIFOF()
	{
		BarrackHelper.JPLAOKPLEJF.JIOEMOJHACM.transform.Find("Panel").GetComponent<Image>().sprite = Singleton<JIHMNDGPNMF>.Instance.CMOFDBMNOHJ("Img_Weapon_Bg");
		Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF.JMALAHJDJCK(DOPNDNCHIAB: true);
		Singleton<KELJMBAIJAC>.Instance.NLIDFNEFLLB(DOPNDNCHIAB: false);
		Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(LLODOHKONNJ.NPFPMHCCFCH);
		if (LLODOHKONNJ.NPFPMHCCFCH == OPAIOHOAACK.Barrack)
		{
			Singleton<KPAPOJAFCEN>.Instance.OEEGIHNKBGK(ECACABAAFDJ: false);
		}
		BarrackHelper.JPLAOKPLEJF.PKMCADKMLAF(BBBNMHJHDJO.Weapon);
		BarrackHelper.JPLAOKPLEJF.CPOEAPPAFAB();
		BarrackHelper.JPLAOKPLEJF.INOFPJEPAJG(NMBFAHLNFFF: true);
	}

	private void EBBOFINCNMC()
	{
		DLODMMBEMDK(NGADOECMJMP: false);
		MapField<uint, uint> mapField = new MapField<uint, uint>();
		foreach (KeyValuePair<uint, uint> oCGOKFPFHIum in OCGOKFPFHIA)
		{
			if (oCGOKFPFHIum.Value != 0)
			{
				mapField.Add(oCGOKFPFHIum.Key, oCGOKFPFHIum.Value);
			}
		}
		Singleton<IDIKFEAIMIJ>.Instance.HJNAHCMOCFM(HGCCOLKLDEG.IHCHOJFOAAJ, mapField, (int ONIFPOFFDEJ) =>
		{
			DLODMMBEMDK(NGADOECMJMP: true);
			if (ONIFPOFFDEJ == -1000001)
			{
				DLODMMBEMDK(NGADOECMJMP: false);
				JCAGGFOAOOJ(() =>
				{
					DLODMMBEMDK(NGADOECMJMP: true);
				});
				PKBKGFGNFBL();
				if (HGCCOLKLDEG.ENMAPBCHELL)
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrWeaponPartsPolarityPlusLimitedDialog, HGCCOLKLDEG);
				}
				HGCCOLKLDEG.ANHBOOFBFNA(null);
			}
		});
	}

	private void PFCBNILGKHM()
	{
		NLMJDPDDGON.JLKLAKGIIAK(HOMJKCMHFCE.OMFPOKKFHHO(2L), 0, BIOLIGKLMKG: true, NHFOLONOJIO: false, 0uL);
	}

	private void IMGHLAAAHKD()
	{
		ENGIOHPDIIG.KJKHOEOBEPE(HGCCOLKLDEG.ENMAPBCHELL);
		KCCCPHBKILA.KJKHOEOBEPE(!HGCCOLKLDEG.ENMAPBCHELL);
		HIOPHBGNIJC.KJKHOEOBEPE(!HGCCOLKLDEG.ENMAPBCHELL);
		LCJBOPKNICI.KJKHOEOBEPE(HGCCOLKLDEG.AIDPJEAJFIO == 0);
		OJCOAJFIPAD.FPNPPHIPMGF(!HGCCOLKLDEG.ENMAPBCHELL);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		HGCCOLKLDEG.ANHBOOFBFNA(null);
		PKBKGFGNFBL();
	}

	private void BCMGLEJMOKJ()
	{
		if (OJCOAJFIPAD == null)
		{
			Transform iIHMKDNGOAA = ((ECGBDKGILCI.transform.childCount <= 0) ? ECGBDKGILCI.GHHMGPGKEBD() : ECGBDKGILCI.transform.GetChild(0));
			OJCOAJFIPAD = new MJHJCPICCOD(iIHMKDNGOAA);
		}
	}
}
