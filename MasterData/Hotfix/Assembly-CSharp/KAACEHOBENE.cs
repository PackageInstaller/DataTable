using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KAACEHOBENE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private Text LDIMAGLOLCN;

	private Button OMBLGEKENFA;

	private LuaBindingNew NMKEGBHPFGC;

	private void FMJCAONMDDD(GameObject BPNAMLNEDMJ)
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

	public KAACEHOBENE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		Transform transform = MLLNNPOCEDM.transform;
		NMKEGBHPFGC = transform.GetComponent<LuaBindingNew>();
		OMBLGEKENFA = NMKEGBHPFGC.GMBACJEEACH<Button>("mBtn_Back");
		LDIMAGLOLCN = NMKEGBHPFGC.GMBACJEEACH<Text>("mText_Text");
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA.gameObject).onClick = FMJCAONMDDD;
		LDIMAGLOLCN.text = string.Format("包体版本号：" + ResUtils.GetGetClientVersion());
	}
}
