using System.Collections.Generic;
using XLua.LuaUiBind;

public abstract class EDEMEOKFJIE<T1, T2, T3> : CIDNGOOOIHJ, NLFPCFCGNDH where T1 : ODBPJMAPHKG where T2 : AKEDJNAPMFM, new() where T3 : HICEPFFNLBI, new()
{
	protected CFLBLKFNEDD DNCPDCJEAIG;

	protected T1 NEEBPPIPBBP;

	protected T2 AJEIKDPGGEK;

	protected T3 EMHHAGBGEJE;

	public virtual bool KGCFOODLHMC
	{
		get
		{
			if (DNCPDCJEAIG != null)
			{
				return DNCPDCJEAIG.KGCFOODLHMC;
			}
			return false;
		}
	}

	public virtual void KEPGFKPHOJO(CFLBLKFNEDD DOOKDDOEPED)
	{
		DNCPDCJEAIG = DOOKDDOEPED;
	}

	public virtual void CNOJEBGJKCK(ODBPJMAPHKG CKAAEELGKDP)
	{
		NEEBPPIPBBP = (T1)CKAAEELGKDP;
		HNPFKHLMMMD((T1)CKAAEELGKDP);
	}

	public virtual void FALCDMCOLAO(bool KOIOGLNOFPH)
	{
	}

	protected EDEMEOKFJIE()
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

	public virtual void IMMBAAMFMKB()
	{
	}

	public abstract void KHKKOIACPJF(T1 DMLAAAJAFLL);

	public abstract void BNFHAFJAGEO(T2 MPAEEPBKAFK);

	public virtual void HPJINMPKBEM(bool NMBFAHLNFFF, HashSet<int> BCDLGENOHEG = null)
	{
		ref T3 reference = ref EMHHAGBGEJE;
		T3 val = default;
		if (val == null)
		{
			val = reference;
			reference = ref val;
			if (val == null)
			{
				return;
			}
		}
		reference.JHPBPHNNDNB(NMBFAHLNFFF, BCDLGENOHEG);
	}

	public virtual void CBNHIAGIGNK()
	{
	}

	public virtual void OHFINPJHGHO(bool LAPECPONGPF)
	{
	}

	public virtual void OONPKLNIDAK()
	{
		ref T2 reference = ref AJEIKDPGGEK;
		T2 val = default;
		if (val == null)
		{
			val = reference;
			reference = ref val;
			if (val == null)
			{
				return;
			}
		}
		reference.EJLDJNIEGDA();
	}

	public virtual void GDCNKNLNPAN(LuaBindingNew JFECKPKINIC)
	{
		AJEIKDPGGEK = new T2();
		AJEIKDPGGEK.GDCNKNLNPAN(JFECKPKINIC);
		BNFHAFJAGEO(AJEIKDPGGEK);
		EMHHAGBGEJE = new T3();
		ref T3 eMHHAGBGEJE = ref EMHHAGBGEJE;
		object mPAEEPBKAFK = AJEIKDPGGEK;
		eMHHAGBGEJE.GDCNKNLNPAN((AKEDJNAPMFM)mPAEEPBKAFK);
	}

	public CFLBLKFNEDD AKANACKJKBI()
	{
		return DNCPDCJEAIG;
	}

	public abstract void HNPFKHLMMMD(T1 DMLAAAJAFLL);

	public void MPCNKJNKGOL(ODBPJMAPHKG CKAAEELGKDP)
	{
		NEEBPPIPBBP = (T1)CKAAEELGKDP;
		KHKKOIACPJF(NEEBPPIPBBP);
	}
}
