using System;
using System.Collections.Generic;
using CommonFrameWork;

public class ComScreenItemV2WeaponPartPowerUp : ComScreenItemV2WeaponPartMultiBase
{
	private List<DJEHNNBPHMD> DDBAJHNHHDC;

	public override string APPKJGCOPBM => "WeaponPartPowerUpSortType";

	public override void AKHPANHMLIF()
	{
		DJEHNNBPHMD oIAPNLFMIFI = DDBAJHNHHDC.get_Item(0);
		foreach (DJEHNNBPHMD item in DDBAJHNHHDC)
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
		//IL_0004: Invalid comparison between Unknown and F8
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0006: Stack underflow*/ < ((double[])/*Error near IL_0004: Stack underflow*/)[7])
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_000b: Stack underflow*/ != *(float*)(sbyte)(/*Error near IL_0007: Stack underflow*/ - /*Error near IL_0007: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ <= /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (((int[])/*Error near IL_000e: Stack underflow*/)[/*Error near IL_000e: Stack underflow*/] > -1)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (DJEHNNBPHMD item in DDBAJHNHHDC)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.FONCFONEFOF);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.FONCFONEFOF);
		}
	}

	public uint IFMCPHBPCIE()
	{
		FONCFONEFOF sortId = (FONCFONEFOF)SortId;
		string text = sortId.ToString();
		return uint.Parse(text.Substring(text.Length - 1));
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch (7)
		{
		default:
			/*Error: End of method reached without returning.*/;
		case 0:
			/*Error: Invalid branch target*/;
		case 1:
			/*Error: Invalid branch target*/;
		case 2:
			/*Error: Invalid branch target*/;
		case 3:
			/*Error: Invalid branch target*/;
		case 4:
			/*Error: Invalid branch target*/;
		case 5:
			/*Error: Invalid branch target*/;
		case 6:
			/*Error: Invalid branch target*/;
		case 7:
			/*Error: Invalid branch target*/;
		case 8:
			/*Error: Invalid branch target*/;
		}
	}

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		DDBAJHNHHDC = new List<DJEHNNBPHMD>();
		foreach (FONCFONEFOF value in Enum.GetValues(typeof(FONCFONEFOF)))
		{
			DDBAJHNHHDC.Add(new DJEHNNBPHMD
			{
				FONCFONEFOF = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
			});
		}
		OBIBHNGNHKN();
	}

	public override object FNOOFEDENDP()
	{
		return DABCNBANMPF;
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		DABCNBANMPF = Singleton<IDIKFEAIMIJ>.Instance.BOAGIFNEPBF(DABCNBANMPF);
		MEIPBMPHEOL();
		if (!IsReverse)
		{
			DABCNBANMPF.Reverse();
		}
	}

	public ComScreenItemV2WeaponPartPowerUp()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ > checked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
