using System.Collections.Generic;
using UnityEngine;

public class LDADHLANFGN : IComparer<EEMLEKMCKEM>
{
	public NOIBENINIII MCJPFDOOONA;

	public int Compare(EEMLEKMCKEM MDANKFBCFDK, EEMLEKMCKEM KOKKONFAHHP)
	{
		int num = MDANKFBCFDK.OIHOGHDOJED();
		int num2 = KOKKONFAHHP.OIHOGHDOJED();
		if (num == num2)
		{
			Vector3 position = MDANKFBCFDK.LAGNECEFGEM.MCJPFDOOONA.DIMLPEDMIBI.FMFKPIGFEJD.position;
			Vector3 position2 = KOKKONFAHHP.LAGNECEFGEM.MCJPFDOOONA.DIMLPEDMIBI.FMFKPIGFEJD.position;
			Vector3 position3 = MCJPFDOOONA.DIMLPEDMIBI.FMFKPIGFEJD.position;
			float sqrMagnitude = (position - position3).sqrMagnitude;
			float sqrMagnitude2 = (position2 - position3).sqrMagnitude;
			if (sqrMagnitude < sqrMagnitude2)
			{
				return -1;
			}
			if (sqrMagnitude > sqrMagnitude2)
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

	public LDADHLANFGN()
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
