using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NHMMPKJIAGE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private string EAGOGBEOOMO;

	private AJKNCHEJGEA IAMPFANFDIA;

	private const float LHBFLDABCCC = 2f;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Text PDBODOOLDOD;

	private Text JDHONFBEKIM;

	private Text NPEENFJECHK;

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		PDBODOOLDOD.text = HOMJKCMHFCE.OEFJKLGKDEC(3300121);
		NPEENFJECHK.text = HOMJKCMHFCE.OEFJKLGKDEC(3300122);
		JDHONFBEKIM.text = HOMJKCMHFCE.OEFJKLGKDEC(3300123, EAGOGBEOOMO);
	}

	private void ACMGMJDGJHH()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private void NJACKGPODCI(object BPHHALPPCME)
	{
		ACMGMJDGJHH();
	}

	public NHMMPKJIAGE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		PDBODOOLDOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextName");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		NPEENFJECHK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextUpdateTip");
	}

	protected override void EHGDEJNJBGA()
	{
		GDAFPBPJKPG.onClick.AddListener(ACMGMJDGJHH);
		IAMPFANFDIA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object BPHHALPPCME) =>
		{
			ACMGMJDGJHH();
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			NBKOHDJGFFN nBKOHDJGFFN = (NBKOHDJGFFN)MMCIMBBDCPD.CEGOMBCLFEM;
			EAGOGBEOOMO = nBKOHDJGFFN.FIEBEHHOOFF;
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (IAMPFANFDIA != null)
		{
			IAMPFANFDIA.OFCHJEBIIKP();
			IAMPFANFDIA = null;
		}
		GDAFPBPJKPG.onClick.RemoveListener(ACMGMJDGJHH);
	}
}
