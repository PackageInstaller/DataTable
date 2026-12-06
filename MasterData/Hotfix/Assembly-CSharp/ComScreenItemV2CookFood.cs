using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class ComScreenItemV2CookFood : ComScreenItemV2
{
	private List<DIBHIKMOANN> HFFCLGPGNCJ;

	private List<DIBHIKMOANN> LAPKPCBLCJN;

	private List<INEDEEOBMCA> NBGAMDFDLFB;

	public override string APPKJGCOPBM => "CookFoodSortType";

	protected override object EJJBANCKJDH => NBGAMDFDLFB;

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		HFFCLGPGNCJ = (List<DIBHIKMOANN>)JPFCMHEDDEJ;
		LAPKPCBLCJN = HFFCLGPGNCJ;
		HJGEEPHJFBJ();
		LGCNDICBEGJ();
	}

	public override void AKHPANHMLIF()
	{
		if (NBGAMDFDLFB.Count > 0)
		{
			SortId = NBGAMDFDLFB.get_Item(0).BJHIGAPDGBP;
			OIBPFMIJDFM(NBGAMDFDLFB.get_Item(0));
		}
	}

	[CompilerGenerated]
	private int DDDPLNHENDJ(DIBHIKMOANN ACCGGGPIHAM, DIBHIKMOANN FMDHHEJLPML)
	{
		int num = (ACCGGGPIHAM.CJDBGAAANPA ? 4 : 0);
		int num2 = (FMDHHEJLPML.CJDBGAAANPA ? 4 : 0);
		int num3 = ((!ACCGGGPIHAM.FGNBELOMJEB) ? 2 : 0);
		int num4 = ((!FMDHHEJLPML.FGNBELOMJEB) ? 2 : 0);
		if (IsReverse)
		{
			return (num + num3).CompareTo(num2 + num4) * 8 + ACCGGGPIHAM.CBLHHMLLKCE.CompareTo(FMDHHEJLPML.CBLHHMLLKCE) * 4 + ACCGGGPIHAM.IILPPJKCLIO.CompareTo(FMDHHEJLPML.IILPPJKCLIO) * 2 - ACCGGGPIHAM.BJHIGAPDGBP.CompareTo(FMDHHEJLPML.BJHIGAPDGBP);
		}
		return (num + num3).CompareTo(num2 + num4) * 8 - ACCGGGPIHAM.CBLHHMLLKCE.CompareTo(FMDHHEJLPML.CBLHHMLLKCE) * 4 - ACCGGGPIHAM.IILPPJKCLIO.CompareTo(FMDHHEJLPML.IILPPJKCLIO) * 2 + ACCGGGPIHAM.BJHIGAPDGBP.CompareTo(FMDHHEJLPML.BJHIGAPDGBP);
	}

	public override void OBIBHNGNHKN()
	{
		SortId = GameSettingConfig.GetInt(APPKJGCOPBM, 82001);
	}

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		base.AMKMDIKFMGE(LCHDHKPOFMB);
		NBGAMDFDLFB = (List<INEDEEOBMCA>)LCHDHKPOFMB;
		SortId = NBGAMDFDLFB.get_Item(0).BJHIGAPDGBP;
		AKHPANHMLIF();
	}

	public override void MPCNKJNKGOL()
	{
		IsDown = false;
		mBtn_TypeScreen.gameObject.SetActive(value: false);
		NBGAMDFDLFB = new List<INEDEEOBMCA>();
		foreach (FPGOELOBKLE value in Enum.GetValues(typeof(FPGOELOBKLE)))
		{
			NBGAMDFDLFB.Add(new INEDEEOBMCA
			{
				FPGOELOBKLE = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
			});
		}
		OBIBHNGNHKN();
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		switch ((FPGOELOBKLE)SortId)
		{
		case FPGOELOBKLE.Level:
			LAPKPCBLCJN.Sort((DIBHIKMOANN ACCGGGPIHAM, DIBHIKMOANN FMDHHEJLPML) =>
			{
				int num = (ACCGGGPIHAM.CJDBGAAANPA ? 4 : 0);
				int num2 = (FMDHHEJLPML.CJDBGAAANPA ? 4 : 0);
				int num3 = ((!ACCGGGPIHAM.FGNBELOMJEB) ? 2 : 0);
				int num4 = ((!FMDHHEJLPML.FGNBELOMJEB) ? 2 : 0);
				return IsReverse ? ((num + num3).CompareTo(num2 + num4) * 8 + ACCGGGPIHAM.CBLHHMLLKCE.CompareTo(FMDHHEJLPML.CBLHHMLLKCE) * 4 + ACCGGGPIHAM.IILPPJKCLIO.CompareTo(FMDHHEJLPML.IILPPJKCLIO) * 2 - ACCGGGPIHAM.BJHIGAPDGBP.CompareTo(FMDHHEJLPML.BJHIGAPDGBP)) : ((num + num3).CompareTo(num2 + num4) * 8 - ACCGGGPIHAM.CBLHHMLLKCE.CompareTo(FMDHHEJLPML.CBLHHMLLKCE) * 4 - ACCGGGPIHAM.IILPPJKCLIO.CompareTo(FMDHHEJLPML.IILPPJKCLIO) * 2 + ACCGGGPIHAM.BJHIGAPDGBP.CompareTo(FMDHHEJLPML.BJHIGAPDGBP));
			});
			break;
		case FPGOELOBKLE.Rank:
			LAPKPCBLCJN.Sort((DIBHIKMOANN ACCGGGPIHAM, DIBHIKMOANN FMDHHEJLPML) =>
			{
				int num = (ACCGGGPIHAM.CJDBGAAANPA ? 4 : 0);
				int num2 = (FMDHHEJLPML.CJDBGAAANPA ? 4 : 0);
				int num3 = ((!ACCGGGPIHAM.FGNBELOMJEB) ? 2 : 0);
				int num4 = ((!FMDHHEJLPML.FGNBELOMJEB) ? 2 : 0);
				return IsReverse ? ((num + num3).CompareTo(num2 + num4) * 8 + ACCGGGPIHAM.IILPPJKCLIO.CompareTo(FMDHHEJLPML.IILPPJKCLIO) * 4 + ACCGGGPIHAM.CBLHHMLLKCE.CompareTo(FMDHHEJLPML.CBLHHMLLKCE) * 2 - ACCGGGPIHAM.BJHIGAPDGBP.CompareTo(FMDHHEJLPML.BJHIGAPDGBP)) : ((num + num3).CompareTo(num2 + num4) * 8 - ACCGGGPIHAM.IILPPJKCLIO.CompareTo(FMDHHEJLPML.IILPPJKCLIO) * 4 - ACCGGGPIHAM.CBLHHMLLKCE.CompareTo(FMDHHEJLPML.CBLHHMLLKCE) * 2 + ACCGGGPIHAM.BJHIGAPDGBP.CompareTo(FMDHHEJLPML.BJHIGAPDGBP));
			});
			break;
		}
	}

	public override object FNOOFEDENDP()
	{
		List<DIBHIKMOANN> list = new List<DIBHIKMOANN>();
		foreach (DIBHIKMOANN item in LAPKPCBLCJN)
		{
			list.Add(item);
		}
		return list;
	}

	public ComScreenItemV2CookFood()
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
	private int NGPOJDJHEBD(DIBHIKMOANN ACCGGGPIHAM, DIBHIKMOANN FMDHHEJLPML)
	{
		int num = (ACCGGGPIHAM.CJDBGAAANPA ? 4 : 0);
		int num2 = (FMDHHEJLPML.CJDBGAAANPA ? 4 : 0);
		int num3 = ((!ACCGGGPIHAM.FGNBELOMJEB) ? 2 : 0);
		int num4 = ((!FMDHHEJLPML.FGNBELOMJEB) ? 2 : 0);
		if (IsReverse)
		{
			return (num + num3).CompareTo(num2 + num4) * 8 + ACCGGGPIHAM.IILPPJKCLIO.CompareTo(FMDHHEJLPML.IILPPJKCLIO) * 4 + ACCGGGPIHAM.CBLHHMLLKCE.CompareTo(FMDHHEJLPML.CBLHHMLLKCE) * 2 - ACCGGGPIHAM.BJHIGAPDGBP.CompareTo(FMDHHEJLPML.BJHIGAPDGBP);
		}
		return (num + num3).CompareTo(num2 + num4) * 8 - ACCGGGPIHAM.IILPPJKCLIO.CompareTo(FMDHHEJLPML.IILPPJKCLIO) * 4 - ACCGGGPIHAM.CBLHHMLLKCE.CompareTo(FMDHHEJLPML.CBLHHMLLKCE) * 2 + ACCGGGPIHAM.BJHIGAPDGBP.CompareTo(FMDHHEJLPML.BJHIGAPDGBP);
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (INEDEEOBMCA item in NBGAMDFDLFB)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(item.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == item.BJHIGAPDGBP);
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
}
