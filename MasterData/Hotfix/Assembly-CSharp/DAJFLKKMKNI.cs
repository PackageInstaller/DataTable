using System;

public struct DAJFLKKMKNI(uint IMMJDDPMPDO, uint BELEJMIPJMO) : IEquatable<DAJFLKKMKNI>
{
	public uint EEIHHPDOLBF = IMMJDDPMPDO;

	public uint DECAHODEMEC = BELEJMIPJMO;

	public bool Equals(DAJFLKKMKNI FAGMGGJEEDO)
	{
		if (EEIHHPDOLBF == FAGMGGJEEDO.EEIHHPDOLBF)
		{
			return DECAHODEMEC == FAGMGGJEEDO.DECAHODEMEC;
		}
		return false;
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is DAJFLKKMKNI fAGMGGJEEDO)
		{
			return Equals(fAGMGGJEEDO);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (int)((EEIHHPDOLBF * 397) ^ DECAHODEMEC);
	}
}
