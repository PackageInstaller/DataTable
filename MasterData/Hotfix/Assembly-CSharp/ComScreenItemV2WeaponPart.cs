using System;
using System.Collections.Generic;
using CommonFrameWork;

public class ComScreenItemV2WeaponPart : ComScreenItemV2WeaponPartMultiBase
{
	private List<GMAHDCIBHON> HALPBPEOINA;

	public override string APPKJGCOPBM
	{
		get
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	protected override object EJJBANCKJDH => HALPBPEOINA;

	public void PNBOCDCLIDC(int DHPNLCAPGJI)
	{
		BNCAPKLDMBC = DHPNLCAPGJI;
		if (CEONKPCCCBO != null)
		{
			ECMMPHNOABF();
		}
	}

	public override void AKHPANHMLIF()
	{
		GMAHDCIBHON oIAPNLFMIFI = HALPBPEOINA.get_Item(0);
		foreach (GMAHDCIBHON item in HALPBPEOINA)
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

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		MHFAMHJOIEO = (List<PACDLCIAFCK>)JPFCMHEDDEJ;
		MHFAMHJOIEO = Singleton<IDIKFEAIMIJ>.Instance.BOAGIFNEPBF(MHFAMHJOIEO);
		DABCNBANMPF = MHFAMHJOIEO;
		LGCNDICBEGJ();
	}

	public override void OBIBHNGNHKN()
	{
		SortId = GameSettingConfig.GetInt(APPKJGCOPBM, 250048);
	}

	public void HBGNEAPEKKL(int ADPMPMILPIF)
	{
		MKELGFFAMPP = ADPMPMILPIF;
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
		foreach (GMAHDCIBHON item in HALPBPEOINA)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.KIGPHGIBIAK);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.KIGPHGIBIAK);
		}
	}

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		HALPBPEOINA = new List<GMAHDCIBHON>();
		foreach (KIGPHGIBIAK value in Enum.GetValues(typeof(KIGPHGIBIAK)))
		{
			HALPBPEOINA.Add(new GMAHDCIBHON
			{
				KIGPHGIBIAK = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
			});
		}
		OBIBHNGNHKN();
	}

	public override object FNOOFEDENDP()
	{
		return DABCNBANMPF;
	}

	public ComScreenItemV2WeaponPart()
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

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		if (SortId != 0)
		{
			switch ((KIGPHGIBIAK)SortId)
			{
			case KIGPHGIBIAK.Rank:
				DABCNBANMPF = Singleton<IDIKFEAIMIJ>.Instance.BOAGIFNEPBF(DABCNBANMPF);
				break;
			case KIGPHGIBIAK.GetTime:
				DABCNBANMPF = Singleton<IDIKFEAIMIJ>.Instance.OJPNLNGGBOF(DABCNBANMPF);
				break;
			default:
				SortId = 250048;
				KAPHEOOPLNA(SortId);
				DABCNBANMPF = Singleton<IDIKFEAIMIJ>.Instance.BOAGIFNEPBF(DABCNBANMPF);
				break;
			}
			MEIPBMPHEOL();
		}
		if (IsReverse)
		{
			DABCNBANMPF.Reverse();
		}
	}
}
