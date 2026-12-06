using UnityEngine;
using XLua.LuaUiBind;

public class BELFKNBHMHP : AKKFPAFPIJA
{
	private ScrollListChild AHJJMJLEMJG;

	private ScrollListChild PCDAIMOCMBM;

	private Animator NLAJILMNEII;

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		if (JFECKPKINIC.DEEGNNPPAOH<LuaBindingNew>("mBind_Keys", out var LFMBGFBHEBI))
		{
			LFMBGFBHEBI.DEEGNNPPAOH<ScrollListChild>("Child_Tip", out AHJJMJLEMJG);
			LFMBGFBHEBI.DEEGNNPPAOH<ScrollListChild>("Child_Key", out PCDAIMOCMBM);
			LFMBGFBHEBI.DEEGNNPPAOH<Animator>("mAni_OpKey", out NLAJILMNEII);
			NLAJILMNEII.keepAnimatorControllerStateOnDisable = true;
		}
	}

	public void BJDIGEOKOCK()
	{
		PCDAIMOCMBM.PNIJEOPHBEE();
	}

	public IEMHJGOECGE MBFGPHIKIDG()
	{
		return new IEMHJGOECGE(AHJJMJLEMJG.JBJILGPFMHJ());
	}

	public void LFLLPKCNLAM(bool IDJOLHPECMD)
	{
		NLAJILMNEII.SetBool("Open", IDJOLHPECMD);
	}

	public IEMHJGOECGE AGNLCPMJJAG()
	{
		return new IEMHJGOECGE(PCDAIMOCMBM.JBJILGPFMHJ());
	}

	public unsafe BELFKNBHMHP()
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
