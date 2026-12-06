using System;
using System.Collections.Generic;

public abstract class ANJMFHIAKAJ : HJMFBDDOMOE
{
	private Type IIAOMEEHFIL;

	private Delegate FDPLFHMPKJA;

	private Dictionary<Type, Delegate> JILLCLBGMOK;

	protected int FFAIJAMPGEE;

	public virtual Delegate IHPHLEANJGD(Type PAPJDGEPNMB)
	{
		/*Error: Read out of bounds.*/;
	}

	public ANJMFHIAKAJ(int GPOBGIEPJFC, APNHOPGJGHN GHMMHBPKEJA)
		: base(GPOBGIEPJFC, GHMMHBPKEJA)
	{
		FFAIJAMPGEE = GHMMHBPKEJA.FFAIJAMPGEE;
	}

	public void IBOPGOHIEOA(Type JJHIEGJDPCP, Delegate IMBDBDFDNLH)
	{
		if (JJHIEGJDPCP == IIAOMEEHFIL)
		{
			throw new ArgumentException("An element with the same key already exists in the dictionary.");
		}
		if (IIAOMEEHFIL == null && JILLCLBGMOK == null)
		{
			IIAOMEEHFIL = JJHIEGJDPCP;
			FDPLFHMPKJA = IMBDBDFDNLH;
		}
		else if (IIAOMEEHFIL != null && JILLCLBGMOK == null)
		{
			JILLCLBGMOK = new Dictionary<Type, Delegate>();
			JILLCLBGMOK.Add(IIAOMEEHFIL, FDPLFHMPKJA);
			IIAOMEEHFIL = null;
			FDPLFHMPKJA = null;
			JILLCLBGMOK.Add(JJHIEGJDPCP, IMBDBDFDNLH);
		}
		else
		{
			JILLCLBGMOK.Add(JJHIEGJDPCP, IMBDBDFDNLH);
		}
	}

	public bool GLKOAAPBEHP(Type JJHIEGJDPCP, out Delegate IMBDBDFDNLH)
	{
		if (JJHIEGJDPCP == IIAOMEEHFIL)
		{
			IMBDBDFDNLH = FDPLFHMPKJA;
			return true;
		}
		if (JILLCLBGMOK != null)
		{
			return JILLCLBGMOK.TryGetValue(JJHIEGJDPCP, out IMBDBDFDNLH);
		}
		IMBDBDFDNLH = null;
		return false;
	}
}
