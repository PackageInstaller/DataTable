namespace Lens.Gameplay.Modules.BigWorld;

public class DoMoveProperty : BaseProperty
{
	public float speedRate { get; set; }

	public float moveDirX { get; set; }

	public float moveDirZ { get; set; }

	public float LocomotionX { get; set; }

	public float LocomotionZ { get; set; }

	public override void OnReset()
	{
		base.OnReset();
		speedRate = 0f;
		moveDirX = 0f;
		moveDirZ = 0f;
		LocomotionX = 0f;
		LocomotionZ = 0f;
	}
}
