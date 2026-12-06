using System;
using System.Collections.Generic;

public class ComScreenItemV2FurnitureOutfit : ComScreenItemV2
{
	private List<LBNLMEEKMBK> HFFCLGPGNCJ;

	private List<LBNLMEEKMBK> LAPKPCBLCJN;

	private List<FPLEBMPCOHL> EHHDNBCIKEE;

	public override string APPKJGCOPBM => "FurnitureOutfitSortType";

	protected override object EJJBANCKJDH => EHHDNBCIKEE;

	public unsafe override void FHOBNHJEANN()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF4*/;
	}

	public override void AKHPANHMLIF()
	{
		if (EHHDNBCIKEE.Count > 0)
		{
			SortId = EHHDNBCIKEE.get_Item(0).BJHIGAPDGBP;
			OIBPFMIJDFM(EHHDNBCIKEE.get_Item(0));
		}
	}

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		base.AMKMDIKFMGE(LCHDHKPOFMB);
		EHHDNBCIKEE = (List<FPLEBMPCOHL>)LCHDHKPOFMB;
		SortId = EHHDNBCIKEE.get_Item(0).BJHIGAPDGBP;
		AKHPANHMLIF();
	}

	public override void MPCNKJNKGOL()
	{
		IsDown = false;
		mBtn_TypeScreen.gameObject.SetActive(value: false);
		EHHDNBCIKEE = new List<FPLEBMPCOHL>();
		foreach (HCOJJKHKMOE value in Enum.GetValues(typeof(HCOJJKHKMOE)))
		{
			EHHDNBCIKEE.Add(new FPLEBMPCOHL
			{
				HCOJJKHKMOE = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
			});
		}
		OBIBHNGNHKN();
	}

	public override object FNOOFEDENDP()
	{
		List<LBNLMEEKMBK> list = new List<LBNLMEEKMBK>();
		foreach (LBNLMEEKMBK item in LAPKPCBLCJN)
		{
			list.Add(item);
		}
		return list;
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

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		HFFCLGPGNCJ = (List<LBNLMEEKMBK>)JPFCMHEDDEJ;
		LAPKPCBLCJN = HFFCLGPGNCJ;
		HJGEEPHJFBJ();
		LGCNDICBEGJ();
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (FPLEBMPCOHL item in EHHDNBCIKEE)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(item.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == item.BJHIGAPDGBP);
		}
	}

	public ComScreenItemV2FurnitureOutfit()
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

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		HCOJJKHKMOE sortId = (HCOJJKHKMOE)SortId;
		if (sortId == HCOJJKHKMOE.Rank)
		{
			LAPKPCBLCJN.Sort((LBNLMEEKMBK a, LBNLMEEKMBK b) =>
			{
				if (a.JCKLKPMBLED != b.JCKLKPMBLED)
				{
					if (!a.JCKLKPMBLED)
					{
						return 1;
					}
					return -1;
				}
				if (a.CLOGBPAPLBC != b.CLOGBPAPLBC)
				{
					if (a.CLOGBPAPLBC >= b.CLOGBPAPLBC)
					{
						return 1;
					}
					return -1;
				}
				if (a.DKDGFOIHGJE != b.DKDGFOIHGJE)
				{
					if (a.DKDGFOIHGJE <= b.DKDGFOIHGJE)
					{
						return 1;
					}
					return -1;
				}
				return (a.ANMNDKFBGLL >= b.ANMNDKFBGLL) ? 1 : (-1);
			});
		}
		if (IsReverse)
		{
			LAPKPCBLCJN.Reverse();
		}
	}
}
