using UnityEngine;
using XLua.LuaUiBind;

public class IHNCNPHENED : AKKFPAFPIJA
{
	public ScrollListChild BCOHOPEGAKM;

	public VirtualListEx OMJDIKADBPJ;

	public RectTransform ALFLNHEGBMC;

	public RectTransform FDDNCLDHFOF;

	public RectTransform BGFKIFNHJMK;

	public unsafe IHNCNPHENED()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		*(_003F*)(nint)/*Error near IL_0004: Stack underflow*/ = /*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		if (JFECKPKINIC.DEEGNNPPAOH<LuaBindingNew>("mBind_Interactive", out var LFMBGFBHEBI))
		{
			LFMBGFBHEBI.DEEGNNPPAOH<ScrollListChild>("mTran_InteractiveItemRoot", out BCOHOPEGAKM);
			LFMBGFBHEBI.DEEGNNPPAOH<VirtualListEx>("mVir_InteractiveUI", out OMJDIKADBPJ);
			LFMBGFBHEBI.DEEGNNPPAOH<RectTransform>("mTran_Deco", out BGFKIFNHJMK, GFNKLLBLKLK: false);
			ALFLNHEGBMC = OMJDIKADBPJ.GetComponent<RectTransform>();
			FDDNCLDHFOF = ALFLNHEGBMC.parent.GetComponent<RectTransform>();
			CanvasGroup component = LFMBGFBHEBI.GetComponent<CanvasGroup>();
			if ((bool)component && !LBKIEKEGODH.KAKGOBDGHCI())
			{
				component.blocksRaycasts = false;
			}
		}
	}
}
