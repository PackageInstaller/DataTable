using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MMOPEINCAAO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public struct INAEELMAPPM
	{
		public uint GLMHFKJLMDP;

		public PJOKPBJCEIJ.IBHEFAGGOHF NKDDOIAODFF;
	}

	private INAEELMAPPM BLBAOLKJKLI;

	private PCODPEIDJAH EABNDHKJBFJ;

	private MAHOBGJJGPA FKIDEILELHL;

	private uint KMLMJHHCEGN;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private GFButton FHHANAADJIE;

	private GFButton HDKDHHCEKKN;

	private GFButton KCALLPGJFFH;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Button LKGJEJHCJJB;

	private ScrollListChild OOIPMKOBOMB;

	private Image ELHMPAGCFIJ;

	private Image BAHHCIAALGJ;

	private Image FDDLDACIDGD;

	private RectTransform OHIGHHDHOOC;

	private Image GBPKIOJKBPO;

	private void MFDGDPIOKFO()
	{
		uint num = LKPKEOCIFAI.HJOMOJNABIF.GetDataById(BLBAOLKJKLI.GLMHFKJLMDP).OIANFCAIOMH;
		FDDLDACIDGD.sprite = APCFNMEIDEM.JDOODAFMHIC(num);
		int num2 = Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)LGKMAACCKOO.GunTransform.GetHashCode(), num);
		string arg = ((num2 >= JPNCPBHPNLA.LINHEHLFDCJ) ? "#C9C8CE" : "#FF5E41");
		ALECGJNLLNK.text = $"<color={arg}>{num2}</color>/{JPNCPBHPNLA.LINHEHLFDCJ}";
	}

	private void FEECGHOOBME()
	{
		uint num = LKPKEOCIFAI.HJOMOJNABIF.GetDataById(EABNDHKJBFJ.IHCHOJFOAAJ).OIANFCAIOMH;
		NLMJDPDDGON.JLKLAKGIIAK(LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num), 0, BIOLIGKLMKG: true, NHFOLONOJIO: false, 0uL);
	}

	[CompilerGenerated]
	private void PIHACJLONJF()
	{
		EGEKMLOGOHN();
	}

	[CompilerGenerated]
	private void CGELBHDKMLK()
	{
		NMKLPNDEHCK();
	}

	[CompilerGenerated]
	private void FGHHNNAAKAI()
	{
		FFIHABJCMFF();
	}

	private void JPPFKIJODAG()
	{
		CPCHHGOFGPK.JPPFKIJODAG(NLHEFBAELJH.gameObject, () =>
		{
			NNHIIEKMBGE();
		});
		CPCHHGOFGPK.JPPFKIJODAG(MKFMPMFFOLA.gameObject, () =>
		{
			FFIHABJCMFF();
		});
		CPCHHGOFGPK.JPPFKIJODAG(KCALLPGJFFH.gameObject, () =>
		{
			FEECGHOOBME();
		});
		CPCHHGOFGPK.JPPFKIJODAG(FHHANAADJIE.gameObject, () =>
		{
			EGEKMLOGOHN();
		});
		CPCHHGOFGPK.JPPFKIJODAG(HDKDHHCEKKN.gameObject, () =>
		{
			NMKLPNDEHCK();
		});
		CPCHHGOFGPK.JPPFKIJODAG(LKGJEJHCJJB.gameObject, () =>
		{
			MOAKBIOEFPK();
		});
	}

	private void NMKLPNDEHCK()
	{
		PJOKPBJCEIJ.GLNKDNMBJPN = true;
		PJOKPBJCEIJ.CJBEEFOKOJB = BLBAOLKJKLI.GLMHFKJLMDP;
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.2f, () =>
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
		});
	}

	[CompilerGenerated]
	private void JCAJEAPIHGG()
	{
		FEECGHOOBME();
	}

	private void FFIHABJCMFF()
	{
		PJOKPBJCEIJ.DIOKCGDFONC();
		Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void MOAKBIOEFPK()
	{
		if (!Singleton<JPNCPBHPNLA>.Instance.HMJEBKIENPB(BLBAOLKJKLI.GLMHFKJLMDP))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(160212));
			return;
		}
		uint num = LKPKEOCIFAI.HJOMOJNABIF.GetDataById(BLBAOLKJKLI.GLMHFKJLMDP).OIANFCAIOMH;
		if (Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)LGKMAACCKOO.GunTransform.GetHashCode(), num) < JPNCPBHPNLA.LINHEHLFDCJ)
		{
			NLMJDPDDGON.JLKLAKGIIAK(LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num), 0, BIOLIGKLMKG: true, NHFOLONOJIO: false, 0uL);
			return;
		}
		Singleton<JPNCPBHPNLA>.Instance.FKHOBANDPLI(KMLMJHHCEGN, BLBAOLKJKLI.GLMHFKJLMDP, (int IHIJNGMLPPK) =>
		{
			if (IHIJNGMLPPK == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrRenovationLoadingDialog, BLBAOLKJKLI.GLMHFKJLMDP);
			}
		});
	}

	[CompilerGenerated]
	private void KBDLIOCDBOJ()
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

	private void NNHIIEKMBGE()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	public MMOPEINCAAO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_0007: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0009: Stack underflow*/ <= ((long[])/*Error near IL_0007: Stack underflow*/)[32])
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000e: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ > /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ > /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0017: Stack underflow*/ < /*Error near IL_0017: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_001c: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001e: Stack underflow*/ > /*Error near IL_001e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_001e: Read out of bounds.*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void KANMFAMIIHO()
	{
		OOIPMKOBOMB.PNIJEOPHBEE();
		OHIGHHDHOOC.KJKHOEOBEPE(JLDANEKNAAH: false);
		foreach (uint item in FKIDEILELHL.ABEGAIGOLLE)
		{
			OHIGHHDHOOC.KJKHOEOBEPE(JLDANEKNAAH: true);
			new IGCFJICDLAK(OOIPMKOBOMB.JBJILGPFMHJ()).PKBKGFGNFBL(item);
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		MFDGDPIOKFO();
		KANMFAMIIHO();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		JPPFKIJODAG();
		BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.FJCKNDEFDKB(KGLHBNLBMMA: true);
		BAHHCIAALGJ.sprite = APCFNMEIDEM.LLABCDOFIJG("Avatar", EABNDHKJBFJ.CLPIBAHMDDP);
		GBPKIOJKBPO.sprite = Singleton<JIHMNDGPNMF>.Instance.DJPIJMGCPPB("ChrRenovation/Img_ChrRenovation_Avatar_" + EABNDHKJBFJ.CLPIBAHMDDP);
		uint num = EABNDHKJBFJ.GGDJBLMKGIH[0];
		LKPKEOCIFAI.DGINJBPBGEM.GetDataById(num);
		if (!Singleton<JPNCPBHPNLA>.Instance.GDJKHEBFJDJ.ContainsKey(BLBAOLKJKLI.GLMHFKJLMDP))
		{
			Debug.LogError($"没有找到改造数据, gunId:{BLBAOLKJKLI.GLMHFKJLMDP}");
		}
		else
		{
			FKIDEILELHL = Singleton<JPNCPBHPNLA>.Instance.GDJKHEBFJDJ.get_Item(BLBAOLKJKLI.GLMHFKJLMDP);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FHHANAADJIE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnEffect1");
		HDKDHHCEKKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnEffect2");
		KCALLPGJFFH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpConsume");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		LKGJEJHCJJB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnRenovation");
		OOIPMKOBOMB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpContent");
		ELHMPAGCFIJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgPic");
		BAHHCIAALGJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgPic_1");
		FDDLDACIDGD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Item");
		OHIGHHDHOOC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpConditions");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void EGEKMLOGOHN()
	{
		PJOKPBJCEIJ.FFNEGJMKDPD = true;
		PJOKPBJCEIJ.CEODOBPNNNB = BLBAOLKJKLI.GLMHFKJLMDP;
		PJOKPBJCEIJ.ICDKOAKFLGO(PJOKPBJCEIJ.IBHEFAGGOHF.UIGachaPreview);
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.2f, () =>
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
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PJOKPBJCEIJ.DIOKCGDFONC();
		Singleton<JPNCPBHPNLA>.Instance.IIFFGMBCFFD(BLBAOLKJKLI.GLMHFKJLMDP);
		BarrackHelper.JPDJAOLLJPE.JGILMGLBKIK(HBEMDBMDAOB: false);
		PJOKPBJCEIJ.AGLCFCFLHEA();
		PJOKPBJCEIJ.PIHBFKGNJDB = PJOKPBJCEIJ.IBHEFAGGOHF.UIChrOverview;
		if (MMCIMBBDCPD.CEGOMBCLFEM is INAEELMAPPM bLBAOLKJKLI)
		{
			PJOKPBJCEIJ.PIHBFKGNJDB = bLBAOLKJKLI.NKDDOIAODFF;
			BLBAOLKJKLI = bLBAOLKJKLI;
		}
		EABNDHKJBFJ = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(BLBAOLKJKLI.GLMHFKJLMDP);
		List<uint> list = Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(BLBAOLKJKLI.GLMHFKJLMDP);
		KMLMJHHCEGN = list.get_Item(0);
		Singleton<KPAPOJAFCEN>.Instance.CDODJDILIDJ(Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(KMLMJHHCEGN));
		KOHOOBALENF.LDKOOJIPNPH();
		Singleton<KPAPOJAFCEN>.Instance.OEEGIHNKBGK(ECACABAAFDJ: true);
	}

	[CompilerGenerated]
	private void JDOGDILLDMO(int IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrRenovationLoadingDialog, BLBAOLKJKLI.GLMHFKJLMDP);
		}
	}

	protected override float JOAAKFCOFED()
	{
		return 0.01f;
	}

	protected override float GOHGCLHMAKJ()
	{
		return 0.01f;
	}

	[CompilerGenerated]
	private void COFEKJCPLLE()
	{
		NNHIIEKMBGE();
	}

	[CompilerGenerated]
	private void KGEGCFIMMEM()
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

	[CompilerGenerated]
	private void DKJICGIIJDP()
	{
		MOAKBIOEFPK();
	}
}
