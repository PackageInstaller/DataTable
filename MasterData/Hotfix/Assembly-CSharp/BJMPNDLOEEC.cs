using System;
using System.Runtime.CompilerServices;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BJMPNDLOEEC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public struct DIMKBJHJAPF
	{
		public string GOLAOIABNFD;

		public string NGKDJOAJPGD;

		public Action PNBKEKBEALL;

		public Action FLKHFKCODLD;

		public Action ENGADFKMDHK;

		public bool DCFNHFMNHBD;
	}

	private DIMKBJHJAPF PJIFJNMFPCK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button DFKHKPJCBEP;

	private Button GDAFPBPJKPG;

	private Button EFNGIBDCLCK;

	private Button KOBDCEGGJPP;

	private RectTransform INDJIGPILHB;

	private Text MDPHBEDHNFI;

	private UIRichText EGGFMCMCMOK;

	[CompilerGenerated]
	private unsafe void COEKDEFIHCP(GameObject BPHHALPPCME)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)(*(sbyte*)8))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public BJMPNDLOEEC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		PJIFJNMFPCK = (DIMKBJHJAPF)BLBAOLKJKLI.CEGOMBCLFEM;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		KOBDCEGGJPP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Ok");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mText_Content");
	}

	[CompilerGenerated]
	private void FPNBJLLEGPE(GameObject BPHHALPPCME)
	{
		PJIFJNMFPCK.FLKHFKCODLD?.Invoke();
		ENGADFKMDHK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PCPANOLKFGF();
		CIBHKKGJLFC();
	}

	[CompilerGenerated]
	private unsafe void NHFLJGAAOJN(GameObject BPHHALPPCME)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)(*(sbyte*)8))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected unsafe void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(DFKHKPJCBEP).onClick = (GameObject BPHHALPPCME) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)(*(sbyte*)8))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)(*(sbyte*)8))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(EFNGIBDCLCK).onClick = (GameObject BPHHALPPCME) =>
		{
			PJIFJNMFPCK.FLKHFKCODLD?.Invoke();
			ENGADFKMDHK();
		};
		ButtonEventTriggerListener.GMBACJEEACH(KOBDCEGGJPP).onClick = (GameObject BPHHALPPCME) =>
		{
			PJIFJNMFPCK.PNBKEKBEALL?.Invoke();
			ENGADFKMDHK();
		};
	}

	protected TextAnchor OPANPMPGBLB()
	{
		return EGGFMCMCMOK.alignment;
	}

	[CompilerGenerated]
	private void NOKIBODMKOL(GameObject BPHHALPPCME)
	{
		PJIFJNMFPCK.PNBKEKBEALL?.Invoke();
		ENGADFKMDHK();
	}

	protected void ENGADFKMDHK()
	{
		PJIFJNMFPCK.ENGADFKMDHK?.Invoke();
		OBBAHOMKLNP();
	}

	protected void JMNHJAGDDFD(TextAnchor BFJLIJLCNDM)
	{
		EGGFMCMCMOK.alignment = BFJLIJLCNDM;
	}

	protected void CIBHKKGJLFC()
	{
		MDPHBEDHNFI.text = PJIFJNMFPCK.GOLAOIABNFD;
		EGGFMCMCMOK.text = PJIFJNMFPCK.NGKDJOAJPGD;
		if (PJIFJNMFPCK.DCFNHFMNHBD)
		{
			KOBDCEGGJPP.KJKHOEOBEPE(JLDANEKNAAH: false);
			EFNGIBDCLCK.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	protected RectTransform OPMAMMDJEHN()
	{
		return EGGFMCMCMOK.rectTransform;
	}

	protected void CLGEJMJEHAF(bool CFACBHFGIJJ)
	{
		KOBDCEGGJPP.interactable = CFACBHFGIJJ;
	}

	protected void NHENIBOOJCE(bool CFACBHFGIJJ)
	{
		DFKHKPJCBEP.interactable = CFACBHFGIJJ;
		GDAFPBPJKPG.EJIOKCJNFOL(CFACBHFGIJJ);
	}
}
