using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class ComScreenItemV2CookAttrFood : ComScreenItemV2
{
	private List<KLIHJEOJHKL> HFFCLGPGNCJ;

	private List<KLIHJEOJHKL> LAPKPCBLCJN;

	private List<NKJNFMFFDFN> NBGAMDFDLFB;

	public override string APPKJGCOPBM => "CookFoodSortType";

	protected override object EJJBANCKJDH => NBGAMDFDLFB;

	public override object FNOOFEDENDP()
	{
		List<KLIHJEOJHKL> list = new List<KLIHJEOJHKL>();
		foreach (KLIHJEOJHKL item in LAPKPCBLCJN)
		{
			list.Add(item);
		}
		return list;
	}

	[CompilerGenerated]
	private int NGPOJDJHEBD(KLIHJEOJHKL ACCGGGPIHAM, KLIHJEOJHKL FMDHHEJLPML)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF1*/;
	}

	public override void AKHPANHMLIF()
	{
		if (NBGAMDFDLFB.Count > 0)
		{
			SortId = NBGAMDFDLFB.get_Item(0).BJHIGAPDGBP;
			OIBPFMIJDFM(NBGAMDFDLFB.get_Item(0));
		}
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

	public unsafe override void FHOBNHJEANN()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF4*/;
	}

	public override void MPCNKJNKGOL()
	{
		IsDown = false;
		mBtn_TypeScreen.gameObject.SetActive(value: false);
		NBGAMDFDLFB = new List<NKJNFMFFDFN>();
		foreach (IBPMIPJPDKB value in Enum.GetValues(typeof(IBPMIPJPDKB)))
		{
			NBGAMDFDLFB.Add(new NKJNFMFFDFN
			{
				IBPMIPJPDKB = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
			});
		}
		OBIBHNGNHKN();
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		HFFCLGPGNCJ = (List<KLIHJEOJHKL>)JPFCMHEDDEJ;
		LAPKPCBLCJN = HFFCLGPGNCJ;
		HJGEEPHJFBJ();
		LGCNDICBEGJ();
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (NKJNFMFFDFN item in NBGAMDFDLFB)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(item.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == item.BJHIGAPDGBP);
		}
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		switch ((IBPMIPJPDKB)SortId)
		{
		case IBPMIPJPDKB.FilterId:
			LAPKPCBLCJN.Sort((KLIHJEOJHKL ACCGGGPIHAM, KLIHJEOJHKL FMDHHEJLPML) => IsReverse ? FMDHHEJLPML.EEFGFJKALEG.CompareTo(ACCGGGPIHAM.EEFGFJKALEG) : ACCGGGPIHAM.EEFGFJKALEG.CompareTo(FMDHHEJLPML.EEFGFJKALEG));
			break;
		case IBPMIPJPDKB.Rank:
			LAPKPCBLCJN.Sort((KLIHJEOJHKL ACCGGGPIHAM, KLIHJEOJHKL FMDHHEJLPML) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF1*/;
			});
			break;
		}
	}

	[CompilerGenerated]
	private int DDDPLNHENDJ(KLIHJEOJHKL ACCGGGPIHAM, KLIHJEOJHKL FMDHHEJLPML)
	{
		if (IsReverse)
		{
			return FMDHHEJLPML.EEFGFJKALEG.CompareTo(ACCGGGPIHAM.EEFGFJKALEG);
		}
		return ACCGGGPIHAM.EEFGFJKALEG.CompareTo(FMDHHEJLPML.EEFGFJKALEG);
	}

	public ComScreenItemV2CookAttrFood()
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

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		base.AMKMDIKFMGE(LCHDHKPOFMB);
		NBGAMDFDLFB = (List<NKJNFMFFDFN>)LCHDHKPOFMB;
		SortId = NBGAMDFDLFB.get_Item(0).BJHIGAPDGBP;
		AKHPANHMLIF();
	}
}
