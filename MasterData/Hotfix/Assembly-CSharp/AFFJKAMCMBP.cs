using UnityEngine;
using XLua.LuaUiBind;

public class AFFJKAMCMBP : AKKFPAFPIJA
{
	private ScrollListChild DELCODHLKME;

	private Transform CJOAOFIMDFP;

	private Animator IIELBLPBLKC;

	public unsafe AFFJKAMCMBP()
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
		JFECKPKINIC.DEEGNNPPAOH<ScrollListChild>("mChild_HealthWarn", out DELCODHLKME);
	}

	public bool IFBPOELPLMI()
	{
		return CJOAOFIMDFP?.gameObject.activeSelf ?? false;
	}

	public void GNNCIJMMCPK()
	{
		DELCODHLKME?.PNIJEOPHBEE();
		CJOAOFIMDFP = null;
	}

	public void EHMDJBPDNHP(string MGECHKNIMJO)
	{
		IIELBLPBLKC?.ResetTrigger(MGECHKNIMJO);
	}

	public void BECGLGNGOJH()
	{
		if (DELCODHLKME == null)
		{
			return;
		}
		CJOAOFIMDFP = DELCODHLKME.JBJILGPFMHJ();
		if (!(CJOAOFIMDFP == null))
		{
			CJOAOFIMDFP.KJKHOEOBEPE(JLDANEKNAAH: false);
			LuaBindingNew component = CJOAOFIMDFP.GetComponent<LuaBindingNew>();
			if (!(component == null))
			{
				component.DEEGNNPPAOH<Animator>("mAni_Root", out IIELBLPBLKC);
			}
		}
	}

	public void JHKBBAOEMDB(bool ECACABAAFDJ)
	{
		CJOAOFIMDFP.KJKHOEOBEPE(ECACABAAFDJ);
	}

	public void CIAEDPEJOJI(string MGECHKNIMJO)
	{
		IIELBLPBLKC?.SetTrigger(MGECHKNIMJO);
	}
}
