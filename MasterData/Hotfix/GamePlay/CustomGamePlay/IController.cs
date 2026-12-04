using CSnap.Math;

namespace CustomGamePlay;

public interface IController
{
	bool HasFocus { get; }

	quaternion GetControlRotation();

	float3 GetFocalPoint();

	AIRotationMode GetRotationMode();

	bool SetRotationMode(AIRotationMode newRotationMode);

	void RestoreFocus();

	void SetFocalPoint(float3 newFocus);

	void ClearFocus();

	void ResetController();
}
