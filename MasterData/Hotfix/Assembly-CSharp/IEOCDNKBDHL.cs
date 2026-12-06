using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DarKov.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IEOCDNKBDHL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class OIKFMGLKPCC
	{
		public List<uint> FGGEHLFEKKP;

		public uint OLOPNPOJAIP;

		public uint PHDINBJJNIN;

		public string GKHHODFMCJL;

		public Action CECOKIIMFNH;

		public OIKFMGLKPCC()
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

	private OIKFMGLKPCC AJPEPFHABLL;

	private Text ODPNIBIIEKI;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private RectTransform JEEEKEMGOOE;

	private UIInputKeyRow_PC AHCECPPLDPB;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		AJPEPFHABLL = MMCIMBBDCPD.CEGOMBCLFEM as OIKFMGLKPCC;
		if (JEEEKEMGOOE != null)
		{
			ODPNIBIIEKI = JEEEKEMGOOE.GetComponentInChildren<Text>(includeInactive: true);
		}
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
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
		MHCKECCEIAH.DCCGIKDBLPO(EFNGIBDCLCK).onClick = (GameObject PJIBLJBPEAO) =>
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
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = DHKANLEIBBF;
		IPPHGLHMOEI();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void OEOILPCELMA(GameObject PJIBLJBPEAO)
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

	public IEOCDNKBDHL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		JEEEKEMGOOE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Des");
		AHCECPPLDPB = EBPOFLJGDIC.GMBACJEEACH<UIInputKeyRow_PC>("mUIInputKeyRow_PC_KeyPreview");
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		if (AJPEPFHABLL == null)
		{
			OBBAHOMKLNP();
			return;
		}
		Singleton<MHJIIPMGNOD>.Instance.BNFAMALJOFN(AJPEPFHABLL.OLOPNPOJAIP, AJPEPFHABLL.FGGEHLFEKKP);
		uint num = Singleton<MHJIIPMGNOD>.Instance.BOAALBAAGOJ(AJPEPFHABLL.PHDINBJJNIN);
		if (num != 0)
		{
			Singleton<MHJIIPMGNOD>.Instance.BNFAMALJOFN(num, new List<uint>());
		}
		Singleton<MHJIIPMGNOD>.Instance.GIIMOGIEEOA(AJPEPFHABLL.OLOPNPOJAIP);
		AJPEPFHABLL.CECOKIIMFNH?.Invoke();
		OBBAHOMKLNP();
	}

	[CompilerGenerated]
	private void NKDNKJPEONN(GameObject PJIBLJBPEAO)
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void IPPHGLHMOEI()
	{
		if (AJPEPFHABLL != null)
		{
			if (ODPNIBIIEKI != null)
			{
				ODPNIBIIEKI.text = HOMJKCMHFCE.OEFJKLGKDEC(2022015, AJPEPFHABLL.GKHHODFMCJL ?? string.Empty);
			}
			if (AHCECPPLDPB != null)
			{
				AHCECPPLDPB.LOBOGPEJPIN(MPNALBLJOCC.PPAKHDABCIA(AJPEPFHABLL.FGGEHLFEKKP));
			}
		}
	}
}
