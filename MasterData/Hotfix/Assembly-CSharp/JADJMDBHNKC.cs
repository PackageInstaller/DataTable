using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JADJMDBHNKC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class EBMKGOMPJNG
	{
		public uint PHFCPKNENHD;

		public bool FANNMHCFGOP;

		public uint GICFPAGICGE;

		public EBMKGOMPJNG()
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

	private List<MFHGPDKDNKE> DFNKMDCLFHA = new List<MFHGPDKDNKE>();

	private List<MFHGPDKDNKE> FGLNKAEJIPH = new List<MFHGPDKDNKE>();

	private uint JDEJBDBHDCH;

	private uint EBGHHMIKNKK;

	private FJCGPAFIHFP PBLGBBODGLC;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild JFAHKNOBLNL;

	private GFButton OMBLGEKENFA;

	private Button HILCJOFGADC;

	private Button MLACPHGAGAB;

	private void DPCINPDBMAD(List<uint> CJNGNFKPNBF)
	{
		string value = string.Join("#", CJNGNFKPNBF);
		PlayerPrefs.SetString(DKNCFCHACPG.OKNHPBLDMFL(JDEJBDBHDCH, EBGHHMIKNKK), value);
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
		for (int j = 0; j < FGLNKAEJIPH.Count; j++)
		{
			uint num2 = FGLNKAEJIPH.get_Item(j).JDNBNOOPFOA();
			if (num2 != 0)
			{
				list.Add(num2);
			}
		}
		DPCINPDBMAD(list);
		FNPEFJKOMKG(null);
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = FNPEFJKOMKG;
		MHCKECCEIAH.DCCGIKDBLPO(HILCJOFGADC).onClick = BKAOENDIDNE;
		MHCKECCEIAH.DCCGIKDBLPO(MLACPHGAGAB).onClick = DBIGIGFGCIF;
	}

	private void DDENIJADGMB()
	{
	}

	public JADJMDBHNKC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is EBMKGOMPJNG eBMKGOMPJNG)
		{
			JDEJBDBHDCH = eBMKGOMPJNG.PHFCPKNENHD;
			EBGHHMIKNKK = eBMKGOMPJNG.GICFPAGICGE;
		}
		else
		{
			JDEJBDBHDCH = Convert.ToUInt32(BLBAOLKJKLI.CEGOMBCLFEM);
			EBGHHMIKNKK = 0u;
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		string text = PlayerPrefs.GetString(DKNCFCHACPG.OKNHPBLDMFL(JDEJBDBHDCH, EBGHHMIKNKK), "");
		List<uint> gNBGNKJJAKF = new List<uint>();
		if (text.Length > 0)
		{
			gNBGNKJJAKF = (from s in text.Split('#')
				select uint.Parse(s)).ToList();
		}
		PBLGBBODGLC = LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(JDEJBDBHDCH);
		for (int num = 0; num < PBLGBBODGLC.IKAOMALKKKF.Count; num++)
		{
			MFHGPDKDNKE mFHGPDKDNKE = new MFHGPDKDNKE(JFAHKNOBLNL.GHHMGPGKEBD());
			mFHGPDKDNKE.PKBKGFGNFBL(PBLGBBODGLC.IKAOMALKKKF[num], num, gNBGNKJJAKF, DDENIJADGMB);
			DFNKMDCLFHA.Add(mFHGPDKDNKE);
		}
		for (int num2 = 0; num2 < PBLGBBODGLC.FBAPPMJNHPI.Count; num2++)
		{
			MFHGPDKDNKE mFHGPDKDNKE2 = new MFHGPDKDNKE(JFAHKNOBLNL.GHHMGPGKEBD());
			mFHGPDKDNKE2.PKBKGFGNFBL(PBLGBBODGLC.FBAPPMJNHPI[num2], num2 + PBLGBBODGLC.IKAOMALKKKF.Count, gNBGNKJJAKF, DDENIJADGMB);
			FGLNKAEJIPH.Add(mFHGPDKDNKE2);
		}
		DDENIJADGMB();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		JFAHKNOBLNL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Item");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Back");
		HILCJOFGADC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Reset");
		MLACPHGAGAB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Sure");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void FNPEFJKOMKG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIUniteGMChooseBuffDialog, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void BKAOENDIDNE(GameObject PJIBLJBPEAO)
	{
		for (int i = 0; i < DFNKMDCLFHA.Count; i++)
		{
			DFNKMDCLFHA.get_Item(i).GGMBBFPLMHH();
		}
		for (int j = 0; j < FGLNKAEJIPH.Count; j++)
		{
			FGLNKAEJIPH.get_Item(j).GGMBBFPLMHH();
		}
		DDENIJADGMB();
	}
}
