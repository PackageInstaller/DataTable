using CSnap.Math;

namespace CustomGamePlay;

public interface IAICommand
{
	void SetFocus(uint targetEntityId);

	void ClearFocus();

	bool ComputePath(float3 endPos, out int pathId, int navMeshPathStatus = 1, bool needGallop = false);

	void ClearNavMeshPath(int pathId = -1);

	bool HasPath();

	float2 CalculateJoystickPosition(float3 toPos);

	void ResetStuckMonitor();

	void StuckCheck();

	void Wiggle();

	bool GetStuckState();

	void SetRotateMode(AIRotationMode rotationMode, uint targetId = 0u);
}
