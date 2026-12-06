using System;

internal struct MPLNILCIGMA(int MDLJCPCEJCM, int JNMGEKPDOCF, int FLPBGHJNCKL, int NIHLECCPOBD = 0) : IEquatable<MPLNILCIGMA>
{
	public int MDLJCPCEJCM = MDLJCPCEJCM;

	public int JNMGEKPDOCF = JNMGEKPDOCF;

	public int FLPBGHJNCKL = FLPBGHJNCKL;

	public int NIHLECCPOBD = NIHLECCPOBD;

	public bool Equals(MPLNILCIGMA FAGMGGJEEDO)
	{
		if (MDLJCPCEJCM == FAGMGGJEEDO.MDLJCPCEJCM && JNMGEKPDOCF == FAGMGGJEEDO.JNMGEKPDOCF && FLPBGHJNCKL == FAGMGGJEEDO.FLPBGHJNCKL)
		{
			return NIHLECCPOBD == FAGMGGJEEDO.NIHLECCPOBD;
		}
		return false;
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is MPLNILCIGMA)
		{
			return Equals((MPLNILCIGMA)BPNAMLNEDMJ);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (((((MDLJCPCEJCM * 397) ^ JNMGEKPDOCF) * 397) ^ FLPBGHJNCKL) * 397) ^ NIHLECCPOBD;
	}

	public override string ToString()
	{
		return "(" + MDLJCPCEJCM + ", " + JNMGEKPDOCF + ")@" + FLPBGHJNCKL + "/" + NIHLECCPOBD;
	}
}
