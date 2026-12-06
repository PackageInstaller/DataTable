using System.Collections.Generic;

public class ComScreenItemV2ESWeaponSkinChr : ComScreenItemV2
{
	private List<uint> BFPFFDAJJBF = new List<uint>();

	private List<uint> CGJMMCMDOEJ = new List<uint>();

	private List<GDHFFAEIJEA> IJFDDIHHJAI;

	public override string APPKJGCOPBM => "ESWeaponSkinChrSortType";

	protected override object EJJBANCKJDH
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		BFPFFDAJJBF = (JPFCMHEDDEJ as List<uint>) ?? new List<uint>();
		BGOCJPLNEIP();
	}

	private static int JICNJOMMOPB(uint AEAHKABGCPH, uint ANMGKJAKFLC)
	{
		uint num = (uint)(((int?)LKPKEOCIFAI.GEMJPDLAIME.GetDataById(AEAHKABGCPH, ignoreEmpty: true)?.HDLBLNMJEIF) ?? (-1));
		uint value = (uint)(((int?)LKPKEOCIFAI.GEMJPDLAIME.GetDataById(ANMGKJAKFLC, ignoreEmpty: true)?.HDLBLNMJEIF) ?? (-1));
		int num2 = num.CompareTo(value);
		if (num2 == 0)
		{
			return AEAHKABGCPH.CompareTo(ANMGKJAKFLC);
		}
		return num2;
	}

	public override object FNOOFEDENDP()
	{
		return CGJMMCMDOEJ;
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		BFODLAFCLJK();
		for (int i = 0; i < IJFDDIHHJAI.Count; i++)
		{
			GDHFFAEIJEA gDHFFAEIJEA = IJFDDIHHJAI.get_Item(i);
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)gDHFFAEIJEA.ECELNMCINFH);
			pDHNMMKJDLN.MHCBHMHCEJC(gDHFFAEIJEA.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)gDHFFAEIJEA.ECELNMCINFH);
		}
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		if (SortId == 101002)
		{
			CGJMMCMDOEJ.Sort(MAGNNJPNIAJ);
		}
		else
		{
			CGJMMCMDOEJ.Sort(JICNJOMMOPB);
		}
		if (IsReverse)
		{
			CGJMMCMDOEJ.Reverse();
		}
	}

	private static int MAGNNJPNIAJ(uint AEAHKABGCPH, uint ANMGKJAKFLC)
	{
		int num = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(AEAHKABGCPH, ignoreEmpty: true)?.LLHOLOLDGHL ?? 0;
		int num2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(ANMGKJAKFLC, ignoreEmpty: true)?.LLHOLOLDGHL ?? 0;
		if (num != num2)
		{
			return num2.CompareTo(num);
		}
		return JICNJOMMOPB(AEAHKABGCPH, ANMGKJAKFLC);
	}

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		HDOBCLLKPOF(DOPNDNCHIAB: false);
		IJFDDIHHJAI = new List<GDHFFAEIJEA>
		{
			new GDHFFAEIJEA
			{
				ECELNMCINFH = ECELNMCINFH.EsDefault,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH(2013052).EIMFKKINHMG.EFBNCCHMFCE
			},
			new GDHFFAEIJEA
			{
				ECELNMCINFH = ECELNMCINFH.Rank,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH(101002).EIMFKKINHMG.EFBNCCHMFCE
			}
		};
		OBIBHNGNHKN();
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

	private void BGOCJPLNEIP()
	{
		CGJMMCMDOEJ = new List<uint>(BFPFFDAJJBF);
		LGCNDICBEGJ();
	}

	public override void AKHPANHMLIF()
	{
		if (IJFDDIHHJAI == null || IJFDDIHHJAI.Count <= 0)
		{
			return;
		}
		GDHFFAEIJEA oIAPNLFMIFI = IJFDDIHHJAI.get_Item(0);
		for (int i = 0; i < IJFDDIHHJAI.Count; i++)
		{
			if (IJFDDIHHJAI.get_Item(i).BJHIGAPDGBP == SortId)
			{
				oIAPNLFMIFI = IJFDDIHHJAI.get_Item(i);
				break;
			}
		}
		OIBPFMIJDFM(oIAPNLFMIFI);
		BGOCJPLNEIP();
		base.AKHPANHMLIF();
	}

	public override void OBIBHNGNHKN()
	{
		SortId = GameSettingConfig.GetInt(APPKJGCOPBM, 2013052);
		if (SortId != 2013052 && SortId != 101002)
		{
			SortId = 2013052;
		}
	}
}
