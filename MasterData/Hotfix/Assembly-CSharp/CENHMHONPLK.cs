using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CENHMHONPLK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint LNELHJPOFHG;

	private uint PNGIPLAGDPH;

	private List<HPLDPLCLIOE> LMONCBPPNJA = new List<HPLDPLCLIOE>();

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FJJDHHFBPOE;

	private Button OMBLGEKENFA;

	private Button GDAFPBPJKPG;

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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void NKDNKJPEONN(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void OEOILPCELMA(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private void BOCLBNGBCDM(object BPHHALPPCME)
	{
		GICBJJFNKFH();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FJJDHHFBPOE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Ticket");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
	}

	public CENHMHONPLK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		LNELHJPOFHG = (uint)BLBAOLKJKLI.CEGOMBCLFEM;
		LOLAFOALBFK dataById = LKPKEOCIFAI.IPOKMJDIJDK.GetDataById(LNELHJPOFHG);
		PNGIPLAGDPH = dataById.CBOOLGJMJEO;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		ButtonEventTriggerListener.GMBACJEEACH(OMBLGEKENFA).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		GICBJJFNKFH();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(LNELHJPOFHG);
		JMNKAHAFJKC(dataById.DPNEGCDHJHI - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD(), (object o) =>
		{
			PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(260387));
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		});
		long num = dataById.PJGLDKEOBNI;
		RepeatedField<uint> repeatedField = dataById.FJOHFBDLKDH;
		long num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		long num3 = num + repeatedField[0] * 3600;
		if (num2 < num3)
		{
			JMNKAHAFJKC(num3 - num2, (object BPHHALPPCME) =>
			{
				GICBJJFNKFH();
			});
		}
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

	private void GICBJJFNKFH()
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.OLIINJIEKCA.GetDataById(PNGIPLAGDPH).BJHIGAPDGBP.Clone();
		repeatedField.Sort((uint a, uint b) => (int)(LKPKEOCIFAI.HHFIFAJDILM.GetDataById(a).GEGHENLENEF - LKPKEOCIFAI.HHFIFAJDILM.GetDataById(b).GEGHENLENEF));
		for (int num = 0; num < repeatedField.Count; num++)
		{
			if (LMONCBPPNJA.Count <= num)
			{
				LMONCBPPNJA.Add(new HPLDPLCLIOE(FJJDHHFBPOE.GHHMGPGKEBD()));
			}
			LMONCBPPNJA.get_Item(num).PKBKGFGNFBL(repeatedField[num], LNELHJPOFHG);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}
}
