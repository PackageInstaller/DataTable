using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OFKAKBLGDFM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private EOICOPLMKAL HFFBNOLPGEK;

	private HEGCPBKNPCI NPCCBAOBGJA;

	private MMOPEINPKMF OBBBGJMBOFL;

	private float FGBPHFOBPIL;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Button MDOKDHOMPNJ;

	private Button AHPKDCHMMLK;

	private ScrollListChild BCOGFCNNJGF;

	private ScrollListChild ODBIJHHEEID;

	private Image JLAOPHIJGLJ;

	private RectTransform EJGGFKJKHPB;

	private RectTransform LCJBOPKNICI;

	private Text ALECGJNLLNK;

	private Image GJMJBJBOALH;

	private Image HBNPALDAEOB;

	private Text MIFDJNKHAEC;

	private Button GDAFPBPJKPG;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	[CompilerGenerated]
	private void HNGIDAKDBMF(GameObject PJIBLJBPEAO)
	{
		if (HFFBNOLPGEK.GNJKHHNHNDO != null)
		{
			Singleton<CBKFICBBIIB>.Instance.HKJGFPBNLAN(HFFBNOLPGEK.OMPKIALFHKL);
			Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: false);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormGiftPanel);
			OBBAHOMKLNP();
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		LBCCEJJHPBL();
	}

	public OFKAKBLGDFM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		HFFBNOLPGEK = (EOICOPLMKAL)BLBAOLKJKLI.CEGOMBCLFEM;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BKLNOBHICGJ();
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void FPACMHCIAJP(GameObject PJIBLJBPEAO)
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

	private void LBCCEJJHPBL()
	{
		JLAOPHIJGLJ.sprite = APCFNMEIDEM.CEDEKFNOHFJ("Avatar", HFFBNOLPGEK.FFHKAFDGNAD.EIKDDGKKAMG);
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(HFFBNOLPGEK.KHPNDKKKENF.MOLMKCBPIAH);
		if (HFFBNOLPGEK.GNJKHHNHNDO != null)
		{
			EBOKHIFNPPP dataById = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(HFFBNOLPGEK.GNJKHHNHNDO.IKFEJIEOGIP);
			bool item = Singleton<CBKFICBBIIB>.Instance.LHKFHFBCIJK(HFFBNOLPGEK.OMPKIALFHKL).hasMax;
			BCOGFCNNJGF.gameObject.SetActive(value: true);
			BCOGFCNNJGF.PNIJEOPHBEE();
			NPCCBAOBGJA = new HEGCPBKNPCI(BCOGFCNNJGF.JBJILGPFMHJ());
			NPCCBAOBGJA.PKBKGFGNFBL(HFFBNOLPGEK);
			(uint nowShowExp, uint maxShowExp) tuple = Singleton<CBKFICBBIIB>.Instance.JNHEPGOODEC(HFFBNOLPGEK.OMPKIALFHKL);
			uint item2 = tuple.nowShowExp;
			uint item3 = tuple.maxShowExp;
			int num = Singleton<IPBMGBAOIHH>.Instance.OFICAGNHCAO(HFFBNOLPGEK.OMPKIALFHKL);
			int num2 = Singleton<IPBMGBAOIHH>.Instance.PNMALGNIKPF();
			ODBIJHHEEID.gameObject.SetActive(value: true);
			ODBIJHHEEID.PNIJEOPHBEE();
			OBBBGJMBOFL = new MMOPEINPKMF(ODBIJHHEEID.JBJILGPFMHJ());
			if (item)
			{
				LCJBOPKNICI.KJKHOEOBEPE(JLDANEKNAAH: false);
				EJGGFKJKHPB.KJKHOEOBEPE(JLDANEKNAAH: true);
				num = Singleton<IPBMGBAOIHH>.Instance.JPLKFLEEIIJ(num);
				num2 = Singleton<IPBMGBAOIHH>.Instance.JPLKFLEEIIJ(num2);
				OBBBGJMBOFL.MPMFKFDPKNM(num, num2);
			}
			else if (HFFBNOLPGEK.GNJKHHNHNDO.KEBPCGHDCNO >= dataById.KEBPCGHDCNO)
			{
				LCJBOPKNICI.KJKHOEOBEPE(JLDANEKNAAH: true);
				EJGGFKJKHPB.KJKHOEOBEPE(JLDANEKNAAH: false);
				OBBBGJMBOFL.AOEHIHKMOKG(num, num2);
			}
			else
			{
				LCJBOPKNICI.KJKHOEOBEPE(JLDANEKNAAH: false);
				EJGGFKJKHPB.KJKHOEOBEPE(JLDANEKNAAH: false);
				OBBBGJMBOFL.AOEHIHKMOKG(num, num2);
			}
			ALECGJNLLNK.text = $"{item2}/{item3}";
			GJMJBJBOALH.fillAmount = (float)item2 / (float)item3;
			MIFDJNKHAEC.text = $"{num}/{num2}";
			HBNPALDAEOB.fillAmount = (float)num / (float)num2;
			GJMJBJBOALH.color = BJELBPNBMGF.JPDCCPKBBJJ((item2 >= item3) ? "f0af14" : "EFEFEF");
			HBNPALDAEOB.color = BJELBPNBMGF.JPDCCPKBBJJ((num >= num2) ? "f0af14" : "EFEFEF");
		}
	}

	private void BKLNOBHICGJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (HFFBNOLPGEK.GNJKHHNHNDO != null)
			{
				Singleton<CBKFICBBIIB>.Instance.HKJGFPBNLAN(HFFBNOLPGEK.OMPKIALFHKL);
				Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: false);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormGiftPanel);
				OBBAHOMKLNP();
			}
		};
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		FGBPHFOBPIL += Time.deltaTime;
		if (FGBPHFOBPIL > 1f)
		{
			LBCCEJJHPBL();
			FGBPHFOBPIL = 0f;
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		BCOGFCNNJGF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpDormLoveVow");
		ODBIJHHEEID = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpVowProgress");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		EJGGFKJKHPB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Max");
		LCJBOPKNICI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tips");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GJMJBJBOALH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ExpBar");
		HBNPALDAEOB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ExpBar_1");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
	}
}
