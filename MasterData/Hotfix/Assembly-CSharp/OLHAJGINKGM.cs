using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OLHAJGINKGM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class CPIIIGMNIJM
	{
		public List<uint> LODKKHBKNBE;

		public CPIIIGMNIJM()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private List<LAPCDCNCKNP> LMONCBPPNJA = new List<LAPCDCNCKNP>();

	private float KMFNIOKKHED;

	private float HJLCLNHPJOI = 1f;

	private int GBFDGLCHEBG;

	private List<uint> KGIPKHPBPLL = new List<uint>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MKKIEBOAPAL;

	private ScrollListChild FAALMOIFKAC;

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void BLBEOKAFLGD()
	{
		for (int i = 0; i < LMONCBPPNJA.Count; i++)
		{
			LMONCBPPNJA.get_Item(i).LHHNLIMKJJO();
		}
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		KMFNIOKKHED += Time.deltaTime;
		if (KMFNIOKKHED >= HJLCLNHPJOI)
		{
			KMFNIOKKHED = 0f;
			BLBEOKAFLGD();
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MKKIEBOAPAL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close1");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JLJCALAECFH();
		NBBMBFJJNDH();
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void NBBMBFJJNDH()
	{
		if (KGIPKHPBPLL.Count > 0)
		{
			for (int i = 0; i < KGIPKHPBPLL.Count; i++)
			{
				if (i >= LMONCBPPNJA.Count)
				{
					LMONCBPPNJA.Add(new LAPCDCNCKNP(FAALMOIFKAC.GHHMGPGKEBD()));
				}
				LMONCBPPNJA.get_Item(i).PANICCKNBJH(KGIPKHPBPLL.get_Item(i));
			}
			return;
		}
		RepeatedField<INFKLANCKHF> bJAMLOIFLBD = Singleton<DJPFBGFCPHG>.Instance.BJAMLOIFLBD;
		for (int j = 0; j < bJAMLOIFLBD.Count; j++)
		{
			if (LMONCBPPNJA.Count <= j)
			{
				LAPCDCNCKNP item = new LAPCDCNCKNP(FAALMOIFKAC.GHHMGPGKEBD());
				LMONCBPPNJA.Add(item);
			}
			LMONCBPPNJA.get_Item(j).PKBKGFGNFBL(bJAMLOIFLBD[j]);
		}
	}

	public OLHAJGINKGM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is CPIIIGMNIJM cPIIIGMNIJM)
		{
			KGIPKHPBPLL = cPIIIGMNIJM.LODKKHBKNBE;
		}
	}

	private void JLJCALAECFH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(MKKIEBOAPAL).onClick = ELNDJNFKFON;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}
}
