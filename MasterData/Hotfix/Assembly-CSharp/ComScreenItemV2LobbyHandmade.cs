using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ComScreenItemV2LobbyHandmade : ComScreenItemV2
{
	private List<EHHOIKPPCHM> BIJAKKNHDLF;

	private List<EHHOIKPPCHM> HMPJFPECCPG;

	private List<CELIGHEOLLK> BMLCEABLOML;

	private List<BEHJFBFAKFO> HCOCGOIINMC;

	private List<int> DBILGOBODFC;

	public static List<int> RankListIds;

	public static List<int> SizeListIds;

	private int HGPPPOMEIPE;

	private int LPNGGGNLCNF;

	private List<DMCIOPEEOME> BOMKOOIKIEL;

	private List<DMCIOPEEOME> GEANPHNKOGD;

	public override string APPKJGCOPBM => "LobbyHandmadeSortType";

	protected override object EJJBANCKJDH => HCOCGOIINMC;

	public override int NNAFBAPHEBC
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	public override void MAPDNMHOMOA()
	{
		base.MAPDNMHOMOA();
		HMPJFPECCPG = BIJAKKNHDLF;
	}

	public override void OBIBHNGNHKN()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/* /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xBE*/;
	}

	public override void LBBJGGFKIDJ()
	{
		base.LBBJGGFKIDJ();
		BFODLAFCLJK();
		foreach (CELIGHEOLLK item in BMLCEABLOML)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(item.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.NKKEJDKGIKJ(FilterId == item.BJHIGAPDGBP);
		}
	}

	private void MOBHMFCNPEO()
	{
		RankListIds = new List<int> { 4, 5 };
		JPKBLHJDOAI gCHCHHOLLNH = LKPKEOCIFAI.FJHELPGOLFH(810116).NHIJNFCHPLL;
		BOMKOOIKIEL = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = LKPKEOCIFAI.FJHELPGOLFH(80044).NHIJNFCHPLL.EFBNCCHMFCE;
		BOMKOOIKIEL.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0));
		int num = 1;
		foreach (int rankListId in RankListIds)
		{
			BOMKOOIKIEL.Add(new DMCIOPEEOME(num++, LKPKEOCIFAI.FJHELPGOLFH(810113 + rankListId).NHIJNFCHPLL.EFBNCCHMFCE, rankListId));
		}
		CEONKPCCCBO.KJMNDLGGJFB(0, BOMKOOIKIEL, JPKBLHJDOAI.MEKONCAOKFG(gCHCHHOLLNH));
		CEONKPCCCBO.AFEFMOJEIME(0, 0);
	}

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		base.AMKMDIKFMGE(LCHDHKPOFMB);
		uint num = (uint)LCHDHKPOFMB;
		DBILGOBODFC = new List<int>();
		for (int i = 1; i <= 3; i++)
		{
			if ((num & (1 << i - 1)) != 0L)
			{
				DBILGOBODFC.Add(i);
			}
		}
		MPCNKJNKGOL();
		AIKOOBOIANL();
	}

	private void KJHEOKDKEAE()
	{
		if (DBILGOBODFC.Count < 2)
		{
			return;
		}
		SizeListIds = new List<int>();
		JPKBLHJDOAI gCHCHHOLLNH = LKPKEOCIFAI.FJHELPGOLFH(810083).NHIJNFCHPLL;
		GEANPHNKOGD = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = LKPKEOCIFAI.FJHELPGOLFH(80044).NHIJNFCHPLL.EFBNCCHMFCE;
		GEANPHNKOGD.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0));
		for (int i = 1; i <= 3; i++)
		{
			if (DBILGOBODFC == null || DBILGOBODFC.Contains(i))
			{
				SizeListIds.Add(i);
				GEANPHNKOGD.Add(new DMCIOPEEOME(SizeListIds.Count, HOMJKCMHFCE.OEFJKLGKDEC(810093 + i), i));
			}
		}
		CEONKPCCCBO.KJMNDLGGJFB(1, GEANPHNKOGD, JPKBLHJDOAI.MEKONCAOKFG(gCHCHHOLLNH));
		CEONKPCCCBO.AFEFMOJEIME(1, 0);
	}

	public override void MPCNKJNKGOL()
	{
		IsDown = false;
		HDPPNBLHHMN.pivot = new Vector2(0f, 0.5f);
		HDPPNBLHHMN.anchorMax = new Vector2(1f, 0.5f);
		HDPPNBLHHMN.anchorMin = new Vector2(1f, 0.5f);
		HDPPNBLHHMN.anchoredPosition = new Vector2(8f, 0f);
		HDPPNBLHHMN.sizeDelta = new Vector2(312f, 32f);
		BMLCEABLOML = new List<CELIGHEOLLK>();
		BMLCEABLOML.Add(new CELIGHEOLLK
		{
			BJHIGAPDGBP = 0,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(810093)
		});
		for (int i = 1; i <= 3; i++)
		{
			if (DBILGOBODFC == null || DBILGOBODFC.Contains(i))
			{
				BMLCEABLOML.Add(new CELIGHEOLLK
				{
					BJHIGAPDGBP = i,
					MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(810093 + i)
				});
			}
		}
		HCOCGOIINMC = new List<BEHJFBFAKFO>();
		foreach (DLCIHBNAGPH value in Enum.GetValues(typeof(DLCIHBNAGPH)))
		{
			HCOCGOIINMC.Add(new BEHJFBFAKFO
			{
				HFDBCDIPCGL = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
			});
		}
		OBIBHNGNHKN();
	}

	public override void HEFKDEGEPCJ()
	{
		HGPPPOMEIPE = CEONKPCCCBO.NEIGHNDNDKE(0);
		LPNGGGNLCNF = CEONKPCCCBO.NEIGHNDNDKE(1);
		if (LPNGGGNLCNF == 0 && HGPPPOMEIPE == 0)
		{
			HMPJFPECCPG = BIJAKKNHDLF;
		}
		else
		{
			List<EHHOIKPPCHM> list = new List<EHHOIKPPCHM>();
			foreach (EHHOIKPPCHM item in BIJAKKNHDLF)
			{
				if (CEONKPCCCBO.ENAIADAGBCM(0, item.HLBEMDFFEFE.IILPPJKCLIO) && CEONKPCCCBO.ENAIADAGBCM(1, (int)item.JDCOBDCNKLP.OCIPEFDNGOB))
				{
					list.Add(item);
				}
			}
			HMPJFPECCPG = list;
		}
		bool flag = HGPPPOMEIPE != 0 || LPNGGGNLCNF != 0;
		FilterId = (flag ? 1 : 0);
		IJHGKFFMLLP(flag, "", DEBDEHJEODA: false);
		LGCNDICBEGJ();
		FIJIBCGDPBJ();
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		BFODLAFCLJK();
		foreach (BEHJFBFAKFO item in HCOCGOIINMC)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.HFDBCDIPCGL);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.HFDBCDIPCGL);
		}
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		List<EHHOIKPPCHM> list = (List<EHHOIKPPCHM>)JPFCMHEDDEJ;
		if (BIJAKKNHDLF == null || !BIJAKKNHDLF.SequenceEqual(list))
		{
			BIJAKKNHDLF = list.ToList();
		}
		OBIBHNGNHKN();
		HMPJFPECCPG = BIJAKKNHDLF;
		LGCNDICBEGJ();
	}

	public ComScreenItemV2LobbyHandmade()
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

	public override object FNOOFEDENDP()
	{
		List<EHHOIKPPCHM> list = new List<EHHOIKPPCHM>();
		foreach (EHHOIKPPCHM item in HMPJFPECCPG)
		{
			list.Add(item);
		}
		return list;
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

	public override void HJGEEPHJFBJ()
	{
		base.HJGEEPHJFBJ();
		List<EHHOIKPPCHM> list = new List<EHHOIKPPCHM>();
		if (FilterId.Equals(0))
		{
			HMPJFPECCPG = BIJAKKNHDLF;
		}
		else
		{
			foreach (EHHOIKPPCHM item in BIJAKKNHDLF)
			{
				if (item.JDCOBDCNKLP.OCIPEFDNGOB == FilterId)
				{
					list.Add(item);
				}
			}
			HMPJFPECCPG = list;
		}
		LGCNDICBEGJ();
	}

	public override void AKHPANHMLIF()
	{
		BEHJFBFAKFO oIAPNLFMIFI = HCOCGOIINMC.get_Item(0);
		foreach (BEHJFBFAKFO item in HCOCGOIINMC)
		{
			if (item.BJHIGAPDGBP == SortId)
			{
				oIAPNLFMIFI = item;
				break;
			}
		}
		OIBPFMIJDFM(oIAPNLFMIFI);
		base.AKHPANHMLIF();
	}

	public override void EAIBEJKLNHH()
	{
		MOBHMFCNPEO();
		KJHEOKDKEAE();
	}

	public unsafe override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		switch ((DLCIHBNAGPH)SortId)
		{
		case DLCIHBNAGPH.Rank:
			HMPJFPECCPG = (from data in HMPJFPECCPG
				orderby data.BFLCCLKBBIK descending, data.FODBJDFHHJC descending, data.MPHHMBBAMOB != data.CBHNBBGNINH descending, data.LFBGHOFDFDO.OMPKIALFHKL descending, data.OEEJMMKLOLE descending
				select data).ThenByDescending((Func<EHHOIKPPCHM, int>)((EHHOIKPPCHM data) =>
			{
				//IL_0003: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0008: Stack underflow*/ > (nint)(*(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 6;
				/*Error: End of method reached without returning.*/;
			})).ThenByDescending((Func<EHHOIKPPCHM, uint>)((EHHOIKPPCHM data) =>
			{
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0008: Stack underflow*/ > *(int*)(nint)/*Error near IL_0003: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0008: Read out of bounds.*/;
			})).ThenBy((Func<EHHOIKPPCHM, uint>)((EHHOIKPPCHM data) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xB1*/;
			}))
				.ToList();
			break;
		case DLCIHBNAGPH.Size:
			HMPJFPECCPG = (from data in HMPJFPECCPG
				orderby data.BFLCCLKBBIK descending, data.FODBJDFHHJC descending, data.MPHHMBBAMOB != data.CBHNBBGNINH descending, data.LFBGHOFDFDO.OMPKIALFHKL descending, data.OEEJMMKLOLE descending
				select data).ThenByDescending((Func<EHHOIKPPCHM, uint>)((EHHOIKPPCHM data) =>
			{
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0008: Stack underflow*/ > *(int*)(nint)/*Error near IL_0003: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0008: Read out of bounds.*/;
			})).ThenByDescending((Func<EHHOIKPPCHM, int>)((EHHOIKPPCHM data) =>
			{
				//IL_0003: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0008: Stack underflow*/ > (nint)(*(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 6;
				/*Error: End of method reached without returning.*/;
			})).ThenBy((Func<EHHOIKPPCHM, uint>)((EHHOIKPPCHM data) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xB1*/;
			}))
				.ToList();
			break;
		default:
			HMPJFPECCPG = (from data in HMPJFPECCPG
				orderby data.BFLCCLKBBIK descending, data.FODBJDFHHJC descending, data.MPHHMBBAMOB != data.CBHNBBGNINH descending, data.LFBGHOFDFDO.OMPKIALFHKL descending, data.OEEJMMKLOLE descending
				select data).ThenBy((Func<EHHOIKPPCHM, uint>)((EHHOIKPPCHM data) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xB1*/;
			})).ToList();
			break;
		}
		if (IsReverse)
		{
			HMPJFPECCPG.Reverse();
		}
	}
}
