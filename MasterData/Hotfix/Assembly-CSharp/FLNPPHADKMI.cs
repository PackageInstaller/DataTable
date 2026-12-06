using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FLNPPHADKMI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class HLOKHFCLAIH
	{
		public uint OMEGPEHFOKB;

		public uint BCKJAFJBHIA;

		public Action LBICNHFEIDA;

		public HLOKHFCLAIH()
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

	private HLOKHFCLAIH FJOHFBDLKDH;

	private static readonly int MADMOGOAAPJ = Animator.StringToHash("NumUp");

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Image JHLOBCKOKBP;

	private Image KLIKCLIECGL;

	private Image GEIKLBMPLKF;

	private Image CPBBMLHFDEF;

	private OutfitCollectionLevelUpAnimationEvent JBKNIJAODHG;

	private Animator GNGOALLLMEI;

	private Animator AGGNIKKFKPP;

	private Text DGCPFDCNFFD;

	private Image EOJCPBLAEMJ;

	private void IINAELNLCDC()
	{
		if (FJOHFBDLKDH != null)
		{
			if (FJOHFBDLKDH.OMEGPEHFOKB % 10 != FJOHFBDLKDH.BCKJAFJBHIA % 10)
			{
				AGGNIKKFKPP.SetTrigger(MADMOGOAAPJ);
			}
			if (FJOHFBDLKDH.OMEGPEHFOKB / 10 % 10 != FJOHFBDLKDH.BCKJAFJBHIA / 10 % 10)
			{
				GNGOALLLMEI.SetTrigger(MADMOGOAAPJ);
			}
		}
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		JBKNIJAODHG.IJCMCJCCDPI(null);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		JHLOBCKOKBP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_NumTens1");
		KLIKCLIECGL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_NumTens2");
		GEIKLBMPLKF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_NumUnits1");
		CPBBMLHFDEF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_NumUnits2");
		JBKNIJAODHG = EBPOFLJGDIC.GMBACJEEACH<OutfitCollectionLevelUpAnimationEvent>("mAniEvent_LevelUp");
		GNGOALLLMEI = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_TensLevelUp");
		AGGNIKKFKPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_UnitsLevelUp");
		DGCPFDCNFFD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GradeName");
		EOJCPBLAEMJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Grade");
	}

	public FLNPPHADKMI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		FJOHFBDLKDH = BLBAOLKJKLI.CEGOMBCLFEM as HLOKHFCLAIH;
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		JBKNIJAODHG.IJCMCJCCDPI(IINAELNLCDC);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FALCDMCOLAO()
	{
		GNGOALLLMEI.Rebind();
		AGGNIKKFKPP.Rebind();
		GIJKHKOKNJF();
		if (FJOHFBDLKDH != null)
		{
			FJOHFBDLKDH.LBICNHFEIDA?.Invoke();
		}
		base.FALCDMCOLAO();
	}

	private void FHPCJAPEFHA(uint FPCBBCBABEO, uint IEELGIJIDAL)
	{
		uint num = FPCBBCBABEO % 10;
		uint num2 = FPCBBCBABEO / 10 % 10;
		JHLOBCKOKBP.sprite = KFFABGLBALF.CBFMCMMLIFF(num2.ToString());
		GEIKLBMPLKF.sprite = KFFABGLBALF.CBFMCMMLIFF(num.ToString());
		uint num3 = IEELGIJIDAL % 10;
		uint num4 = IEELGIJIDAL / 10 % 10;
		KLIKCLIECGL.sprite = KFFABGLBALF.CBFMCMMLIFF(num4.ToString());
		CPBBMLHFDEF.sprite = KFFABGLBALF.CBFMCMMLIFF(num3.ToString());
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

	private void JDCDBANLCCB(GameObject ILBHDFODPJI)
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		if (FJOHFBDLKDH != null)
		{
			FHPCJAPEFHA(FJOHFBDLKDH.OMEGPEHFOKB, FJOHFBDLKDH.BCKJAFJBHIA);
			PBOAHFAGLBP dataById = LKPKEOCIFAI.AJHIBKPAOCD.GetDataById(FJOHFBDLKDH.BCKJAFJBHIA);
			JPABPGHLFBM dataById2 = LKPKEOCIFAI.MHBLLECOAOF.GetDataById(dataById.BELBBODPENA);
			DGCPFDCNFFD.text = dataById2.NHFCKBIMINK.EFBNCCHMFCE;
			EOJCPBLAEMJ.sprite = APCFNMEIDEM.OOIALDOLBOF(dataById2.HHOIIPEDMKN);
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}
}
