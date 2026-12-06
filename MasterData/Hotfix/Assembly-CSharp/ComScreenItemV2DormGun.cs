using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;

public class ComScreenItemV2DormGun : ComScreenItemV2
{
	private List<EOICOPLMKAL> HPGJEDJCMNM;

	private List<EOICOPLMKAL> JMLFCJGOOJN;

	protected List<ELMAMKDFIDF> DDBAJHNHHDC;

	private Dictionary<KJNLMGGEAHG, int> AEBBLLHMKKP = new Dictionary<KJNLMGGEAHG, int>();

	public override string APPKJGCOPBM => "_DormGunSortType";

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		HPGJEDJCMNM = (List<EOICOPLMKAL>)JPFCMHEDDEJ;
		JMLFCJGOOJN = HPGJEDJCMNM;
		mBtn_TypeScreen.KJKHOEOBEPE(JLDANEKNAAH: false);
		LGCNDICBEGJ();
	}

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		AEBBLLHMKKP.Clear();
		AEBBLLHMKKP.Add(KJNLMGGEAHG.LoveLevel, 300003);
		AEBBLLHMKKP.Add(KJNLMGGEAHG.Rank, 101002);
		DDBAJHNHHDC = new List<ELMAMKDFIDF>();
		foreach (KJNLMGGEAHG value in Enum.GetValues(typeof(KJNLMGGEAHG)))
		{
			DDBAJHNHHDC.Add(new ELMAMKDFIDF
			{
				KJNLMGGEAHG = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH(AEBBLLHMKKP.get_Item(value)).EIMFKKINHMG.EFBNCCHMFCE
			});
		}
		OBIBHNGNHKN();
	}

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		base.AMKMDIKFMGE(LCHDHKPOFMB);
		MPCNKJNKGOL();
	}

	public override void CJEKKEPDMHJ()
	{
		SortId = 1;
		ELMAMKDFIDF oIAPNLFMIFI = DDBAJHNHHDC.get_Item(DDBAJHNHHDC.Count - 1);
		OIBPFMIJDFM(oIAPNLFMIFI);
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
		BFODLAFCLJK();
		foreach (ELMAMKDFIDF item in DDBAJHNHHDC)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.KJNLMGGEAHG);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.KJNLMGGEAHG);
		}
	}

	public override void AKHPANHMLIF()
	{
		ELMAMKDFIDF oIAPNLFMIFI = DDBAJHNHHDC.get_Item(0);
		foreach (ELMAMKDFIDF item in DDBAJHNHHDC)
		{
			if (item.BJHIGAPDGBP == SortId)
			{
				oIAPNLFMIFI = item;
				break;
			}
		}
		OIBPFMIJDFM(oIAPNLFMIFI);
		if (HPGJEDJCMNM != null)
		{
			LGCNDICBEGJ();
		}
		base.AKHPANHMLIF();
	}

	public override object FNOOFEDENDP()
	{
		return JMLFCJGOOJN;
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

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		if (SortId != 0)
		{
			switch ((KJNLMGGEAHG)SortId)
			{
			case KJNLMGGEAHG.LoveLevel:
				JMLFCJGOOJN = Singleton<JPNCPBHPNLA>.Instance.PADHDMDKMLN(JMLFCJGOOJN);
				break;
			case KJNLMGGEAHG.Rank:
				JMLFCJGOOJN = Singleton<JPNCPBHPNLA>.Instance.PHLAOGCJFFL(JMLFCJGOOJN);
				break;
			}
		}
		if (!IsReverse)
		{
			return;
		}
		JMLFCJGOOJN.Reverse();
		JMLFCJGOOJN = ((IEnumerable<EOICOPLMKAL>)JMLFCJGOOJN).OrderByDescending((Func<EOICOPLMKAL, bool>)((EOICOPLMKAL d) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF6*/;
		})).ToList();
	}
}
