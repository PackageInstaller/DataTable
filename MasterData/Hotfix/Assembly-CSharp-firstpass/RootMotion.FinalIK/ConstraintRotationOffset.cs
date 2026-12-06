using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
public class ConstraintRotationOffset : Constraint
{
	public Quaternion offset;

	private Quaternion defaultRotation;

	private Quaternion defaultLocalRotation;

	private Quaternion lastLocalRotation;

	private Quaternion defaultTargetLocalRotation;

	private bool initiated;

	private bool rotationChanged => transform.localRotation != lastLocalRotation;

	public unsafe ConstraintRotationOffset()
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
			if (!initiated)
			{
				defaultLocalRotation = transform.localRotation;
				lastLocalRotation = transform.localRotation;
				initiated = true;
			}
			if (rotationChanged)
			{
				defaultLocalRotation = transform.localRotation;
			}
			transform.localRotation = defaultLocalRotation;
			transform.rotation = Quaternion.Slerp(transform.rotation, offset, weight);
			lastLocalRotation = transform.localRotation;
		}
	}

	public unsafe ConstraintRotationOffset(Transform PPJGFEAOAKE)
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
}
