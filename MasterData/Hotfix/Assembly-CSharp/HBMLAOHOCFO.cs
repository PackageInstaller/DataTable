using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HBMLAOHOCFO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class FIDKMHBJEGB
	{
		public uint DHBPGBGMBFN;

		public Action APOCDIBOIOH;

		public FIDKMHBJEGB()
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

	private uint BAADJACHFFF;

	private Action ANJOHJCAHBJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Image LHONHGOJCJB;

	private Image EFEGNMHMMLE;

	private Text JIEAJAKPMMH;

	private Animator KNLOEPNJDIK;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		ANJOHJCAHBJ?.Invoke();
	}

	[CompilerGenerated]
	private void LCKCMKCGGCC(object BPHHALPPCME)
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

	private void KFPBGMLIKFE()
	{
		JMNKAHAFJKC(GuildWar_LD_Debug.Instance?.ForceDialogLastSecond ?? 2f, (object BPHHALPPCME) =>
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
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LHONHGOJCJB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Leader");
		EFEGNMHMMLE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Logo");
		JIEAJAKPMMH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleDesc");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	private void BMJKNBBFJOP(uint ALILHFIFOGH)
	{
		KCLHJMIBIGJ dataById = LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(ALILHFIFOGH);
		LHONHGOJCJB.sprite = APCFNMEIDEM.GNJPECGNGKP(dataById.EKHAAFDLPIO);
		JIEAJAKPMMH.text = dataById.ELHFIAAGAFG.EFBNCCHMFCE;
		EFEGNMHMMLE.sprite = APCFNMEIDEM.GNJPECGNGKP(dataById.GBLEKFEHIGG);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BMJKNBBFJOP(BAADJACHFFF);
		KFPBGMLIKFE();
	}

	public HBMLAOHOCFO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		FIDKMHBJEGB fIDKMHBJEGB = (FIDKMHBJEGB)BLBAOLKJKLI.CEGOMBCLFEM;
		BAADJACHFFF = fIDKMHBJEGB.DHBPGBGMBFN;
		ANJOHJCAHBJ = fIDKMHBJEGB.APOCDIBOIOH;
	}
}
