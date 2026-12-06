using System.Collections.Generic;

public class ComScreenItemV2ESKillEffect : ComScreenItemV2
{
	private List<uint> BFPFFDAJJBF = new List<uint>();

	private List<uint> CGJMMCMDOEJ = new List<uint>();

	private List<GDHFFAEIJEA> IJFDDIHHJAI;

	public override string APPKJGCOPBM => "ESKillEffectSortType";

	protected override object EJJBANCKJDH
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	private int KFFFOLPGEBE(uint NBMKKCPEDOE, uint EOMBHPPCNCB)
	{
		int num = GFCMFPDLGAG(NBMKKCPEDOE);
		int num2 = GFCMFPDLGAG(EOMBHPPCNCB);
		if (num != num2)
		{
			return num.CompareTo(num2);
		}
		uint value = LKPKEOCIFAI.MNPEKGHPONG.GetDataById(NBMKKCPEDOE, ignoreEmpty: true)?.HDLBLNMJEIF ?? 0;
		uint value2 = LKPKEOCIFAI.MNPEKGHPONG.GetDataById(EOMBHPPCNCB, ignoreEmpty: true)?.HDLBLNMJEIF ?? 0;
		int num3 = (IsReverse ? value.CompareTo(value2) : value2.CompareTo(value));
		if (num3 == 0)
		{
			return NBMKKCPEDOE.CompareTo(EOMBHPPCNCB);
		}
		return num3;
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
			}
		};
		OBIBHNGNHKN();
	}

	public override void OBIBHNGNHKN()
	{
		SortId = 2013052;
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

	public override void AKHPANHMLIF()
	{
		if (IJFDDIHHJAI != null && IJFDDIHHJAI.Count > 0)
		{
			OIBPFMIJDFM(IJFDDIHHJAI.get_Item(0));
			BGOCJPLNEIP();
			base.AKHPANHMLIF();
		}
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		CGJMMCMDOEJ.Sort(KFFFOLPGEBE);
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		BFPFFDAJJBF = (JPFCMHEDDEJ as List<uint>) ?? new List<uint>();
		BGOCJPLNEIP();
	}

	private static int GFCMFPDLGAG(uint NDJODELPCEN)
	{
		if (NDJODELPCEN == MHJIIPMGNOD.EIHLHHBPEFB())
		{
			return 0;
		}
		if (!MHJIIPMGNOD.BMEDDPJLDFH(LKPKEOCIFAI.MNPEKGHPONG.GetDataById(NDJODELPCEN, ignoreEmpty: true)))
		{
			return 2;
		}
		return 1;
	}

	private void BGOCJPLNEIP()
	{
		CGJMMCMDOEJ = new List<uint>(BFPFFDAJJBF);
		LGCNDICBEGJ();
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
}
