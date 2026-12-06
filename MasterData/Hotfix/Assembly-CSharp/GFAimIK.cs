using RootMotion.FinalIK;
using UnityEngine;

public class GFAimIK : AimIK
{
	public Vector3 initialDirection = Vector3.forward;

	public void EJPDJBONGBO()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/!= 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void PEDJIJHHONO()
	{
		solver.axis = solver.transform.InverseTransformVector(transform.rotation * initialDirection);
		base.PEDJIJHHONO();
	}
}
