using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EDGEMPHMCKG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint BBADBPKMNDA;

	private List<CNOENGIPCEI> NMADCNHILHG = new List<CNOENGIPCEI>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private Text KBOMLNAKKAE;

	private ScrollListChild FAALMOIFKAC;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		KBOMLNAKKAE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleText");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		Singleton<EFEPLNMFCBB>.Instance.GPAMHOCGJKH(BBADBPKMNDA);
	}

	[CompilerGenerated]
	private void HGIAEHNKAIA(GameObject BPHHALPPCME)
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (CNOENGIPCEI item in NMADCNHILHG)
		{
			item?.MHEEICBDOEE();
		}
		NMADCNHILHG.Clear();
	}

	public EDGEMPHMCKG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		BBADBPKMNDA = (uint)BLBAOLKJKLI.CEGOMBCLFEM;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EKIFFOHJCLB();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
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
		};
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = (GameObject BPHHALPPCME) =>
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
		};
	}

	[CompilerGenerated]
	private void CMJHBAFOFHF(GameObject BPHHALPPCME)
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

	private void EKIFFOHJCLB()
	{
		foreach (CNOENGIPCEI item in NMADCNHILHG)
		{
			item?.MHEEICBDOEE();
		}
		NMADCNHILHG.Clear();
		uint num = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA)?.BIHHIMKLKGC.KBPCOLMMOPB() ?? 0;
		CNPODNALAPB dataById = LKPKEOCIFAI.OICNMJGBONB.GetDataById(num);
		if (dataById == null)
		{
			return;
		}
		FHOHOJKMEFJ dataById2 = LKPKEOCIFAI.EPBCHONFIMG.GetDataById(dataById.GMBGEJMOFAI);
		if (dataById2 == null)
		{
			return;
		}
		int num2 = 0;
		foreach (uint item2 in dataById2.BJHIGAPDGBP)
		{
			HBNPBKKNGHC dataById3 = LKPKEOCIFAI.KOGFOBNODLE.GetDataById(item2);
			CNOENGIPCEI cNOENGIPCEI = new CNOENGIPCEI(FAALMOIFKAC.GHHMGPGKEBD());
			cNOENGIPCEI.PKBKGFGNFBL(dataById3.BJHIGAPDGBP, BBADBPKMNDA, num2);
			NMADCNHILHG.Add(cNOENGIPCEI);
			num2++;
		}
	}
}
