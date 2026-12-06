using System;
using Google.Protobuf.Collections;

public class ComScreenItemV2TpsShoot_CasterSkillModel : ComScreenItemV2
{
	private RepeatedField<CELIGHEOLLK> AEHOBKJIEPP;

	public unsafe void OIBPFMIJDFM(int GHODHJDJGFC)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF6*/;
	}

	public override void AKHPANHMLIF()
	{
		if (AEHOBKJIEPP.Count <= 0)
		{
			return;
		}
		foreach (CELIGHEOLLK item in AEHOBKJIEPP)
		{
			if (item.BJHIGAPDGBP == SortId)
			{
				OIBPFMIJDFM(item);
				break;
			}
		}
		base.AKHPANHMLIF();
	}

	public ComScreenItemV2TpsShoot_CasterSkillModel()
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

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (CELIGHEOLLK item in AEHOBKJIEPP)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(item.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == item.BJHIGAPDGBP);
		}
	}

	public override object FNOOFEDENDP()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF5*/;
	}

	public override void MPCNKJNKGOL()
	{
		mBtn_TypeScreen.gameObject.SetActive(value: false);
		OCILDFPDHKJ.gameObject.SetActive(value: false);
		AEHOBKJIEPP = new RepeatedField<CELIGHEOLLK>();
		AEHOBKJIEPP.Add(new CELIGHEOLLK
		{
			BJHIGAPDGBP = 0,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(420012)
		});
		AEHOBKJIEPP.Add(new CELIGHEOLLK
		{
			BJHIGAPDGBP = 1,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(420013)
		});
		SortId = 0;
	}
}
