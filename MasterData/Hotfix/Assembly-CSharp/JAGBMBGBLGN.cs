using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public abstract class JAGBMBGBLGN
{
	private bool KKJJGIDIOMJ;

	protected bool PDPHMBEOMPG;

	protected int HKIHIBBFLOA;

	[CompilerGenerated]
	private GameObject BNCHIOJPNOP__BackingField;

	protected GameObject LLJMDMEOLKJ
	{
		[CompilerGenerated]
		get
		{
			return BNCHIOJPNOP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BNCHIOJPNOP__BackingField = value;
		}
	}

	protected virtual void GGMBBFPLMHH()
	{
		KKJJGIDIOMJ = false;
		LLJMDMEOLKJ.SetActive(value: true);
	}

	protected JAGBMBGBLGN()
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

	protected virtual void MHIOJJOMPLN()
	{
		KKJJGIDIOMJ = true;
		if (LLJMDMEOLKJ != null)
		{
			LLJMDMEOLKJ.SetActive(value: false);
		}
	}

	public abstract void FJCKNDEFDKB(object FCMKJABEDAA, int IAPEBFCDNBC = 0, uint EICKOKPLAJM = 0u, uint KJIHJJBIAOP = 0u);

	public virtual void BGEOHDGJPOC()
	{
		if (LLJMDMEOLKJ != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LLJMDMEOLKJ);
		}
	}

	public void KBDLFCFEFNB(bool IMBDBDFDNLH, int AAKJFAFOGON)
	{
		PDPHMBEOMPG = IMBDBDFDNLH;
		HKIHIBBFLOA = AAKJFAFOGON;
	}

	public bool CHBHOPHEGHL()
	{
		return KKJJGIDIOMJ;
	}

	public abstract void CPHAJOBJLKL(Transform NMMILDIJDLE);

	public abstract void CDHKMPEHKPC(object FCMKJABEDAA, int IAPEBFCDNBC = 0, uint EICKOKPLAJM = 0u, uint KJIHJJBIAOP = 0u);
}
