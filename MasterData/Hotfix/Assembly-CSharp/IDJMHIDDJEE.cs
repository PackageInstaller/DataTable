using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IDJMHIDDJEE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class LJECPLHAGOH
	{
		public IDJMHIDDJEE _003C_003E4__this;

		public int itemNum;

		internal void LOLAHEANDMD(GameObject go)
		{
			_003C_003E4__this.OBBAHOMKLNP();
		}

		internal void KOHEGLBKOPG(GameObject go)
		{
			_003C_003E4__this.OBBAHOMKLNP();
		}

		internal void LCKOOIGPJKJ(GameObject go)
		{
			_003C_003E4__this.OBBAHOMKLNP();
		}

		internal void CGAPBANLOCM(GameObject go)
		{
			if (itemNum < _003C_003E4__this.PIHNHAGCCOM.KKNJLNOCKJM)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2019068));
				return;
			}
			_003C_003E4__this.OBBAHOMKLNP();
			_003C_003E4__this.PIHNHAGCCOM.JJKNCOLEFOO?.Invoke();
		}

		public LJECPLHAGOH()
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

	private KHBBHJIEFNE PIHNHAGCCOM;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator JODIKCJCEIP;

	private Button DFKHKPJCBEP;

	private Button HLBCLDBCECP;

	private Button GDAFPBPJKPG;

	private Button KOBDCEGGJPP;

	private Text MDPHBEDHNFI;

	private Text LDIMAGLOLCN;

	private Image GCLAMIDCKEG;

	private Text ALECGJNLLNK;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		JODIKCJCEIP = EBPOFLJGDIC.GMBACJEEACH<Animator>("animator");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		KOBDCEGGJPP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Ok");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	protected override void FAGHHFMMNLH()
	{
		LJECPLHAGOH CS_0024_003C_003E8__locals12 = new LJECPLHAGOH();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals12._003C_003E4__this.OBBAHOMKLNP();
		};
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals12._003C_003E4__this.OBBAHOMKLNP();
		};
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals12._003C_003E4__this.OBBAHOMKLNP();
		};
		LDIMAGLOLCN.text = PIHNHAGCCOM.EFBNCCHMFCE;
		GCLAMIDCKEG.sprite = APCFNMEIDEM.NKNPPPJIJLH(PIHNHAGCCOM.KOKKEMABOMA);
		CS_0024_003C_003E8__locals12.itemNum = Singleton<EEDEOLNDCFF>.Instance.DFIOKDOMPMO(PIHNHAGCCOM.KOKKEMABOMA, KAFGHMIAFED: true, 0L);
		string text = ((CS_0024_003C_003E8__locals12.itemNum >= PIHNHAGCCOM.KKNJLNOCKJM) ? $"{CS_0024_003C_003E8__locals12.itemNum}/{PIHNHAGCCOM.KKNJLNOCKJM}" : $"<color=#ca280d>{CS_0024_003C_003E8__locals12.itemNum}</color>/{PIHNHAGCCOM.KKNJLNOCKJM}");
		ALECGJNLLNK.text = text;
		MHCKECCEIAH.DCCGIKDBLPO(KOBDCEGGJPP).onClick = (GameObject go) =>
		{
			if (CS_0024_003C_003E8__locals12.itemNum < CS_0024_003C_003E8__locals12._003C_003E4__this.PIHNHAGCCOM.KKNJLNOCKJM)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2019068));
			}
			else
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.OBBAHOMKLNP();
				CS_0024_003C_003E8__locals12._003C_003E4__this.PIHNHAGCCOM.JJKNCOLEFOO?.Invoke();
			}
		};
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

	public IDJMHIDDJEE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		PIHNHAGCCOM = BLBAOLKJKLI.CEGOMBCLFEM as KHBBHJIEFNE;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}
}
