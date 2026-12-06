using System.Runtime.CompilerServices;
using CommonFrameWork;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LGLIIBOJFKO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private BGHLHDGGANB JGODCNIIGGJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Text DCLHIBHKHKB;

	private TextMeshProUGUI HKBFFCPCLEB;

	private RectTransform HFGHFMJGDEH;

	private Text ALECGJNLLNK;

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public void FAPICEEJJGF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			PMFPKGHKKNI();
		};
	}

	protected override float JOAAKFCOFED()
	{
		return 0.01f;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	public void PMFPKGHKKNI()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIArchivesCenterDiaryRecordDialog);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HKBFFCPCLEB = EBPOFLJGDIC.GMBACJEEACH<TextMeshProUGUI>("mText_Detail");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		FAPICEEJJGF();
		GEODFLMPBKA();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		HFGHFMJGDEH.anchoredPosition = Vector2.zero;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override float GOHGCLHMAKJ()
	{
		return 0.01f;
	}

	public void GEODFLMPBKA()
	{
		if (JGODCNIIGGJ != null)
		{
			DCLHIBHKHKB.text = JGODCNIIGGJ.FGEANDDHBBM.EFBNCCHMFCE;
			HKBFFCPCLEB.text = JGODCNIIGGJ.EFAOABPGIJN.EFBNCCHMFCE;
			ALECGJNLLNK.text = $"{JGODCNIIGGJ.HDLBLNMJEIF:00}";
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public LGLIIBOJFKO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is BGHLHDGGANB)
		{
			JGODCNIIGGJ = BLBAOLKJKLI.CEGOMBCLFEM as BGHLHDGGANB;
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

	[CompilerGenerated]
	private void HPIINDMJOLB(GameObject MDLJCPCEJCM)
	{
		PMFPKGHKKNI();
	}
}
