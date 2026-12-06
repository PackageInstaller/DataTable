using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PAKFFAJGOAG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform COMBGIBNKBE;

	private Image MGEMADKKFEM;

	private Text CPCHOLCOLLK;

	private Text FLOMJIMLBMD;

	private RectTransform FGPOMGNHOHA;

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void FKFAHJMFBFN(GameObject PJIBLJBPEAO)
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

	private void DAEMENFMJJM()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.BPGBGHNBPBI == null || Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.BPGBGHNBPBI.WorldBoss == null)
		{
			return;
		}
		uint num = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.BPGBGHNBPBI.WorldBoss.PHFCPKNENHD;
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.LFMBJIPJBMP.GetDataById(num).MCECGOJNAPA;
		if (repeatedField.Count > 0)
		{
			uint num2 = repeatedField[0];
			AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(num2);
			if (dataById != null)
			{
				FLOMJIMLBMD.text = Singleton<BGOLELMCJCK>.Instance.EFNLGEADBIC(num2);
				CPCHOLCOLLK.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
				MGEMADKKFEM.sprite = APCFNMEIDEM.EDNEPIAHFOO(dataById.POCDOGDOJGI);
			}
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		COMBGIBNKBE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("Btn_Close");
		MGEMADKKFEM = EBPOFLJGDIC.GMBACJEEACH<Image>("Icon_Buff");
		CPCHOLCOLLK = EBPOFLJGDIC.GMBACJEEACH<Text>("Text_Name");
		FLOMJIMLBMD = EBPOFLJGDIC.GMBACJEEACH<Text>("Text_Des");
		FGPOMGNHOHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("GrpClose");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		COMBGIBNKBE.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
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
		Button button = MHCKECCEIAH.LAHMENLJLNI(FGPOMGNHOHA);
		button.onClick.AddListener(OBBAHOMKLNP);
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, button);
		DAEMENFMJJM();
	}

	public PAKFFAJGOAG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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
}
