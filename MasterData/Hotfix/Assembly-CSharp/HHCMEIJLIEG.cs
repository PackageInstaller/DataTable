using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HHCMEIJLIEG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class JGBLACDHCJO
	{
		public MapField<uint, uint> DDBNIJFIBOH;

		public bool PBDFCOCOCCD;

		public JGBLACDHCJO(MapField<uint, uint> PCJOKLNADFN, bool OPMPBOJOIKJ)
		{
			DDBNIJFIBOH = PCJOKLNADFN;
			PBDFCOCOCCD = OPMPBOJOIKJ;
		}
	}

	private MapField<uint, uint> DDBNIJFIBOH;

	private bool PBDFCOCOCCD;

	private List<FPILAIDLOBI> GFCPHBDFNPO = new List<FPILAIDLOBI>();

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FAALMOIFKAC;

	private Button GDAFPBPJKPG;

	private RectTransform ANDDOHNNLIN;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.LAHMENLJLNI(ANDDOHNNLIN).onClick.RemoveAllListeners();
		foreach (FPILAIDLOBI item in GFCPHBDFNPO)
		{
			item.MHEEICBDOEE();
		}
		GFCPHBDFNPO.Clear();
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		ANDDOHNNLIN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrp_Close");
	}

	private void NODMPBIEKNK(GameObject BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	public HHCMEIJLIEG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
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

	[CompilerGenerated]
	private void FCHHKKICFOG()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JGBLACDHCJO jGBLACDHCJO = MMCIMBBDCPD.CEGOMBCLFEM as JGBLACDHCJO;
		DDBNIJFIBOH = jGBLACDHCJO.DDBNIJFIBOH;
		PBDFCOCOCCD = jGBLACDHCJO.PBDFCOCOCCD;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = NODMPBIEKNK;
		GIKMGENJLDA();
		Button button = MHCKECCEIAH.LAHMENLJLNI(ANDDOHNNLIN);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(() =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		});
	}

	private void GIKMGENJLDA()
	{
		if (DDBNIJFIBOH == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, uint> item in DDBNIJFIBOH)
		{
			FPILAIDLOBI fPILAIDLOBI = new FPILAIDLOBI(FAALMOIFKAC.GHHMGPGKEBD());
			fPILAIDLOBI.PKBKGFGNFBL(item, PBDFCOCOCCD);
			GFCPHBDFNPO.Add(fPILAIDLOBI);
		}
	}
}
