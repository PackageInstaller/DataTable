using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;

public class ComScreenItemV2ESWeaponChr : ComScreenItemV2
{
	private List<uint> BFPFFDAJJBF = new List<uint>();

	private List<uint> CGJMMCMDOEJ = new List<uint>();

	private List<GDHFFAEIJEA> IJFDDIHHJAI;

	public override string APPKJGCOPBM => "ESWeaponChrSortType";

	protected override object EJJBANCKJDH
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		CGJMMCMDOEJ.Sort(KFFFOLPGEBE);
		if (IsReverse)
		{
			int num = 0;
			for (int i = 0; i < CGJMMCMDOEJ.Count && KGBPHOEKGGI(CGJMMCMDOEJ.get_Item(i)) >= 0; i++)
			{
				num++;
			}
			int num2 = CGJMMCMDOEJ.Count - num;
			if (num2 > 1)
			{
				CGJMMCMDOEJ.Reverse(num, num2);
			}
		}
	}

	public override void OBIBHNGNHKN()
	{
		SortId = 101002;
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

	public override object FNOOFEDENDP()
	{
		return CGJMMCMDOEJ;
	}

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		HDOBCLLKPOF(DOPNDNCHIAB: false);
		IJFDDIHHJAI = new List<GDHFFAEIJEA>
		{
			new GDHFFAEIJEA
			{
				ECELNMCINFH = ECELNMCINFH.Rank,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH(101002).EIMFKKINHMG.EFBNCCHMFCE
			}
		};
		OBIBHNGNHKN();
	}

	public override void AKHPANHMLIF()
	{
		if (IJFDDIHHJAI != null && IJFDDIHHJAI.Count > 0)
		{
			OIBPFMIJDFM(IJFDDIHHJAI.get_Item(0));
			BGOCJPLNEIP();
			base.AKHPANHMLIF();
		}
	}

	private void BGOCJPLNEIP()
	{
		CGJMMCMDOEJ = new List<uint>(BFPFFDAJJBF);
		LGCNDICBEGJ();
	}

	private int KFFFOLPGEBE(uint AEAHKABGCPH, uint ANMGKJAKFLC)
	{
		int num = KGBPHOEKGGI(AEAHKABGCPH);
		int num2 = KGBPHOEKGGI(ANMGKJAKFLC);
		if (num >= 0 && num2 >= 0)
		{
			return num.CompareTo(num2);
		}
		if (num >= 0)
		{
			return -1;
		}
		if (num2 >= 0)
		{
			return 1;
		}
		return MAGNNJPNIAJ(AEAHKABGCPH, ANMGKJAKFLC);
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

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		BFPFFDAJJBF = (JPFCMHEDDEJ as List<uint>) ?? new List<uint>();
		BGOCJPLNEIP();
	}

	private static int KGBPHOEKGGI(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP == 0)
		{
			return -1;
		}
		RepeatedField<uint> repeatedField = Singleton<LOFJLNJOJHC>.Instance?.AKHAIKLNADO?.NNLNCDFHMCM;
		if (repeatedField == null)
		{
			return -1;
		}
		int num = 0;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			uint num2 = repeatedField[i];
			if (num2 != 0)
			{
				if (num2 == GLMHFKJLMDP)
				{
					return num;
				}
				num++;
			}
		}
		return -1;
	}

	private static int MAGNNJPNIAJ(uint AEAHKABGCPH, uint ANMGKJAKFLC)
	{
		int num = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(AEAHKABGCPH, ignoreEmpty: true)?.LLHOLOLDGHL ?? 0;
		int num2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(ANMGKJAKFLC, ignoreEmpty: true)?.LLHOLOLDGHL ?? 0;
		if (num != num2)
		{
			return num2.CompareTo(num);
		}
		uint num3 = (uint)(((int?)LKPKEOCIFAI.GEMJPDLAIME.GetDataById(AEAHKABGCPH, ignoreEmpty: true)?.HDLBLNMJEIF) ?? (-1));
		uint value = (uint)(((int?)LKPKEOCIFAI.GEMJPDLAIME.GetDataById(ANMGKJAKFLC, ignoreEmpty: true)?.HDLBLNMJEIF) ?? (-1));
		int num4 = num3.CompareTo(value);
		if (num4 == 0)
		{
			return AEAHKABGCPH.CompareTo(ANMGKJAKFLC);
		}
		return num4;
	}
}
