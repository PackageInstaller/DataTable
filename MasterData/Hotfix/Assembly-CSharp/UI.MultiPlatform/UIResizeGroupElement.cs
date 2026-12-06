using System;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;

namespace UI.MultiPlatform;

[Serializable]
public class UIResizeGroupElement
{
	private enum CFCJAHKFKOF
	{
		Padding,
		Space
	}

	[SerializeField]
	public LayoutGroup LayoutGroup;

	[HideInInspector]
	public LayoutGroupCopy MobileLayoutGroupCopy;

	[HideInInspector]
	public LayoutGroupCopy PCLayoutGroupCopy;

	[HideInInspector]
	public LayoutGroupCopy SwitchLayoutGroupCopy;

	[HideInInspector]
	public LayoutGroupCopy PSLayoutGroupCopy;

	[SerializeField]
	private CFCJAHKFKOF fieldType;

	[SerializeField]
	private RectOffset MobilePadding;

	[SerializeField]
	private RectOffset PCPadding;

	[SerializeField]
	private RectOffset SwitchPadding;

	[SerializeField]
	private RectOffset PSPadding;

	[SerializeField]
	private Vector2 MobileSpacingV2;

	[SerializeField]
	private Vector2 PCSpacingV2;

	[SerializeField]
	private Vector2 SwitchSpacingV2;

	[SerializeField]
	private Vector2 PSSpacingV2;

	[SerializeField]
	private float MobileSpacingF;

	[SerializeField]
	private float PCSpacingF;

	[SerializeField]
	private float SwitchSpacingF;

	[SerializeField]
	private float PSSpacingF;

	private void AHPPCKAIMPI(ref LayoutGroupCopy AHBIMGPANJI, float BAFLKFCHFBB, Vector2 GJGACGFIFFD, RectOffset LIAJHOKAFPH)
	{
		AHBIMGPANJI.spacingF = BAFLKFCHFBB;
		AHBIMGPANJI.spacingV2 = GJGACGFIFFD;
		AHBIMGPANJI.padding = LIAJHOKAFPH;
	}

	public void KKENAPOMOJG()
	{
		switch (fieldType)
		{
		case CFCJAHKFKOF.Padding:
			MobilePadding = MobileLayoutGroupCopy.padding;
			PCPadding = PCLayoutGroupCopy.padding;
			SwitchPadding = SwitchLayoutGroupCopy.padding;
			PSPadding = PSLayoutGroupCopy.padding;
			break;
		case CFCJAHKFKOF.Space:
			if (LayoutGroup is HorizontalOrVerticalLayoutGroup)
			{
				MobileSpacingF = MobileLayoutGroupCopy.spacingF;
				PCSpacingF = PCLayoutGroupCopy.spacingF;
				SwitchSpacingF = SwitchLayoutGroupCopy.spacingF;
				PSSpacingF = PSLayoutGroupCopy.spacingF;
			}
			else
			{
				MobileSpacingV2 = MobileLayoutGroupCopy.spacingV2;
				PCSpacingV2 = PCLayoutGroupCopy.spacingV2;
				SwitchSpacingV2 = SwitchLayoutGroupCopy.spacingV2;
				PSSpacingV2 = PSLayoutGroupCopy.spacingV2;
			}
			break;
		}
	}

	public void BOJPBFOANGP()
	{
		AHPPCKAIMPI(ref SwitchLayoutGroupCopy, SwitchSpacingF, SwitchSpacingV2, SwitchPadding);
	}

	public void GGKJCGLJEKO(JNPNBDMGFKB.JEJPLLIPMBJ NNFMDDGKCDD)
	{
		JFHDBHCDIMH(BILDNKGENJJ(NNFMDDGKCDD));
	}

	private void NKGPJCBPHDO()
	{
		PSLayoutGroupCopy = (SwitchLayoutGroupCopy = (PCLayoutGroupCopy = (MobileLayoutGroupCopy = OMMDANAEBJF())));
	}

	public void COEJECJKNAH()
	{
		AHPPCKAIMPI(ref PSLayoutGroupCopy, PSSpacingF, PSSpacingV2, PSPadding);
	}

	public UIResizeGroupElement()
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

	private LayoutGroupCopy OMMDANAEBJF()
	{
		LayoutGroupCopy result = default;
		if (null == LayoutGroup)
		{
			return result;
		}
		result.padding = LayoutGroup.padding;
		if (LayoutGroup is HorizontalOrVerticalLayoutGroup horizontalOrVerticalLayoutGroup)
		{
			result.spacingF = horizontalOrVerticalLayoutGroup.spacing;
		}
		else if (LayoutGroup is GridLayoutGroup gridLayoutGroup)
		{
			result.spacingV2 = gridLayoutGroup.spacing;
		}
		return result;
	}

	public void AJNFBCMIMOE()
	{
		AHPPCKAIMPI(ref PCLayoutGroupCopy, PCSpacingF, PCSpacingV2, PCPadding);
	}

	private LayoutGroupCopy BILDNKGENJJ(JNPNBDMGFKB.JEJPLLIPMBJ NNFMDDGKCDD)
	{
		return NNFMDDGKCDD switch
		{
			JNPNBDMGFKB.JEJPLLIPMBJ.Mobile => MobileLayoutGroupCopy, 
			JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation => PCLayoutGroupCopy, 
			JNPNBDMGFKB.JEJPLLIPMBJ.NintendoSwitch => SwitchLayoutGroupCopy, 
			JNPNBDMGFKB.JEJPLLIPMBJ.PC => PCLayoutGroupCopy, 
			_ => PCLayoutGroupCopy, 
		};
	}

	private bool LMMDGDKKIMD()
	{
		if (null != LayoutGroup)
		{
			return LayoutGroup is HorizontalOrVerticalLayoutGroup;
		}
		return false;
	}

	public void IIENAPKCKBN()
	{
		AHPPCKAIMPI(ref MobileLayoutGroupCopy, MobileSpacingF, MobileSpacingV2, MobilePadding);
	}

	private void JFHDBHCDIMH(LayoutGroupCopy EHBNHFPIOKD)
	{
		if (LayoutGroup == null)
		{
			LoggerHelper.Error("Element is null!");
			return;
		}
		switch (fieldType)
		{
		case CFCJAHKFKOF.Padding:
			LayoutGroup.padding = EHBNHFPIOKD.padding;
			break;
		case CFCJAHKFKOF.Space:
			if (LayoutGroup is HorizontalOrVerticalLayoutGroup horizontalOrVerticalLayoutGroup)
			{
				horizontalOrVerticalLayoutGroup.spacing = EHBNHFPIOKD.spacingF;
			}
			else if (LayoutGroup is GridLayoutGroup gridLayoutGroup)
			{
				gridLayoutGroup.spacing = EHBNHFPIOKD.spacingV2;
			}
			break;
		}
	}
}
