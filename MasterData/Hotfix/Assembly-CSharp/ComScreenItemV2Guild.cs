using Google.Protobuf.Collections;

public class ComScreenItemV2Guild : ComScreenItemV2
{
	private RepeatedField<KFJFAMENJJK> POEIHOLMKEK;

	public ComScreenItemV2Guild()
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

	public override void AKHPANHMLIF()
	{
		if (POEIHOLMKEK.Count <= 0)
		{
			return;
		}
		foreach (KFJFAMENJJK item in POEIHOLMKEK)
		{
			if (item.BJHIGAPDGBP == SortId)
			{
				OIBPFMIJDFM(item);
				break;
			}
		}
		base.AKHPANHMLIF();
	}

	public override void MPCNKJNKGOL()
	{
		mBtn_TypeScreen.gameObject.SetActive(value: false);
		OCILDFPDHKJ.gameObject.SetActive(value: false);
		POEIHOLMKEK = new RepeatedField<KFJFAMENJJK>();
		POEIHOLMKEK.Add(new KFJFAMENJJK
		{
			BJHIGAPDGBP = 0,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(390029)
		});
		POEIHOLMKEK.Add(new KFJFAMENJJK
		{
			BJHIGAPDGBP = 1,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(390030)
		});
		SortId = 0;
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (KFJFAMENJJK item in POEIHOLMKEK)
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
}
