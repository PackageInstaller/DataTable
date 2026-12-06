using System;
using System.Diagnostics;

[DebuggerStepThrough]
public sealed class BBIIODLPNGN : Exception
{
	private int OPADFCOKLIM;

	public int BMPKMJAHGJB => OPADFCOKLIM;

	internal BBIIODLPNGN(string DKMPBDOFJNA, int OPADFCOKLIM)
		: base(DKMPBDOFJNA)
	{
		this.OPADFCOKLIM = OPADFCOKLIM;
	}

	public override string ToString()
	{
		return $"{Message} (at index {OPADFCOKLIM})";
	}
}
