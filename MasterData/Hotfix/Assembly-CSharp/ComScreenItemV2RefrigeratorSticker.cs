using System;
using System.Collections.Generic;

public class ComScreenItemV2RefrigeratorSticker : ComScreenItemV2
{
	private List<IHLIMPKMAMA> HFFCLGPGNCJ;

	private List<IHLIMPKMAMA> LAPKPCBLCJN;

	private List<LLELMCANDFI> OEADFLFBOEB;

	public override string APPKJGCOPBM => "RefrigeratorStickerSortType";

	protected override object EJJBANCKJDH => OEADFLFBOEB;

	public override void OBIBHNGNHKN()
	{
		SortId = GameSettingConfig.GetInt(APPKJGCOPBM, 801821);
	}

	public ComScreenItemV2RefrigeratorSticker()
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
		OEADFLFBOEB = (List<LLELMCANDFI>)LCHDHKPOFMB;
		SortId = OEADFLFBOEB.get_Item(0).BJHIGAPDGBP;
		AKHPANHMLIF();
	}

	public override object FNOOFEDENDP()
	{
		List<IHLIMPKMAMA> list = new List<IHLIMPKMAMA>();
		foreach (IHLIMPKMAMA item in LAPKPCBLCJN)
		{
			for (int i = 0; i < OEADFLFBOEB.Count; i++)
			{
				if (OEADFLFBOEB.get_Item(i).FGNNLLHFHAO == (FGNNLLHFHAO)SortId && item.LGANBHGNEGN == (uint)(i + 1))
				{
					list.Add(item);
					break;
				}
			}
		}
		return list;
	}

	public override void MPCNKJNKGOL()
	{
		IsDown = false;
		OCILDFPDHKJ.gameObject.SetActive(value: false);
		mBtn_TypeScreen.gameObject.SetActive(value: false);
		FilterId = 1;
		OEADFLFBOEB = new List<LLELMCANDFI>();
		int num = 1;
		foreach (FGNNLLHFHAO value in Enum.GetValues(typeof(FGNNLLHFHAO)))
		{
			OEADFLFBOEB.Add(new LLELMCANDFI
			{
				FGNNLLHFHAO = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
			});
			num++;
		}
		OBIBHNGNHKN();
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		HFFCLGPGNCJ = (List<IHLIMPKMAMA>)JPFCMHEDDEJ;
		LAPKPCBLCJN = HFFCLGPGNCJ;
		HJGEEPHJFBJ();
		LGCNDICBEGJ();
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

	public override void AKHPANHMLIF()
	{
		if (OEADFLFBOEB.Count > 0)
		{
			SortId = OEADFLFBOEB.get_Item(0).BJHIGAPDGBP;
			OIBPFMIJDFM(OEADFLFBOEB.get_Item(0));
		}
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (LLELMCANDFI item in OEADFLFBOEB)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(item.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == item.BJHIGAPDGBP);
		}
	}
}
