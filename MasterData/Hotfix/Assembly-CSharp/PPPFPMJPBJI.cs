using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PPPFPMJPBJI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class APOPIEBBIBH
	{
		public uint GLMHFKJLMDP;

		public uint EICKOKPLAJM;

		public APOPIEBBIBH()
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

	private const int DEEPOIDODDE = 0;

	private const int LEFOBNCPDPA = 3;

	private uint GLMHFKJLMDP;

	private uint EICKOKPLAJM;

	private readonly List<DBGKFOIHOJC> IDMLJNMEPPP = new List<DBGKFOIHOJC>();

	private AJKNCHEJGEA BKJKKNIEOOM;

	private LuaBindingNew EBPOFLJGDIC;

	private Button MDOKDHOMPNJ;

	private Button GDAFPBPJKPG;

	private ScrollListChild FAALMOIFKAC;

	[CompilerGenerated]
	private void HDKOFHOGDBM(GameObject BPHHALPPCME)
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

	private void IBLBBAHODOB(RectTransform OMFGIGNKLFL)
	{
		for (int i = 0; i < IDMLJNMEPPP.Count; i++)
		{
			RectTransform rectTransform = IDMLJNMEPPP.get_Item(i)?.IIOABMACGMK as RectTransform;
			if (rectTransform != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(OMFGIGNKLFL);
		Canvas.ForceUpdateCanvases();
	}

	private static void NEIJKHHGLEM(RectTransform AHKOKMMOBLO, ScrollRect DGDEAALIDFK, RectTransform OMFGIGNKLFL)
	{
		RectTransform rectTransform = ((DGDEAALIDFK.viewport != null) ? DGDEAALIDFK.viewport : (DGDEAALIDFK.transform as RectTransform));
		if (!(rectTransform == null))
		{
			Vector3 position = AHKOKMMOBLO.TransformPoint(new Vector3(AHKOKMMOBLO.rect.xMin, AHKOKMMOBLO.rect.yMax, 0f));
			float num = rectTransform.rect.yMax - rectTransform.InverseTransformPoint(position).y;
			float max = Mathf.Max(0f, OMFGIGNKLFL.rect.height - rectTransform.rect.height);
			Vector2 anchoredPosition = OMFGIGNKLFL.anchoredPosition;
			anchoredPosition.y = Mathf.Clamp(anchoredPosition.y + num, 0f, max);
			OMFGIGNKLFL.anchoredPosition = anchoredPosition;
			DGDEAALIDFK.StopMovement();
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	[CompilerGenerated]
	private void HBILOHMAPBG(GameObject BPHHALPPCME)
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

	private void EKIFFOHJCLB()
	{
		if (!(FAALMOIFKAC == null))
		{
			for (uint num = 0u; num <= 3; num++)
			{
				DBGKFOIHOJC dBGKFOIHOJC = new DBGKFOIHOJC(FAALMOIFKAC.GHHMGPGKEBD());
				dBGKFOIHOJC.PKBKGFGNFBL(num, GLMHFKJLMDP);
				dBGKFOIHOJC.AGHHMENBCAK(IDJOLHPECMD: true);
				IDMLJNMEPPP.Add(dBGKFOIHOJC);
			}
		}
	}

	private uint OJHENEBHHBO()
	{
		uint num = EICKOKPLAJM;
		if (num != 0 && Singleton<MHJIIPMGNOD>.Instance != null && Singleton<MHJIIPMGNOD>.Instance.OIDHIDBPFNI(num))
		{
			num = 0u;
		}
		if (num == 0)
		{
			num = MHJIIPMGNOD.JCNKCJOKEDO(GLMHFKJLMDP);
		}
		if (num == 0)
		{
			return 0u;
		}
		uint num2 = LKPKEOCIFAI.JIAIFKPNJCI.GetDataById(num, ignoreEmpty: true)?.BMEIDPOBFAE ?? 0;
		if (num2 < 0)
		{
			return 0u;
		}
		if (num2 > 3)
		{
			return 3u;
		}
		return num2;
	}

	public PPPFPMJPBJI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is APOPIEBBIBH aPOPIEBBIBH)
		{
			GLMHFKJLMDP = aPOPIEBBIBH.GLMHFKJLMDP;
			EICKOKPLAJM = aPOPIEBBIBH.EICKOKPLAJM;
		}
	}

	private void NPGAKKIHPBB()
	{
		if (FAALMOIFKAC == null || IDMLJNMEPPP.Count == 0)
		{
			return;
		}
		int num = (int)OJHENEBHHBO();
		if (num < 0 || num >= IDMLJNMEPPP.Count)
		{
			return;
		}
		DBGKFOIHOJC dBGKFOIHOJC = IDMLJNMEPPP.get_Item(num);
		if (dBGKFOIHOJC?.IIOABMACGMK == null)
		{
			return;
		}
		ScrollRect componentInParent = FAALMOIFKAC.GetComponentInParent<ScrollRect>();
		RectTransform rectTransform = FAALMOIFKAC.transform as RectTransform;
		if (!(componentInParent == null) && !(rectTransform == null))
		{
			RectTransform rectTransform2 = dBGKFOIHOJC.IIOABMACGMK as RectTransform;
			if (!(rectTransform2 == null))
			{
				IBLBBAHODOB(rectTransform);
				NEIJKHHGLEM(rectTransform2, componentInParent, rectTransform);
			}
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
		EKIFFOHJCLB();
		BKJKKNIEOOM?.OFCHJEBIIKP();
		BKJKKNIEOOM = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPHHALPPCME) =>
		{
			NPGAKKIHPBB();
		});
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		BKJKKNIEOOM?.OFCHJEBIIKP();
		BKJKKNIEOOM = null;
		for (int i = 0; i < IDMLJNMEPPP.Count; i++)
		{
			IDMLJNMEPPP.get_Item(i)?.MHEEICBDOEE();
		}
		IDMLJNMEPPP.Clear();
	}

	private void DLOFEACKEEJ()
	{
		if (GDAFPBPJKPG != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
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
		}
		if (!(MDOKDHOMPNJ != null))
		{
			return;
		}
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = (GameObject BPHHALPPCME) =>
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
	}

	[CompilerGenerated]
	private void NPAENCKBFOE(object BPHHALPPCME)
	{
		NPGAKKIHPBB();
	}
}
