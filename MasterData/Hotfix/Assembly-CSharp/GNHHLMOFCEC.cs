using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GNHHLMOFCEC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum LIDIICAHPEO
	{
		Origin = 1,
		RepalceableModel,
		WeaponSkinNormal,
		WeaponSkinEffect
	}

	public class GNHFFGNCPFF
	{
		public OOEDOMCFFAM JIHOPHMLMEB;

		public LIDIICAHPEO GPKFJNBHPEA;

		public GNHFFGNCPFF(OOEDOMCFFAM JKKGCLPPBLH, LIDIICAHPEO NIBPJNFAFLJ = LIDIICAHPEO.Origin)
		{
			JIHOPHMLMEB = JKKGCLPPBLH;
			GPKFJNBHPEA = NIBPJNFAFLJ;
		}
	}

	private OOEDOMCFFAM LLJHKLCNPBL;

	private LIDIICAHPEO PJAPABLNBMF;

	private List<GPHJJHJIEEO> PDNEBBJGLFG = new List<GPHJJHJIEEO>();

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform GDBADMBODGN;

	private RectTransform AMHIJDNANLG;

	private Text LDIMAGLOLCN;

	private Text POLLHGLNHMB;

	private Button GDAFPBPJKPG;

	private Animator IIELBLPBLKC;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private Text IKHGAPJKBNG;

	private ScrollListChild FDPDBEDDCJL;

	private RectTransform EFBGLJOAAEH;

	private RectTransform GMNCIMPCOIJ;

	private ScrollListChild ILFJMIBAGAF;

	private ScrollRect DKGJBJIGFOP;

	private RectTransform KMEGFJJDOBA;

	private RectTransform GKLHNIFCBJK;

	private Image MDHHLFAEFCC;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDBADMBODGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_All");
		AMHIJDNANLG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Several");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		IKHGAPJKBNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextFit_Content");
		FDPDBEDDCJL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_GrpCurrency");
		EFBGLJOAAEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Part");
		GMNCIMPCOIJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ContentPart");
		ILFJMIBAGAF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ContentPart");
		DKGJBJIGFOP = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpTextList");
		KMEGFJJDOBA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PsNavRoot");
		GKLHNIFCBJK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponPaint");
		MDHHLFAEFCC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeaponPaint");
	}

	[CompilerGenerated]
	private void FBAPIKMFLMF()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	public GNHHLMOFCEC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		CNOHNAMNMAB();
		PKBKGFGNFBL();
	}

	[CompilerGenerated]
	private void GJFMCOOGILP()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void FOOKPONNEOM()
	{
		Transform transform = ILFJMIBAGAF.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		int num = 0;
		EHNKCJFKNHE dataById = LKPKEOCIFAI.GDBEAAGJCAJ.GetDataById(LLJHKLCNPBL.BJHIGAPDGBP);
		if (dataById == null)
		{
			LoggerHelper.Error($"UIChrSkinDescriptionDialog partsTypeListData == null clothId: {LLJHKLCNPBL.BJHIGAPDGBP}");
			return;
		}
		foreach (uint item in dataById.LGEEEPBGCFA.ToList())
		{
			Transform transform2 = null;
			transform2 = ((transform.childCount <= num) ? ILFJMIBAGAF.GHHMGPGKEBD() : transform.GetChild(num));
			GPHJJHJIEEO gPHJJHJIEEO = null;
			if (num < PDNEBBJGLFG.Count)
			{
				gPHJJHJIEEO = PDNEBBJGLFG.get_Item(num);
			}
			else
			{
				gPHJJHJIEEO = new GPHJJHJIEEO(transform2);
				PDNEBBJGLFG.Add(gPHJJHJIEEO);
			}
			gPHJJHJIEEO.PKBKGFGNFBL(new GPHJJHJIEEO.HFLHDDCGLDH(item));
			transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
			num++;
		}
		DKGJBJIGFOP.verticalNormalizedPosition = 1f;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		PDNEBBJGLFG.Clear();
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			GNHFFGNCPFF gNHFFGNCPFF = (GNHFFGNCPFF)MMCIMBBDCPD.CEGOMBCLFEM;
			LLJHKLCNPBL = gNHFFGNCPFF.JIHOPHMLMEB;
			PJAPABLNBMF = gNHFFGNCPFF.GPKFJNBHPEA;
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CNOHNAMNMAB()
	{
		CPCHHGOFGPK.JPPFKIJODAG(GDAFPBPJKPG.gameObject, () =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		});
		CPCHHGOFGPK.JPPFKIJODAG(MDOKDHOMPNJ.gameObject, () =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		});
	}

	private void PKBKGFGNFBL()
	{
		GDBADMBODGN.KJKHOEOBEPE(JLDANEKNAAH: false);
		AMHIJDNANLG.KJKHOEOBEPE(JLDANEKNAAH: false);
		EFBGLJOAAEH.KJKHOEOBEPE(JLDANEKNAAH: false);
		GMNCIMPCOIJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		GKLHNIFCBJK.KJKHOEOBEPE(JLDANEKNAAH: false);
		EBPOFLJGDIC.BKHIIOLAPEG(KMEGFJJDOBA);
		if (PJAPABLNBMF == LIDIICAHPEO.Origin)
		{
			if (LLJHKLCNPBL.EEFGDPDICBM == 1)
			{
				IKHGAPJKBNG.text = HOMJKCMHFCE.OEFJKLGKDEC(230014);
				POLLHGLNHMB.text = HOMJKCMHFCE.OEFJKLGKDEC(230012);
				GDBADMBODGN.KJKHOEOBEPE(JLDANEKNAAH: false);
				AMHIJDNANLG.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else if (LLJHKLCNPBL.EEFGDPDICBM == 2)
			{
				IKHGAPJKBNG.text = HOMJKCMHFCE.OEFJKLGKDEC(230013);
				POLLHGLNHMB.text = HOMJKCMHFCE.OEFJKLGKDEC(230011);
				GDBADMBODGN.KJKHOEOBEPE(JLDANEKNAAH: true);
				AMHIJDNANLG.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		else if (PJAPABLNBMF == LIDIICAHPEO.RepalceableModel)
		{
			GDBADMBODGN.KJKHOEOBEPE(JLDANEKNAAH: false);
			AMHIJDNANLG.KJKHOEOBEPE(JLDANEKNAAH: false);
			EFBGLJOAAEH.KJKHOEOBEPE(JLDANEKNAAH: true);
			GMNCIMPCOIJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			EBPOFLJGDIC.GPOJEDNBGIM(KMEGFJJDOBA);
			POLLHGLNHMB.text = HOMJKCMHFCE.OEFJKLGKDEC(520002);
			IKHGAPJKBNG.text = HOMJKCMHFCE.OEFJKLGKDEC(520003);
			FOOKPONNEOM();
		}
		else if (PJAPABLNBMF == LIDIICAHPEO.WeaponSkinEffect)
		{
			GKLHNIFCBJK.KJKHOEOBEPE(JLDANEKNAAH: true);
			IKHGAPJKBNG.text = HOMJKCMHFCE.OEFJKLGKDEC(450090);
			POLLHGLNHMB.text = HOMJKCMHFCE.OEFJKLGKDEC(450089);
			MDHHLFAEFCC.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/GeneralUI/Icon_WeaponPaint_Effect"));
		}
		else if (PJAPABLNBMF == LIDIICAHPEO.WeaponSkinNormal)
		{
			GKLHNIFCBJK.KJKHOEOBEPE(JLDANEKNAAH: true);
			IKHGAPJKBNG.text = HOMJKCMHFCE.OEFJKLGKDEC(450088);
			POLLHGLNHMB.text = HOMJKCMHFCE.OEFJKLGKDEC(450087);
			MDHHLFAEFCC.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/GeneralUI/Icon_WeaponPaint"));
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
