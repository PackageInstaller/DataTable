using System.Collections.Generic;
using CommonFrameWork;

public class ComScreenItemV2Scheme : ComScreenItemV2
{
	private List<CELIGHEOLLK> AEAKOLBFNNP;

	public override string APPKJGCOPBM => "LobbySchemeSortType";

	protected override object EJJBANCKJDH => AEAKOLBFNNP;

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		base.AMKMDIKFMGE(LCHDHKPOFMB);
		AEAKOLBFNNP = (List<CELIGHEOLLK>)LCHDHKPOFMB;
		int index = (int)(Singleton<ELCLECKEIGP>.Instance.BMPJJPBOEPD() - 1);
		SortId = AEAKOLBFNNP.get_Item(index).BJHIGAPDGBP;
		AKHPANHMLIF();
	}

	public ComScreenItemV2Scheme()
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
		if (AEAKOLBFNNP.Count > 0)
		{
			int index = (int)(Singleton<ELCLECKEIGP>.Instance.BMPJJPBOEPD() - 1);
			SortId = AEAKOLBFNNP.get_Item(index).BJHIGAPDGBP;
			OIBPFMIJDFM(AEAKOLBFNNP.get_Item(index));
		}
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (CELIGHEOLLK item in AEAKOLBFNNP)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(item.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == item.BJHIGAPDGBP);
		}
	}

	public override void MPCNKJNKGOL()
	{
		mBtn_TypeScreen.gameObject.SetActive(value: false);
		OCILDFPDHKJ.gameObject.SetActive(value: false);
		AEAKOLBFNNP = new List<CELIGHEOLLK>();
		for (int i = 0; i < LKPKEOCIFAI.IHMIGPPBMCB.GLFKNOHFIJN; i++)
		{
			AEAKOLBFNNP.Add(new CELIGHEOLLK
			{
				BJHIGAPDGBP = i + 1,
				MOLMKCBPIAH = Singleton<ELCLECKEIGP>.Instance.DLGGKDPMJHB(i + 1)
			});
		}
		OBIBHNGNHKN();
	}

	public override void OBIBHNGNHKN()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/- /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xBB*/;
	}

	public void BONBDAADFOB()
	{
		foreach (CELIGHEOLLK item in AEAKOLBFNNP)
		{
			item.MOLMKCBPIAH = Singleton<ELCLECKEIGP>.Instance.DLGGKDPMJHB(item.BJHIGAPDGBP);
		}
		AKHPANHMLIF();
	}
}
