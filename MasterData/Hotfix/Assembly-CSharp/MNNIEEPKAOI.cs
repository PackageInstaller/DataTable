using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UI.UIGizmos.uHyperTextExtensions;
using UI.UIGizmos.uHyperTextExtensions.FloatingDialog;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MNNIEEPKAOI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class ICNGDIJOFHK
	{
		public UIRichText NBOGCAGPHDJ;

		public Rect KLHFEKGGHDN;

		[CompilerGenerated]
		private string BDOHDKFEOCF__BackingField;

		public string PGPKOMJJPLB;

		[CompilerGenerated]
		private FPIOHMIHDHC BOKODOLAAMK__BackingField;

		public PointerEventData LBOJDPGAFCH;

		public string NKHAGOGMOFE
		{
			[CompilerGenerated]
			get
			{
				return BDOHDKFEOCF__BackingField;
			}
			[CompilerGenerated]
			set
			{
				BDOHDKFEOCF__BackingField = value;
			}
		}

		public FPIOHMIHDHC GEPIDPABBHJ
		{
			[CompilerGenerated]
			get
			{
				return BOKODOLAAMK__BackingField;
			}
			[CompilerGenerated]
			set
			{
				BOKODOLAAMK__BackingField = value;
			}
		}

		public ICNGDIJOFHK()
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

	private ICNGDIJOFHK ANJBBHJCIMJ;

	private GFPSNavigableGrid KKBDMFGHDJI;

	private HIDInputActionBinding HJGENLOMAAO;

	private HIDInputActionBinding ECAGGPHLDDA;

	private DEMEGEKDLEE GDNBNPJFJKC;

	private DCIOMOOKFHO HGEGDGMGIOO;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private ScrollListChild JFABKFCOFDA;

	private FloatingDialog AJFBMKAOLIH;

	public FloatingDialog CEOKPKOGKDO => AJFBMKAOLIH;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		JFABKFCOFDA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Root");
		AJFBMKAOLIH = EBPOFLJGDIC.GMBACJEEACH<FloatingDialog>("mFloatingDialog_Root");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void FGLAKIAIGLP(GameObject PJIBLJBPEAO)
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void IICBPLJIGEM()
	{
		if (ANJBBHJCIMJ.GEPIDPABBHJ == FPIOHMIHDHC.EsLink)
		{
			HGEGDGMGIOO.NEPDCPHDPAO(ANJBBHJCIMJ.NKHAGOGMOFE);
		}
		else
		{
			GDNBNPJFJKC.NEPDCPHDPAO(ANJBBHJCIMJ.NKHAGOGMOFE);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
		BDMOEGHEDFD();
		MKIFLLCOHHP();
		BCMGLEJMOKJ();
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

	private void CBFBFKMEHHL()
	{
		if (KKBDMFGHDJI != null)
		{
			KKBDMFGHDJI.EBIKHOOHOCH();
			KKBDMFGHDJI.ILLIIPANEOH();
		}
		OBBAHOMKLNP();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		CEOKPKOGKDO.LMJPEMCENCC(ANJBBHJCIMJ);
		Singleton<NBADOACPLGH>.Instance.HGOGABNMONM?.Invoke();
		GDNBNPJFJKC.AGHHMENBCAK(IDJOLHPECMD: false);
		GDNBNPJFJKC.AGHHMENBCAK(IDJOLHPECMD: true);
		IICBPLJIGEM();
	}

	private void NDKEIMMEKED()
	{
		EBPOFLJGDIC.JPHOEGPCOOL(HJGENLOMAAO);
		EBPOFLJGDIC.JPHOEGPCOOL(ECAGGPHLDDA);
		KKBDMFGHDJI = null;
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1480u, FNBODJGOMPM);
	}

	private void DIBKBDKNGJG(HIDInputActionBinding PEGKPGKABMP)
	{
		if (NDLPBGGFIIO.NMEAPNCHJDD(PEGKPGKABMP) && KKBDMFGHDJI.NDHADJJPAMN(1, 0))
		{
			KKBDMFGHDJI.MADLFDAGOMO();
		}
	}

	private void BEDMIPDLJDA(HIDInputActionBinding PEGKPGKABMP)
	{
		if (NDLPBGGFIIO.NMEAPNCHJDD(PEGKPGKABMP) && KKBDMFGHDJI.NDHADJJPAMN(-1, 0))
		{
			KKBDMFGHDJI.MADLFDAGOMO();
		}
	}

	private void BDMOEGHEDFD()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1480u, FNBODJGOMPM);
	}

	private void FNBODJGOMPM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		ANJBBHJCIMJ = IHIJNGMLPPK.NGKDJOAJPGD as ICNGDIJOFHK;
		CEOKPKOGKDO.LMJPEMCENCC(ANJBBHJCIMJ);
		Singleton<NBADOACPLGH>.Instance.HGOGABNMONM?.Invoke();
		GDNBNPJFJKC.AGHHMENBCAK(IDJOLHPECMD: false);
		GDNBNPJFJKC.AGHHMENBCAK(IDJOLHPECMD: true);
		IICBPLJIGEM();
	}

	private void DLOFEACKEEJ()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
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
	}

	public MNNIEEPKAOI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		ANJBBHJCIMJ = BLBAOLKJKLI.CEGOMBCLFEM as ICNGDIJOFHK;
		if (ANJBBHJCIMJ != null && ANJBBHJCIMJ.NBOGCAGPHDJ != null)
		{
			KKBDMFGHDJI = ANJBBHJCIMJ.NBOGCAGPHDJ.GetComponent<GFPSNavigableGrid>();
			if (KKBDMFGHDJI == null && ANJBBHJCIMJ.NBOGCAGPHDJ.JBGCGKHEGDH != null)
			{
				KKBDMFGHDJI = ANJBBHJCIMJ.NBOGCAGPHDJ.JBGCGKHEGDH.BEMAJENILMI;
			}
		}
	}

	private void MKIFLLCOHHP()
	{
		HJGENLOMAAO = EBPOFLJGDIC.ELDBBLFAKNG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LeftStick_Left, BEDMIPDLJDA);
		ECAGGPHLDDA = EBPOFLJGDIC.ELDBBLFAKNG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LeftStick_Right, DIBKBDKNGJG);
		HJGENLOMAAO = EBPOFLJGDIC.ELDBBLFAKNG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LeftStick_Up, BEDMIPDLJDA);
		ECAGGPHLDDA = EBPOFLJGDIC.ELDBBLFAKNG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LeftStick_Down, DIBKBDKNGJG);
	}

	protected override void FALCDMCOLAO()
	{
		MODICEEOPPK();
		NDKEIMMEKED();
		base.FALCDMCOLAO();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void BCMGLEJMOKJ()
	{
		if (GDNBNPJFJKC == null)
		{
			Transform iIHMKDNGOAA = ((JFABKFCOFDA.transform.childCount <= 0) ? JFABKFCOFDA.GHHMGPGKEBD() : JFABKFCOFDA.transform.GetChild(0));
			GDNBNPJFJKC = new DEMEGEKDLEE(iIHMKDNGOAA);
			HGEGDGMGIOO = new DCIOMOOKFHO(iIHMKDNGOAA);
			CEOKPKOGKDO.PMLPPGPHPPA(this);
			if (GDNBNPJFJKC.GPLMLFFEAAI != null)
			{
				EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, GDNBNPJFJKC.GPLMLFFEAAI, CBFBFKMEHHL);
			}
		}
	}
}
