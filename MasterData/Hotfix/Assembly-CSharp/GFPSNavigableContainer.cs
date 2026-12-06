using System;
using UnityEngine;

[Serializable]
public class GFPSNavigableContainer : NavigableGridBase
{
	public RectTransform content;

	public override void EBIKHOOHOCH(bool EECHJBEKAJE = true)
	{
	}

	public override bool NDHADJJPAMN(int JINOKPDFADM, int HIHDCPBDGDB)
	{
		OEMJMBAPGAO();
		return false;
	}

	public override bool OGELFBACAHG(Vector3 MJKKFAGFKPA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public GFPSNavigableContainer()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public override bool KKGPDBBDFIO()
	{
		return activeMode == NavigableGridActiveMode.Append;
	}

	public override void HPLJKFPDDLE(object OIAPNLFMIFI, bool MJCHDMEICGH = false)
	{
	}

	public override bool OEMJMBAPGAO()
	{
		if (content == null)
		{
			content = transform as RectTransform;
		}
		if (content == null)
		{
			return false;
		}
		for (int i = 0; i < content.childCount; i++)
		{
			Transform child = content.GetChild(i);
			if (child.gameObject.activeInHierarchy)
			{
				NavigableGridBase componentInChildren = child.gameObject.GetComponentInChildren<NavigableGridBase>();
				if ((bool)componentInChildren && componentInChildren.MMEBGEMEKAN() && !componentInChildren.InUse)
				{
					GamepadInputModule.current.BBEDDCDELON(componentInChildren);
					return true;
				}
			}
		}
		GamepadInputModule.current.GPIGJBAODPG(this);
		return false;
	}
}
