public class EANMFCKPICK
{
	public uint NLNIODAMACF;

	public uint JJDBINEHHEK;

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (!(BPNAMLNEDMJ is EANMFCKPICK eANMFCKPICK))
		{
			return false;
		}
		if (eANMFCKPICK.NLNIODAMACF == NLNIODAMACF)
		{
			return eANMFCKPICK.JJDBINEHHEK == JJDBINEHHEK;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (int)(NLNIODAMACF * 1000 + JJDBINEHHEK);
	}

	public EANMFCKPICK()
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
}
