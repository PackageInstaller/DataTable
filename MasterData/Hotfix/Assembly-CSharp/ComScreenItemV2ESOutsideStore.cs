using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;

public class ComScreenItemV2ESOutsideStore : ComScreenItemV2
{
	[CompilerGenerated]
	private sealed class GFHNPDMJHDM
	{
		public int sortId;

		public bool reverse;

		public Func<uint, bool> isLocked;

		public Func<uint, bool> isSoldOut;

		public GFHNPDMJHDM()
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

		internal int JJAAAKHONDJ(uint a, uint b)
		{
			return KFFFOLPGEBE(a, b, sortId, reverse, isLocked, isSoldOut);
		}
	}

	private const int AEPLDGAOICL = 2010061;

	private readonly List<CELIGHEOLLK> IJFDDIHHJAI = new List<CELIGHEOLLK>();

	private int JOLDJJFLJBG = 2013052;

	private bool BMOEGPKKNNG = true;

	private bool CBJFCOCLMON;

	protected override object EJJBANCKJDH
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	private static int KFFFOLPGEBE(uint PHAMBFCGIDC, uint NBDJNLNJBBH, int GHODHJDJGFC, bool OIFIACEEPBO, Func<uint, bool> MDGMOALONOI, Func<uint, bool> OHPBGKHMLLJ)
	{
		int num = HJPGIEPEENB(PHAMBFCGIDC, MDGMOALONOI, OHPBGKHMLLJ).CompareTo(HJPGIEPEENB(NBDJNLNJBBH, MDGMOALONOI, OHPBGKHMLLJ));
		if (num != 0)
		{
			return num;
		}
		EFIPACGJHDK dataById = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(PHAMBFCGIDC, ignoreEmpty: true);
		EFIPACGJHDK dataById2 = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(NBDJNLNJBBH, ignoreEmpty: true);
		int num2;
		if (dataById == null || dataById2 == null)
		{
			num2 = PHAMBFCGIDC.CompareTo(NBDJNLNJBBH);
		}
		else
		{
			num2 = 0;
			switch (GHODHJDJGFC)
			{
			case 101002:
				num2 = PNCDIJMGDLH(dataById2).CompareTo(PNCDIJMGDLH(dataById));
				break;
			case 2010061:
				num2 = JKNIMMGAIOM(dataById).CompareTo(JKNIMMGAIOM(dataById2));
				if (num2 == 0)
				{
					num2 = PMBMBPJGBPJ(dataById).CompareTo(PMBMBPJGBPJ(dataById2));
				}
				break;
			}
			if (num2 == 0)
			{
				num2 = dataById.HDLBLNMJEIF.CompareTo(dataById2.HDLBLNMJEIF);
			}
			if (num2 == 0)
			{
				num2 = PHAMBFCGIDC.CompareTo(NBDJNLNJBBH);
			}
		}
		if (!OIFIACEEPBO)
		{
			return num2;
		}
		return -num2;
	}

