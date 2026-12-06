using System;
using System.Collections.Generic;
using System.Linq;

public class ComScreenItemV2GunGeneric<T> : ComScreenItemV2 where T : PAEIKICPDMA
{
	private List<T> HPGJEDJCMNM;

	private List<T> JMLFCJGOOJN;

	private List<ICGBLNBJGFO> FMHJHADBLOG;

	private List<GDHFFAEIJEA> DDBAJHNHHDC;

	private bool NLIMKBFEJDL;

	public static List<int> RankListIds;

	public static List<int> DutyListIds;

	private int HGPPPOMEIPE;

	private int DEINJCMPCAD;

	private List<DMCIOPEEOME> BOMKOOIKIEL;

	private List<DMCIOPEEOME> BKNIIAIGNCE;

	public override string APPKJGCOPBM
	{
		get
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	protected override object EJJBANCKJDH => DDBAJHNHHDC;

	public override int NNAFBAPHEBC
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public override void HJGEEPHJFBJ()
	{
		base.HJGEEPHJFBJ();
		if (IsMultipleChoice)
		{
			HEFKDEGEPCJ();
			return;
		}
		List<T> list = new List<T>();
		if (FilterId.Equals(0))
		{
			list = HPGJEDJCMNM;
		}
		else
		{
			foreach (T item in HPGJEDJCMNM)
			{
				if (item.GOPBIHCCKAD.LPONIGMCBGN.Equals(FilterId))
				{
					list.Add(item);
				}
			}
		}
		JMLFCJGOOJN = list;
	}

	private void MOBHMFCNPEO()
	{
		RankListIds = new List<int> { 4, 5 };
		JPKBLHJDOAI gCHCHHOLLNH = LKPKEOCIFAI.FJHELPGOLFH(80041).NHIJNFCHPLL;
		BOMKOOIKIEL = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = LKPKEOCIFAI.FJHELPGOLFH(80044).NHIJNFCHPLL.EFBNCCHMFCE;
		BOMKOOIKIEL.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0));
		int num = 1;
		foreach (int rankListId in RankListIds)
		{
			BOMKOOIKIEL.Add(new DMCIOPEEOME(num++, LKPKEOCIFAI.FJHELPGOLFH(80042 + rankListId).NHIJNFCHPLL.EFBNCCHMFCE, rankListId));
		}
		CEONKPCCCBO.KJMNDLGGJFB(0, BOMKOOIKIEL, JPKBLHJDOAI.MEKONCAOKFG(gCHCHHOLLNH));
		CEONKPCCCBO.AFEFMOJEIME(0, 0);
	}

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		base.AMKMDIKFMGE(LCHDHKPOFMB);
		NLIMKBFEJDL = (bool)LCHDHKPOFMB;
		MPCNKJNKGOL();
	}

	public override void FHOBNHJEANN()
	{
		JMLFCJGOOJN.Reverse();
		base.FHOBNHJEANN();
	}

	private List<T> ODACEIPPGFG(List<T> HPGJEDJCMNM)
	{
		return (from d in HPGJEDJCMNM
			orderby d.IHEAEIAIEAK descending, d.GOPBIHCCKAD.LLHOLOLDGHL descending, d.AJPCMMCADEA descending, d.PAKJNBLLJEJ
			select d).ToList();
	}

	public override void CJEKKEPDMHJ()
	{
		SortId = 101007;
		GDHFFAEIJEA oIAPNLFMIFI = DDBAJHNHHDC.get_Item(DDBAJHNHHDC.Count - 1);
		OIBPFMIJDFM(oIAPNLFMIFI);
		LGCNDICBEGJ();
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

	private void NBJIJGHHGIO()
	{
		DutyListIds = new List<int>();
		JPKBLHJDOAI gCHCHHOLLNH = LKPKEOCIFAI.FJHELPGOLFH(80042).NHIJNFCHPLL;
		BKNIIAIGNCE = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = LKPKEOCIFAI.FJHELPGOLFH(80044).NHIJNFCHPLL.EFBNCCHMFCE;
		BKNIIAIGNCE.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0));
		for (int i = 0; i < LKPKEOCIFAI.POFLOCECNIK.Count; i++)
		{
			NJEACMNLNFB nJEACMNLNFB = LKPKEOCIFAI.POFLOCECNIK[i];
			int num = (int)nJEACMNLNFB.IHCHOJFOAAJ;
			DutyListIds.Add(num);
			BKNIIAIGNCE.Add(new DMCIOPEEOME(DutyListIds.Count, nJEACMNLNFB.LOFOELMBDBM.EFBNCCHMFCE, num));
		}
		CEONKPCCCBO.KJMNDLGGJFB(1, BKNIIAIGNCE, JPKBLHJDOAI.MEKONCAOKFG(gCHCHHOLLNH));
		CEONKPCCCBO.AFEFMOJEIME(1, 0);
	}

	public ComScreenItemV2GunGeneric()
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

	public override void HEFKDEGEPCJ()
	{
		HGPPPOMEIPE = CEONKPCCCBO.NEIGHNDNDKE(0);
		DEINJCMPCAD = CEONKPCCCBO.NEIGHNDNDKE(1);
		if (DEINJCMPCAD == 0 && HGPPPOMEIPE == 0)
		{
			JMLFCJGOOJN = HPGJEDJCMNM;
		}
		else
		{
			List<T> list = new List<T>();
			foreach (T item in HPGJEDJCMNM)
			{
				if (CEONKPCCCBO.ENAIADAGBCM(0, item.GOPBIHCCKAD.IILPPJKCLIO) && CEONKPCCCBO.ENAIADAGBCM(1, item.GOPBIHCCKAD.LPONIGMCBGN))
				{
					list.Add(item);
				}
			}
			JMLFCJGOOJN = list;
		}
		bool flag = HGPPPOMEIPE != 0 || DEINJCMPCAD != 0;
		FilterId = (flag ? 1 : 0);
		IJHGKFFMLLP(flag, "", DEBDEHJEODA: false);
		LGCNDICBEGJ();
		FIJIBCGDPBJ();
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		if (SortId != 0)
		{
			switch ((ECELNMCINFH)SortId)
			{
			case ECELNMCINFH.Level:
				JMLFCJGOOJN = PADMHGNLNPJ(JMLFCJGOOJN);
				break;
			case ECELNMCINFH.Rank:
				JMLFCJGOOJN = PFGOKMPLLGP(JMLFCJGOOJN);
				break;
			case ECELNMCINFH.FightingCapacity:
				JMLFCJGOOJN = ODACEIPPGFG(JMLFCJGOOJN);
				break;
			default:
				JMLFCJGOOJN = ODACEIPPGFG(JMLFCJGOOJN);
				break;
			}
		}
		if (IsReverse)
		{
			JMLFCJGOOJN.Reverse();
		}
	}

	public override void HDEPLPCJLMC()
	{
		base.HDEPLPCJLMC();
		CEONKPCCCBO.AFEFMOJEIME(0, HGPPPOMEIPE);
		CEONKPCCCBO.AFEFMOJEIME(1, DEINJCMPCAD);
	}

	public override void LBBJGGFKIDJ()
	{
		base.LBBJGGFKIDJ();
		foreach (ICGBLNBJGFO item in FMHJHADBLOG)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(item.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			string text = item.GPCAEFFCAME;
			if (IsWhite)
			{
				text += "_W";
			}
			pDHNMMKJDLN.HACMGHNIMIE(APCFNMEIDEM.EHPGOAAHIPF(text));
			pDHNMMKJDLN.NKKEJDKGIKJ(FilterId == item.BJHIGAPDGBP);
		}
	}

	public override object FNOOFEDENDP()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (byte)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0x24*/;
		}
	}

	private List<T> PADMHGNLNPJ(List<T> HPGJEDJCMNM)
	{
		return (from d in HPGJEDJCMNM
			orderby d.AJPCMMCADEA descending, d.IHEAEIAIEAK descending, d.GOPBIHCCKAD.LLHOLOLDGHL descending, d.PAKJNBLLJEJ
			select d).ToList();
	}

	public override void MAPDNMHOMOA()
	{
		base.MAPDNMHOMOA();
		JMLFCJGOOJN = HPGJEDJCMNM;
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		HPGJEDJCMNM = (List<T>)JPFCMHEDDEJ;
		JMLFCJGOOJN = HPGJEDJCMNM;
		LGCNDICBEGJ();
	}

	public List<T> DABAMHNAPLF()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (byte)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0x24*/;
		}
	}

	public override void AKHPANHMLIF()
	{
		GDHFFAEIJEA oIAPNLFMIFI = DDBAJHNHHDC.get_Item(0);
		foreach (GDHFFAEIJEA item in DDBAJHNHHDC)
		{
			if (item.BJHIGAPDGBP == SortId)
			{
				oIAPNLFMIFI = item;
				break;
			}
		}
		OIBPFMIJDFM(oIAPNLFMIFI);
		if (HPGJEDJCMNM != null)
		{
			LGCNDICBEGJ();
		}
		base.AKHPANHMLIF();
	}

	private List<T> PFGOKMPLLGP(List<T> HPGJEDJCMNM)
	{
		return (from d in HPGJEDJCMNM
			orderby d.GOPBIHCCKAD.LLHOLOLDGHL descending, d.IHEAEIAIEAK descending, d.AJPCMMCADEA descending, d.PAKJNBLLJEJ
			select d).ToList();
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		BFODLAFCLJK();
		foreach (GDHFFAEIJEA item in DDBAJHNHHDC)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.ECELNMCINFH);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.ECELNMCINFH);
		}
	}

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		FMHJHADBLOG = new List<ICGBLNBJGFO>();
		FMHJHADBLOG.Add(new ICGBLNBJGFO
		{
			BJHIGAPDGBP = 0,
			MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH(101006).EIMFKKINHMG.EFBNCCHMFCE,
			GPCAEFFCAME = "Icon_Professional_ALL"
		});
		for (int i = 0; i < LKPKEOCIFAI.POFLOCECNIK.Count; i++)
		{
			NJEACMNLNFB nJEACMNLNFB = LKPKEOCIFAI.POFLOCECNIK[i];
			FMHJHADBLOG.Add(new ICGBLNBJGFO
			{
				BJHIGAPDGBP = (int)nJEACMNLNFB.BJHIGAPDGBP,
				MOLMKCBPIAH = nJEACMNLNFB.MOLMKCBPIAH.EFBNCCHMFCE,
				GPCAEFFCAME = nJEACMNLNFB.HJANMMINPGN
			});
		}
		DDBAJHNHHDC = new List<GDHFFAEIJEA>();
		foreach (ECELNMCINFH value in Enum.GetValues(typeof(ECELNMCINFH)))
		{
			if (value != ECELNMCINFH.EndLessTowerPower && value != ECELNMCINFH.GachaDefault && value != ECELNMCINFH.GachaUpgrade && value != ECELNMCINFH.ExpertLevel && value != ECELNMCINFH.EsDefault && (!NLIMKBFEJDL || value != ECELNMCINFH.Level))
			{
				DDBAJHNHHDC.Add(new GDHFFAEIJEA
				{
					ECELNMCINFH = value,
					MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
				});
			}
		}
		OBIBHNGNHKN();
		AENOHOOAJKC();
	}

	public override void EAIBEJKLNHH()
	{
		MOBHMFCNPEO();
		NBJIJGHHGIO();
	}
}
