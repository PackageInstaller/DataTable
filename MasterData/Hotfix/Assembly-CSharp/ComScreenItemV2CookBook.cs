using System;
using System.Collections.Generic;
using System.Linq;

public class ComScreenItemV2CookBook : ComScreenItemV2
{
	public enum LLABLFGGCNK
	{
		DineTypeIndex,
		PropertyIndex
	}

	public enum MGEGPMMEHNN
	{
		EatNow = 803212,
		EatLater
	}

	private int PPNIHCFDJCA;

	private int FKBNKGOOJGB;

	private List<BDPBNDNFJPO> BFPFFDAJJBF = new List<BDPBNDNFJPO>();

	private List<BDPBNDNFJPO> LAPKPCBLCJN;

	private List<ACGDJJCAJNG> GNGALNHMJDB;

	private static List<int> NEGCEGNAPFC;

	private static List<int> PDAGFKBIOAP;

	public override string APPKJGCOPBM => "CookBookSortType";

	protected override object EJJBANCKJDH => GNGALNHMJDB;

	public override object FNOOFEDENDP()
	{
		List<BDPBNDNFJPO> list = new List<BDPBNDNFJPO>();
		foreach (BDPBNDNFJPO item in LAPKPCBLCJN)
		{
			list.Add(item);
		}
		return list;
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		BFPFFDAJJBF = new List<BDPBNDNFJPO>(JPFCMHEDDEJ as List<BDPBNDNFJPO>);
		LAPKPCBLCJN = (List<BDPBNDNFJPO>)JPFCMHEDDEJ;
		HJGEEPHJFBJ();
		LGCNDICBEGJ();
	}

	protected virtual bool DMJFKAFGGKF(BDPBNDNFJPO PDNKENOEABP)
	{
		if (CEONKPCCCBO.ENAIADAGBCM(0, JPJKFIPELPL(PDNKENOEABP)))
		{
			return CEONKPCCCBO.ENAIADAGBCM(1, PDNKENOEABP.IPCKAMJCENM());
		}
		return false;
	}

	public override void AKHPANHMLIF()
	{
		if (GNGALNHMJDB.Count > 0)
		{
			SortId = GNGALNHMJDB.get_Item(0).BJHIGAPDGBP;
			OIBPFMIJDFM(GNGALNHMJDB.get_Item(0));
		}
	}

	public override void MPCNKJNKGOL()
	{
		IsDown = false;
		mBtn_TypeScreen.gameObject.SetActive(value: false);
		GNGALNHMJDB = new List<ACGDJJCAJNG>();
		foreach (IOCPCDJMGIB value in Enum.GetValues(typeof(IOCPCDJMGIB)))
		{
			GNGALNHMJDB.Add(new ACGDJJCAJNG
			{
				IOCPCDJMGIB = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
			});
		}
		OBIBHNGNHKN();
	}

	public override void HDEPLPCJLMC()
	{
		base.HDEPLPCJLMC();
		CEONKPCCCBO.AFEFMOJEIME(0, PPNIHCFDJCA);
		CEONKPCCCBO.AFEFMOJEIME(1, FKBNKGOOJGB);
	}

