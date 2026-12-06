using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MCDCJFPOFPB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public struct DOEPMJFOPAK
	{
		public AFCKECHJEKA DOIHOGIHGIF;

		public bool HPACDJGFHPC;

		public Action LBMGENDDBAI;
	}

	private DOEPMJFOPAK AJPEPFHABLL;

	private AFCKECHJEKA JPCDKDEOKMG;

	private Action BBOLIGLOAOC;

	private uint EGKMDLLKGCE;

	private bool MHBNNHANCAM;

	private bool FLNEAFFHLJI;

	private int GFIKEPMPAGN;

	private string KNKGCLJOFCC;

	private string EHNKAKBHEGJ;

	private List<int> NBPEJOGJKNK = new List<int>();

	private float IHGFANCOMPK;

	private float DFENLGALDEA;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EIIPCGNMJCO;

	private Text ACHMCPDFFNM;

	private void CLCMAHKNKNC()
	{
		if (GFIKEPMPAGN < NBPEJOGJKNK.Count)
		{
			int num = NBPEJOGJKNK.get_Item(GFIKEPMPAGN);
			EIIPCGNMJCO.text = string.Format(EHNKAKBHEGJ, num, EGKMDLLKGCE);
			JMNKAHAFJKC(IHGFANCOMPK, (object BPHHALPPCME) =>
			{
				CLCMAHKNKNC();
			});
		}
		else
		{
			string text = string.Empty;
			if (FLNEAFFHLJI)
			{
				text = HOMJKCMHFCE.OEFJKLGKDEC(193006);
			}
			else if (!MHBNNHANCAM)
			{
				text = HOMJKCMHFCE.OEFJKLGKDEC(193007);
			}
			ACHMCPDFFNM.text = text;
			JMNKAHAFJKC(DFENLGALDEA, (object BPHHALPPCME) =>
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			});
		}
		GFIKEPMPAGN++;
	}

	[CompilerGenerated]
	private void NFLGONHFOBM(object BPHHALPPCME)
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EIIPCGNMJCO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TipText");
		ACHMCPDFFNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tittle");
	}

	[CompilerGenerated]
	private void OPOCCCGDNBE(object BPHHALPPCME)
	{
		CLCMAHKNKNC();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JPCDKDEOKMG = AJPEPFHABLL.DOIHOGIHGIF;
		BBOLIGLOAOC = AJPEPFHABLL.LBMGENDDBAI;
		EGKMDLLKGCE = AJPEPFHABLL.DOIHOGIHGIF.KDJGOMNJJDG;
		MHBNNHANCAM = false;
		FLNEAFFHLJI = AJPEPFHABLL.HPACDJGFHPC;
		GFIKEPMPAGN = 0;
		KNKGCLJOFCC = HOMJKCMHFCE.OEFJKLGKDEC(193004);
		EHNKAKBHEGJ = HOMJKCMHFCE.OEFJKLGKDEC(193005);
		PDBFLEFBGII();
	}

	private void PDBFLEFBGII()
	{
		for (int i = 0; i < JPCDKDEOKMG.KDJGOMNJJDG; i++)
		{
			NBPEJOGJKNK.Add(i + 1);
		}
		IHGFANCOMPK = 2.03f / (float)NBPEJOGJKNK.Count;
		DFENLGALDEA = 0.8700001f;
		ACHMCPDFFNM.text = KNKGCLJOFCC;
		CLCMAHKNKNC();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		BBOLIGLOAOC?.Invoke();
		GFIKEPMPAGN = -1;
		NBPEJOGJKNK.Clear();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public MCDCJFPOFPB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			AJPEPFHABLL = (DOEPMJFOPAK)BLBAOLKJKLI.CEGOMBCLFEM;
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
