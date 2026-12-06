using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HLOPMCBJHGI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<APMCKIFEEMM.GIJNEECDFKB> CJBBINCAKED = new List<APMCKIFEEMM.GIJNEECDFKB>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button MDOKDHOMPNJ;

	private Button GDAFPBPJKPG;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform EPMPLPGCNAN;

	[CompilerGenerated]
	private void ODJHODKGOCG(GameObject BPHHALPPCME)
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

	public void EDCDDBDGCMD()
	{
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public HLOPMCBJHGI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is List<APMCKIFEEMM.GIJNEECDFKB> cJBBINCAKED)
		{
			CJBBINCAKED = cJBBINCAKED;
		}
	}

	public void ELJBEGGFCNM()
	{
		foreach (Transform item in FAALMOIFKAC.transform)
		{
			Object.Destroy(item.gameObject);
		}
		if (CJBBINCAKED == null || CJBBINCAKED.Count == 0)
		{
			EPMPLPGCNAN.KJKHOEOBEPE(JLDANEKNAAH: true);
			return;
		}
		EPMPLPGCNAN.KJKHOEOBEPE(JLDANEKNAAH: false);
		LKPKEOCIFAI.KBEKDFCICLP.ForcePreLoadAll();
		foreach (GOHMINAOAOF item2 in LKPKEOCIFAI.KBEKDFCICLP.GetList())
		{
			List<APMCKIFEEMM.GIJNEECDFKB> list = LECIENHLHJE(item2);
			if (list.Count != 0)
			{
				new PINLNDLIEOE(FAALMOIFKAC.GHHMGPGKEBD()).PKBKGFGNFBL(item2, list, ELJBEGGFCNM);
			}
		}
	}

	private List<APMCKIFEEMM.GIJNEECDFKB> LECIENHLHJE(GOHMINAOAOF BMDNJIBFPHD)
	{
		List<APMCKIFEEMM.GIJNEECDFKB> list = new List<APMCKIFEEMM.GIJNEECDFKB>();
		for (int i = 0; i < CJBBINCAKED.Count; i++)
		{
			APMCKIFEEMM.GIJNEECDFKB gIJNEECDFKB = CJBBINCAKED.get_Item(i);
			if (POAMCLOKGFM(gIJNEECDFKB))
			{
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(gIJNEECDFKB.LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA);
				if (dataById != null && BMDNJIBFPHD.GAIODEHAMFI.Contains((uint)dataById.NLCEOGLCJCH))
				{
					list.Add(gIJNEECDFKB);
				}
			}
		}
		return list;
	}

	private static bool POAMCLOKGFM(APMCKIFEEMM.GIJNEECDFKB CBJNHMPKKCN)
	{
		if (CBJNHMPKKCN.LIIAEDJDEMG.LIIAEDJDEMG != null && CBJNHMPKKCN.LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN != null)
		{
			return CBJNHMPKKCN.LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA != 0;
		}
		return false;
	}

	[CompilerGenerated]
	private void AHMFNFMOPGF(GameObject BPHHALPPCME)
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EPMPLPGCNAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNone");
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EDCDDBDGCMD();
		ELJBEGGFCNM();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}
}
