using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EECEJMMPAKP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private CLHFHGJABNF KHPNDKKKENF;

	private string[] LHNFBCBJGGG = new string[3]
	{
		HOMJKCMHFCE.OEFJKLGKDEC(110056),
		HOMJKCMHFCE.OEFJKLGKDEC(110057),
		HOMJKCMHFCE.OEFJKLGKDEC(110058)
	};

	private string[] OJBIFONFEKH = new string[2]
	{
		HOMJKCMHFCE.OEFJKLGKDEC(110057),
		HOMJKCMHFCE.OEFJKLGKDEC(110058)
	};

	private List<PAOMMPMAIHA> BLFNBAJJJOG = new List<PAOMMPMAIHA>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private ScrollListChild FAALMOIFKAC;

	private Button GABEIPKJALG;

	public EECEJMMPAKP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			KHPNDKKKENF = BLBAOLKJKLI.CEGOMBCLFEM as CLHFHGJABNF;
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		GABEIPKJALG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close2");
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		CPEDBGDJBEP();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG.gameObject).onClick = (GameObject x) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(GABEIPKJALG.gameObject).onClick = (GameObject x) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < BLFNBAJJJOG.Count; i++)
		{
			BLFNBAJJJOG.get_Item(i).MHEEICBDOEE();
		}
		BLFNBAJJJOG.Clear();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		for (int i = 0; i < BLFNBAJJJOG.Count; i++)
		{
			BLFNBAJJJOG.get_Item(i).NOLOHKKKDAO();
		}
	}

	private void CPEDBGDJBEP()
	{
		string[] array = LHNFBCBJGGG;
		if (Singleton<JPNCPBHPNLA>.Instance.LDMMHBGKLHF(KHPNDKKKENF.NMELFILMEOH[0]))
		{
			array = OJBIFONFEKH;
		}
		for (int i = 0; i < array.Length; i++)
		{
			PAOMMPMAIHA pAOMMPMAIHA;
			if (BLFNBAJJJOG.Count > i)
			{
				pAOMMPMAIHA = BLFNBAJJJOG.get_Item(i);
			}
			else
			{
				pAOMMPMAIHA = new PAOMMPMAIHA(FAALMOIFKAC.GHHMGPGKEBD());
				BLFNBAJJJOG.Add(pAOMMPMAIHA);
			}
			pAOMMPMAIHA.PKBKGFGNFBL(KHPNDKKKENF, array[i], i);
		}
	}
}
