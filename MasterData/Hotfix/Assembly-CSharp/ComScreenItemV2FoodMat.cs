using System;
using System.Collections.Generic;
using System.Linq;

public class ComScreenItemV2FoodMat : ComScreenItemV2
{
	private List<JHPDIBAJOBL> HFFCLGPGNCJ;

	private List<JHPDIBAJOBL> LAPKPCBLCJN;

	private List<CPMFBJMEEJE> CPMPFGCANBM;

	public override string APPKJGCOPBM => "FoodMatSortType";

	protected override object EJJBANCKJDH => CPMPFGCANBM;

	public ComScreenItemV2FoodMat()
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
		BBBCBOAHHKO sortId = (BBBCBOAHHKO)SortId;
		if (sortId != BBBCBOAHHKO.Rank)
		{
			return;
		}
		LAPKPCBLCJN = LAPKPCBLCJN.OrderBy((JHPDIBAJOBL d) => d.AJMMNLAEJDP).ThenBy((Func<JHPDIBAJOBL, uint>)((JHPDIBAJOBL d) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xA9*/;
		})).ToList();
		if (IsReverse)
		{
			LAPKPCBLCJN.Reverse();
		}
	}

	public override void OBIBHNGNHKN()
	{
		SortId = GameSettingConfig.GetInt(APPKJGCOPBM, 250048);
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

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		HFFCLGPGNCJ = (List<JHPDIBAJOBL>)JPFCMHEDDEJ;
		LAPKPCBLCJN = HFFCLGPGNCJ;
		HJGEEPHJFBJ();
		LGCNDICBEGJ();
	}

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		base.AMKMDIKFMGE(LCHDHKPOFMB);
		CPMPFGCANBM = (List<CPMFBJMEEJE>)LCHDHKPOFMB;
		SortId = CPMPFGCANBM.get_Item(0).BJHIGAPDGBP;
		AKHPANHMLIF();
	}

	public override void MPCNKJNKGOL()
	{
		IsDown = false;
		mBtn_TypeScreen.gameObject.SetActive(value: false);
		CPMPFGCANBM = new List<CPMFBJMEEJE>();
		foreach (BBBCBOAHHKO value in Enum.GetValues(typeof(BBBCBOAHHKO)))
		{
			CPMPFGCANBM.Add(new CPMFBJMEEJE
			{
				BBBCBOAHHKO = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
			});
		}
		OBIBHNGNHKN();
	}

	public override object FNOOFEDENDP()
	{
		List<JHPDIBAJOBL> list = new List<JHPDIBAJOBL>();
		foreach (JHPDIBAJOBL item in LAPKPCBLCJN)
		{
			list.Add(item);
		}
		return list;
	}

	public override void AKHPANHMLIF()
	{
		if (CPMPFGCANBM.Count > 0)
		{
			SortId = CPMPFGCANBM.get_Item(0).BJHIGAPDGBP;
			OIBPFMIJDFM(CPMPFGCANBM.get_Item(0));
		}
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (CPMFBJMEEJE item in CPMPFGCANBM)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(item.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == item.BJHIGAPDGBP);
		}
	}
}
