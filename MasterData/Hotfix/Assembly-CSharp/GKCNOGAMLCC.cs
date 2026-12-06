using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GKCNOGAMLCC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class CJPJAPEEPNH
	{
		public uint itemId;

		public CJPJAPEEPNH()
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

		internal bool PKDJMFLBFCF(HNPPFPGFFLC t)
		{
			return t.HFECNFHCGGM == (int)itemId;
		}
	}

	private bool MHPOPKKHILL;

	private List<HNPPFPGFFLC> BINHHGBPFAD = new List<HNPPFPGFFLC>();

	private List<HNPPFPGFFLC> FNHNKMHAAAM = new List<HNPPFPGFFLC>();

	private List<HNPPFPGFFLC> CGOABBLADJN = new List<HNPPFPGFFLC>();

	private List<ODCPCCFKEHB> CKIHINEFCCE = new List<ODCPCCFKEHB>();

	private List<ODCPCCFKEHB> JLJGHDDNIBL = new List<ODCPCCFKEHB>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Text PNDCIAEAIHM;

	private Button GDAFPBPJKPG;

	private GFButton HODGBGKGAPM;

	private Animator IIELBLPBLKC;

	private Animator BKLLGDHPMHG;

	private VirtualListEx KPPGCAKODOM;

	private VirtualListEx HEOBNCFCOBG;

	private Button MDOKDHOMPNJ;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private ScrollListChild JDDFHDLEILD;

	private ScrollListChild MLABGDADPNB;

	private RectTransform FCAKPGMLIIC;

	private Text GPLAIJBFMNF;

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

	private void ELJDKKKMBPP(List<ODCPCCFKEHB> JPFCMHEDDEJ, ScrollListChild JIHMCCFANPK, ref int JFDBEBMJNEE, HNPPFPGFFLC DMLAAAJAFLL, bool MBOFJJOOCIL)
	{
		ODCPCCFKEHB oDCPCCFKEHB;
		if (JFDBEBMJNEE < JPFCMHEDDEJ.Count)
		{
			oDCPCCFKEHB = JPFCMHEDDEJ.get_Item(JFDBEBMJNEE);
		}
		else
		{
			oDCPCCFKEHB = new ODCPCCFKEHB(JIHMCCFANPK.GHHMGPGKEBD());
			JPFCMHEDDEJ.Add(oDCPCCFKEHB);
		}
		oDCPCCFKEHB.PKBKGFGNFBL((uint)DMLAAAJAFLL.HFECNFHCGGM, DMLAAAJAFLL.MBDABOECGJH);
		bool iDJOLHPECMD = HOMJKCMHFCE.OMFPOKKFHHO((uint)DMLAAAJAFLL.HFECNFHCGGM).PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode() || HOMJKCMHFCE.OMFPOKKFHHO((uint)DMLAAAJAFLL.HFECNFHCGGM).PAPJDGEPNMB == LGKMAACCKOO.EsGiftpick.GetHashCode();
		oDCPCCFKEHB.EMEKLHGJJBL(iDJOLHPECMD);
		JFDBEBMJNEE++;
	}

	[CompilerGenerated]
	private void CDBPOIGJJHE(GameObject PJIBLJBPEAO)
	{
		HOLNGGADBOO();
	}

	[CompilerGenerated]
	private void MNLDBPNKOLI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private void LIOCFCAJGFG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		PNDCIAEAIHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		HODGBGKGAPM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Unlock");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		BKLLGDHPMHG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Unlock");
		KPPGCAKODOM = EBPOFLJGDIC.GMBACJEEACH<VirtualListEx>("mVList_GrpLvUpRewardList");
		HEOBNCFCOBG = EBPOFLJGDIC.GMBACJEEACH<VirtualListEx>("mVList_GrpPaidRewardList");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		JDDFHDLEILD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_Content");
		MLABGDADPNB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_Content1");
		FCAKPGMLIIC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PaidRewardRoot");
		GPLAIJBFMNF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip_1");
	}

	[CompilerGenerated]
	private void OBPKFAGAFPM(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void OHOFNONJEPE()
	{
		int JFDBEBMJNEE = 0;
		foreach (HNPPFPGFFLC item in CGOABBLADJN)
		{
			ELJDKKKMBPP(CKIHINEFCCE, JDDFHDLEILD, ref JFDBEBMJNEE, item, MBOFJJOOCIL: false);
		}
		foreach (HNPPFPGFFLC item2 in BINHHGBPFAD)
		{
			ELJDKKKMBPP(CKIHINEFCCE, JDDFHDLEILD, ref JFDBEBMJNEE, item2, MBOFJJOOCIL: false);
		}
		int JFDBEBMJNEE2 = 0;
		foreach (HNPPFPGFFLC item3 in FNHNKMHAAAM)
		{
			ELJDKKKMBPP(JLJGHDDNIBL, MHPOPKKHILL ? MLABGDADPNB : JDDFHDLEILD, ref JFDBEBMJNEE2, item3, MBOFJJOOCIL: true);
		}
	}

	private void HOLNGGADBOO()
	{
		Dictionary<int, uint> dictionary = new Dictionary<int, uint>();
		Dictionary<int, uint> iKNHIDFBAFK = new Dictionary<int, uint>();
		EILBIAMNPFD(dictionary, iKNHIDFBAFK);
		if (dictionary.Count > 0)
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
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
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
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void JPNFKMCHMOO()
	{
		INCOCGJCMFI iNCOCGJCMFI = Singleton<MHJIIPMGNOD>.Instance.LJBPFMHEAEN;
		MHPOPKKHILL = iNCOCGJCMFI == INCOCGJCMFI.Base;
		AMONOMMLEJI aMONOMMLEJI = Singleton<MHJIIPMGNOD>.Instance.LABKOPFMKLN;
		if (aMONOMMLEJI == null)
		{
			return;
		}
		for (int num = Singleton<MHJIIPMGNOD>.Instance.IADIADKBHEO; num >= 1; num--)
		{
			if (!Singleton<MHJIIPMGNOD>.Instance.DMDBECJICJJ(BPLAIKECKJD: true, (uint)num))
			{
				HOEEDENLMHN dataById = LKPKEOCIFAI.JHLNAJNPAEG.GetDataById(aMONOMMLEJI.LDEGPPKONFJ * 1000 + num, ignoreEmpty: true);
				if (dataById != null)
				{
					foreach (KeyValuePair<uint, uint> item in dataById.INIJCFJPPFG)
					{
						HOHIFCAPLGA(BINHHGBPFAD, item.Key, item.Value);
					}
				}
			}
			if (!Singleton<MHJIIPMGNOD>.Instance.DMDBECJICJJ(BPLAIKECKJD: false, (uint)num))
			{
				HOEEDENLMHN dataById2 = LKPKEOCIFAI.JHLNAJNPAEG.GetDataById(aMONOMMLEJI.LDEGPPKONFJ * 1000 + num, ignoreEmpty: true);
				if (dataById2 != null)
				{
					foreach (KeyValuePair<uint, uint> item2 in dataById2.LCMNOPGILLF)
					{
						HOHIFCAPLGA(FNHNKMHAAAM, item2.Key, item2.Value);
					}
				}
			}
		}
		bool flag = Singleton<MHJIIPMGNOD>.Instance.IADIADKBHEO >= aMONOMMLEJI.BNMOFKOHMOO;
		int num2 = (int)(Singleton<MHJIIPMGNOD>.Instance.NHKEKDGBFDO / aMONOMMLEJI.HNJKBGPGMCB);
		if (flag && num2 >= 1)
		{
			foreach (KeyValuePair<uint, uint> item3 in aMONOMMLEJI.MHCMBJDGLPF)
			{
				HOHIFCAPLGA(CGOABBLADJN, item3.Key, (uint)(item3.Value * num2));
			}
			PNDCIAEAIHM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192079), Singleton<MHJIIPMGNOD>.Instance.NHKEKDGBFDO);
		}
		FCAKPGMLIIC.KJKHOEOBEPE(MHPOPKKHILL);
	}

	[CompilerGenerated]
	private void MCDMFIDCGLC(GameObject PJIBLJBPEAO)
	{
		LBAOLIPKPGO();
	}

	private void EILBIAMNPFD(Dictionary<int, uint> EDPGIEKAIIG, Dictionary<int, uint> IKNHIDFBAFK)
	{
		AMONOMMLEJI aMONOMMLEJI = Singleton<MHJIIPMGNOD>.Instance.LABKOPFMKLN;
		if (aMONOMMLEJI == null)
		{
			return;
		}
		for (int num = Singleton<MHJIIPMGNOD>.Instance.IADIADKBHEO; num >= 1; num--)
		{
			HOEEDENLMHN dataById = LKPKEOCIFAI.JHLNAJNPAEG.GetDataById(aMONOMMLEJI.LDEGPPKONFJ * 1000 + num, ignoreEmpty: true);
			if (dataById != null)
			{
				if (!Singleton<MHJIIPMGNOD>.Instance.DMDBECJICJJ(BPLAIKECKJD: true, (uint)num))
				{
					foreach (KeyValuePair<uint, uint> item in dataById.INIJCFJPPFG)
					{
						if (HOMJKCMHFCE.OMFPOKKFHHO(item.Key).PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode() || HOMJKCMHFCE.OMFPOKKFHHO(item.Key).PAPJDGEPNMB == LGKMAACCKOO.EsGiftpick.GetHashCode())
						{
							EDPGIEKAIIG.set_Item(num, item.Key);
						}
					}
				}
				if (!Singleton<MHJIIPMGNOD>.Instance.DMDBECJICJJ(BPLAIKECKJD: false, (uint)num))
				{
					foreach (KeyValuePair<uint, uint> item2 in dataById.LCMNOPGILLF)
					{
						if (HOMJKCMHFCE.OMFPOKKFHHO(item2.Key).PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode() || HOMJKCMHFCE.OMFPOKKFHHO(item2.Key).PAPJDGEPNMB == LGKMAACCKOO.EsGiftpick.GetHashCode())
						{
							IKNHIDFBAFK.set_Item(num, item2.Key);
						}
					}
				}
			}
		}
	}

	private void LBAOLIPKPGO()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<GIMPLKCMMGO>(LODPNJFOIBN.UIDarKovPackageDialogV2)?.HDJPGNBMGBG();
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

	public GKCNOGAMLCC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EFNGIBDCLCK).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = (GameObject PJIBLJBPEAO) =>
		{
			HOLNGGADBOO();
		};
		MHCKECCEIAH.DCCGIKDBLPO(HODGBGKGAPM).onClick = (GameObject PJIBLJBPEAO) =>
		{
			LBAOLIPKPGO();
		};
		PNDCIAEAIHM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192034), Singleton<MHJIIPMGNOD>.Instance.IADIADKBHEO);
		GPLAIJBFMNF.text = HOMJKCMHFCE.OEFJKLGKDEC(192210);
		GPLAIJBFMNF.GetComponent<LocalizedText>().needChange = false;
		JPNFKMCHMOO();
		OHOFNONJEPE();
	}

	private void HOHIFCAPLGA(List<HNPPFPGFFLC> JPFCMHEDDEJ, uint KOKKEMABOMA, uint KKNJLNOCKJM)
	{
		CJPJAPEEPNH CS_0024_003C_003E8__locals3 = new CJPJAPEEPNH();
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
}
