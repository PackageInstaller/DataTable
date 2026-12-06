using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

internal sealed class BBOKHMEGKBM
{
	private readonly Transform BDPENFDOCPE;

	private readonly Text CANLNAKPCAN;

	private readonly Text CDIDOLGIGED;

	private readonly RectTransform FLCJOFPNAEN;

	private readonly RectTransform LMANJJDFNHP;

	public BBOKHMEGKBM(Transform IIHMKDNGOAA)
	{
		BDPENFDOCPE = IIHMKDNGOAA;
		LuaBindingNew luaBindingNew = ((IIHMKDNGOAA != null) ? IIHMKDNGOAA.GetComponent<LuaBindingNew>() : null);
		if (!(luaBindingNew == null))
		{
			CANLNAKPCAN = luaBindingNew.GMBACJEEACH<Text>("mText_Name");
			CDIDOLGIGED = luaBindingNew.GMBACJEEACH<Text>("mText_Num");
			FLCJOFPNAEN = luaBindingNew.GMBACJEEACH<RectTransform>("mTrans_NumRight");
			LMANJJDFNHP = luaBindingNew.GMBACJEEACH<RectTransform>("mTrans_Arrow");
		}
	}

	public void PKBKGFGNFBL(GDFLOOPKHLF IJGCFGNDKJK)
	{
		CANLNAKPCAN?.IADCEMBKBHK(IJGCFGNDKJK.MOLMKCBPIAH);
		CDIDOLGIGED?.IADCEMBKBHK(IJGCFGNDKJK.DNKINNAGKKE);
		RectTransform fLCJOFPNAEN = FLCJOFPNAEN;
		if ((object)fLCJOFPNAEN != null)
		{
			fLCJOFPNAEN.parent.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		RectTransform lMANJJDFNHP = LMANJJDFNHP;
		if ((object)lMANJJDFNHP != null)
		{
			lMANJJDFNHP.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		Transform bDPENFDOCPE = BDPENFDOCPE;
		if ((object)bDPENFDOCPE != null)
		{
			bDPENFDOCPE.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}
}
