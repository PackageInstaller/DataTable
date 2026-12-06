using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BPMCONHAPPO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class EKIOJJBKGGD
	{
		public BPMCONHAPPO _003C_003E4__this;

		public bool isBase;

		public EKIOJJBKGGD()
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
	private sealed class KLEIFBALBBG
	{
		public OIJFLKHENML itemData;

		public bool isUnLock;

		public bool isGet;

		public EKIOJJBKGGD CS_0024_003C_003E8__locals1;

		public KLEIFBALBBG()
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

		internal void PAPPOOCHCGO()
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.FKKHFNPNKLA(itemData.IHCHOJFOAAJ, CS_0024_003C_003E8__locals1.isBase, isUnLock, isGet);
		}
	}

	private int MCLCJHCMAOK;

	private int GHCOJMKOEPB;

	private long BDGOLMKHJOB;

	private List<ODCPCCFKEHB> MEBKHBIGLOE = new List<ODCPCCFKEHB>();

	private List<ODCPCCFKEHB> HCGJNFBGEIH = new List<ODCPCCFKEHB>();

	private HOEEDENLMHN FOLBNEGFAKJ;

	private bool PLIGAJMFEBE;

	private bool IODKDIPAHEE;

	private const float ELFLJALLHFF = 106f;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform ABFJBFIIGFE;

	private Text DCLHIBHKHKB;

	private Text MDJHMONOKAJ;

	private Text GAPBBEOBNKF;

	private Text ACGLEOGCEBB;

	private Text ALECGJNLLNK;

	private GFButton HODGBGKGAPM;

	private GFButton JCKECNGHMNB;

	private GFButton BBFLFFAIFLJ;

	private GFButton FJAFPNNICOK;

	private Image GJMJBJBOALH;

	private SuperGridScrollerController CHEFBCECBOF;

	private GFButton PPHOJFFLOEO;

	private ScrollListChild JDDFHDLEILD;

	private ScrollListChild GCPOGFDJGOK;

	private ScrollListChild JINIKNFIPEA;

	private RectTransform LDEBAOJPBDI;

	private Text LEMECBFMLJF;

	private Animator POKMALJEKNG;

	private AutoScrollFade FMJIFCJMGDJ;

	private Animator IIELBLPBLKC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private GFButton EJDBJHJBIGE;

	private RectTransform HDNOCBKKKCH;

	private Text EOIALOAHDKN;

	private Text GIGGLOIIAEA;

	private GFButton NAOJFEMEPIJ;

	private void BPGFFGOKMAJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CHEFBCECBOF.NDHGHLJMJKB = (int)(Singleton<MHJIIPMGNOD>.Instance.LABKOPFMKLN.BNMOFKOHMOO + 1);
		ENHJEFJOCBK();
		CHEFBCECBOF.CHMBEHKCGJE(Singleton<MHJIIPMGNOD>.Instance.IADIADKBHEO - 3);
		CHEFBCECBOF.FFBODONHIOJ();
	}

	private void FECACFLGMCA()
	{
		if (MCLCJHCMAOK >= Singleton<MHJIIPMGNOD>.Instance.LABKOPFMKLN.BNMOFKOHMOO - 2)
		{
			LDEBAOJPBDI.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			return;
		}
		HOEEDENLMHN dataById = LKPKEOCIFAI.JHLNAJNPAEG.GetDataById(Singleton<MHJIIPMGNOD>.Instance.LABKOPFMKLN.LDEGPPKONFJ * 1000 + MCLCJHCMAOK);
		if (dataById != null)
		{
			bool fJLFIANPFOD = dataById.FOIDCGONOKG == "1";
			ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), MCLCJHCMAOK.ToString("D2"));
			if (FOLBNEGFAKJ != null)
			{
				BEMADOEHJKB(GCPOGFDJGOK, MEBKHBIGLOE, FOLBNEGFAKJ.INIJCFJPPFG, GMBJCDEDILC: true, fJLFIANPFOD);
				BEMADOEHJKB(JINIKNFIPEA, HCGJNFBGEIH, FOLBNEGFAKJ.LCMNOPGILLF, GMBJCDEDILC: false, fJLFIANPFOD);
			}
		}
	}

	private void FKBDANAGJNN()
	{
		bool jLDANEKNAAH = Singleton<EDKIFPKEJCF>.Instance.KNNDKJODPIM("ESMainPanelRedRoot/ESSeasonQuestRedRoot/ESSeasonQuestWeeklyTab") > 0 || Singleton<EDKIFPKEJCF>.Instance.KNNDKJODPIM("ESMainPanelRedRoot/ESSeasonQuestRedRoot/ESSeasonQuestSeasonTab") > 0;
		HDNOCBKKKCH.KJKHOEOBEPE(jLDANEKNAAH);
	}

	private void EILBIAMNPFD(Dictionary<int, uint> EDPGIEKAIIG, Dictionary<int, uint> IKNHIDFBAFK)
	{
		//Discarded unreachable code: IL_005b, IL_00e7
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xEF*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ABFJBFIIGFE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLocked");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		MDJHMONOKAJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LastTime");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		ACGLEOGCEBB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Exp");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		HODGBGKGAPM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Unlock");
		JCKECNGHMNB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Promote");
		BBFLFFAIFLJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Add");
		FJAFPNNICOK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Paid");
		GJMJBJBOALH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ExpBar");
		CHEFBCECBOF = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mVList_GrpRightList");
		PPHOJFFLOEO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GetAll");
		JDDFHDLEILD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_Content");
		GCPOGFDJGOK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_GrpItem");
		JINIKNFIPEA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_GrpItem1");
		LDEBAOJPBDI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpecailRewardRoot");
		LEMECBFMLJF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ExpHint");
		POKMALJEKNG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Add");
		FMJIFCJMGDJ = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mMonoScrollerFadeManager");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		EJDBJHJBIGE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnUnlockContent");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		EOIALOAHDKN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Season");
		GIGGLOIIAEA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SeasonName");
		NAOJFEMEPIJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Preview");
	}

	private unsafe void CKPJFNPFJFP(LoopGridViewItem OIAPNLFMIFI)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xBF*/;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		LKLLPBOCBFH();
	}

	private void LKLLPBOCBFH()
	{
		if (Singleton<MHJIIPMGNOD>.Instance.LJBPFMHEAEN == INCOCGJCMFI.None)
		{
			NLBLODGEICP();
		}
	}

	private void BEMADOEHJKB(ScrollListChild JIHMCCFANPK, List<ODCPCCFKEHB> FJCKKPPFOEF, MapField<uint, uint> AGIAEBKPEIM, bool GMBJCDEDILC, bool FJLFIANPFOD)
	{
		EKIOJJBKGGD eKIOJJBKGGD = new EKIOJJBKGGD();
		eKIOJJBKGGD._003C_003E4__this = this;
		eKIOJJBKGGD.isBase = GMBJCDEDILC;
		int num = 0;
		foreach (KeyValuePair<uint, uint> item in AGIAEBKPEIM)
		{
			KLEIFBALBBG CS_0024_003C_003E8__locals15 = new KLEIFBALBBG();
			CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1 = eKIOJJBKGGD;
			CS_0024_003C_003E8__locals15.itemData = HOMJKCMHFCE.OMFPOKKFHHO(item.Key, GCKPICGHAPN: true);
			ODCPCCFKEHB oDCPCCFKEHB;
			if (num < FJCKKPPFOEF.Count)
			{
				oDCPCCFKEHB = FJCKKPPFOEF.get_Item(num);
			}
			else
			{
				oDCPCCFKEHB = new ODCPCCFKEHB(JIHMCCFANPK.GHHMGPGKEBD());
				FJCKKPPFOEF.Add(oDCPCCFKEHB);
			}
			oDCPCCFKEHB.AGHHMENBCAK(IDJOLHPECMD: true);
			oDCPCCFKEHB.PKBKGFGNFBL(CS_0024_003C_003E8__locals15.itemData.IHCHOJFOAAJ, (int)item.Value);
			oDCPCCFKEHB.LIECKMJFODD(IDJOLHPECMD: false);
			bool flag = Singleton<MHJIIPMGNOD>.Instance.OBCABAACGPA.TryGetValue((uint)MCLCJHCMAOK, out var _);
			CS_0024_003C_003E8__locals15.isGet = Singleton<MHJIIPMGNOD>.Instance.DMDBECJICJJ(CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.isBase, (uint)MCLCJHCMAOK);
			INCOCGJCMFI iNCOCGJCMFI = Singleton<MHJIIPMGNOD>.Instance.LJBPFMHEAEN;
			bool flag2 = CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.isBase || (iNCOCGJCMFI != INCOCGJCMFI.Base && iNCOCGJCMFI != INCOCGJCMFI.None);
			CS_0024_003C_003E8__locals15.isUnLock = flag & flag2;
			oDCPCCFKEHB.PPCLPDHBEPJ(() =>
			{
				CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1._003C_003E4__this.FKKHFNPNKLA(CS_0024_003C_003E8__locals15.itemData.IHCHOJFOAAJ, CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.isBase, CS_0024_003C_003E8__locals15.isUnLock, CS_0024_003C_003E8__locals15.isGet);
			});
			if (CS_0024_003C_003E8__locals15.isUnLock)
			{
				oDCPCCFKEHB.NEKENOLFAJM(INKLLJLDMCA: false);
				oDCPCCFKEHB.LIECKMJFODD(!CS_0024_003C_003E8__locals15.isGet);
			}
			else
			{
				oDCPCCFKEHB.NEKENOLFAJM(INKLLJLDMCA: true);
			}
			oDCPCCFKEHB.EMEKLHGJJBL(FJLFIANPFOD);
			oDCPCCFKEHB.OEHACFHOMIH(CS_0024_003C_003E8__locals15.isGet);
			num++;
		}
		for (int num2 = num; num2 < FJCKKPPFOEF.Count; num2++)
		{
			FJCKKPPFOEF.get_Item(num2).AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	private void EAJMMFIFJBD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		BNLGNFACLNK();
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1151u, EAJMMFIFJBD);
		Singleton<MessageSystemEx>.Instance.AddListener(1183u, LJPHJHKJHEK);
		Singleton<MessageSystemEx>.Instance.AddListener(1184u, BPGFFGOKMAJ);
	}

	protected override void FALCDMCOLAO()
	{
		MODICEEOPPK();
		base.FALCDMCOLAO();
	}

	private void BPAANHDHOCK(GameObject PJIBLJBPEAO)
	{
		if (Singleton<MHJIIPMGNOD>.Instance.LJBPFMHEAEN == INCOCGJCMFI.Base)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESSeasonBpReceiveDialog);
			return;
		}
		Dictionary<int, uint> dictionary = new Dictionary<int, uint>();
		Dictionary<int, uint> dictionary2 = new Dictionary<int, uint>();
		EILBIAMNPFD(dictionary, dictionary2);
		if (dictionary.Count > 0 || dictionary2.Count > 0)
		{
			LDDMDHOEMBA lDDMDHOEMBA = new LDDMDHOEMBA();
			lDDMDHOEMBA.LCGKHMJDELK = true;
			foreach (KeyValuePair<int, uint> item in dictionary)
			{
				lDDMDHOEMBA.LFMDPFKOOMA.Add(new PPHIKOMMHJB
				{
					HFECNFHCGGM = item.Value,
					BAGOAGCKDPI = true,
					CBLHHMLLKCE = item.Key
				});
			}
			foreach (KeyValuePair<int, uint> item2 in dictionary2)
			{
				lDDMDHOEMBA.LFMDPFKOOMA.Add(new PPHIKOMMHJB
				{
					HFECNFHCGGM = item2.Value,
					BAGOAGCKDPI = false,
					CBLHHMLLKCE = item2.Key
				});
			}
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESSeasonBpRewardBoxDialog, lDDMDHOEMBA);
			return;
		}
		Singleton<MHJIIPMGNOD>.Instance.EJLEILFFBII(Singleton<MHJIIPMGNOD>.Instance.LJBPFMHEAEN, 0u, HBDLCJFLECG.GetTypeAll, (int ec) =>
		{
			//IL_0002: Invalid comparison between Unknown and I
			//IL_000a: Invalid comparison between Unknown and F4
			if ((nint)/*Error near IL_0004: Stack underflow*/ > (nint)4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_000c: Stack underflow*/ <= ((float[])/*Error near IL_000a: Stack underflow*/)[/*Error near IL_000a: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			_ = null;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		});
	}

	private void LJPHJHKJHEK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		AMONOMMLEJI aMONOMMLEJI = Singleton<MHJIIPMGNOD>.Instance.LABKOPFMKLN;
		if (Singleton<MHJIIPMGNOD>.Instance.IADIADKBHEO != aMONOMMLEJI.BNMOFKOHMOO && Singleton<MHJIIPMGNOD>.Instance.DNBHMJFBEAG < aMONOMMLEJI.POHKEEJENDH)
		{
			UITweenManager.IHLDOMCGNIF(GJMJBJBOALH, (float)Singleton<MHJIIPMGNOD>.Instance.DNBHMJFBEAG * 1f / (float)aMONOMMLEJI.POHKEEJENDH, (float)Singleton<MHJIIPMGNOD>.Instance.NHKEKDGBFDO * 1f / (float)aMONOMMLEJI.POHKEEJENDH, 0.5f, 1, () =>
			{
				_ = 5;
				/*Error near IL_0001: Unknown opcode: 0xEE*/;
			});
		}
		else
		{
			ENHJEFJOCBK();
		}
		PPHOJFFLOEO.KJKHOEOBEPE(Singleton<MHJIIPMGNOD>.Instance.JMNLNMDDEJF);
		CHEFBCECBOF.FFBODONHIOJ();
	}

	private new void OOBMAFNFHCM()
	{
		AMONOMMLEJI aMONOMMLEJI = Singleton<MHJIIPMGNOD>.Instance.LABKOPFMKLN;
		BDGOLMKHJOB = Singleton<MHJIIPMGNOD>.Instance.KKFNLCFCEFE();
		DCLHIBHKHKB.text = aMONOMMLEJI.LOFOELMBDBM.EFBNCCHMFCE;
		CHEFBCECBOF.NDHGHLJMJKB = (int)(aMONOMMLEJI.BNMOFKOHMOO + 1);
		if (!IODKDIPAHEE)
		{
			IODKDIPAHEE = true;
			CHEFBCECBOF.CHMBEHKCGJE(Mathf.Clamp(Singleton<MHJIIPMGNOD>.Instance.IADIADKBHEO - 3, 0, (int)aMONOMMLEJI.BNMOFKOHMOO));
		}
		ENHJEFJOCBK();
		INCOCGJCMFI iNCOCGJCMFI = Singleton<MHJIIPMGNOD>.Instance.LJBPFMHEAEN;
		ABFJBFIIGFE.KJKHOEOBEPE(iNCOCGJCMFI == INCOCGJCMFI.Base);
		JCKECNGHMNB.KJKHOEOBEPE(iNCOCGJCMFI == INCOCGJCMFI.AdvanceOne);
		HODGBGKGAPM.KJKHOEOBEPE(iNCOCGJCMFI == INCOCGJCMFI.Base);
		NAOJFEMEPIJ.KJKHOEOBEPE(iNCOCGJCMFI == INCOCGJCMFI.AdvanceTwo);
		PPHOJFFLOEO.KJKHOEOBEPE(Singleton<MHJIIPMGNOD>.Instance.JMNLNMDDEJF);
		FJAFPNNICOK.interactable = iNCOCGJCMFI == INCOCGJCMFI.Base;
		EOIALOAHDKN.text = HOMJKCMHFCE.OEFJKLGKDEC(2019071, Singleton<MHJIIPMGNOD>.Instance.NEEMGEAACGF.FHPHNGLNHEF);
		GIGGLOIIAEA.text = JPKBLHJDOAI.MEKONCAOKFG(Singleton<MHJIIPMGNOD>.Instance.NEEMGEAACGF.LOFOELMBDBM);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		IODKDIPAHEE = false;
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(HODGBGKGAPM).onClick = PHBEKPGMOAK;
		MHCKECCEIAH.DCCGIKDBLPO(JCKECNGHMNB).onClick = PHBEKPGMOAK;
		MHCKECCEIAH.DCCGIKDBLPO(NAOJFEMEPIJ).onClick = PHBEKPGMOAK;
		MHCKECCEIAH.DCCGIKDBLPO(BBFLFFAIFLJ).onClick = MOGDCPLBECN;
		MHCKECCEIAH.DCCGIKDBLPO(PPHOJFFLOEO).onClick = BPAANHDHOCK;
		MHCKECCEIAH.DCCGIKDBLPO(FJAFPNNICOK).onClick = NEJGGMHPEGP;
		MHCKECCEIAH.DCCGIKDBLPO(EJDBJHJBIGE).onClick = (GameObject o) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000a: Unknown opcode: 0xA9*/;
		};
		CHEFBCECBOF.FNDPOPNPFMI = CKPJFNPFJFP;
		CHEFBCECBOF.PLPAJEHLGFB = EJOKADHKEKG;
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = (GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		BKLNOBHICGJ();
	}

	private void NEJGGMHPEGP(GameObject PJIBLJBPEAO)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	private void EJOKADHKEKG(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		(OIAPNLFMIFI.DMLAAAJAFLL as CJKBJKHMBEE).PKBKGFGNFBL(JFDBEBMJNEE, 1);
		GHCOJMKOEPB = JFDBEBMJNEE;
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

	private void PHBEKPGMOAK(GameObject PJIBLJBPEAO)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1151u, EAJMMFIFJBD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1183u, LJPHJHKJHEK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1184u, BPGFFGOKMAJ);
	}

	private void MOGDCPLBECN(GameObject PJIBLJBPEAO)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	[CompilerGenerated]
	private void FPABMLAFMEE(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void BPKKKONLODH()
	{
		AMONOMMLEJI aMONOMMLEJI = Singleton<MHJIIPMGNOD>.Instance.LABKOPFMKLN;
		if (aMONOMMLEJI == null)
		{
			return;
		}
		RectTransform rectTransform = JDDFHDLEILD.transform as RectTransform;
		if (rectTransform == null)
		{
			return;
		}
		float width = CHEFBCECBOF.GetComponent<RectTransform>().rect.width;
		int num = Mathf.FloorToInt((0f - rectTransform.anchoredPosition.x) / 106f);
		int num2 = Mathf.CeilToInt(width / 106f) + 1;
		int num3 = Mathf.Clamp(num + num2, 1, (int)aMONOMMLEJI.BNMOFKOHMOO);
		if (MCLCJHCMAOK != num3)
		{
			MCLCJHCMAOK = num3 - 1;
			FOLBNEGFAKJ = LKPKEOCIFAI.JHLNAJNPAEG.GetDataById(aMONOMMLEJI.LDEGPPKONFJ * 1000 + MCLCJHCMAOK, ignoreEmpty: true);
			while ((FOLBNEGFAKJ == null || FOLBNEGFAKJ.BOJBKLPJDMB == 1) && MCLCJHCMAOK < aMONOMMLEJI.BNMOFKOHMOO)
			{
				FOLBNEGFAKJ = LKPKEOCIFAI.JHLNAJNPAEG.GetDataById(aMONOMMLEJI.LDEGPPKONFJ * 1000 + ++MCLCJHCMAOK, ignoreEmpty: true);
			}
			MCLCJHCMAOK = Mathf.Min(MCLCJHCMAOK, (int)aMONOMMLEJI.BNMOFKOHMOO);
			LDEBAOJPBDI.KJKHOEOBEPE(JLDANEKNAAH: true);
			FECACFLGMCA();
		}
	}

	private void ONLDEJINHBA()
	{
		string text = Singleton<MHJIIPMGNOD>.Instance.LABKOPFMKLN?.MLBCNIFLDOB;
		if (string.IsNullOrEmpty(text))
		{
			NLBLODGEICP();
			return;
		}
		PLIGAJMFEBE = true;
		PBFFJGGCJIH.LLCFHNLCHIG("GunGet/" + text + ".usm", DMOMGLOICFB.eVideoPath, NLBLODGEICP, KDENJOBHODO: true);
	}

	private void NLBLODGEICP()
	{
		BPIOMCJMDCH bPIOMCJMDCH = new BPIOMCJMDCH();
		bPIOMCJMDCH.KPHCPDGPJBC = Singleton<MHJIIPMGNOD>.Instance.KDOELMBKJIM;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bPIOMCJMDCH, EMCEBCGADOO);
	}

	private void ENHJEFJOCBK()
	{
		AMONOMMLEJI aMONOMMLEJI = Singleton<MHJIIPMGNOD>.Instance.LABKOPFMKLN;
		if (aMONOMMLEJI != null)
		{
			uint num = Singleton<MHJIIPMGNOD>.Instance.NHKEKDGBFDO;
			bool flag = Singleton<MHJIIPMGNOD>.Instance.IADIADKBHEO >= aMONOMMLEJI.BNMOFKOHMOO;
			LEMECBFMLJF.text = HOMJKCMHFCE.OEFJKLGKDEC(flag ? 102224 : 192231);
			ACGLEOGCEBB.KJKHOEOBEPE(!flag);
			ACGLEOGCEBB.text = HOMJKCMHFCE.OEFJKLGKDEC(192232, num, aMONOMMLEJI.POHKEEJENDH);
			GJMJBJBOALH.fillAmount = (flag ? 1f : ((float)num * 1f / (float)aMONOMMLEJI.POHKEEJENDH));
			int num2 = Singleton<MHJIIPMGNOD>.Instance.IADIADKBHEO;
			GAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(192088) + ((num2 > 0) ? num2.ToString("D2") : num2.ToString());
		}
	}

	public BPMCONHAPPO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (MDJHMONOKAJ != null)
		{
			string text = NJLJGIPKOMP.DPNHHMCGAOC(BDGOLMKHJOB);
			MDJHMONOKAJ.text = ((text == "") ? HOMJKCMHFCE.OEFJKLGKDEC(192120) : string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192026), text));
		}
		BPKKKONLODH();
	}

	private void FKKHFNPNKLA(uint PNNMKIICJPD, bool GMBJCDEDILC, bool FGHPJNKLJLD, bool FJGDAJNAHEN)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(PNNMKIICJPD);
		if (!FGHPJNKLJLD | FJGDAJNAHEN)
		{
			NLMJDPDDGON.JLKLAKGIIAK(oIJFLKHENML, -1, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
			return;
		}
		if (oIJFLKHENML.PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode() || oIJFLKHENML.PAPJDGEPNMB == LGKMAACCKOO.EsGiftpick.GetHashCode())
		{
			LDDMDHOEMBA lDDMDHOEMBA = new LDDMDHOEMBA();
			lDDMDHOEMBA.LFMDPFKOOMA.Add(new PPHIKOMMHJB
			{
				HFECNFHCGGM = PNNMKIICJPD,
				BAGOAGCKDPI = GMBJCDEDILC,
				CBLHHMLLKCE = MCLCJHCMAOK
			});
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESSeasonBpRewardBoxDialog, lDDMDHOEMBA);
			return;
		}
		INCOCGJCMFI pAPJDGEPNMB = (GMBJCDEDILC ? INCOCGJCMFI.Base : Singleton<MHJIIPMGNOD>.Instance.LJBPFMHEAEN);
		Singleton<MHJIIPMGNOD>.Instance.EJLEILFFBII(pAPJDGEPNMB, (uint)MCLCJHCMAOK, HBDLCJFLECG.GetTypeNone, (int ret) =>
		{
			if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object obj) =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(1183u, null);
				});
			}
		});
	}

	private void BNLGNFACLNK()
	{
		if (Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() == this)
		{
			int num = Singleton<MHJIIPMGNOD>.Instance.JOHAKEGLHIA;
			if (Singleton<MHJIIPMGNOD>.Instance.IADIADKBHEO > num)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESSeasonBpLevelUpDialog, num);
			}
			ENHJEFJOCBK();
			CHEFBCECBOF.FFBODONHIOJ();
		}
	}

	private void EMCEBCGADOO(int JENJHNLHGFO)
	{
		Singleton<MHJIIPMGNOD>.Instance.LJBPFMHEAEN = INCOCGJCMFI.Base;
		PLIGAJMFEBE = false;
		OOBMAFNFHCM();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		OOBMAFNFHCM();
		BNLGNFACLNK();
		ANKHKMGHHOB.INOHKOKCDFB(MJNHLHOIFMD, ANKHKMGHHOB.JJPPFNCJNIA.Common, null);
		FKBDANAGJNN();
	}
}
