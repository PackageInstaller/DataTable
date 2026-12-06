using UnityEngine;

namespace RootMotion.Demos;

public class PickUpSphere : PickUp2Handed
{
	public PickUpSphere()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0003: Stack underflow*/ == 0)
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

	protected override void BMGHNNDMDAL()
	{
		Vector3 vector = Vector3.Lerp(interactionSystem.PLCPKFDFEGJ.solver.leftHandEffector.bone.position, interactionSystem.PLCPKFDFEGJ.solver.rightHandEffector.bone.position, 0.5f);
		Vector3 forward = obj.transform.position - vector;
		pivot.rotation = Quaternion.LookRotation(forward);
	}
}