	private static int JKNIMMGAIOM(EFIPACGJHDK DMLAAAJAFLL)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.PBKDJDIEMAG.LAKNDDDBOEC;
		if (repeatedField == null)
		{
			return int.MaxValue;
		}
		int num = repeatedField.IndexOf(DONFLMAAKAF(DMLAAAJAFLL));
		if (num >= 0)
		{
			return num;
		}
		return int.MaxValue;
	}

	private void NLIHEENGGFM()
	{
		if (IJFDDIHHJAI.Count <= 0)
		{
			return;
		}
		int num = JOLDJJFLJBG;
		if (!BMOEGPKKNNG && num == 2010061)
		{
			num = 2013052;
		}
		CELIGHEOLLK cELIGHEOLLK = IJFDDIHHJAI.get_Item(0);
		for (int i = 0; i < IJFDDIHHJAI.Count; i++)
		{
			if (IJFDDIHHJAI.get_Item(i).BJHIGAPDGBP == num)
			{
				cELIGHEOLLK = IJFDDIHHJAI.get_Item(i);
				break;
			}
		}
		SortId = cELIGHEOLLK.BJHIGAPDGBP;
		OIBPFMIJDFM(cELIGHEOLLK);
	}

	public bool ECNJIKJPOMN()
	{
		bool cBJFCOCLMON = CBJFCOCLMON;
		CBJFCOCLMON = false;
		return cBJFCOCLMON;
	}

	private static uint DONFLMAAKAF(EFIPACGJHDK DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return 0u;
		}
		if (DMLAAAJAFLL.CBGNFEICFLJ != null && DMLAAAJAFLL.CBGNFEICFLJ.OMLJOLDNBOE.Count > 0)
		{
			return DMLAAAJAFLL.CBGNFEICFLJ.OMLJOLDNBOE[0];
		}
		if (DMLAAAJAFLL.IDJKLDNOAAA != null && DMLAAAJAFLL.IDJKLDNOAAA.OMLJOLDNBOE.Count > 0)
		{
			return DMLAAAJAFLL.IDJKLDNOAAA.OMLJOLDNBOE[0];
		}
		return 0u;
	}

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		IsDown = false;
		HDOBCLLKPOF(DOPNDNCHIAB: false);
		GNMEGNFBAGH();
		NLIHEENGGFM();
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		if (SortId != 0)
		{
			JOLDJJFLJBG = SortId;
		}
	}

	public override void FHOBNHJEANN()
	{
		CBJFCOCLMON = true;
		base.FHOBNHJEANN();
	}

	public override void AKHPANHMLIF()
	{
		NLIHEENGGFM();
		base.AKHPANHMLIF();
	}

	public void LPAGPEOFIOA(bool IDJOLHPECMD)
	{
		BMOEGPKKNNG = IDJOLHPECMD;
		GNMEGNFBAGH();
		NLIHEENGGFM();
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		BFODLAFCLJK();
		for (int i = 0; i < IJFDDIHHJAI.Count; i++)
		{
			CELIGHEOLLK cELIGHEOLLK = IJFDDIHHJAI.get_Item(i);
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(cELIGHEOLLK.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(cELIGHEOLLK.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == cELIGHEOLLK.BJHIGAPDGBP);
		}
	}

	private static int HJPGIEPEENB(uint EONGALBBLOO, Func<uint, bool> MDGMOALONOI, Func<uint, bool> OHPBGKHMLLJ)
	{
		if (MDGMOALONOI != null && MDGMOALONOI(EONGALBBLOO))
		{
			return 2;
		}
		if (OHPBGKHMLLJ != null && OHPBGKHMLLJ(EONGALBBLOO))
		{
			return 1;
		}
		return 0;
	}

	private static CELIGHEOLLK EJCOMDNPGFJ(int IHCHOJFOAAJ)
	{
		return new CELIGHEOLLK
		{
			BJHIGAPDGBP = IHCHOJFOAAJ,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(IHCHOJFOAAJ)
		};
	}

	private void GNMEGNFBAGH()
	{
		IJFDDIHHJAI.Clear();
		IJFDDIHHJAI.Add(EJCOMDNPGFJ(2013052));
		IJFDDIHHJAI.Add(EJCOMDNPGFJ(101002));
		if (BMOEGPKKNNG)
		{
			IJFDDIHHJAI.Add(EJCOMDNPGFJ(2010061));
		}
	}

	private static int PMBMBPJGBPJ(EFIPACGJHDK DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return 0;
		}
		if (DMLAAAJAFLL.CBGNFEICFLJ != null && DMLAAAJAFLL.CBGNFEICFLJ.OMLJOLDNBOE.Count > 0)
		{
			return MHJIIPMGNOD.EODNJKFNEJK(DMLAAAJAFLL, DMLAAAJAFLL.CBGNFEICFLJ.DNKINNAGKKE[0]);
		}
		if (DMLAAAJAFLL.IDJKLDNOAAA != null && DMLAAAJAFLL.IDJKLDNOAAA.OMLJOLDNBOE.Count > 0)
		{
			return MHJIIPMGNOD.EODNJKFNEJK(DMLAAAJAFLL, DMLAAAJAFLL.IDJKLDNOAAA.DNKINNAGKKE[0]);
		}
		return 0;
	}

	public void AMKKJPIGCHE(List<uint> APOCEFEPLFD, Func<uint, bool> MDGMOALONOI, Func<uint, bool> OHPBGKHMLLJ)
	{
		GFHNPDMJHDM CS_0024_003C_003E8__locals8 = new GFHNPDMJHDM();
		CS_0024_003C_003E8__locals8.isLocked = MDGMOALONOI;
		CS_0024_003C_003E8__locals8.isSoldOut = OHPBGKHMLLJ;
		if (APOCEFEPLFD != null && APOCEFEPLFD.Count > 1)
		{
			CS_0024_003C_003E8__locals8.sortId = SortId;
			CS_0024_003C_003E8__locals8.reverse = IsReverse;
			APOCEFEPLFD.Sort((uint a, uint b) => KFFFOLPGEBE(a, b, CS_0024_003C_003E8__locals8.sortId, CS_0024_003C_003E8__locals8.reverse, CS_0024_003C_003E8__locals8.isLocked, CS_0024_003C_003E8__locals8.isSoldOut));
		}
	}

	private static int PNCDIJMGDLH(EFIPACGJHDK DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL?.MBDABOECGJH == null || DMLAAAJAFLL.MBDABOECGJH.OMLJOLDNBOE.Count == 0)
		{
			return 0;
		}
		return LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(DMLAAAJAFLL.MBDABOECGJH.OMLJOLDNBOE[0], ignoreEmpty: true)?.LLHOLOLDGHL ?? 0;
	}
}
