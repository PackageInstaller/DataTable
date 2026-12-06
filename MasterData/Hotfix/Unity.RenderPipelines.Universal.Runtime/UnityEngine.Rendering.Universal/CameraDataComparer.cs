using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal;

internal class CameraDataComparer : IComparer<Camera>
{
	public int Compare(Camera lhs, Camera rhs)
	{
		return (int)lhs.depth - (int)rhs.depth;
	}

	public CameraDataComparer()
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ < 7)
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
