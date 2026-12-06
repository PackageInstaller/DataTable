using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class APLJHNPOLOP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint HHIGMHJBDFC;

	private LuaBindingNew EBPOFLJGDIC;

	private Button DFKHKPJCBEP;

	private Button IMMJGMBKNAO;

	private GFButton IHCMJLALGMK;

	private Text KMKNGKBJELJ;

	private RectTransform GDAFPBPJKPG;

	private GFButton ABFBNPAOKPH;

	private Image GKFMHKEDCKC;

	[CompilerGenerated]
	private void OMPIFFLLIOJ(GameObject BPHHALPPCME)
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG.transform.GetChild(0)).onClick = (GameObject BPHHALPPCME) =>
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
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP).onClick = (GameObject BPHHALPPCME) =>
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
		MHCKECCEIAH.DCCGIKDBLPO(IMMJGMBKNAO).onClick = (GameObject BPHHALPPCME) =>
		{
			GEAEPJCBPKE gEAEPJCBPKE = Singleton<OKFGMLFEPHC>.Instance.ONGIAJCCOKF(HHIGMHJBDFC);
			if (gEAEPJCBPKE != null)
			{
				GUIUtility.systemCopyBuffer = gEAEPJCBPKE.OCNCJAOJOKJ;
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(7002));
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(ABFBNPAOKPH).onClick = (GameObject BPHHALPPCME) =>
		{
			Singleton<OKFGMLFEPHC>.Instance.NIONDGBPGCG(GKFMHKEDCKC);
		};
	}

	[CompilerGenerated]
	private void AHADKIFBMAI(GameObject BPHHALPPCME)
	{
		Singleton<OKFGMLFEPHC>.Instance.NIONDGBPGCG(GKFMHKEDCKC);
	}

	[CompilerGenerated]
	private void GDCAPBDIOMM(GameObject BPHHALPPCME)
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		IMMJGMBKNAO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Copy");
		IHCMJLALGMK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Image");
		KMKNGKBJELJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Token");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtn_Close");
		ABFBNPAOKPH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_QrCode");
		GKFMHKEDCKC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QrCode");
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void IBONEAKJIPI(GameObject BPHHALPPCME)
	{
		GEAEPJCBPKE gEAEPJCBPKE = Singleton<OKFGMLFEPHC>.Instance.ONGIAJCCOKF(HHIGMHJBDFC);
		if (gEAEPJCBPKE != null)
		{
			GUIUtility.systemCopyBuffer = gEAEPJCBPKE.OCNCJAOJOKJ;
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(7002));
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		GEAEPJCBPKE gEAEPJCBPKE = Singleton<OKFGMLFEPHC>.Instance.ONGIAJCCOKF(HHIGMHJBDFC);
		if (gEAEPJCBPKE != null)
		{
			KMKNGKBJELJ.text = gEAEPJCBPKE.OCNCJAOJOKJ;
		}
	}

	public APLJHNPOLOP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			HHIGMHJBDFC = (uint)BLBAOLKJKLI.CEGOMBCLFEM;
		}
	}
}
