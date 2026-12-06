using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OLLFDLBBGBN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button OMBLGEKENFA;

	private ScrollListChild OLEFOFGDOAN;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		OLEFOFGDOAN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_MainContent");
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public OLLFDLBBGBN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = FNPEFJKOMKG;
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = FNPEFJKOMKG;
		for (int i = 1; i <= 4; i++)
		{
			Transform transform = OLEFOFGDOAN.GHHMGPGKEBD();
			transform.KJKHOEOBEPE(JLDANEKNAAH: true);
			transform.Find("GrpName/Text_Name").GetComponent<Text>().text = HOMJKCMHFCE.OEFJKLGKDEC(253005 + i);
			Image component = transform.Find("GrpName/Img_Line").GetComponent<Image>();
			if (i % 2 == 1)
			{
				component.color = HOMJKCMHFCE.BNKHNBLJLLJ(5);
			}
			else
			{
				component.color = HOMJKCMHFCE.BNKHNBLJLLJ(4);
			}
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.CGBNIAEPMKL.GetDataById(i).BJHIGAPDGBP;
			ScrollListChild component2 = transform.Find("GrpList/Content").GetComponent<ScrollListChild>();
			foreach (uint item in repeatedField)
			{
				Transform transform2 = component2.GHHMGPGKEBD();
				transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
				DDMAACOLNHP dataById = LKPKEOCIFAI.HABFKIFMHIF.GetDataById(item);
				Text component3 = transform2.Find("GrpNum1/Text_Num1").GetComponent<Text>();
				Text component4 = transform2.Find("GrpNum2/Text_Num1").GetComponent<Text>();
				component3.text = dataById.CLJAGNNBCDP + "%";
				component4.text = dataById.DJBFJOBJEHN + "%";
			}
		}
	}

	private void FNPEFJKOMKG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrWeaponPartsProbabilityDetailDialog);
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
