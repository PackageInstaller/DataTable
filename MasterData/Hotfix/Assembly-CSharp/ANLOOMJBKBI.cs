using DarKov.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ANLOOMJBKBI : AKKFPAFPIJA
{
	public DarkovJoystick DFCCINBCMGC;

	public GFButton JELJKDNDLCI;

	public RectTransform ENOCCJNCOLM;

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JFECKPKINIC.DEEGNNPPAOH<DarkovJoystick>("mStick_CameraMove", out DFCCINBCMGC);
		JFECKPKINIC.DEEGNNPPAOH<GFButton>("mBtn_AimDirection", out JELJKDNDLCI);
		JELJKDNDLCI.GetComponent<LuaBindingNew>().DEEGNNPPAOH<RectTransform>("mTrans_Dot", out ENOCCJNCOLM);
		JELJKDNDLCI.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public unsafe ANLOOMJBKBI()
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
}
