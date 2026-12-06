using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class DarkZoneRepoComScreenItemV2 : ComScreenItemV2
{
	private int EINAHBABDDE;

	private List<GBCMAJFDKEH.DOMPOBKPHAB> LDJAELNOAKG;

	private List<GBCMAJFDKEH.DOMPOBKPHAB> ACFCIDFAPAD;

	private List<HIEMPFMKEJH> OCDANGNHHFI;

	private List<FGFNCNBMFFC> LDFMAPANBJL;

	private PDHNMMKJDLN ODNDOLNHFGH;

	public int DCPIPPLDOFG
	{
		get
		{
			return EINAHBABDDE;
		}
		set
		{
			EINAHBABDDE = value;
		}
	}

	public override string APPKJGCOPBM => "DarkZoneRepoComScreenItemSortType";

	public override void OBIBHNGNHKN()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			if ((ulong)unchecked(/*Error near IL_0003: Stack underflow*/ / /*Error near IL_0003: Stack underflow*/) > ulong.MaxValue)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
	}

	public DarkZoneRepoComScreenItemV2()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ < 8)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void AKHPANHMLIF()
	{
		OIBPFMIJDFM(LDFMAPANBJL.get_Item(0));
		base.AKHPANHMLIF();
	}

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		OCDANGNHHFI = new List<HIEMPFMKEJH>();
		OCDANGNHHFI.Add(new HIEMPFMKEJH
		{
			BJHIGAPDGBP = 0,
			MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH(180018).EIMFKKINHMG.EFBNCCHMFCE
		});
		for (int i = 1; i <= 5; i++)
		{
			OCDANGNHHFI.Add(new HIEMPFMKEJH
			{
				BJHIGAPDGBP = i,
				MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(250042 + i)
			});
		}
		LDFMAPANBJL = new List<FGFNCNBMFFC>();
		foreach (OIJKLFLPFDG value in Enum.GetValues(typeof(OIJKLFLPFDG)))
		{
			LDFMAPANBJL.Add(new FGFNCNBMFFC
			{
				OIJKLFLPFDG = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
			});
		}
		OBIBHNGNHKN();
	}

	public override object FNOOFEDENDP()
	{
		return ACFCIDFAPAD;
	}

	public override void FHOBNHJEANN()
	{
		ACFCIDFAPAD.Reverse();
		base.FHOBNHJEANN();
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		LDJAELNOAKG = (List<GBCMAJFDKEH.DOMPOBKPHAB>)JPFCMHEDDEJ;
		LDJAELNOAKG.Sort((GBCMAJFDKEH.DOMPOBKPHAB dataA, GBCMAJFDKEH.DOMPOBKPHAB dataB) => (!dataB.HLBEMDFFEFE.LLHOLOLDGHL.Equals(dataA.HLBEMDFFEFE.LLHOLOLDGHL)) ? dataB.HLBEMDFFEFE.LLHOLOLDGHL.CompareTo(dataA.HLBEMDFFEFE.LLHOLOLDGHL) : dataB.HLBEMDFFEFE.BJHIGAPDGBP.CompareTo(dataA.HLBEMDFFEFE.BJHIGAPDGBP));
		ACFCIDFAPAD = LDJAELNOAKG;
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (FGFNCNBMFFC item in LDFMAPANBJL)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.OIJKLFLPFDG);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.OIJKLFLPFDG);
		}
	}

	[CompilerGenerated]
	private int JEDPEKLDKDO(GBCMAJFDKEH.DOMPOBKPHAB HPHMMJPIBKN, GBCMAJFDKEH.DOMPOBKPHAB DGPIJONEEHK)
	{
		OIJKLFLPFDG sortId = (OIJKLFLPFDG)SortId;
		if (sortId == OIJKLFLPFDG.Rank)
		{
			return DGPIJONEEHK.HLBEMDFFEFE.LLHOLOLDGHL.CompareTo(HPHMMJPIBKN.HLBEMDFFEFE.LLHOLOLDGHL);
		}
		throw new ArgumentOutOfRangeException();
	}

	public override void HJGEEPHJFBJ()
	{
		base.HJGEEPHJFBJ();
		List<GBCMAJFDKEH.DOMPOBKPHAB> list = new List<GBCMAJFDKEH.DOMPOBKPHAB>();
		if (FilterId.Equals(0))
		{
			foreach (GBCMAJFDKEH.DOMPOBKPHAB item in LDJAELNOAKG)
			{
				list.Add(item);
			}
		}
		else
		{
			foreach (GBCMAJFDKEH.DOMPOBKPHAB item2 in LDJAELNOAKG)
			{
				if (item2.HLBEMDFFEFE.IILPPJKCLIO == FilterId)
				{
					list.Add(item2);
				}
			}
		}
		ACFCIDFAPAD = list;
	}

	public override void LBBJGGFKIDJ()
	{
		base.LBBJGGFKIDJ();
		foreach (HIEMPFMKEJH item in OCDANGNHHFI)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(item.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.NKKEJDKGIKJ(FilterId == item.BJHIGAPDGBP);
		}
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		ACFCIDFAPAD.Sort((GBCMAJFDKEH.DOMPOBKPHAB HPHMMJPIBKN, GBCMAJFDKEH.DOMPOBKPHAB DGPIJONEEHK) =>
		{
			OIJKLFLPFDG sortId = (OIJKLFLPFDG)SortId;
			if (sortId == OIJKLFLPFDG.Rank)
			{
				return DGPIJONEEHK.HLBEMDFFEFE.LLHOLOLDGHL.CompareTo(HPHMMJPIBKN.HLBEMDFFEFE.LLHOLOLDGHL);
			}
			throw new ArgumentOutOfRangeException();
		});
		if (IsReverse)
		{
			ACFCIDFAPAD.Reverse();
		}
	}
}
