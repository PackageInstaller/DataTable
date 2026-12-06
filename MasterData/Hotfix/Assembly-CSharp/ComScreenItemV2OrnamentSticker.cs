using System;
using System.Collections.Generic;
using CommonFrameWork;

public class ComScreenItemV2OrnamentSticker : ComScreenItemV2
{
	private List<IKGPNNIONDB> HFFCLGPGNCJ;

	private List<IKGPNNIONDB> LAPKPCBLCJN;

	private List<CEJOAGDDPLC> JHBJGBNDKPA;

	public override string APPKJGCOPBM => "OrnamentStickerSortType";

	protected override object EJJBANCKJDH => JHBJGBNDKPA;

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		HFFCLGPGNCJ = (List<IKGPNNIONDB>)JPFCMHEDDEJ;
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

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (CEJOAGDDPLC item in JHBJGBNDKPA)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(item.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == item.BJHIGAPDGBP);
		}
	}

	public override void AKHPANHMLIF()
	{
		if (JHBJGBNDKPA.Count > 0)
		{
			SortId = JHBJGBNDKPA.get_Item(0).BJHIGAPDGBP;
			OIBPFMIJDFM(JHBJGBNDKPA.get_Item(0));
		}
	}

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		base.AMKMDIKFMGE(LCHDHKPOFMB);
		JHBJGBNDKPA = (List<CEJOAGDDPLC>)LCHDHKPOFMB;
		SortId = JHBJGBNDKPA.get_Item(0).BJHIGAPDGBP;
		AKHPANHMLIF();
	}

	public ComScreenItemV2OrnamentSticker()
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

	public override void OBIBHNGNHKN()
	{
		SortId = GameSettingConfig.GetInt(APPKJGCOPBM, 80044);
	}

	public override object FNOOFEDENDP()
	{
		List<IKGPNNIONDB> list = new List<IKGPNNIONDB>();
		int num = 0;
		for (int i = 0; i < JHBJGBNDKPA.Count; i++)
		{
			if (JHBJGBNDKPA.get_Item(i).HDCIHIPJMEK == (HDCIHIPJMEK)SortId)
			{
				num = 4 - i;
			}
		}
		foreach (IKGPNNIONDB item in LAPKPCBLCJN)
		{
			if (LKPKEOCIFAI.DAMPFBEGHME.GetDataById(item.ALPKHEJLMCH.HGPIFEECAEE).MICLJJNHJEA == num || SortId == 80044)
			{
				list.Add(item);
			}
		}
		list.Sort((IKGPNNIONDB x, IKGPNNIONDB y) =>
		{
			if (x.HDOJJLEPBFK != y.HDOJJLEPBFK)
			{
				if (!x.HDOJJLEPBFK)
				{
					return 1;
				}
				return -1;
			}
			if (x.FODFCDFMHCG == 0 && y.FODFCDFMHCG == 0)
			{
				int num2 = ((Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(x.ALPKHEJLMCH.IGODHGLMPKI, 0L) == 0) ? 1 : 0);
				int value = ((Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(y.ALPKHEJLMCH.IGODHGLMPKI, 0L) == 0) ? 1 : 0);
				AIGPGMOFHLN dataById = LKPKEOCIFAI.DAMPFBEGHME.GetDataById(x.ALPKHEJLMCH.HGPIFEECAEE);
				AIGPGMOFHLN dataById2 = LKPKEOCIFAI.DAMPFBEGHME.GetDataById(y.ALPKHEJLMCH.HGPIFEECAEE);
				return num2.CompareTo(value) * 4 + dataById.MICLJJNHJEA.CompareTo(dataById2.MICLJJNHJEA) * 2 + x.ALPKHEJLMCH.HGPIFEECAEE.CompareTo(y.ALPKHEJLMCH.HGPIFEECAEE);
			}
			return y.FODFCDFMHCG.CompareTo(x.FODFCDFMHCG);
		});
		return list;
	}

	public override void MPCNKJNKGOL()
	{
		IsDown = false;
		mBtn_TypeScreen.gameObject.SetActive(value: false);
		OCILDFPDHKJ.gameObject.SetActive(value: false);
		FilterId = 1;
		JHBJGBNDKPA = new List<CEJOAGDDPLC>();
		int num = 1;
		foreach (HDCIHIPJMEK value in Enum.GetValues(typeof(HDCIHIPJMEK)))
		{
			JHBJGBNDKPA.Add(new CEJOAGDDPLC
			{
				HDCIHIPJMEK = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
			});
			num++;
		}
		OBIBHNGNHKN();
	}
}
