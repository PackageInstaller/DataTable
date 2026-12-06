using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MHIKHJDDFOL
{
	private Text PMHGEHOLCIL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform JLANDIPLNBF;

	private RectTransform JOEMFPHKKCB;

	private RectTransform IIFEABDNMHO;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mText_Info");
		JOEMFPHKKCB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCheck");
		IIFEABDNMHO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNormal");
	}

	public void PKBKGFGNFBL(MHJIIPMGNOD.OIFKBPHABII FJPEDDJOIPP)
	{
		if (PMHGEHOLCIL != null)
		{
			PMHGEHOLCIL.text = FJPEDDJOIPP.CKDEHPPKOEB ?? "";
		}
		JOEMFPHKKCB.KJKHOEOBEPE(FJPEDDJOIPP.PIOLGGEOKDC);
		IIFEABDNMHO.KJKHOEOBEPE(!FJPEDDJOIPP.PIOLGGEOKDC);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	public MHIKHJDDFOL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		if (JLANDIPLNBF != null)
		{
			PMHGEHOLCIL = JLANDIPLNBF.GetComponentInChildren<Text>();
		}
	}
}
