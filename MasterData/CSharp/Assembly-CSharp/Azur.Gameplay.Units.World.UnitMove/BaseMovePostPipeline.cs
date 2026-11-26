using UnityEngine;

namespace Azur.Gameplay.Units.World.UnitMove;

public abstract class BaseMovePostPipeline
{
	public enum EPrecisePosCorrectionState
	{
		NotStarted,
		InProgress,
		Finished
	}

	public Vector3 precisePosCorrectionTarget;

	public float precisePosCorrectionDistance;

	public float precisePosCorrectionDuration;

	public AnimationCurve precisePosCorrectionCurve;

	public WorldUnit Owner { get; private set; }

	public float AngularVelocity { get; set; }

	public float DirChangeSlerpTime { get; set; }

	public float SpeedAcceleration { get; set; }

	public bool requirePreciseDestination { get; set; }

	public EPrecisePosCorrectionState precisePosCorrectionState { get; protected set; }

	public void Bind(WorldUnit worldUnit)
	{
		Owner = worldUnit;
	}

	public void Reset()
	{
		Owner = null;
		AngularVelocity = 0f;
		DirChangeSlerpTime = 0f;
		SpeedAcceleration = 0f;
	}

	public abstract void PostPipeLine(UnitMoveState state, float deltaTime);

	public virtual void ResetPreciseCorrection()
	{
		requirePreciseDestination = false;
		precisePosCorrectionState = EPrecisePosCorrectionState.NotStarted;
	}
}
