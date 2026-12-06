using System.Collections.Generic;
using CommonFrameWork;
using GF2.Data;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KGNIPMCBBIC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class IAJOLKOMDFK
	{
		public uint GNFELHAIHMF;

		public EOICOPLMKAL HFFBNOLPGEK;

		public IAJOLKOMDFK(uint EMEDJKCGGGN, EOICOPLMKAL BHADJBBLBDL)
		{
			GNFELHAIHMF = EMEDJKCGGGN;
			HFFBNOLPGEK = BHADJBBLBDL;
		}
	}

	private uint EMEDJKCGGGN;

	private EOICOPLMKAL BHADJBBLBDL;

	private List<LIJLMHOGFHM> JAMEGOCBGJB = new List<LIJLMHOGFHM>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform OBOEPKHJEBJ;

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		OBOEPKHJEBJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		INDJIGPILHB.KJKHOEOBEPE(JLDANEKNAAH: true);
		MGCKLLOALCM();
	}

	private void PMFPKGHKKNI(GameObject BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FALCDMCOLAO()
	{
		foreach (LIJLMHOGFHM item in JAMEGOCBGJB)
		{
			item.MHEEICBDOEE();
		}
		JAMEGOCBGJB.Clear();
		base.FALCDMCOLAO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public KGNIPMCBBIC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		IAJOLKOMDFK iAJOLKOMDFK = MMCIMBBDCPD.CEGOMBCLFEM as IAJOLKOMDFK;
		EMEDJKCGGGN = iAJOLKOMDFK.GNFELHAIHMF;
		BHADJBBLBDL = iAJOLKOMDFK.HFFBNOLPGEK;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void MGCKLLOALCM()
	{
		Dictionary<DevelopProperty, int> dictionary = new Dictionary<DevelopProperty, int>();
		foreach (DOJMNCEFIOO item in HOMJKCMHFCE.PJINIDGHPHA())
		{
			DevelopProperty developProperty = item.MGAHHAMNLIM.FGGNFGFHFCG();
			int num = DHCBOKOAOOE.DBCGCFFKLEO(EMEDJKCGGGN, developProperty);
			if (num > 0)
			{
				dictionary.Add(developProperty, num);
			}
		}
		Transform transform = FAALMOIFKAC.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		int num2 = 0;
		foreach (KeyValuePair<DevelopProperty, int> item2 in dictionary)
		{
			Transform transform2 = null;
			transform2 = ((transform.childCount <= num2 + 1) ? FAALMOIFKAC.GHHMGPGKEBD() : transform.GetChild(num2 + 1));
			if (num2 >= JAMEGOCBGJB.Count)
			{
				LIJLMHOGFHM lIJLMHOGFHM = new LIJLMHOGFHM(transform2);
				lIJLMHOGFHM.PKBKGFGNFBL(item2.Key, item2.Value);
				transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
				JAMEGOCBGJB.Add(lIJLMHOGFHM);
			}
			num2++;
		}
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
}
