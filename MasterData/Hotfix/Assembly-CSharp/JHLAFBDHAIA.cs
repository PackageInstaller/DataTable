using System;

public readonly struct JHLAFBDHAIA(int PAPJDGEPNMB, uint IHCHOJFOAAJ) : IEquatable<JHLAFBDHAIA>
{
	public readonly int NLCEOGLCJCH = PAPJDGEPNMB;

	public readonly uint BJHIGAPDGBP = IHCHOJFOAAJ;

	public bool Equals(JHLAFBDHAIA FAGMGGJEEDO)
	{
		if (NLCEOGLCJCH == FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return BJHIGAPDGBP == FAGMGGJEEDO.BJHIGAPDGBP;
		}
		return false;
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is JHLAFBDHAIA fAGMGGJEEDO)
		{
			return Equals(fAGMGGJEEDO);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (NLCEOGLCJCH * 397) ^ (int)BJHIGAPDGBP;
	}

	public override string ToString()
	{
		return $"{NLCEOGLCJCH}:{BJHIGAPDGBP}";
	}
}
