using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JNFGFHPOMGO : PFEJOJFDBCN
{
	public void IMNLGCMEAHI(Vector2 HIBJHKBGELE)
	{
		PMJCJGMFHCL.anchoredPosition = HIBJHKBGELE;
	}

	public JNFGFHPOMGO(Transform IIOABMACGMK)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ != 72)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	protected override void LPGHBBNLIFA(Transform IIOABMACGMK)
	{
		LuaBindingNew component = IIOABMACGMK.GetComponent<LuaBindingNew>();
		HKNPMDEDDLE = component.JOKJKBCBJAG("mImg_Map") as Image;
		PMJCJGMFHCL = HKNPMDEDDLE.rectTransform;
		KNPCIPHIPDC = PMJCJGMFHCL.parent.GetComponent<RectTransform>();
		DGENHKHIEHF = KNPCIPHIPDC.rect.height / 2f;
		LCHOENIKHEN = KNPCIPHIPDC.rect.width / 2f;
		for (int i = 0; i < 3; i++)
		{
			int num = i + 1;
			KPBKPHPHIBG[i] = component.JOKJKBCBJAG("mTrans_MapIcon" + num) as RectTransform;
		}
		LMOBBPMHMOF = component.JOKJKBCBJAG("mScrollRectEx_Map") as ScrollRectEx;
		KMPLBMFBKNC = component.JOKJKBCBJAG("mSlider_MapSlider") as Slider;
		BEOFGPMIFGN(component);
	}
}
