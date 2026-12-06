using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CFLDFBFEKPP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class NJCIFIOEKHK
	{
		public uint OEFOFOENJAE;

		public Action LBICNHFEIDA;

		public NJCIFIOEKHK()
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

	private uint OEFOFOENJAE;

	private Action LBICNHFEIDA;

	private LuaBindingNew EBPOFLJGDIC;

	private Button DFKHKPJCBEP;

	private Image CKGMOEGALKN;

	private Image PKABPFLIPDH;

	private Text DCLHIBHKHKB;

	private Text POLLHGLNHMB;

	private Text JNIFLDMOINM;

	private void JDCDBANLCCB(GameObject ILBHDFODPJI)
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

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP).onClick = JDCDBANLCCB;
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP).onClick = null;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		FEJHIIBMOMM dataById = LKPKEOCIFAI.MJKMPFOLMJK.GetDataById(OEFOFOENJAE);
		if (dataById != null)
		{
			DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			POLLHGLNHMB.text = dataById.LOLMNEAPMIO.EFBNCCHMFCE;
			JNIFLDMOINM.text = dataById.BFMLOLHOLPC.EFBNCCHMFCE;
			CKGMOEGALKN.sprite = dataById.KICCBINFFAG();
			Color color = HOMJKCMHFCE.BNKHNBLJLLJ((int)dataById.MFMILBNKCPM);
			color.a = PKABPFLIPDH.color.a;
			PKABPFLIPDH.color = color;
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		CKGMOEGALKN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Icon");
		PKABPFLIPDH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_ItemRank");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
		JNIFLDMOINM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Description");
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		LBICNHFEIDA?.Invoke();
		base.FALCDMCOLAO();
	}

	public CFLDFBFEKPP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is NJCIFIOEKHK nJCIFIOEKHK)
		{
			OEFOFOENJAE = nJCIFIOEKHK.OEFOFOENJAE;
			LBICNHFEIDA = nJCIFIOEKHK.LBICNHFEIDA;
		}
	}
}
