using System;
using System.Collections.Generic;
using System.Linq;

public class ComScreenItemV2DarkovHandbookItem : ComScreenItemV2
{
	private List<CMEANPILAEG> PNHFFEJICDC;

	private List<CMEANPILAEG> KFAEDEJAGHP;

	private List<MFKNDPOCBMK> PLHDHIABAGF;

	public override string APPKJGCOPBM => "DarkovHandbookItemSortType";

	protected override object EJJBANCKJDH => PLHDHIABAGF;

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		AEHECMKIIKL sortId = (AEHECMKIIKL)SortId;
		if (sortId == AEHECMKIIKL.Rank)
		{
			KFAEDEJAGHP = (from data in KFAEDEJAGHP
				orderby LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(data.IHCHOJFOAAJ).LLHOLOLDGHL descending, data.IHCHOJFOAAJ descending
				select data).ToList();
		}
		if (IsReverse)
		{
			KFAEDEJAGHP.Reverse();
		}
	}

	public ComScreenItemV2DarkovHandbookItem()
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
		List<CMEANPILAEG> list = new List<CMEANPILAEG>();
		foreach (CMEANPILAEG item in KFAEDEJAGHP)
		{
			list.Add(item);
		}
		return list;
	}

	public override void OBIBHNGNHKN()
	{
		SortId = GameSettingConfig.GetInt(APPKJGCOPBM, 220068);
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		List<CMEANPILAEG> list = (List<CMEANPILAEG>)JPFCMHEDDEJ;
		if (PNHFFEJICDC == null || !PNHFFEJICDC.SequenceEqual(list))
		{
			PNHFFEJICDC = list.ToList();
		}
		OBIBHNGNHKN();
		KFAEDEJAGHP = PNHFFEJICDC;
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
		MFKNDPOCBMK oIAPNLFMIFI = PLHDHIABAGF.get_Item(0);
		foreach (MFKNDPOCBMK item in PLHDHIABAGF)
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

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		BFODLAFCLJK();
		foreach (MFKNDPOCBMK item in PLHDHIABAGF)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.HFDBCDIPCGL);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.HFDBCDIPCGL);
		}
	}

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		base.AMKMDIKFMGE(LCHDHKPOFMB);
		MPCNKJNKGOL();
		AIKOOBOIANL();
	}

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		mBtn_TypeScreen.gameObject.SetActive(value: false);
		PLHDHIABAGF = new List<MFKNDPOCBMK>();
		foreach (AEHECMKIIKL value in Enum.GetValues(typeof(AEHECMKIIKL)))
		{
			PLHDHIABAGF.Add(new MFKNDPOCBMK
			{
				HFDBCDIPCGL = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
			});
		}
		OBIBHNGNHKN();
	}

	public override void HJGEEPHJFBJ()
	{
		base.HJGEEPHJFBJ();
		List<CMEANPILAEG> list = new List<CMEANPILAEG>();
		if (FilterId.Equals(0))
		{
			KFAEDEJAGHP = PNHFFEJICDC;
		}
		else
		{
			foreach (CMEANPILAEG item in PNHFFEJICDC)
			{
				if (item.NLCEOGLCJCH == FilterId)
				{
					list.Add(item);
				}
			}
			KFAEDEJAGHP = list;
		}
		LGCNDICBEGJ();
	}
}
