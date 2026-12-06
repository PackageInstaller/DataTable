using System;
using System.Collections.Generic;

public class ComScreenItemV2FurnitureTheme : ComScreenItemV2
{
	private List<HFDKBKOALCO> ALNJELBJION;

	private List<HFDKBKOALCO> IEJIDCBBHJK;

	private List<IHIHDKPHCKI> AFGNOBHHBLK;

	public override string APPKJGCOPBM => "FurnitureThemeSortType";

	protected override object EJJBANCKJDH => AFGNOBHHBLK;

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		ALNJELBJION = (List<HFDKBKOALCO>)JPFCMHEDDEJ;
		IEJIDCBBHJK = ALNJELBJION;
		HJGEEPHJFBJ();
		LGCNDICBEGJ();
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		MCOKLFLCPFL sortId = (MCOKLFLCPFL)SortId;
		if (sortId == MCOKLFLCPFL.Rank)
		{
			IEJIDCBBHJK.Sort(checked((HFDKBKOALCO a, HFDKBKOALCO b) =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
				{
					_ = /*Error near IL_0003: Stack underflow*/* /*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xFD*/;
				}
				/*Error near IL_0051: Read out of bounds.*/;
			}));
		}
		if (IsReverse)
		{
			IEJIDCBBHJK.Reverse();
		}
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

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (IHIHDKPHCKI item in AFGNOBHHBLK)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(item.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == item.BJHIGAPDGBP);
		}
	}

	public ComScreenItemV2FurnitureTheme()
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
		AFGNOBHHBLK = (List<IHIHDKPHCKI>)LCHDHKPOFMB;
		SortId = AFGNOBHHBLK.get_Item(0).BJHIGAPDGBP;
		AKHPANHMLIF();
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
		if (AFGNOBHHBLK.Count > 0)
		{
			SortId = AFGNOBHHBLK.get_Item(0).BJHIGAPDGBP;
			OIBPFMIJDFM(AFGNOBHHBLK.get_Item(0));
		}
	}

	public override void MPCNKJNKGOL()
	{
		IsDown = false;
		mBtn_TypeScreen.gameObject.SetActive(value: false);
		AFGNOBHHBLK = new List<IHIHDKPHCKI>();
		foreach (MCOKLFLCPFL value in Enum.GetValues(typeof(MCOKLFLCPFL)))
		{
			AFGNOBHHBLK.Add(new IHIHDKPHCKI
			{
				MCOKLFLCPFL = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
			});
		}
		OBIBHNGNHKN();
	}

	public override object FNOOFEDENDP()
	{
		List<HFDKBKOALCO> list = new List<HFDKBKOALCO>();
		foreach (HFDKBKOALCO item in IEJIDCBBHJK)
		{
			list.Add(item);
		}
		return list;
	}
}
