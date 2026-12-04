using CSnap.Math;

namespace CustomGamePlay;

public interface ITransformView
{
	const string MainMeshName = "MainMesh";

	void SetPosition(float3 position);

	void SetRotationEuler(float3 rotation);

	void SetRotation(quaternion rotation);

	void SetAvatarPosition(float3 position);

	void SetAvatarRotation(quaternion rotation);

	float3 GetAvatarPosition();

	float3 GetPosition();

	float3 GetRotationEuler();

	quaternion GetRotation();

	void SetEnable(bool isEnable);

	void SetVisual(bool value);

	float3 GetForward();
}
