using System.Collections.Generic;
using GF2.FixedMath;

public class COLAGKKAKLC : IComparer<FPMCGHHDJCP>
{
	public BDMBBEEBBJP MCJPFDOOONA;

	public int Compare(FPMCGHHDJCP MDANKFBCFDK, FPMCGHHDJCP KOKKONFAHHP)
	{
		int num = MDANKFBCFDK.OIHOGHDOJED();
		int num2 = KOKKONFAHHP.OIHOGHDOJED();
		if (num == num2)
		{
			fix64 sqrMagnitude = fixV3.LIPKFHHPDOF(MDANKFBCFDK.HAHCEGNLBLL.MCJPFDOOONA.COAJIAIFHLN.OPADFCOKLIM, MCJPFDOOONA.COAJIAIFHLN.OPADFCOKLIM).sqrMagnitude;
			fix64 sqrMagnitude2 = fixV3.LIPKFHHPDOF(KOKKONFAHHP.HAHCEGNLBLL.MCJPFDOOONA.COAJIAIFHLN.OPADFCOKLIM, MCJPFDOOONA.COAJIAIFHLN.OPADFCOKLIM).sqrMagnitude;
			if (fix64.GJFPPBMKEJA(sqrMagnitude, sqrMagnitude2))
			{
				return -1;
			}
			if (fix64.FNCJFNAMCBH(sqrMagnitude, sqrMagnitude2))
			{
				return 1;
			}
			return 0;
		}
		if (num > num2)
		{
			return -1;
		}
		return 1;
	}

	public COLAGKKAKLC()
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
