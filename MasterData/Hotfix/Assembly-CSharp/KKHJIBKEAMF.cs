using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KKHJIBKEAMF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public struct ECKGGLAEEJH
	{
		public MGIJNOJKAHI MDOEPDEILIN;

		public Action EKNGGLBKLLF;
	}

	private MGIJNOJKAHI KJKDFIHFDNA;

	private Action LCFOKDFLPPJ;

	private int NAIOFBIHNHJ;

	private int APCNEEDIDPM;

	private int FKILCEFOHKC;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EHJJHDDOCPM;

	private Text IEPKCLBBHAJ;

	private Text NMOACOHKBKM;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button PFEHCCOMGJO;

	private Button EKOHMAECCPM;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private RectTransform INDJIGPILHB;

	private Slider CLABLAFDPMP;

	private Image BEPGJNFLCBP;

	private RectTransform FHNOBODPJFH;

	private RectTransform PKKGANOBBKN;

	private RectTransform JLOFBLJMDFB;

	private GFButton GKPHONOOMAP;

	private Text EGGFMCMCMOK;

	[CompilerGenerated]
	private void PLGLKCJMNCI(GameObject BPHHALPPCME)
	{
		HOLNGGADBOO();
	}

	[CompilerGenerated]
	private void MOICFJGGBNB()
	{
		OBBAHOMKLNP();
		LCFOKDFLPPJ?.Invoke();
	}

	private void DMGLLIDENOI()
	{
		CLABLAFDPMP.SetValueWithoutNotify(NAIOFBIHNHJ);
	}

	[CompilerGenerated]
	private void BIODDKBEEMB(GameObject BPHHALPPCME)
	{
		DJKJIMBEKJJ(1);
	}

	private void DJKJIMBEKJJ(int LNMBPJHDCHD)
	{
		EICAFGMJFOP(NAIOFBIHNHJ + LNMBPJHDCHD);
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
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
		};
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ).onClick = (GameObject BPHHALPPCME) =>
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
		};
		ButtonEventTriggerListener.GMBACJEEACH(EFNGIBDCLCK).onClick = (GameObject BPHHALPPCME) =>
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
		};
		ButtonEventTriggerListener.GMBACJEEACH(AHPKDCHMMLK).onClick = (GameObject BPHHALPPCME) =>
		{
			HOLNGGADBOO();
		};
		ButtonEventTriggerListener.GMBACJEEACH(GKPHONOOMAP).onClick = (GameObject BPHHALPPCME) =>
		{
			HIGCNPDMGJN();
		};
		ButtonEventTriggerListener.GMBACJEEACH(EKOHMAECCPM).onClick = (GameObject BPHHALPPCME) =>
		{
			DJKJIMBEKJJ(1);
		};
		ButtonEventTriggerListener.GMBACJEEACH(PFEHCCOMGJO).onClick = (GameObject BPHHALPPCME) =>
		{
			DJKJIMBEKJJ(-1);
		};
	}

	private void HOLNGGADBOO()
	{
		Singleton<IPEAKAMJFIH>.Instance.FJDDHFFDAGL(KJKDFIHFDNA.IHCHOJFOAAJ, NAIOFBIHNHJ, () =>
		{
			OBBAHOMKLNP();
			LCFOKDFLPPJ?.Invoke();
		});
	}

	private void EICAFGMJFOP(float ONFIHEPMCAI)
	{
		NAIOFBIHNHJ = Mathf.Clamp(Mathf.RoundToInt(ONFIHEPMCAI), APCNEEDIDPM, FKILCEFOHKC);
		DMGLLIDENOI();
		OPPGIICLJGD();
		OABFGHHMFJB();
	}

	private void OPPGIICLJGD()
	{
		EKOHMAECCPM.interactable = NAIOFBIHNHJ < FKILCEFOHKC;
		GKPHONOOMAP.interactable = NAIOFBIHNHJ < FKILCEFOHKC;
		PFEHCCOMGJO.interactable = NAIOFBIHNHJ > 1;
	}

	protected override void FALCDMCOLAO()
	{
		CLABLAFDPMP.onValueChanged.RemoveListener(EICAFGMJFOP);
	}

	private void CIBHKKGJLFC()
	{
		EGGFMCMCMOK.text = KJKDFIHFDNA?.FGJDDMCFHPA?.EFBNCCHMFCE ?? "";
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EHJJHDDOCPM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum");
		IEPKCLBBHAJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MinNum");
		NMOACOHKBKM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MaxNum");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		PFEHCCOMGJO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtnReduce");
		EKOHMAECCPM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtnIncrease");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		CLABLAFDPMP = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider");
		BEPGJNFLCBP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_CostItem");
		FHNOBODPJFH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CostItem");
		PKKGANOBBKN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CurrencyRoot");
		JLOFBLJMDFB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpBtnAutoAdd");
		GKPHONOOMAP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AutoAdd");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
	}

	[CompilerGenerated]
	private void OBIPEGHCAKN(GameObject BPHHALPPCME)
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

	[CompilerGenerated]
	private void ACEDPLIEMOK(GameObject BPHHALPPCME)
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

	private void OABFGHHMFJB()
	{
		EHJJHDDOCPM.text = NAIOFBIHNHJ.ToString();
	}

	[CompilerGenerated]
	private void KAAAHBOMOIJ(GameObject BPHHALPPCME)
	{
		HIGCNPDMGJN();
	}

	[CompilerGenerated]
	private void FHFEBLNEBON(GameObject BPHHALPPCME)
	{
		DJKJIMBEKJJ(-1);
	}

	[CompilerGenerated]
	private void KLBKEPCKMKL(GameObject BPHHALPPCME)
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
		PCPANOLKFGF();
		CIBHKKGJLFC();
		ABOHFCGKDEA();
		HIGCNPDMGJN();
	}

	private void HIGCNPDMGJN()
	{
		EICAFGMJFOP(FKILCEFOHKC);
	}

	public KKHJIBKEAMF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		ECKGGLAEEJH eCKGGLAEEJH = (ECKGGLAEEJH)BLBAOLKJKLI.CEGOMBCLFEM;
		KJKDFIHFDNA = eCKGGLAEEJH.MDOEPDEILIN;
		LCFOKDFLPPJ = eCKGGLAEEJH.EKNGGLBKLLF;
		NAIOFBIHNHJ = 0;
		APCNEEDIDPM = 0;
		FKILCEFOHKC = 0;
	}

	private void ABOHFCGKDEA()
	{
		CLABLAFDPMP.onValueChanged.AddListener(EICAFGMJFOP);
		APCNEEDIDPM = 1;
		FKILCEFOHKC = Singleton<IPEAKAMJFIH>.Instance.GJKBMNKADOB();
		IEPKCLBBHAJ.text = APCNEEDIDPM.ToString();
		NMOACOHKBKM.text = FKILCEFOHKC.ToString();
		CLABLAFDPMP.minValue = APCNEEDIDPM;
		CLABLAFDPMP.maxValue = FKILCEFOHKC;
		HIGCNPDMGJN();
	}
}
