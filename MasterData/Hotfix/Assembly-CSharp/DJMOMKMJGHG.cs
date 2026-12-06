using UnityEngine;
using UnityEngine.UI;

public class DJMOMKMJGHG : IDFDOGBMKJG
{
	public override bool OEMJMBAPGAO()
	{
		if (PJEMKGCDFIG())
		{
			return true;
		}
		if (MDOEPDEILIN.firstSelect != null && MDOEPDEILIN.firstSelect.IsActive())
		{
			bool flag = true;
			Selectable firstSelect;
			if ((object)(firstSelect = MDOEPDEILIN.firstSelect) != null && !firstSelect.interactable && !MJODOEDNLPK)
			{
				flag = false;
			}
			if (flag)
			{
				HIDInputBindPage component = MDOEPDEILIN.firstSelect.GetComponent<HIDInputBindPage>();
				if (component != null && component.BAJNGKONOKI())
				{
					HPLJKFPDDLE(component);
					return true;
				}
				HPLJKFPDDLE(MDOEPDEILIN.firstSelect);
				return true;
			}
		}
		if (MDOEPDEILIN.autoFindFirst)
		{
			return base.OEMJMBAPGAO();
		}
		return false;
	}

	public override EAHFCLCHNPL.PDGBGJBODJB IBAJPAAAHLK()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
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
}
