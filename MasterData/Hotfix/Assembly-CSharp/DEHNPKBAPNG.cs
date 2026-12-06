using UnityEngine;
using XLua.LuaUiBind;

public abstract class DEHNPKBAPNG
{
	protected GameObject MPKNKOHEBDC;

	public abstract void OOBMAFNFHCM();

	public virtual void BNMIMODLHDJ()
	{
		MPKNKOHEBDC.SetActive(value: false);
	}

	protected DEHNPKBAPNG()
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

	public abstract void LPGHBBNLIFA();

	public virtual void FJCKNDEFDKB()
	{
		MPKNKOHEBDC.SetActive(value: true);
	}

	protected abstract void DAANJMFDOFA(LuaBindingNew NFOHEPHCHGM);

	public void LHAAHEHOKFO(Transform LHKIBIICEFP)
	{
		MPKNKOHEBDC = LHKIBIICEFP.gameObject;
		LuaBindingNew component = LHKIBIICEFP.GetComponent<LuaBindingNew>();
		if (component != null)
		{
			DAANJMFDOFA(component);
		}
	}
}
