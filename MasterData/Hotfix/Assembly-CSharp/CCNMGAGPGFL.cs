using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CCNMGAGPGFL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class CCOGEPGHAKH
	{
		public EKGJFACFKPA getItem;

		public CCNMGAGPGFL _003C_003E4__this;

		public CCOGEPGHAKH()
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

		internal void FECLOMDCGOG()
		{
			_003C_003E4__this.KGCDJMMLHPB(getItem);
		}
	}

	private CLHFHGJABNF AMNLAPCHKLM;

	private bool PPFEIILLION;

	private RepeatedField<uint> GMPPHCLBLOC = new RepeatedField<uint>();

	private EKGJFACFKPA OIAPNLFMIFI;

	private List<EKGJFACFKPA> BDIJBCBICIM = new List<EKGJFACFKPA>();

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FAALMOIFKAC;

	private Button OMBLGEKENFA;

	private Button GDAFPBPJKPG;

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		for (int i = 0; i < GMPPHCLBLOC.Count; i++)
		{
			CCOGEPGHAKH CS_0024_003C_003E8__locals8 = new CCOGEPGHAKH();
			CS_0024_003C_003E8__locals8._003C_003E4__this = this;
			uint iHCHOJFOAAJ = GMPPHCLBLOC[i];
			if (BDIJBCBICIM.Count <= i)
			{
				CS_0024_003C_003E8__locals8.getItem = new EKGJFACFKPA(FAALMOIFKAC.GHHMGPGKEBD());
				BDIJBCBICIM.Add(CS_0024_003C_003E8__locals8.getItem);
			}
			else
			{
				CS_0024_003C_003E8__locals8.getItem = BDIJBCBICIM.get_Item(i);
			}
			CS_0024_003C_003E8__locals8.getItem.BAIMCHGAJMC(() =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.KGCDJMMLHPB(CS_0024_003C_003E8__locals8.getItem);
			});
			CS_0024_003C_003E8__locals8.getItem.PKBKGFGNFBL(iHCHOJFOAAJ, i + 1, AMNLAPCHKLM);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
	}

	public CCNMGAGPGFL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			AMNLAPCHKLM = BLBAOLKJKLI.CEGOMBCLFEM as CLHFHGJABNF;
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < BDIJBCBICIM.Count; i++)
		{
			BDIJBCBICIM.get_Item(i).MHEEICBDOEE();
		}
		BDIJBCBICIM.Clear();
	}

	public void ONLONDDNLBG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (OIAPNLFMIFI != null && !PPFEIILLION)
		{
			PPFEIILLION = true;
			OIAPNLFMIFI.ONLONDDNLBG();
			OIAPNLFMIFI = null;
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public void KGCDJMMLHPB(EKGJFACFKPA OIAPNLFMIFI)
	{
		this.OIAPNLFMIFI = OIAPNLFMIFI;
		OIAPNLFMIFI.HAJNPCDFAPI();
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			//IL_0004: Invalid comparison between Unknown and F8
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			double num2 = ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
			/*OpCode not supported: DebugBreak*/;
			if ((double)/*Error near IL_0006: Stack underflow*/ >= num2)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			//IL_0004: Invalid comparison between Unknown and F8
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			double num2 = ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
			/*OpCode not supported: DebugBreak*/;
			if ((double)/*Error near IL_0006: Stack underflow*/ >= num2)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		Singleton<MessageSystemEx>.Instance.AddListener(1411u, ONLONDDNLBG);
		uint num = AMNLAPCHKLM.NMELFILMEOH[0];
		GMPPHCLBLOC = LKPKEOCIFAI.LLCNHDNADNK.GetDataById(num).BJHIGAPDGBP;
	}

	private void PMFPKGHKKNI()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIArchivesCenterChrRecordSelectDialog);
	}

	[CompilerGenerated]
	private void DHKLPABKPNJ(GameObject MDLJCPCEJCM)
	{
		//IL_0004: Invalid comparison between Unknown and F8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		double num = ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
		/*OpCode not supported: DebugBreak*/;
		if ((double)/*Error near IL_0006: Stack underflow*/ >= num)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void BCCJPFICBNH(GameObject MDLJCPCEJCM)
	{
		//IL_0004: Invalid comparison between Unknown and F8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		double num = ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
		/*OpCode not supported: DebugBreak*/;
		if ((double)/*Error near IL_0006: Stack underflow*/ >= num)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
