using CSnap.Core;
using CSnap.Math;

namespace com.csnap.framework.Vehicle;

public class VehicleInputComponent : BaseComponent
{
	public float2 InputAxisMovement;

	public bool InputCameraTest;

	public bool InputBreak;

	public override void OnReset()
	{
		InputAxisMovement = float2.zero;
		InputCameraTest = false;
		InputBreak = false;
	}
}
