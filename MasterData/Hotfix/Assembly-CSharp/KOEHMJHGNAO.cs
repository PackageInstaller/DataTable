using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KOEHMJHGNAO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum AEMGJKOELGL
	{
		Normal,
		Expert
	}

	public class HAGKHMJNFME
	{
		public uint GLMHFKJLMDP;

		public int EFKNBCHENAL;

		public AEMGJKOELGL GGFKMNJJDLE;

		public HAGKHMJNFME()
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

	private HAGKHMJNFME BLBAOLKJKLI;

	private AEMGJKOELGL AGDKACAPABM;

	private List<KBGJGIPFKBL> FAEKHLEDKIL = new List<KBGJGIPFKBL>();

	private List<BDKHGOHEIIE> ECCMKIJOJND = new List<BDKHGOHEIIE>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild KAJIADBBMCL;

	private ScrollListChild CAGOOGALKNF;

	private RectTransform HALNIBGOJOJ;

	private RectTransform FDGMJIGJCNC;

	private Button IJKNLOEJHLO;

	private Button POLEHHNIALJ;

	private Text GAPBBEOBNKF;

	private Text ALECGJNLLNK;

	private SmoothMask CIGGFMFNPDC;

	private SuperGridScrollerController CMKMNMPAKDE;

	private RectTransform OLGDMGHBKJF;

	private Text DOAJLEEHMAH;

	private HFGECEDBIFI IADCFBGBEMO => Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE(OPAIOHOAACK.DarKovTeamShow) as HFGECEDBIFI;

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		EKIKGPDNBAP();
	}

	protected override void FALCDMCOLAO()
	{
		IADCFBGBEMO?.NMHHAIKKICJ(HKNPDLOGGMM.CloseUp, BLBAOLKJKLI.EFKNBCHENAL);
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

	private void DNBBEIKFFEO()
	{
		CMKMNMPAKDE.PLPAJEHLGFB = BGAHMILEJIC;
		CMKMNMPAKDE.FNDPOPNPFMI = COKCIHLBONM;
	}

	private void DLOFEACKEEJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = FFIHABJCMFF;
		MHCKECCEIAH.DCCGIKDBLPO(IJKNLOEJHLO).onClick = AFIBPABOBBA;
		MHCKECCEIAH.DCCGIKDBLPO(POLEHHNIALJ).onClick = GPPOOGKMLAG;
	}

	private void DJOEGMNOFKB()
	{
		FDGMJIGJCNC.KJKHOEOBEPE(JLDANEKNAAH: true);
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(BLBAOLKJKLI.GLMHFKJLMDP);
		_ = eOICOPLMKAL?.LLAAIHEOMDD;
		bool flag = eOICOPLMKAL != null && eOICOPLMKAL.LLAAIHEOMDD >= eOICOPLMKAL.BAIDNFJACHE;
		OLGDMGHBKJF.KJKHOEOBEPE(!flag);
		DOAJLEEHMAH.text = HOMJKCMHFCE.OEFJKLGKDEC(2013027);
		KAJIADBBMCL.PNIJEOPHBEE();
		ECCMKIJOJND.Clear();
		List<OFILAKCDFLK> list = Singleton<LOFJLNJOJHC>.Instance.OIFNDOOCJNP(BLBAOLKJKLI.GLMHFKJLMDP);
		for (int i = 1; i <= 6; i++)
		{
			BDKHGOHEIIE bDKHGOHEIIE = new BDKHGOHEIIE(KAJIADBBMCL.DADLGCOOECC());
			bDKHGOHEIIE.PKBKGFGNFBL(BLBAOLKJKLI.GLMHFKJLMDP, list.get_Item(i - 1));
			bDKHGOHEIIE.BNKAGKMIEAJ(flag);
			ECCMKIJOJND.Add(bDKHGOHEIIE);
		}
	}

	private void BGAHMILEJIC(int JFDBEBMJNEE, LoopGridViewItem BPNAMLNEDMJ)
	{
		(BPNAMLNEDMJ.DMLAAAJAFLL as FCKCGHDJJBO).PKBKGFGNFBL(FAEKHLEDKIL.get_Item(JFDBEBMJNEE), JFDBEBMJNEE);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		HALNIBGOJOJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpExperience");
		FDGMJIGJCNC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpStageUp");
		IJKNLOEJHLO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnStageUp");
		POLEHHNIALJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnExperience");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		CIGGFMFNPDC = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_Progress");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		OLGDMGHBKJF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpExplain");
		DOAJLEEHMAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextDes");
	}

	private void AFIBPABOBBA(GameObject PJIBLJBPEAO)
	{
		AGDKACAPABM = AEMGJKOELGL.Normal;
		EKIKGPDNBAP();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void EKIKGPDNBAP()
	{
		IJKNLOEJHLO.interactable = true;
		POLEHHNIALJ.interactable = true;
		HALNIBGOJOJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		FDGMJIGJCNC.KJKHOEOBEPE(JLDANEKNAAH: false);
		switch (AGDKACAPABM)
		{
		case AEMGJKOELGL.Normal:
			IJKNLOEJHLO.interactable = false;
			DJOEGMNOFKB();
			break;
		case AEMGJKOELGL.Expert:
			POLEHHNIALJ.interactable = false;
			FOAJCFPEKNE();
			break;
		}
	}

	private void COKCIHLBONM(LoopGridViewItem BPNAMLNEDMJ)
	{
		FCKCGHDJJBO iMBDBDFDNLH = new FCKCGHDJJBO(BPNAMLNEDMJ.HEBBAPGFALO);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
		DNBBEIKFFEO();
	}

	private void FOAJCFPEKNE()
	{
		HALNIBGOJOJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		FAEKHLEDKIL = Singleton<LOFJLNJOJHC>.Instance.HPBNCOHMLAE(BLBAOLKJKLI.GLMHFKJLMDP);
		CMKMNMPAKDE.FHFAPLPACHG(FAEKHLEDKIL.Count);
		CMKMNMPAKDE.OOBMAFNFHCM();
		uint eKMMPLAMKFN = Singleton<MHJIIPMGNOD>.Instance.EGMHLHNBHIH(BLBAOLKJKLI.GLMHFKJLMDP)?.CNOHFKPNGPH ?? 0;
		uint num = Singleton<LOFJLNJOJHC>.Instance.GIBEMKIODHE(eKMMPLAMKFN);
		GAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(400078, num);
		var (num2, num3) = Singleton<LOFJLNJOJHC>.Instance.HPLFDDEBIKD(eKMMPLAMKFN);
		ALECGJNLLNK.text = $"{num2}/{num3}";
		CIGGFMFNPDC.FillAmount = Singleton<LOFJLNJOJHC>.Instance.OIIKPBCLOIE(eKMMPLAMKFN);
		OLGDMGHBKJF.KJKHOEOBEPE(num < FAEKHLEDKIL.Count);
		DOAJLEEHMAH.text = HOMJKCMHFCE.OEFJKLGKDEC(2013050);
	}

	public KOEHMJHGNAO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		NGHOELNANMG = true;
		this.BLBAOLKJKLI = (HAGKHMJNFME)BLBAOLKJKLI.CEGOMBCLFEM;
		AGDKACAPABM = this.BLBAOLKJKLI.GGFKMNJJDLE;
	}

	private void FFIHABJCMFF(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	protected override float JOAAKFCOFED()
	{
		return 0.01f;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void GPPOOGKMLAG(GameObject PJIBLJBPEAO)
	{
		AGDKACAPABM = AEMGJKOELGL.Expert;
		EKIKGPDNBAP();
	}

	protected override float GOHGCLHMAKJ()
	{
		return 0.01f;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void GDGJDDOJAAO()
	{
		HFGECEDBIFI hFGECEDBIFI = IADCFBGBEMO;
		if (hFGECEDBIFI == null)
		{
			Debug.LogError("UIESFormationStageUpPanel初始化失败：DarKovShowScene尚未加载完成。");
			return;
		}
		int jFDBEBMJNEE = Mathf.Clamp(BLBAOLKJKLI.EFKNBCHENAL, 0, 2);
		hFGECEDBIFI.POPMPEIKNMN(Singleton<LOFJLNJOJHC>.Instance.AKHAIKLNADO.FJJCGMPCCFB, HKNPDLOGGMM.OffsetCloseUp, jFDBEBMJNEE, MOLCMEBFGKM: true);
		hFGECEDBIFI.GJINABGLBKD(jFDBEBMJNEE);
	}
}
