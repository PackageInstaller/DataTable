using System;
using UnityEngine;

[Serializable]
public class LoungePropHangingPoint
{
	public BBNOEFMOBFK hangingType;

	public GameObject hangingObj;

	public Transform hangingTransform => hangingObj.transform;

	public LoungePropHangingPoint()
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

	public LoungePropHangingPoint MIAONEDPMMA()
	{
		return new LoungePropHangingPoint
		{
			hangingType = hangingType,
			hangingObj = hangingObj
		};
	}
}
