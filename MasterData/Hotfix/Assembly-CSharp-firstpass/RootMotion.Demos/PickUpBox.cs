using UnityEngine;

namespace RootMotion.Demos;

public class PickUpBox : PickUp2Handed
{
	protected override void BMGHNNDMDAL()
	{
		Vector3 normalized = (pivot.position - interactionSystem.transform.position).normalized;
		normalized.y = 0f;
		Vector3 forward = KHMMPHLJJLJ.AIBNBFMFIDJ(obj.transform.InverseTransformDirection(normalized));
		Vector3 upwards = KHMMPHLJJLJ.AIBNBFMFIDJ(obj.transform.InverseTransformDirection(interactionSystem.transform.up));
		pivot.localRotation = Quaternion.LookRotation(forward, upwards);
	}

	public PickUpBox()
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
}
