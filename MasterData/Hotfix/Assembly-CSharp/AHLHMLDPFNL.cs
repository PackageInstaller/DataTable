using System;

public readonly struct AHLHMLDPFNL : IEquatable<AHLHMLDPFNL>
{
	public readonly BBPIJINCIDA HPJHGCMDJAB;

	public readonly uint IPJLIJJDJBC;

	public static AHLHMLDPFNL LFKNJJOCMHA => new AHLHMLDPFNL(BBPIJINCIDA.Death, 0u);

	public override int GetHashCode()
	{
		return ((int)HPJHGCMDJAB * 397) ^ (int)IPJLIJJDJBC;
	}

	private AHLHMLDPFNL(BBPIJINCIDA KAAFGNGLFGL, uint IHCHOJFOAAJ)
	{
		HPJHGCMDJAB = KAAFGNGLFGL;
		IPJLIJJDJBC = IHCHOJFOAAJ;
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is AHLHMLDPFNL fAGMGGJEEDO)
		{
			return Equals(fAGMGGJEEDO);
		}
		return false;
	}

	public bool Equals(AHLHMLDPFNL FAGMGGJEEDO)
	{
		if (HPJHGCMDJAB == FAGMGGJEEDO.HPJHGCMDJAB)
		{
			return IPJLIJJDJBC == FAGMGGJEEDO.IPJLIJJDJBC;
		}
		return false;
	}

	public static AHLHMLDPFNL FKEOEKIOIKN(uint IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ != 0)
		{
			return new AHLHMLDPFNL(BBPIJINCIDA.Normal, IHCHOJFOAAJ);
		}
		return default;
	}
}
