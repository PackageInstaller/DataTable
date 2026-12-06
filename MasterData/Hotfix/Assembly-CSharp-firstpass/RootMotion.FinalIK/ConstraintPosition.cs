using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
public class ConstraintPosition : Constraint
{
	public Vector3 position;

	public unsafe ConstraintPosition(Transform PPJGFEAOAKE)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (*(int*)(nint)/*Error near IL_0003: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_000e: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		}
	}

	public unsafe ConstraintPosition()
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ <= *(int*)(nint)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void MEPOEJPOKDJ()
	{
		if (!(weight <= 0f) && isValid)
		{
			transform.position = Vector3.Lerp(transform.position, position, weight);
		}
	}
}
