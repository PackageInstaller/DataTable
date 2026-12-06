using UnityEngine;
using UnityEngine.Animations;

[RequireComponent(typeof(AimConstraint))]
public class CameraAimConstraintHelper : MonoBehaviour
{
	private void Awake()
	{
		AimConstraint component = GetComponent<AimConstraint>();
		component.worldUpType = AimConstraint.WorldUpType.ObjectRotationUp;
		component.worldUpObject = Camera.main.transform;
		component.AddSource(new ConstraintSource
		{
			sourceTransform = Camera.main.transform,
			weight = 1f
		});
	}

	public CameraAimConstraintHelper()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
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
