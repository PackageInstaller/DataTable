using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FEACHEGDOPE : IDFDOGBMKJG
{
	public override bool OEMJMBAPGAO()
	{
		if (PJEMKGCDFIG())
		{
			return true;
		}
		int childCount = MDOEPDEILIN.mScrollListChild.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			LuaBindingNew component = MDOEPDEILIN.mScrollListChild.transform.GetChild(i).GetComponent<LuaBindingNew>();
			if (!(component == null))
			{
				if (component.firstSelect != null && component.firstSelect.navigation.mode != Navigation.Mode.None && component.firstSelect.BAJNGKONOKI())
				{
					HPLJKFPDDLE(component.firstSelect);
					break;
				}
				HIDInputBindPage component2 = component.GetComponent<HIDInputBindPage>();
				if ((bool)component2 && component2.BAJNGKONOKI())
				{
					HPLJKFPDDLE(component2);
					break;
				}
				Selectable componentInChildren = component.GetComponentInChildren<Selectable>();
				if ((bool)componentInChildren && componentInChildren.BAJNGKONOKI())
				{
					HPLJKFPDDLE(componentInChildren);
					break;
				}
			}
		}
		return ICOGGLOKGGK() != null;
	}

	protected override void FAGHHFMMNLH(bool ADONHAJJFOE = false)
	{
		if (MDOEPDEILIN.mScrollListChild == null)
		{
			MDOEPDEILIN.mScrollListChild = BHHDFGNPJGE.gameObject.GetComponent<ScrollListChild>();
		}
	}

	public override void BPJPIHBMKKP(Transform CKFNLEDBAAG, bool MJCHDMEICGH = false)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)((double[])/*Error near IL_0006: Stack underflow*/)[(short)/*Error near IL_0005: Stack underflow*/] != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ >= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public override bool MNCIHCNFOFJ()
	{
		for (int num = MDOEPDEILIN.mScrollListChild.transform.childCount - 1; num >= 0; num--)
		{
			LuaBindingNew component = MDOEPDEILIN.mScrollListChild.transform.GetChild(num).GetComponent<LuaBindingNew>();
			if (!(component == null))
			{
				if (component.firstSelect != null && component.firstSelect.navigation.mode != Navigation.Mode.None && component.firstSelect.BAJNGKONOKI())
				{
					HPLJKFPDDLE(component.firstSelect);
					break;
				}
				HIDInputBindPage component2 = component.GetComponent<HIDInputBindPage>();
				if ((bool)component2 && component2.BAJNGKONOKI())
				{
					HPLJKFPDDLE(component2);
					break;
				}
				Selectable componentInChildren = component.GetComponentInChildren<Selectable>();
				if ((bool)componentInChildren && componentInChildren.BAJNGKONOKI())
				{
					HPLJKFPDDLE(componentInChildren);
					break;
				}
			}
		}
		return ICOGGLOKGGK() != null;
	}

	public override EAHFCLCHNPL.PDGBGJBODJB IBAJPAAAHLK()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
