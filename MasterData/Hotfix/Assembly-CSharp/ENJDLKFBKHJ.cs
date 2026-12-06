using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ENJDLKFBKHJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public sealed class OFBNOEIAJAK
	{
		public Action IMHPMIHPAMJ;

		public bool KHKAGBJFIKD;

		public OFBNOEIAJAK()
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

	private Action FPOABALLKKP;

	private bool FKAGFHECEDG;

	private bool FBAEKEBHDEF;

	private List<NCCGPPLPPEK> PJKEICHOFFL = new List<NCCGPPLPPEK>();

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FAALMOIFKAC;

	private GFButton PGPGDMDFONA;

	private RectTransform NGDHONJOAAM;

	private Button HLBCLDBCECP;

	private Button MPKOHBAKKFK;

	private RectTransform HCLKAEMHKOC;

	private void BELMFFBCGBO(GameObject PJIBLJBPEAO)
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

	private void BLNADMDHGNK()
	{
		foreach (NCCGPPLPPEK item in PJKEICHOFFL)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		List<KJFMPCDFPCC> list = Singleton<MHJIIPMGNOD>.Instance.EDNNJBFJNFH();
		for (int i = 0; i < list.Count; i++)
		{
			NCCGPPLPPEK nCCGPPLPPEK;
			if (i < PJKEICHOFFL.Count)
			{
				nCCGPPLPPEK = PJKEICHOFFL.get_Item(i);
			}
			else
			{
				nCCGPPLPPEK = new NCCGPPLPPEK(FAALMOIFKAC.GHHMGPGKEBD());
				PJKEICHOFFL.Add(nCCGPPLPPEK);
			}
			nCCGPPLPPEK.PKBKGFGNFBL(list.get_Item(i));
			nCCGPPLPPEK.AGHHMENBCAK(IDJOLHPECMD: true);
		}
		OEHGHIGLEBC();
		HCLKAEMHKOC.KJKHOEOBEPE(!FKAGFHECEDG);
		HLBCLDBCECP.transform.parent.KJKHOEOBEPE(!FKAGFHECEDG);
		UITemplate componentInChildren = MPKOHBAKKFK.GetComponentInChildren<UITemplate>(includeInactive: true);
		if (componentInChildren != null)
		{
			componentInChildren.Texts[0].text = (FKAGFHECEDG ? HOMJKCMHFCE.OEFJKLGKDEC(2020110) : HOMJKCMHFCE.OEFJKLGKDEC(2020116));
		}
	}

	private void CCPGOCFMCMO(GameObject PJIBLJBPEAO)
	{
		LGPNPBLFMBI();
		OBBAHOMKLNP();
		FPOABALLKKP?.Invoke();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MFMOAHHGMPM();
		BLNADMDHGNK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		PGPGDMDFONA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Hint");
		NGDHONJOAAM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgSelet");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		MPKOHBAKKFK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Go");
		HCLKAEMHKOC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHint");
	}

	private void MFMOAHHGMPM()
	{
		HLBCLDBCECP.HNHNMLLJGOI(BELMFFBCGBO);
		MPKOHBAKKFK.HNHNMLLJGOI(CCPGOCFMCMO);
		PGPGDMDFONA.HNHNMLLJGOI(JKHFFKLLIMA);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	public ENJDLKFBKHJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is OFBNOEIAJAK oFBNOEIAJAK)
		{
			FPOABALLKKP = oFBNOEIAJAK.IMHPMIHPAMJ;
			FKAGFHECEDG = oFBNOEIAJAK.KHKAGBJFIKD;
		}
		else
		{
			FPOABALLKKP = BLBAOLKJKLI.CEGOMBCLFEM as Action;
		}
		FBAEKEBHDEF = false;
	}

	private void LGPNPBLFMBI()
	{
		if (FBAEKEBHDEF)
		{
			Singleton<MHJIIPMGNOD>.Instance.JDIDJGGLFBO();
		}
	}

	private void OEHGHIGLEBC()
	{
		NGDHONJOAAM.KJKHOEOBEPE(FBAEKEBHDEF);
	}

	private void JKHFFKLLIMA(GameObject PJIBLJBPEAO)
	{
		FBAEKEBHDEF = !FBAEKEBHDEF;
		OEHGHIGLEBC();
	}
}
