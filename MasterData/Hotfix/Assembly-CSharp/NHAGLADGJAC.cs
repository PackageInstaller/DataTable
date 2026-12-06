using System.Runtime.CompilerServices;
using UnityEngine;
using XLua.LuaUiBind;

public abstract class NHAGLADGJAC
{
	[CompilerGenerated]
	private Transform EIJPCJIILFC__BackingField;

	[CompilerGenerated]
	private LuaBindingNew HHFHANFJKHP__BackingField;

	[CompilerGenerated]
	private PBCFAPHFBNK HGMDICBGEGP__BackingField;

	protected Transform MEEDMDMIPFM
	{
		[CompilerGenerated]
		get
		{
			return EIJPCJIILFC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EIJPCJIILFC__BackingField = value;
		}
	}

	protected LuaBindingNew IACIIGHNBGN
	{
		[CompilerGenerated]
		get
		{
			return HHFHANFJKHP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HHFHANFJKHP__BackingField = value;
		}
	}

	protected PBCFAPHFBNK IMGJCKONECM
	{
		[CompilerGenerated]
		get
		{
			return HGMDICBGEGP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HGMDICBGEGP__BackingField = value;
		}
	}

	public bool HOBCINKODPA => MEEDMDMIPFM != null;

	protected NHAGLADGJAC()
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

	protected virtual void OHFINPJHGHO()
	{
	}

	public void MHMNHHGDGPL()
	{
		MHEEICBDOEE();
		MEEDMDMIPFM = null;
		IACIIGHNBGN = null;
		IMGJCKONECM = null;
	}

	protected virtual void MHEEICBDOEE()
	{
	}

	protected abstract void DNPIGGOHBAF();

	public void BNMIMODLHDJ()
	{
		CBNHIAGIGNK();
		MEEDMDMIPFM.gameObject.SetActive(value: false);
	}

	protected virtual void CBNHIAGIGNK()
	{
	}

	public void FJCKNDEFDKB()
	{
		MEEDMDMIPFM.gameObject.SetActive(value: true);
		OHFINPJHGHO();
	}

	public virtual void AICMOAGMDPG()
	{
	}

	public void EGHPPCJIHKA(Transform IIHMKDNGOAA, PBCFAPHFBNK LBAGFFMFJLC)
	{
		MEEDMDMIPFM = IIHMKDNGOAA;
		IACIIGHNBGN = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IMGJCKONECM = LBAGFFMFJLC;
		DNPIGGOHBAF();
	}
}
