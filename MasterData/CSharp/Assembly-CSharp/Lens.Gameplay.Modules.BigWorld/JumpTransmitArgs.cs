namespace Lens.Gameplay.Modules.BigWorld;

public class JumpTransmitArgs : BaseTransmitArgs
{
	public MyFloat initialVelocity;

	public MyFloat overrideVelocity;

	public MyFloat coefficient;

	public bool canRotate;

	public bool canMove;

	public bool longJump;
}
