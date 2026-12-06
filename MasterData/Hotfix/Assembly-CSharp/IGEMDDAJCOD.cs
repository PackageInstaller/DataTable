using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IGEMDDAJCOD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private MapField<uint, uint> DDBNIJFIBOH;

	private bool PBDFCOCOCCD;

	private List<IDJKLLEKOEO> GFCPHBDFNPO = new List<IDJKLLEKOEO>();

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FAALMOIFKAC;

	private Button GDAFPBPJKPG;

	private RectTransform ANDDOHNNLIN;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		ANDDOHNNLIN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrp_Close");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.LAHMENLJLNI(ANDDOHNNLIN).onClick.RemoveAllListeners();
		foreach (IDJKLLEKOEO item in GFCPHBDFNPO)
		{
			item.MHEEICBDOEE();
		}
		GFCPHBDFNPO.Clear();
	}

	private void NODMPBIEKNK(GameObject BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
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
		JPAOCPEFLMB jPAOCPEFLMB = MMCIMBBDCPD.CEGOMBCLFEM as JPAOCPEFLMB;
		DDBNIJFIBOH = jPAOCPEFLMB.DDBNIJFIBOH;
		PBDFCOCOCCD = jPAOCPEFLMB.PBDFCOCOCCD;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = NODMPBIEKNK;
		GIKMGENJLDA();
		Button button = MHCKECCEIAH.LAHMENLJLNI(ANDDOHNNLIN);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(() =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		});
	}

	public IGEMDDAJCOD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void GIKMGENJLDA()
	{
		if (DDBNIJFIBOH == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, uint> item in DDBNIJFIBOH)
		{
			IDJKLLEKOEO iDJKLLEKOEO = new IDJKLLEKOEO(FAALMOIFKAC.GHHMGPGKEBD());
			iDJKLLEKOEO.PKBKGFGNFBL(item, PBDFCOCOCCD);
			GFCPHBDFNPO.Add(iDJKLLEKOEO);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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

	[CompilerGenerated]
	private void NKDNKJPEONN()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}
}
