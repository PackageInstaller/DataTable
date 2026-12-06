using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class ComScreenItemV2CookLoveFood : ComScreenItemV2
{
	private List<KLIHJEOJHKL> HFFCLGPGNCJ;

	private List<KLIHJEOJHKL> LAPKPCBLCJN;

	private List<GNMKLNCOMBJ> NBGAMDFDLFB;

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

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		HFFCLGPGNCJ = (List<KLIHJEOJHKL>)JPFCMHEDDEJ;
		LAPKPCBLCJN = HFFCLGPGNCJ;
		HJGEEPHJFBJ();
		LGCNDICBEGJ();
	}

	public override void MPCNKJNKGOL()
	{
		IsDown = false;
		mBtn_TypeScreen.gameObject.SetActive(value: false);
		NBGAMDFDLFB = new List<GNMKLNCOMBJ>();
		foreach (AJHFDIHJNOM value in Enum.GetValues(typeof(AJHFDIHJNOM)))
		{
			NBGAMDFDLFB.Add(new GNMKLNCOMBJ
			{
				AJHFDIHJNOM = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
			});
		}
		OBIBHNGNHKN();
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		AJHFDIHJNOM sortId = (AJHFDIHJNOM)SortId;
		if (sortId != AJHFDIHJNOM.Rank)
		{
			return;
		}
		LAPKPCBLCJN.Sort((KLIHJEOJHKL ACCGGGPIHAM, KLIHJEOJHKL FMDHHEJLPML) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF1*/;
		});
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

	public override void AKHPANHMLIF()
	{
		if (NBGAMDFDLFB.Count > 0)
		{
			SortId = NBGAMDFDLFB.get_Item(0).BJHIGAPDGBP;
			OIBPFMIJDFM(NBGAMDFDLFB.get_Item(0));
		}
	}

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		base.AMKMDIKFMGE(LCHDHKPOFMB);
		NBGAMDFDLFB = (List<GNMKLNCOMBJ>)LCHDHKPOFMB;
		SortId = NBGAMDFDLFB.get_Item(0).BJHIGAPDGBP;
		AKHPANHMLIF();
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

	public ComScreenItemV2CookLoveFood()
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

	[CompilerGenerated]
	private int DDDPLNHENDJ(KLIHJEOJHKL ACCGGGPIHAM, KLIHJEOJHKL FMDHHEJLPML)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF1*/;
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (GNMKLNCOMBJ item in NBGAMDFDLFB)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(item.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == item.BJHIGAPDGBP);
		}
	}
}
