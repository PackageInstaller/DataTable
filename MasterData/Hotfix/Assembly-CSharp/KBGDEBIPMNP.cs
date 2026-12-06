using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KBGDEBIPMNP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<(string, string)> MLECIJOHJNM = new List<(string, string)>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private SuperGridScrollerController MNHHGACDANL;

	private void KFPHNKPNIPP(LoopGridViewItem HPPBJHDCLJE)
	{
		GKPDDCEOCDJ iMBDBDFDNLH = new GKPDDCEOCDJ(HPPBJHDCLJE.transform);
		HPPBJHDCLJE.DMLAAAJAFLL = iMBDBDFDNLH;
	}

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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MLECIJOHJNM.Clear();
		RepeatedField<uint> repeatedField = (MMCIMBBDCPD.CEGOMBCLFEM as FHBBKBEFOKC).CFPDINLKEEA;
		if (repeatedField == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("数据不对，没有分数档");
		}
		for (int i = 0; i <= repeatedField.Count; i++)
		{
			int num = i;
			string item = PFJFKJLKEDP.DCCOILAANKO(num);
			if (num == 0)
			{
				MLECIJOHJNM.Add((item, "-"));
				continue;
			}
			uint num2 = repeatedField[num - 1];
			MLECIJOHJNM.Add((item, num2.ToString()));
		}
		AGAKLCLLJEN.IBMAIAPBOFM(GDAFPBPJKPG, LGAPNPIOIEO);
		AGAKLCLLJEN.IBMAIAPBOFM(MDOKDHOMPNJ, LGAPNPIOIEO);
		MNHHGACDANL.PLPAJEHLGFB = IBKHNIKNMJB;
		MNHHGACDANL.FNDPOPNPFMI = KFPHNKPNIPP;
		MNHHGACDANL.NDHGHLJMJKB = MLECIJOHJNM.Count;
	}

	private void LGAPNPIOIEO()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		AGAKLCLLJEN.IHDPIKDLLLP(GDAFPBPJKPG, LGAPNPIOIEO);
		AGAKLCLLJEN.IHDPIKDLLLP(MDOKDHOMPNJ, LGAPNPIOIEO);
		MNHHGACDANL.NBMOCKPCHGI();
		MNHHGACDANL.FNDPOPNPFMI = null;
		MNHHGACDANL.PLPAJEHLGFB = null;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public KBGDEBIPMNP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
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

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem HPPBJHDCLJE)
	{
		GKPDDCEOCDJ gKPDDCEOCDJ = (GKPDDCEOCDJ)HPPBJHDCLJE.DMLAAAJAFLL;
		(string, string) tuple = MLECIJOHJNM.get_Item(JFDBEBMJNEE);
		gKPDDCEOCDJ.EHHDIGMOFAA(tuple.Item1, tuple.Item2);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		MNHHGACDANL = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mvirtualList_Score");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
