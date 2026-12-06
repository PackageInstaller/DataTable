using UnityEngine;
using XLua.LuaUiBind;

public class IACBOBIJKPN : AKKFPAFPIJA
{
	private ScrollListChild KJNPMNNKNJC;

	private Transform IKKGJDCELLN;

	private NIIIFPNDDEN FMBOKMKALAB;

	public NIIIFPNDDEN CHAOAALIING()
	{
		if (FMBOKMKALAB != null)
		{
			return FMBOKMKALAB;
		}
		if (KJNPMNNKNJC == null)
		{
			Debug.LogError("[DarkovUIComp_MainMap] BtnMap ScrollListChild binding is missing.");
			return null;
		}
		IKKGJDCELLN = KJNPMNNKNJC.JBJILGPFMHJ();
		FMBOKMKALAB = ((IKKGJDCELLN != null) ? new NIIIFPNDDEN(IKKGJDCELLN) : null);
		return FMBOKMKALAB;
	}

	public unsafe IACBOBIJKPN()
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

	public void KDPFGIFNPAC()
	{
		FMBOKMKALAB = null;
		IKKGJDCELLN = null;
		KJNPMNNKNJC?.PNIJEOPHBEE();
	}

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JFECKPKINIC.DEEGNNPPAOH<ScrollListChild>("mScrollListChild_BtnMap", out KJNPMNNKNJC);
	}
}