	public unsafe override void FHOBNHJEANN()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF4*/;
	}

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		base.AMKMDIKFMGE(LCHDHKPOFMB);
		GNGALNHMJDB = (List<ACGDJJCAJNG>)LCHDHKPOFMB;
		SortId = GNGALNHMJDB.get_Item(0).BJHIGAPDGBP;
		AKHPANHMLIF();
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		IOCPCDJMGIB sortId = (IOCPCDJMGIB)SortId;
		if (sortId != IOCPCDJMGIB.CookBook)
		{
			return;
		}
		if (IsReverse)
		{
			LAPKPCBLCJN = (from d in LAPKPCBLCJN
				orderby d.AMOAPPGEFKK descending, d.BJHIGAPDGBP descending
				select d).ToList();
		}
		else
		{
			LAPKPCBLCJN = (from d in LAPKPCBLCJN
				orderby d.AMOAPPGEFKK descending, d.BJHIGAPDGBP
				select d).ToList();
		}
	}

	public override void HEFKDEGEPCJ()
	{
		PPNIHCFDJCA = CEONKPCCCBO.NEIGHNDNDKE(0);
		FKBNKGOOJGB = CEONKPCCCBO.NEIGHNDNDKE(1);
		ONNDFDHEBOP();
		bool flag = PPNIHCFDJCA != 0 || FKBNKGOOJGB != 0;
		FilterId = (flag ? 1 : 0);
		IJHGKFFMLLP(flag, "", DEBDEHJEODA: false);
		LGCNDICBEGJ();
		FIJIBCGDPBJ();
	}

	private int JPJKFIPELPL(BDPBNDNFJPO PDNKENOEABP)
	{
		if (PDNKENOEABP.OENBIMHBMAG > 2)
		{
			return 803213;
		}
		return 803212;
	}

	public override void OBIBHNGNHKN()
	{
		SortId = GameSettingConfig.GetInt(APPKJGCOPBM, 250048);
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (ACGDJJCAJNG item in GNGALNHMJDB)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(item.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == item.BJHIGAPDGBP);
		}
	}

	protected void ILACKLKNCEB()
	{
		PDAGFKBIOAP = new List<int>();
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(803262);
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		list.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0, GetInstanceID()));
		Array values = Enum.GetValues(typeof(MGEGPMMEHNN));
		for (int i = 0; i < values.Length; i++)
		{
			int num = (int)values.GetValue(i);
			string bKEKLECCHAF2 = HOMJKCMHFCE.OEFJKLGKDEC(num);
			PDAGFKBIOAP.Add(num);
			list.Add(new DMCIOPEEOME(i + 1, bKEKLECCHAF2, num, GetInstanceID()));
		}
		CEONKPCCCBO.KJMNDLGGJFB(0, list, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(0, 0);
	}

	private void ONNDFDHEBOP()
	{
		if (PPNIHCFDJCA == 0 && FKBNKGOOJGB == 0)
		{
			LAPKPCBLCJN = new List<BDPBNDNFJPO>(BFPFFDAJJBF);
			return;
		}
		LAPKPCBLCJN.Clear();
		foreach (BDPBNDNFJPO item in BFPFFDAJJBF)
		{
			if (DMJFKAFGGKF(item))
			{
				LAPKPCBLCJN.Add(item);
			}
		}
		ICGIBJMKKJL.HCACLDKOOCC($"筛选结果数量：{LAPKPCBLCJN.Count}");
	}

	private void MGHEPGBILNC()
	{
		NEGCEGNAPFC = new List<int>();
		JPKBLHJDOAI gCHCHHOLLNH = LKPKEOCIFAI.FJHELPGOLFH(803263).NHIJNFCHPLL;
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = LKPKEOCIFAI.FJHELPGOLFH(80044).NHIJNFCHPLL.EFBNCCHMFCE;
		list.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0, GetInstanceID()));
		List<OAPANLGLCNK> list2 = LKPKEOCIFAI.ELEPFBKBDFO.GetList();
		for (int i = 0; i < list2.Count; i++)
		{
			NEGCEGNAPFC.Add((int)list2.get_Item(i).IHCHOJFOAAJ);
			list.Add(new DMCIOPEEOME(i + 1, list2.get_Item(i).ALODDBLOHII?.EFBNCCHMFCE ?? "", (int)list2.get_Item(i).IHCHOJFOAAJ, GetInstanceID()));
		}
		CEONKPCCCBO.KJMNDLGGJFB(1, list, JPKBLHJDOAI.MEKONCAOKFG(gCHCHHOLLNH));
		CEONKPCCCBO.AFEFMOJEIME(1, 0);
	}

	public override void EAIBEJKLNHH()
	{
		ILACKLKNCEB();
		MGHEPGBILNC();
	}

	public override void MAPDNMHOMOA()
	{
		base.MAPDNMHOMOA();
		LAPKPCBLCJN.Clear();
		LAPKPCBLCJN.AddRange(BFPFFDAJJBF);
		PPNIHCFDJCA = 0;
		FKBNKGOOJGB = 0;
	}
}
