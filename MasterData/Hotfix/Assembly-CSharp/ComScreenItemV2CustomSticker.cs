using System;
using System.Collections.Generic;

public class ComScreenItemV2CustomSticker : ComScreenItemV2
{
	private List<IHLIMPKMAMA> HFFCLGPGNCJ;

	private List<IHLIMPKMAMA> LAPKPCBLCJN;

	private List<AKLDLDIDFCF> OEADFLFBOEB;

	public override string APPKJGCOPBM => "CustomStickerSortType";

	protected override object EJJBANCKJDH => OEADFLFBOEB;

	public override void AKHPANHMLIF()
	{
		if (OEADFLFBOEB.Count > 0)
		{
			SortId = OEADFLFBOEB.get_Item(0).BJHIGAPDGBP;
			OIBPFMIJDFM(OEADFLFBOEB.get_Item(0));
		}
	}

	public override void OBIBHNGNHKN()
	{
		SortId = GameSettingConfig.GetInt(APPKJGCOPBM, 801816);
	}

	public override object FNOOFEDENDP()
	{
		List<IHLIMPKMAMA> list = new List<IHLIMPKMAMA>();
		foreach (IHLIMPKMAMA item in LAPKPCBLCJN)
		{
			for (int i = 0; i < OEADFLFBOEB.Count; i++)
			{
				if (OEADFLFBOEB.get_Item(i).EOKENENNNKF == (EOKENENNNKF)SortId && item.LGANBHGNEGN == i + 1)
				{
					list.Add(item);
					break;
				}
			}
		}
		list.Sort((IHLIMPKMAMA x, IHLIMPKMAMA y) => x.HGPIFEECAEE.CompareTo(y.HGPIFEECAEE));
		return list;
	}

	public override void MPCNKJNKGOL()
	{
		IsDown = false;
		mBtn_TypeScreen.gameObject.SetActive(value: false);
		OCILDFPDHKJ.gameObject.SetActive(value: false);
		FilterId = 1;
		OEADFLFBOEB = new List<AKLDLDIDFCF>();
		int num = 1;
		foreach (EOKENENNNKF value in Enum.GetValues(typeof(EOKENENNNKF)))
		{
			OEADFLFBOEB.Add(new AKLDLDIDFCF
			{
				EOKENENNNKF = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
			});
			num++;
		}
		OBIBHNGNHKN();
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (AKLDLDIDFCF item in OEADFLFBOEB)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(item.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == item.BJHIGAPDGBP);
		}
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

	public ComScreenItemV2CustomSticker()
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
		OEADFLFBOEB = (List<AKLDLDIDFCF>)LCHDHKPOFMB;
		SortId = OEADFLFBOEB.get_Item(0).BJHIGAPDGBP;
		AKHPANHMLIF();
	}
}
