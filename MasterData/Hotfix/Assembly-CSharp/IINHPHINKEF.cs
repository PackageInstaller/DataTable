using System.Collections.Generic;
using UnityEngine;

public class IINHPHINKEF : IComparer<HPFLMPOKJEN>
{
	public NOIBENINIII MCJPFDOOONA;

	public int Compare(HPFLMPOKJEN MDANKFBCFDK, HPFLMPOKJEN KOKKONFAHHP)
	{
		Vector3 position = MDANKFBCFDK.MCJPFDOOONA.DIMLPEDMIBI.FMFKPIGFEJD.position;
		Vector3 position2 = KOKKONFAHHP.MCJPFDOOONA.DIMLPEDMIBI.FMFKPIGFEJD.position;
		Vector3 position3 = MCJPFDOOONA.DIMLPEDMIBI.FMFKPIGFEJD.position;
		Vector3 vector = position - position3;
		Vector3 vector2 = position2 - position3;
		float sqrMagnitude = vector.sqrMagnitude;
		float sqrMagnitude2 = vector2.sqrMagnitude;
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

	public IINHPHINKEF()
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
