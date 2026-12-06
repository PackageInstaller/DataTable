using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ABMPGJFFEIL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private GIMEHLNLOIK JPCDKDEOKMG;

	private Action EKNGGLBKLLF;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Text DCLHIBHKHKB;

	private TextMeshProUGUI HKBFFCPCLEB;

	private RectTransform HFGHFMJGDEH;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GEODFLMPBKA();
		FAPICEEJJGF();
		CPABNECANMF(KeyCode.Escape, GDAFPBPJKPG);
	}

	public void FAPICEEJJGF()
	{
		GDAFPBPJKPG.onClick.AddListener(() =>
		{
			PMFPKGHKKNI();
		});
	}

	[CompilerGenerated]
	private void AADIFIEDADD()
	{
		PMFPKGHKKNI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HKBFFCPCLEB = EBPOFLJGDIC.GMBACJEEACH<TextMeshProUGUI>("mText_Detail");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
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

	public void PMFPKGHKKNI()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIArchivesCenterRecordElectronDialog);
		if (Singleton<DMDCDBLCFBL>.Instance.HHGOBCPMACN())
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			Singleton<DMDCDBLCFBL>.Instance.ELAJCEMPLHE(IDJOLHPECMD: false);
		}
		HBOFFMCBFLO(KeyCode.Escape);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public void GEODFLMPBKA()
	{
		HFGHFMJGDEH.anchoredPosition = Vector2.zero;
		DCLHIBHKHKB.text = JPCDKDEOKMG.FGEANDDHBBM.EFBNCCHMFCE;
		HKBFFCPCLEB.text = JPCDKDEOKMG.JHIGOKHAKBG();
		if (EKNGGLBKLLF != null)
		{
			EKNGGLBKLLF();
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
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

	public ABMPGJFFEIL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			object[] array = BLBAOLKJKLI.CEGOMBCLFEM as object[];
			if (array.Length != 0)
			{
				JPCDKDEOKMG = array[0] as GIMEHLNLOIK;
			}
			if (array.Length > 1)
			{
				EKNGGLBKLLF = array[1] as Action;
			}
		}
	}
}
