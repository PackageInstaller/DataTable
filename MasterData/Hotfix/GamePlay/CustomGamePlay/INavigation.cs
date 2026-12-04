using CSnap.Math;

namespace CustomGamePlay;

public interface INavigation
{
	bool MoveToDestination(float3 destination, int status = 0);

	bool PauseMovement();

	bool ResumeMovement();

	bool StopMovement();

	bool HasArrived();

	bool SamplePosition(float3 originPosition, out float3 samplePosition);

	float3 GetMovementDirection();

	bool SetMovementDirection(float3 movementDirection);
}
