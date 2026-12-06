using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using XLua.LuaUiBind;

public class PKDKKIMJKCJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private RectTransform CIAEIAKMNCN;

	private float JHAPPEPODDK;

	private bool GGMPIEAFFPD = true;

	private AJKNCHEJGEA DEPDHNIBCJB;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild OLBPKIKJFAJ;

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

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (DEPDHNIBCJB != null)
		{
			DEPDHNIBCJB.CMDIPCEEPHO();
		}
		DEPDHNIBCJB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(3f, (object NAPOICNDPCB) =>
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
		});
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		CIAEIAKMNCN = OLBPKIKJFAJ.AGKMMNILDEP();
		JHAPPEPODDK = Time.time;
		CIAEIAKMNCN.Find("Trans_GrpTipOur").gameObject.SetActive(GGMPIEAFFPD);
		CIAEIAKMNCN.Find("Trans_GrpTipEnemy").gameObject.SetActive(!GGMPIEAFFPD);
		CGBMGEDJEOK.GIHGGCIHBLK(GGMPIEAFFPD ? 1020606 : 1020607);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OLBPKIKJFAJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("Trans_TipFootball");
	}

	[CompilerGenerated]
	private void OCCBOOBBCGD(object NAPOICNDPCB)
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

	public PKDKKIMJKCJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		GGMPIEAFFPD = BCKBCLNABKG.NHKPCEKHMKG == 30025;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (DEPDHNIBCJB != null)
		{
			DEPDHNIBCJB.CMDIPCEEPHO();
			DEPDHNIBCJB = null;
		}
		Object.Destroy(CIAEIAKMNCN.gameObject);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}
}
