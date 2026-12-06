using System.Collections.Generic;
using XLua.LuaUiBind;

public abstract class LEHDKCGLGDI<T1, T2, T3> : OMJIMOMDHDO, MMDCJJBDKNM where T1 : BDFKKLCPFGI where T2 : GLPLNDCGKEA, new() where T3 : MFCEHGIHIKN, new()
{
	protected PMGFNCDEIDC DNCPDCJEAIG;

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

	public void MPCNKJNKGOL(BDFKKLCPFGI CKAAEELGKDP)
	{
		NEEBPPIPBBP = (T1)CKAAEELGKDP;
		KHKKOIACPJF(NEEBPPIPBBP);
	}

	protected LEHDKCGLGDI()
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

	public virtual void FALCDMCOLAO(bool KOIOGLNOFPH)
	{
	}

	public virtual void CBNHIAGIGNK()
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

	public virtual void OHFINPJHGHO(bool LAPECPONGPF)
	{
	}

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

	public PMGFNCDEIDC AKANACKJKBI()
	{
		return DNCPDCJEAIG;
	}

	public void OMPEBCLAFBA()
	{
	}

	public virtual void OIEOBHAPMEJ()
	{
	}

	public abstract void HNPFKHLMMMD(T1 DMLAAAJAFLL);

	public virtual void GDCNKNLNPAN(LuaBindingNew JFECKPKINIC)
	{
		AJEIKDPGGEK = new T2();
		AJEIKDPGGEK.GDCNKNLNPAN(JFECKPKINIC);
		BNFHAFJAGEO(AJEIKDPGGEK);
		EMHHAGBGEJE = new T3();
		ref T3 eMHHAGBGEJE = ref EMHHAGBGEJE;
		object mPAEEPBKAFK = AJEIKDPGGEK;
		eMHHAGBGEJE.GDCNKNLNPAN((GLPLNDCGKEA)mPAEEPBKAFK);
	}

	public abstract void KHKKOIACPJF(T1 DMLAAAJAFLL);

	public virtual void KEPGFKPHOJO(PMGFNCDEIDC DOOKDDOEPED)
	{
		DNCPDCJEAIG = DOOKDDOEPED;
	}

	public virtual void CNOJEBGJKCK(BDFKKLCPFGI CKAAEELGKDP)
	{
		NEEBPPIPBBP = (T1)CKAAEELGKDP;
		HNPFKHLMMMD((T1)CKAAEELGKDP);
	}

	public virtual void IMMBAAMFMKB()
	{
	}
}
