using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OPNBIJLJGEH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private Button OMBLGEKENFA;

	private Button EKLHLCICAGO;

	private InputField IKCMBLNBMBO;

	private LuaBindingNew NMKEGBHPFGC;

	private void FMJCAONMDDD(GameObject BPNAMLNEDMJ)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIVideoTestPanel);
	}

	public OPNBIJLJGEH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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

	private void GFMJJPAEOML(GameObject BPNAMLNEDMJ)
	{
		if (!string.IsNullOrWhiteSpace(IKCMBLNBMBO.text))
		{
			ECNFMICNNBG.CGOLMBEAJIA(IKCMBLNBMBO.text);
			PDOCNHDPILG.DLPJCGHFIBL("执行<" + IKCMBLNBMBO.text + ">命令！");
			Debug.LogError("<color=red>执行<" + IKCMBLNBMBO.text + ">命令！[Client]</color>");
		}
	}

	protected override void HEIOIBOCHLK()
	{
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		Transform transform = MLLNNPOCEDM.transform;
		NMKEGBHPFGC = transform.GetComponent<LuaBindingNew>();
		OMBLGEKENFA = NMKEGBHPFGC.GMBACJEEACH<Button>("mBtn_Back");
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA.gameObject).onClick = FMJCAONMDDD;
		EKLHLCICAGO = NMKEGBHPFGC.GMBACJEEACH<Button>("mBtn_Confirm");
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO.gameObject).onClick = GFMJJPAEOML;
		IKCMBLNBMBO = NMKEGBHPFGC.GMBACJEEACH<InputField>("mInput_GM");
	}
}
