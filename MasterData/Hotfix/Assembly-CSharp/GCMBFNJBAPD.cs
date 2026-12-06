using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GCMBFNJBAPD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private ACOFFKBMENI APPPNMOIMFH;

	private List<KGINFGHCHHE> HEIKFLMADEO = new List<KGINFGHCHHE>();

	private List<FMDLLPKKJGE> FEBCHNAHEFO = new List<FMDLLPKKJGE>();

	private Tweener MCJMOEFJBAL;

	public static bool LPGHFMPMJME;

	public static uint EHJKHBJPGFH;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private GFButton HILCJOFGADC;

	private ScrollListChild JMANIGDOEOI;

	private ScrollListChild ABKNIKHNNDM;

	private ScrollListChild FAALMOIFKAC;

	private GFButton OMFMGBIJFIM;

	private RectTransform IOEGJBHDJDP;

	private ScrollRect ODDKEKFADEO;

	private GFButton LIOMLJNEDBP;

	[CompilerGenerated]
	private float DNOPDFGKAIN()
	{
		return ODDKEKFADEO.horizontalNormalizedPosition;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void HEKGDJBHLCE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and F8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0006: Stack underflow*/ > ((double[])/*Error near IL_0004: Stack underflow*/)[checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/)])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xC4*/;
	}

	[CompilerGenerated]
	private void BLPGOGCBFPD(float MDLJCPCEJCM)
	{
		ODDKEKFADEO.horizontalNormalizedPosition = MDLJCPCEJCM;
	}

	[CompilerGenerated]
	private void BCCJPFICBNH(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	public GCMBFNJBAPD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(43006u, BOOFDLBIJJB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(43003u, MLKHMIDPGEH);
		EHJKHBJPGFH = 0u;
		APPPNMOIMFH.PKBKGFGNFBL(0u);
		base.FALCDMCOLAO();
	}

	protected override void ALOHINJCNFG()
	{
		//IL_0004: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		if ((float)/*Error near IL_0006: Stack underflow*/ > ((float[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xC4*/;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void GKMBDNKLFPD(GameObject PJIBLJBPEAO)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ <= -81)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	private void PJLPDFNKBCC()
	{
		if (KMFCALOKEKL == null || string.IsNullOrEmpty(KMFCALOKEKL.KLPGHIAFNLC))
		{
			return;
		}
		foreach (Dictionary<string, int> item in JPCFHINBFMJ.MAGMOLBHHLN(KMFCALOKEKL.KLPGHIAFNLC))
		{
			KGINFGHCHHE kGINFGHCHHE = new KGINFGHCHHE(ABKNIKHNNDM.GHHMGPGKEBD());
			kGINFGHCHHE.PKBKGFGNFBL(item);
			HEIKFLMADEO.Add(kGINFGHCHHE);
		}
	}

	private void MLKHMIDPGEH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NGOHJGEOCGA();
		KOLOKCHMKFK();
		APPPNMOIMFH.BFGDLCJNHGK();
	}

	public void KOLOKCHMKFK()
	{
		foreach (FMDLLPKKJGE item in FEBCHNAHEFO)
		{
			item.FMLOJIJGJJI();
		}
	}

	private void GAEDOLCOOKD(GameObject PJIBLJBPEAO)
	{
		if (EHJKHBJPGFH != 0)
		{
			LPIEOEAHMAG(0u);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideTalentResetDialog, 0u);
		}
	}

	public void LPIEOEAHMAG(uint EGKGCKCLHHJ)
	{
		if (EGKGCKCLHHJ != 0)
		{
			JMANIGDOEOI.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		OMFMGBIJFIM.KJKHOEOBEPE(EGKGCKCLHHJ != 0);
		APPPNMOIMFH.PKBKGFGNFBL(EGKGCKCLHHJ);
		EHJKHBJPGFH = EGKGCKCLHHJ;
		KOLOKCHMKFK();
	}

	public bool JKBHJFJLNBG(Vector3 MJKKFAGFKPA)
	{
		RectTransform viewport = ODDKEKFADEO.viewport;
		if (viewport != null)
		{
			Vector3[] array = new Vector3[4];
			viewport.GetWorldCorners(array);
			if (MJKKFAGFKPA.x < array[0].x || MJKKFAGFKPA.x > array[2].x || MJKKFAGFKPA.y < array[0].y || MJKKFAGFKPA.y > array[2].y)
			{
				return true;
			}
		}
		RectTransform rectTransform = APPPNMOIMFH?.DCEBGJMPKNA;
		if (rectTransform == null || !rectTransform.gameObject.activeInHierarchy)
		{
			return false;
		}
		Vector3[] array2 = new Vector3[4];
		rectTransform.GetWorldCorners(array2);
		return MJKKFAGFKPA.x >= array2[0].x;
	}

	public void NGOHJGEOCGA()
	{
		foreach (KGINFGHCHHE item in HEIKFLMADEO)
		{
			item.CNOJEBGJKCK();
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		HILCJOFGADC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reset");
		JMANIGDOEOI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TalentInfo");
		ABKNIKHNNDM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrencyList");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		OMFMGBIJFIM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnClose");
		IOEGJBHDJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTitle");
		ODDKEKFADEO = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpList");
		LIOMLJNEDBP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Viewport");
	}

	[CompilerGenerated]
	private void NONLCFNILFN(GameObject PJIBLJBPEAO)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ <= -81)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public void MPPHOPHJMEN(Transform NMHIDLMLBHE)
	{
		if (NMHIDLMLBHE == null)
		{
			return;
		}
		RectTransform content = ODDKEKFADEO.content;
		RectTransform viewport = ODDKEKFADEO.viewport;
		if (content == null || viewport == null)
		{
			return;
		}
		float num = content.rect.width - viewport.rect.width;
		if (!(num <= 0f))
		{
			RectTransform rectTransform = NMHIDLMLBHE as RectTransform;
			float gMOBBPEAJFL = Mathf.Clamp01((content.InverseTransformPoint(NMHIDLMLBHE.position).x - ((rectTransform != null) ? (rectTransform.rect.width * 0.5f) : 0f) - content.rect.xMin - 250f) / num);
			if (MCJMOEFJBAL != null)
			{
				FLDPHCBCHLC.ANGLPNEHDMB(MCJMOEFJBAL);
			}
			MCJMOEFJBAL = FLDPHCBCHLC.HDHFAJCHJHK(() => ODDKEKFADEO.horizontalNormalizedPosition, (float MDLJCPCEJCM) =>
			{
				ODDKEKFADEO.horizontalNormalizedPosition = MDLJCPCEJCM;
			}, gMOBBPEAJFL, 0.5f);
		}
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

	protected override void FAGHHFMMNLH()
	{
		LPGHFMPMJME = false;
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ABKNIKHNNDM.usePool = false;
		FAALMOIFKAC.usePool = false;
		APPPNMOIMFH = new ACOFFKBMENI(JMANIGDOEOI.GHHMGPGKEBD());
		JMANIGDOEOI.KJKHOEOBEPE(JLDANEKNAAH: false);
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = (GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(HILCJOFGADC).onClick = GAEDOLCOOKD;
		MHCKECCEIAH.DCCGIKDBLPO(OMFMGBIJFIM).onClick = (GameObject PJIBLJBPEAO) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ <= -81)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Read out of bounds.*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(LIOMLJNEDBP).onClick = (GameObject PJIBLJBPEAO) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ <= -81)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Read out of bounds.*/;
		};
		Singleton<MessageSystemEx>.Instance.AddListener(43006u, BOOFDLBIJJB);
		Singleton<MessageSystemEx>.Instance.AddListener(43003u, MLKHMIDPGEH);
		PJLPDFNKBCC();
		FKAJJKBJJJA();
		HILCJOFGADC.KJKHOEOBEPE(Singleton<MHJIIPMGNOD>.Instance.IBGHGNDLIEE.Count > 0);
		Singleton<MHJIIPMGNOD>.Instance.FMAMLBCNBHD(IOEGJBHDJDP);
	}

	public void FKAJJKBJJJA()
	{
		FEBCHNAHEFO.Clear();
		uint num = Singleton<MHJIIPMGNOD>.Instance.BNODLDNNBII();
		for (uint num2 = 1u; num2 <= num; num2++)
		{
			FMDLLPKKJGE fMDLLPKKJGE = new FMDLLPKKJGE(FAALMOIFKAC.GHHMGPGKEBD());
			fMDLLPKKJGE.CLNIGILPMMN(num2);
			FEBCHNAHEFO.Add(fMDLLPKKJGE);
		}
	}

	private void BOOFDLBIJJB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KOLOKCHMKFK();
		APPPNMOIMFH.BFGDLCJNHGK();
		HILCJOFGADC.KJKHOEOBEPE(Singleton<MHJIIPMGNOD>.Instance.IBGHGNDLIEE.Count > 0);
	}
}
