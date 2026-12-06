using System.Runtime.CompilerServices;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OIJOOIKLHON : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private JNEFJMNGPKP AEMJNDKCGCB;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private SuperGridScrollerController MNHHGACDANL;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		MNHHGACDANL = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mvirtualList_Score");
	}

	public OIJOOIKLHON(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopGridViewItem FJBGLHBOJJI)
	{
		if (JFDBEBMJNEE >= AEMJNDKCGCB.BJHIGAPDGBP.Count)
		{
			return;
		}
		CAOMBOFJEJO dataById = LKPKEOCIFAI.NOIHINLJBAF.GetDataById(AEMJNDKCGCB.BJHIGAPDGBP[JFDBEBMJNEE]);
		if (dataById == null)
		{
			return;
		}
		LuaBindingNew component = FJBGLHBOJJI.gameObject.GetComponent<LuaBindingNew>();
		if (!(component == null))
		{
			Text text = component.GMBACJEEACH<Text>("mText_ScoreName");
			Text text2 = component.GMBACJEEACH<Text>("mText_Score");
			Image hOLIGFLIEDK = component.GMBACJEEACH<Image>("mImage_RewardIcon");
			Text text3 = component.GMBACJEEACH<Text>("mText_RewardCount");
			if (text != null)
			{
				text.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			}
			if (text2 != null && dataById.JEBCADDDAND != null && dataById.JEBCADDDAND.Count >= 1)
			{
				text2.text = dataById.JEBCADDDAND[0].ToString();
			}
			uint dOIGOCDGIPI = 0u;
			uint num = 0u;
			for (int i = 0; i < dataById.NLDIEBOKMDP.OMLJOLDNBOE.Count; i++)
			{
				dOIGOCDGIPI = dataById.NLDIEBOKMDP.OMLJOLDNBOE[i];
				num = dataById.NLDIEBOKMDP.DNKINNAGKKE[i];
			}
			APCFNMEIDEM.KCDPEBICDPI((int)dOIGOCDGIPI, hOLIGFLIEDK);
			text3.text = num.ToString();
		}
	}

	[CompilerGenerated]
	private void OMPIFFLLIOJ(GameObject PJIBLJBPEAO)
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void GMEFNBIMCGK(LoopGridViewItem BPNAMLNEDMJ)
	{
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GDAFPBPJKPG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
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
		MDOKDHOMPNJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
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
		MNHHGACDANL.FNDPOPNPFMI = GMEFNBIMCGK;
		MNHHGACDANL.PLPAJEHLGFB = LHHHPBKIBJF;
		AEMJNDKCGCB = MMCIMBBDCPD.CEGOMBCLFEM as JNEFJMNGPKP;
		if (AEMJNDKCGCB != null)
		{
			MNHHGACDANL.NDHGHLJMJKB = AEMJNDKCGCB.BJHIGAPDGBP.Count;
			MNHHGACDANL.OOBMAFNFHCM();
		}
	}

	[CompilerGenerated]
	private void GDCAPBDIOMM(GameObject PJIBLJBPEAO)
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
}
