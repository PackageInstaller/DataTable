using CommonFrameWork;
using LogEngine;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NPNMCGAIJAM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint KOKKEMABOMA;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Text DCLHIBHKHKB;

	private TextMeshProUGUI HKBFFCPCLEB;

	private RectTransform HFGHFMJGDEH;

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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HFGHFMJGDEH.anchoredPosition = Vector2.zero;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject o) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UISouvenirAmo3DItemDetailDialog);
		};
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		if (dataById == null || dataById.PAPJDGEPNMB != 134 || dataById.FJOHFBDLKDH.Count < 2)
		{
			LoggerHelper.Error($"itemid {KOKKEMABOMA} invalid!");
			return;
		}
		DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(dataById.FJOHFBDLKDH[0]);
		HKBFFCPCLEB.text = HOMJKCMHFCE.OEFJKLGKDEC(dataById.FJOHFBDLKDH[1]);
		CPABNECANMF(KeyCode.Escape, GDAFPBPJKPG);
	}

	public NPNMCGAIJAM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		if (BLBAOLKJKLI.CEGOMBCLFEM is PHAMHDABOHH pHAMHDABOHH)
		{
			KOKKEMABOMA = pHAMHDABOHH.KOKKEMABOMA;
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HKBFFCPCLEB = EBPOFLJGDIC.GMBACJEEACH<TextMeshProUGUI>("mText_Detail");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		HBOFFMCBFLO(KeyCode.Escape);
	}
}
