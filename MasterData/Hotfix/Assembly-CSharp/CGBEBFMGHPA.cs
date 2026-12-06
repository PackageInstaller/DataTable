using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CGBEBFMGHPA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<MFHGPDKDNKE> DFNKMDCLFHA = new List<MFHGPDKDNKE>();

	private uint JDEJBDBHDCH;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild JFAHKNOBLNL;

	private GFButton OMBLGEKENFA;

	private Button HILCJOFGADC;

	private Button MLACPHGAGAB;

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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void FNPEFJKOMKG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIMythicGMChooseBuffDialog, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
	}

	public CGBEBFMGHPA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		JDEJBDBHDCH = Convert.ToUInt32(BLBAOLKJKLI.CEGOMBCLFEM);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		JFAHKNOBLNL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Item");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Back");
		HILCJOFGADC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Reset");
		MLACPHGAGAB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Sure");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void DBIGIGFGCIF(GameObject PJIBLJBPEAO)
	{
		List<uint> list = new List<uint>();
		for (int i = 0; i < DFNKMDCLFHA.Count; i++)
		{
			uint num = DFNKMDCLFHA.get_Item(i).JDNBNOOPFOA();
			if (num != 0)
			{
				list.Add(num);
			}
		}
		string value = string.Join("#", list);
		PlayerPrefs.SetString(KMGOKENJFAP.PNFPCHIFICO, value);
		FNPEFJKOMKG(null);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = FNPEFJKOMKG;
		MHCKECCEIAH.DCCGIKDBLPO(HILCJOFGADC).onClick = BKAOENDIDNE;
		MHCKECCEIAH.DCCGIKDBLPO(MLACPHGAGAB).onClick = DBIGIGFGCIF;
	}

	private void BKAOENDIDNE(GameObject PJIBLJBPEAO)
	{
		for (int i = 0; i < DFNKMDCLFHA.Count; i++)
		{
			DFNKMDCLFHA.get_Item(i).GGMBBFPLMHH();
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		string text = PlayerPrefs.GetString(KMGOKENJFAP.PNFPCHIFICO, "");
		List<uint> gNBGNKJJAKF = new List<uint>();
		if (text.Length > 0)
		{
			gNBGNKJJAKF = (from s in text.Split('#')
				select uint.Parse(s)).ToList();
		}
		HOALBBIDICP dataById = LKPKEOCIFAI.PFANBALMIKP.GetDataById(JDEJBDBHDCH);
		for (int num = 0; num < dataById.LNACJKKBFCK.Count; num++)
		{
			MFHGPDKDNKE mFHGPDKDNKE = new MFHGPDKDNKE(JFAHKNOBLNL.GHHMGPGKEBD());
			mFHGPDKDNKE.KOPNHNLCOAH(dataById.LNACJKKBFCK[num], num, gNBGNKJJAKF);
			DFNKMDCLFHA.Add(mFHGPDKDNKE);
		}
	}
}
