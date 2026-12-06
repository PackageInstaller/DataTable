using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ComScreenItemV2Robot : ComScreenItemV2
{
	[CompilerGenerated]
	private sealed class ABPEAFKDPJL
	{
		public ComScreenItemV2Robot _003C_003E4__this;

		public int num;

		public ABPEAFKDPJL()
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

		internal int MBEKCPOKIHE(GFBJIPDOHNA dataA, GFBJIPDOHNA dataB)
		{
			switch ((HEMGACDPJKH)_003C_003E4__this.SortId)
			{
			case HEMGACDPJKH.GetTime:
				if (dataA.FJGEBJEBPJG == dataB.FJGEBJEBPJG)
				{
					return dataB.IILPPJKCLIO.CompareTo(dataA.IILPPJKCLIO) * num;
				}
				return dataB.FJGEBJEBPJG.CompareTo(dataA.FJGEBJEBPJG) * num;
			case HEMGACDPJKH.Power:
				if (dataA.DMLCMJHMNNJ == dataB.DMLCMJHMNNJ)
				{
					return dataB.IILPPJKCLIO.CompareTo(dataA.IILPPJKCLIO) * num;
				}
				return dataA.DMLCMJHMNNJ.CompareTo(dataB.DMLCMJHMNNJ) * num;
			case HEMGACDPJKH.Rarity:
				if (dataA.IILPPJKCLIO == dataB.IILPPJKCLIO)
				{
					return dataB.DMLCMJHMNNJ.CompareTo(dataA.DMLCMJHMNNJ) * num;
				}
				return dataB.IILPPJKCLIO.CompareTo(dataA.IILPPJKCLIO) * num;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}
	}

	private List<GFBJIPDOHNA> EOIAOMFKGKN;

	private List<GFBJIPDOHNA> MEEDLEAILDP;

	private List<CELIGHEOLLK> HNMBGPMMLHE;

	private List<IEKFICBPNGP> PMGHBEONJAG;

	private bool NLIMKBFEJDL;

	public static List<int> RankListIds;

	public static List<int> DutyListIds;

	private int HGPPPOMEIPE;

	private int DEINJCMPCAD;

	private List<DMCIOPEEOME> BOMKOOIKIEL;

	private List<DMCIOPEEOME> BKNIIAIGNCE;

	public override string APPKJGCOPBM => "PVPRobotSortType";

	public override int NNAFBAPHEBC
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		base.AMKMDIKFMGE(LCHDHKPOFMB);
		NLIMKBFEJDL = (bool)LCHDHKPOFMB;
		MPCNKJNKGOL();
	}

	public override void HJGEEPHJFBJ()
	{
		base.HJGEEPHJFBJ();
		if (IsMultipleChoice)
		{
			HEFKDEGEPCJ();
			return;
		}
		List<GFBJIPDOHNA> list = new List<GFBJIPDOHNA>();
		if (FilterId.Equals(0))
		{
			list = EOIAOMFKGKN;
		}
		else
		{
			foreach (GFBJIPDOHNA item in EOIAOMFKGKN)
			{
				if (item.HFFFIDCBIPE == FilterId)
				{
					list.Add(item);
				}
			}
		}
		MEEDLEAILDP = list;
	}

	public override void LBBJGGFKIDJ()
	{
		base.LBBJGGFKIDJ();
		foreach (CELIGHEOLLK item in HNMBGPMMLHE)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(item.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.NKKEJDKGIKJ(FilterId == item.BJHIGAPDGBP);
		}
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		EOIAOMFKGKN = JPFCMHEDDEJ as List<GFBJIPDOHNA>;
		MEEDLEAILDP = EOIAOMFKGKN;
		if (MEEDLEAILDP == null)
		{
			MonoBehaviour.print("列表是空的");
		}
		LGCNDICBEGJ();
	}

	public override void EAIBEJKLNHH()
	{
		MOBHMFCNPEO();
		NMHFNBDKJGC();
	}

	public override void HDEPLPCJLMC()
	{
		base.HDEPLPCJLMC();
		CEONKPCCCBO.AFEFMOJEIME(0, HGPPPOMEIPE);
		CEONKPCCCBO.AFEFMOJEIME(1, DEINJCMPCAD);
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (IEKFICBPNGP item in PMGHBEONJAG)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.HEMGACDPJKH);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.HEMGACDPJKH);
		}
	}

	public override void OBIBHNGNHKN()
	{
		SortId = GameSettingConfig.GetInt(APPKJGCOPBM, 101002);
		if (SortId != 101002 && SortId != 120100 && SortId != 101003)
		{
			SortId = 101002;
		}
	}

	public override void FHOBNHJEANN()
	{
		MEEDLEAILDP.Reverse();
		base.FHOBNHJEANN();
	}

	private void MOBHMFCNPEO()
	{
		RankListIds = new List<int> { 4, 5 };
		JPKBLHJDOAI gCHCHHOLLNH = LKPKEOCIFAI.FJHELPGOLFH(120189).NHIJNFCHPLL;
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = LKPKEOCIFAI.FJHELPGOLFH(80044).NHIJNFCHPLL.EFBNCCHMFCE;
		list.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0));
		int num = 1;
		foreach (int rankListId in RankListIds)
		{
			list.Add(new DMCIOPEEOME(num++, LKPKEOCIFAI.FJHELPGOLFH(120186 + rankListId).NHIJNFCHPLL.EFBNCCHMFCE, rankListId));
		}
		CEONKPCCCBO.KJMNDLGGJFB(0, list, JPKBLHJDOAI.MEKONCAOKFG(gCHCHHOLLNH));
		CEONKPCCCBO.AFEFMOJEIME(0, 0);
	}

	public override object FNOOFEDENDP()
	{
		return MEEDLEAILDP;
	}

	public override void MAPDNMHOMOA()
	{
		base.MAPDNMHOMOA();
		MEEDLEAILDP = EOIAOMFKGKN;
	}

	private void NMHFNBDKJGC()
	{
		DutyListIds = new List<int> { 1, 2, 3, 4 };
		JPKBLHJDOAI gCHCHHOLLNH = LKPKEOCIFAI.FJHELPGOLFH(120188).NHIJNFCHPLL;
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = LKPKEOCIFAI.FJHELPGOLFH(80044).NHIJNFCHPLL.EFBNCCHMFCE;
		list.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0));
		int num = 1;
		foreach (int dutyListId in DutyListIds)
		{
			list.Add(new DMCIOPEEOME(num++, LKPKEOCIFAI.FJHELPGOLFH(120183 + dutyListId).NHIJNFCHPLL.EFBNCCHMFCE, dutyListId));
		}
		CEONKPCCCBO.KJMNDLGGJFB(1, list, JPKBLHJDOAI.MEKONCAOKFG(gCHCHHOLLNH));
		CEONKPCCCBO.AFEFMOJEIME(1, 0);
	}

	public override void HEFKDEGEPCJ()
	{
		HGPPPOMEIPE = CEONKPCCCBO.NEIGHNDNDKE(0);
		DEINJCMPCAD = CEONKPCCCBO.NEIGHNDNDKE(1);
		if (HGPPPOMEIPE == 0 && DEINJCMPCAD == 0)
		{
			MEEDLEAILDP = EOIAOMFKGKN;
		}
		else
		{
			List<GFBJIPDOHNA> list = new List<GFBJIPDOHNA>();
			foreach (GFBJIPDOHNA item in EOIAOMFKGKN)
			{
				if (CEONKPCCCBO.ENAIADAGBCM(0, (int)item.KFPNKHNMNGK.FBAKAMELEBI) && CEONKPCCCBO.ENAIADAGBCM(1, (int)item.KFPNKHNMNGK.BAPENJPMMHN))
				{
					list.Add(item);
				}
			}
			MEEDLEAILDP = list;
		}
		bool flag = HGPPPOMEIPE != 0 || DEINJCMPCAD != 0;
		FilterId = (flag ? 1 : 0);
		IJHGKFFMLLP(flag, "", DEBDEHJEODA: false);
		LGCNDICBEGJ();
		FIJIBCGDPBJ();
	}

	public ComScreenItemV2Robot()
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
		IEKFICBPNGP oIAPNLFMIFI = PMGHBEONJAG.get_Item(0);
		foreach (IEKFICBPNGP item in PMGHBEONJAG)
		{
			if (item.BJHIGAPDGBP == SortId)
			{
				oIAPNLFMIFI = item;
				break;
			}
		}
		OIBPFMIJDFM(oIAPNLFMIFI);
		if (EOIAOMFKGKN != null)
		{
			LGCNDICBEGJ();
		}
		OIBPFMIJDFM(PMGHBEONJAG.get_Item(0));
		base.AKHPANHMLIF();
		HDOBCLLKPOF(DOPNDNCHIAB: true);
	}

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		HNMBGPMMLHE = new List<CELIGHEOLLK>();
		HNMBGPMMLHE.Add(new CELIGHEOLLK
		{
			BJHIGAPDGBP = 0,
			MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH(1081).EIMFKKINHMG.EFBNCCHMFCE
		});
		mBtn_TypeScreen.gameObject.SetActive(value: false);
		PMGHBEONJAG = new List<IEKFICBPNGP>();
		foreach (HEMGACDPJKH value in Enum.GetValues(typeof(HEMGACDPJKH)))
		{
			PMGHBEONJAG.Add(new IEKFICBPNGP
			{
				HEMGACDPJKH = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
			});
		}
		OBIBHNGNHKN();
		AENOHOOAJKC();
	}

	public override void LGCNDICBEGJ()
	{
		ABPEAFKDPJL CS_0024_003C_003E8__locals9 = new ABPEAFKDPJL();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		base.LGCNDICBEGJ();
		CS_0024_003C_003E8__locals9.num = ((!IsReverse) ? 1 : (-1));
		MEEDLEAILDP.Sort((GFBJIPDOHNA dataA, GFBJIPDOHNA dataB) =>
		{
			switch ((HEMGACDPJKH)CS_0024_003C_003E8__locals9._003C_003E4__this.SortId)
			{
			case HEMGACDPJKH.GetTime:
				if (dataA.FJGEBJEBPJG == dataB.FJGEBJEBPJG)
				{
					return dataB.IILPPJKCLIO.CompareTo(dataA.IILPPJKCLIO) * CS_0024_003C_003E8__locals9.num;
				}
				return dataB.FJGEBJEBPJG.CompareTo(dataA.FJGEBJEBPJG) * CS_0024_003C_003E8__locals9.num;
			case HEMGACDPJKH.Power:
				if (dataA.DMLCMJHMNNJ == dataB.DMLCMJHMNNJ)
				{
					return dataB.IILPPJKCLIO.CompareTo(dataA.IILPPJKCLIO) * CS_0024_003C_003E8__locals9.num;
				}
				return dataA.DMLCMJHMNNJ.CompareTo(dataB.DMLCMJHMNNJ) * CS_0024_003C_003E8__locals9.num;
			case HEMGACDPJKH.Rarity:
				if (dataA.IILPPJKCLIO == dataB.IILPPJKCLIO)
				{
					return dataB.DMLCMJHMNNJ.CompareTo(dataA.DMLCMJHMNNJ) * CS_0024_003C_003E8__locals9.num;
				}
				return dataB.IILPPJKCLIO.CompareTo(dataA.IILPPJKCLIO) * CS_0024_003C_003E8__locals9.num;
			default:
				throw new ArgumentOutOfRangeException();
			}
		});
	}
}
