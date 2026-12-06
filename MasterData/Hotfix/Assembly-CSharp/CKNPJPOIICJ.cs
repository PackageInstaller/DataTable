using System.Collections.Generic;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CKNPJPOIICJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private CAHNNGEOBAG KLBAGJAAHKG;

	private CMLHOIOJBHA LKMLFKCBOPF;

	private List<uint> OKDEHDKKINM = new List<uint>();

	private List<BHBJCPPKNLF> GKAAMBIKPGG = new List<BHBJCPPKNLF>();

	private BHBJCPPKNLF MKGPPGEGBHE;

	private List<KOCIKHMJMAF> AECHIOGAIEE = new List<KOCIKHMJMAF>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Text DCLHIBHKHKB;

	private UIRichText IKJBHMPEFEE;

	private ScrollListChild BHBEOKFGEAN;

	private ScrollListChild KHBBNAHGNEK;

	private RectTransform BHKFELNABHN;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MPOAKOBGLAA();
		LDNMOAFHJPK();
		LAIIOADNGGC();
		KMGKOBJIBMH();
	}

	private void KMGKOBJIBMH()
	{
		foreach (BHBJCPPKNLF item in GKAAMBIKPGG)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int i = 0; i < OKDEHDKKINM.Count; i++)
		{
			BHBJCPPKNLF bHBJCPPKNLF;
			if (i < GKAAMBIKPGG.Count)
			{
				bHBJCPPKNLF = GKAAMBIKPGG.get_Item(i);
			}
			else
			{
				bHBJCPPKNLF = new BHBJCPPKNLF(BHBEOKFGEAN.GHHMGPGKEBD());
				GKAAMBIKPGG.Add(bHBJCPPKNLF);
			}
			bHBJCPPKNLF.PKBKGFGNFBL(OKDEHDKKINM.get_Item(i), OFNECNFKNGC);
			bHBJCPPKNLF.AGHHMENBCAK(IDJOLHPECMD: true);
		}
		if (GKAAMBIKPGG.Count > 0)
		{
			OFNECNFKNGC(GKAAMBIKPGG.get_Item(0));
		}
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void KJNLJOIOPLE()
	{
		if (MKGPPGEGBHE == null)
		{
			return;
		}
		PICCAADLCED dataById = LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(MKGPPGEGBHE.PFDKINCBHEG);
		List<uint> list = new List<uint> { dataById.EABIIIPHOIB, dataById.EDOPELMMMDO, dataById.NLEDEMNNOGJ };
		foreach (KOCIKHMJMAF item in AECHIOGAIEE)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) != 0)
			{
				KOCIKHMJMAF kOCIKHMJMAF;
				if (i < AECHIOGAIEE.Count)
				{
					kOCIKHMJMAF = AECHIOGAIEE.get_Item(i);
				}
				else
				{
					kOCIKHMJMAF = new KOCIKHMJMAF(KHBBNAHGNEK.GHHMGPGKEBD());
					AECHIOGAIEE.Add(kOCIKHMJMAF);
				}
				kOCIKHMJMAF.OEHEAAEPNHH(list.get_Item(i), (AENJCKGJCKF)i, JIOKPHGKJFI: false, JFOKJABCBND: false, JNDKFFBEPID: false, FJDGEMIHGEC: false);
				kOCIKHMJMAF.AGHHMENBCAK(IDJOLHPECMD: true);
			}
		}
	}

	private void OFNECNFKNGC(BHBJCPPKNLF OIAPNLFMIFI)
	{
		if (MKGPPGEGBHE != null)
		{
			MKGPPGEGBHE.NKKEJDKGIKJ(GFDABLKFBKG: false);
		}
		MKGPPGEGBHE = OIAPNLFMIFI;
		MKGPPGEGBHE.NKKEJDKGIKJ(GFDABLKFBKG: true);
		KJNLJOIOPLE();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void MPOAKOBGLAA()
	{
		GDAFPBPJKPG.HNHNMLLJGOI(PMFPKGHKKNI);
		MDOKDHOMPNJ.HNHNMLLJGOI(PMFPKGHKKNI);
	}

	private void LAIIOADNGGC()
	{
		if (LKMLFKCBOPF == null)
		{
			return;
		}
		FCBLEOHLHAC dataById = LKPKEOCIFAI.MBDNBGBMPNC.GetDataById(LKMLFKCBOPF.NGMEDAMHPFP);
		if (dataById != null)
		{
			foreach (uint item2 in dataById.BJHIGAPDGBP)
			{
				APGGICGMPKM dataById2 = LKPKEOCIFAI.DDCDCOBBGPD.GetDataById(item2);
				if (!OKDEHDKKINM.Contains(dataById2.LMCLLHKLKJH))
				{
					OKDEHDKKINM.Add(dataById2.LMCLLHKLKJH);
				}
			}
		}
		if (!string.IsNullOrEmpty(LKMLFKCBOPF.AAJHMPGJCEK))
		{
			string[] array = LKMLFKCBOPF.AAJHMPGJCEK.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				uint item = uint.Parse(array[i].Split(',')[1]);
				if (!OKDEHDKKINM.Contains(item))
				{
					OKDEHDKKINM.Add(item);
				}
			}
		}
		OKDEHDKKINM.Sort();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public CKNPJPOIICJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		KLBAGJAAHKG = BLBAOLKJKLI.CEGOMBCLFEM as CAHNNGEOBAG;
		if (KLBAGJAAHKG != null)
		{
			LKMLFKCBOPF = LKPKEOCIFAI.FMIHJIFBKFO.GetDataById(KLBAGJAAHKG.FGFDEEDIBAO);
		}
	}

	private void LDNMOAFHJPK()
	{
		if (KLBAGJAAHKG != null)
		{
			BHKFELNABHN.KJKHOEOBEPE(JLDANEKNAAH: false);
			IAECLCFMGFI dataById = LKPKEOCIFAI.GJNPILPNENE.GetDataById(KLBAGJAAHKG.JDBMGCFJKPC, ignoreEmpty: true);
			if (dataById != null)
			{
				DCLHIBHKHKB.text = dataById.NMINKOKIIGE.EFBNCCHMFCE;
				IKJBHMPEFEE.text = dataById.BFMLOLHOLPC.EFBNCCHMFCE;
				BHKFELNABHN.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		IKJBHMPEFEE = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mUIRichText_Text_Des");
		BHBEOKFGEAN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_EnemyHead");
		KHBBNAHGNEK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_EnemySkill");
		BHKFELNABHN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEffect");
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

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (int)(uint)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error near IL_0007: Unknown opcode: 0xA6*/;
	}
}
