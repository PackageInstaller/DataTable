using System;
using System.Collections.Generic;
using System.Linq;
using Google.Protobuf.Collections;

public class ComScreenItemV2WeaponSkin : ComScreenItemV2
{
	private MFJBHGKIIHO LNPBPAGEKOL;

	private static string MDNCIHNDIBO = "WeaponSkinSortType";

	private List<uint> EOHAEHNFGAL;

	private List<uint> LFDJPJOKBMC;

	private List<CELIGHEOLLK> HLNEFGALGMK;

	public MFJBHGKIIHO MFJBHGKIIHO
	{
		get
		{
			return LNPBPAGEKOL;
		}
		set
		{
			LNPBPAGEKOL = value;
		}
	}

	public override string APPKJGCOPBM => MDNCIHNDIBO + LNPBPAGEKOL;

	public override void MPCNKJNKGOL()
	{
		HDOBCLLKPOF(DOPNDNCHIAB: false);
		HLNEFGALGMK = new List<CELIGHEOLLK>();
		HLNEFGALGMK.Add(new CELIGHEOLLK
		{
			BJHIGAPDGBP = 0,
			MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH(102211).EIMFKKINHMG.EFBNCCHMFCE
		});
		long num = (long)LNPBPAGEKOL;
		if (num != 0L)
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.DDAKJBIHLMA.GetDataById(num).BJHIGAPDGBP;
			for (int i = 0; i < repeatedField.Length; i++)
			{
				uint num2 = repeatedField[i];
				CAAHGJBFEFC dataById = LKPKEOCIFAI.BDFGLDMDAMM.GetDataById(num2);
				HLNEFGALGMK.Add(new CELIGHEOLLK
				{
					BJHIGAPDGBP = (int)dataById.IHCHOJFOAAJ,
					MOLMKCBPIAH = dataById.MOLMKCBPIAH.EFBNCCHMFCE
				});
			}
			OBIBHNGNHKN();
			AKHPANHMLIF();
		}
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		List<uint> list = new List<uint>();
		if (SortId.Equals(0))
		{
			LFDJPJOKBMC = EOHAEHNFGAL;
			return;
		}
		foreach (uint item in EOHAEHNFGAL)
		{
			if (item == 0)
			{
				list.Add(0u);
				continue;
			}
			switch (LNPBPAGEKOL)
			{
			case MFJBHGKIIHO.Weapon:
			{
				MKMOGDHAEGO dataById2 = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(item);
				if (dataById2 != null && dataById2.OMOIMIHMAFF == SortId)
				{
					list.Add(item);
				}
				break;
			}
			case MFJBHGKIIHO.WeaponPart:
			{
				IPLKCKKPEBM dataById = LKPKEOCIFAI.CIIMGBJJPDD.GetDataById(item);
				if (dataById != null && dataById.OMOIMIHMAFF == SortId)
				{
					list.Add(item);
				}
				break;
			}
			default:
				throw new ArgumentOutOfRangeException();
			}
		}
		LFDJPJOKBMC = list;
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (CELIGHEOLLK item in HLNEFGALGMK)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(item.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == item.BJHIGAPDGBP);
		}
	}

	public ComScreenItemV2WeaponSkin()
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

	public void ALNCBDNJBAC()
	{
		GameSettingConfig.SetInt(MDNCIHNDIBO + MFJBHGKIIHO.Weapon, 0);
		GameSettingConfig.SetInt(MDNCIHNDIBO + MFJBHGKIIHO.WeaponPart, 0);
	}

	public override void OBIBHNGNHKN()
	{
		SortId = GameSettingConfig.GetInt(APPKJGCOPBM);
	}

	public override object FNOOFEDENDP()
	{
		return LFDJPJOKBMC;
	}

	public override void AKHPANHMLIF()
	{
		CELIGHEOLLK oIAPNLFMIFI = HLNEFGALGMK.get_Item(0);
		foreach (CELIGHEOLLK item in HLNEFGALGMK)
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
		if (JPFCMHEDDEJ != null)
		{
			base.ELJBEGGFCNM(JPFCMHEDDEJ);
			List<uint> source = (List<uint>)JPFCMHEDDEJ;
			EOHAEHNFGAL = source.ToList();
			OBIBHNGNHKN();
			LFDJPJOKBMC = EOHAEHNFGAL;
			LGCNDICBEGJ();
		}
	}
}
